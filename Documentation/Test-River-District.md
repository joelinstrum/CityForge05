# Test Region → HDRP River District

**Current visual implementation:** see District-Visual-Contract.md for the restored 59° lens, preserved Victorian scene, earth slab, 2,603 trees, and 27.51% canopy. Earlier measurements below are historical.

**Superseded scale:** the district is now 1,024 × 1,024 m with 2,400 trees, six zoom levels, and 27.50% estimated canopy. See Scale-and-Zoom.md for current controls, projection, measurements, and validation. Counts and dimensions below describe the initial smaller prototype.

November 28, 2026.

Regions opens the Test Region slab. A left double-click within its relief area loads TestDistrict asynchronously through an opaque loading screen. Single-click does not enter; duplicate entry is guarded. Back to Region or Escape returns directly to the overview, skipping the splash.

## District

This first detailed district uses the existing 320 × 380 m HDRP river-valley terrain, shore materials, grass, daylight, reflections, and native River WaterSurface. It is saved separately as Assets/CityForge/Scenes/TestDistrict.unity. The original ForestRiver and ForestRiverVictorian scenes are preserved. This is a river example; a separate coastal/ocean example is not included.

The overview slab remains a cartographic preview; its procedural relief is not yet derived from this district's saved terrain. Geography unification, region persistence, district-cell picking, and district editing remain future work.

## Tree coverage

268 original-mesh pine instances are distributed deterministically in patches with open banks and clearings. Estimated crown coverage is 27.581194% of 112,816 m² dry land, measured on a 2 m sampling grid using the union of elliptical crown footprints approximated from horizontal renderer bounds (90% of each bounding extent). Water is excluded from the denominator and overlaps count once. This is a reproducible canopy estimate, not an exact leaf-silhouette measurement or percentage of tree instances retained. Young pines from the dense baseline are removed in this separate district to keep coverage accountable.

## Navigation and performance

WASD/arrows pan. Shift + Up tilts the camera upward; Shift + Down tilts downward, with a 5–80° downward-pitch limit and no simultaneous arrow-key panning. Wheel or +/− zooms (both the main keyboard +/= key and numeric keypad are supported). Right-drag or Q/E turns, Home resets the arrival view. Camera movement is bounded and terrain-clearance constrained. Back/Escape returns to the region. The district is capped at 30 FPS with v-sync disabled to reduce continuous rendering heat; this is a cap, not a measured performance claim.

## Implementation

- FrontEnd.cs: double-click entry, loading screen, direct-return region state.
- TestDistrictController.cs: runtime district HUD, camera navigation, region return. RegionDistrictEntry handles pointer click count.
- Editor/TestDistrictBuilder.cs: repeatable separate-scene setup and measured canopy distribution.

## Verification

Installed Unity compiled the scripts. A dispatched single-click left Startup active; a dispatched double-click loaded TestDistrict. Runtime inspection confirmed native WaterSurface type River with null customMaterial, 268 trees, 27.58% estimated canopy, and a 30 FPS cap. A rendered screenshot was inspected. The actual district Back button returned to Startup with the Test Region overview visible and the cap retained. The riverside arrival camera was then saved to the district scene. No new FPS benchmark is claimed.

## Tree LOD correction

All 268 district pine LOD groups now retain mesh tiers down to 0.8% relative screen height before the billboard tier; mesh thresholds range from 12% down to 0.8%, with the billboard's cull threshold at 0.1%. Previously the inherited settings switched to billboard cards at ordinary district distances. The change is saved in TestDistrict and its builder, without modifying source tree assets or the approved baseline scenes. Saved settings were verified after re-entering the district, and the user's prior camera position was restored. Foliage meshes still use alpha-cutout leaf/branch cards as authored; this correction prevents whole-tree billboard substitution at normal viewing distances. The 30 FPS cap remains; no new performance benchmark is claimed.
