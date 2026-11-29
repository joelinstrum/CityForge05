using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class TestDistrictBuilder
    {
        public const string Path="Assets/CityForge/Scenes/TestDistrict.unity";
        public static int ConfigureTreeLods(GameObject root)
        {
            int changed=0;
            foreach(var group in root.GetComponentsInChildren<LODGroup>(true))
            {
                var levels=group.GetLODs();
                if(levels.Length<2 || !levels[levels.Length-1].renderers.Any(r=>r && r.sharedMaterials.Any(m=>m && m.name.ToLowerInvariant().Contains("billboard"))))continue;
                int meshCount=levels.Length-1;
                for(int i=0;i<meshCount;i++)
                    levels[i].screenRelativeTransitionHeight=Mathf.Exp(Mathf.Lerp(Mathf.Log(.12f),Mathf.Log(.008f),meshCount==1?0:i/(float)(meshCount-1)));
                levels[levels.Length-1].screenRelativeTransitionHeight=.001f;
                group.SetLODs(levels);group.ForceLOD(-1);changed++;
            }
            return changed;
        }
        static void ExpandTerrainAndWater(GameObject root)
        {
            const string art="Assets/CityForge/Art/TestDistrict";
            System.IO.Directory.CreateDirectory(art);AssetDatabase.Refresh();
            var terrain=root.GetComponentInChildren<Terrain>();
            var sourceData=terrain.terrainData;
            var sourceOrigin=terrain.transform.position;
            var data=Object.Instantiate(sourceData);data.name="Small District — 1024 metres";
            string dataPath=art+"/SmallTerrain.asset";
            var existing=AssetDatabase.LoadAssetAtPath<TerrainData>(dataPath);
            if(existing){Object.DestroyImmediate(data);data=existing;}
            else AssetDatabase.CreateAsset(data,dataPath);
            data.heightmapResolution=1025;data.alphamapResolution=1024;
            data.baseMapResolution=2048;data.size=new Vector3(1024,50,1024);
            var bounds=CityScale.TestDistrictBounds;
            var heights=new float[1025,1025];
            for(int z=0;z<1025;z++)for(int x=0;x<1025;x++)
            {
                float wx=bounds.xMin+x,wz=bounds.yMin+z;
                bool core=wx>=sourceOrigin.x && wx<=sourceOrigin.x+sourceData.size.x && wz>=sourceOrigin.z && wz<=sourceOrigin.z+sourceData.size.z;
                float h=core?sourceData.GetInterpolatedHeight((wx-sourceOrigin.x)/sourceData.size.x,(wz-sourceOrigin.z)/sourceData.size.z)+sourceOrigin.y:ForestRiverFoundation.Height(wx,wz);
                heights[z,x]=(h+12)/50;
            }
            data.SetHeights(0,0,heights);
            var alpha=new float[1024,1024,5];
            for(int z=0;z<1024;z++)for(int x=0;x<1024;x++)
            {
                float wx=bounds.xMin+x+.5f,wz=bounds.yMin+z+.5f;
                float bank=ForestRiverFoundation.Bank(wx,wz),noise=Mathf.PerlinNoise(wx*.15f+11,wz*.15f+23);
                float stones=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((bank-3+noise*3)/5));
                float needles=Mathf.Clamp01((Mathf.PerlinNoise(wx*.045f+8,wz*.045f+15)-.48f)*2f)*.65f;
                float dirt=.1f+.06f*noise;
                alpha[z,x,4]=stones;alpha[z,x,0]=(1-stones)*(1-needles)*(1-dirt);
                alpha[z,x,1]=(1-stones)*needles*.82f;alpha[z,x,3]=(1-stones)*needles*.18f;
                alpha[z,x,2]=(1-stones)*(1-needles)*dirt;
            }
            data.SetAlphamaps(0,0,alpha);
            const int detailSize=1648; // ~0.62 m cells, matching the approved local density.
            data.SetDetailResolution(detailSize,16);
            var rng=new System.Random(9918);
            for(int layer=0;layer<data.detailPrototypes.Length;layer++)
            {
                var details=new int[detailSize,detailSize];
                var sourceDetails=sourceData.GetDetailLayer(0,0,sourceData.detailWidth,sourceData.detailHeight,layer);
                for(int z=0;z<detailSize;z++)for(int x=0;x<detailSize;x++)
                {
                    float wx=bounds.xMin+(x+.5f)*1024/detailSize,wz=bounds.yMin+(z+.5f)*1024/detailSize;
                    if(wx>=sourceOrigin.x && wx<sourceOrigin.x+sourceData.size.x && wz>=sourceOrigin.z && wz<sourceOrigin.z+sourceData.size.z)
                    {
                        int sx=Mathf.Clamp((int)((wx-sourceOrigin.x)/sourceData.size.x*sourceData.detailWidth),0,sourceData.detailWidth-1);
                        int sz=Mathf.Clamp((int)((wz-sourceOrigin.z)/sourceData.size.z*sourceData.detailHeight),0,sourceData.detailHeight-1);
                        details[z,x]=sourceDetails[sz,sx];continue;
                    }
                    if(ForestRiverFoundation.Bank(wx,wz)<5)continue;
                    float density=Mathf.Clamp01((Mathf.PerlinNoise(wx*.1f+12,wz*.1f+5)-.28f)*2.2f);
                    if(rng.NextDouble()<density*(layer==1?.22:.55))details[z,x]=layer==3?2:1;
                }
                data.SetDetailLayer(0,0,layer,details);
            }
            terrain.terrainData=data;terrain.GetComponent<TerrainCollider>().terrainData=data;
            terrain.transform.position=new Vector3(bounds.xMin,-12,bounds.yMin);
            terrain.heightmapPixelError=2;terrain.basemapDistance=1800;
            var water=root.GetComponentInChildren<WaterSurface>();
            water.transform.position=new Vector3(bounds.center.x,0,bounds.center.y);
            water.transform.localScale=new Vector3(1024,1,1024);
            var planar=root.GetComponentInChildren<PlanarReflectionProbe>();
            planar.transform.position=new Vector3(bounds.center.x,.025f,bounds.center.y);
            planar.influenceVolume.boxSize=new Vector3(1024,200,1024);
            var volume=root.GetComponentInChildren<Volume>();
            string profilePath=art+"/SmallDaylight.asset";
            var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(profilePath);
            if(!profile)
            {
                profile=ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile,profilePath);
                foreach(var component in volume.sharedProfile.components)
                {var clone=Object.Instantiate(component);profile.components.Add(clone);AssetDatabase.AddObjectToAsset(clone,profile);}
            }
            volume.sharedProfile=profile;
            var approved=AssetDatabase.LoadAssetAtPath<VolumeProfile>(ForestRiverFoundation.Art+"/ForestDaylight.asset");
            foreach(var source in approved.components)
            {
                var target=profile.components.FirstOrDefault(c=>c.GetType()==source.GetType());
                if(target){EditorUtility.CopySerialized(source,target);EditorUtility.SetDirty(target);}
            }
            if(profile.TryGet<HDShadowSettings>(out var shadow)){shadow.maxShadowDistance.Override(300);EditorUtility.SetDirty(shadow);}
            EditorUtility.SetDirty(data);EditorUtility.SetDirty(profile);
        }
        [MenuItem("CityForge V5/Build Test River District")]
        public static string Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode before building.");
            var scene=EditorSceneManager.OpenScene(VictorianRiverTest.ScenePath);
            // Immediately save a separate scene. Shared terrain/art remain read-only.
            EditorSceneManager.SaveScene(scene,Path);
            var root=scene.GetRootGameObjects().First();root.name="CityForge V5 — Test River District";
            ExpandTerrainAndWater(root);
            var londonPlanes=LondonPlanePlanting.Plant(root);
            var nativeTrees=NativeForestPlanting.Plant(root);
            var woods=root.transform.Find("Pine woodland — original authored meshes");
            var originals=woods.Cast<Transform>().Select(t=>t.gameObject).ToArray();
            var templates=new GameObject("Temporary source copies");templates.SetActive(false);
            var prototypes=originals.GroupBy(g=>g.name).Select(g=>Object.Instantiate(g.First(),templates.transform)).ToArray();
            // Preserve the approved mature and young-tree composition in the hero area.
            var young=root.transform.Find("Understorey — young pines");
            woods.name="Woodland — measured canopy target 27.5 percent";
            const int nx=256,nz=256;
            var districtBounds=CityScale.TestDistrictBounds;
            const float cell=4;
            var land=new bool[nz,nx];var covered=new bool[nz,nx];int landCount=0,coveredCount=0;
            for(int z=0;z<nz;z++)for(int x=0;x<nx;x++)
            {
                float wx=districtBounds.xMin+(x+.5f)*cell,wz=districtBounds.yMin+(z+.5f)*cell;
                land[z,x]=ForestRiverFoundation.Bank(wx,wz)>=0;
                if(land[z,x])landCount++;
            }
            var rng=new System.Random(52871);var positions=new List<Vector2>();int count=0;
            Action<GameObject> stamp=tree=>
            {
                var renderers=tree.GetComponentsInChildren<Renderer>(true);
                var bounds=renderers[0].bounds;foreach(var renderer in renderers)bounds.Encapsulate(renderer.bounds);
                // Canopy approximation: union of horizontal crown ellipses from mesh bounds.
                float rx=Mathf.Max(1,bounds.extents.x*.9f),rz=Mathf.Max(1,bounds.extents.z*.9f);
                int left=Mathf.Clamp(Mathf.FloorToInt((bounds.center.x-rx-districtBounds.xMin)/cell),0,nx-1),right=Mathf.Clamp(Mathf.CeilToInt((bounds.center.x+rx-districtBounds.xMin)/cell),0,nx-1);
                int low=Mathf.Clamp(Mathf.FloorToInt((bounds.center.z-rz-districtBounds.yMin)/cell),0,nz-1),high=Mathf.Clamp(Mathf.CeilToInt((bounds.center.z+rz-districtBounds.yMin)/cell),0,nz-1);
                for(int iz=low;iz<=high;iz++)for(int ix=left;ix<=right;ix++)
                {
                    float dx=(districtBounds.xMin+(ix+.5f)*cell-bounds.center.x)/rx,dz=(districtBounds.yMin+(iz+.5f)*cell-bounds.center.z)/rz;
                    if(dx*dx+dz*dz<=1 && land[iz,ix] && !covered[iz,ix]){covered[iz,ix]=true;coveredCount++;}
                }
            };
            foreach(var tree in originals)
            {stamp(tree);positions.Add(new Vector2(tree.transform.position.x,tree.transform.position.z));count++;}
            if(young)foreach(Transform tree in young){stamp(tree.gameObject);count++;}
            foreach(var tree in londonPlanes){stamp(tree);count++;}
            foreach(var tree in nativeTrees){stamp(tree);count++;}
            for(int attempt=0;attempt<500000 && coveredCount/(float)landCount<.275f && count<6000;attempt++)
            {
                float x=districtBounds.xMin+8+(float)rng.NextDouble()*1008,z=districtBounds.yMin+8+(float)rng.NextDouble()*1008;
                if(x>=-150 && x<=170 && z>=-95 && z<=285)continue;
                if(ForestRiverFoundation.Bank(x,z)<8 || Mathf.PerlinNoise((x+200)*.018f,(z+100)*.018f)<.40f)continue;
                var point=new Vector2(x,z);if(positions.Any(p=>(p-point).sqrMagnitude<21))continue;
                // Keep a small riverside clearing for the initial view.
                if(Vector2.Distance(point,new Vector2(-16,-34))<13)continue;
                var tree=Object.Instantiate(prototypes[rng.Next(prototypes.Length)],woods);
                tree.name="District pine "+(++count);tree.SetActive(true);
                tree.transform.SetPositionAndRotation(new Vector3(x,ForestRiverFoundation.Height(x,z)-.05f,z),Quaternion.Euler(0,(float)rng.NextDouble()*360,0));
                tree.transform.localScale=Vector3.one*(.95f+(float)rng.NextDouble()*.4f);
                positions.Add(point);
                stamp(tree);
            }
            ConfigureTreeLods(root);
            DistrictSlabBuilder.Build(root,root.GetComponentInChildren<Terrain>());
            Object.DestroyImmediate(templates);
            float coverage=coveredCount/(float)landCount;
            if(coverage<.25f || coverage>.30f)throw new InvalidOperationException($"Canopy target not reached: {coverage:P1}");
            var camera=Object.FindFirstObjectByType<Camera>();camera.transform.position=new Vector3(-20,14,-38);camera.transform.LookAt(new Vector3(17,0,30));camera.farClipPlane=650;
            var controller=root.AddComponent<TestDistrictController>();controller.treeCount=count;controller.canopyCoverage=coverage;
            var water=Object.FindFirstObjectByType<WaterSurface>();
            if(water==null || water.surfaceType!=WaterSurfaceType.River || water.customMaterial!=null)throw new InvalidOperationException("Expected native HDRP river.");
            EditorSceneManager.SaveScene(scene,Path);
            var scenes=EditorBuildSettings.scenes.ToList();if(!scenes.Any(s=>s.path==Path))scenes.Add(new EditorBuildSettingsScene(Path,true));EditorBuildSettings.scenes=scenes.ToArray();
            AssetDatabase.SaveAssets();
            return $"Test River District: {count} trees; estimated canopy {coverage:P2} of {landCount*16} m² dry land; native HDRP River WaterSurface; 1024 × 1024 m Small district; saved {Path}";
        }
    }
}
