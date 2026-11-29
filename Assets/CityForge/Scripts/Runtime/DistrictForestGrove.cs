using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// A deliberately localized, repeatable visual test; not district-wide forest generation.
public sealed class DistrictForestGrove:MonoBehaviour {
 readonly List<Renderer> trees=new List<Renderer>(),understory=new List<Renderer>();
 BayDistrictView district;Camera view;float nextCheck;VolumeProfile foliageProfile;
 public int TreeCount{get;private set;}public int UnderstoryCount{get;private set;}
 public Vector3 Centre{get;private set;}
 public static DistrictForestGrove Plant(BayDistrictView owner,Terrain terrain,RegionalTerrainData data,RegionWindow window,int column,int row){
  if(column!=4||row!=3)return null;
  var p=Resources.Load<DistrictForestPalette>("Forest/DistrictForestPalette");if(p==null||p.mature==null||p.young==null)return null;
  var go=new GameObject("Forest Environment — pilot grove");go.transform.SetParent(owner.transform,false);var g=go.AddComponent<DistrictForestGrove>();g.district=owner;g.Build(p,terrain,data,window);return g;
 }
 void Build(DistrictForestPalette p,Terrain terrain,RegionalTerrainData data,RegionWindow w){
  foliageProfile=ScriptableObject.CreateInstance<VolumeProfile>();foliageProfile.Add<DiffusionProfileList>(true).diffusionProfiles.Override(p.diffusionProfiles);var volume=gameObject.AddComponent<Volume>();gameObject.layer=29;volume.isGlobal=true;volume.priority=101;volume.sharedProfile=foliageProfile;
  var rng=new System.Random(p.seed);var cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");
  bool Suitable(Vector3 v){float x=v.x+w.widthMetres*.5f,z=v.z+w.depthMetres*.5f;if(x<100||z<100||x>w.widthMetres-100||z>w.depthMetres-100)return false;float h=data.Sample(w.originXMetres+x,w.originZMetres+z);if(h<data.Metadata.seaLevelMetres+.3f)return false;var weights=cover.Weights(data,w.originXMetres+x,w.originZMetres+z);return weights.Length<6||weights[4]+weights[5]<.02f;}
  var centre=new Vector3(95,0,-330);if(!Suitable(centre)){bool found=false;for(int ring=1;ring<12&&!found;ring++)for(int a=0;a<16;a++){var v=centre+Quaternion.Euler(0,a*22.5f,0)*Vector3.forward*ring*25;if(Suitable(v)){centre=v;found=true;break;}}if(!found)return;}
  centre.y=terrain.SampleHeight(centre)+terrain.transform.position.y;Centre=centre;
  var planted=new List<Vector3>();int total=p.treeCount+p.saplingCount+p.fernCount;
  for(int i=0;i<total;i++){bool tree=i<p.treeCount,sapling=!tree&&i<p.treeCount+p.saplingCount;GameObject prefab=tree?(i%3==0?p.mature:p.young):sapling?p.sapling:p.ferns[i%p.ferns.Length];if(prefab==null)continue;
   for(int attempt=0;attempt<50;attempt++){float angle=(float)rng.NextDouble()*Mathf.PI*2,r=Mathf.Sqrt((float)rng.NextDouble())*p.radiusMetres;var v=centre+new Vector3(Mathf.Cos(angle)*r,0,Mathf.Sin(angle)*r*.8f);if(!Suitable(v))continue;bool crowded=false;if(tree){foreach(var old in planted)if((old-v).sqrMagnitude<64){crowded=true;break;}}if(crowded)continue;
    v.y=terrain.SampleHeight(v)+terrain.transform.position.y;var obj=Instantiate(prefab,transform);obj.transform.position=v;obj.transform.rotation=Quaternion.Euler(0,(float)rng.NextDouble()*360,0);obj.transform.localScale*=tree?.9f+(float)rng.NextDouble()*.2f:.85f+(float)rng.NextDouble()*.3f;
    foreach(var tr in obj.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=29;
    foreach(var lod in obj.GetComponentsInChildren<LODGroup>()){var levels=lod.GetLODs();for(int l=0;l<levels.Length;l++)levels[l].screenRelativeTransitionHeight=Mathf.Exp(Mathf.Lerp(Mathf.Log(.12f),Mathf.Log(.001f),l/(float)Mathf.Max(1,levels.Length-1)));lod.SetLODs(levels);}
    foreach(var renderer in obj.GetComponentsInChildren<Renderer>()){renderer.receiveShadows=true;(tree?trees:understory).Add(renderer);}if(tree){planted.Add(v);TreeCount++;}else UnderstoryCount++;break;
   }
  }
 }
 void OnDestroy(){if(foliageProfile!=null)Destroy(foliageProfile);}
 void Update(){if(Time.unscaledTime<nextCheck)return;nextCheck=Time.unscaledTime+.25f;if(view==null)view=GetComponentInParent<BayDistrictView>().GetComponentInChildren<Camera>();if(view==null)return;bool close=district.ZoomLevel>=4;foreach(var r in trees)if(r!=null)r.shadowCastingMode=close?ShadowCastingMode.On:ShadowCastingMode.Off;foreach(var r in understory)if(r!=null){r.enabled=close&&(r.bounds.center-view.transform.position).sqrMagnitude<180*180;r.shadowCastingMode=district.ZoomLevel>=5?ShadowCastingMode.On:ShadowCastingMode.Off;}}
}
}
