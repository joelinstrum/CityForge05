Current workflow: **Region Selection** shows the wider canonical map, then saves a movable 14 km window when locked. See Region-Selection.md. Earlier fixed crops below remain preserved references.

# Authoritative regional terrain and HDRP relief

Current active dataset: **sf-peninsula-14km-1km-v1**, a physically smaller 14 × 14 km peninsula crop with 1 km districts and fixed geographic camera scale. It supersedes the initial 40 km view described below; see SF-City-Region.md for the current bounds and validation. The original 40 km dataset remains intact.

Implemented 29 November 2026. One canonical elevation grid drives the regional overview and every Bay district. The earlier hand-shaped Bay presentation geometry is archived in Documentation/Archive and no longer compiled or used. The existing River District remains an independent development scene.

## Initial geographical source

The initial dataset is NOAA NCEI DEM 417, San Francisco Bay 1/3 arc-second MHW Coastal DEM, published 2010. It contains integrated land elevation and bathymetry at approximately 10 m native resolution. Metadata: https://www.ncei.noaa.gov/metadata/geoportal/rest/metadata/item/gov.noaa.ngdc.mgg.dem:417/html

The public NOAA ImageServer export is locked to catalog raster 122, rather than allowing a mosaic of differing sources/datums. Acquisition parameters, original export, SHA-256 and response are retained in SourceAssets/RegionalTerrain/sf-bay-40km-v1. The downloaded source needs no additional user-provided files.

The true-scale 40,000 × 40,000 m square is in EPSG:32610, UTM zone 10 north. Node bounds are easting 534560–574560 and northing 4167130–4207130. Elevations are metres relative to Mean High Water; water level is 0 m MHW. The 4097 × 4097 node grid has 9.765625 m spacing. Reprojection/resampling does not add source detail. This crop covers the Golden Gate, Central Bay, Marin, peninsula, islands and tidal embayments; it does not contain the entire Bay estuary or Delta. This historical coastal DEM is the game's geographical authority for this version, not a claim of present-day surveyed accuracy.

## Stored data and orientation

Assets/StreamingAssets/Regions/sf-bay-40km-v1 contains region.json, elevation.f32 and water.u8. Heights are little-endian Float32 metres. Water is UInt8, 0 land / 1 tidal water. Both arrays have x increasing east and rows increasing north. The GeoTIFF copies are north-up, with point sample registration; readers explicitly reverse rows once. Never infer coordinates from an image's display orientation.

The manifest records projection, origin, dimensions, datum, sample spacing, bounds via origin and extent, source identity, checksums, water derivation, and 64 district windows. File checksums and lengths are validated before runtime use. The water mask is derived from below-MHW cells connected to a crop boundary, using 8-connectivity. It is an elevation-derived tidal classification, not an independently surveyed shoreline. Isolated below-datum depressions are not automatically flooded. Water-mask GeoTIFF registration matches elevation exactly.

Dataset folders are immutable versions: the producer refuses to overwrite an existing region.json. To change geography, create a new region version, review it, and migrate consumers explicitly. Consumers never run a geographical generator.

## Producer contract

Tools/RegionalTerrain/import_region.py accepts a georeferenced single-band elevation GeoTIFF, a provenance JSON, explicit projected square bounds, sample count, district grid, datum and sea level. It resamples once into the canonical grid and rejects missing elevation cells. A source datum mismatch is an error; horizontal reprojection does not silently convert vertical datums. Optional --water-mask accepts a georeferenced 0/1 water-mask raster, resampled with nearest-neighbour interpolation, with complete coverage.

For another imported region, provide a Float32 GeoTIFF in metres with a declared horizontal CRS, declared vertical datum, no missing cells over the requested extent, and preferably approximately 10 m or finer native sampling. For this 40 km configuration, use 4097 nodes per side. Provide source metadata keys datasetName, verticalDatum, citation, sourceUrl and nativeResolutionApproxMetres. An optional water mask must use 0/1 values with full geographical coverage; matching CRS/extent/resolution is preferred. Land-only datasets use --no-bathymetry; depths must never be invented from distance to shore. Datum transformations require a separate documented preparation step.

Future procedural producers call write_region_from_arrays(heights, water, metadata, output) once. They must record sourceKind=procedural, generatorRecipe, generatorSeed, physical extent, datum and coordinate convention, and emit the same canonical data contract. No procedural generator is called separately by the overview or a district. An alternate analytical producer and immutable-output protection were exercised in a temporary directory; no synthetic Bay geography was substituted. Version 1 assumes one shared water datum; lakes at independent levels require an explicit future water-level layer.

