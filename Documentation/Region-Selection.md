# Region selection and navigation

The regional front end now shows a wider geographical map across the available viewport, with a movable 14 × 14 km selection boundary. The user confirmed that the map stays fixed at the farthest zoom; it is the selection square that moves.

## Choosing and locking

Before locking, drag inside the gold boundary to reposition it, or use arrows/WASD to nudge it. Clicking the map also recenters the square. The camera stays fixed and zoom is unavailable until the choice is locked. The boundary is constrained only to actual source coverage. Terrain and viewport-visibility constraints no longer resist movement. Its physical dimensions do not change.

Lock Region saves the chosen bounds and switches to the regional overview. The boundary can no longer be dragged or nudged. A 1 km district grid appears inside it. Saved selections reopen in their locked state. The currently supported square size is 14 km; this revision does not add a region resize tool.

Once locked, +/− or the wheel zooms. At the farthest zoom, panning, rotation and tilt do not move the fixed overview. Zooming in enables arrows/WASD to pan, Shift + arrows to tilt/rotate, Q/E to rotate, and right-drag rotation over the map. Home or zooming fully out restores the fixed overview and clears the pan offset. G toggles the district grid. Double-clicks enter a district only inside the locked boundary.

The broader terrain remains visible as geographical context, but only the locked square belongs to the selected region. Its boundary and internal district grid identify that extent; clicks outside it do not enter a district.

## Rendering

RegionalReliefView fills the physical canvas width between the existing header and footer. During inspection the HDRP render target was 3318 × 1250 pixels, matching that visible rectangle. HDRP Linear color space, TAA, no dynamic resolution, the approved balanced green/brown palette and isolated lighting are retained. The source maps are in Art/RegionalRelief/RegionSelection and were baked from the existing canonical 40 km source with the same palette and physical-metre derivative settings.

The chooser uses a fixed orthographic isometric overview at 35.26439° tilt and 45° heading. This gives a consistent physical scale across the viewport and keeps the complete selection square visible. Zoom changes orthographic size. Detailed playable districts keep their separate perspective camera and native HDRP water; the approved River District is untouched.

## One geographical source

The geographical source is the existing immutable sf-bay-40km-v1 NOAA elevation/water dataset. RegionalTerrainData.SelectionSource loads and verifies its original files. Selection does not run a procedural generator, rewrite a heightmap or rasterize another independent region.

RegionalTerrainData.Crop creates a read-only view sharing the exact original Float32 elevation and UInt8 water arrays. Its explicit source offsets map region-local metre coordinates back to the canonical array. Runtime metadata flags isSourceView and records sourceRegionId, sourceWidthMetres, sourceDepthMetres and source offsets. For such a view, samples/sampleSpacing describe the backing source grid; width/depth describe the selected geographical extent. These runtime views are recreated from descriptors, not loaded as standalone raster datasets.

The selected region contains 14 × 14 districts of 1000 × 1000 m. Each native TerrainData uses 257² nodes sampled through the same deterministic bilinear evaluator as the region view. Water classifications use the corresponding canonical source nodes. Shared coordinates on adjoining districts remain identical. The global source vertical encoding range is retained for matching native terrain borders. Native water footprints use these same window water samples.

RegionSelectionStore saves versioned JSON at Application.persistentDataPath/TestRegionSelection.json. It records source ID, elevation/water checksums, the selected origin and the 14 km size. Loading checks all these fields and requires complete source coverage. Writes use a temporary file and atomic move/replace, retaining the prior descriptor when replacing. V4 saves and original source rasters are not modified.

## Validation

- Full-width native-resolution HDRP viewport and complete visible selection outline were inspected in Game view.
- Arrow navigation moved the square while camera position and zoom remained fixed.
- A mouse-drag event sequence moved it approximately 500 m east and 199.95 m north, without moving the camera.
- The actual Lock Region button saved and locked those bounds. Subsequent attempts to move the boundary had no effect.
- Farthest-zoom panning was blocked; closer zoom enabled it; returning to farthest cleared pan.
- The descriptor reloaded and restored the locked state across a fresh Play session.
- Reference identity checks confirmed that selected and source regions share the same elevation array. A selected-region sample equalled its source-coordinate sample exactly.
- All 196 derived district windows evaluated successfully, with 364 bit-identical shared edges.
- A district picked relative to the saved window entered district (11,8), producing native 1000 × 1000 m TerrainData with 257² nodes. Back returned to the locked overview.
- Canonical source files and all ten protected River/Forest/Victorian scene, terrain and material assets retain their hashes.

