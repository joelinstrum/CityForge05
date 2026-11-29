# London Plane A–D — HDRP comparison

November 28, 2026. Four London plane variants were found in the local V4 project; its Coastal_Prototype.md confirms the original four-variant London plane experiment. These are separate from the six-item PlanePack asset family.

Source: /Users/joelinstrum/dev/CityForge - V4/Assets/CityForge/Art/Trees/LondonPlaneA–D and their _LOD1 exports. Thirty-two original FBX, JSON, and texture files were copied unchanged to V5's private Art/Source/LondonPlanesV4 folder. SHA-256 checks match the source copies. V4 materials, scripts, and impostor dependencies were not imported.

The four prefabs use HDRP/Lit materials with original leaf, bark, cap, and normal textures, alpha cutoff 0.3, double-sided cutout foliage, original muted summer colors, instancing, and two mesh LODs. Uniform 18 m normalization and common ground alignment reproduce V4's existing wrapper, without changing mesh/UV data or stretching individual axes. No wind animation is claimed for these static FBX assets.

| Variant | Near triangles | Distant triangles | Near height |
| --- | --- | --- | --- |
| A | 22,745 | 7,960 | 18 m |
| B | 20,925 | 7,323 | 18 m |
| C | 8,662 | 3,030 | 18 m |
| D | 8,662 | 3,030 | 18 m |

Triangle totals include every submesh. Distant geometry has small height differences inherited from the original exports (approximately 17.82–18.00 m). Both tiers are textured meshes, with no whole-tree impostor dependency.

## Comparison scene

Assets/CityForge/Scenes/LondonPlaneComparison.unity is a separate copy of the approved detailed TestDistrict. Four London planes are arranged A, B, C, D from left to right in a foreground clearing. A total of 123 nearby pine instances were removed only from this comparison scene so their silhouettes are readable. The original TestDistrict, its measured forest coverage, lighting assets, house, and normal region-entry route are unchanged. The comparison HUD intentionally describes the trees rather than displaying the original district's canopy percentage for this modified clearing.

The same sun, exposure, sky, HDRP native river, grass, house, district slab, six zoom values, camera controls, and 30 FPS cap are retained. The comparison has its own saved arrival focus and Home view, avoiding changes to the normal district's arrival camera. Runtime inspection confirmed all eight mesh tiers use HDRP/Lit with no missing material slots; near height is 18 m for every tree, and the rendered four-tree comparison was visually inspected.

Editor utilities: CityForge V5 > Trees > Build London Plane Comparison, and Open London Plane Comparison. To play an opened comparison manually, turn off Front End > Play From Startup so Play uses the active scene, then turn it back on when returning to the normal menu workflow. The automated preview restores the normal Startup play-scene override after it begins. Back to Region returns to the usual region/menu flow.

The screenshot is CityForge-V5-London-Planes.png in chat outputs. This is a comparison trial, not a district-wide replacement or a new performance benchmark. A/B are materially heavier than C/D; forest-wide use needs a separate density/LOD performance check.

Update: Three variants are now also planted permanently in the normal district near the house. See London-Planes-Near-House.md. The comparison scene remains separate.
