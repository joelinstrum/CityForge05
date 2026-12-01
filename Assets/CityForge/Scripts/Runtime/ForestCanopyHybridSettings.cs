using UnityEngine;
namespace CityForge.V5 {
public sealed class ForestCanopyHybridSettings:ScriptableObject {
 public Mesh mesh;public Material[] cards;
 [Tooltip("Only enabled after the two requested full PNGs have been validated.")]public bool cardsReady;
 public bool cardsEnabled=true,triplanar=true;
 [Range(.5f,2)]public float textureScale=1;
 [Range(.6f,1.2f)]public float brightness=1;
}
}
