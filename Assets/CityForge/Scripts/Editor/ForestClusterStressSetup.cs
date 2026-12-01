using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
namespace CityForge.V5.Editor {
public static class ForestClusterStressSetup {
 const string Scene="Assets/CityForge/Scenes/ManhattanForestStressTest.unity";
 [MenuItem("CityForge V5/Forest Canopy Lab/Prepare Manhattan cluster stress test")]
 public static void Prepare(){if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play first");if(EditorSceneManager.GetActiveScene().isDirty)throw new System.InvalidOperationException("Current scene has unsaved changes");var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var root=new GameObject("Manhattan forest cluster stress test");var host=root.AddComponent<ForestCanopyLab>();host.settings=Resources.Load<ForestCanopyLabSettings>("ForestCanopyLab/Settings");host.viewMode=10;root.AddComponent<ForestClusterStressTest>();EditorSceneManager.SaveScene(scene,Scene);}
 [MenuItem("CityForge V5/Forest Canopy Lab/Play Manhattan cluster stress test")]
 public static void Play(){if(EditorApplication.isPlaying)return;SessionState.SetString("CanopyPreviousEntry",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));SessionState.SetBool("CanopyLabEntry",true);EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(Scene);EditorApplication.isPlaying=true;}
}
}
