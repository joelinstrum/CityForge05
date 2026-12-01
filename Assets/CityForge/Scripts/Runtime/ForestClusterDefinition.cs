using UnityEngine;
namespace CityForge.V5 {
// Resource authoring data only. Harvesting/economy behavior is intentionally separate.
public sealed class ForestClusterDefinition:ScriptableObject {
 public string resourceId="temperate-woodland-lab-v1";
 public int seed=6117;
 public Vector2[] boundary;
 public GameObject[] edgeTrees;
 public Mesh closeCanopy,lowerCanopyCandidate;
 [Range(0,400)]public int interiorTreeCount=256;
 [Range(.3f,1.4f)]public float density=1;
 [Range(0,10)]public float interiorSetback=4;
 [Range(20,140)]public int perimeterTreeCount=84;
 public int innerDetailedTrees=14,outlyingTrees=10;
 [Range(3,8)]public float detailedSpacing=4.6f;
 public Vector2 detailedHeightMetres=new Vector2(14.5f,19);
 [Range(0,1)]public float leafTintStrength=.65f;
 public bool edgeVisible=true;
}
}
