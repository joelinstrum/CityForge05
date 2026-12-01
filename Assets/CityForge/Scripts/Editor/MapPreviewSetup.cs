using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5.Editor {
// Authoring previews only; the player-facing New Region chooser remains deferred.
public static class MapPreviewSetup {
 [MenuItem("CityForge V5/Map Previews/Open Lower Manhattan region (Play mode)")]
 public static void OpenManhattanRegion(){ActivateManhattan().OpenMapPreviewRegion();}
 [MenuItem("CityForge V5/Map Previews/Return to saved San Francisco (Play mode)")]
 public static void OpenSanFrancisco(){if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play mode first.");var owner=UnityEngine.Object.FindFirstObjectByType<FrontEnd>(FindObjectsInactive.Include);var district=UnityEngine.Object.FindFirstObjectByType<BayDistrictView>();if(district!=null)district.Close();RegionalTerrainData.EndMapPreview();owner.OpenMapPreviewRegion();}
 public const string Manhattan="nyc-lower-manhattan-40km-v1";
 [MenuItem("CityForge V5/Map Previews/Prepare Lower Manhattan materials")]
 public static void PrepareManhattan(){string maps="Assets/CityForge/Art/MapPreviews/"+Manhattan+"/",folder="Assets/CityForge/Resources/MapPreviews/"+Manhattan;Directory.CreateDirectory(folder);AssetDatabase.Refresh();
  foreach(string name in new[]{"land-colour.png","water-colour.png","normal-object.png"}){var importer=(TextureImporter)AssetImporter.GetAtPath(maps+name);if(importer==null)throw new InvalidOperationException("Missing Manhattan preview texture: "+name);importer.sRGBTexture=name.Contains("colour");importer.maxTextureSize=2048;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=true;importer.wrapMode=TextureWrapMode.Clamp;importer.SaveAndReimport();}
  foreach(string name in new[]{"CartographicLand","CartographicWater"}){string path=folder+"/"+name+".mat";var material=AssetDatabase.LoadAssetAtPath<Material>(path);if(material==null){material=new Material(Shader.Find("HDRP/Lit"));AssetDatabase.CreateAsset(material,path);}material.SetTexture("_BaseColorMap",AssetDatabase.LoadAssetAtPath<Texture2D>(maps+(name=="CartographicLand"?"land-colour.png":"water-colour.png")));material.SetColor("_BaseColor",Color.white);material.SetFloat("_AlphaCutoffEnable",1);material.SetFloat("_AlphaCutoff",.5f);material.SetFloat("_Smoothness",name=="CartographicLand"?.15f:.38f);if(name=="CartographicLand"){material.SetFloat("_NormalMapSpace",1);material.SetTexture("_NormalMapOS",AssetDatabase.LoadAssetAtPath<Texture2D>(maps+"normal-object.png"));}HDMaterial.ValidateMaterial(material);EditorUtility.SetDirty(material);}AssetDatabase.SaveAssets();
 }
 [MenuItem("CityForge V5/Map Previews/Open Lower Manhattan (Play mode)")]
 public static void OpenManhattan(){var owner=ActivateManhattan();BayDistrictView.Open(3,3,owner);UnityEngine.Object.FindFirstObjectByType<BayDistrictView>().SetZoomLevel(2);}
 static FrontEnd ActivateManhattan(){if(!EditorApplication.isPlaying)throw new InvalidOperationException("Enter Play mode before opening a map preview.");var owner=UnityEngine.Object.FindFirstObjectByType<FrontEnd>(FindObjectsInactive.Include);if(owner==null)throw new InvalidOperationException("Open the CityForge front-end scene first.");var old=UnityEngine.Object.FindFirstObjectByType<BayDistrictView>();if(old!=null)old.Close();RegionalTerrainData.BeginMapPreview(Manhattan);var source=RegionalTerrainData.SelectionSource;var selection=RegionSelectionStore.Load(source);if(selection==null){selection=JsonUtility.FromJson<RegionSelectionDefinition>(File.ReadAllText(Path.Combine(Application.streamingAssetsPath,"Regions",Manhattan,"default-selection.json")));if(!RegionSelectionStore.Valid(selection,source))throw new InvalidDataException("Invalid Manhattan selection");RegionSelectionStore.Save(selection);}var selected=source.Crop(selection.originXMetres,selection.originZMetres,selection.sizeMetres);selected.Metadata.displayName="Lower Manhattan";RegionalTerrainData.SetActiveSelection(selected);return owner;}
}
}
