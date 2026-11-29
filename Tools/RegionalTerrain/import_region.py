#!/usr/bin/env python3
"""Import a georeferenced DEM once into an immutable, renderer-independent region.
All arrays exposed to producers/readers are south-to-north, x increasing east.
Future procedural producers call write_region_from_arrays with one canonical grid.
"""
import argparse,hashlib,json,math,shutil,time
from pathlib import Path
import numpy as np
import rasterio
from rasterio.transform import from_origin
from rasterio.warp import reproject,Resampling
from scipy import ndimage
from PIL import Image

def sha(path):
 h=hashlib.sha256()
 with Path(path).open('rb') as f:
  for block in iter(lambda:f.read(1048576),b''):h.update(block)
 return h.hexdigest()

def write_region_from_arrays(heights,water,meta,out):
 out=Path(out)
 if (out/'region.json').exists():raise RuntimeError('Immutable region already exists: choose a new version/output directory')
 out.mkdir(parents=True,exist_ok=True)
 heights=np.asarray(heights,dtype='<f4');water=np.asarray(water,dtype=np.uint8)
 width=float(meta.get('widthMetres',40000));depth=float(meta.get('depthMetres',width));assert width==depth
 n=heights.shape[0];assert heights.shape==(n,n) and water.shape==heights.shape
 assert np.isfinite(heights).all() and ((water==0)|(water==1)).all()
 assert ((n-1)&(n-2))==0 and (n-1)%meta['districtGrid']==0 and (n-1)//meta['districtGrid']>=32
 heights.tofile(out/'elevation.f32');water.tofile(out/'water.u8')
 meta.update({'schemaVersion':1,'samples':n,'widthMetres':width,'depthMetres':depth,'sampleSpacingMetres':width/(n-1),'rowOrder':'south-to-north','columnOrder':'west-to-east','heightEncoding':'float32-little-endian-metres','waterEncoding':'uint8-0-land-1-tidal-water','heightFile':'elevation.f32','waterFile':'water.u8','heightSha256':sha(out/'elevation.f32'),'waterSha256':sha(out/'water.u8'),'minElevationMetres':float(heights.min()),'maxElevationMetres':float(heights.max()),'terrainMinMetres':float(math.floor(heights.min()/10)*10),'terrainMaxMetres':float(math.ceil(heights.max()/10)*10)})
 g=meta['districtGrid'];stride=(n-1)//g;windows=[]
 for row in range(g):
  for col in range(g):
   a=np.ascontiguousarray(heights[row*stride:(row+1)*stride+1,col*stride:(col+1)*stride+1]);b=np.ascontiguousarray(water[row*stride:(row+1)*stride+1,col*stride:(col+1)*stride+1])
   windows.append({'column':col,'row':row,'startX':col*stride,'startZ':row*stride,'samples':stride+1,'widthMetres':width/g,'depthMetres':depth/g,'heightSha256':hashlib.sha256(a.tobytes()).hexdigest(),'waterSha256':hashlib.sha256(b.tobytes()).hexdigest()})
 meta['districts']=windows
 (out/'region.json').write_text(json.dumps(meta,indent=2))
 return meta

