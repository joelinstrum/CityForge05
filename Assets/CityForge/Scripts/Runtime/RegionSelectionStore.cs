using System;
using System.IO;
using UnityEngine;
namespace CityForge.V5 {
[Serializable] public sealed class RegionSelectionDefinition {
 public int version=1;
 public string sourceRegionId,sourceHeightSha256,sourceWaterSha256;
 public float originXMetres,originZMetres,sizeMetres=14000;
}
public static class RegionSelectionStore {
 public static string SavePath=>RegionalTerrainData.PreviewSourceId==null?Path.Combine(Application.persistentDataPath,"TestRegionSelection.json"):Path.Combine(Application.persistentDataPath,"MapPreviews",RegionalTerrainData.PreviewSourceId+".json");
 public static bool Valid(RegionSelectionDefinition d,RegionalTerrainData source)=>d!=null&&d.version==1&&d.sourceRegionId==source.Metadata.regionId&&d.sourceHeightSha256==source.Metadata.heightSha256&&d.sourceWaterSha256==source.Metadata.waterSha256&&d.sizeMetres==14000&&d.originXMetres>=0&&d.originZMetres>=0&&d.originXMetres+d.sizeMetres<=source.Metadata.widthMetres&&d.originZMetres+d.sizeMetres<=source.Metadata.depthMetres;
 public static RegionSelectionDefinition Load(RegionalTerrainData source){
  if(!File.Exists(SavePath))return null;
  try{var d=JsonUtility.FromJson<RegionSelectionDefinition>(File.ReadAllText(SavePath));return Valid(d,source)?d:null;}
  catch(Exception e) when(e is IOException||e is ArgumentException){Debug.LogWarning("Region selection could not be read: "+e.Message);return null;}
 }
 public static void Save(RegionSelectionDefinition d){Directory.CreateDirectory(Path.GetDirectoryName(SavePath));string temp=SavePath+".tmp";File.WriteAllText(temp,JsonUtility.ToJson(d,true));if(File.Exists(SavePath))File.Replace(temp,SavePath,SavePath+".previous");else File.Move(temp,SavePath);}
}
}
