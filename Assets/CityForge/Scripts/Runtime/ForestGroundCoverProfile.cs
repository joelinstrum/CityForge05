using UnityEngine;
namespace CityForge.V5 {
public sealed class ForestGroundCoverProfile:ScriptableObject {
 public GameObject[] grasses;
 [Range(1,8)]public int stressMultiplier=1;
 public int seed=90431,detailResolution=1024;
 public float[] distances={0,0,800,440,250,125};
 public float[] densities={0,0,.02f,.08f,.3f,1};
}
}
