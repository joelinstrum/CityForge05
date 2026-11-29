import requests,json,hashlib,time
from pathlib import Path
from pyproj import Transformer
import argparse
ap=argparse.ArgumentParser();ap.add_argument('--output',required=True);args=ap.parse_args()
out=Path(args.output);out.mkdir(parents=True,exist_ok=True)
url='https://gis.ngdc.noaa.gov/arcgis/rest/services/DEM_mosaics/DEM_all/ImageServer'
transform=Transformer.from_crs(4326,32610,always_xy=True)
x,y=transform.transform(-122.38,37.83)
x=round(x/10)*10;y=round(y/10)*10
n=4097;spacing=40000/(n-1)
bounds=[x-20000,y-20000,x+20000,y+20000]
bbox=[bounds[0]-spacing/2,bounds[1]-spacing/2,bounds[2]+spacing/2,bounds[3]+spacing/2]
params={'f':'json','bbox':','.join(map(str,bbox)),'bboxSR':32610,'imageSR':32610,'size':f'{n},{n}','format':'tiff','pixelType':'F32','interpolation':'RSP_BilinearInterpolation','compression':'LZ77','adjustAspectRatio':'false','mosaicRule':json.dumps({'mosaicMethod':'esriMosaicLockRaster','lockRasterIds':[122],'mosaicOperation':'MT_FIRST'})}
print('Requesting NOAA MHW DEM 417; UTM',bounds,'spacing',spacing,flush=True)
s=requests.Session();r=s.get(url+'/exportImage',params=params,timeout=90);r.raise_for_status();j=r.json();(out/'export-response.json').write_text(json.dumps(j,indent=2))
if 'error' in j:raise RuntimeError(j['error'])
print('Export ready',j.get('width'),j.get('height'),j.get('href'),flush=True)
r=s.get(j['href'],timeout=90,stream=True);r.raise_for_status();p=out/'noaa-sf-bay-mhw-40km-f32.tif'
with p.open('wb') as f:
 for chunk in r.iter_content(1024*1024):f.write(chunk)
metadata={'service':url,'provider':'NOAA NCEI','catalogObjectId':122,'demId':417,'datasetName':'san_francisco_bay_ca_mhw','verticalDatum':'MHW','elevationUnits':'metres','nativeResolutionArcSeconds':1/3,'nativeResolutionApproxMetres':10,'datasetDate':'2010-07-20','horizontalCRS':'EPSG:32610','centreLonLat':[-122.38,37.83],'centreProjected':[x,y],'nodeBounds':bounds,'nodeResolution':n,'spacingMetres':spacing,'requestParameters':params,'response':j,'sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'bytes':p.stat().st_size,'fetchedAtUTC':time.strftime('%Y-%m-%dT%H:%M:%SZ',time.gmtime())}
(out/'source-provenance.json').write_text(json.dumps(metadata,indent=2))
import rasterio,numpy as np
with rasterio.open(p) as ds:
 a=ds.read(1,masked=True);print('Downloaded',p.stat().st_size,'bytes; CRS',ds.crs,'transform',ds.transform,'dtype',a.dtype,'valid',a.count(),'range',float(a.min()),float(a.max()),'shape',a.shape,flush=True)
 assert a.shape==(n,n) and a.count()==n*n,'DEM has missing cells'
 assert a.min()<0 and a.max()>500,'Unexpected raw elevation range'
