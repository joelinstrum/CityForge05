# Independent native soil exposure experiment

**Current status: rejected and rolled back.** Neither soil version is active. Normal district entry uses the approved grass/sand recipe and debris decals. The following implementation/tuning notes are historical reference only.

**Current artistic tuning:** the initial 6.1% version was rejected as too busy. The retained system now uses the restrained configuration below: about 1.84% native-weight coverage, 70% fewer patches, desaturated/darker soil, and an independent 55 m permission field. Earlier implementation/benchmark numbers in this document describe the initial experiment.

November 29, 2026. Implements the user-supplied CityForge_Terrain_Surface_Kit.zip after reverting the thinning-grass cross. The four approved grass layers retain the five original source textures; the two shoreline layers, debris decals, sun/sky/exposure/shadows and canonical heights/water data are unchanged. PatchyTerrainFamily is not consumed by the restored TerrainCoverProfile.

## Asset validation and imports

All eight inputs are 2048² PNGs, copied unchanged to private Art/TerrainCover/Source/SoilSurface. Albedo opposite edges match exactly. Roughness/normal edge differences are smaller than ordinary adjacent-pixel variation. The four exposure masks and edge breakup are not seamless: direct Repeat would create hard joins. Distribution sampling uses continuous mirrored source UVs plus a narrow stochastic-cell crossfade, rather than treating those maps as tileable images.

Normal vectors have mean length 0.995, positive Z everywhere and near-zero mean X/Y. Their signs correlate with albedo-derived height gradients (R vs x gradient −0.970, G vs downward image-row gradient +0.968), consistent with positive-Y/OpenGL tangent normals. Import as Normal Map, without green-channel inversion or height-to-normal conversion. Visual lighting inspection supplements the height-proxy check.

Albedo is sRGB. Normal data, roughness, exposure masks and breakup are linear. Use Repeat, mipmaps, trilinear filtering, anisotropy 8, uncompressed imports; grayscale data uses R8. The native HDRP terrain mask packs metallic R=0, AO G=1, height B=0.5 and smoothness A=1−roughness. GPU-produced packed map was verified against source roughness at every pixel with zero inversion error. Mean roughness is approximately 0.81 (smoothness 0.19); soil is nonmetallic and matte.

## Material coverage and multiscale distribution

A seventh native TerrainLayer carries soil albedo, tangent normal and packed mask at 4×4 m. No geometry, decals, custom terrain rendering shader or brown grass tint is added. Existing native HDRP TerrainLit blends all material properties from the coverage weights.

The source masks cover nominal 16×16 m. Seeded world cells choose sparse 01/02, quarter-turn rotation, random phase and modest 0.88–1.12 scale variation. Large-scale coherent noise changes occupancy and reserves quiet areas. Clustered 01/02 masks are limited to selected high-cluster cells; they are not scattered uniformly. Adjacent cells crossfade over a narrow part of the domain to avoid seams without turning every patch into a weak mixed-color wash. Exact white mask cores remain full soil; black remains grass. The 1.5 m breakup map only perturbs existing gray transition values, with zero perturbation at black and white.

Coverage reduces the original grass weights and assigns the same removed amount to soil; existing sand weights are copied unchanged. A shoreline-transition guard suppresses soil as sand becomes significant. The original six-layer recipe is cached before the experiment. Grass albedo settings, native grass/sand layer objects and original source files are not edited.

A one-time GPU bake writes 4096² native terrain control textures (about 0.49 m/texel on the 2 km district), allowing 0.5–4 m features that the former 1024² controls could not represent. The renderer still uses seven layers within HDRP's eight-layer pass. The exposure shader runs only on entry or A/B changes, not per rendered terrain pixel. Tradeoff: higher control-map GPU memory, approximately 128 MiB for two 4096² RGBA base levels, plus native mip/storage overhead and small original-control caches. No claim of zero added cost is made.

World-space anchoring uses source-projected coordinates and the existing terrain seed. Coordinates are rebased for fine precision while integer cell offsets retain the same selection/phase across chunk boundaries; edge-breakup phase is anchored separately. District borders therefore do not independently reseed or reset textures.

## A/B and workflow

The on-screen Soil On/Off button and F8 switch the independently controlled experiment. Off restores the cached original grass/sand coverage through the same native control-map path; it does not reroll terrain or debris. Defaults and mask references live in Resources/TerrainCover/SoilSurface/Profile.asset. Setup: CityForge V5 → Ground Detail → Prepare Independent Soil Surface.

SoilSurfaceSetup.cs imports assets and creates the native layer/packed mask. SoilControlBake.shader is project-authored GPU preparation code. DistrictSoilExposure.cs owns its resources, toggle and diagnostic readback. Both versioned map archives remain immutable; this is a separate visual experiment.

## Verified result

Current Manhattan ordinary-grassland coverage measures 6.11% as average native soil material weight, excluding sand-dominated samples. A native-resolution 512² control-map region contains 812 fully exposed soil pixels with zero residual grass weight. Near-white coverage is snapped to exact white before UNorm storage to avoid quantization leaving a trace grass weight in full-soil centers. The low-resolution overview diagnostic averages tiny patches, so its count of fully white *overview* pixels is not a count of native patch centers.

A/B tests compare all 262,144 overview samples: zero changed sand-channel pixels, zero soil-channel pixels when Off. All 263,169 terrain height samples match a fresh canonical-source TerrainData exactly. A GPU boundary test checked 1,560 adjacent edge samples, including a coordinate-rebase boundary: max difference one control byte in X and zero in Y. Explicit texture LOD from the world-space texel footprint prevents derivative-dependent mip changes at stochastic ownership boundaries.

