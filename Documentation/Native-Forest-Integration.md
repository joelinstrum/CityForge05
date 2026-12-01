# NatureManufacture Forest Environment — First HDRP Selection

November 28, 2026. Added a focused selection of owned Forest Environment assets to the normal River District, preserving the approved scene's house, three London planes, sun, exposure, lens, terrain, grass, and native HDRP water.

## Import and disk recovery

The downloaded Forest Environment package existed in the Unity Asset Store cache, but the initial extraction had exhausted disk space and its assets had not reached V5. The user explicitly approved removing only Temp/Export Package/af64057e4af904c82a00ced7e72b879c. Selected base files and the embedded HDRP 17.1 / Unity 6.1 support archive were preserved first; only that approved temporary folder was removed. The original downloaded .unitypackage and existing project assets/scenes remain intact. There was ample free space afterward; no further cache/source cleanup was performed.

The selection imports 39 asset files with their original GUIDs: HDRP prefab/material/model overrides plus required source textures. Three already-installed NatureManufacture HDRP foliage/bark/cross shaders are reused, with their source files preserved. The three existing foliage diffusion profiles have the same GUIDs as the Forest support pack and remain in the approved volume. No Forest demo scene, pipeline asset, sky/lighting volume, water shader, terrain material, or URP support package was imported.

The original package supplied two stale serialized texture GUIDs in M_beech_trunk_02's legacy _BaseColorMap and _NormalMap fields. These fields are not declared by its active NatureManufacture HDRP Bark shader; its actual Trunk/Bark texture properties resolve to the included textures. No guessed texture replacements or global shader changes were made. Optional lightmap/thickness/layer inputs retain the publisher defaults.

## Planted selection

| Native asset | Count | Authored approximate height | Use |
| --- | --- | --- | --- |
| beech_tree_02 | 2 | 13.4 m | Larger beeches at the woodland/river edges |
| beech_tree_00_C | 3 | 5.5 m | Young beech trees |
| beech_plant_01 | 4 | 1.6 m | Small saplings/understory |
| fern_01_1 and fern_01_3 | 28 total | 0.33–0.43 m before slight uniform variation | Four localized fern patches |

Source geometry, texture colors, and native HDRP materials are retained. The tree/sapling instances keep their authored scale; fern instances have small uniform size/rotation variation. A nearby pine was cleared for spacing. Native tree-instance LOD thresholds keep mesh crowns through normal district views and retain cross cards for far zooms; source prefab thresholds are not overwritten. No forest-wide tree replacement or performance guarantee is implied.

The district now contains 2,596 trees/saplings including the three London planes and nine new beech specimens. The existing dry-land ellipse-union canopy estimator reports 27.46879%, rounded to 27.5% in the HUD. Fern clumps are excluded from tree count and canopy estimation.

## Persistence and controls

Assets live under Assets/NatureManufacture Assets/Forest Environment Dynamic Nature. Scene instances are grouped as NatureManufacture — woodland trees and NatureManufacture — woodland ferns in TestDistrict.unity. NativeForestPlanting.cs handles focused placement. LondonPlanePlanting.UpdateStatistics now includes the native tree group. TestDistrictBuilder plants and counts both the London planes and native beech selection during a full district rebuild.

Normal Regions → Test Region → double-click entry loads the saved selection. Existing six zoom stops, tilt/turn/pan controls, Home riverside framing, Back/Escape, and the 30 FPS cap remain.

## Verification

Unity compiled the placement utilities. All selected prefab types resolve to NatureManufacture/HDRP/Foliage shaders; sampled tree materials report shader support, and their rendered appearance was inspected without pink/error materials. A normal Back → Region → double-click district round trip retained all nine beech specimens, 28 fern clumps, and three London planes. Inspection confirmed the 59° lens, EV12.2 exposure, sun rotation (36,35,0), native River WaterSurface with null customMaterial, and 30 FPS cap. No new FPS benchmark was performed.

Screenshot: CityForge-V5-Native-Forest-Riverside.png in chat outputs. Forest-Selection-Assets.json records imported paths and GUIDs. Licensed source art remains private.

## Bay terrain pilot grove — November 29

The new authoritative Bay district path has a separate, localized Forest Environment test in district **5,4** (zero-based 4,3). Other Bay districts remain bare. `DistrictForestPalette` references the existing private HDRP prefabs directly, with no source mesh or material edits. A seeded 156 m-wide grove near local (95, −330) contains 38 mature/young beeches, 14 saplings, and 64 fern clumps. Placement rejects sandy terrain, submerged ground, and district edges; terrain height is sampled without alteration. Small uniform scale/yaw variation preserves native shapes. The pilot is a visual test, not geographically surveyed vegetation or the eventual 25–30% coverage distribution.

