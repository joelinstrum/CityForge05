using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace CityForge.V5.Editor
{
    [InitializeOnLoad]
    public static class FrontEndSetup
    {
        const string ScenePath = "Assets/CityForge/Scenes/Startup.unity";
        const string Preference = "CityForge.V5.PlayFromStartup";
        static FrontEndSetup() { EditorApplication.delayCall += ApplyPlayScene; }
        static void ApplyPlayScene()
        {
            if (!EditorApplication.isPlayingOrWillChangePlaymode)
                EditorSceneManager.playModeStartScene = EditorPrefs.GetBool(Preference, true)
                    ? AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath) : null;
        }
        [MenuItem("CityForge V5/Front End/Open Startup")]
        static void Open()
        {
            if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                EditorSceneManager.OpenScene(ScenePath);
        }
        [MenuItem("CityForge V5/Front End/Play From Startup")]
        static void Toggle()
        {
            EditorPrefs.SetBool(Preference, !EditorPrefs.GetBool(Preference, true));
            ApplyPlayScene();
        }
        [MenuItem("CityForge V5/Front End/Play From Startup", true)]
        static bool ValidateToggle()
        {
            Menu.SetChecked("CityForge V5/Front End/Play From Startup", EditorPrefs.GetBool(Preference, true));
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }
    }

    public sealed class FrontEndArtworkImporter : AssetPostprocessor
    {
        void OnPreprocessTexture()
        {
            if (!assetPath.StartsWith("Assets/CityForge/Resources/FrontEnd/")) return;
            var importer = (TextureImporter)assetImporter;
            importer.textureType = TextureImporterType.Default;
            importer.maxTextureSize = 4096;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.wrapMode = TextureWrapMode.Clamp;
        }
    }
}
