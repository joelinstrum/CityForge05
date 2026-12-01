using UnityEngine;
namespace CityForge.V5 {
public sealed class GroundDebrisPalette:ScriptableObject {
 public Material[] materials;
 public int seed=47119,maxProjectors=256;
 public float cellMetres=10,patchWidthMetres=4.5f,drawDistanceMetres=280;
}
}