Short matched editor pan test (120 measured frames after 30 settling frames per case, same 20 m path, all measured frames using movement rendering): original six-layer/1024-control terrain 59.5 FPS; independent seven-layer/4096-control soil 58.1 FPS. These are editor frame rates, not standalone or GPU-isolated timing guarantees. Both scenes retained the native movement resolution/LOD behavior.

All eight source kit PNGs, all 16 approved grass/sand dependency assets, all six latest user-supplied debris PNGs, and both saved map template archives passed file-integrity checks. No generated leaf variants or reverted thinning-grass textures are active.

Fresh district re-entry reproduced the 6.11% coverage without manual runtime setup. The native-resolution final sample has 812 full-soil pixels and zero residual-grass cases. Both A/B screenshots were captured at the same settled close camera view, and the actual on-screen button event restored the enabled state. Unity is left running with soil On at zoom 6.


## Restrained artistic revision — current

The user requested an approximately 70% reduction in exposed soil, lower saturation/brightness, fewer patches, a separate 30–80 m permission field, substantial undisturbed grass, and more shape/size variation without growing average patches. Existing input/material assets and implementation are retained.

Native control-map comparison across the same Manhattan district:

| Metric | Initial busy version | Restrained version |
| --- | ---: | ---: |
| Average soil weight across ordinary grassland | 6.0742% | 1.8446% |
| Exposed connected patches at weight ≥0.5 | 61,466 | 18,404 |
| Mean connected exposed patch area | 2.079 m² | 1.777 m² |
| Median exposed patch area | 0.954 m² | 0.716 m² |
| 95th-percentile patch area | 7.156 m² | 5.963 m² |
| Completely undisturbed eligible ~31 m grass blocks | 414 / 2672 | 820 / 2672 |

Coverage fell 69.6%, patch count fell 70.1%, and average connected patch area fell 14.5%. Component statistics use native 4096² control pixels and eight-way connectivity; they describe visible material islands, not the number of stochastic source stamps. Completely undisturbed ~31 m blocks increased from 15.5% to 30.7% of eligible grass blocks. Fine boundary transitions remain native material blends; white cores still replace grass fully.

Configurable fields on SoilSurfaceProfile (Resources/TerrainCover/SoilSurface/Profile.asset):

| Field | Active value | Purpose |
| --- | ---: | --- |
| soilSaturation | 0.70 | Soil-only saturation multiplier |
| soilBrightness | 0.90 | Soil-only perceptual brightness multiplier |
| patchFrequency | 0.60 | Local stamp-frequency multiplier; does not enlarge patches |
| distributionMetres | 55 | Independent world-space permission field; Inspector range 30–80 m |
| distributionThreshold | 0.42 | Controls how much terrain permits soil |
| distributionFeather | 0.18 | Smooth permission-field transition |
| distributionRotationDegrees | 37 | Avoids axis-aligned cluster-field presentation |
| patchScaleMin / patchScaleMax | 0.60 / 1.25 | Wider, smaller-mean size variation (previously 0.88–1.12) |
| shapeVariation | 0.22 | Area-preserving aspect variation |

Mask rotation is now continuous. Aspect stretch has determinant one and does not increase area. The scale distribution's expected squared scale is smaller than the original; larger average patches do not compensate for reduced frequency. The new permission field is separately seeded, world-anchored, and has exact zero regions. Its lattice/phase uses double-precision CPU anchoring and local GPU coordinates for continuity at arbitrary configured 30–80 m scales. The original broad occupancy field remains, so quiet grass occurs at multiple scales. Clustered source masks are not made more frequent or larger.

A runtime-owned soil albedo is prepared from the unchanged original, using exact sRGB transfer functions, a 0.70 perceptual saturation mix and 0.90 brightness. Readback measured 30.04% normalized-chroma reduction and 10.01% perceptual-brightness reduction (sub-byte mean color error). Grass albedos are not touched. Soil normal, roughness/smoothness, geometry, debris and lighting are unchanged. The cached tuned 2048² RGBA color texture adds approximately 21 MiB including mipmaps; the terrain shader stays seven-layer native HDRP and the distribution work remains bake-only.

Adjust the profile in the Inspector, then use CityForge V5 → Ground Detail → Apply Soil Tuning To Open District, or the runtime component's Reapply context menu. F8 and the existing Soil button still toggle A/B with untouched grass/sand. Full district re-entry reproduced the restrained settings.

Validation: 4,680 GPU shared-edge comparisons across 30, 55 and 80 m field scales had zero byte difference. A/B comparisons changed zero sand-channel pixels and left zero soil pixels when Off. All terrain height samples matched canonical geometry. Original grass/sand assets, all eight kit images and all six user-edited debris PNGs passed unchanged-file checks. Before/after screenshots use the same saved focus, yaw, pitch and zoom 6.

## Rejected and rolled back

The user rejected both soil exposure versions and requested rollback. Removed DistrictSoilExposure.Attach from normal BayDistrictView entry. Normal districts again use the original six grass/sand layers and 1024² controls, without the soil component, tuned soil albedo or A/B UI. Approved debris decals, lighting, geometry and surroundings remain. The thinning-grass cross also remains disconnected. Soil sources, utilities and validation artifacts are retained privately and inactive; do not re-enable either soil version without a new user request.
