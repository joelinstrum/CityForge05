using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
public sealed class ForestCanopyHybridRenderer:MonoBehaviour {
 public ForestCanopyHybridSettings settings;
 readonly List<Matrix4x4>[] groups={new List<Matrix4x4>(),new List<Matrix4x4>(),new List<Matrix4x4>()};Material[] foliage;Material[] cards;Material bark;int hash;
 public void Initialize(Material[] baseFoliage,Material baseBark){settings=Resources.Load<ForestCanopyHybridSettings>("ForestCanopyLab/HybridSettings");foliage=new Material[9];for(int i=0;i<9;i++)foliage[i]=new Material(baseFoliage[i]){enableInstancing=true};bark=baseBark;if(settings.cardsReady){cards=new Material[2];for(int i=0;i<2;i++)cards[i]=new Material(settings.cards[i]){enableInstancing=true};}Apply(baseFoliage);}
 void Apply(Material[] sources){for(int i=0;i<9;i++){foliage[i].CopyPropertiesFromMaterial(sources[i]);foliage[i].enableInstancing=true;foliage[i].SetFloat("_UVBase",settings.triplanar?5:0);foliage[i].SetFloat("_ObjectSpaceUVMapping",1);foliage[i].SetFloat("_TexWorldScale",settings.textureScale/4);foliage[i].SetTextureScale("_BaseColorMap",Vector2.one*(settings.triplanar?settings.textureScale/4:settings.textureScale));foliage[i].SetColor("_BaseColor",sources[i].GetColor("_BaseColor")*settings.brightness);HDMaterial.ValidateMaterial(foliage[i]);}hash=SettingsHash()+sources[0].GetTexture("_BaseColorMap").GetInstanceID()+sources[0].GetColor("_BaseColor").GetHashCode()+sources[0].GetFloat("_NormalScale").GetHashCode();}
 int SettingsHash()=>settings.GetInstanceID()+Mathf.RoundToInt(settings.textureScale*1000)*31+Mathf.RoundToInt(settings.brightness*1000)*17+(settings.triplanar?1:0);
 public void Draw(List<Matrix4x4> matrices,Camera camera,Material[] sources,bool shadows){if(settings==null||settings.mesh==null)return;int next=SettingsHash()+sources[0].GetTexture("_BaseColorMap").GetInstanceID()+sources[0].GetColor("_BaseColor").GetHashCode()+sources[0].GetFloat("_NormalScale").GetHashCode();if(hash!=next)Apply(sources);foreach(var g in groups)g.Clear();for(int i=0;i<matrices.Count;i++)groups[i%3].Add(matrices[i]);var mode=shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
 for(int i=0;i<3;i++)if(groups[i].Count>0)for(int l=0;l<3;l++)Graphics.DrawMeshInstanced(settings.mesh,1+l,foliage[l*3+i],groups[i],null,mode,true,29,camera,LightProbeUsage.Off);
 if(matrices.Count>0){Graphics.DrawMeshInstanced(settings.mesh,0,bark,matrices,null,mode,true,29,camera,LightProbeUsage.Off);if(settings.cardsReady&&settings.cardsEnabled)for(int i=0;i<2;i++)Graphics.DrawMeshInstanced(settings.mesh,4+i,cards[i],matrices,null,ShadowCastingMode.Off,true,29,camera,LightProbeUsage.Off);}}
 void OnDestroy(){if(foliage!=null)foreach(var m in foliage)Destroy(m);if(cards!=null)foreach(var m in cards)Destroy(m);}
}
}
