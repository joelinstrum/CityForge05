# Low-detail Bay district surroundings

November 29, 2026. User-requested trial replacing the empty brown district surroundings with distant geographical context.

`DistrictSurroundings` builds decorative tiles around the open district from `RegionalTerrainData.SelectionSource`, using the selected region's source offsets. Heights, datum, coastline and orientation come from the same authoritative NOAA dataset as the detailed district. No geography or selection save is regenerated. The selected district is excluded from these tiles; its terrain and vegetation remain intact.

Eight immediately adjacent tiles use 65×65 vertices; farther tiles use 17×17 vertices. The square context extends up to six district widths in each direction, bounded by the source dataset. Current district 5,4 creates 151,552 terrain/skirt triangles. Fine boundary skirts seal the detailed terrain against coarse samples. A 1024² runtime albedo atlas uses averaged approved grass/sand textures and a coarse shoreline proxy. Native HDRP Lit shading shares the existing sun/sky. Material alpha fades terrain between 2.5 and 11 km beyond the district and near the source dataset edge, without enabling global fog or changing the approved close-view lighting. Distant land intentionally omits individual vegetation and buildings.

The existing native HDRP WaterSurface's geometry continues over the context using coarse source-mask/datum clipping. It remains one water surface with the same material, simulation, reflections and zoom quality rules, removing the rectangular color seam from a first flat-water preview. No second water simulation or distant shadow casters are added. Context land is sampled at its real elevation, including bathymetry, beneath native water.

Context renderers use the district layer, with shadows, light probes and reflection probes disabled. There are no colliders or navigation targets. Runtime meshes/material/atlas are owned and released with the district. Existing temporary movement resolution, camera-local tree LOD reduction, coarser movement terrain, noon lighting and 0.6 shadow dimmer remain in place.

Unity compiled the change, and the restored same-view preview was inspected for coastline continuation and the water boundary. This is a visual trial, not a populated-world or standalone performance guarantee. Original protected scenes/assets retain their prior hashes.

Short matched editor pan check at zoom 3: district-only 39.0 FPS, context enabled 38.4 FPS (120 measured frames each after 30 settling frames, same 20 m focus path). This is an editor-only sanity comparison, not a standalone benchmark. All 110 measured frames of a separate navigation-state check used movement resolution, and normal detail returned afterward. Runtime inspection confirmed zero context colliders, zero context shadow casters, one native water surface, and 151,552 scenery triangles.
