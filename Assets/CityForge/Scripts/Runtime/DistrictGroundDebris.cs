using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// Bounded native decal pool; seeded ground positions do not slide with the camera.
public sealed class DistrictGroundDebris:MonoBehaviour {
 BayDistrictView owner;Terrain terrain;RegionalTerrainData data;RegionWindow window;GroundDebrisPalette palette;TerrainCoverProfile cover;
 readonly Dictionary<Vector2Int,DecalProjector> active=new Dictionary<Vector2Int,DecalProjector>();
 readonly Stack<DecalProjector> free=new Stack<DecalProjector>();readonly List<Vector2Int> candidates=new List<Vector2Int>(),remove=new List<Vector2Int>();readonly HashSet<Vector2Int> wanted=new HashSet<Vector2Int>();
 Vector2Int lastCell=new Vector2Int(int.MinValue,int.MinValue);int lastZoom=-1;float fade,nextCheck;bool visible;
 public int ActiveCount=>visible?active.Count:0;public int AllocatedCount{get;private set;}public float Opacity=>fade;
 public static void Attach(BayDistrictView owner,Terrain terrain,RegionalTerrainData data,RegionWindow window){var p=Resources.Load<GroundDebrisPalette>("GroundDebris/Palette");if(p==null||p.materials==null||p.materials.Length==0)return;var go=new GameObject("Ground debris — close-view decals");go.layer=29;go.transform.SetParent(owner.transform,false);var g=go.AddComponent<DistrictGroundDebris>();g.owner=owner;g.terrain=terrain;g.data=data;g.window=window;g.palette=p;g.cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");}
 static uint Hash(int x,int z,int seed){unchecked{uint h=(uint)x*374761393u+(uint)z*668265263u+(uint)seed*2246822519u;h=(h^(h>>13))*1274126177u;return h^(h>>16);}}
 void Update(){
  float target=owner.ZoomLevel>=6?1:owner.ZoomLevel==5?.8f:0;float previous=fade;fade=Mathf.MoveTowards(fade,target,Time.unscaledDeltaTime*4);
  bool show=fade>.001f;if(show!=visible){visible=show;foreach(var p in active.Values)p.enabled=show;}
  if(!show)return;
  if(Time.unscaledTime>=nextCheck){nextCheck=Time.unscaledTime+.3f;var focus=owner.FocusPoint;var cell=new Vector2Int(Mathf.FloorToInt(focus.x/palette.cellMetres),Mathf.FloorToInt(focus.z/palette.cellMetres));if(cell!=lastCell||lastZoom!=owner.ZoomLevel){lastCell=cell;lastZoom=owner.ZoomLevel;Refresh(cell,focus);}}
  if(Mathf.Abs(previous-fade)>.0001f)foreach(var p in active.Values)p.fadeFactor=fade;
 }
 void Refresh(Vector2Int centre,Vector3 focus){
  int range=owner.ZoomLevel==6?7:10;float radius=(range-.5f)*palette.cellMetres;candidates.Clear();wanted.Clear();
  for(int z=-range;z<=range;z++)for(int x=-range;x<=range;x++){var key=centre+new Vector2Int(x,z);var point=Point(key);if(new Vector2(point.x-focus.x,point.z-focus.z).sqrMagnitude>radius*radius)continue;if(Hash(key.x,key.y,palette.seed+7)%100<15)continue;if(Suitable(point))candidates.Add(key);}
  candidates.Sort((a,b)=>(Point(a)-focus).sqrMagnitude.CompareTo((Point(b)-focus).sqrMagnitude));int count=Mathf.Min(palette.maxProjectors,candidates.Count);for(int i=0;i<count;i++)wanted.Add(candidates[i]);
  remove.Clear();foreach(var pair in active)if(!wanted.Contains(pair.Key))remove.Add(pair.Key);foreach(var key in remove){var p=active[key];p.enabled=false;free.Push(p);active.Remove(key);}
  foreach(var key in wanted){if(active.ContainsKey(key))continue;DecalProjector p;if(free.Count>0)p=free.Pop();else{var go=new GameObject("Debris patch");go.layer=29;go.transform.SetParent(transform,false);go.SetActive(false);p=go.AddComponent<DecalProjector>();p.enabled=false;go.SetActive(true);AllocatedCount++;}
   uint hash=Hash(key.x,key.y,palette.seed);var point=Point(key);point.y=terrain.SampleHeight(point)+terrain.transform.position.y;float x=(point.x+window.widthMetres*.5f)/window.widthMetres,z=(point.z+window.depthMetres*.5f)/window.depthMetres;var normal=terrain.terrainData.GetInterpolatedNormal(x,z);var up=Quaternion.AngleAxis(hash%360,normal)*Vector3.forward;if(Mathf.Abs(Vector3.Dot(up,normal))>.99f)up=Vector3.right;p.transform.SetPositionAndRotation(point+normal*.05f,Quaternion.LookRotation(-normal,up));
   float width=palette.patchWidthMetres*(.75f+(hash%1000)/1000f*.5f);p.material=palette.materials[(int)(hash%(uint)palette.materials.Length)];p.size=new Vector3(width,width*2/3,2);p.pivot=Vector3.zero;p.affectsTransparency=false;p.drawDistance=palette.drawDistanceMetres;p.fadeScale=.8f;p.fadeFactor=fade;p.enabled=true;p.gameObject.name="Debris "+key.x+","+key.y;active.Add(key,p);
  }
 }
 Vector3 Point(Vector2Int key){uint hash=Hash(key.x,key.y,palette.seed);return new Vector3((key.x+.2f+(hash&65535)/65535f*.6f)*palette.cellMetres,0,(key.y+.2f+(hash>>16)/65535f*.6f)*palette.cellMetres);}
 bool Suitable(Vector3 point){float x=point.x+window.widthMetres*.5f,z=point.z+window.depthMetres*.5f;if(x<4||z<4||x>window.widthMetres-4||z>window.depthMetres-4)return false;float sx=window.originXMetres+x,sz=window.originZMetres+z;if(data.Sample(sx,sz)<data.Metadata.seaLevelMetres+.3f||data.TidalSignedDepth(sx,sz)>=0)return false;if(terrain.terrainData.GetSteepness(x/window.widthMetres,z/window.depthMetres)>32)return false;if(cover!=null){var weights=cover.Weights(data,sx,sz);if(weights.Length>=6&&weights[4]+weights[5]>.08f)return false;}return true;}
}
}
