using System.Reflection;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEngine;
namespace CityForge.V5.Editor {
[CustomEditor(typeof(TerrainCoverProfile))]
public sealed class TerrainCoverProfileEditor:UnityEditor.Editor {
 [MenuItem("CityForge V5/Ground Material Controls")]
 static void SelectControls(){var profile=AssetDatabase.LoadAssetAtPath<TerrainCoverProfile>("Assets/CityForge/Resources/TerrainCover/GroundCover.asset");Selection.activeObject=profile;EditorGUIUtility.PingObject(profile);}
 public override void OnInspectorGUI(){DrawDefaultInspector();EditorGUILayout.HelpBox("Brightness and saturation affect albedo only. Macro contrast changes broad blends; detail strength restores medium-scale color breakup. Apply rebakes the ground material and refreshes the active Bay district without changing lighting, water or heights.",MessageType.Info);
 if(GUILayout.Button("Rebake and apply ground material")){serializedObject.ApplyModifiedProperties();AssetDatabase.SaveAssets();TerrainCoverSetup.Prepare();if(((TerrainCoverProfile)target).shorelineLayers!=null&&((TerrainCoverProfile)target).shorelineLayers.Length==2)ShorelineSandSetup.Prepare();RefreshActive((TerrainCoverProfile)target);}}
 public static bool RefreshActive(TerrainCoverProfile profile){var district=Object.FindFirstObjectByType<BayDistrictView>();if(district==null)return false;var match=Regex.Match(district.name,@"Bay district (\d+),(\d+)");if(!match.Success)return false;var terrain=district.GetComponentInChildren<Terrain>();var field=typeof(BayDistrictView).GetField("ownedGroundLayers",BindingFlags.Instance|BindingFlags.NonPublic);var old=(TerrainLayer[])field.GetValue(district);var data=RegionalTerrainData.Bay;var owned=profile.Apply(terrain,data,data.Window(int.Parse(match.Groups[1].Value),int.Parse(match.Groups[2].Value)));field.SetValue(district,owned);if(old!=null)foreach(var layer in old)if(layer!=null)Object.Destroy(layer);terrain.terrainData.SetBaseMapDirty();return true;}
}
}
