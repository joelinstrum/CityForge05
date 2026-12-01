using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
namespace CityForge.V5 {
// Separate C materials and geometry; never edits the approved B renderer or profile.
public sealed class ForestCanopyCRenderer:MonoBehaviour {
 public ForestCanopyCSettings settings;
 readonly List<Matrix4x4>[] groups=new List<Matrix4x4>[5];Material[] foliage,cardMaterials;Material bark;int hash;
 static readonly Color[] Palette={new Color(.70f,.86f,.86f),new Color(.90f,.99f,.86f),new Color(1.04f,1.02f,.81f),new Color(.78f,.99f,1.01f),new Color(1.12f,1.1f,.97f)};
 public void Initialize(Material[] sources,Material baseBark){settings=Resources.Load<ForestCanopyCSettings>("ForestCanopyLab/CSettings");bark=baseBark;foliage=new Material[15];cardMaterials=new Material[10];var b=Resources.Load<ForestCanopyHybridSettings>("ForestCanopyLab/HybridSettings");for(int t=0;t<5;t++){groups[t]=new List<Matrix4x4>();for(int l=0;l<3;l++)foliage[t*3+l]=new Material(sources[(t%3)*3+1]){enableInstancing=true};for(int j=0;j<2;j++)cardMaterials[t*2+j]=new Material(b.cards[j]){enableInstancing=true};}Apply(sources);}
 int CurrentHash(Material[] sources){unchecked{int h=settings.textureCoverageMetres.GetHashCode();h=h*31+settings.treeColorVariation.GetHashCode();h=h*31+settings.lobeColorVariation.GetHashCode();h=h*31+settings.normalStrength.GetHashCode();h=h*31+sources[0].GetTexture("_BaseColorMap").GetInstanceID();h=h*31+sources[0].GetColor("_BaseColor").GetHashCode();return h;}}
 void Apply(Material[] sources){for(int t=0;t<5;t++){var tint=Color.Lerp(Color.white,Palette[t],settings.treeColorVariation);for(int l=0;l<3;l++){var m=foliage[t*3+l];var source=sources[(t%3)*3+1];m.CopyPropertiesFromMaterial(source);m.enableInstancing=true;m.SetColor("_BaseColor",source.GetColor("_BaseColor")*tint*(1+(l-1)*settings.lobeColorVariation));m.SetFloat("_UVBase",5);m.SetFloat("_ObjectSpaceUVMapping",1);m.SetTextureScale("_BaseColorMap",Vector2.one/settings.textureCoverageMetres);m.SetTextureOffset("_BaseColorMap",new Vector2(t*.137f+l*.117f,l*.213f));m.SetTexture("_NormalMap",settings.formationNormals[t%3]);m.SetFloat("_NormalScale",settings.normalStrength);HDMaterial.ValidateMaterial(m);}for(int j=0;j<2;j++){var m=cardMaterials[t*2+j];m.SetColor("_BaseColor",new Color(.78f,.86f,.8f)*tint);m.SetFloat("_DoubleSidedNormalMode",2);HDMaterial.ValidateMaterial(m);}}hash=CurrentHash(sources);}
 static int Bucket(int i,int seed){unchecked{uint h=(uint)(i*374761393+seed*668265263);h=(h^(h>>13))*1274126177;return (int)(h%5);}}
 public void Draw(List<Matrix4x4> matrices,Camera camera,Material[] sources,bool shadows,int seed){if(settings==null||settings.mesh==null)return;if(hash!=CurrentHash(sources))Apply(sources);foreach(var g in groups)g.Clear();for(int i=0;i<matrices.Count;i++)groups[Bucket(i,seed)].Add(matrices[i]);var shadow=shadows?ShadowCastingMode.On:ShadowCastingMode.Off;
 for(int t=0;t<5;t++)if(groups[t].Count>0){for(int l=0;l<3;l++)Graphics.DrawMeshInstanced(settings.mesh,l+1,foliage[t*3+l],groups[t],null,shadow,true,29,camera,LightProbeUsage.Off);if(settings.cardsEnabled)for(int j=0;j<2;j++)Graphics.DrawMeshInstanced(settings.mesh,4+j,cardMaterials[t*2+j],groups[t],null,ShadowCastingMode.Off,true,29,camera,LightProbeUsage.Off);}
 if(matrices.Count>0)Graphics.DrawMeshInstanced(settings.mesh,0,bark,matrices,null,shadow,true,29,camera,LightProbeUsage.Off);}
 void OnDestroy(){if(foliage!=null)foreach(var m in foliage)Destroy(m);if(cardMaterials!=null)foreach(var m in cardMaterials)Destroy(m);}
}
}
