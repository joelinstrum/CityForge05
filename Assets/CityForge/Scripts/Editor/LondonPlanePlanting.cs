using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Object=UnityEngine.Object;

namespace CityForge.V5.Editor
{
    public static class LondonPlanePlanting
    {
        const string GroupName="London planes — Victorian riverside";
        public static GameObject[] Plant(GameObject root)
        {
            var previous=root.transform.Find(GroupName);if(previous)Object.DestroyImmediate(previous.gameObject);
            var group=new GameObject(GroupName);group.transform.SetParent(root.transform,false);
            var terrain=root.GetComponentInChildren<Terrain>();
            var points=new[]{new Vector3(-15,0,50),new Vector3(12,0,12),new Vector3(58,0,25)};
            var variants=new[]{'D','C','B'};
            var trees=new GameObject[3];
            for(int i=0;i<points.Length;i++)
            {
                var point=points[i];
                foreach(string name in new[]{"Woodland — measured canopy target 27.5 percent","Pine woodland — original authored meshes","Understorey — young pines"})
                {
                    var woods=root.transform.Find(name);if(!woods)continue;
                    foreach(var child in woods.Cast<Transform>().ToArray())
                        if(Vector2.Distance(new Vector2(point.x,point.z),new Vector2(child.position.x,child.position.z))<9 || (Mathf.Abs(child.position.x+16)<5 && child.position.z>-10 && child.position.z<43))
                            Object.DestroyImmediate(child.gameObject);
                }
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CityForge/Art/LondonPlanesHDRP/LondonPlane"+variants[i]+".prefab");
                if(!prefab)throw new InvalidOperationException("Prepare HDRP London plane prefabs first.");
                var tree=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
                tree.transform.SetParent(group.transform);point.y=terrain.SampleHeight(point)+terrain.transform.position.y;
                tree.transform.SetPositionAndRotation(point,Quaternion.Euler(0,i*47,0));
                tree.name="London Plane "+variants[i]+" — house garden";trees[i]=tree;
            }
            return trees;
        }
        public static void UpdateStatistics(GameObject root)
        {
            var controller=root.GetComponent<TestDistrictController>();
            var trees=new System.Collections.Generic.List<GameObject>();
            foreach(string name in new[]{"Woodland — measured canopy target 27.5 percent","Understorey — young pines",GroupName,NativeForestPlanting.TreesName})
            {var group=root.transform.Find(name);if(group)trees.AddRange(group.Cast<Transform>().Select(t=>t.gameObject));}
            controller.treeCount=trees.Count;
            const int n=256;const float step=4;var region=CityScale.TestDistrictBounds;
            var land=new bool[n,n];var covered=new bool[n,n];int dry=0,canopy=0;
            for(int z=0;z<n;z++)for(int x=0;x<n;x++)
            {land[z,x]=ForestRiverFoundation.Bank(region.xMin+(x+.5f)*step,region.yMin+(z+.5f)*step)>=0;if(land[z,x])dry++;}
            foreach(var tree in trees)
            {
                var renderers=tree.GetComponentsInChildren<Renderer>(true);if(renderers.Length==0)continue;
                var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
                float rx=Mathf.Max(1,bounds.extents.x*.9f),rz=Mathf.Max(1,bounds.extents.z*.9f);
                int left=Mathf.Clamp(Mathf.FloorToInt((bounds.center.x-rx-region.xMin)/step),0,n-1),right=Mathf.Clamp(Mathf.CeilToInt((bounds.center.x+rx-region.xMin)/step),0,n-1);
                int low=Mathf.Clamp(Mathf.FloorToInt((bounds.center.z-rz-region.yMin)/step),0,n-1),high=Mathf.Clamp(Mathf.CeilToInt((bounds.center.z+rz-region.yMin)/step),0,n-1);
                for(int z=low;z<=high;z++)for(int x=left;x<=right;x++)
                {
                    float dx=(region.xMin+(x+.5f)*step-bounds.center.x)/rx,dz=(region.yMin+(z+.5f)*step-bounds.center.z)/rz;
                    if(dx*dx+dz*dz<=1 && land[z,x] && !covered[z,x]){covered[z,x]=true;canopy++;}
                }
            }
            controller.canopyCoverage=canopy/(float)dry;
        }
        [MenuItem("CityForge V5/Trees/Plant London Planes Near House")]
        public static string Apply()
        {
            if(EditorApplication.isPlaying)throw new InvalidOperationException("Exit Play mode before planting.");
            var scene=UnityEngine.SceneManagement.SceneManager.GetActiveScene();
            if(scene.path!=TestDistrictBuilder.Path)throw new InvalidOperationException("Open TestDistrict first.");
            var controller=Object.FindFirstObjectByType<TestDistrictController>();var root=controller.gameObject;
            Plant(root);
            UpdateStatistics(root);
            EditorSceneManager.SaveScene(scene);
            return $"Saved 3 London planes near the house; {controller.treeCount} total trees; canopy {controller.canopyCoverage:P2}.";
        }
    }
}
