# Lower Manhattan map template v1

Created November 29, 2026 as the next pre-created map after the accepted SF template. This is an unbuilt terrain starting map, ready for visual review, not a reconstruction of the existing city. No skyline, roads, lots or district-wide forest are added.

## Geography and provenance

The playable selection is 14×14 km, 7×7 districts of 2 km, centered approximately at 74.01° W, 40.71° N. Its 40 km parent context is EPSG:32618, southwest node (563630, 4487040) m, with 4097×4097 samples at 9.765625 m. The selection starts at source-local (13000,13000) m. Default detailed district is zero-based (3,3), displayed 4,4, near the Financial District.

Source: NOAA NCEI CUDEM New York Harbor 1/9 arc-second topobathymetry. The ImageServer export locks catalog rasters 1614, 1615, 1619, 1620, 1621, 1628, 1629 and 1630, all NAVD88; source catalog tile versions are 2015v1 and 2018v2. No coarse ETOPO fallback or mixed vertical datum is allowed. Original export, catalog records, request and SHA256 are preserved in private SourceAssets/RegionalTerrain/nyc-lower-manhattan-40km-v1. Approximate native resolution is 3 m; the canonical 40 km grid resamples to 9.77 m and does not retain every 3 m source feature. Source metadata and current source surveys may differ; this is not a contemporary survey.

- NOAA product: https://www.ncei.noaa.gov/products/coastal-elevation-models
- Locked export service: https://gis.ngdc.noaa.gov/arcgis/rest/services/DEM_mosaics/DEM_all/ImageServer
- Battery tidal datum API: https://api.tidesandcurrents.noaa.gov/mdapi/prod/webapi/stations/8518750/datums.json?units=metric

Raw elevations remain in NAVD88. Uniform game water is +0.597 m NAVD88, derived from Battery station 8518750 MHW 2.445 m minus NAVD88 1.848 m, both relative to station datum, epoch 1983–2001. This is a documented single-station harbor reference, not a spatial vertical-datum conversion, a present tide, or a flood model. The mask is the 8-connected below-reference elevation region attached to the source boundary; enclosed below-datum land is not automatically flooded. No depths are invented.

Canonical data lives in private Assets/StreamingAssets/Regions/nyc-lower-manhattan-40km-v1. Both float32 elevations and uint8 water mask are south-to-north, east increasing. Checksums validate files before runtime loading.

## Unity preview and template isolation

Editor menus under CityForge V5 → Map Previews prepare the separate NY cartographic materials, open its regional overview or detailed district in Play mode, and return to saved SF. The player-facing New Region chooser remains deferred. The preview uses a separate selection file under persistent MapPreviews/nyc-lower-manhattan-40km-v1.json. The accepted SF TestRegionSelection.json and PrivateMapTemplates/san-francisco-bay-v1 archive are not overwritten.

Detailed terrain, native HDRP water, low-detail surrounding geography, noon presentation, and temporary movement LOD use the shared district renderer. Native water's transform now honors a nonzero source water level; SF remains at zero. The SF-only forest planting is explicitly restricted to its source ID and does not populate Manhattan. Preview region materials are map-specific, so NY geometry does not receive SF map textures. Exiting Play mode resets the temporary source context to the normal SF default.

The private versioned template archive includes canonical geography, selection, provenance/tide records, preview, visual/source reference snapshots and integrity manifests. Private shared art is referenced by hashes and is required to reproduce the Unity presentation; the archive is not an executable or full private-art bundle. Future player regions should be independent copies, preserving template identity/version and original geography.

## Verification

The source export has full coverage, finite heights −43.20 to 202.43 m NAVD88, and integrated bathymetry. Six coordinate checks classify World Trade Center, NYSE, Governors Island and Liberty Island as land, and Hudson/East River samples as water. The live detailed district was rendered with native water at +0.597 m NAVD88. Additional runtime and archive verification is recorded with the deliverables.
