using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// One seeded cluster owns its interior placement, organic boundary and detailed fringe.
// No individual tree Update loops; original prefabs/materials are never modified.
public sealed class ForestClusterLab:MonoBehaviour {
 public ForestClusterDefinition definition;
 public readonly List<Vector3> InteriorPoints=new List<Vector3>();
 public IReadOnlyList<Vector2> DetailedLocalPoints=>detailedPoints;public Vector3 Origin=>origin;
 public int PerimeterCount{get;private set;}public int InnerCount{get;private set;}public int OutlyingCount{get;private set;}
 public int DetailedTreeCount=>PerimeterCount+InnerCount+OutlyingCount;
 public bool EdgeVisible{get=>definition.edgeVisible;set{definition.edgeVisible=value;ApplyVisibility();}}
 public float PolygonArea{get;private set;}
 GameObject detailedRoot;Terrain terrain;Vector3 origin;BayDistrictView district;bool active;int lastShadow=-1,lastDefinitionHash;float nextCheck;
 readonly List<Renderer> renderers=new List<Renderer>();readonly Dictionary<string,Material> materials=new Dictionary<string,Material>();readonly List<Vector2> detailedPoints=new List<Vector2>();
 public void Initialize(Terrain ground,Vector3 centre,BayDistrictView owner,ForestClusterDefinition instanceDefinition=null){terrain=ground;origin=centre;district=owner;definition=instanceDefinition!=null?instanceDefinition:Resources.Load<ForestClusterDefinition>("ForestCanopyLab/ForestCluster");Rebuild();}
 int DefinitionHash(){unchecked{int h=definition.seed;h=h*31+definition.interiorTreeCount;h=h*31+definition.density.GetHashCode();h=h*31+definition.interiorSetback.GetHashCode();h=h*31+definition.perimeterTreeCount;h=h*31+definition.innerDetailedTrees;h=h*31+definition.outlyingTrees;h=h*31+definition.detailedSpacing.GetHashCode();h=h*31+definition.detailedHeightMetres.GetHashCode();h=h*31+definition.leafTintStrength.GetHashCode();foreach(var p in definition.boundary)h=h*31+p.GetHashCode();foreach(var prefab in definition.edgeTrees)h=h*31+(prefab!=null?prefab.GetInstanceID():0);return h;}}
 [ContextMenu("Rebuild cluster from definition")]
 public void Rebuild(){if(detailedRoot!=null){detailedRoot.SetActive(false);Destroy(detailedRoot);}foreach(var m in materials.Values)Destroy(m);materials.Clear();renderers.Clear();InteriorPoints.Clear();detailedPoints.Clear();PerimeterCount=InnerCount=OutlyingCount=0;detailedRoot=new GameObject("Detailed woodland fringe — lab copies");detailedRoot.transform.SetParent(transform,false);var rng=new System.Random(definition.seed);float Rand(float a,float b)=>Mathf.Lerp(a,b,(float)rng.NextDouble());
  var polygon=definition.boundary;float minX=float.MaxValue,maxX=float.MinValue,minZ=float.MaxValue,maxZ=float.MinValue,area=0;for(int i=0;i<polygon.Length;i++){var p=polygon[i];var q=polygon[(i+1)%polygon.Length];minX=Mathf.Min(minX,p.x);maxX=Mathf.Max(maxX,p.x);minZ=Mathf.Min(minZ,p.y);maxZ=Mathf.Max(maxZ,p.y);area+=p.x*q.y-q.x*p.y;}PolygonArea=Mathf.Abs(area)*.5f;
  int count=Mathf.Clamp(Mathf.RoundToInt(definition.interiorTreeCount*definition.density),0,400);for(int attempt=0;attempt<40000&&InteriorPoints.Count<count;attempt++){var p=new Vector2(Rand(minX,maxX),Rand(minZ,maxZ));if(SignedDistance(p)<definition.interiorSetback)continue;var point=origin+new Vector3(p.x,0,p.y);bool near=false;foreach(var old in InteriorPoints)if(new Vector2(old.x-point.x,old.z-point.z).sqrMagnitude<13){near=true;break;}if(near)continue;point.y=Ground(point);InteriorPoints.Add(point);}
  // Poisson-style band sampling and irregularly varying edge density avoid a planted ring.
  for(int attempt=0;attempt<30000&&PerimeterCount<definition.perimeterTreeCount;attempt++){var p=new Vector2(Rand(minX-9,maxX+9),Rand(minZ-9,maxZ+9));float distance=SignedDistance(p);if(distance < -7.5f||distance>8.5f)continue;float local=Mathf.PerlinNoise((p.x+definition.seed)*.067f,(p.y+931)*.067f);if(local<.28f||!Spaced(p,definition.detailedSpacing))continue;Plant(p,0,rng);PerimeterCount++;}
  for(int attempt=0;attempt<10000&&InnerCount<definition.innerDetailedTrees;attempt++){var p=new Vector2(Rand(minX,maxX),Rand(minZ,maxZ));float distance=SignedDistance(p);if(distance<9||distance>23||!Spaced(p,definition.detailedSpacing+1))continue;Plant(p,1,rng);InnerCount++;}
  for(int attempt=0;attempt<10000&&OutlyingCount<definition.outlyingTrees;attempt++){var p=new Vector2(Rand(minX-20,maxX+20),Rand(minZ-20,maxZ+20));float distance=SignedDistance(p);if(distance < -18||distance > -8||!Spaced(p,definition.detailedSpacing+1.5f))continue;Plant(p,2,rng);OutlyingCount++;}
  lastDefinitionHash=DefinitionHash();lastShadow=-1;ApplyVisibility();}
 float Ground(Vector3 p)=>terrain.SampleHeight(p)+terrain.transform.position.y;
 bool Spaced(Vector2 p,float spacing){foreach(var old in detailedPoints)if((old-p).sqrMagnitude<spacing*spacing)return false;return true;}
 void Plant(Vector2 p,int category,System.Random rng){detailedPoints.Add(p);float roll=(float)rng.NextDouble();int index=roll<.15f?0:roll<.30f?1:roll<.65f?2:3;var prefab=definition.edgeTrees[index];var tree=Instantiate(prefab,detailedRoot.transform);tree.name=$"{(category==0?"Fringe":category==1?"Inner":"Outlier")} plane {index}";var point=origin+new Vector3(p.x,0,p.y);point.y=Ground(point);tree.transform.SetPositionAndRotation(point,Quaternion.Euler(0,(float)rng.NextDouble()*360,0));
  var sourceLOD=prefab.GetComponentInChildren<LODGroup>();var high=sourceLOD.GetLODs()[0].renderers;var bounds=high[0].bounds;foreach(var r in high)bounds.Encapsulate(r.bounds);float height=Mathf.Lerp(definition.detailedHeightMetres.x,definition.detailedHeightMetres.y,(float)rng.NextDouble());if(category==2)height*=.82f;tree.transform.localScale=Vector3.one*height/Mathf.Max(1,bounds.size.y);
  foreach(var tr in tree.GetComponentsInChildren<Transform>(true))tr.gameObject.layer=29;int tone=rng.Next(3);foreach(var r in tree.GetComponentsInChildren<Renderer>(true)){var source=r.sharedMaterials;var adapted=new Material[source.Length];for(int j=0;j<source.Length;j++)adapted[j]=Adapt(source[j],tone);r.sharedMaterials=adapted;r.receiveShadows=true;renderers.Add(r);}
  foreach(var lod in tree.GetComponentsInChildren<LODGroup>()){lod.ForceLOD(-1);lod.fadeMode=LODFadeMode.CrossFade;lod.animateCrossFading=true;lod.RecalculateBounds();}}
 Material Adapt(Material source,int tone){bool leaf=source.name.IndexOf("Leaf",System.StringComparison.OrdinalIgnoreCase)>=0||source.name.IndexOf("Leaves",System.StringComparison.OrdinalIgnoreCase)>=0;string key=source.GetInstanceID()+":"+(leaf?tone:0);if(materials.TryGetValue(key,out var m))return m;m=new Material(source){name=source.name+" — woodland lab "+tone,enableInstancing=true};if(leaf){var tints=new[]{new Color(.65f,.84f,.62f),new Color(.73f,.91f,.69f),new Color(.66f,.88f,.75f)};if(source.name.StartsWith("Forest Plane",System.StringComparison.OrdinalIgnoreCase)||source.name.StartsWith("ForestPlane",System.StringComparison.OrdinalIgnoreCase))tints=new[]{new Color(.94f,1,.92f),Color.white,new Color(.92f,.99f,1.04f)};m.SetColor("_BaseColor",source.GetColor("_BaseColor")*Color.Lerp(Color.white,tints[tone],definition.leafTintStrength));}HDMaterial.ValidateMaterial(m);materials.Add(key,m);return m;}
 public float SignedDistance(Vector2 p){bool inside=false;float min=float.MaxValue;var polygon=definition.boundary;for(int i=0,j=polygon.Length-1;i<polygon.Length;j=i++){var a=polygon[j];var b=polygon[i];var ab=b-a;float t=Mathf.Clamp01(Vector2.Dot(p-a,ab)/Mathf.Max(.00001f,ab.sqrMagnitude));min=Mathf.Min(min,Vector2.Distance(p,a+ab*t));if((a.y>p.y)!=(b.y>p.y)&&p.x<(b.x-a.x)*(p.y-a.y)/(b.y-a.y)+a.x)inside=!inside;}return inside?min:-min;}
 public void SetActive(bool value){if(active==value)return;active=value;ApplyVisibility();}
 void ApplyVisibility(){if(detailedRoot!=null)detailedRoot.SetActive(active&&definition.edgeVisible);}
 void Update(){if(Time.unscaledTime<nextCheck)return;nextCheck=Time.unscaledTime+.5f;if(lastDefinitionHash!=DefinitionHash())Rebuild();ApplyVisibility();int shadow=active&&district.ZoomLevel>=4?1:0;if(lastShadow==shadow)return;lastShadow=shadow;foreach(var r in renderers)if(r!=null)r.shadowCastingMode=shadow==1?ShadowCastingMode.On:ShadowCastingMode.Off;}
 void OnDestroy(){foreach(var m in materials.Values)if(m!=null)Destroy(m);}
}
}
