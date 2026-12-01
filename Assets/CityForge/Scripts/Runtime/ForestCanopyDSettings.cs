using UnityEngine;
namespace CityForge.V5 {
public sealed class ForestCanopyDSettings:ScriptableObject {
 public Mesh mesh;public Mesh primaryWire,secondaryWire,cardWire;
 public int secondaryLobes=24;public int seed=8874;
 [Range(.7f,1.3f)]public float secondaryScale=1;
 [Range(.1f,.45f)]public float embedDepth=.24f;
 [Range(0,.1f)]public float formationColorVariation=.045f;
 public bool cardsEnabled=true,secondaryEnabled=true;
}
}
