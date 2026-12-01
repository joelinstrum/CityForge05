using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
[InitializeOnLoad]
public static class ForestCanopyLabSetup {
 static ForestCanopyLabSetup(){EditorApplication.playModeStateChanged+=state=>{if(state==PlayModeStateChange.EnteredPlayMode&&SessionState.GetBool("CanopyLabEntry",false)){SessionState.SetBool("CanopyLabEntry",false);EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>(SessionState.GetString("CanopyPreviousEntry","Assets/CityForge/Scenes/Startup.unity"));}};}
 [MenuItem("CityForge V5/Forest Canopy Lab/Play isolated lab")]
 public static void Play(){if(EditorApplication.isPlaying)return;SessionState.SetString("CanopyPreviousEntry",AssetDatabase.GetAssetPath(EditorSceneManager.playModeStartScene));SessionState.SetBool("CanopyLabEntry",true);EditorSceneManager.playModeStartScene=AssetDatabase.LoadAssetAtPath<SceneAsset>("Assets/CityForge/Scenes/ForestCanopyLab.unity");EditorApplication.isPlaying=true;}

 const string Art="Assets/CityForge/Art/ForestCanopyLab/";
 const string Root="Assets/CityForge/Resources/ForestCanopyLab/";
 [MenuItem("CityForge V5/Forest Canopy Lab/Prepare and open isolated lab")]
 public static void Prepare(){
 if(EditorApplication.isPlaying)throw new System.InvalidOperationException("Stop Play first");
 Directory.CreateDirectory(Root);AssetDatabase.Refresh();
 foreach(var file in Directory.GetFiles(Art+"Derived","*.png")){var path=file.Replace('\\','/');var t=(TextureImporter)AssetImporter.GetAtPath(path);t.textureType=path.Contains("Normal")?TextureImporterType.NormalMap:TextureImporterType.Default;t.sRGBTexture=path.Contains("Albedo")||path.Contains("Cluster");t.wrapMode=path.Contains("Cluster")?TextureWrapMode.Clamp:TextureWrapMode.Repeat;t.mipmapEnabled=true;t.anisoLevel=8;t.maxTextureSize=1024;t.textureCompression=TextureImporterCompression.Uncompressed;if(path.Contains("Cluster")){t.alphaSource=TextureImporterAlphaSource.FromInput;t.alphaIsTransparency=true;t.mipMapsPreserveCoverage=true;t.alphaTestReferenceValue=.4f;}t.SaveAndReimport();}
 var settings=AssetDatabase.LoadAssetAtPath<ForestCanopyLabSettings>(Root+"Settings.asset");if(settings==null){settings=ScriptableObject.CreateInstance<ForestCanopyLabSettings>();AssetDatabase.CreateAsset(settings,Root+"Settings.asset");}
 settings.foliage=new Material[3];for(int i=0;i<3;i++){var m=Material("Foliage-"+(i+1));m.SetTexture("_BaseColorMap",Texture("Foliage-"+(i+1)+"-Albedo"));m.SetTexture("_NormalMap",Texture("Foliage-"+(i+1)+"-Normal"));m.SetTexture("_MaskMap",Texture("Foliage-"+(i+1)+"-Mask"));m.SetFloat("_SmoothnessRemapMin",0);m.SetFloat("_SmoothnessRemapMax",1);m.SetFloat("_NormalScale",.35f);m.SetFloat("_Metallic",0);m.SetFloat("_UVBase",5);m.SetFloat("_ObjectSpaceUVMapping",1);m.SetFloat("_TexWorldScale",.25f);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);settings.foliage[i]=m;}
 settings.cards=new Material[2];for(int i=0;i<2;i++){var m=Material("Cluster-"+(i+1));m.SetTexture("_BaseColorMap",Texture("Cluster-"+(i+1)));m.SetFloat("_AlphaCutoffEnable",1);m.SetFloat("_AlphaCutoff",.4f);m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_Smoothness",.12f);m.SetFloat("_Metallic",0);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);settings.cards[i]=m;}
 settings.bark=AssetDatabase.LoadAssetAtPath<Material>("Assets/CityForge/Art/LondonPlanesHDRP/green_London_Plane_Bark_Mat_2Sided.mat");settings.londonPlane=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/CityForge/Art/LondonPlanesHDRP/LondonPlaneC.prefab");
 foreach(bool high in new[]{false,true}){string path=Art+(high?"F01-Quality.asset":"F01-Budget.asset");var mesh=ForestCanopyMesh.Build(high);var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old==null)AssetDatabase.CreateAsset(mesh,path);else{EditorUtility.CopySerialized(mesh,old);Object.DestroyImmediate(mesh);mesh=old;}if(high)settings.qualityMesh=mesh;else settings.budgetMesh=mesh;}
 var prototype=new GameObject("F01 broad woodland crown");var filter=prototype.AddComponent<MeshFilter>();filter.sharedMesh=settings.qualityMesh;var renderer=prototype.AddComponent<MeshRenderer>();renderer.sharedMaterials=new[]{settings.bark,settings.foliage[0],settings.cards[0]};PrefabUtility.SaveAsPrefabAsset(prototype,Art+"F01.prefab");Object.DestroyImmediate(prototype);
 EditorUtility.SetDirty(settings);AssetDatabase.SaveAssets();
 var current=EditorSceneManager.GetActiveScene();if(current.isDirty)throw new System.InvalidOperationException("Current scene has unsaved changes; lab assets prepared without changing scene.");
 var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);var lab=new GameObject("Forest Canopy Lab (isolated)").AddComponent<ForestCanopyLab>();lab.settings=settings;EditorSceneManager.SaveScene(scene,"Assets/CityForge/Scenes/ForestCanopyLab.unity");Selection.activeObject=settings;
 }
 static Texture2D Texture(string name)=>AssetDatabase.LoadAssetAtPath<Texture2D>(Art+"Derived/"+name+".png");
 static Material Material(string name){string path=Root+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(Shader.Find("HDRP/Lit")){enableInstancing=true};AssetDatabase.CreateAsset(m,path);}return m;}
}
}
