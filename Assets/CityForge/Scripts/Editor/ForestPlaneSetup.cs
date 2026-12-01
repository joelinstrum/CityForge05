using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
public static class ForestPlaneSetup {
 const string Original="Assets/CityForge/Art/LondonPlanesHDRP/";
 public const string Folder="Assets/CityForge/Art/ForestPlanesHDRP/";
 [MenuItem("CityForge V5/Forest Canopy Lab/Prepare Forest Plane family")]
 public static void Prepare(){var prefabs=EnsureFamily();var cluster=AssetDatabase.LoadAssetAtPath<ForestClusterDefinition>("Assets/CityForge/Resources/ForestCanopyLab/ForestCluster.asset");if(cluster!=null){cluster.edgeTrees=prefabs;EditorUtility.SetDirty(cluster);}AssetDatabase.SaveAssets();}
 public static GameObject[] EnsureFamily(){Directory.CreateDirectory(Folder);AssetDatabase.Refresh();var result=new GameObject[4];var materials=new Dictionary<int,Material>();for(int i=0;i<4;i++){char suffix=(char)('A'+i);string path=Folder+"ForestPlane"+suffix+".prefab";var existing=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(existing!=null){result[i]=existing;continue;}var root=PrefabUtility.LoadPrefabContents(Original+"LondonPlane"+suffix+".prefab");try{root.name="Forest Plane "+suffix;foreach(var child in root.GetComponentsInChildren<Transform>(true))if(child!=root.transform)child.name=child.name.Replace("LondonPlane","ForestPlane");foreach(var renderer in root.GetComponentsInChildren<Renderer>(true)){var source=renderer.sharedMaterials;var copies=new Material[source.Length];for(int j=0;j<source.Length;j++){var material=source[j];if(!materials.TryGetValue(material.GetInstanceID(),out var copy)){string materialPath=Folder+"ForestPlane_"+material.name+".mat";copy=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(copy==null){copy=new Material(material){name="Forest Plane - "+material.name,enableInstancing=true};bool leaf=material.name.IndexOf("Leaf",System.StringComparison.OrdinalIgnoreCase)>=0||material.name.IndexOf("Leaves",System.StringComparison.OrdinalIgnoreCase)>=0;if(leaf)copy.SetColor("_BaseColor",material.GetColor("_BaseColor")*new Color(.57f,.72f,.46f));HDMaterial.ValidateMaterial(copy);AssetDatabase.CreateAsset(copy,materialPath);}materials.Add(material.GetInstanceID(),copy);}copies[j]=copy;}renderer.sharedMaterials=copies;}result[i]=PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}}
 AssetDatabase.SaveAssets();return result;}
}
}
