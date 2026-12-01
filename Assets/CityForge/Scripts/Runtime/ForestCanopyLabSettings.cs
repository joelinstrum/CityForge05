using UnityEngine;
namespace CityForge.V5 {
public sealed class ForestCanopyLabSettings:ScriptableObject {
 public Material[] foliage;public Material[] cards;public Material bark;public GameObject londonPlane;
 public Mesh budgetMesh,qualityMesh;
 [Range(0,400)]public int treeCount=256;public int seed=6117;
 [Range(.3f,1.4f)]public float density=1;
 [Range(.6f,1.4f)]public float height=1,crownWidth=1,crownDepth=1;
 [Range(5,9)]public int lobes=7;
 [Range(.7f,1.3f)]public float overlap=1.15f;
 [Range(0,.25f)]public float shapeVariation=.14f;
 [Range(-1,2)]public int textureSelection=-1;
 [Range(.5f,2)]public float textureScale=.65f;
 [Range(.6f,1.3f)]public float brightness=.9f;
 [Range(0,1.3f)]public float saturation=.78f;
 [Range(0,1)]public float normalStrength=.35f;
 [Range(0,1)]public float ambientOcclusion=0;
 public bool silhouetteCards=false,shadows=true,triplanar=true,automaticLOD=true;
 [Range(0,1)]public int forcedLOD=0;
 [Tooltip("Wind is deferred until static artistic approval.")]public bool wind=false;
}
}
