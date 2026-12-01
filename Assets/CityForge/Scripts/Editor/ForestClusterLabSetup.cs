using UnityEditor;
using UnityEngine;
namespace CityForge.V5.Editor {
public static class ForestClusterLabSetup {
 [MenuItem("CityForge V5/Forest Canopy Lab/Prepare forest cluster resource")]
 public static void Prepare(){const string root="Assets/CityForge/Resources/ForestCanopyLab/";var settings=AssetDatabase.LoadAssetAtPath<ForestClusterDefinition>(root+"ForestCluster.asset");if(settings==null){settings=ScriptableObject.CreateInstance<ForestClusterDefinition>();settings.boundary=new[]{new Vector2(-52,-27),new Vector2(-40,-48),new Vector2(-17,-46),new Vector2(-2,-54),new Vector2(20,-47),new Vector2(43,-49),new Vector2(50,-24),new Vector2(45,-5),new Vector2(55,16),new Vector2(42,39),new Vector2(18,45),new Vector2(-1,38),new Vector2(-23,48),new Vector2(-43,39),new Vector2(-49,20),new Vector2(-58,8),new Vector2(-49,-8)};AssetDatabase.CreateAsset(settings,root+"ForestCluster.asset");}
 settings.edgeTrees=ForestPlaneSetup.EnsureFamily();settings.closeCanopy=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/CityForge/Art/ForestCanopyLab/F01-D.asset");settings.lowerCanopyCandidate=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/CityForge/Art/ForestCanopyLab/F01-C.asset");EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();}
}
}
