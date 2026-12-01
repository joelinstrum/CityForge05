using System.Collections.Generic;
using UnityEngine;
namespace CityForge.V5 {
// F01-B is independent of the preserved F01 generator and meshes.
public static class ForestCanopyHybridMesh {
 public static Mesh Build(int cardCount=40){
  var v=new List<Vector3>();var n=new List<Vector3>();var uv=new List<Vector2>();var tri=new List<int>[6];for(int i=0;i<6;i++)tri[i]=new List<int>();var rng=new System.Random(9127);
  float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
  for(int y=0;y<3;y++)for(int x=0;x<6;x++){float a=x*Mathf.PI/3,r=.26f*(1-y*.3f);v.Add(new Vector3(Mathf.Cos(a)*r,y*2.5f,Mathf.Sin(a)*r));n.Add(new Vector3(Mathf.Cos(a),.03f,Mathf.Sin(a)).normalized);uv.Add(new Vector2(x/6f,y*.6f));}
  for(int y=0;y<2;y++)for(int x=0;x<6;x++){int a=y*6+x,b=y*6+(x+1)%6,c=a+6,d=b+6;tri[0].AddRange(new[]{a,c,b,b,c,d});}
  var centres=new[]{new Vector3(-2.9f,8,-.6f),new Vector3(2.65f,8.8f,-1.15f),new Vector3(.25f,8.6f,3),new Vector3(-1.9f,10.1f,2),new Vector3(1.7f,10.7f,1.4f),new Vector3(-.65f,11.9f,-1),new Vector3(.8f,9.4f,-2.8f)};
  var radii=new Vector3[7];var rotations=new Quaternion[7];
  for(int l=0;l<7;l++){
   centres[l]=new Vector3(centres[l].x/1.15f,centres[l].y,centres[l].z/1.15f);
   radii[l]=new Vector3(Rand(2.45f,3.35f),Rand(2.4f,3.45f),Rand(2.35f,3.3f));float phase=Rand(0,6.28f);rotations[l]=Quaternion.Euler(Rand(-12,12),Rand(0,360),Rand(-10,10));var offset=new Vector2(Rand(0,1),Rand(0,1));int first=v.Count;
   // Low-frequency, restrained asymmetry avoids the baseline's pointed ripple.
   for(int y=0;y<=6;y++)for(int x=0;x<=8;x++){float theta=x/8f*Mathf.PI*2,phi=y/6f*Mathf.PI;var dir=new Vector3(Mathf.Sin(phi)*Mathf.Cos(theta),Mathf.Cos(phi),Mathf.Sin(phi)*Mathf.Sin(theta));float ripple=1+.045f*Mathf.Sin(dir.x*2.7f+phase)*Mathf.Cos(dir.z*2.4f-phase);v.Add(centres[l]+rotations[l]*Vector3.Scale(dir,radii[l])*ripple);n.Add((rotations[l]*new Vector3(dir.x/radii[l].x,dir.y/radii[l].y,dir.z/radii[l].z)).normalized);uv.Add(new Vector2(x/8f,y/6f)+offset);}
   for(int y=0;y<6;y++)for(int x=0;x<8;x++){int a=first+y*9+x,b=a+1,c=a+9,d=c+1;if(y>0)tri[1+l%3].AddRange(new[]{a,b,c});if(y<5)tri[1+l%3].AddRange(new[]{b,d,c});}
  }
  // Pick exposed surfaces of actual lobes. Centres sit slightly inside the volume,
  // so the lower foliage is occluded by the core instead of appearing detached.
  int added=0;for(int attempt=0;attempt<2000&&added<cardCount;attempt++){
   int l=attempt%7;float az=Rand(0,Mathf.PI*2),vertical=Rand(-.25f,1);var dir=new Vector3(Mathf.Sqrt(1-vertical*vertical)*Mathf.Cos(az),vertical,Mathf.Sqrt(1-vertical*vertical)*Mathf.Sin(az));var surface=centres[l]+rotations[l]*Vector3.Scale(dir,radii[l]);bool hidden=false;
   for(int j=0;j<7;j++){if(j==l)continue;var q=Quaternion.Inverse(rotations[j])*(surface-centres[j]);q=new Vector3(q.x/radii[j].x,q.y/radii[j].y,q.z/radii[j].z);if(q.sqrMagnitude<.88f){hidden=true;break;}}if(hidden)continue;
   var normal=(rotations[l]*new Vector3(dir.x/radii[l].x,dir.y/radii[l].y,dir.z/radii[l].z)).normalized;var centre=surface-normal*.06f;
   var tangent=Vector3.Cross(Mathf.Abs(normal.y)>.85f?Vector3.forward:Vector3.up,normal).normalized;
   tangent=Quaternion.AngleAxis(Rand(-50,50),normal)*tangent;normal=Quaternion.AngleAxis(Rand(-38,38),tangent)*normal;var up=Vector3.Cross(normal,tangent).normalized;
   float half=Rand(.85f,1.35f);var right=tangent*half;up*=half*Rand(.85f,1.15f);int start=v.Count;v.AddRange(new[]{centre-right-up,centre+right-up,centre-right+up,centre+right+up});for(int j=0;j<4;j++)n.Add(normal);uv.AddRange(new[]{Vector2.zero,Vector2.right,Vector2.up,Vector2.one});tri[4+added%2].AddRange(new[]{start,start+1,start+2,start+1,start+3,start+2});added++;
  }
  var mesh=new Mesh{name="F01-B integrated rounded canopy"};mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetUVs(0,uv);mesh.subMeshCount=6;for(int i=0;i<6;i++)mesh.SetTriangles(tri[i],i);mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
 }
}
}
