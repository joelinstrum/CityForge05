Current workflow: **Region Selection** shows the wider canonical map, then saves a movable 14 km window when locked. See Region-Selection.md. Earlier fixed crops below remain preserved references.

Current active geography: **sf-peninsula-14km-1km-v1**, a physically smaller 14 km peninsula slab. Camera fitting was removed to retain the pre-crop geographic viewing scale. See the final section for the latest revision.

# San Francisco focused region

Current scale revision: sf-city-22km-1km-districts-v3 uses unchanged 22 km elevation/water arrays partitioned into 1 km playable squares. See the new section below. The earlier 2.75 km layout is preserved.

The initial cropped region is sf-city-22km-v1, a 22,000 × 22,000 m crop concentrating on San Francisco and its immediate bay. It retains the Golden Gate, Sausalito and the surrounding southern Marin shore, the central Bay islands, and the western Oakland waterfront. The old 40 km crop and independent River District are preserved.

UTM zone 10 north EPSG:32610 node bounds: 542060, 4172130 to 564060, 4194130. The crop comes from the existing NOAA DEM 417 MHW canonical GeoTIFF, using the established importer, and records its parent region ID, parent height checksum and original NOAA export checksum. No new geography was synthesized. The new dataset has its own immutable version folder, GeoTIFFs, aligned water mask, provenance and derived material maps.

There are 4097² canonical nodes at 5.37109375 m spacing. These are resampled from the approximately 10 m NOAA source, not a claim of new 5 m measured detail. The 2049² relief mesh spacing is 10.7421875 m. Color-map curvature smoothing remains fixed in physical metres to retain the accepted visual style across the changed sample spacing. The steep earthy browns, green gentle slopes, exposure, light and 3.5× visual vertical exaggeration are retained.

The 8 × 8 grid produces 64 districts, each 2750 × 2750 m with 513² nodes. Runtime geometry, side walls, water extents, fitting, pan bounds and district picking now derive horizontal size from region metadata. Native district centering, water footprints, arrival distance and labels likewise use each manifest window’s size. Existing region camera shortcuts are retained.

Validation: 64 height/water windows match their recorded checksums; all 112 shared edges are identical. All 64 native Unity terrains were created and read back, with maximum encoding error 0.007186 m. A projected location in district (2,3) was ray-picked and entered via a double-click event; actual native terrain width/depth was 2750 m, centered at (-1375, terrainMin, -1375), with 513² height nodes. Back restored the overview. Source wide-region files and all ten protected River/Forest/Victorian terrain, scene and material assets retain their pre-change hashes. Actual HDRP output was inspected.

Coverage checks used projected NOAA station coordinates at Sausalito, Oakland Berth 67 and San Francisco Golden Gate, plus the southern Ocean Beach vicinity. All fall inside the crop. NOAA station references:
- https://tidesandcurrents.noaa.gov/benchmarks/9414806.html
- https://tidesandcurrents.noaa.gov/stationhome.html?id=9414763
- https://tidesandcurrents.noaa.gov/stationhome.html?id=9414290

Regional material assets now reference Assets/CityForge/Art/RegionalRelief/SFCity. The wider-region derived maps remain under Art/RegionalRelief/Bay. RegionalTerrainSetup.Prepare rebuilds material assignments for the active SF crop without changing geographical data.

## One kilometre district scale and closer farthest zoom

The active subdivision now contains 22 × 22 playable districts, each 1000 × 1000 m, with 257² height nodes. This replaces the 2.75 km squares for the downtown scale trial. The user’s target is roughly 6–8 squares total across downtown’s area, not 6–8 across its width. One kilometre is a testable physical scale; an exact downtown count depends on the chosen downtown boundary, which is not stored as a geographical polygon. The visible district grid makes this assessable without implying a surveyed downtown outline.

The current framing was captured from the live camera and is now Home and the farthest zoom limit: tilt 54.8736877°, heading -35°, zoom factor .5003611, and regional pan offset (-5.32, 0, 3.37) in kilometre render coordinates. Further zoom-out is clamped there; closer zoom and panning across the full retained 22 km dataset remain available. G toggles the gold district grid. Arrow/Shift/+/− controls are retained.

