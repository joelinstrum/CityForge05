Shader "Hidden/CityForge/SoilControlBake" {
 Properties {
 _Albedo("Original soil albedo",2D)="white"{}
 _Base0("Original grass controls",2D)="black"{} _Base1("Original shore controls",2D)="black"{}
 _Sparse0("Sparse one",2D)="black"{} _Sparse1("Sparse two",2D)="black"{} _Cluster0("Cluster one",2D)="black"{} _Cluster1("Cluster two",2D)="black"{} _Edge("Transition breakup",2D)="gray"{} _Roughness("Roughness",2D)="white"{}
 _Origin("World origin",Vector)=(0,0,0,0) _CellOffset("World cells",Vector)=(0,0,0,0) _MacroOffset("Macro cells",Vector)=(0,0,0,0) _EdgeOrigin("Edge phase",Vector)=(0,0,0,0) _Size("World extent",Vector)=(2000,2000,0,0)
 _Resolution("Control resolution",Float)=4096 _BaseResolution("Original resolution",Float)=1024 _Seed("Seed",Float)=18473 _Enabled("Enabled",Float)=1 _Index("Control texture index",Float)=0 _Mode("Bake mode",Float)=0 _MaskMetres("Mask scale",Float)=16 _EdgeMetres("Edge scale",Float)=1.5 _Occupancy("Occupancy",Float)=.98

 _SoilSaturation("Soil saturation",Float)=.7 _SoilBrightness("Soil brightness",Float)=.9
 _PatchFrequency("Individual patch frequency",Float)=.7 _PatchScaleMin("Small patch scale",Float)=.6 _PatchScaleMax("Large patch scale",Float)=1.25 _ShapeVariation("Area-preserving shape variation",Float)=.22
 _DistributionMetres("Cluster field scale",Float)=55 _GateThreshold("Cluster threshold",Float)=.42 _GateFeather("Cluster transition",Float)=.18 _GateOrigin("Cluster phase",Vector)=(0,0,0,0) _GateCell("Cluster world cells",Vector)=(0,0,0,0) _GateRotation("Cluster rotation",Vector)=(1,0,0,0)
 }
 SubShader { Cull Off ZWrite Off ZTest Always Pass { HLSLPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #pragma target 4.5
 #include "UnityCG.cginc"
 sampler2D _Albedo,_Base0,_Base1,_Sparse0,_Sparse1,_Cluster0,_Cluster1,_Edge,_Roughness;
 float4 _GateOrigin,_GateCell,_GateRotation;
 float _SoilSaturation,_SoilBrightness,_PatchFrequency,_PatchScaleMin,_PatchScaleMax,_ShapeVariation,_DistributionMetres,_GateThreshold,_GateFeather;
 float4 _Origin,_CellOffset,_MacroOffset,_EdgeOrigin,_Size;
 float _Resolution,_BaseResolution,_Seed,_Enabled,_Index,_Mode,_MaskMetres,_EdgeMetres,_Occupancy;
 uint hash(int2 p,uint seed){uint h=(uint)p.x*374761393u+(uint)p.y*668265263u+seed*2246822519u;h=(h^(h>>13))*1274126177u;return h^(h>>16);}
 float random(int2 p,uint seed){return (hash(p,seed)&0xffffffu)/16777215.0;}
 float noise(float2 p){int2 b=(int2)floor(p);float2 f=frac(p);f=f*f*(3-2*f);return lerp(lerp(random(b,17),random(b+int2(1,0),17),f.x),lerp(random(b+int2(0,1),17),random(b+1,17),f.x),f.y);}
 float2 mirror(float2 uv){return 1-abs(frac(uv*.5)*2-1);}
 float cellMask(float2 world,int2 localCell){int2 key=localCell+(int2)_CellOffset.xy;uint h=hash(key,(uint)_Seed);float2 centre=(float2)key+.5;
  float broad=noise(centre/8);float occupancy=smoothstep(.26,.52,broad)*_Occupancy*_PatchFrequency;
  if(random(key,(uint)_Seed+39)>occupancy)return 0;
  float scale=lerp(_PatchScaleMin,_PatchScaleMax,random(key,(uint)_Seed+71));
  float aspect=lerp(1-_ShapeVariation,1+_ShapeVariation,random(key,501));float rootAspect=sqrt(aspect);float2 stretch=float2(rootAspect,1/rootAspect);
  float2 q=(world/_MaskMetres-(float2)localCell-.5)/(scale*stretch);
  float angle=random(key,331)*6.28318530718,sn,cs;sincos(angle,sn,cs);q=float2(cs*q.x-sn*q.y,sn*q.x+cs*q.y);
  float2 uv=mirror(q+.5+float2(random(key,319),random(key,911))*1.6);
  float lod=log2(max(1,(_Size.x/(_Resolution-1))*2048/(_MaskMetres*scale)*max(rootAspect,1/rootAspect)));
  bool clustered=broad>.70&&random(key,123)>.45;
  if(clustered)return (h&1u)==0?tex2Dlod(_Cluster0,float4(uv,0,lod)).r:tex2Dlod(_Cluster1,float4(uv,0,lod)).r;
  return (h&1u)==0?tex2Dlod(_Sparse0,float4(uv,0,lod)).r:tex2Dlod(_Sparse1,float4(uv,0,lod)).r;
 }
 float permission(float2 local){float2 q=float2(local.x*_GateRotation.x-local.y*_GateRotation.y,local.x*_GateRotation.y+local.y*_GateRotation.x)/_DistributionMetres+_GateOrigin.xy;
  int2 b=(int2)floor(q)+(int2)_GateCell.xy;float2 f=frac(q);f=f*f*(3-2*f);uint seed=(uint)_Seed+1543u;
  float value=lerp(lerp(random(b,seed),random(b+int2(1,0),seed),f.x),lerp(random(b+int2(0,1),seed),random(b+1,seed),f.x),f.y);
  return smoothstep(_GateThreshold,_GateThreshold+_GateFeather,value);
 }
 float exposure(float2 local){float2 world=_Origin.xy+local,p=world/_MaskMetres-.5;int2 cell=(int2)floor(p);float2 f=smoothstep(.46,.54,frac(p));
  float a=cellMask(world,cell),b=cellMask(world,cell+int2(1,0)),c=cellMask(world,cell+int2(0,1)),d=cellMask(world,cell+1);
  float mask=lerp(lerp(a,b,f.x),lerp(c,d,f.x),f.y);
  // Breakup only moves existing transition edges: pure black/white remain unchanged.
  float edgeLod=log2(max(1,(_Size.x/(_Resolution-1))*2048/_EdgeMetres));
  float edge=tex2Dlod(_Edge,float4(mirror((_EdgeOrigin.xy+local)/_EdgeMetres),0,edgeLod)).r-.5;
  return saturate(mask+edge*.42*(4*mask*(1-mask)))*permission(local);
 }
 float3 toPerceptual(float3 x){return lerp(x*12.92,1.055*pow(max(x,0),1/2.4)-.055,step(.0031308,x));}
 float3 toLinear(float3 x){return lerp(x/12.92,pow((x+.055)/1.055,2.4),step(.04045,x));}
 float4 frag(v2f_img i):SV_Target {
  if(_Mode>1.5){float3 color=toPerceptual(max(0,tex2D(_Albedo,i.uv).rgb));float luminance=dot(color,float3(.2126,.7152,.0722));color=lerp(luminance.xxx,color,_SoilSaturation)*_SoilBrightness;return float4(toLinear(saturate(color)),1);}
  if(_Mode>.5)return float4(0,1,.5,1-tex2D(_Roughness,i.uv).r);
  float2 t=saturate((i.uv*_Resolution-.5)/(_Resolution-1));float2 uv=(t*(_BaseResolution-1)+.5)/_BaseResolution;
  float4 grass=tex2D(_Base0,uv),shore=tex2D(_Base1,uv);float amount=_Enabled>.5?exposure(t*_Size.xy):0;
  amount*=1-smoothstep(.001,.03,shore.r+shore.g);
  if(amount>.99)amount=1; // Keep white cores exactly free of grass after UNorm control quantization.
  float soil=dot(grass,float4(1,1,1,1))*amount;
  return _Index<.5?grass*(1-amount):float4(shore.rg,soil,0);
 }
 ENDHLSL } }
}