The QA-created selection was removed only after verifying its exact saved hash. The final view is deliberately left unselected so the user can choose their own bounds. No existing user selection was replaced. The 30 FPS cap remains; no populated-city performance claim or standalone build was made.

## Flat and responsive isometric guide

The gold selection boundary is now four straight segments on a constant presentation plane, with depth testing disabled so hills cannot hide it. Its points never sample elevation. Selection clicks and drags intersect the same flat plane directly instead of marching through the DEM. District entry after locking still performs terrain-aware picking.

Dragging retains the pointer’s grab offset, continues outside the viewport while held, and clamps only to real source bounds. The former projected-visibility binary search was removed. Arrow nudges are aligned to the rotated screen view. The native region bounds remain a geographic 14 km square; its diamond appearance comes from the camera projection.

Validation: four drag trajectories across land/water and beyond the viewport tracked the flat-plane pointer with maximum source-coordinate error 0.238 m (well below one display pixel), without changing the camera. The four updates took approximately 0.17 ms in the editor; this is an input-processing check, not an FPS benchmark. The guide has exactly four vertices at identical presentation height. Runtime compilation passes. The in-progress, unlocked selection position was restored after verification. Source geography, colors, district size and locking rules are unchanged.

## Enter prompt and optional outside fade

The top header now says “Hit <Enter> to select region” while choosing. Enter or numeric-keypad Enter uses the same locking/save path as Lock Region. Region view clears the menu’s default focused Back button so Enter does not accidentally return to the menu. After locking, the prompt changes to “Region selected”.

A native-resolution UI overlay gently darkens everything outside the projected flat gold guide, reaching 58% opacity over approximately 0.24 seconds. The selected interior remains unchanged. RegionOutsideFade clips the viewport rectangle against the convex guide to generate only its complement; it never changes terrain materials, source data or geometry. The mask follows zoom/pan/rotation, clips to the viewport, and does not intercept pointer events. F toggles the fade after locking for comparison. The gold guide, existing district grid and navigation rules are retained.

Actual Enter input locked and saved the region. The generated mask’s area matched viewport-minus-region area with relative error below 2e-8. Its raycast target is disabled. Actual F input toggled fade off and back on; zoomed panning still works. The rendered result was inspected. The temporary QA save was removed after checking its exact hash, restoring the user’s prior unlocked position.

## Smoother zoomed navigation

Zoomed camera movement now eases over approximately 85 ms, with eased rotation and zoom. Orthographic panning uses a stable focus height rather than sampling changing terrain height at every pan position, removing vertical bobbing across steep relief. The farthest view still snaps to its fixed, non-panning state.

The runtime requests up to 60 FPS while navigating and for 0.35 seconds after input, returning to 30 FPS when idle. Disabling the region view also restores the 30 FPS cap. This is a transient navigation target, not a guarantee of 60 FPS in the live editor.

A 1025² mesh is used in broader views (2.10 million triangles versus 8.39 million). Below zoom factor 0.28 the original 2049² geometry is restored; switching back uses a 0.36 threshold to avoid repeated toggling. Both meshes are generated and cached once, with switches using a mesh reference swap. Source height data, colors, 4097² normal maps, selection bounds and playable district terrain are unchanged.

During comparable 100-frame live-editor pan samples, the original mesh averaged 29.79 ms per frame and the lighter mesh 25.13 ms, with median times 28.95 and 24.45 ms respectively. Neither result establishes a standalone-player FPS figure. Camera vertical range during the pan was zero after the focus-plane fix. The prior baseline was capped at 30 FPS; an initial GPU sample was about 8.5 ms, so geometry was not assumed to be the sole cause.

## Follow-up UI frame pacing pass

The outside-region fade now owns a nested Canvas (no raycaster), keeping moving-mask rebuilds separate from static menu batching. Polygon clipping reuses three preallocated lists instead of allocating lists on each camera frame. Viewport layout is recalculated only when canvas pixels or parent scale change; the HDRP render texture and UI remain at native resolution.

A repeat 100-frame editor navigation sample measured 24.60 ms average before and 25.09 ms after (p95 41.85 vs 49.08 ms): no demonstrated overall frame-time improvement. The changes remove avoidable UI work but must not be described as a measured FPS gain. A 513² mesh trial averaged 24.53 ms with a 51.47 ms p95, so it was rejected as an automatic movement LOD: it did not fix the spikes and would reduce relief quality. The accepted 1025/2049 policy is retained. Remaining editor stutter needs a standalone player comparison before further visual compromises.

## Standalone Mac comparison

