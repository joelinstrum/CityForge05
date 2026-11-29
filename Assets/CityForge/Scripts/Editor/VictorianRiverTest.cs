using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Rendering.HighDefinition;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class VictorianRiverTest
    {
        const string Art="Assets/CityForge/Art/PaintedLadyHDRP";
        public const string ScenePath="Assets/CityForge/Scenes/ForestRiverVictorian.unity";
        static string Remap(string p)=>p.Replace("Assets/CityForge/Resources/","Assets/CityForge/Art/Source/V4/");
        static float F(JToken token)=>token==null?0:token.Value<float>();
        static Vector3 V(JToken t)=>new Vector3(F(t[0]),F(t[1]),F(t[2]));
        static Color C(JToken t)=>new Color(F(t[0]),F(t[1]),F(t[2]),F(t[3]));
        static Texture Texture(string path)=>string.IsNullOrEmpty(path)?null:AssetDatabase.LoadAssetAtPath<Texture>(Remap(path))??throw new InvalidOperationException("Missing Victorian texture: "+path);
        static Material Material(JToken source)
        {
            int index=source.Value<int>("index");var material=new Material(Shader.Find("HDRP/Lit"));material.name=source.Value<string>("name")+" — HDRP";
            var textures=source["textures"];string day=source.Value<string>("dayMap");
            material.SetTexture("_BaseColorMap",Texture(string.IsNullOrEmpty(day)?textures.Value<string>("_BaseMap"):day));
            material.SetColor("_BaseColor",C(source["baseColor"]));
            material.SetTextureScale("_BaseColorMap",new Vector2(F(source["baseScale"][0]),F(source["baseScale"][1])));
            material.SetTextureOffset("_BaseColorMap",new Vector2(F(source["baseOffset"][0]),F(source["baseOffset"][1])));
            material.SetTexture("_NormalMap",Texture(textures.Value<string>("_BumpMap")));material.SetFloat("_NormalScale",source.Value<float>("bumpScale"));
            material.SetFloat("_Metallic",source.Value<float>("metallic"));material.SetFloat("_Smoothness",source.Value<float>("smoothness"));
            var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"/Masks/Mask-"+index.ToString("00")+".png");
            if(mask){material.SetTexture("_MaskMap",mask);material.SetFloat("_SmoothnessRemapMin",0);material.SetFloat("_SmoothnessRemapMax",source.Value<float>("smoothness"));}
            if(source.Value<bool>("twoSided")){material.SetFloat("_DoubleSidedEnable",1);material.SetFloat("_DoubleSidedNormalMode",0);}
            if(source.Value<bool>("alphaClip")){material.SetFloat("_AlphaCutoffEnable",1);material.SetFloat("_AlphaCutoff",source.Value<float>("cutoff"));}
            if(source.Value<bool>("transparent"))
            {
                material.SetFloat("_SurfaceType",1);material.SetFloat("_BlendMode",0);material.SetFloat("_EnableBlendModePreserveSpecularLighting",1);material.SetFloat("_ZWrite",0);material.renderQueue=3000;
            }
            if(!string.IsNullOrEmpty(day))
            {
                material.SetTexture("_EmissiveColorMap",Texture(day));material.SetColor("_EmissiveColor",C(source["roomEmission"])*source.Value<float>("dayStrength")*1000f);
                material.SetFloat("_EmissiveExposureWeight",1);
            }
            // Unlit exterior fixture emission is off for this daylight comparison.
            HDShaderUtils.ResetMaterialKeywords(material);material.enableInstancing=true;
            string path=Art+"/HDRP-"+index.ToString("00")+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(old){EditorUtility.CopySerialized(material,old);Object.DestroyImmediate(material);return old;}
            AssetDatabase.CreateAsset(material,path);return material;
        }
        static Mesh Mesh(string path,long id)
        {
            return AssetDatabase.LoadAllAssetsAtPath(Remap(path)).OfType<Mesh>().Single(mesh=>{AssetDatabase.TryGetGUIDAndLocalFileIdentifier(mesh,out string guid,out long local);return local==id;});
        }
        static GameObject Tier(JToken tier,Material[] materials,Transform parent)
        {
            var nodes=(JArray)tier["nodes"];var objects=new GameObject[nodes.Count];
            for(int i=0;i<nodes.Count;i++)
            {
                var node=nodes[i];var go=new GameObject(node.Value<string>("name"));objects[i]=go;int ancestor=node.Value<int>("parent");go.transform.SetParent(ancestor<0?parent:objects[ancestor].transform,false);
                go.transform.localPosition=V(node["position"]);var q=node["rotation"];go.transform.localRotation=new Quaternion(F(q[0]),F(q[1]),F(q[2]),F(q[3]));go.transform.localScale=V(node["scale"]);
                string path=node.Value<string>("meshPath");
                if(!string.IsNullOrEmpty(path))
                {
                    var mesh=Mesh(path,node.Value<long>("meshId"));go.AddComponent<MeshFilter>().sharedMesh=mesh;var renderer=go.AddComponent<MeshRenderer>();
                    renderer.sharedMaterials=node["materials"].Select(n=>materials[n.Value<int>()]).ToArray();renderer.shadowCastingMode=(ShadowCastingMode)node.Value<int>("castShadows");renderer.enabled=node.Value<bool>("rendererEnabled");
                }
                go.SetActive(node.Value<bool>("active"));
            }
            return objects[0];
        }
        [MenuItem("CityForge V5/Place Painted Lady by River")]
        static void BuildMenu()=>Build();
        public static string Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Place outside Play mode.");
            AssetDatabase.Refresh();
            var scene=EditorSceneManager.OpenScene(ForestRiverFoundation.ScenePath,OpenSceneMode.Single);
            var manifest=JObject.Parse(File.ReadAllText(Art+"/V4-Source-Manifest.json"));
            foreach(var guid in AssetDatabase.FindAssets("t:Texture2D",new[]{Art+"/Masks"}))
            {var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));importer.sRGBTexture=false;importer.textureCompression=TextureImporterCompression.Compressed;importer.SaveAndReimport();}
            var materials=manifest["materials"].Select(Material).ToArray();
            var terrain=Object.FindFirstObjectByType<Terrain>();var original=terrain.terrainData;
            string terrainPath=Art+"/RiverWithVictorian.asset";var data=AssetDatabase.LoadAssetAtPath<TerrainData>(terrainPath);
            if(!data){data=Object.Instantiate(original);data.name="River terrain — Victorian test pad";AssetDatabase.CreateAsset(data,terrainPath);}
            terrain.terrainData=data;var collider=terrain.GetComponent<TerrainCollider>();if(collider)collider.terrainData=data;
            const float x=-6,z=16;float elevation=ForestRiverFoundation.Height(x,z);
            int resolution=data.heightmapResolution;var heights=original.GetHeights(0,0,resolution,resolution);
            for(int iz=0;iz<resolution;iz++)for(int ix=0;ix<resolution;ix++)
            {
                float wx=terrain.transform.position.x+ix/(resolution-1f)*data.size.x,wz=terrain.transform.position.z+iz/(resolution-1f)*data.size.z;
                float edge=Mathf.Max(Mathf.Abs(wx-x)-4.3f,Mathf.Abs(wz-z)-10.2f);float blend=1-Mathf.SmoothStep(0,1,Mathf.Clamp01(edge/3));
                if(blend>0)heights[iz,ix]=Mathf.Lerp(heights[iz,ix],(elevation-terrain.transform.position.y)/data.size.y,blend);
            }
            data.SetHeights(0,0,heights);
            int removed=0;
            foreach(var group in new[]{"Pine woodland — original authored meshes","Understorey — young pines","Shore stones — above and below water"})
            {
                var root=GameObject.Find(group);if(!root)continue;
                foreach(Transform child in root.transform.Cast<Transform>().ToArray())
                {
                    var p=child.position;bool inLot=Mathf.Abs(p.x-x)<7&&Mathf.Abs(p.z-z)<14;
                    Vector2 a=new Vector2(-16,-13),b=new Vector2(x,z),point=new Vector2(p.x,p.z),ab=b-a;float t=Mathf.Clamp01(Vector2.Dot(point-a,ab)/ab.sqrMagnitude);bool blocksView=Vector2.Distance(point,a+t*ab)<3.2f;
                    if(inLot||blocksView){Object.DestroyImmediate(child.gameObject);removed++;}
                }
            }
            for(int layer=0;layer<data.detailPrototypes.Length;layer++)
            {
                var details=data.GetDetailLayer(0,0,data.detailWidth,data.detailHeight,layer);
                for(int iz=0;iz<data.detailHeight;iz++)for(int ix=0;ix<data.detailWidth;ix++)
                {float wx=terrain.transform.position.x+ix/(data.detailWidth-1f)*data.size.x,wz=terrain.transform.position.z+iz/(data.detailHeight-1f)*data.size.z;if(Mathf.Abs(wx-x)<4.4f&&Mathf.Abs(wz-z)<10.4f)details[iz,ix]=0;}
                data.SetDetailLayer(0,0,layer,details);
            }
            var building=new GameObject("Painted Lady — HDRP riverside test");building.transform.position=new Vector3(x,elevation+.015f,z);building.transform.rotation=Quaternion.Euler(0,180,0);
            var near=Tier(manifest["tiers"][0],materials,building.transform);var medium=Tier(manifest["tiers"][1],materials,building.transform);
            var lod=building.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.12f,near.GetComponentsInChildren<Renderer>(true)),new LOD(.003f,medium.GetComponentsInChildren<Renderer>(true))});lod.RecalculateBounds();
            var placedPosition=building.transform.position;var placedRotation=building.transform.rotation;
            building.transform.SetPositionAndRotation(Vector3.zero,Quaternion.identity);
            PrefabUtility.SaveAsPrefabAsset(building,Art+"/PaintedLady-HDRP.prefab");
            building.transform.SetPositionAndRotation(placedPosition,placedRotation);
            var camera=Camera.main;camera.transform.position=new Vector3(-16,9,-13);camera.transform.LookAt(new Vector3(6,9,13));camera.fieldOfView=59;
            RenderSettings.sun.transform.rotation=Quaternion.Euler(36,35,0);
            Object.FindFirstObjectByType<PlanarReflectionProbe>().RequestRenderNextUpdate();
            EditorUtility.SetDirty(data);AssetDatabase.SaveAssets();EditorSceneManager.SaveScene(scene,ScenePath);EditorBuildSettings.scenes=new[]{new EditorBuildSettingsScene(ScenePath,true)};
            Selection.activeGameObject=building;
            return $"Painted Lady placed at {building.transform.position}; Near {manifest["tiers"][0]["triangles"]} / Medium {manifest["tiers"][1]["triangles"]} triangles; {materials.Length} HDRP materials; cleared {removed} local scenery instances. Original river terrain preserved.";
        }
    }
}
