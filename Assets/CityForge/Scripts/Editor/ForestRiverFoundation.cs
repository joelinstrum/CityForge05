using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Rendering.HighDefinition;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class ForestRiverFoundation
    {
        public const string Root="Assets/CityForge";
        public const string Art=Root+"/Art/ForestRiver";
        public const string ScenePath=Root+"/Scenes/ForestRiver.unity";
        const string Nature="Assets/NatureManufacture Assets/Meadow Environment Dynamic Nature/";
        const string Pines=Root+"/Art/Source/PurchasedAnimatedTrees/Source/";
        static System.Random rng;
        static readonly Dictionary<Material,Material> pineMaterials=new Dictionary<Material,Material>();
        static float R(float a,float b)=>a+(float)rng.NextDouble()*(b-a);
        static T Load<T>(string p)where T:Object=>AssetDatabase.LoadAssetAtPath<T>(p)??throw new InvalidOperationException("Missing V5 asset: "+p);
        static T Save<T>(T value,string name)where T:Object
        {
            string path=Art+"/"+name;var existing=AssetDatabase.LoadAssetAtPath<T>(path);
            if(existing){EditorUtility.CopySerialized(value,existing);Object.DestroyImmediate(value);return existing;}
            AssetDatabase.CreateAsset(value,path);return value;
        }
        static GameObject Child(string name,Transform parent=null)
        {var g=new GameObject(name);if(parent)g.transform.SetParent(parent,false);return g;}
        public static float Center(float z)=>18+16*Mathf.Sin(z*.012f)+8*Mathf.Sin(z*.030f+.7f);
        public static float Width(float z)=>11.5f+1.8f*Mathf.Sin(z*.021f+1.2f);
        public static float Bank(float x,float z)=>Mathf.Abs(x-Center(z))-Width(z)+.9f*Mathf.Sin(z*.09f+x*.055f);
        public static float Height(float x,float z)
        {
            float b=Bank(x,z);
            float bed=-4.2f+.25f*Mathf.PerlinNoise(x*.15f+35,z*.15f+17);
            if(b<0)return Mathf.Lerp(bed,.12f,Mathf.SmoothStep(0,1,Mathf.Clamp01((b+9)/9)));
            float beach=.12f+b*.19f;
            float hills=2.1f+3.8f*Mathf.PerlinNoise(x*.014f+27,z*.014f+59)+1.3f*Mathf.PerlinNoise(x*.041f+29,z*.038f+40);
            hills+=12*Mathf.SmoothStep(0,1,Mathf.Clamp01((z-100)/140));
            float ground=Mathf.Lerp(beach,hills,Mathf.SmoothStep(0,1,Mathf.Clamp01((b-5)/14)));
            return ground+.075f*Mathf.PerlinNoise(x*.7f+9,z*.7f+6);
        }

        [MenuItem("CityForge V5/Build Forest River Foundation")]
        static void BuildFromMenu() => Build();

        public static string Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Build outside Play mode.");
            Directory.CreateDirectory(Art);Directory.CreateDirectory(Root+"/Scenes");AssetDatabase.Refresh();
            rng=new System.Random(54719);pineMaterials.Clear();
            ConfigurePipeline();ConfigureTextureImports();
            var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);scene.name="ForestRiver";
            var root=Child("CityForge V5 — HDRP Forest River");
            var sunlight=Child("Sun — physical daylight",root.transform).AddComponent<Light>();
            sunlight.type=LightType.Directional;sunlight.lightUnit=LightUnit.Lux;sunlight.intensity=70000;sunlight.colorTemperature=5800;sunlight.useColorTemperature=true;
            sunlight.shadows=LightShadows.Soft;sunlight.transform.rotation=Quaternion.Euler(36,145,0);
            var lightData=sunlight.gameObject.AddComponent<HDAdditionalLightData>();lightData.angularDiameter=.7f;
            RenderSettings.sun=sunlight;
            var camera=Child("Forest River Camera",root.transform).AddComponent<Camera>();camera.tag="MainCamera";
            camera.transform.position=new Vector3(-7,8,-28);camera.transform.LookAt(new Vector3(16,-1,-11));
            camera.fieldOfView=63;camera.nearClipPlane=.08f;camera.farClipPlane=420;camera.allowHDR=true;camera.gameObject.AddComponent<AudioListener>();
            var hdCamera=camera.gameObject.AddComponent<HDAdditionalCameraData>();hdCamera.antialiasing=HDAdditionalCameraData.AntialiasingMode.SubpixelMorphologicalAntiAliasing;
            hdCamera.customRenderingSettings=true;
            foreach(var field in new[]{FrameSettingsField.Water,FrameSettingsField.Refraction,FrameSettingsField.TransparentObjects,FrameSettingsField.SSR,FrameSettingsField.TransparentSSR,FrameSettingsField.Volumetrics})
            {hdCamera.renderingPathCustomFrameSettings.SetEnabled(field,true);hdCamera.renderingPathCustomFrameSettingsOverrideMask.mask[(uint)field]=true;}
            BuildLighting(root.transform);

            var data=AssetDatabase.LoadAssetAtPath<TerrainData>(Art+"/RiverTerrain.asset");
            if(!data){data=new TerrainData();AssetDatabase.CreateAsset(data,Art+"/RiverTerrain.asset");}
            data.name="Sculpted river valley";data.heightmapResolution=513;data.alphamapResolution=512;data.baseMapResolution=2048;data.size=new Vector3(320,50,380);
            data.SetDetailScatterMode(DetailScatterMode.InstanceCountMode);
            var heights=new float[513,513];for(int z=0;z<513;z++)for(int x=0;x<513;x++)heights[z,x]=(Height(x/512f*320-150,z/512f*380-95)+12)/50;
            data.SetHeights(0,0,heights);
            var layers=new List<TerrainLayer>();
            foreach(var name in new[]{"ground_meadow_grass_01","forest_ground_needles_01","ground_meadow_soil_01","forest_ground_leaves_01"})
            {
                var layer=Object.Instantiate(Load<TerrainLayer>(Nature+"Demo Scenes/Terrain_Layers/layer_T_"+name+".terrainlayer"));layer.tileSize=new Vector2(3,3);layer.normalScale=1;
                layers.Add(Save(layer,name+".terrainlayer"));
            }
            var gravel=new TerrainLayer{name="River gravel — exposed and submerged",diffuseTexture=Load<Texture2D>(Root+"/Art/Source/RiverSmallRocks/Albedo.jpg"),normalMapTexture=Load<Texture2D>(Root+"/Art/Source/RiverSmallRocks/Normal.png"),normalScale=1,tileSize=new Vector2(2.9f,2.9f),smoothness=.18f,maskMapTexture=Load<Texture2D>(Root+"/Art/Source/RiverSmallRocks/HDRP_Mask.png")};
            gravel.diffuseRemapMin=new Vector4(0,0,0,0);gravel.diffuseRemapMax=new Vector4(1,1,1,.2f);layers.Add(Save(gravel,"RiverGravel.terrainlayer"));data.terrainLayers=layers.ToArray();
            var alpha=new float[512,512,5];
            for(int z=0;z<512;z++)for(int x=0;x<512;x++)
            {
                float wx=x/511f*320-150,wz=z/511f*380-95,b=Bank(wx,wz),noise=Mathf.PerlinNoise(wx*.15f+11,wz*.15f+23);
                float stones=1-Mathf.SmoothStep(0,1,Mathf.Clamp01((b-3+noise*3)/5));
                float needles=Mathf.Clamp01((Mathf.PerlinNoise(wx*.045f+8,wz*.045f+15)-.48f)*2f)*.65f;
                float dirt=.10f+.06f*noise;
                alpha[z,x,4]=stones;alpha[z,x,0]=(1-stones)*(1-needles)*(1-dirt);
                alpha[z,x,1]=(1-stones)*needles*.82f;alpha[z,x,3]=(1-stones)*needles*.18f;alpha[z,x,2]=(1-stones)*(1-needles)*dirt;
            }
            data.SetAlphamaps(0,0,alpha);
            int grass=BuildGroundCover(data);
            EditorUtility.SetDirty(data);
            var terrainGo=Terrain.CreateTerrainGameObject(data);terrainGo.name="Terrain — patchy woodland and exposed gravel shores";terrainGo.transform.SetParent(root.transform);terrainGo.transform.position=new Vector3(-150,-12,-95);
            var terrain=terrainGo.GetComponent<Terrain>();terrain.materialTemplate=Save(new Material(Shader.Find("HDRP/TerrainLit")),"TerrainHDRP.mat");terrain.heightmapPixelError=2;terrain.basemapDistance=350;terrain.detailObjectDistance=90;terrain.detailObjectDensity=1;terrain.drawInstanced=true;
            var water=Child("River — native HDRP WaterSurface",root.transform).AddComponent<WaterSurface>();
            water.surfaceType=WaterSurfaceType.River;water.geometryType=WaterGeometryType.InstancedQuads;water.transform.position=new Vector3(10,0,90);water.transform.localScale=new Vector3(310,1,370);
            water.repetitionSize=40;water.largeWindSpeed=10;water.largeChaos=.6f;water.largeBand0Multiplier=.3f;water.largeCurrentSpeedValue=1.2f;water.largeOrientationValue=90;
            water.ripples=true;water.ripplesMotionMode=WaterPropertyOverrideMode.Custom;water.ripplesWindSpeed=5;water.ripplesOrientationValue=90;water.ripplesChaos=.35f;
            water.refractionColor=new Color(.02f,.55f,.55f);water.scatteringColor=new Color(0,.4f,.45f).linear;water.absorptionDistance=6f;water.maxRefractionDistance=.6f;
            water.ambientScattering=.35f;water.heightScattering=.12f;water.displacementScattering=.12f;water.startSmoothness=.96f;water.endSmoothness=.88f;
            water.foam=false;water.caustics=true;water.causticsIntensity=.35f;water.causticsPlaneBlendDistance=1;water.tessellation=true;water.maxTessellationFactor=3;water.scriptInteractions=false;water.timeMultiplier=.55f;
            var planar=Child("River planar reflection",root.transform).AddComponent<PlanarReflectionProbe>();planar.transform.position=new Vector3(10,.025f,70);planar.mode=ProbeSettings.Mode.Realtime;planar.realtimeMode=ProbeSettings.RealtimeMode.OnEnable;planar.influenceVolume.boxSize=new Vector3(310,80,370);planar.weight=1;
            var woods=Child("Pine woodland — original authored meshes",root.transform).transform;
            var treePrefabs=Enumerable.Range(1,5).Select(i=>Load<GameObject>(Pines+"Prefabs/Static/Pines/Pine "+i+".prefab")).ToArray();
            var positions=new List<Vector2>();int trees=0;
            for(int i=0;i<9000&&trees<570;i++)
            {
                float x=R(-135,150),z=R(-75,255);var p=new Vector2(x,z);
                if(Bank(x,z)<8.5f||positions.Any(v=>(v-p).sqrMagnitude<23))continue;
                if(Vector2.Distance(p,new Vector2(-16,-34))<12)continue;
                if(z>-28&&z<15&&x>-17&&x<4)continue;
                positions.Add(p);PlacePine(treePrefabs[rng.Next(5)],woods,x,z,R(.95f,1.35f));trees++;
            }
            PlacePine(treePrefabs[1],woods,-24,-17,1.35f);PlacePine(treePrefabs[3],woods,-34,10,1.2f);
            var understorey=Child("Understorey — young pines",root.transform).transform;int young=0;
            for(int i=0;i<220;i++)
            {float x=R(-90,115),z=R(-45,190);if(Bank(x,z)<10||Vector2.Distance(new Vector2(x,z),new Vector2(-16,-34))<8)continue;PlacePine(treePrefabs[rng.Next(5)],understorey,x,z,R(.14f,.33f));young++;}
            var rocks=Enumerable.Range(1,3).Select(i=>Load<GameObject>(Nature+"Rocks/Rocks/Prefabs/prefab_Rock_0"+i+".prefab")).ToArray();
            var shore=Child("Shore stones — above and below water",root.transform).transform;
            for(int i=0;i<260;i++)
            {
                float z=R(-65,180),side=rng.Next(2)==0?-1:1;float x=Center(z)+side*(Width(z)+R(-3,6));
                var rock=Object.Instantiate(rocks[rng.Next(3)],shore);rock.name="Weathered river stone";rock.transform.position=new Vector3(x,Height(x,z)-.12f,z);rock.transform.rotation=Quaternion.Euler(R(-12,12),R(0,360),R(-12,12));rock.transform.localScale=Vector3.one*R(.07f,.32f);
                foreach(var c in rock.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(c);
            }
            EditorSceneManager.SaveScene(scene,ScenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            PlayerSettings.productName="CityForge V5";PlayerSettings.companyName="CityForge";PlayerSettings.runInBackground=true;
            AssetDatabase.SaveAssets();
            Selection.activeGameObject=camera.gameObject;SceneView.lastActiveSceneView?.Frame(new Bounds(camera.transform.position+camera.transform.forward*25,Vector3.one*45),false);
            return $"HDRP forest river prepared: {trees+2} mature pines, {young} young pines, {grass} ground-cover clumps, 260 stones, native HDRP river + planar reflections. Scene: {ScenePath}";
        }
        static void ConfigurePipeline()
        {
            foreach(var guid in AssetDatabase.FindAssets("t:HDRenderPipelineAsset",new[]{"Assets/Settings"}))
            {
                var p=Load<HDRenderPipelineAsset>(AssetDatabase.GUIDToAssetPath(guid));var settings=p.currentPlatformRenderPipelineSettings;
                settings.supportWater=true;settings.supportSSR=true;settings.supportSSAO=true;settings.supportVolumetrics=true;p.currentPlatformRenderPipelineSettings=settings;EditorUtility.SetDirty(p);
            }
        }
        static void ConfigureTextureImports()
        {
            string root=Root+"/Art/Source/RiverSmallRocks/";
            foreach(var name in new[]{"Albedo.jpg","Normal.png","ARM.png","HDRP_Mask.png"})
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(root+name);if(!importer)continue;
                importer.maxTextureSize=2048;importer.wrapMode=TextureWrapMode.Repeat;importer.textureCompression=TextureImporterCompression.Compressed;
                importer.textureType=name=="Normal.png"?TextureImporterType.NormalMap:TextureImporterType.Default;
                importer.sRGBTexture=name=="Albedo.jpg";importer.SaveAndReimport();
            }
        }
        static void BuildLighting(Transform root)
        {
            var profile=ScriptableObject.CreateInstance<VolumeProfile>();profile.name="Forest daylight — physical HDRP";
            var diffusion=profile.Add<DiffusionProfileList>(true);
            diffusion.diffusionProfiles.Override(AssetDatabase.FindAssets("t:DiffusionProfileSettings",new[]{"Assets/NatureManufacture Assets/HD Settings"}).Select(g=>Load<DiffusionProfileSettings>(AssetDatabase.GUIDToAssetPath(g))).ToArray());
            profile.Add<MotionBlur>(true).intensity.Override(0);
            profile.Add<DepthOfField>(true).focusMode.Override(DepthOfFieldMode.Off);
            profile.Add<WaterRendering>(true).enable.Override(true);
            var visual=profile.Add<VisualEnvironment>(true);visual.skyType.Override(SkySettings.GetUniqueID(typeof(PhysicallyBasedSky)));visual.skyAmbientMode.Override(SkyAmbientMode.Dynamic);
            var sky=profile.Add<PhysicallyBasedSky>(true);sky.groundTint.Override(new Color(.15f,.16f,.12f));sky.horizonTint.Override(new Color(.9f,.94f,1));sky.updateMode.Override(EnvironmentUpdateMode.OnChanged);
            var exposure=profile.Add<Exposure>(true);exposure.mode.Override(ExposureMode.Fixed);exposure.fixedExposure.Override(12.2f);
            var fog=profile.Add<Fog>(true);fog.enabled.Override(true);fog.enableVolumetricFog.Override(true);fog.meanFreePath.Override(320);fog.baseHeight.Override(0);fog.maximumHeight.Override(42);fog.depthExtent.Override(180);fog.albedo.Override(new Color(.88f,.91f,.87f));fog.anisotropy.Override(.5f);
            var tone=profile.Add<Tonemapping>(true);tone.mode.Override(TonemappingMode.ACES);
            var bloom=profile.Add<Bloom>(true);bloom.intensity.Override(.07f);bloom.threshold.Override(1.2f);
            var ssr=profile.Add<ScreenSpaceReflection>(true);ssr.enabled.Override(true);ssr.enabledTransparent.Override(true);
            var ao=profile.Add<ScreenSpaceAmbientOcclusion>(true);ao.intensity.Override(.65f);ao.radius.Override(.4f);
            var shadows=profile.Add<HDShadowSettings>(true);shadows.maxShadowDistance.Override(150);
            var volume=Child("Daylight, volumetric atmosphere and exposure",root).AddComponent<Volume>();volume.isGlobal=true;volume.priority=10;volume.sharedProfile=SaveProfile(profile);
        }
        static VolumeProfile SaveProfile(VolumeProfile profile)
        {
            string path=Art+"/ForestDaylight.asset";
            var target=AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if(!target)
            {
                AssetDatabase.CreateAsset(profile,path);target=profile;
            }
            else
            {
                foreach(var old in target.components.ToArray())
                    if(old&&AssetDatabase.GetAssetPath(old)==path)Object.DestroyImmediate(old,true);
                target.components.Clear();
                target.components.AddRange(profile.components);
                Object.DestroyImmediate(profile);
            }
            foreach(var component in target.components)
                if(!AssetDatabase.Contains(component))AssetDatabase.AddObjectToAsset(component,target);
            EditorUtility.SetDirty(target);return target;
        }

        static Material PineMaterial(Material source)
        {
            if(pineMaterials.TryGetValue(source,out var cached))return cached;
            var material=new Material(Shader.Find("HDRP/Lit"));material.name=source.name+" HDRP";
            string textureRoot=Pines+"Textures/"+(source.name.Contains("billboard")?"billboards/":"");
            var albedo=AssetDatabase.LoadAssetAtPath<Texture2D>(textureRoot+source.name+"_color.png");
            var normal=AssetDatabase.LoadAssetAtPath<Texture2D>(textureRoot+source.name+"_normal.png");
            if(!albedo)throw new InvalidOperationException("Missing pine albedo: "+source.name);
            material.SetTexture("_BaseColorMap",albedo);material.SetTexture("_NormalMap",normal);
            material.SetColor("_BaseColor",Color.white);material.SetFloat("_Metallic",0);material.SetFloat("_Smoothness",.18f);
            bool foliage=source.name.Contains("leaves")||source.name.Contains("billboard");
            if(foliage){material.SetFloat("_AlphaCutoffEnable",1);material.SetFloat("_AlphaCutoff",.25f);material.SetFloat("_DoubleSidedEnable",1);material.SetFloat("_DoubleSidedNormalMode",0);material.SetFloat("_UseShadowThreshold",1);material.SetFloat("_AlphaCutoffShadow",.3f);}
            HDShaderUtils.ResetMaterialKeywords(material);material.enableInstancing=true;
            material=Save(material,"Pine_"+source.name+".mat");pineMaterials[source]=material;return material;
        }
        static void PlacePine(GameObject source,Transform parent,float x,float z,float scale)
        {
            var tree=Object.Instantiate(source,parent);tree.name="Pine "+source.name;tree.transform.position=new Vector3(x,Height(x,z)-.05f,z);tree.transform.rotation=Quaternion.Euler(0,R(0,360),0);tree.transform.localScale=Vector3.one*scale;
            foreach(var r in tree.GetComponentsInChildren<Renderer>(true))r.sharedMaterials=r.sharedMaterials.Select(PineMaterial).ToArray();
            foreach(var c in tree.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(c);
        }
        static int BuildGroundCover(TerrainData data)
        {
            data.SetDetailResolution(512,16);
            var names=new[]{"01_detailed_1","01_detailed_2","02_detailed_1","03_1"};
            data.detailPrototypes=names.Select(n=>new DetailPrototype{prototype=Load<GameObject>(Nature+"Grass/Prefabs Unity Terrain Grass/prefab_Terrain_grass_meadow_"+n+".prefab"),renderMode=DetailRenderMode.VertexLit,usePrototypeMesh=true,useInstancing=true,minWidth=.65f,maxWidth=1.1f,minHeight=.55f,maxHeight=.9f,noiseSpread=.35f,healthyColor=Color.white,dryColor=Color.white}).ToArray();
            int total=0;
            for(int layer=0;layer<4;layer++)
            {
                var details=new int[512,512];
                for(int z=0;z<512;z++)for(int x=0;x<512;x++)
                {
                    float wx=x/511f*320-150,wz=z/511f*380-95,b=Bank(wx,wz);if(b<5)continue;
                    float patch=Mathf.PerlinNoise(wx*.1f+12,wz*.1f+5);float needles=Mathf.PerlinNoise(wx*.045f+8,wz*.045f+15);
                    float density=Mathf.Clamp01((patch-.28f)*2.2f)*(needles>.6f?.45f:1f);
                    if(rng.NextDouble()>density*(layer==1?.22:.55))continue;
                    int count=layer==3?2:1;details[z,x]=count;total+=count;
                }
                data.SetDetailLayer(0,0,layer,details);
            }
            return total;
        }
    }
}
