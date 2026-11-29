using System.IO;
using UnityEngine;
using UnityEditor;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
public static class RegionalTerrainSetup {
 const string Root="Assets/CityForge/Resources/RegionalRelief";
 [MenuItem("CityForge V5/Regional Terrain/Prepare cartographic materials")]
 public static void Prepare(){Directory.CreateDirectory(Root);AssetDatabase.Refresh();string maps="Assets/CityForge/Art/RegionalRelief/RegionSelection/";
 foreach(string name in new[]{"land-colour.png","water-colour.png","normal-object.png","water-mask.png","curvature.png","slope.png"}){var importer=(TextureImporter)AssetImporter.GetAtPath(maps+name);if(importer==null)continue;importer.textureType=TextureImporterType.Default;importer.sRGBTexture=name.Contains("colour");importer.npotScale=TextureImporterNPOTScale.None;importer.maxTextureSize=8192;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.filterMode=FilterMode.Trilinear;importer.anisoLevel=8;importer.alphaIsTransparency=false;importer.SaveAndReimport();}
 var land=Material("CartographicLand","HDRP/Lit");land.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(maps+"land-colour.png"));land.SetColor("_BaseColor",Color.white);land.SetFloat("_AlphaCutoffEnable",1);land.SetFloat("_AlphaCutoff",.5f);land.SetFloat("_Smoothness",.15f);land.SetFloat("_NormalMapSpace",1);land.SetTexture("_NormalMapOS",AssetDatabase.LoadAssetAtPath<Texture2D>(maps+"normal-object.png"));HDMaterial.ValidateMaterial(land);EditorUtility.SetDirty(land);
 var water=Material("CartographicWater","HDRP/Lit");water.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(maps+"water-colour.png"));water.SetColor("_BaseColor",Color.white);water.SetFloat("_AlphaCutoffEnable",1);water.SetFloat("_AlphaCutoff",.5f);water.SetFloat("_Smoothness",.38f);HDMaterial.ValidateMaterial(water);EditorUtility.SetDirty(water);
 var soil=Material("Soil","HDRP/Lit");soil.SetColor("_BaseColor",new Color(.40f,.35f,.29f));soil.SetFloat("_Smoothness",.1f);soil.SetFloat("_DoubleSidedEnable",1);HDMaterial.ValidateMaterial(soil);EditorUtility.SetDirty(soil);
 var grid=Material("DistrictGrid","HDRP/Unlit");grid.SetColor("_UnlitColor",new Color(.65f,.56f,.32f,.32f));grid.SetFloat("_SurfaceType",1);grid.SetFloat("_BlendMode",0);grid.SetFloat("_ZWrite",0);HDMaterial.ValidateMaterial(grid);EditorUtility.SetDirty(grid);
 var terrain=Material("DistrictTerrain","HDRP/TerrainLit");HDMaterial.ValidateMaterial(terrain);var texturePath=Root+"/DistrictGround.png";if(!File.Exists(texturePath)){var t=new Texture2D(4,4);var pixels=new Color[16];for(int i=0;i<16;i++)pixels[i]=new Color(.42f,.46f,.30f);t.SetPixels(pixels);t.Apply();File.WriteAllBytes(texturePath,t.EncodeToPNG());Object.DestroyImmediate(t);AssetDatabase.ImportAsset(texturePath);}
 var layer=AssetDatabase.LoadAssetAtPath<TerrainLayer>(Root+"/DistrictGround.terrainlayer");if(layer==null){layer=new TerrainLayer();AssetDatabase.CreateAsset(layer,Root+"/DistrictGround.terrainlayer");}layer.diffuseTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(texturePath);layer.tileSize=new Vector2(5000,5000);layer.smoothness=.12f;EditorUtility.SetDirty(layer);AssetDatabase.SaveAssets();Debug.Log("Regional cartographic assets prepared; "+RegionalTerrainData.Bay.ValidateWindows());}
 static Material Material(string name,string shader){string path=Root+"/"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);if(m==null){m=new Material(Shader.Find(shader)){name=name};AssetDatabase.CreateAsset(m,path);}return m;}
}
}