Built a non-development universal macOS player (ARM64 + x86_64), all three existing build scenes, no build errors. Optional `--region-pan-benchmark --benchmark-output <absolute JSON path>` opens the saved region, warms 120 frames, pans for 360 frames, writes frame statistics and leaves the region interactive. Normal launches do not instantiate the diagnostic. Source and saved-selection hashes remained unchanged.

At a 1660×643 relief target the standalone averaged 16.80 ms (59.5 FPS), median 16.67 ms, p95 17.54 ms. At 3318×1269, close to the editor's 3318×1250, it averaged 23.75 ms (42.1 FPS), median 16.81 ms, p95 49.65 ms. Both used 1025² geometry and a 60 FPS navigation target. FrameTimingManager GPU/CPU counters were unavailable (zero) in this release build; only frame intervals support these conclusions. This is a short sample, not a sustained thermal or populated-city benchmark. The resolution dependence supports investigating regional render cost/scaling next; it does not establish a specific GPU bottleneck.

## Aggressive map resolution during navigation

RegionalReliefView preallocates a native HDRP render texture and a navigation texture at one third of its width and height (about 11.1% of the pixel count). Pan, rotation, tilt and zoom use the navigation texture while input is active and for the existing 0.35-second settling window. The native texture returns afterward. Switches only change references; textures are recreated solely on viewport resize. Camera aspect, geographic scale, mesh LOD, source data and region bounds are unaffected.

Only the offscreen map changes resolution. Canvas dimensions, text, controls and the outside-region fade stay native. Bilinear filtering enlarges the intentionally soft navigation image. Both owned textures are released when the view is destroyed. The full-resolution stationary appearance is preserved.

Standalone verification at the same 3318×1728 window: navigation texture 1106×423, restored idle texture 3318×1269. 360 sampled pan frames averaged 16.71 ms (59.8 FPS), median 16.67 ms, p95 16.92 ms. Native-only comparison was 23.75 ms mean / 49.65 ms p95. Release build succeeded with zero errors; saved selection and ten protected assets retain their hashes. Idle full-detail rendering was visually checked. These are short-run measurements.

## Larger district tiles

Selected-region districts are now 2×2 km: twice the width and depth, four times the area of the previous 1×1 km tiles. The 14×14 km selected boundary and saved location remain unchanged; the grid is 7×7 (49 districts). Overlay placement, picking and runtime terrain windows use RegionalTerrainData.SelectedDistrictSizeMetres (2000). Each district uses 513² height samples to preserve the previous sampling spacing. Verified all 49 source windows and all 84 shared edges bit-identically; source geography and protected River District assets are unchanged. Historical 1km-grid descriptions above describe the earlier iteration.

## Live district tiles

Locked regions now highlight the district under the mouse with a terrain-following translucent gold fill and brighter perimeter. The highlight works across land and water, follows the same source-height picking as double-click entry, hides outside the selected region, and resets when leaving the view. Stationary-pointer/stationary-camera picking is cached; the reusable hover mesh is rebuilt only when the hovered cell changes. Hover materials and mesh are owned and released by the view.

Double-click enters the matching 2×2 km source district. BayDistrictView explicitly disables terrain foliage; these bare districts contain no trees, detail instances or buildings. Existing default HDRP ground and canonical-mask native HDRP WaterSurface remain. The original River District development scenes are independent and unchanged.

Verified hover via mouse position input (cell 5,1), source-space picking and double-click PointerEventData entry into coastal cell 5,4, 2000×2000 m terrain, zero tree instances, zero detail prototypes, foliage disabled, and one native WaterSurface. Inspected the rendered hover and bare coastline, then verified return to the map. Regional low-resolution navigation remains active. Ground/coast appearance is the starting material setup for the next visual pass.

## Six zoom stops for bare Bay districts

BayDistrictView now enters at Zoom 1 (full 2×2 km district) and exposes six clamped stops. Onscreen +/− buttons, main keyboard +/= and −, numpad +/−, and wheel step one level at a time; holding a keyboard key no longer performs continuous exponential zoom. A native UI label shows Zoom N / 6, and endpoint buttons disable appropriately. Position and rotation ease between stops.

For the 2 km district, target orbit distances are 2600, 1300, 650, 325, 162.5 and approximately 66.84 metres. Default pitches are 45, 45, 40, 32, 25 and 20 degrees. At the default closest stop, the target camera height is corrected against the actual terrain/water beneath the camera to 22.86 metres (75 feet), with orientation adjusted to retain the focus point. This is a new CityForge calibration inspired by the requested six stops, not verified SimCity camera internals. Shift arrows still rotate/tilt; manual tilt persists through zooming and overrides the default close-height preset. Home restores centred Zoom 1 and default tilt/heading. Panning is bounded and terrain-aware; a 3m safety clearance prevents clipping during transitions.

