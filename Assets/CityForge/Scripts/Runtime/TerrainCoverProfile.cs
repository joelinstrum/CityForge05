using System;
using UnityEngine;
namespace CityForge.V5 {
// Shared ground-cover recipe. Blend masks are distribution data, never HDRP MAHS masks.
public sealed class TerrainCoverProfile:ScriptableObject {
 public TerrainLayer[] layers;
 [Header("Shoreline materials")]
 public TerrainLayer[] shorelineLayers;
 [Range(5,150)]public float beachWidthMetres=42;
 [Range(1,20)]public float beachElevationMetres=7;
 [Range(1,20)]public float dampBandMetres=7;
 [Range(0,20)]public float beachEdgeBreakupMetres=7;
 [NonSerialized]RegionalTerrainData coastalData;
 [NonSerialized]ShorelineDistanceField coastalDistance;
 public int LayerCount=>shorelineLayers!=null&&shorelineLayers.Length==2?6:4;
 ShorelineDistanceField Coast(RegionalTerrainData data){if(coastalData!=data||coastalDistance==null){coastalData=data;coastalDistance=new ShorelineDistanceField(data);}return coastalDistance;}
 public Texture2D[] blendMasks;
 [Header("Ground material tuning")]
 [Tooltip("Perceptual albedo multiplier; 1 is the unbrightened darker texture set.")][Range(.5f,1.5f)]public float brightness=1.18f;
 [Tooltip("Color saturation; 1 preserves the cooler source hues.")][Range(0,1.5f)]public float saturation=1f;
 [Tooltip("Contrast of broad distribution masks around their midpoint.")][Range(.5f,2f)]public float macroContrast=1.15f;
 [Tooltip("Additional medium-scale color detail; no grass geometry.")][Range(0,1f)]public float detailStrength=.18f;
 [Header("World distribution")]
 public int seed=18473;
 public float tileMetres=40,basemapDistance=240;
 [Range(20,80)]public float patchMetres=40;
 [Range(1,40)]public float patchBlendMetres=18;
 [Range(0,1)]public float colorVariation=.3f;
 [Range(.05f,1f)]public float albedoScale=1f;
 public float[] Weights(RegionalTerrainData data,double regionX,double regionZ){var result=new float[LayerCount];Evaluate(data,regionX,regionZ,result);return result;}
 static double Repeat(double value,double period){return value-Math.Floor(value/period)*period;}
 float Mask(int i,double x,double z,double scale){return blendMasks[i].GetPixelBilinear((float)(Repeat(x,scale)/scale),(float)(Repeat(z,scale)/scale)).r;}
 static uint CellHash(int x,int z,int seed){unchecked{uint h=(uint)x*374761393u+(uint)z*668265263u+(uint)seed*2246822519u;h=(h^(h>>13))*1274126177u;return h^(h>>16);}}
 static float Ease(float value){value=Mathf.Clamp01(value);return value*value*(3-2*value);}
 public void Evaluate(RegionalTerrainData data,double regionX,double regionZ,float[] weights){
  double x=data.Metadata.originEasting+regionX,z=data.Metadata.originNorthing+regionZ;
  // A single seeded world field gives districts different patterns without border reseeding.
  double ox=(seed*37L%100003),oz=(seed*83L%100019);
  float broad=Mathf.Clamp01(.5f+(Mask(0,x+ox,z+oz,640)-.5f)*macroContrast),patch=Mathf.Clamp01(.5f+(Mask(1,x-oz,z+ox,210)-.5f)*macroContrast),exposure=Mathf.Clamp01(.5f+(Mask(2,x+ox*.7,z-oz*.6,74)-.5f)*macroContrast);
  float noise=Mathf.PerlinNoise((float)((x+ox)/780),(float)((z+oz)/780));
  float sx=(float)regionX,sz=(float)regionZ,h=data.Sample(sx,sz);float step=data.Metadata.sampleSpacingMetres;
  float left=data.Sample(sx-step,sz),right=data.Sample(sx+step,sz),down=data.Sample(sx,sz-step),up=data.Sample(sx,sz+step);
  float slope=Mathf.Atan(new Vector2(right-left,up-down).magnitude/(2*step))*Mathf.Rad2Deg;
  float valley=Mathf.Clamp((left+right+down+up-4*h)/Mathf.Max(1,step),-.5f,.5f);
  // Moisture is a stable topographic proxy, not a hydrological simulation.
  float moisture=Mathf.Clamp01(.48f+(broad-.5f)*.8f+valley*.35f-Mathf.Clamp01((h-data.Metadata.seaLevelMetres)/180)*.22f-slope/180);
  float steep=Ease((slope-12)/30),dry=Mathf.Clamp01(1-moisture+(exposure-.5f)*.3f);
  weights[0]=.42f+(1-steep)*.28f+(noise-.5f)*.12f;
  weights[1]=.05f+Ease((moisture-.25f)/.6f)*(.25f+patch*.6f)*(1-steep);
  weights[2]=.10f+Ease((patch-.2f)/.65f)*(.45f+(1-Mathf.Abs(broad-.5f)*2)*.25f)*(1-steep*.7f);
  weights[3]=.05f+Ease((dry-.3f)/.6f)*.7f+steep*.8f+Mathf.Clamp01(h/500)*.2f;
  // Dominant 8–12 four-metre-tile areas; warped, seeded cells, not a checkerboard.
  float cell=Mathf.Max(20,patchMetres),wx=(float)(x+ox)+(patch-.5f)*cell*.6f,wz=(float)(z+oz)+(exposure-.5f)*cell*.6f;
  int cx=Mathf.FloorToInt(wx/cell),cz=Mathf.FloorToInt(wz/cell);float nearest=1e20f,second=1e20f;int firstType=0,secondType=0;
  for(int dz=-1;dz<=1;dz++)for(int dx=-1;dx<=1;dx++){int ix=cx+dx,iz=cz+dz;uint hash=CellHash(ix,iz,seed);float jx=(hash&65535)/65535f,jz=((hash>>16)&65535)/65535f;float px=(ix+.3f+jx*.4f)*cell,pz=(iz+.3f+jz*.4f)*cell;float d=(new Vector2(wx-px,wz-pz)).magnitude;int type=(int)(CellHash(ix,iz,seed+193)%4);if(d<nearest){second=nearest;secondType=firstType;nearest=d;firstType=type;}else if(d<second){second=d;secondType=type;}}
  float blend=1-Ease((second-nearest)/Mathf.Max(1,patchBlendMetres));
  for(int i=0;i<4;i++){float area=(i==firstType?1-blend*.5f:0)+(i==secondType?blend*.5f:0);weights[i]*=.45f+area*1.6f;}
  float sum=weights[0]+weights[1]+weights[2]+weights[3];for(int i=0;i<4;i++)weights[i]/=sum;
  if(LayerCount==6){float distance=Coast(data).Sample(sx,sz);float width=beachWidthMetres*Mathf.Lerp(.7f,1.3f,patch)*Mathf.Lerp(1,.25f,Ease(slope/30));
   float edge=distance+(exposure-.5f)*beachEdgeBreakupMetres;
   float sand=(1-Ease((edge-width*.12f)/(width*.88f)))*(1-Ease((h-data.Metadata.seaLevelMetres-1.5f)/Mathf.Max(1,beachElevationMetres-1.5f)))*(1-Ease((slope-32)/22));
   float damp=(1-Ease((distance+1)/dampBandMetres))*(1-Ease((h-data.Metadata.seaLevelMetres-.05f)/1.6f));
   for(int i=0;i<4;i++)weights[i]*=1-sand;weights[4]=sand*(1-damp);weights[5]=sand*damp;
  }
 }
 public TerrainLayer[] Apply(Terrain terrain,RegionalTerrainData data,RegionWindow window){
  if(layers==null||layers.Length!=4||blendMasks==null||blendMasks.Length!=3)throw new InvalidOperationException("Terrain-cover recipe incomplete");
  int count=LayerCount;if(count==6)Coast(data);var owned=new TerrainLayer[count];double x=data.Metadata.originEasting+window.originXMetres,z=data.Metadata.originNorthing+window.originZMetres;
  for(int i=0;i<count;i++){owned[i]=Instantiate(i<4?layers[i]:shorelineLayers[i-4]);float tile=i<4?tileMetres:8;owned[i].tileSize=Vector2.one*tile;owned[i].diffuseRemapMax=new Vector4(albedoScale,albedoScale,albedoScale,1);owned[i].tileOffset=new Vector2((float)Repeat(x,tile),(float)Repeat(z,tile));}
  var td=terrain.terrainData;td.terrainLayers=owned;td.alphamapResolution=1024;td.baseMapResolution=2048;terrain.basemapDistance=basemapDistance;
  int n=td.alphamapResolution;var map=new float[n,n,count];var values=new float[count];
  for(int row=0;row<n;row++)for(int col=0;col<n;col++){Evaluate(data,window.originXMetres+col*(double)window.widthMetres/(n-1),window.originZMetres+row*(double)window.depthMetres/(n-1),values);for(int i=0;i<count;i++)map[row,col,i]=values[i];}
  td.SetAlphamaps(0,0,map);return owned;
 }
}
}