The three installed NatureManufacture diffusion profiles are registered in a district-local foliage-only volume. Existing grass/sand layers, lighting, exposure, water, authoritative heights, source water mask, saved region selection, and original River District remain intact. No forest floor texture pass is included yet; the accepted grass remains the ground beneath this first grove.

Instance-local LOD thresholds retain mesh crowns at closer views and native cross cards at distance. Tree shadows are disabled at zooms 1–3 and restored at 4–6. Saplings/ferns are distance-limited to 180 m and zooms 4–6, with shadows at 5–6. Existing reduced-resolution movement rendering remains active. These changes do not overwrite publisher prefab settings.

Resource: `Assets/CityForge/Resources/Forest/DistrictForestPalette.asset`; setup menu: CityForge V5 → Trees → Prepare Bay Pilot Grove. Runtime code: DistrictForestGrove.cs and DistrictForestPalette.cs. The palette exposes counts, seed, and radius for later adjustment. Returning to the same district repeats the seeded planting. The separate old ForestRiver/TestDistrict scenes are not rebuilt.

Verification: 38 trees and 78 understory instances placed; no missing/unsupported materials; all renderers use the Bay layer; all three foliage profiles resolve. Rendered close view inspected. Protected original scene/terrain/material hashes match the saved baseline.

Standalone release benchmark: zero build errors. The explicit `--district-pan-benchmark --forest-focus` test pans around this grove for 240 frames at each zoom, retaining native-resolution UI and one-third-linear-resolution movement rendering (1106×576 at a 3318×1728 window). Mean FPS at zooms 1–6: 59.4, 59.4, 59.7, 59.7, 59.4, 59.7; 95th percentile frame times 16.67–17.19 ms. Idle returns to full resolution at the existing 30 FPS cap. This measures only this localized pilot, not future district-wide vegetation or a populated city. Report: Standalone-Forest-Panning.json in the chat outputs.

## Grass-only Bay stress test — November 29

District 5,4 now runs a separate ground-cover stress test. While the ground-cover stress resource exists, BayDistrictView plants grass instead of the pilot tree grove. The grove code, palette and original River District remain intact; no new trees or ferns are added by this test. Other Bay districts remain bare.

Three native Forest Environment Unity Terrain grass prefabs (01_1, 02_1, 03_1), their FBX models, HDRP materials and required textures were selectively imported from the already-owned package and its HDRP 17.1 support archive. Existing installed shaders were reused without overwriting them. New private assets imported: 21; manifest recorded in work/Forest-Grass-Imported.json. Original grass meshes have 41, 29 and 40 triangles, and authored heights around 0.30–0.41 m. Local prefab/material adaptations live in Resources/Forest/Grass, with cooler green Healthy/Dry tints, instancing enabled and grass shadow casting disabled. Publisher assets are not recolored. The three existing foliage scattering profiles are registered in a grass-only volume.

DistrictGroundCover uses native instanced Terrain details, InstanceCountMode, a 1024² detail map and 16-cell patches. Seeded clusters sample the authoritative district terrain and approved grass/sand weights; submerged ground, sandy areas and slopes over 32° are excluded. The normal multiplier stores 713,464 clumps in this selected district. The count is stored population, not simultaneously visible instances. StressMultiplier permits heavier tests; native detail readback is used for the reported stored count.

Zoom-dependent density/distance LOD uses the same lightweight meshes, not a multi-mesh LODGroup: zooms 1–2 completely disable drawTreesAndFoliage, with distance/density zero. Zoom 3 begins at density .02 and 800 m distance, zoom 4 .08/440 m, zoom 5 .3/250 m, zoom 6 1/125 m. Longer far-zoom ranges compensate for the elevated camera; nearby zooms use denser, more localized cover. Values are exposed in Resources/Forest/GroundCoverStress.asset. Native distance fade/culling and existing reduced-resolution navigation rendering remain active. No terrain height, coastline, grass surface texture, sky, exposure or water settings are changed by this pass.

Setup menu: CityForge V5 → Ground Cover → Prepare Forest Grass Stress Test. Opt-in standalone benchmark: --district-pan-benchmark --grass-focus --grass-stress 1 (or 4), plus --benchmark-output. Tests all six zooms, logs density/distance and stored population, and pans around local (95, −330). Normal game launches do not execute the benchmark.

