# CityForge V5 — Accepted Scale and Six Zoom Levels

**Presentation superseded:** see District-Visual-Contract.md (in Documentation). The original 59° perspective lens and detailed Victorian scene now anchor the district; arrival/Home is Zoom 6. Physical scale and six reference sizes below remain valid; the 12° camera and 2,400-tree figures below are historical.
November 28, 2026. Joel accepted the recommended physical scale, six camera stops, and Small test district. These choices supersede the earlier PRD's undecided initial district dimensions.

## Physical scale

| Property | Accepted value |
| --- | --- |
| World units | 1 Unity unit = 1 metre |
| City tile | 16 × 16 m |
| Lot subdivision | 4 × 4 m; four subdivisions per city-tile side |
| Small district | 64 × 64 city tiles; 1,024 × 1,024 m |
| Medium definition | 128 × 128 city tiles; 2,048 × 2,048 m |
| Large definition | 256 × 256 city tiles; 4,096 × 4,096 m |

Small is implemented. Medium and Large are scale definitions, not generated/benchmarked districts. There is not yet a Lot Editor or a placeable grid in this V5 district; the constants establish its future scale contract.

The original 320 × 380 m river prototype has been expanded through terrain generation into a separate 1,024 × 1,024 m district, rather than scaling meshes or terrain textures. Its world bounds are x = −512…512 and z = −160…864, with a 1,025-sample heightmap per side. Original ForestRiver and ForestRiverVictorian scenes and source art remain separate. Approved ground texture tile sizes, original source tree meshes, and their existing size variation are retained.

## Camera stops

| Zoom | View | Reference half-height |
| --- | --- | --- |
| 1 | Entire city | 1,200 m |
| 2 | District | 600 m |
| 3 | Neighborhood | 300 m |
| 4 | City block | 150 m |
| 5 | Buildings | 75 m |
| 6 | Architectural detail | 37.5 m |

These are the user's supplied starting calibration values, not a claim of verified original SimCity camera internals. A Small district occupies only part of the frame at Zoom 1; the framing is not automatically changed to fill the screen for each district size.

Plus increments toward 6; minus decrements toward 1. Main keyboard +/= and −, numpad +/−, and wheel are supported. Transitions ease between the six destinations. Shift + Up tilts upward, Shift + Down tilts downward, with no simultaneous Up/Down panning. WASD/arrows pan, Q/E/right-drag rotates, Home restores Zoom 3 with a 45° pitch and 45° heading at the district centre. The focus stays inside district bounds, and pan speed scales with zoom. Zooming, tilting, and turning preserve the same focus point. Movement keys are suppressed while a text input owns focus.

## HDRP projection adaptation

The installed HDRP 17.1 camera reference warns that orthographic projection does not consistently support lit rendering; its ray-tracing documentation additionally warns about transparency, volumetrics, and planar reflections. To preserve the native-water and lighting foundation, this implementation uses a 12° vertical perspective field of view.

Camera distance = reference half-height / tan(6°). This exactly matches the requested vertical framing in the plane through the focus perpendicular to the camera. It is a near-isometric perspective view, **not mathematically orthographic**: objects at different depths retain some perspective scale variation. This is an implementation adaptation disclosed during the work, not a claim that the original game uses this camera model.

The local reference is Library/PackageCache/com.unity.render-pipelines.high-definition@5fc994029d91/Documentation~/hdrp-camera-component-reference.md. No URP renderer or replacement water shader has been introduced.

## District vegetation and water

The expanded district has 2,400 tree instances and estimated canopy coverage of 27.50312% over 1,025,280 m² dry land. The deterministic estimate uses the union of elliptical crown footprints on a 4 m sample grid, excluding river water and counting overlaps once. This is a mesh-bounds approximation rather than an exact leaf-silhouette measurement. The former 268-tree / 2 m sampling result applies only to the smaller prototype.

Native HDRP River WaterSurface and its planar reflection coverage now span the district. Water absorption, ripples, refraction, shore materials, and physical geometry scale remain based on the approved visual prototype. The enlarged district owns its terrain and lighting-profile assets, so its fog/shadow-distance adaptation does not modify the approved scene's profile. A coastal example remains future work.

## Verification

- Unity compiled and generated the separate Small district.
- Runtime terrain dimensions are exactly 1,024 × 1,024 m horizontally; the native river spans the same extent with no customMaterial.
- All six stops matched their half-height at the focus plane: the projected upper-edge test returned viewport y = 1 within floating-point tolerance.
- Zoom values below 1 and above 6 clamp correctly; pitch clamps to 5–80°.
- Deliberately out-of-bounds focus coordinates clamp to the district rectangle.
- Closest, neighborhood, and widest views were rendered and inspected, including native water at Zoom 6.
- District cap remains 30 FPS. This is not a populated-city performance benchmark, and no frame-rate guarantee is made for the enlarged map.

Implementation: CityScale.cs, TestDistrictController.cs, and Editor/TestDistrictBuilder.cs. Rebuild command: CityForge V5 > Build Test River District, outside Play mode. The overview remains an earlier cartographic placeholder and is not yet generated from the detailed district's canonical heights.
