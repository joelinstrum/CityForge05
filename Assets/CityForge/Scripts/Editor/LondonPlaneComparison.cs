using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using Object=UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class LondonPlaneComparison
    {
        const string Source="Assets/CityForge/Art/Source/LondonPlanesV4/";
        const string Art="Assets/CityForge/Art/LondonPlanesHDRP/";
        public const string ScenePath="Assets/CityForge/Scenes/LondonPlaneComparison.unity";
        [Serializable] class Spec { public string name; public float height; public MaterialSpec[] materials; }
        [Serializable] class MaterialSpec { public string name; public bool normal; public bool cutout; }
        static Bounds BoundsOf(GameObject tree)
        {
            var renderers=tree.GetComponentsInChildren<Renderer>(true);
            var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);return bounds;
        }
        static readonly Dictionary<string,Material> materialCache=new Dictionary<string,Material>();
        static Material MaterialFor(MaterialSpec spec)
        {
            if(materialCache.TryGetValue(spec.name,out var cached))return cached;
            string albedoPath=Source+spec.name+".png";
            var importer=(TextureImporter)AssetImporter.GetAtPath(albedoPath);
            importer.textureType=TextureImporterType.Default;importer.maxTextureSize=2048;
            importer.alphaIsTransparency=spec.cutout;importer.mipmapEnabled=true;
            importer.mipMapsPreserveCoverage=spec.cutout;importer.alphaTestReferenceValue=.3f;importer.SaveAndReimport();
            string path=Art+spec.name+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m){m=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(m,path);}
            m.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(albedoPath));
            m.SetColor("_BaseColor",Color.white);m.SetFloat("_Metallic",0);m.SetFloat("_Smoothness",.12f);
            if(spec.normal)
            {
                string np=Source+spec.name+"_Normal.png";var ni=(TextureImporter)AssetImporter.GetAtPath(np);
                ni.textureType=TextureImporterType.NormalMap;ni.maxTextureSize=2048;ni.SaveAndReimport();
                m.SetTexture("_NormalMap",AssetDatabase.LoadAssetAtPath<Texture2D>(np));
            }
            if(spec.cutout)
            {
                m.SetFloat("_AlphaCutoffEnable",1);m.SetFloat("_AlphaCutoff",.3f);
                m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_DoubleSidedNormalMode",0);
                m.SetFloat("_UseShadowThreshold",1);m.SetFloat("_AlphaCutoffShadow",.3f);
            }
            HDMaterial.ValidateMaterial(m);m.enableInstancing=true;EditorUtility.SetDirty(m);materialCache[spec.name]=m;return m;
        }
        static GameObject Model(string name,Transform parent)
        {
            string path=Source+name+".fbx";
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
            importer.SaveAndReimport();
            var tree=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path),parent);
            var spec=JsonUtility.FromJson<Spec>(File.ReadAllText(Source+name+".json"));
            var materials=spec.materials.ToDictionary(m=>m.name,MaterialFor);
            foreach(var renderer in tree.GetComponentsInChildren<Renderer>(true))
            {
                renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>m!=null && materials.TryGetValue(m.name,out var replacement)?replacement:throw new InvalidOperationException("Missing London-plane material: "+m?.name)).ToArray();
                renderer.shadowCastingMode=ShadowCastingMode.TwoSided;
            }
            return tree;
        }
        public static GameObject Prepare(char variant)
        {
            string name="LondonPlane"+variant;
            var spec=JsonUtility.FromJson<Spec>(File.ReadAllText(Source+name+".json"));
            var root=new GameObject(name+" — HDRP");
            try
            {
                var near=Model(name,root.transform);var bounds=BoundsOf(near);
                float scale=spec.height/bounds.size.y;near.transform.localScale*=scale;
                bounds=BoundsOf(near);var offset=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
                near.transform.position-=offset;
                var far=Model(name+"_LOD1",root.transform);far.transform.localScale*=scale;far.transform.position-=offset;
                var lod=root.AddComponent<LODGroup>();lod.SetLODs(new[]{new LOD(.08f,near.GetComponentsInChildren<Renderer>(true)),new LOD(.001f,far.GetComponentsInChildren<Renderer>(true))});lod.RecalculateBounds();
                return PrefabUtility.SaveAsPrefabAsset(root,Art+name+".prefab");
            }
            finally{Object.DestroyImmediate(root);}
        }
        [MenuItem("CityForge V5/Trees/Build London Plane Comparison")]
        public static string Build()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode first.");
            Directory.CreateDirectory(Art);AssetDatabase.Refresh();materialCache.Clear();
            var prefabs="ABCD".Select(Prepare).ToArray();
            var scene=EditorSceneManager.OpenScene(TestDistrictBuilder.Path);
            EditorSceneManager.SaveScene(scene,ScenePath);
            var group=new GameObject("London plane comparison — A B C D");
            var terrain=Object.FindFirstObjectByType<Terrain>();
            int cleared=0;
            for(int i=0;i<4;i++)
            {
                var point=new Vector3(-130+i*35,0,-35);
                foreach(var name in new[]{"Woodland — measured canopy target 27.5 percent","Understorey — young pines"})
                {
                    var woods=GameObject.Find(name);if(!woods)continue;
                    foreach(var child in woods.transform.Cast<Transform>().ToArray())
                        if((child.position.x>-155 && child.position.x<0 && child.position.z>-125 && child.position.z<25) || Vector2.Distance(new Vector2(child.position.x,child.position.z),new Vector2(point.x,point.z))<13){Object.DestroyImmediate(child.gameObject);cleared++;}
                }
                point.y=terrain.SampleHeight(point)+terrain.transform.position.y;
                var tree=(GameObject)PrefabUtility.InstantiatePrefab(prefabs[i]);tree.transform.SetParent(group.transform);
                tree.transform.position=point;tree.name="London Plane "+"ABCD"[i];
            }
            var controller=Object.FindFirstObjectByType<TestDistrictController>();
            controller.customArrival=true;controller.arrivalFocus=new Vector3(-77.5f,0,-35);
            controller.arrivalZoom=6;controller.arrivalPitch=8;controller.arrivalHeading=0;
            controller.comparisonNote="London plane A / B / C / D — left to right · 18 m tall · Original summer textures · Two mesh LODs";
            EditorSceneManager.SaveScene(scene,ScenePath);AssetDatabase.SaveAssets();
            return $"Four HDRP London planes prepared, 18 m each, both original mesh tiers. Comparison saved separately; {cleared} nearby pine instances cleared only here. {ScenePath}";
        }
        [MenuItem("CityForge V5/Trees/Open London Plane Comparison")]
        static void Open()
        {if(EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())EditorSceneManager.OpenScene(ScenePath);}
    }
}
