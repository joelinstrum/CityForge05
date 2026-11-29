using System.IO;
using UnityEditor;
using UnityEngine;
namespace CityForge.V5.Editor {
public static class ShorelineSandSetup {
 const string Root="Assets/CityForge/Art/TerrainCover/Source/Sand/",Output="Assets/CityForge/Resources/TerrainCover/";
 [MenuItem("CityForge V5/Prepare Shoreline Sand")]
 public static void Prepare(){AssetDatabase.Refresh();var p=AssetDatabase.LoadAssetAtPath<TerrainCoverProfile>(Output+"GroundCover.asset");if(p==null)throw new System.InvalidOperationException("Prepare ground cover first");var material=new Material(Shader.Find("Hidden/CityForge/TerrainCoverBake"));try{
 var one=TerrainCoverSetup.Import(Root+"Natural Beach Sand Texture-1.png",false,false);var two=TerrainCoverSetup.Import(Root+"Seamless Ripples in Beach Sand-2.png",false,false);var three=TerrainCoverSetup.Import(Root+"Wet Shoreline Sand Texture-3.png",false,false);var four=TerrainCoverSetup.Import(Root+"Natural Beach Sand Texture-4.png",false,false);
 material.SetVector("_Tint",Vector4.one);material.SetVector("_OtherTint",Vector4.one);material.SetFloat("_Contrast",1);material.SetFloat("_Brightness",1);material.SetFloat("_Saturation",1);material.SetFloat("_DetailStrength",0);material.SetFloat("_Mode",1);material.SetFloat("_OtherWeight",.65f);material.SetTexture("_MainTex",one);material.SetTexture("_Other",four);material.SetTexture("_Mask",p.blendMasks[1]);
 string intermediate="Assets/CityForge/Art/TerrainCover/SandDryBase.png";var dryBase=TerrainCoverSetup.Bake(material,intermediate,false);material.SetTexture("_MainTex",dryBase);material.SetTexture("_Other",two);material.SetTexture("_Mask",p.blendMasks[0]);material.SetFloat("_OtherWeight",.2f);var dry=TerrainCoverSetup.Bake(material,Output+"Sand-Dry.png",false);
 material.SetFloat("_Mode",0);material.SetTexture("_MainTex",three);var wet=TerrainCoverSetup.Bake(material,Output+"Sand-Wet.png",false);
 var layers=new TerrainLayer[2];for(int i=0;i<2;i++){string path=Output+(i==0?"Sand-Dry":"Sand-Wet")+".terrainlayer";var l=AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);if(l==null){l=new TerrainLayer();AssetDatabase.CreateAsset(l,path);}l.name=i==0?"Sand-Dry":"Sand-Wet";l.diffuseTexture=i==0?dry:wet;l.tileSize=new Vector2(8,8);l.metallic=0;l.smoothness=i==0?.06f:.22f;l.diffuseRemapMin=Vector4.zero;l.diffuseRemapMax=Vector4.one;EditorUtility.SetDirty(l);layers[i]=l;}
 p.shorelineLayers=layers;EditorUtility.SetDirty(p);var terrain=AssetDatabase.LoadAssetAtPath<Material>("Assets/CityForge/Resources/RegionalRelief/DistrictTerrain.mat");terrain.EnableKeyword("_TERRAIN_8_LAYERS");EditorUtility.SetDirty(terrain);AssetDatabase.SaveAssets();Debug.Log("Prepared two native HDRP shoreline layers from all four sand sources");
 }finally{Object.DestroyImmediate(material);}}
}
}
