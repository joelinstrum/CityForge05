Shader "Hidden/CityForge/TerrainCoverBake" {
 Properties{_MainTex("Source",2D)="white"{} _Other("Other",2D)="white"{} _Mask("Blend mask",2D)="gray"{} _Tint("Source normalization",Vector)=(1,1,1,1) _OtherTint("Other normalization",Vector)=(1,1,1,1) _Mean("Source mean",Vector)=(.1,.15,.03,1) _OtherMean("Other mean",Vector)=(.1,.15,.03,1) _Brightness("Perceptual brightness",Float)=1.18 _Saturation("Saturation",Float)=1 _DetailStrength("Medium detail",Float)=.18 _Contrast("Turf contrast",Float)=1.55 _OtherWeight("Other weight",Float)=1 _Stochastic("Stochastic atlas",Float)=0 _Mode("Mode",Float)=0}
 SubShader{Cull Off ZWrite Off ZTest Always Pass{HLSLPROGRAM
 #pragma vertex vert_img
 #pragma fragment frag
 #include "UnityCG.cginc"
 sampler2D _MainTex,_Other,_Mask;float4 _Tint,_OtherTint,_Mean,_OtherMean;float _Stochastic,_Mode,_OtherWeight,_Contrast,_Brightness,_Saturation,_DetailStrength;
 // Periodic four-way crossfade: exact continuous values across wrap boundaries.
 float4 periodic(sampler2D tex,float2 uv,float lod){float2 w=.5+.5*cos(uv*6.28318530718);return lerp(lerp(tex2Dbias(tex,float4(uv,0,lod)),tex2Dbias(tex,float4(uv+float2(.5,0),0,lod)),w.x),lerp(tex2Dbias(tex,float4(uv+float2(0,.5),0,lod)),tex2Dbias(tex,float4(uv+.5,0,lod)),w.x),w.y);}
 float hash(float2 p){return frac(sin(dot(p,float2(127.1,311.7)))*43758.5453);}
 // Offline 40m atlas: ten 4m tiles, phase/rotation randomized and blended, repeat-safe.
 float4 surface(sampler2D tex,float2 uv,float lod){if(_Stochastic<.5)return periodic(tex,uv,lod);float2 p=uv*10,base=floor(p);float4 sum=0;float weight=0;
 for(int y=-1;y<=2;y++)for(int x=-1;x<=2;x++){float2 id=base+float2(x,y),wrapped=id-floor(id/10)*10;float2 delta=p-id-.5;float w=pow(saturate(1-dot(delta,delta)/2.25),3);float angle=floor(hash(wrapped)*4)*1.57079632679;float sn=sin(angle),cs=cos(angle);float2 q=float2(cs*delta.x-sn*delta.y,sn*delta.x+cs*delta.y)+float2(hash(wrapped+19),hash(wrapped+73));sum+=tex2Dbias(tex,float4(q,0,lod))*w;weight+=w;}return sum/max(.0001,weight);}
 float4 frag(v2f_img i):SV_Target{if(_Mode>1.5){float v=periodic(_MainTex,i.uv,0).r;return float4(v,v,v,1);}float3 a=max(0,(surface(_MainTex,i.uv,0).rgb-_Mean.rgb)*_Contrast+_Mean.rgb)*_Tint.rgb;if(_Mode>.5){float3 b=max(0,(surface(_Other,i.uv,0).rgb-_OtherMean.rgb)*_Contrast+_OtherMean.rgb)*_OtherTint.rgb;float m=smoothstep(.3,.7,periodic(_Mask,i.uv,0).r);a=lerp(a,b,m*_OtherWeight);}float meanLum=max(.001,dot(_Mean.rgb*_Tint.rgb,float3(.2126,.7152,.0722)));
 float medium=dot(surface(_MainTex,i.uv,4).rgb*_Tint.rgb,float3(.2126,.7152,.0722))/meanLum-1;
 a*=1+_DetailStrength*clamp(medium,-.5,.5);
 float3 perceptual=LinearToGammaSpace(max(0,a));float lum=dot(perceptual,float3(.2126,.7152,.0722));
 perceptual=lerp(lum.xxx,perceptual,_Saturation)*_Brightness;
 return float4(GammaToLinearSpace(saturate(perceptual)),1);}
 ENDHLSL}}
}
