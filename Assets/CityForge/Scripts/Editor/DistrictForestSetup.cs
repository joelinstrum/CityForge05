using UnityEngine;
using UnityEditor;
using System.Linq;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
public static class DistrictForestSetup {
 [MenuItem("CityForge V5/Trees/Prepare Bay Pilot Grove")]
 public static void Prepare(){const string folder="Assets/CityForge/Resources/Forest";System.IO.Directory.CreateDirectory(folder);AssetDatabase.Refresh();string path=folder+"/DistrictForestPalette.asset";var p=AssetDatabase.LoadAssetAtPath<DistrictForestPalette>(path);if(p==null){p=ScriptableObject.CreateInstance<DistrictForestPalette>();AssetDatabase.CreateAsset(p,path);}const string source="Assets/NatureManufacture Assets/Forest Environment Dynamic Nature/";
 p.mature=AssetDatabase.LoadAssetAtPath<GameObject>(source+"Beech Trees/Prefabs/prefab_beech_tree_02.prefab");p.young=AssetDatabase.LoadAssetAtPath<GameObject>(source+"Beech Trees/Prefabs/prefab_beech_tree_00_C.prefab");p.sapling=AssetDatabase.LoadAssetAtPath<GameObject>(source+"Beech Trees/Prefabs/prefab_beech_plant_01.prefab");p.ferns=new[]{AssetDatabase.LoadAssetAtPath<GameObject>(source+"Foliage and Grass/Prefabs/prefab_fern_01_1.prefab"),AssetDatabase.LoadAssetAtPath<GameObject>(source+"Foliage and Grass/Prefabs/prefab_fern_01_3.prefab")};if(!p.mature||!p.young||!p.sapling||!p.ferns[0]||!p.ferns[1])throw new System.InvalidOperationException("Forest selection missing");p.canopyVariants=new[]{"01","02","03","04","05","06","07","08","09"}.Select(n=>AssetDatabase.LoadAssetAtPath<GameObject>(source+"Beech Trees/Prefabs/prefab_beech_tree_"+n+".prefab")).ToArray();if(p.canopyVariants.Any(t=>t==null))throw new System.InvalidOperationException("Forest canopy variant missing");p.diffusionProfiles=AssetDatabase.FindAssets("t:DiffusionProfileSettings",new[]{"Assets/NatureManufacture Assets/HD Settings"}).Select(g=>AssetDatabase.LoadAssetAtPath<DiffusionProfileSettings>(AssetDatabase.GUIDToAssetPath(g))).ToArray();EditorUtility.SetDirty(p);AssetDatabase.SaveAssets();}
}
}
