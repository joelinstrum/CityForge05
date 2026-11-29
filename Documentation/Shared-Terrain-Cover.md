# Shared terrain cover — first grass recipe

The bare Bay districts now use a reusable TerrainCoverProfile with native HDRP Terrain/Lit. The approved River District development scenes, source elevation/water data, smoothed datum-contour coastline and camera lighting are unchanged. No grass meshes, detail instances or trees are added.

## Sources and preparation

The current five grass sources come from Downloads/textures-darker and are privately copied into Assets/CityForge/Art/TerrainCover/Source/GrassDarker. The earlier Downloads/textures set remains in Source/Grass. Three grayscale masks from Downloads/texture-masks remain in Source/Masks. Originals are retained. All supplied files are 1254 square, rather than 2048; the derived assets are resampled to 2048, which does not add source detail.

CityForge V5 > Prepare Shared Terrain Cover creates three reusable 2048-square grayscale masks, four albedo textures, four terrain layers and Resources/TerrainCover/GroundCover.asset. The offline GPU bake applies periodic four-way crossfading to hide source wrap seams, preserves the original supplied texture colors and restores local turf contrast with a 1.55 factor around each source's linear mean. This supersedes the first pass's palette normalization and one-mip softening. Generated Natural grass mean RGB now measures approximately 90.0 / 112.3 / 31.8, close to the supplied source's 89.7 / 111.3 / 31.3.

Warm and muted grass (G04/G05) are preblended with the third supplied mask into one reusable surface. G01, G02 and G03 occupy the other three slots. This uses all five sources while staying within one native four-layer terrain pass. The fifth variety is a baked local sub-blend, not an independently painted fifth channel. Future cover recipes can reuse the same masks and profile infrastructure for soil, gravel, forest floor or snow; their biome-specific weight rules still need to be authored.

## World coordinates and persistence

All grass textures cover 8×8 metres. Runtime-owned TerrainLayer clones anchor their tile offsets to the district's georeferenced origin modulo eight metres. Both current 2km and potential 1km tiles contain whole texture periods.

Alphamaps are generated once per district at 1024×1024 resolution. The recipe samples three repeatable masks at 640m, 210m and 74m scales and a seeded broad Perlin field. Sampling uses regional georeferenced coordinates, never isolated chunk-local random restarts. Different districts therefore receive different but persistent patterns, while borders stay continuous. The shared seed is 18473 and is stored in the profile; no time-dependent random state is used.

Weights respond to elevation, slope and a moisture proxy derived from low elevation, curvature/valleys and broad mask variation. This is a topographic artistic proxy, not simulated hydrology or imported moisture measurements. Four nonnegative smooth weights are normalized before upload. The shader only reads the cached control map; procedural noise and mask sampling are not repeated per rendered pixel.

## HDRP and distance behavior

The distribution masks are imported as linear R8 data, with repeat wrapping and mipmaps. They are NOT assigned to TerrainLayer.maskMapTexture. HDRP material masks (metallic / AO / terrain height / smoothness) remain a separate concept; no unsupported PBR data is fabricated from grayscale distribution masks.

Albedos are sRGB; textures use trilinear filtering, mipmaps and anisotropy 8. Metallic is zero, smoothness .08. Fine material texture fades through Unity's native terrain basemap system beyond 240m, using a 2048-square cached composite, so far views retain broad cover distribution while avoiding fine texture shimmer. Closer views sample the four material surfaces normally. Existing coarse terrain/water policies and one-third moving render resolution are retained.

The profile albedo scale is now 1 (original palette reflectance). District daylight exposure is EV13.5 rather than EV12.2, preventing the sun/ambient illumination from pushing grass toward pale, low-saturation highlights. This replaces the first-pass .35 material-darkening workaround. Sun intensity, source-palette textures, masks and approved River District scenes are unchanged. Runtime-owned layers are destroyed with the district.

## Verification

- Runtime code and native HDRP shader bake compile/import successfully.
- All three distribution masks are 2048×2048 with 12 mip levels and linear R8 import.
- Mean opposing mask-edge differences are .0023–.0068 on a 0–1 scale, consistent with smooth periodic masks plus fine grain.
- Sampled weight sums differ from one by at most 1.2e-7; all weights are finite and nonnegative.
- Actual neighboring district alphamap border weights match exactly (maximum error zero), with matching material texture phase.
- Four live terrain layers, no material mask-map confusion, 1024 control resolution and 240m basemap distance verified.
- Ground inspected at Zoom 3 and Zoom 6. No vegetation geometry is introduced.

