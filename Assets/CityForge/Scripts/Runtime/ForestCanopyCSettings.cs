using UnityEngine;
namespace CityForge.V5 {
public sealed class ForestCanopyCSettings:ScriptableObject {
 public Mesh mesh;public Texture2D[] formationNormals;
 [Tooltip("F01-B is 4m. 2.6m makes formations 35% smaller.")][Range(2.4f,4)]public float textureCoverageMetres=2.6f;
 [Range(0,1)]public float treeColorVariation=.85f;
 [Range(0,.08f)]public float lobeColorVariation=.025f;
 [Range(0,1)]public float normalStrength=.32f;
 [Range(.4f,.9f)]public float targetCardExposure=.88f;
 public bool cardsEnabled=true;
}
}