def bake_maps(h,water,spacing,out,bathymetry=True):
 out=Path(out);out.mkdir(parents=True,exist_ok=True)
 # Every derivative is from canonical elevations; geometry is never carved or smoothed.
 dz,dx=np.gradient(h,spacing,spacing)
 normal=np.stack((-dx,np.ones_like(h),-dz),axis=-1);normal/=np.linalg.norm(normal,axis=-1,keepdims=True)
 rgb=np.clip((normal*.5+.5)*255+.5,0,255).astype('uint8')
 Image.fromarray(rgb[::-1],'RGB').save(out/'normal-object.png');del normal,rgb
 slope=np.arctan(np.sqrt(dx*dx+dz*dz));del dx,dz
 smooth=ndimage.gaussian_filter(h,sigma=2*9.765625/spacing,mode='nearest')
 curvature=ndimage.laplace(smooth,mode='nearest')/(spacing*spacing)
 curvature.astype('<f4').tofile(out/'curvature.f32')
 cv=np.clip(.5+np.tanh(curvature*180)*.5,0,1)
 Image.fromarray((cv[::-1]*65535).astype('uint16')).save(out/'curvature.png')
 residual=np.clip((h-ndimage.gaussian_filter(h,sigma=5*9.765625/spacing,mode='nearest'))/30,-1,1)
 breaks=[-20,0,35,180,400,800,1600]
 ramp=np.array([[.23,.305,.15],[.27,.36,.165],[.305,.395,.18],[.36,.405,.22],[.43,.36,.27],[.51,.43,.33],[.61,.54,.44]],dtype=np.float32)
 land=np.empty((*h.shape,4),dtype=np.float32)
 for c in range(3):land[...,c]=np.interp(h,breaks,ramp[:,c])
 # Match rock coverage to the visually exaggerated regional slope, not elevation alone.
 # The physical slope map and canonical heights remain unchanged.
 displaySlope=np.arctan(np.tan(slope)*3.5)
 rock=np.clip((displaySlope-np.deg2rad(32))/np.deg2rad(28),0,1)
 rock=(rock*rock*(3-2*rock))[...,None]
 rockShade=np.clip((displaySlope-np.deg2rad(45))/np.deg2rad(35),0,1)[...,None]
 rockColour=np.array([.44,.35,.26],np.float32)*(1-rockShade)+np.array([.32,.255,.195],np.float32)*rockShade
 land[...,:3]=land[...,:3]*(1-rock)+rockColour*rock
 del displaySlope,rockShade,rockColour
 ridge=np.clip(-np.tanh(curvature*160),0,1)
 valley=np.clip(np.tanh(curvature*160),0,1)
 land[...,:3]*=(1+ridge*.14-valley*.22+residual*.025)[...,None]
 # Source-only directional shading complements the fixed regional 35-degree sun.
 dz,dx=np.gradient(h,spacing,spacing)
 length=np.sqrt((dx*4)**2+1+(dz*4)**2)
 facing=np.clip((-.579*dx*4+.574+.579*dz*4)/length,0,1)
 land[...,:3]*=np.clip((.35+.85*facing)/(.35+.85*.574),.45,1.30)[...,None]
 shoreDistance=ndimage.distance_transform_edt(1-water)*spacing
 shoreBlend=(np.exp(-shoreDistance/45)*.22)[...,None]
 land[...,:3]=land[...,:3]*(1-shoreBlend)+np.array([.44,.43,.31],np.float32)*shoreBlend
 del dx,dz,length,facing,shoreDistance,shoreBlend
 land[...,3]=1-water
 Image.fromarray(np.clip(land[::-1]*255+.5,0,255).astype('uint8'),'RGBA').save(out/'land-colour.png');del land,rock,ridge,valley,residual,smooth,cv
 # Actual bathymetry drives depth gradients, with no texture repetition/wave pattern.
 depth=np.maximum(-ndimage.gaussian_filter(h,sigma=8*9.765625/spacing,mode='nearest'),0);t=1-np.exp(-depth/9) if bathymetry else np.full_like(h,.75)
 shallow=np.array([.035,.265,.30]);deep=np.array([.012,.12,.18]);ocean=np.empty((*h.shape,4),dtype=np.float32)
 ocean[...,:3]=shallow[None,None,:]*(1-t[...,None])+deep[None,None,:]*t[...,None]
 ocean[...,3]=water
 Image.fromarray(np.clip(ocean[::-1]*255+.5,0,255).astype('uint8'),'RGBA').save(out/'water-colour.png')
 Image.fromarray((water[::-1]*255).astype('uint8'),'L').save(out/'water-mask.png')
 Image.fromarray(np.clip(slope[::-1]/(np.pi*.5)*65535,0,65535).astype('uint16')).save(out/'slope.png')
 return {'mapResolution':h.shape[0],'normalMapSpace':'object-space, canonical x-east/y-up/z-north','curvatureUnits':'inverse-metres','curvatureSmoothingSigmaSamples':2*9.765625/spacing,'curvatureSmoothingSigmaMetres':19.53125,'bathymetricColourSmoothingSigmaMetres':78.125,'heightWasModified':False,'tileable':False}

