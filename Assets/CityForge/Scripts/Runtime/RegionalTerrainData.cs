using System;
using System.IO;
using System.Security.Cryptography;
using UnityEngine;
namespace CityForge.V5 {
[Serializable] public sealed class RegionWindow { public int column,row,startX,startZ,samples; public bool resampled; public float originXMetres,originZMetres; public float widthMetres,depthMetres; public string heightSha256,waterSha256; }
[Serializable] public sealed class RegionOverviewCamera { public float focusXMetres,focusZMetres,focusHeightDisplayMetres,pitchDegrees,headingDegrees,maxDistanceMetres,minDistanceMetres,fieldOfView; }
[Serializable] public sealed class RegionMetadata {
 public RegionOverviewCamera overviewCamera;
 public bool isSourceView; public string sourceRegionId; public float sourceWidthMetres,sourceDepthMetres,sourceOffsetXMetres,sourceOffsetZMetres;
 public int schemaVersion,samples,districtGrid; public string regionId,displayName,sourceKind,sourceDataset,sourceUrl,horizontalCrs,verticalDatum,heightFile,waterFile,heightSha256,waterSha256,rowOrder,columnOrder; public float widthMetres,depthMetres,sampleSpacingMetres,seaLevelMetres,minElevationMetres,maxElevationMetres,terrainMinMetres,terrainMaxMetres; public double originEasting,originNorthing; public RegionWindow[] districts;
}
// Consumers cannot edit or independently regenerate the canonical arrays.
public sealed class RegionalTerrainData {
 public const string BayId="sf-peninsula-14km-1km-v1";
 static RegionalTerrainData bay,selectionSource,activeSelection;
 public static string PreviewSourceId{get;private set;}
 // Editor preview context has its own selection save; the accepted SF save is untouched.
 public static void BeginMapPreview(string id){if(string.IsNullOrEmpty(id)||System.IO.Path.GetFileName(id)!=id)throw new ArgumentException("Invalid map source ID");var source=Load(Path.Combine(Application.streamingAssetsPath,"Regions",id));selectionSource=source;PreviewSourceId=id;activeSelection=null;}
 public static void EndMapPreview(){selectionSource=null;PreviewSourceId=null;activeSelection=null;}
 public static RegionalTerrainData SelectionSource=>selectionSource??(selectionSource=Load(Path.Combine(Application.streamingAssetsPath,"Regions","sf-bay-40km-v1")));
 public static void SetActiveSelection(RegionalTerrainData selected){activeSelection=selected;}
 public static RegionalTerrainData Bay => activeSelection ?? bay ?? (bay=Load(Path.Combine(Application.streamingAssetsPath,"Regions",BayId)));
 public RegionMetadata Metadata {get;private set;}
 readonly float[] heights; readonly byte[] water;
 readonly float sourceOffsetX,sourceOffsetZ;
 RegionalTerrainData(RegionMetadata m,float[] h,byte[] w,float offsetX=0,float offsetZ=0){Metadata=m;heights=h;water=w;sourceOffsetX=offsetX;sourceOffsetZ=offsetZ;}
 public static string Hash(byte[] b){using(var s=SHA256.Create())return BitConverter.ToString(s.ComputeHash(b)).Replace("-","").ToLowerInvariant();}
 public static RegionalTerrainData Load(string folder){
 var m=JsonUtility.FromJson<RegionMetadata>(File.ReadAllText(Path.Combine(folder,"region.json")));
 if((m.schemaVersion!=1 && m.schemaVersion!=2) || m.rowOrder!="south-to-north" || m.columnOrder!="west-to-east" || (m.schemaVersion==1 && (m.samples-1)%m.districtGrid!=0))throw new InvalidDataException("Unsupported region grid");
 var h=File.ReadAllBytes(Path.Combine(folder,m.heightFile));var w=File.ReadAllBytes(Path.Combine(folder,m.waterFile));
 if(!BitConverter.IsLittleEndian || h.Length!=m.samples*m.samples*4 || w.Length!=m.samples*m.samples || Hash(h)!=m.heightSha256 || Hash(w)!=m.waterSha256)throw new InvalidDataException("Region integrity mismatch");
 var values=new float[h.Length/4];Buffer.BlockCopy(h,0,values,0,h.Length);return new RegionalTerrainData(m,values,w);
 }
 public float Height(int x,int z)=>heights[z*Metadata.samples+x];
 public bool Wet(int x,int z)=>water[z*Metadata.samples+x]!=0;
 static float LerpStable(float a,float b,float t)=>(float)((double)a+((double)b-(double)a)*(double)t);
 public float Sample(float x,float z){float a=Mathf.Clamp((x+sourceOffsetX)/Metadata.sampleSpacingMetres,0,Metadata.samples-1),b=Mathf.Clamp((z+sourceOffsetZ)/Metadata.sampleSpacingMetres,0,Metadata.samples-1);int i=Mathf.Min((int)a,Metadata.samples-2),j=Mathf.Min((int)b,Metadata.samples-2);return LerpStable(LerpStable(Height(i,j),Height(i+1,j),a-i),LerpStable(Height(i,j+1),Height(i+1,j+1),a-i),b-j);}
 public float SurfaceElevation(float x,float z){int i=Mathf.Clamp(Mathf.RoundToInt((x+sourceOffsetX)/Metadata.sampleSpacingMetres),0,Metadata.samples-1),j=Mathf.Clamp(Mathf.RoundToInt((z+sourceOffsetZ)/Metadata.sampleSpacingMetres),0,Metadata.samples-1);return Wet(i,j)?Metadata.seaLevelMetres:Sample(x,z);}
 // Continuous datum contour, gated by the authoritative tidal connectivity mask.
 public float TidalSignedDepth(float x,float z){float a=Mathf.Clamp((x+sourceOffsetX)/Metadata.sampleSpacingMetres,0,Metadata.samples-1),b=Mathf.Clamp((z+sourceOffsetZ)/Metadata.sampleSpacingMetres,0,Metadata.samples-1);int i=Mathf.Min((int)a,Metadata.samples-2),j=Mathf.Min((int)b,Metadata.samples-2);float depth=Metadata.seaLevelMetres-Sample(x,z);bool connected=Wet(i,j)||Wet(i+1,j)||Wet(i,j+1)||Wet(i+1,j+1);return connected?depth:-Mathf.Abs(depth)-.001f;}
 public RegionWindow Window(int col,int row){if(col<0||col>=Metadata.districtGrid||row<0||row>=Metadata.districtGrid)throw new ArgumentOutOfRangeException();return Metadata.districts[row*Metadata.districtGrid+col];}
 public float[,] Extract(int col,int row,bool normalized=false){var w=Window(col,row);var a=new float[w.samples,w.samples];for(int z=0;z<w.samples;z++)for(int x=0;x<w.samples;x++){float v=w.resampled?Sample(w.originXMetres+x*(w.widthMetres/(w.samples-1)),w.originZMetres+z*(w.depthMetres/(w.samples-1))):Height(w.startX+x,w.startZ+z);a[z,x]=normalized?(v-Metadata.terrainMinMetres)/(Metadata.terrainMaxMetres-Metadata.terrainMinMetres):v;}return a;}
 public bool WindowWet(RegionWindow w,int x,int z){if(!w.resampled)return Wet(w.startX+x,w.startZ+z);int sx=Mathf.Clamp(Mathf.RoundToInt((sourceOffsetX+(w.originXMetres+x*(w.widthMetres/(w.samples-1))))/Metadata.sampleSpacingMetres),0,Metadata.samples-1),sz=Mathf.Clamp(Mathf.RoundToInt((sourceOffsetZ+(w.originZMetres+z*(w.depthMetres/(w.samples-1))))/Metadata.sampleSpacingMetres),0,Metadata.samples-1);return Wet(sx,sz);}
 public string ValidateWindows(){int checkedWindows=0,seams=0;foreach(var w in Metadata.districts){var a=Extract(w.column,w.row);var raw=new byte[a.Length*4];Buffer.BlockCopy(a,0,raw,0,raw.Length);if(!string.IsNullOrEmpty(w.heightSha256)&&Hash(raw)!=w.heightSha256)throw new Exception("Height window mismatch");var mask=new byte[a.Length];for(int z=0;z<w.samples;z++)for(int x=0;x<w.samples;x++)mask[z*w.samples+x]=(byte)(WindowWet(w,x,z)?1:0);if(!string.IsNullOrEmpty(w.waterSha256)&&Hash(mask)!=w.waterSha256)throw new Exception("Water window mismatch");checkedWindows++;
 if(w.column<Metadata.districtGrid-1){var b=Extract(w.column+1,w.row);for(int z=0;z<w.samples;z++)if(a[z,w.samples-1]!=b[z,0])throw new Exception("East seam mismatch");seams++;}
 if(w.row<Metadata.districtGrid-1){var b=Extract(w.column,w.row+1);for(int x=0;x<w.samples;x++)if(a[w.samples-1,x]!=b[0,x])throw new Exception("North seam mismatch");seams++;}}
 return checkedWindows+" exact source windows; "+seams+" bit-identical shared edges";}
 // A selected region is a view over the same source arrays, not newly generated terrain.
 public const int SelectedDistrictSizeMetres=2000;
 public RegionalTerrainData Crop(float x,float z,float size)
 {
  if(x<0||z<0||size<=0||x+size>Metadata.widthMetres||z+size>Metadata.depthMetres)throw new ArgumentOutOfRangeException("Region outside source");
  int tile=SelectedDistrictSizeMetres;int grid=Mathf.RoundToInt(size/tile);if(Mathf.Abs(grid*tile-size)>.01f)throw new ArgumentException("Region must contain whole selected districts");
  var m=JsonUtility.FromJson<RegionMetadata>(JsonUtility.ToJson(Metadata));m.isSourceView=true;m.sourceRegionId=Metadata.isSourceView?Metadata.sourceRegionId:Metadata.regionId;m.sourceWidthMetres=Metadata.isSourceView?Metadata.sourceWidthMetres:Metadata.widthMetres;m.sourceDepthMetres=Metadata.isSourceView?Metadata.sourceDepthMetres:Metadata.depthMetres;m.sourceOffsetXMetres=sourceOffsetX+x;m.sourceOffsetZMetres=sourceOffsetZ+z;m.regionId="selected-test-region";m.displayName=PreviewSourceId==null?"Test Region":Metadata.displayName;m.schemaVersion=2;m.originEasting+=x;m.originNorthing+=z;m.widthMetres=m.depthMetres=size;m.districtGrid=grid;m.districts=new RegionWindow[grid*grid];
  for(int row=0;row<grid;row++)for(int col=0;col<grid;col++)m.districts[row*grid+col]=new RegionWindow{column=col,row=row,originXMetres=col*tile,originZMetres=row*tile,widthMetres=tile,depthMetres=tile,samples=513,resampled=true};
  return new RegionalTerrainData(m,heights,water,sourceOffsetX+x,sourceOffsetZ+z);
 }
 public TerrainData CreateDistrict(int col,int row){var w=Window(col,row);var t=new TerrainData{name=Metadata.regionId+"-"+col+"-"+row,heightmapResolution=w.samples};t.size=new Vector3(w.widthMetres,Metadata.terrainMaxMetres-Metadata.terrainMinMetres,w.depthMetres);t.SetHeights(0,0,Extract(col,row,true));return t;}
}
}
