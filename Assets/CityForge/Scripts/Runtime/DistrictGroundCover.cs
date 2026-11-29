using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// Instanced grass stress test on the existing source terrain; no new terrain or trees.
public sealed class DistrictGroundCover:MonoBehaviour {
 VolumeProfile foliageProfile;ForestGroundCoverProfile profile;Terrain terrain;BayDistrictView district;int level=-1;
 public long StoredClumps{get;private set;}public int ZoomLevel=>level;
 public float ActiveDensity=>terrain!=null&&terrain.drawTreesAndFoliage?terrain.detailObjectDensity:0;
 public float ActiveDistance=>terrain!=null&&terrain.drawTreesAndFoliage?terrain.detailObjectDistance:0;
 public int StressMultiplier=>profile.stressMultiplier;
 public static DistrictGroundCover Plant(BayDistrictView district,Terrain terrain,RegionalTerrainData data,RegionWindow window,int column,int row){
  if(column!=4||row!=3)return null;var profile=Resources.Load<ForestGroundCoverProfile>("Forest/GroundCoverStress");if(profile==null||profile.grasses==null||profile.grasses.Length!=3)return null;
  var component=district.gameObject.AddComponent<DistrictGroundCover>();component.profile=profile;component.terrain=terrain;component.district=district;component.Build(data,window);return component;
 }
 void Build(RegionalTerrainData data,RegionWindow window){var palette=Resources.Load<DistrictForestPalette>("Forest/DistrictForestPalette");if(palette!=null){foliageProfile=ScriptableObject.CreateInstance<VolumeProfile>();foliageProfile.Add<DiffusionProfileList>(true).diffusionProfiles.Override(palette.diffusionProfiles);var go=new GameObject("Grass foliage scattering");go.layer=29;go.transform.SetParent(transform,false);var volume=go.AddComponent<Volume>();volume.isGlobal=true;volume.priority=101;volume.sharedProfile=foliageProfile;}var td=terrain.terrainData;int n=profile.detailResolution;td.SetDetailScatterMode(DetailScatterMode.InstanceCountMode);td.SetDetailResolution(n,16);var prototypes=new DetailPrototype[3];
  for(int i=0;i<3;i++)prototypes[i]=new DetailPrototype{prototype=profile.grasses[i],renderMode=DetailRenderMode.VertexLit,usePrototypeMesh=true,useInstancing=true,minWidth=.75f,maxWidth=1.15f,minHeight=.65f,maxHeight=1.05f,noiseSpread=.4f,healthyColor=Color.white,dryColor=Color.white};td.detailPrototypes=prototypes;
  var maps=new[]{new int[n,n],new int[n,n],new int[n,n]};var cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");var weights=new float[cover.LayerCount];float cell=window.widthMetres/n;var rng=new System.Random(profile.seed);
  for(int z=0;z<n;z++)for(int x=0;x<n;x++){double sx=window.originXMetres+(x+.5)*cell,sz=window.originZMetres+(z+.5)*window.depthMetres/n;float h=data.Sample((float)sx,(float)sz);if(h<data.Metadata.seaLevelMetres+.2f)continue;cover.Evaluate(data,sx,sz,weights);if(weights.Length>=6&&weights[4]+weights[5]>.03f)continue;float slope=td.GetSteepness((x+.5f)/n,(z+.5f)/n);if(slope>32)continue;
   float wx=(float)(data.Metadata.originEasting+sx),wz=(float)(data.Metadata.originNorthing+sz);float patch=Mathf.PerlinNoise(wx*.032f+13,wz*.032f+9);if(rng.NextDouble()>Mathf.SmoothStep(.15f,.95f,patch))continue;int type=patch<.43f?0:patch<.58f?1:2;int count=(2+(int)(rng.NextDouble()*4))*profile.stressMultiplier;maps[type][z,x]=count;StoredClumps+=count;
  }
  StoredClumps=0;for(int i=0;i<3;i++){td.SetDetailLayer(0,0,i,maps[i]);var stored=td.GetDetailLayer(0,0,n,n,i);foreach(int count in stored)StoredClumps+=count;}terrain.drawInstanced=true;ApplyQuality();
 }
 void OnDestroy(){if(foliageProfile!=null)Destroy(foliageProfile);}
 void ApplyQuality(){level=district.ZoomLevel;int i=Mathf.Clamp(level-1,0,5);terrain.drawTreesAndFoliage=level>=3;terrain.detailObjectDistance=profile.distances[i];terrain.detailObjectDensity=profile.densities[i];}
 void Update(){if(level!=district.ZoomLevel)ApplyQuality();}
}
}
