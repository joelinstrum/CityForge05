using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// Seeded woodland with measured dry-land canopy; private publisher assets stay unchanged.
public sealed class DistrictForestGrove:MonoBehaviour {
 readonly List<Renderer> trees=new List<Renderer>(),understory=new List<Renderer>();
 BayDistrictView district;Camera view;float nextCheck;VolumeProfile foliageProfile;
 public float CanopyCoverage{get;private set;}
 public int TreeCount{get;private set;}public int UnderstoryCount{get;private set;}
 public Vector3 Centre{get;private set;}
 public static DistrictForestGrove Plant(BayDistrictView owner,Terrain terrain,RegionalTerrainData data,RegionWindow window,int column,int row){
  if(column!=4||row!=3||(data.Metadata.sourceRegionId!="sf-bay-40km-v1"&&data.Metadata.regionId!="sf-bay-40km-v1"))return null;
  var p=Resources.Load<DistrictForestPalette>("Forest/DistrictForestPalette");if(p==null||p.mature==null||p.young==null)return null;
  var go=new GameObject("Forest Environment — district woodland");go.transform.SetParent(owner.transform,false);var g=go.AddComponent<DistrictForestGrove>();g.district=owner;g.Build(p,terrain,data,window);return g;
 }
 void Build(DistrictForestPalette p,Terrain terrain,RegionalTerrainData data,RegionWindow w){
  foliageProfile=ScriptableObject.CreateInstance<VolumeProfile>();foliageProfile.Add<DiffusionProfileList>(true).diffusionProfiles.Override(p.diffusionProfiles);var volume=gameObject.AddComponent<Volume>();gameObject.layer=29;volume.isGlobal=true;volume.priority=101;volume.sharedProfile=foliageProfile;
  var rng=new System.Random(p.seed);var cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");
  bool Suitable(Vector3 v){float x=v.x+w.widthMetres*.5f,z=v.z+w.depthMetres*.5f;if(x<15||z<15||x>w.widthMetres-15||z>w.depthMetres-15)return false;float h=data.Sample(w.originXMetres+x,w.originZMetres+z);if(h<data.Metadata.seaLevelMetres+.3f)return false;var weights=cover.Weights(data,w.originXMetres+x,w.originZMetres+z);return weights.Length<6||weights[4]+weights[5]<.02f;}
  // Four-metre ellipse-union samples count overlap once, and exclude tidal water.
  const float step=4;int nx=Mathf.CeilToInt(w.widthMetres/step),nz=Mathf.CeilToInt(w.depthMetres/step),dry=0,coveredCount=0;
  var land=new bool[nx*nz];var covered=new bool[nx*nz];
  for(int z=0;z<nz;z++)for(int x=0;x<nx;x++){bool isLand=data.TidalSignedDepth(w.originXMetres+(x+.5f)*step,w.originZMetres+(z+.5f)*step)<0&&data.Sample(w.originXMetres+(x+.5f)*step,w.originZMetres+(z+.5f)*step)>data.Metadata.seaLevelMetres;land[z*nx+x]=isLand;if(isLand)dry++;}
  var variants=p.canopyVariants!=null&&p.canopyVariants.Length>0?p.canopyVariants:new[]{p.mature,p.young};
  var crowns=new Bounds[variants.Length];
  for(int i=0;i<variants.Length;i++){var lod=variants[i].GetComponentInChildren<LODGroup>();var renderers=lod!=null?lod.GetLODs()[0].renderers:variants[i].GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);crowns[i]=bounds;}
  Centre=new Vector3(95,terrain.SampleHeight(new Vector3(95,0,-330))+terrain.transform.position.y,-330);
  var spacing=new HashSet<Vector2Int>();int target=Mathf.CeilToInt(dry*Mathf.Clamp(p.targetCanopy,0,.5f));
  for(int attempt=0;attempt<300000&&coveredCount<target;attempt++){
   var v=new Vector3((float)rng.NextDouble()*w.widthMetres-w.widthMetres*.5f,0,(float)rng.NextDouble()*w.depthMetres-w.depthMetres*.5f);
   // Broad woodland masses plus smaller irregular gaps, with sparse edge trees.
   float noise=Mathf.PerlinNoise((v.x+4096+p.seed)*.0027f,(v.z+4096)*.0027f)*.75f+Mathf.PerlinNoise((v.x+8192)*.011f,(v.z+8192)*.011f)*.25f;
   if(noise<.43f||!Suitable(v))continue;
   var cell=new Vector2Int(Mathf.FloorToInt(v.x/4),Mathf.FloorToInt(v.z/4));bool near=false;for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++)if(spacing.Contains(cell+new Vector2Int(dx,dz)))near=true;if(near)continue;
   int index=rng.Next(variants.Length);float scale=.9f+(float)rng.NextDouble()*.2f,yaw=(float)rng.NextDouble()*360,angle=yaw*Mathf.Deg2Rad;
   var crown=crowns[index];float rx=Mathf.Max(1,crown.extents.x*.9f*scale),rz=Mathf.Max(1,crown.extents.z*.9f*scale);
   Vector3 centre=v+Quaternion.Euler(0,yaw,0)*(crown.center*scale);float radius=Mathf.Max(rx,rz);
   int left=Mathf.Max(0,Mathf.FloorToInt((centre.x-radius+w.widthMetres*.5f)/step)),right=Mathf.Min(nx-1,Mathf.CeilToInt((centre.x+radius+w.widthMetres*.5f)/step)),low=Mathf.Max(0,Mathf.FloorToInt((centre.z-radius+w.depthMetres*.5f)/step)),high=Mathf.Min(nz-1,Mathf.CeilToInt((centre.z+radius+w.depthMetres*.5f)/step));
   int added=0;for(int z=low;z<=high;z++)for(int x=left;x<=right;x++){float dx=(x+.5f)*step-w.widthMetres*.5f-centre.x,dz=(z+.5f)*step-w.depthMetres*.5f-centre.z;float u=(dx*Mathf.Cos(angle)-dz*Mathf.Sin(angle))/rx,t=(dx*Mathf.Sin(angle)+dz*Mathf.Cos(angle))/rz;int k=z*nx+x;if(u*u+t*t<=1&&land[k]&&!covered[k]){covered[k]=true;added++;}}
   if(added==0)continue;coveredCount+=added;spacing.Add(cell);Place(variants[index],v,scale,yaw,true,terrain);TreeCount++;
  }
  CanopyCoverage=dry>0?coveredCount/(float)dry:0;
  // Preserve the localized small understory pilot without district-wide fern overdraw.
  for(int i=0;i<p.saplingCount+p.fernCount;i++){var v=Centre+new Vector3(((float)rng.NextDouble()*2-1)*p.radiusMetres,0,((float)rng.NextDouble()*2-1)*p.radiusMetres);if(!Suitable(v))continue;var prefab=i<p.saplingCount?p.sapling:p.ferns[i%p.ferns.Length];Place(prefab,v,.85f+(float)rng.NextDouble()*.3f,(float)rng.NextDouble()*360,false,terrain);UnderstoryCount++;}
  Debug.Log($"District woodland: {TreeCount} trees, {CanopyCoverage:P2} estimated dry-land canopy, {variants.Length} variants.");
 }
 void Place(GameObject prefab,Vector3 v,float scale,float yaw,bool tree,Terrain terrain){
  v.y=terrain.SampleHeight(v)+terrain.transform.position.y;var obj=Instantiate(prefab,transform);obj.transform.SetPositionAndRotation(v,Quaternion.Euler(0,yaw,0));obj.transform.localScale*=scale;
  foreach(var tr in obj.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=29;
  foreach(var lod in obj.GetComponentsInChildren<LODGroup>()){var levels=lod.GetLODs();for(int l=0;l<levels.Length;l++)levels[l].screenRelativeTransitionHeight=Mathf.Exp(Mathf.Lerp(Mathf.Log(.12f),Mathf.Log(.001f),l/(float)Mathf.Max(1,levels.Length-1)));lod.SetLODs(levels);}
  foreach(var renderer in obj.GetComponentsInChildren<Renderer>()){renderer.receiveShadows=true;(tree?trees:understory).Add(renderer);}

 }
 void OnDestroy(){if(foliageProfile!=null)Destroy(foliageProfile);}
 void Update(){if(Time.unscaledTime<nextCheck)return;nextCheck=Time.unscaledTime+.25f;if(view==null)view=GetComponentInParent<BayDistrictView>().GetComponentInChildren<Camera>();if(view==null)return;bool close=district.ZoomLevel>=4;foreach(var r in trees)if(r!=null)r.shadowCastingMode=close?ShadowCastingMode.On:ShadowCastingMode.Off;foreach(var r in understory)if(r!=null){r.enabled=close&&(r.bounds.center-view.transform.position).sqrMagnitude<180*180;r.shadowCastingMode=district.ZoomLevel>=5?ShadowCastingMode.On:ShadowCastingMode.Off;}}
}
}
