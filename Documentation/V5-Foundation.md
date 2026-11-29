# V5 visual foundation

Created November 28, 2026, separately from CityForge V4 at `/Users/joelinstrum/dev/CityForge - V5`.

Unity 6000.1.12f1; HDRP 17.1.0; Metal on the user's Mac. The first milestone is the forest and river from Seta's tutorial https://www.youtube.com/watch?v=g1e-fftV1gE and the user's three November 28 screenshots. Focus on natural teal/deep water, transparent rocky shallows, irregular exposed shorelines, patchy ground cover, pine woodland and physical daylight. Fixed camera; no gameplay controls.

Use `CityForge V5 > Build Forest River Foundation` to prepare `Assets/CityForge/Scenes/ForestRiver.unity`. Rebuilding replaces this one prototype scene and its generated content. Preserve hand-authored changes before rebuilding. The river is a native HDRP WaterSurface with simulated ripples, absorption, refraction and caustics. Reflections use HDRP's own screen-space and planar reflection systems. Physical daylight and fixed EV exposure form the starting lighting baseline.

Licensed source assets are private local copies, with original GUIDs and untouched source meshes: installed purchased pine trees; NatureManufacture Meadow ground, grass and rocks using its native HDRP 17.1 support package. The video's exact Mountain Environment pack is not installed, so scenery models differ. No V4 custom water/foliage shader, distorted tree crown, gameplay code, saved region, or biome catalog is imported.

Additional shore texture: Poly Haven River Small Rocks, https://polyhaven.com/a/river_small_rocks, CC0, Rob Tuytel / Rico Cilliers. 2K, nominal 2.9m scale. The HDRP mask packs metallic=0, AO from ARM R, height=.5, smoothness=1−ARM G.

The initial scene is an environment test. The next phase is importing the latest prepared CityForge buildings into this lighting setup and validating daytime, dusk, interiors and performance. The Painted Lady now has a separate riverside visual-test scene; see `Victorian-River-Test.md`. Preserve approved models and sealed source packages during further migration.


Initial validation: the scene saves and reopens with five terrain layers, stone coverage on the shore, instance-count terrain detail scattering, all foliage diffusion profiles, and persisted lighting-volume components. The native river uses 6m absorption distance, low agitation, independent fine ripples, refraction, subtle caustics, screen-space reflections and a planar probe. Daylight is 70,000 lux with fixed EV12.2; blur/depth-of-field are disabled for inspection. Main camera prioritizes the water and shore. Source tree geometry remains unchanged.

No populated-city performance claim or building validation is made from this environment test. Exact tutorial tree/grass models remain unavailable locally; its Mountain Environment package has not been bought or installed. Current foliage uses the installed assets listed above.


First building comparison: `ForestRiverVictorian.unity` contains a static HDRP adaptation of the approved Painted Lady, with original geometry and both existing mesh tiers. The original `ForestRiver.unity` and terrain are preserved separately. See `Victorian-River-Test.md` for exact scope and validation.
