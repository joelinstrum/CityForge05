using System.IO;
using UnityEditor;
using UnityEngine;
namespace CityForge.V5.Editor {
public static class PatchyTerrainSetup {
 [MenuItem("CityForge V5/Ground Detail/Prepare Patchy Grass Soil Family")]
 public static void Prepare(){const string source="Assets/CityForge/Art/TerrainCover/Source/Patchy/",output="Assets/CityForge/Resources/TerrainCover/Patchy/";Directory.CreateDirectory(output);AssetDatabase.Refresh();var names=new[]{"Lush Grass with Exposed Earth Patches-1.png","Seamless Mottled Grass and Soil Texture-2.png","Seamless Forest Meadow Grass and Soil-3.png","Seamless Forest Grass and Soil Texture-4.png"};var textures=new Texture2D[4];for(int i=0;i<4;i++)textures[i]=TerrainCoverSetup.Import(source+names[i],false,false);
  var cover=Resources.Load<TerrainCoverProfile>("TerrainCover/GroundCover");var material=new Material(Shader.Find("Hidden/CityForge/TerrainCoverBake"));try{material.SetFloat("_Mode",1);material.SetFloat("_Stochastic",1);material.SetFloat("_Brightness",1);material.SetFloat("_Saturation",1);material.SetFloat("_DetailStrength",0);material.SetFloat("_Contrast",1);material.SetVector("_Tint",Vector4.one);material.SetVector("_OtherTint",Vector4.one);material.SetTexture("_Mask",cover.blendMasks[2]);var layers=new TerrainLayer[2];
   for(int i=0;i<2;i++){material.SetTexture("_MainTex",textures[i*2]);material.SetTexture("_Other",textures[i*2+1]);var texture=TerrainCoverSetup.Bake(material,output+"Patchy-"+(i+1)+".png",false);string path=output+"Patchy-"+(i+1)+".terrainlayer";var layer=AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);if(layer==null){layer=new TerrainLayer();AssetDatabase.CreateAsset(layer,path);}layer.diffuseTexture=texture;layer.tileSize=Vector2.one*40;layer.smoothness=.08f;layer.metallic=0;layers[i]=layer;EditorUtility.SetDirty(layer);}
   var family=AssetDatabase.LoadAssetAtPath<PatchyTerrainFamily>(output+"Family.asset");if(family==null){family=ScriptableObject.CreateInstance<PatchyTerrainFamily>();AssetDatabase.CreateAsset(family,output+"Family.asset");}family.layers=layers;EditorUtility.SetDirty(family);AssetDatabase.SaveAssets();
  }finally{Object.DestroyImmediate(material);}
 }
}
}
