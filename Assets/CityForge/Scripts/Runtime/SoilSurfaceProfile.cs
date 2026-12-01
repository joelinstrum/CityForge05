using UnityEngine;
namespace CityForge.V5 {
public sealed class SoilSurfaceProfile:ScriptableObject {
 public bool enabledByDefault=true;
 public TerrainLayer soilLayer;public Material controlBake;public Texture2D[] exposureMasks;public Texture2D edgeBreakup;
 public int controlResolution=4096;
 public float maskMetres=16,edgeMetres=1.5f,occupancy=.98f;
 [Header("Soil color only — existing grass is unchanged")]
 [Range(0,1.5f)]public float soilSaturation=.7f;
 [Range(.1f,1.5f)]public float soilBrightness=.9f;
 [Header("Occasional clustered exposure")]
 [Range(0,1)]public float patchFrequency=.6f;
 [Range(30,80)]public float distributionMetres=55;
 [Range(0,1)]public float distributionThreshold=.42f;
 [Range(.01f,.5f)]public float distributionFeather=.18f;
 public float distributionRotationDegrees=37;
 [Header("Patch variation — smaller mean area than the original experiment")]
 [Range(.25f,1)]public float patchScaleMin=.6f;
 [Range(.5f,1.5f)]public float patchScaleMax=1.25f;
 [Range(0,.6f)]public float shapeVariation=.22f;
}
}