Reproduction, from the project root in a Python environment containing Tools/RegionalTerrain/requirements.txt:

```sh
python Tools/RegionalTerrain/fetch_noaa_bay.py --output /absolute/staging/directory
python Tools/RegionalTerrain/import_region.py \
  --input /absolute/staging/directory/noaa-sf-bay-mhw-40km-f32.tif \
  --source-metadata /absolute/staging/directory/source-provenance.json \
  --output /absolute/new/versioned/region-folder \
  --maps /absolute/new/derived-map-folder \
  --canonical-geotiff /absolute/new/source-folder/elevation.tif \
  --region-id sf-bay-40km-v2 \
  --vertical-datum MHW --bounds 534560 4167130 574560 4207130
```

Use a new output folder. Review source catalog identity if NOAA changes its service. No existing region or playable scene is regenerated by startup.

## District consumers

RegionalTerrainData loads and validates the authoritative arrays, exposes sampling and extraction, and creates Unity TerrainData from a selected manifest window. The 8 × 8 grid produces 64 districts, each 5,000 × 5,000 m with 513 × 513 height nodes. Adjacent windows include the same border nodes. All districts use the same vertical range, -120 to 790 m, so Unity's height encoding preserves identical borders. Runtime heights are not exaggerated. Bay district dimensions are independent of the legacy CityScale small/medium/large definitions and the existing 1,024 m River District.

Double-clicking the relief ray-picks against the shared elevation surface and enters the corresponding Bay window. BayDistrictView creates its terrain on demand in a separate runtime hierarchy, with an isolated camera/light/volume. Native HDRP WaterSurface uses its default material and a custom mesh footprint clipped from the corresponding canonical water mask. Its MeshRenderer is disabled for regular rendering; HDRP draws the footprint through its native water passes. No second terrain-generation function runs. Back destroys the district-owned runtime resources and restores the overview.

These are geographical integration districts with a neutral ground layer and inspection controls, not completed environment art. They do not yet reproduce the approved riverside ground cover, vegetation, building composition or atmosphere. Those remain in the preserved River District and can be applied later without replacing Bay elevation.

## Regional visual renderer

RegionalReliefView replaces the unlit uGUI relief with a dedicated HDRP camera and isolated layer 30. Land is sampled directly at canonical node indices. Mesh resolutions 513, 1025 and 2049 were rendered; 2049 is the default. Canonical elevation geometry remains untouched. A 0.001 uniform presentation scale puts metres into kilometre-sized render coordinates; only the overview's y scale has 3.5× visual exaggeration. Soil sides follow source edge elevations. The camera fits the whole projected slab, including its nearest corner.

Source-derived 4097² object-space normals, Gaussian-smoothed curvature, slope and color maps are baked from canonical elevation. Land colors blend physical elevation bands, slope-based exposed rock, subtle ridge/valley modulation and a low-amplitude elevation residual. No grass tiling, Perlin erosion, invented valleys or vertex displacement is used. HDRP/Lit provides physical light/shadow response. Curvature is baked into albedo; its raw Float32 derivative is retained for inspection.

Water uses the same mask and true bathymetry for restrained shallow/deep blue colors. Only bathymetric color shading is smoothed at sigma 8 samples (about 78 m) to reduce survey-track artifacts; no elevation or coast is changed. Regional water is deliberately calm cartographic HDRP/Lit geometry, without repeating wave textures. Detailed districts use native HDRP WaterSurface.

The region's directional light has 35° elevation and 70,000 lux. A neutral GradientSky provides ambient illumination, with an independent fixed EV13.35 exposure and ACES tonemapping. Lighting/volume settings do not modify the approved River District profile. The existing front-end layout and artwork are retained; obsolete nested-canvas workarounds were removed now that the map is a standard RawImage. Three separate UI materials were tested for an observed header batch dropout, without altering artwork or layout. They restore the header on a rebuild, but an intermittent header disappearance remains in the live Editor; terrain rendering and footer/back controls remain visible. This UI issue is recorded separately from the completed geographical and terrain rendering checks.

## Rendering audit and validation

Before: an unlit custom UI mesh, 224² quads, hand-designed coast and procedural presentation elevations; no regional HDRP camera, render texture or exposure. The Unity project was already Linear/HDRP. Game view had low-resolution/2× display settings.

