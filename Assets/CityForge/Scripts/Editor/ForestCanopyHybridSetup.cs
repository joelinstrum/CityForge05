using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
public static class ForestCanopyHybridSetup {
 const string Art="Assets/CityForge/Art/ForestCanopyLab/";const string Root="Assets/CityForge/Resources/ForestCanopyLab/";
 [MenuItem("CityForge V5/Forest Canopy Lab/Prepare F01-B only")]
 public static void Prepare(){var settings=AssetDatabase.LoadAssetAtPath<ForestCanopyHybridSettings>(Root+"HybridSettings.asset");if(settings==null){settings=ScriptableObject.CreateInstance<ForestCanopyHybridSettings>();AssetDatabase.CreateAsset(settings,Root+"HybridSettings.asset");}
 var mesh=ForestCanopyHybridMesh.Build();string path=Art+"F01-B.asset";var saved=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(saved==null){AssetDatabase.CreateAsset(mesh,path);saved=mesh;}else{EditorUtility.CopySerialized(mesh,saved);Object.DestroyImmediate(mesh);}settings.mesh=saved;
 settings.cards=new Material[2];for(int i=0;i<2;i++){string texturePath=Art+"Source/Forest_Foliage_Cluster_0"+(i+1)+".png";var importer=AssetImporter.GetAtPath(texturePath) as TextureImporter;if(importer==null)throw new System.InvalidOperationException("Missing requested PNG "+texturePath);importer.textureType=TextureImporterType.Default;importer.sRGBTexture=true;importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;importer.mipmapEnabled=true;importer.mipMapsPreserveCoverage=true;importer.alphaTestReferenceValue=.5f;importer.wrapMode=TextureWrapMode.Clamp;importer.anisoLevel=8;importer.maxTextureSize=1024;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();string materialPath=Root+"Hybrid-Cluster-"+(i+1)+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(materialPath);if(m==null){m=new Material(Shader.Find("HDRP/Lit")){enableInstancing=true};AssetDatabase.CreateAsset(m,materialPath);}m.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath));m.SetColor("_BaseColor",new Color(.78f,.86f,.8f));m.SetFloat("_AlphaCutoffEnable",1);m.SetFloat("_AlphaCutoff",.5f);m.SetFloat("_AlphaCutoffShadow",.5f);m.SetFloat("_DoubleSidedEnable",1);m.SetFloat("_DoubleSidedNormalMode",1);m.SetFloat("_Smoothness",.12f);m.SetFloat("_Metallic",0);m.SetFloat("_UVBase",0);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);settings.cards[i]=m;}
 settings.cardsReady=true;
 var f01=AssetDatabase.LoadAssetAtPath<ForestCanopyLabSettings>(Root+"Settings.asset");var prototype=new GameObject("F01-B rounded woodland crown");prototype.AddComponent<MeshFilter>().sharedMesh=saved;var renderer=prototype.AddComponent<MeshRenderer>();renderer.sharedMaterials=new[]{f01.bark,f01.foliage[0],f01.foliage[1],f01.foliage[2],settings.cards[0],settings.cards[1]};PrefabUtility.SaveAsPrefabAsset(prototype,Art+"F01-B.prefab");Object.DestroyImmediate(prototype);
 EditorUtility.SetDirty(settings);EditorUtility.SetDirty(saved);AssetDatabase.SaveAssets();}
}
}
