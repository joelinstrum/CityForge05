using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class NativeForestPlanting
    {
        const string Source="Assets/NatureManufacture Assets/Forest Environment Dynamic Nature/";
        public const string TreesName="NatureManufacture — woodland trees";
        const string FernsName="NatureManufacture — woodland ferns";
        static GameObject Place(string path,Transform parent,Terrain terrain,Vector3 point,float yaw,float scale=1)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(Source+path);
            if(!prefab)throw new InvalidOperationException("Missing selected HDRP Forest asset: "+path);
            var obj=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            obj.transform.SetParent(parent,false);point.y=terrain.SampleHeight(point)+terrain.transform.position.y;
            obj.transform.SetPositionAndRotation(point,Quaternion.Euler(0,yaw,0));obj.transform.localScale*=scale;
            // Keep full mesh crowns at normal district distances, leaving cross cards for far zooms.
            foreach(var group in obj.GetComponentsInChildren<LODGroup>(true))
            {
                var lods=group.GetLODs();
                bool cross=lods.Length>1 && lods[lods.Length-1].renderers.Any(r=>r && r.sharedMaterials.Any(m=>m && m.shader.name.EndsWith("/Cross")));
                if(!cross)continue;
                int meshes=lods.Length-1;
                for(int i=0;i<meshes;i++)lods[i].screenRelativeTransitionHeight=Mathf.Exp(Mathf.Lerp(Mathf.Log(.12f),Mathf.Log(.008f),meshes==1?0:i/(float)(meshes-1)));
                lods[lods.Length-1].screenRelativeTransitionHeight=.001f;group.SetLODs(lods);
            }
            return obj;
        }
        public static GameObject[] Plant(GameObject root)
        {
            foreach(string name in new[]{TreesName,FernsName}){var old=root.transform.Find(name);if(old)Object.DestroyImmediate(old.gameObject);}
            var trees=new GameObject(TreesName);trees.transform.SetParent(root.transform,false);
            var ferns=new GameObject(FernsName);ferns.transform.SetParent(root.transform,false);
            var terrain=root.GetComponentInChildren<Terrain>();
            var mature=new[]{new Vector3(45,0,8),new Vector3(-30,0,64)};
            var young=new[]{new Vector3(-14,0,38),new Vector3(43,0,32),new Vector3(66,0,8)};
            foreach(var point in mature.Concat(young))
                foreach(string name in new[]{"Woodland — measured canopy target 27.5 percent","Pine woodland — original authored meshes","Understorey — young pines"})
                {
                    var woods=root.transform.Find(name);if(!woods)continue;
                    foreach(var tree in woods.Cast<Transform>().ToArray())
                        if(Vector2.Distance(new Vector2(point.x,point.z),new Vector2(tree.position.x,tree.position.z))<(mature.Contains(point)?6:3.5f))Object.DestroyImmediate(tree.gameObject);
                }
            int index=0;
            foreach(var point in mature)Place("Beech Trees/Prefabs/prefab_beech_tree_02.prefab",trees.transform,terrain,point,index++*117+35);
            foreach(var point in young)Place("Beech Trees/Prefabs/prefab_beech_tree_00_C.prefab",trees.transform,terrain,point,index++*73);
            foreach(var point in new[]{new Vector3(-20,0,32),new Vector3(-13,0,46),new Vector3(48,0,20),new Vector3(10,0,30)})
                Place("Beech Trees/Prefabs/prefab_beech_plant_01.prefab",trees.transform,terrain,point,index++*57);
            var rng=new System.Random(6117);
            foreach(var centre in new[]{new Vector3(-18,0,-4),new Vector3(7,0,7),new Vector3(-14,0,37),new Vector3(47,0,13)})
                for(int i=0;i<7;i++)
                {
                    var p=centre+new Vector3((float)rng.NextDouble()*5-2.5f,0,(float)rng.NextDouble()*5-2.5f);
                    if(ForestRiverFoundation.Bank(p.x,p.z)<2.5f)continue;
                    Place("Foliage and Grass/Prefabs/prefab_fern_01_"+(i%2==0?1:3)+".prefab",ferns.transform,terrain,p,(float)rng.NextDouble()*360,.9f+(float)rng.NextDouble()*.35f);
                }
            return trees.transform.Cast<Transform>().Select(t=>t.gameObject).ToArray();
        }
        [MenuItem("CityForge V5/Trees/Plant NatureManufacture Forest Selection")]
        public static string Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode first.");
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.path!=TestDistrictBuilder.Path)throw new InvalidOperationException("Open TestDistrict first.");
            var controller=Object.FindFirstObjectByType<TestDistrictController>();
            var planted=Plant(controller.gameObject);LondonPlanePlanting.UpdateStatistics(controller.gameObject);
            EditorSceneManager.SaveScene(scene);AssetDatabase.SaveAssets();
            return $"Added {planted.Length} authored HDRP trees/saplings and {controller.transform.Find(FernsName).childCount} fern clumps; district {controller.treeCount} trees, {controller.canopyCoverage:P2} estimated canopy. Existing house, London planes, water and lighting retained.";
        }
    }
}