After: native 1904 × 968 physical Game-view UI during inspection, with a 1584 × 700 HDRP render texture matching the displayed map rectangle to the nearest pixel. Render size tracks the actual transformed UI corners, including safe-area scale. HDRP TAA is enabled; camera and render-texture dynamic resolution are disabled. Render texture is ARGBHalf, depth 24, bilinear filtering, with no MSAA required for deferred TAA. Source texture maps use clamp, trilinear mip filtering, anisotropy 8, no compression and no NPOT rescaling. Color maps are sRGB; source normal/curvature/mask maps are linear. Source maps retain their 4097² dimensions.

All 64 extracted height and water windows match independently recorded SHA-256 values; all 112 shared source edges are bit-identical. All 64 windows were instantiated through actual Unity TerrainData and read back; maximum height encoding error was 0.013913 m. Canonical Float32 values and GeoTIFF values agree exactly. Protected River/Forest/Victorian/TestDistrict scenes and district terrain/material assets retain their pre-pass hashes.

| Grid | Vertices | Triangles | Physical spacing | Land height RMSE | Maximum land error |
| --- | ---: | ---: | ---: | ---: | ---: |
| 513 | 263,169 | 524,288 | 78.125 m | 3.265 m | 57.064 m |
| 1025 | 1,050,625 | 2,097,152 | 39.0625 m | 1.304 m | 56.299 m |
| 2049 | 4,198,401 | 8,388,608 | 19.53125 m | 0.455 m | 33.905 m |

Errors use exact rendered triangle interpolation against every canonical land sample. Large worst-case errors at a few narrow/cliff features remain even at 2049; normals add shading detail, not missing geometric accuracy. Coarser meshes are visual approximations of the same geography. Observed one-time mesh creation times were approximately 37 / 200 / 648 ms in the live editor. These are not GPU frame times or populated-city FPS measurements. The existing 30 FPS cap remains.

Four geographically projected land/water picking checks returned their correct districts. A double-click event entered district (2,3), created its 513² native terrain and native custom-footprint WaterSurface, and Back restored the overview. Runtime/editor compilation and actual Game-view captures were checked. A standalone player build was not produced.

## Richer regional greens

The regional land palette now uses deeper meadow/woodland greens through low and middle elevations, with muted warm rock on steep/high ridges. Only the derived land-color texture and its reproducible bake palette changed; canonical heights, water mask, normal maps, lighting and playable district terrain are unchanged. The actual HDRP Game view was inspected after import; source and protected asset checksums pass.

## Concept palette refinement

The corrected concept reference guides a warmer olive lowland palette, ochre exposed rock, stronger source-curvature valley shading, and source-gradient directional hillshade aligned to the regional sun. A subtle land-side coastal tint is derived from distance to the canonical water mask. Deep water is a richer blue with bathymetric coastal gradients. These changes affect derived land/water color maps only. Canonical elevation, water classification, normals, regional geometry, lighting settings and playable terrain remain unchanged; checksums were reverified and the actual HDRP output inspected.

Mountain color refinement: higher elevations now transition into earth brown, with brown exposed rock on steep slopes; lowland greens and water colors are retained. Only the land-color bake changed. Canonical height and water checksums remain identical.

## Regional camera controls

The accepted brown-mountain palette is retained. RegionalReliefView now supports arrows (or WASD) to pan, either Shift + Up/Down to tilt, either Shift + Left/Right (or Q/E) to rotate around the focus, held +/= and - (including numeric keypad) to zoom, and Home to reset to the accepted overview. Mouse-wheel zoom and right-drag rotation work while the pointer is over the map. Shifted arrows do not pan. Zoom, pan and tilt are bounded; keyboard editing fields suppress navigation. Pixel-size changes refit the home framing without resetting user zoom/rotation/pan. Camera motion changes neither source geography nor scene lighting/materials.

Verified live through InputSystem keyboard events: Shift + Right rotates without panning; right Shift + Up tilts without panning; + zooms; unmodified Up pans; Home restores 38-degree tilt, -35-degree heading, zoom factor 1 and zero pan. A geographically projected (2,3) district remains correctly picked after zoom, pan, tilt and rotation. Runtime compilation passes; geographical and all ten protected asset checksums remain unchanged. Unity remains in Play mode at the existing 30 FPS cap, ready for interactive use.

Steep-face refinement: rock coverage now uses the regional display slope (physical gradient with the existing 3.5× visual exaggeration), smoothly blending from green at 32° display slope to full earthy rock at 60°. The steepest faces transition to deeper umber. This affects regional land colors only; the stored physical slope map, elevations, water and playable districts are unchanged. Actual current-camera HDRP output inspected after import.
