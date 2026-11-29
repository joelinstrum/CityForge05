#!/usr/bin/env python3
"""Partition an immutable canonical height field at physical district boundaries.
No geographical generator, raster reprojection or elevation rewrite is performed.
"""
import argparse,hashlib,json,shutil
from pathlib import Path
import numpy as np

def digest(path):
 h=hashlib.sha256()
 with Path(path).open('rb') as stream:
  for block in iter(lambda:stream.read(1048576),b''):h.update(block)
 return h.hexdigest()

def partition(source,output,district_size=1000,district_samples=257):
 source=Path(source);output=Path(output)
 if output.exists():raise ValueError('Choose a new immutable region version/output folder')
 m=json.loads((source/'region.json').read_text());n=m['samples']
 if m['widthMetres']!=m['depthMetres']:raise ValueError('Square regions required')
 g=round(m['widthMetres']/district_size)
 if g<1 or abs(g*district_size-m['widthMetres'])>.001:raise ValueError('District size must exactly divide the region extent')
 if district_samples<33 or (district_samples-1)&(district_samples-2):raise ValueError('District nodes must be a Unity-compatible power of two plus one')
 for filename,key in [(m['heightFile'],'heightSha256'),(m['waterFile'],'waterSha256')]:
  if digest(source/filename)!=m[key]:raise ValueError('Source integrity failure')
 h=np.fromfile(source/m['heightFile'],'<f4').reshape(n,n);water=np.fromfile(source/m['waterFile'],'u1').reshape(n,n)
 spacing=np.float32(m['sampleSpacingMetres']);offset=np.arange(district_samples,dtype=np.float32)*np.float32(district_size/(district_samples-1));windows=[];north=[None]*g;seams=0
 for row in range(g):
  east=None
  for col in range(g):
   xx=(np.float32(col*district_size)+offset)/spacing;zz=(np.float32(row*district_size)+offset)/spacing
   xi=np.minimum(xx.astype(int),n-2);zi=np.minimum(zz.astype(int),n-2);tx=(xx-xi).astype('f4')[None,:];tz=(zz-zi).astype('f4')[:,None]
   a=h[zi[:,None],xi[None,:]];b=h[zi[:,None],xi[None,:]+1];c=h[zi[:,None]+1,xi[None,:]];d=h[zi[:,None]+1,xi[None,:]+1]
   # Match the runtime: explicit double interpolation, rounding each lerp to Float32.
   lo=(a.astype('f8')+(b.astype('f8')-a.astype('f8'))*tx).astype('f4')
   hi=(c.astype('f8')+(d.astype('f8')-c.astype('f8'))*tx).astype('f4')
   heights=np.ascontiguousarray((lo.astype('f8')+(hi.astype('f8')-lo.astype('f8'))*tz).astype('<f4'))
   mask=np.ascontiguousarray(water[np.clip(np.rint(zz).astype(int),0,n-1)[:,None],np.clip(np.rint(xx).astype(int),0,n-1)[None,:]])
   if east is not None:
    assert np.array_equal(east[0],heights[:,0]) and np.array_equal(east[1],mask[:,0]);seams+=1
   if north[col] is not None:
    assert np.array_equal(north[col][0],heights[0,:]) and np.array_equal(north[col][1],mask[0,:]);seams+=1
   east=(heights[:,-1].copy(),mask[:,-1].copy());north[col]=(heights[-1,:].copy(),mask[-1,:].copy())
   windows.append(dict(column=col,row=row,startX=int(xi[0]),startZ=int(zi[0]),originXMetres=col*district_size,originZMetres=row*district_size,resampled=True,samples=district_samples,widthMetres=district_size,depthMetres=district_size,heightSha256=hashlib.sha256(heights.tobytes()).hexdigest(),waterSha256=hashlib.sha256(mask.tobytes()).hexdigest()))
 m['parentHeightSha256']=m['heightSha256']
 m.update(schemaVersion=2,regionId=output.name,parentRegionId=m['regionId'],districtGrid=g,districts=windows,districtSampling='Float32 coordinates; explicit double bilinear lerps rounded to Float32; nearest canonical water nodes; unchanged authoritative arrays',districtSamples=district_samples)
 output.mkdir(parents=True)
 for filename in (m['heightFile'],m['waterFile']):shutil.copy2(source/filename,output/filename)
 (output/'region.json').write_text(json.dumps(m,indent=2))
 print(f'{g*g} districts; {seams} identical height/water edges; source arrays unchanged')
 return m

if __name__=='__main__':
 ap=argparse.ArgumentParser();ap.add_argument('--input',required=True);ap.add_argument('--output',required=True);ap.add_argument('--district-size',type=float,default=1000);ap.add_argument('--district-samples',type=int,default=257);args=ap.parse_args();partition(args.input,args.output,args.district_size,args.district_samples)
