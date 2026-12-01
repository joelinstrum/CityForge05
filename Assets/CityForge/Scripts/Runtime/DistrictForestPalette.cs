using UnityEngine;
namespace CityForge.V5 {
public sealed class DistrictForestPalette:ScriptableObject {
 public GameObject[] canopyVariants; public float targetCanopy=.30f;
 public GameObject mature,young,sapling;public GameObject[] ferns;
 public UnityEngine.Rendering.HighDefinition.DiffusionProfileSettings[] diffusionProfiles;
 public int seed=6117,treeCount=38,saplingCount=14,fernCount=64;
 public float radiusMetres=78;
}
}
