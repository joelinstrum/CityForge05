using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// Decorative source-data context only. No colliders, vegetation, saved state or new geography.
public sealed class DistrictSurroundings:MonoBehaviour {
 readonly List<Mesh> meshes=new List<Mesh>();Material material;Texture2D atlas;
 public int TriangleCount{get;private set;}
 public static DistrictSurroundings Build(BayDistrictView owner,Terrain terrain,RegionalTerrainData selected,RegionWindow w){
  var go=new GameObject("Surrounding Bay — low detail scenery");go.layer=29;go.transform.SetParent(owner.transform,false);var context=go.AddComponent<DistrictSurroundings>();context.Create(terrain,selected,w);return context;
 }
 void Create(Terrain terrain,RegionalTerrainData selected,RegionWindow w){
  var source=RegionalTerrainData.SelectionSource;var m=source.Metadata;
  float ox=selected.Metadata.sourceOffsetXMetres+w.originXMetres,oz=selected.Metadata.sourceOffsetZMetres+w.originZMetres;
  float width=w.widthMetres,depth=w.depthMetres;const int radius=6;float xmin=-radius*width-width*.5f,zmin=-radius*depth-depth*.5f,extentX=(radius*2+1)*width,extentZ=(radius*2+1)*depth;
  var cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");var colors=new Color[6];for(int i=0;i<6;i++){var layer=i<4?cover.layers[i]:cover.shorelineLayers[i-4];colors[i]=Average(layer.diffuseTexture)*cover.albedoScale;colors[i].a=1;}
  Color grass=(colors[0]+colors[1]+colors[2]+colors[3])*.25f;grass.a=1;
  const int size=1024;atlas=new Texture2D(size,size,TextureFormat.RGBA32,true,false){name="Low detail Bay albedo and horizon fade",wrapMode=TextureWrapMode.Clamp};var pixels=new Color[size*size];
  for(int z=0;z<size;z++)for(int x=0;x<size;x++){
   float lx=xmin+x/(float)(size-1)*extentX,lz=zmin+z/(float)(size-1)*extentZ,sx=ox+lx+width*.5f,sz=oz+lz+depth*.5f;
   float h=source.Sample(sx,sz),wet=source.TidalSignedDepth(sx,sz);Color c;
   if(wet>=0){c=colors[5];}
   else {float shore=0;if(h<m.seaLevelMetres+7){bool near=source.TidalSignedDepth(sx-32,sz)>=0||source.TidalSignedDepth(sx+32,sz)>=0||source.TidalSignedDepth(sx,sz-32)>=0||source.TidalSignedDepth(sx,sz+32)>=0;shore=near?1-Mathf.SmoothStep(0,1,Mathf.Max(0,h-m.seaLevelMetres)/7):0;}c=Color.Lerp(grass*(.94f+.12f*Mathf.PerlinNoise(sx*.001f,sz*.001f)),colors[4],shore);}
   float distance=Mathf.Max(Mathf.Abs(lx)-width*.5f,Mathf.Abs(lz)-depth*.5f);
   float border=Mathf.Min(Mathf.Min(sx,m.widthMetres-sx),Mathf.Min(sz,m.depthMetres-sz));
   c.a=(1-Mathf.SmoothStep(0,1,(distance-2500)/8500))*Mathf.SmoothStep(0,1,border/1500);pixels[z*size+x]=c;
  }
  atlas.SetPixels(pixels);atlas.Apply(true,true);
  material=new Material(Shader.Find("HDRP/Lit")){name="Surrounding terrain — soft horizon fade"};material.SetTexture("_BaseColorMap",atlas);material.SetColor("_BaseColor",Color.white);material.SetFloat("_Smoothness",0);material.SetFloat("_Metallic",0);material.SetFloat("_EnableBlendModePreserveSpecularLighting",0);material.SetFloat("_TransparentZWrite",1);HDMaterial.SetSurfaceType(material,true);HDMaterial.SetRenderingPass(material,HDMaterial.RenderingPass.BeforeRefraction);HDMaterial.ValidateMaterial(material);
  for(int tz=-radius;tz<=radius;tz++)for(int tx=-radius;tx<=radius;tx++){
   if(tx==0&&tz==0)continue;float left=tx*width-width*.5f,bottom=tz*depth-depth*.5f;
   if(ox+left+width*.5f<0||oz+bottom+depth*.5f<0||ox+left+width*1.5f>m.widthMetres||oz+bottom+depth*1.5f>m.depthMetres)continue;
   int n=Mathf.Max(Mathf.Abs(tx),Mathf.Abs(tz))==1?65:17;var vertices=new Vector3[n*n];var uv=new Vector2[n*n];var normals=new Vector3[n*n];var indices=new int[(n-1)*(n-1)*6];
   float Height(float sx,float sz)=>source.Sample(sx,sz);
   for(int z=0;z<n;z++)for(int x=0;x<n;x++){float lx=left+x*width/(n-1),lz=bottom+z*depth/(n-1),sx=ox+lx+width*.5f,sz=oz+lz+depth*.5f;int i=z*n+x;vertices[i]=new Vector3(lx,Height(sx,sz),lz);uv[i]=new Vector2((lx-xmin)/extentX,(lz-zmin)/extentZ);float step=8;normals[i]=new Vector3(Height(sx-step,sz)-Height(sx+step,sz),step*2,Height(sx,sz-step)-Height(sx,sz+step)).normalized;}
   int k=0;for(int z=0;z<n-1;z++)for(int x=0;x<n-1;x++){int i=z*n+x;indices[k++]=i;indices[k++]=i+n;indices[k++]=i+1;indices[k++]=i+1;indices[k++]=i+n;indices[k++]=i+n+1;}
   Add("Source scenery "+tx+","+tz,vertices,uv,normals,indices);
  }
  // Fine skirts seal the detailed boundary against the coarser context samples.
  for(int edge=0;edge<4;edge++){int n=w.samples;var v=new Vector3[n*2];var uv=new Vector2[n*2];var normals=new Vector3[n*2];var indices=new int[(n-1)*6];for(int i=0;i<n;i++){float t=i/(float)(n-1);var point=edge==0?new Vector3(-width*.5f,0,(t-.5f)*depth):edge==1?new Vector3(width*.5f,0,(.5f-t)*depth):edge==2?new Vector3((.5f-t)*width,0,-depth*.5f):new Vector3((t-.5f)*width,0,depth*.5f);point.y=terrain.SampleHeight(point)+terrain.transform.position.y;for(int j=0;j<2;j++){v[i*2+j]=point+Vector3.down*j*12;uv[i*2+j]=new Vector2((point.x-xmin)/extentX,(point.z-zmin)/extentZ);normals[i*2+j]=Vector3.up;}if(i<n-1){int k=i*6,a=i*2;indices[k]=a;indices[k+1]=a+1;indices[k+2]=a+2;indices[k+3]=a+2;indices[k+4]=a+1;indices[k+5]=a+3;}}Add("Detailed boundary seal "+edge,v,uv,normals,indices);}
  Debug.Log($"Bay surrounding scenery: {meshes.Count} meshes, {TriangleCount} triangles; no vegetation or shadows.");
 }
 static Color Average(Texture texture){var previous=RenderTexture.active;var rt=RenderTexture.GetTemporary(16,16,0,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB);Graphics.Blit(texture,rt);RenderTexture.active=rt;var image=new Texture2D(16,16,TextureFormat.RGBA32,false,false);image.ReadPixels(new Rect(0,0,16,16),0,0);image.Apply();Color average=Color.clear;foreach(var c in image.GetPixels())average+=c;Destroy(image);RenderTexture.active=previous;RenderTexture.ReleaseTemporary(rt);return average/256;}
 void Add(string label,Vector3[] v,Vector2[] uv,Vector3[] normals,int[] indices){var mesh=new Mesh{name=label};mesh.vertices=v;mesh.uv=uv;mesh.normals=normals;mesh.triangles=indices;mesh.RecalculateBounds();meshes.Add(mesh);TriangleCount+=indices.Length/3;var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));go.layer=29;go.transform.SetParent(transform,false);go.GetComponent<MeshFilter>().sharedMesh=mesh;var r=go.GetComponent<MeshRenderer>();r.sharedMaterial=material;r.shadowCastingMode=ShadowCastingMode.Off;r.receiveShadows=false;r.lightProbeUsage=LightProbeUsage.Off;r.reflectionProbeUsage=ReflectionProbeUsage.Off;}
 void OnDestroy(){foreach(var mesh in meshes)if(mesh!=null)Destroy(mesh);if(material!=null)Destroy(material);if(atlas!=null)Destroy(atlas);}
}
}
