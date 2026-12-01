using System.Collections.Generic;
using UnityEngine;
namespace CityForge.V5 {
public static class ForestCanopyMesh {
 public static Mesh Build(bool quality,int count=7,float overlap=1,float variation=.13f){
  var vertices=new List<Vector3>();var normals=new List<Vector3>();var uv=new List<Vector2>();var trunk=new List<int>();var crown=new List<int>();var cards=new List<int>();var rng=new System.Random(9127);
  float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
  // Short, simple tapered trunk. No hidden internal branches.
  int start=vertices.Count;for(int y=0;y<3;y++)for(int i=0;i<6;i++){float a=i*Mathf.PI/3,r=.26f*(1-y*.30f);vertices.Add(new Vector3(Mathf.Cos(a)*r,y*2.5f,Mathf.Sin(a)*r));uv.Add(new Vector2(i/6f,y*.6f));normals.Add(new Vector3(Mathf.Cos(a),.03f,Mathf.Sin(a)).normalized);}
  for(int y=0;y<2;y++)for(int i=0;i<6;i++){int a=start+y*6+i,b=start+y*6+(i+1)%6,c=a+6,d=b+6;trunk.AddRange(new[]{a,c,b,b,c,d});}
  var positions=new[]{new Vector3(-2.9f,8.0f,-.6f),new Vector3(2.65f,8.8f,-1.15f),new Vector3(.25f,8.6f,3.0f),new Vector3(-1.9f,10.1f,2.0f),new Vector3(1.7f,10.7f,1.4f),new Vector3(-.65f,11.9f,-1.0f),new Vector3(.8f,9.4f,-2.8f),new Vector3(-3.2f,9.5f,1.0f),new Vector3(2.8f,9.7f,2.0f)};
  int lon=quality?16:6,lat=quality?12:4;
  for(int l=0;l<Mathf.Clamp(count,5,9);l++){
   var centre=positions[l];centre.x/=overlap;centre.z/=overlap;var radius=new Vector3(Rand(2.45f,3.35f),Rand(2.4f,3.45f),Rand(2.35f,3.3f));float phase=Rand(0,6.28f),turn=Rand(0,360);var rot=Quaternion.Euler(Rand(-15,15),turn,Rand(-12,12));int first=vertices.Count;var offset=new Vector2(Rand(0,5),Rand(0,5));
   for(int y=0;y<=lat;y++)for(int x=0;x<=lon;x++){float theta=x/(float)lon*Mathf.PI*2,phi=y/(float)lat*Mathf.PI;var direction=new Vector3(Mathf.Sin(phi)*Mathf.Cos(theta),Mathf.Cos(phi),Mathf.Sin(phi)*Mathf.Sin(theta));float ripple=1+(quality?variation*1.7f:variation)*(Mathf.Sin(direction.x*9.1f+phase)*Mathf.Cos(direction.z*8.7f-phase)*.65f+Mathf.Sin(direction.y*10.3f+phase)*.35f);vertices.Add(centre+rot*Vector3.Scale(direction,radius)*ripple);normals.Add((rot*new Vector3(direction.x/radius.x,direction.y/radius.y,direction.z/radius.z)).normalized);uv.Add(new Vector2(x/(float)lon*2,y/(float)lat)+offset);}
   for(int y=0;y<lat;y++)for(int x=0;x<lon;x++){int a=first+y*(lon+1)+x,b=a+1,c=a+lon+1,d=c+1;if(y>0)crown.AddRange(new[]{a,b,c});if(y<lat-1)crown.AddRange(new[]{b,d,c});}
  }
  // Static tangent cards only at selected outer crown edges; no billboard facing.
  for(int i=0;i<12;i++){float angle=i*Mathf.PI*2/12+Rand(-.2f,.2f);var radial=new Vector3(Mathf.Cos(angle),0,Mathf.Sin(angle));float y=Rand(7.0f,14.0f);float radius=Mathf.Lerp(5.6f,2.0f,Mathf.Clamp01((y-10)/4));var centre=radial*(radius+Rand(-.6f,.6f))+Vector3.up*y;var right=Vector3.Cross(Vector3.up,radial).normalized*Rand(.8f,1.3f);var up=(Vector3.up*.6f-radial*.8f)*Rand(.9f,1.5f);int a=vertices.Count;vertices.AddRange(new[]{centre-right-up,centre+right-up,centre-right+up,centre+right+up});uv.AddRange(new[]{new Vector2(0,0),new Vector2(1,0),new Vector2(0,1),new Vector2(1,1)});for(int j=0;j<4;j++)normals.Add(radial);cards.AddRange(new[]{a,a+2,a+1,a+1,a+2,a+3});}
  var mesh=new Mesh{name=quality?"F01 quality volume":"F01 budget volume"};mesh.SetVertices(vertices);mesh.SetNormals(normals);mesh.SetUVs(0,uv);mesh.subMeshCount=3;mesh.SetTriangles(trunk,0);mesh.SetTriangles(crown,1);mesh.SetTriangles(cards,2);mesh.RecalculateTangents();mesh.RecalculateBounds();return mesh;
 }
}
}
