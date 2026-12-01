using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
public static class GroundDebrisSetup {
 [MenuItem("CityForge V5/Ground Detail/Prepare PNG Debris Decals")]
 public static void Prepare(){const string source="Assets/CityForge/Art/GroundDebris",folder="Assets/CityForge/Resources/GroundDebris";Directory.CreateDirectory(folder);AssetDatabase.Refresh();var paths=Directory.GetFiles(source,"*.png").OrderBy(p=>p).ToArray();var materials=new Material[paths.Length];for(int i=0;i<paths.Length;i++){var importer=(TextureImporter)AssetImporter.GetAtPath(paths[i]);importer.textureType=TextureImporterType.Default;importer.sRGBTexture=true;importer.alphaSource=TextureImporterAlphaSource.FromInput;importer.alphaIsTransparency=true;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Trilinear;importer.anisoLevel=8;importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.SaveAndReimport();string path=folder+"/Debris-"+i+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(Shader.Find("HDRP/Decal"));AssetDatabase.CreateAsset(m,path);}m.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(paths[i]));m.SetColor("_BaseColor",Color.white);m.SetFloat("_DecalBlend",1);m.SetFloat("_AffectAlbedo",1);foreach(var property in new[]{"_AffectNormal","_AffectAO","_AffectMetal","_AffectSmoothness","_AffectEmission"})m.SetFloat(property,0);HDMaterial.ValidateMaterial(m);EditorUtility.SetDirty(m);materials[i]=m;}
 var p=AssetDatabase.LoadAssetAtPath<GroundDebrisPalette>(folder+"/Palette.asset");if(p==null){p=ScriptableObject.CreateInstance<GroundDebrisPalette>();AssetDatabase.CreateAsset(p,folder+"/Palette.asset");}p.materials=materials;EditorUtility.SetDirty(p);AssetDatabase.SaveAssets();}
}
}
