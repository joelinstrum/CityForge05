using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
namespace CityForge.V5 {
// Screen-space complement of the flat region guide; never changes world materials.
[RequireComponent(typeof(CanvasRenderer))]
public sealed class RegionOutsideFade : MaskableGraphic {
 readonly Vector2[] quad=new Vector2[4];
 float opacity;
 readonly List<Vector2> polygonA=new List<Vector2>(12),polygonB=new List<Vector2>(12),outsidePolygon=new List<Vector2>(12);
 public void SetRegion(Vector2[] corners,float alpha){
  bool dirty=Mathf.Abs(opacity-alpha)>.0001f;opacity=alpha;
  for(int i=0;i<4;i++){dirty|=(quad[i]-corners[i]).sqrMagnitude>.0001f;quad[i]=corners[i];}
  if(dirty)SetVerticesDirty();
 }
 static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
 static void Clip(List<Vector2> polygon,List<Vector2> result,Vector2 a,Vector2 b,float orientation,bool inside){
  result.Clear();if(polygon.Count==0)return;
  Vector2 previous=polygon[polygon.Count-1];float prior=Cross(b-a,previous-a)*orientation;bool previousIn=inside?prior>=0:prior<=0;
  foreach(var current in polygon){float distance=Cross(b-a,current-a)*orientation;bool currentIn=inside?distance>=0:distance<=0;
   if(currentIn!=previousIn){float t=prior/(prior-distance);result.Add(Vector2.LerpUnclamped(previous,current,t));}
   if(currentIn)result.Add(current);previous=current;prior=distance;previousIn=currentIn;
  }
 }
 protected override void OnPopulateMesh(VertexHelper vh){
  vh.Clear();if(opacity<=.0001f)return;var r=rectTransform.rect;
  var remaining=polygonA;var next=polygonB;remaining.Clear();
  remaining.Add(new Vector2(r.xMin,r.yMin));remaining.Add(new Vector2(r.xMax,r.yMin));remaining.Add(new Vector2(r.xMax,r.yMax));remaining.Add(new Vector2(r.xMin,r.yMax));
  float area=0;for(int i=0;i<4;i++)area+=Cross(quad[i],quad[(i+1)%4]);float orientation=area>=0?1:-1;
  Color tint=new Color(.015f,.025f,.035f,opacity);
  for(int edge=0;edge<4&&remaining.Count>0;edge++){
   var outside=outsidePolygon;Clip(remaining,outside,quad[edge],quad[(edge+1)%4],orientation,false);
   int start=vh.currentVertCount;foreach(var p in outside)vh.AddVert(p,tint,Vector2.zero);
   for(int i=1;i<outside.Count-1;i++)vh.AddTriangle(start,start+i,start+i+1);
   Clip(remaining,next,quad[edge],quad[(edge+1)%4],orientation,true);var swap=remaining;remaining=next;next=swap;
  }
 }
}
}