Normal-density standalone test at 3318×1728: stored native detail readback 713,464 clumps. Panning at one-third linear resolution (1106×576), zooms 1–6 averaged 59.4 / 59.2 / 57.3 / 58.7 / 59.0 / 59.4 FPS. Stationary full-resolution samples averaged 29.5 / 30.0 / 25.5 / 26.5 / 29.3 / 29.5 FPS, with the existing 30 FPS idle cap. Zoom 1–2 density/distance are zero and drawTreesAndFoliage is disabled. Mid-zoom full-resolution performance is the limiting normal-density case. Benchmark records 240 moving frames plus 60 idle frames per zoom after settling; results are specific to this district and machine, without buildings or trees. JSON: Standalone-Grass-1x.json in chat outputs.

Four-times requested density stress test: native readback stores 2,650,408 clumps rather than an exact fourfold count because Unity limits per-cell detail counts. Panning FPS at zooms 1–6: 58.9 / 59.5 / 36.3 / 43.5 / 55.9 / 59.3. Full-resolution stationary FPS: 29.9 / 30.0 / 19.6 / 22.0 / 25.7 / 29.1. JSON: Standalone-Grass-4x.json. Mid-zoom visible area is the limiting case; keep normal multiplier 1 as the default. No density reduction or grass texture changes were applied to hide the result. The temporary standalone test was closed and Unity returned to the normal-density close grass view. Baseline protected scenes/assets passed hash verification.

Grass stress test rejected after visual review. Removed DistrictGroundCover planting from normal Bay district entry and restored the previously approved pilot tree grove. Approved textured grass/sand ground and physical sky are unchanged. Imported source assets and isolated benchmark utilities remain private and inactive during normal play; no original files were deleted.

## Bay district woodland — November 29, 2026

The user requested varied Forest Environment trees covering 30% of the open Bay district (5,4). That district now uses nine publisher beech canopy variants (01–09), with seeded broad woodland patches and irregular clearings. Other districts remain bare. Native shapes/materials and modest uniform scale variation are retained. The 4 m rotated ellipse-union estimator counts overlapping crown samples once and divides by dry-land samples, excluding tidal water. It reports 7,330 canopy trees and 30.0014% estimated dry-land canopy for the current saved selection. This is an approximate crown footprint, not botanical leaf-area measurement. The localized saplings/ferns remain; modeled grass remains disabled.

Private HDRP assets were selectively restored from the owned package without overwriting installed source assets. Setup now populates `canopyVariants`; `targetCanopy` defaults to 0.30. Native LOD and existing zoom-dependent shadows, understory culling, and movement-resolution rendering remain. Nine variants passed supported-material checks; Unity compilation succeeded and all ten protected scene/terrain/material hashes match the prior baseline. No standalone performance benchmark was run for this larger woodland.

### Noon lighting trial

The user requested a noon-lighting trial and crisper shadows without extra performance stress. Bay daylight now uses 60° sun elevation (yaw remains 315°), 70,000 lux and EV13 (half a stop brighter than EV13.5). Physical sky remains in place. Shadow softness scale is 0.5; the existing shadow atlas resolution/filter quality are unchanged. At close zooms 4/5/6, directional shadow distance is 1,200/600/300 m respectively, concentrating the existing map on nearby detail instead of the prior 6 km range. Overview distances remain 6 km, and tree shadows remain disabled at zooms 1–3. This trades distant close-view shadow coverage for sharper nearby shadows; no contact shadows, ray tracing, or extra lights were enabled. Rendered same-view comparisons showed shorter, sharper tree shadows and brighter terrain/canopies. No measured performance claim is made.

The user approved the noon lighting and requested shadows about 40% lighter. Directional-light shadowDimmer is now 0.6 (previously 1), preserving the crisp shadow settings, sun, exposure, and shadow-map budget.

### Temporary navigation detail

District movement rendering now also lowers geometry detail. While the existing navigation state is active (pan/rotate/tilt/zoom and camera settling), a district-camera HDRP frame-settings override scales LOD bias to 0.5, selecting simpler tree LODs sooner. Terrain heightmap pixel error rises fourfold, capped at 80. On settling, the two camera LOD override bits are cleared and the original zoom-specific terrain error is restored (40/28/18/8/4/2). Zoom changes during movement use the movement-adjusted value for the new zoom. Tree prefab LODs, meshes, source heights, material textures, shadow lighting and global quality settings are unchanged. The existing one-third-linear-resolution world rendering and native UI remain. More distant trees may transition to cards/cull sooner while moving. No new measured FPS claim is made.

Runtime checks passed all six zooms: moving terrain errors 80/80/72/32/16/8 return to 40/28/18/8/4/2, and both tree LOD override bits clear at idle. A live navigation-window check at zoom 5 confirmed movement rendering and terrain error 16 were active together.