def reconstruction_metrics(h,water,width=40000):
 n=h.shape[0];coords=np.arange(n,dtype=np.float64)
 rows=[]
 for resolution in (513,1025,2049):
  if resolution>n:continue
  stride=(n-1)//(resolution-1);coarse=h[::stride,::stride]
  # Exact piecewise-linear reconstruction on the rendered SW/NW/SE triangles.
  reconstructed=np.empty_like(h)
  col=np.arange(n)/stride;xi=np.minimum(col.astype(int),resolution-2);tx=col-xi
  for z in range(n):
   zi=min(z//stride,resolution-2);tz=z/stride-zi
   a=coarse[zi,xi];b=coarse[zi,xi+1];c=coarse[zi+1,xi];d=coarse[zi+1,xi+1]
   reconstructed[z]=np.where(tx+tz<=1,a+(b-a)*tx+(c-a)*tz,d+(c-d)*(1-tx)+(b-d)*(1-tz))
  error=reconstructed-h;land=error[water==0]
  rows.append({'resolution':resolution,'meshSpacingMetres':width/(resolution-1),'vertices':resolution*resolution,'maxTrianglesBeforeMarineCulling':2*(resolution-1)**2,'landHeightRMSEMetres':float(np.sqrt(np.mean(land.astype('float64')**2))),'landHeightMaxErrorMetres':float(np.max(np.abs(land))),'sampling':'exact canonical nodes; rendered triangular interpolation; no synthesis'})
  del reconstructed,error,land
 return rows

def main():
 ap=argparse.ArgumentParser();ap.add_argument('--input',required=True);ap.add_argument('--output',required=True);ap.add_argument('--maps',required=True);ap.add_argument('--source-metadata',required=True);ap.add_argument('--canonical-geotiff',required=True);ap.add_argument('--region-id',default='sf-bay-40km-v1');ap.add_argument('--vertical-datum',required=True);ap.add_argument('--crs',default='EPSG:32610');ap.add_argument('--bounds',type=float,nargs=4,required=True);ap.add_argument('--samples',type=int,default=4097);ap.add_argument('--district-grid',type=int,default=8);ap.add_argument('--sea-level',type=float,default=0);ap.add_argument('--display-name');ap.add_argument('--crop-note');ap.add_argument('--water-mask');ap.add_argument('--no-bathymetry',action='store_true');args=ap.parse_args()
 source=Path(args.input);sourceMeta=json.loads(Path(args.source_metadata).read_text());xmin,ymin,xmax,ymax=args.bounds
 assert xmax>xmin and abs((xmax-xmin)-(ymax-ymin))<1e-6
 if sourceMeta.get('verticalDatum')!=args.vertical_datum:raise ValueError('Vertical datum must match the source; no implicit vertical conversion')
 n=args.samples;s=(xmax-xmin)/(n-1);transform=from_origin(xmin-s/2,ymax+s/2,s,s)
 north=np.full((n,n),np.nan,np.float32)
 with rasterio.open(source) as ds:
  reproject(rasterio.band(ds,1),north,src_transform=ds.transform,src_crs=ds.crs,src_nodata=ds.nodata,dst_transform=transform,dst_crs=args.crs,dst_nodata=np.nan,resampling=Resampling.bilinear)
 assert np.isfinite(north).all(),'NoData cells must be resolved from actual source data, never guessed'
 h=np.ascontiguousarray(north[::-1]);del north
 below=h<args.sea_level;seed=np.zeros_like(below);seed[0,:]=below[0,:];seed[-1,:]=below[-1,:];seed[:,0]=below[:,0];seed[:,-1]=below[:,-1]
 water=ndimage.binary_propagation(seed,structure=np.ones((3,3),bool),mask=below).astype('uint8')
 if args.water_mask:
  external=np.full((n,n),255,np.uint8)
  with rasterio.open(args.water_mask) as ds:reproject(rasterio.band(ds,1),external,src_transform=ds.transform,src_crs=ds.crs,src_nodata=ds.nodata,dst_transform=transform,dst_crs=args.crs,dst_nodata=255,resampling=Resampling.nearest)
  assert ((external==0)|(external==1)).all(),'Water mask requires valid 0/1 coverage'
  water=np.ascontiguousarray(external[::-1])
 meta={'regionId':args.region_id,'displayName':'San Francisco Bay Test Region','sourceKind':'imported-real-world','sourceDataset':'NOAA San Francisco Bay 1/3 arc-second MHW Coastal DEM (2010)','sourceCitation':'NOAA National Geophysical Data Center. 2010. NCEI DEM 417.','sourceUrl':'https://www.ncei.noaa.gov/metadata/geoportal/rest/metadata/item/gov.noaa.ngdc.mgg.dem:417/html','sourceNativeResolutionMetresApprox':10,'sourceSha256':sha(source),'horizontalCrs':args.crs,'verticalDatum':args.vertical_datum,'elevationUnits':'metres','seaLevelMetres':args.sea_level,'originEasting':xmin,'originNorthing':ymin,'districtGrid':args.district_grid,'waterDerivation':'8-connected cells below 0 m MHW connected to a cropped-region boundary; enclosed below-datum depressions are not assumed wet','bathymetryAvailable':not args.no_bathymetry,'generatorRecipe':'','generatorSeed':0,'cropNote':'Central Bay/Golden Gate/Marin/SF peninsula/islands/tidal embayments; this 40 km true-scale crop is not the full SF estuary or Sacramento–San Joaquin delta.'}
 meta['widthMetres']=xmax-xmin;meta['depthMetres']=ymax-ymin
 if sourceMeta.get('demId')!=417:
  meta['sourceDataset']=sourceMeta['datasetName'];meta['sourceCitation']=sourceMeta.get('citation','');meta['sourceUrl']=sourceMeta.get('sourceUrl','');meta['displayName']=sourceMeta.get('displayName',args.region_id);meta['cropNote']=sourceMeta.get('cropNote','');meta['sourceNativeResolutionMetresApprox']=sourceMeta.get('nativeResolutionApproxMetres',0)
 meta['waterDerivation']='Imported aligned water mask' if args.water_mask else f'8-connected elevation cells below {args.sea_level} m {args.vertical_datum} connected to crop boundary; enclosed depressions are not assumed wet'
 if args.display_name:meta['displayName']=args.display_name
 if args.crop_note:meta['cropNote']=args.crop_note
 for key in ('parentRegionId','parentHeightSha256','originalExportSha256','newCropBounds'):
  if key in sourceMeta:meta[key]=sourceMeta[key]
 meta=write_region_from_arrays(h,water,meta,args.output)
 target=Path(args.canonical_geotiff);target.parent.mkdir(parents=True,exist_ok=True)
 profile={'driver':'GTiff','width':n,'height':n,'count':1,'dtype':'float32','crs':args.crs,'transform':transform,'compress':'deflate','predictor':3,'tiled':True,'blockxsize':256,'blockysize':256,'nodata':None}
 with rasterio.open(target,'w',**profile) as ds:ds.write(h[::-1],1);ds.update_tags(AREA_OR_POINT='Point',VERTICAL_DATUM=args.vertical_datum,REGION_ID=args.region_id)
 with rasterio.open(target.with_name('water-mask.tif'),'w',**{**profile,'dtype':'uint8','predictor':1}) as ds:ds.write(water[::-1],1);ds.update_tags(AREA_OR_POINT='Point',SEA_LEVEL_METRES=str(args.sea_level),WATER_DERIVATION=meta['waterDerivation'])
 print('Canonical region written',h.shape,float(h.min()),float(h.max()),'wet',float(water.mean()),flush=True)
 maps=bake_maps(h,water,s,args.maps,not args.no_bathymetry)
 maps['meshTests']=reconstruction_metrics(h,water,xmax-xmin)
 maps['sourceHeightSha256']=meta['heightSha256'];maps['sourceWaterSha256']=meta['waterSha256'];maps['generatedAtUTC']=time.strftime('%Y-%m-%dT%H:%M:%SZ',time.gmtime())
 (Path(args.maps)/'derivatives.json').write_text(json.dumps(maps,indent=2));print(json.dumps(maps['meshTests'],indent=2),flush=True)
 shutil.copy2(args.source_metadata,target.parent/'source-provenance.json')
if __name__=='__main__':main()