Standalone release pan check at 3318×1728, 240 sampled frames each:
- Zoom 3: 58.7 FPS average, 17.47 ms p95; moving target 1106×576, restored target 3318×1728.
- Zoom 6: 59.5 FPS average, 17.42 ms p95; moving target 1106×576, restored target 3318×1728.
These short samples remain close to the 60 FPS navigation target; they are not sustained or populated-city benchmarks.

## Source-green and gritty distant cover correction

The user supplied a direct texture-versus-game comparison showing the first pass was too smooth and pea-green. Lighting was only part of the issue: palette recoloring raised the natural texture's blue channel from about 31 to 61, and the softening/low-resolution distant composite removed much of its grit. Original source colors are now preserved in the bake; four-way seamless blending remains, but local texture contrast is restored and the one-mip blur bias removed.

A seeded 4.5m/13m turf-patch field now modulates the four normalized cover weights. These metre-scale material changes survive overview filtering while actual blade-scale texture remains at 8m physical tiling. Warm/muted grass is less dominant on flat terrain and remains available on steep/drier ground. Weights are baked once on entry at 1024², and the 2048² distant basemap retains this variation. No per-pixel procedural noise or additional material sampler was introduced; the native four-layer path, mipmapping, 240m detail fade and one-third movement image remain.

Inspected the user's restored Zoom 2 view: visibly richer source-green color and fine ground breakup rather than the previous smooth olive field. Neighboring district blend-edge weights still match exactly after increasing control resolution. District creation measured about 1.14 seconds in this editor sample, reflecting the denser one-time control-map bake. No terrain heights, coastline geometry, vegetation or exposure were changed in this correction. The earlier standalone pan measurements predate this grit pass; no new FPS claim is made.

## Richer forest-green source set

The five numbered textures in Downloads/textures-darker now replace the earlier yellow/olive set in the bake recipe. Their original colors are preserved, using the same gritty contrast restoration, four-layer structure (fourth/fifth inputs preblended), shared masks, seed, 8m scale, world anchoring, native filtering and movement-resolution policy. Lighting/exposure are unchanged (EV13.5, original albedo reflectance). The earlier source files remain available for comparison.

Example source means: original natural texture RGB ~89.7 / 111.3 / 31.3, darker natural texture ~51.5 / 83.9 / 27.9. The lower red relative to green reduces yellow while retaining organic mottling. This is a source-image swap, not a new shader or added vegetation.

## Material-only temperate daylight tuning

The darker/cooler source set is preserved. New stored profile controls are Brightness 1.18 (range .5–1.5), Saturation 1.00 (0–1.5), Macro Contrast 1.15 (.5–2) and Detail Strength .18 (0–1). Use CityForge V5 > Ground Material Controls, then the Inspector's Rebake and apply ground material button. Texture-dependent controls are authoring/bake parameters, not live uniforms on the native HDRP terrain shader; Apply updates the baked albedos, regenerates the active district's blend control map and refreshes its basemap. No runtime procedural texture-sampling cost is added.

Brightness scales perceptual/sRGB albedo after a saturation adjustment; saturation 1 retains source proportions. Measured mean encoded-luma increases for the four baked layers were 18.04%, 17.92%, 18.23% and 18.12%. These are albedo measurements, not a promise of an identical display-brightness percentage under HDRP tone mapping. Macro Contrast increases the broad masks' deviations around .5 by 15%, with smooth normalized blending retained. Detail Strength adds a restrained medium-frequency luminance component sampled from the source's coarse mip during the offline bake; no individual grass geometry or extra per-pixel sampling is introduced. The fourth/fifth source sub-blend remains smooth.

Verified the preview's EV13.5 exposure and 70,000 lux sunlight are unchanged. BayDistrictView and RegionalTerrainData source files retain their pre-test hashes. Applying the material controls preserves the current TerrainData height hash and the native water mesh instance. Blending weights remain nonnegative and normalized. Water, source elevation, terrain geometry, lighting and global exposure were excluded from this pass; the attached note's lighting/shore/water suggestions were not applied.

### Sandy coast pass — 2026-11-29

The Bay district material now uses four grass layers plus dry and damp sand layers, with HDRP TerrainLit's native eight-layer variant enabled on the Bay-only DistrictTerrain material. The five accepted grass sources and brightness/saturation/detail controls remain unchanged. Four supplied sand sources are privately retained in Art/TerrainCover/Source/Sand; the editor bake blends the three dry sources into one dry layer and uses the wet shoreline source for the damp layer. Textures are seamless-baked, mipmapped, world-aligned at 8 metres, and use the existing native terrain basemap and movement-resolution controls.