The elevation.f32 and water.u8 arrays are byte-identical to sf-city-22km-v1. This is subdivision, not a geographical rebuild. Schema 2 windows carry explicit physical origins and widths; a common deterministic bilinear evaluator samples canonical elevation at the district’s physical node positions. Each lerp uses double arithmetic and is rounded to Float32, avoiding platform-dependent intermediate Float32 contraction. Water nodes use nearest canonical water classification. Adjacent squares evaluate the identical shared coordinates. The existing 3.5× visual exaggeration stays exclusive to the overview.

Tools/RegionalTerrain/partition_region.py reproduces this subdivision from any supported square region whose extent is divisible by the chosen district width, without modifying source elevation or water files. It checks source hashes, independently validates height/water borders, and refuses to overwrite output versions. Example:

```sh
python Tools/RegionalTerrain/partition_region.py \
 --input Assets/StreamingAssets/Regions/sf-city-22km-v1 \
 --output /absolute/new/versioned-region \
 --district-size 1000 --district-samples 257
```

Validation passed for all 484 height/water window checksums and 924 shared edges in both Python and Unity. A temporary full reproduction produced identical window metadata and hashes. Projected visible positions (9,13), (8,14) and (5,14) picked their correct districts. A double-click entered (9,13), producing actual 1000 × 1000 m native TerrainData with 257² nodes; Back returned to the region. Attempts to zoom farther out were clamped at the approved framing. Protected River District assets retain their hashes.

## Physical peninsula crop with the camera held fixed

The user clarified that the slab itself must contain a smaller geographic chunk, rather than merely moving the camera closer or changing district density. The active geography is sf-peninsula-14km-1km-v1, with 14,000 × 14,000 m physical bounds: EPSG:32610 easting 542060–556060, northing 4178130–4192130. This cut prioritizes northern/central SF peninsula and immediate bay, removing most Oakland and southern surroundings from the physical slab. It derives from the preserved 22 km canonical elevation, using the existing importer and source provenance. The full 22 km and 40 km datasets remain intact.

The 14 km source has 4097² resampled nodes. Measured-source detail remains approximately 10 m; the finer canonical sample interval is interpolation, not new measured geography. The same physical-metre color/curvature processing and accepted brown/green palette apply. The active partition contains 14 × 14 districts, still 1000 × 1000 m each with 257² native height nodes. This preserves the accepted district size instead of changing it again.

Regional camera auto-fitting was removed. The pre-crop camera pose was recorded and translated between old/new geographic origins. The overview camera definition now stores its focus in crop-local metres, display-height metres, pitch, heading, field of view and physical maximum/minimum distances. These are presentation metadata, not elevation modifications. Home restores this pose; cropping no longer silently refits the camera to the map’s width. The maximum viewing distance remains 16,235.546 m, minimum about 1,297.906 m, FOV 38°, pitch about 54.874°, heading -35°. Metres-to-render-unit scale remains .001, and the optional visual y exaggeration remains 3.5×.

The actual geographic camera easting and northing match the pre-crop pose to within 0.0005 m; altitude and FOV also passed the fixed-camera comparison. All 196 height/water windows and 364 shared edges validate. A projected location in square (9,7) picks and opens that exact square, with 1000 m native terrain; Back restores the cropped slab. The original 22 km canonical arrays and protected River District assets retain their hashes. The actual HDRP crop was inspected.

## Natural palette pass

The active peninsula color bake now uses quieter olive greens, less orange neutral earth-brown steep faces, warm sandstone highlights and a bluer-teal bathymetric water palette. Only the derived land/water color maps and their reproducible palette constants changed. The physical crop, camera settings, source height/water arrays, normal maps, grid size and River District assets remain unchanged. Actual HDRP output was inspected after import; source and protected asset checksums pass. The previous color maps and bake script are retained in the chat work/palette-before-natural folder for comparison.

Balanced greens refinement: the first four low/mid-elevation green stops now use the arithmetic midpoint between the richer pre-natural palette and the muted natural palette. Higher brown elevation stops, steep-rock colors, shore tint, water textures, lighting, geometry and camera remain unchanged. Only land-colour.png was rebaked and the actual HDRP output inspected.