Verification: all six destinations inspected through runtime camera state, all target distances descend, the closest height measured 22.86m above local terrain. Five + button invocations progress from 1 to 6; both bounds clamp correctly. The closest rendered view and visible Zoom 6 / 6 controls were inspected. The district is left at Zoom 1 for testing. Existing ground, coastline, native HDRP water, source terrain, and zero vegetation remain unchanged.

## District layout before locking

The movable region guide now includes twelve interior preview lines, showing all 7×7 two-kilometre district tiles before selection. Preview lines use the same flat guide plane and always-visible gold material as the outer boundary. Moving the selection only translates this cached grid; no terrain sampling or mesh rebuilding is added to dragging. The outer outline remains thicker and brighter. Locking hides the flat preview and retains the existing terrain-following district grid and live hover/entry behavior.

## Adaptive detailed-district rendering

BayDistrictView now renders HDRP scenery to cached native and one-third-linear-resolution textures, switching to the latter during pan/turn/tilt/zoom and the camera's settling motion. A separate overlay Canvas displays this world image; district labels/buttons remain native at a higher sorting order and the image does not intercept input. A dedicated empty display camera keeps the screen render path valid. Navigation requests 60 FPS; idle requests 30 FPS. Viewport resize recreates the two textures; regular navigation only swaps references. Closing releases both textures and restores the front-end view.

Terrain's screen-space mesh-error budgets are 40 / 28 / 18 / 8 / 4 / 2 pixels across Zoom 1–6, letting Unity choose much coarser rendering at the three broad stops without altering authoritative heights or colliders. Native HDRP water ripples, caustics and its second large wave band are disabled at Zoom 1–3 and restored at 4–6. Vegetation remains absent at all levels.

The native custom water footprint now merges consecutive fully wet cells into row strips. Partially wet shoreline triangles use the exact original midpoint clipping, retaining all source-mask coastline detail. Buffers are reused during construction instead of allocating many lists per triangle. For the coastal test district in the current saved region, geometry reduced from 892,230 vertices / 298,904 triangles to 20,002 vertices / 8,816 triangles. The optimized mesh area and original mask-triangle area both measured exactly 2,246,232.9864501953 square metres. HDRP WaterSurface remains the water renderer. Protected riverside development scenes and terrain assets retain their hashes.

Standalone release verification at 3318×1728 (240 pan frames per stop):
- Zoom 3: 17.47 ms average (57.3 FPS), 16.67 ms median, 17.52 ms p95.
- Zoom 6: 16.76 ms average (59.7 FPS), 16.67 ms median, 16.70 ms p95.
Movement target 60 FPS, idle 30 FPS; measured moving image 1106×576 and idle 3318×1728, with native UI throughout. These are short pan samples on the M1 Max, not sustained/populated-city benchmarks.

Close-view panning trial: Zoom 3–6 now use a configurable 2× speed multiplier; Zoom 1–2 retain their previous speed. Pan speed remains proportional to zoom distance, with diagonal normalization and district bounds intact. Default speeds at Zoom 3–6 are approximately 455, 227.5, 113.75 and 46.8 metres/second. Resolution switching and camera easing are unchanged.

## Continuous shoreline contour

The earlier nearest-sample binary water footprint produced metre-scale stair steps along diagonal coasts and piers. Detailed district water now clips its boundary at interpolated signed depth (sea datum minus authoritative bilinear elevation), gated by tidal connectivity in the surrounding four source-mask samples. This changes the derived display footprint from the old midpoint binary approximation; the original elevation, binary mask, metadata and playable TerrainData remain untouched. Enclosed below-datum depressions with no local tidal connection remain excluded. No smoothing/erosion is applied to source heights and no extra terrain is invented. The source is approximately 10m DEM data; this improves interpolation rather than adding survey detail.

Wet interiors retain row-strip merging. The inspected coastal district now uses 19,151 vertices / 8,403 triangles. Across 8,200 emitted non-grid shoreline vertex instances, mean sampled datum residual was 0.077m and maximum 1.198m (linear triangle-edge approximation to the bilinear source). This supersedes the previous exact binary-mask-area check; matching that blocky footprint is no longer the rendering target. Canonical elevation/mask hashes and protected test-scene hashes pass unchanged.

Restored the user's exact Zoom 3 focus/heading, inspected the rendered shore, and confirmed visibly reduced large raster stairs. Native HDRP water, six zooms, 2× close-view pan speed and one-third movement render resolution are preserved.