A cached signed shoreline proximity field is derived from the authoritative water mask with a 256 m halo around the selected region. Its eight-neighbour chamfer distances are approximate material-distribution data, not new geographical authority. Sand fades smoothly inland with irregular distribution-mask breakup; elevation and slope limit beach coverage, making steep banks narrower. Damp sand blends nearest the water. Defaults: beach width 42 m, upper elevation 7 m, damp band 7 m, edge breakup 7 m. These settings are exposed on GroundCover and apply through “Rebake and apply ground material.” This is a natural beach presentation, not surveyed sediment or engineered waterfront classification.

All six weights are normalized, and distribution uses shared regional coordinates so district boundaries match. A regional sample sweep found maximum weight-sum error 1.2e-7, no negative weights, and intermediate grass/sand blends. Source elevations, water mask, terrain geometry, native WaterSurface settings, exposure, and lighting are untouched. Protected original test scenes/assets passed hash verification.

Standalone validation after sand: successful release build, zero build errors; 240-frame panning samples at zoom 3 averaged 17.03 ms (58.7 FPS), zoom 6 averaged 16.76 ms (59.7 FPS), using 1106×576 movement rendering and 3318×1728 idle rendering. Shared district-edge weight samples matched exactly (maximum difference 0).

### Larger grass patches and reduced repetition — November 29

Replaced the 4.5/13 m turf-weight oscillation with seeded, warped nearest-cell distribution at a nominal 40 m pitch (roughly 8–12 four-metre tiles). Each patch has a dominant grass variety; nearest and next-nearest areas blend over a configurable 6 m distance, modulated by the existing terrain/moisture recipe. Distribution stays in shared world coordinates, remains deterministic, and retains normalized six-layer shoreline weights. `patchMetres` and `patchBlendMetres` are exposed on the profile.

Grass albedos are now baked as 40 m repeating atlases containing ten nominal 4 m source tiles per side. Offline source phase and quarter-turn randomization, with smooth compact-kernel overlap, break up the previous synchronized small-tile repeats. There is no additional runtime shader sampling. Four grass layers still represent all five sources (fourth/fifth preblend); sand remains at its previous 8 m scale. Accepted brightness, saturation, macro contrast, and detail-strength values are retained. No new modeled grass is added.

Validation: rendered grove/grass inspected, district entry about 2.07 s in Editor. Regional sample weight-sum error at most 1.2e-7, no negative weights, and shared district edge differences exactly zero. This pass does not claim a new FPS benchmark.

Bay district sky is now a dedicated deeper blue HDRP GradientSky rather than the neutral cartographic gray inherited from the regional overview. It retains the existing 15,000 lux sky budget, 70,000 lux sun, and EV13.5; regional overview sky and original river scenes remain unchanged. Native water settings are unchanged, though water naturally reflects the new sky color.

### Subtler grass and pale horizon refinement

The large-patch structure is retained, but the five grass source mean RGB values are pulled 70% toward their shared mean during offline baking (`colorVariation = .3`). Their individual surface detail and original sources remain intact. Patch weighting is less exclusive (.45 + 1.6 × area, replacing .08 + 5 × area), with an 18 m blending distance instead of 6 m. This removes the camouflage-like high-contrast patchwork while preserving gradual green variation. This pass reduces color contrast at all distances; it does not add a separate distance-dependent material shader. Overview and close views were inspected.

The district GradientSky now uses a pale, less saturated horizon (the HDRP middle color), deep blue zenith, and gradient diffusion 6 so the fade is visible even at the low camera pitch. Sun, exposure, sky intensity budget, terrain, sand, and water settings are retained. No new performance claim is made; native runtime texture sample count is unchanged.

Grass is approved as of this refinement; preserve the current textures, colors, distribution, and blend settings. Subsequent sky-only adjustment broadens GradientSky diffusion from 6 to 3.5 for a more gradual horizon fade. Grass assets were not rebaked or modified for that sky adjustment.

### Approved river physical sky adopted for Bay districts

Supersedes the manual GradientSky refinements above. `Resources/RegionalRelief/DistrictSky.asset` contains a project-local copy of the exact PhysicallyBasedSky component from ForestRiver/ForestDaylight.asset, including its serialized atmosphere parameters and native sky intensity mode. BayDistrictView clones this preset into its district-owned volume and selects native PhysicallyBasedSky with dynamic ambient lighting. The original profile and river scenes are untouched. This copies only the sky, not the river's fog, exposure, bloom, or other volume components.

Bay sun intensity/rotation and fixed EV13.5 remain unchanged. Approved grass textures, material parameters and distribution are untouched. Native water settings also remain; ambient shading and reflections naturally respond to the physical atmosphere. Overview and close grove views were visually inspected. No sky lux normalization override is used. No new FPS claim is made.
