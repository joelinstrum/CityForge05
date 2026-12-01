using UnityEngine;
namespace CityForge.V5 {
// Reusable ground palette and a first source-anchored placement, independent of geography.
public sealed class PatchyTerrainFamily:ScriptableObject {
 public TerrainLayer[] layers;
 public string sourceRegionId="nyc-lower-manhattan-40km-v1";
 public double centreEasting=583630,centreNorthing=4507040;
 public float spanMetres=800,widthMetres=260,edgeBlendMetres=70,angleDegrees=22,strength=.95f;
 public bool Matches(RegionalTerrainData data)=>layers!=null&&layers.Length==2&&sourceRegionId==(data.Metadata.isSourceView?data.Metadata.sourceRegionId:data.Metadata.regionId);
 public float Influence(RegionalTerrainData data,double x,double z){if(!Matches(data))return 0;float dx=(float)(data.Metadata.originEasting+x-centreEasting),dz=(float)(data.Metadata.originNorthing+z-centreNorthing),a=angleDegrees*Mathf.Deg2Rad;
  float u=dx*Mathf.Cos(a)-dz*Mathf.Sin(a),v=dx*Mathf.Sin(a)+dz*Mathf.Cos(a);
  // Rounded, gently warped arms keep the requested cross broad and organic.
  float warp=(Mathf.PerlinNoise((u+4100)/135,(v+7300)/135)-.5f)*42;u+=warp;v+=(Mathf.PerlinNoise((u+9200)/155,(v+3700)/155)-.5f)*42;
  float Box(float px,float pz,float hx,float hz){var q=new Vector2(Mathf.Abs(px)-hx,Mathf.Abs(pz)-hz);return Vector2.Max(q,Vector2.zero).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0);}
  float distance=Mathf.Min(Box(u,v,spanMetres*.5f,widthMetres*.5f),Box(u,v,widthMetres*.5f,spanMetres*.5f));
  return strength*(1-Mathf.SmoothStep(0,1,(distance+edgeBlendMetres*.5f)/edgeBlendMetres));
 }
 public float SoilBlend(RegionalTerrainData data,double x,double z){float sx=(float)(data.Metadata.originEasting+x-centreEasting),sz=(float)(data.Metadata.originNorthing+z-centreNorthing);float n=Mathf.PerlinNoise((sx+5300)/95,(sz+8900)/95);return Mathf.SmoothStep(0,1,(n-.30f)/.40f);}
}
}
