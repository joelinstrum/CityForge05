# San Francisco Bay–Inspired Region Slab

November 29, 2026. First stylized cartographic pass based on Joel's supplied region image, focusing on the slab rather than UI redesign.

## Visual direction

The region now has a Pacific-facing coast, peninsula, Golden Gate-like entrance, connected central/south bay, northern San Pablo/Suisun-like waters, a strait, branching delta channels, and three small island forms. Coastal hills flank the water, with broad lowlands and shallow shoreline transitions. Open-ocean ripple bands differ from the quieter bay water. Two visible cut faces show a pale earth section and a thin geological band.

The principal geographic relationships were checked against USGS's San Francisco Bay estuary/sub-basin references:

- https://www.usgs.gov/media/images/san-francisco-bay-sub-basins
- https://www.usgs.gov/centers/california-water-science-center/science/sampling-locations-water-quality-san-francisco-bay

Coastlines are hand-shaped approximate polygons and channels. Terrain uses procedural coastal ridges and hills, then a small flow-accumulation carve for drainage-valley detail. The geographic layout is inspired by the Bay, not an exact surveyed coastline, DEM, or bathymetric import. The little islands and narrow channels are exaggerated for legibility. This does not claim pixel-for-pixel matching of the concept illustration.

## Scope boundaries

Only the region presentation and its slab framing changed. Existing interface artwork, menu vocabulary, and controls were retained; the map is larger within the existing screen. Existing controls are isolated from the detailed mesh's UI batch so they continue to render and receive input. District-grid lines are omitted on this cartographic pass to concentrate on the landscape; district-selection data is not newly implemented.

The concept image's text about 16 districts, 25 miles/40 km, and Large regions was deliberately not adopted as a new scale requirement. The approximate longitude/latitude layout is for shaping the illustration, not a commitment to physical region extents or gameplay coordinates. CityScale and the 1,024 m Small detailed district remain unchanged.

Double-clicking the map still opens the same existing HDRP River District. The new overview geography is not yet connected to that district's canonical heights/water. The house, London planes, native Forest selection, terrain, lighting, and Unity WaterSurface in the detailed scene remain unchanged. Overview water is lightweight cartographic geometry/color; it is not presented as a new HDRP coastal-water simulation.

## Implementation

- Runtime/BayRegionGeography.cs: approximate shoreline polygons, channels, islands, relief, shore/depth coloring, ocean/bay finish.
- Runtime/RegionReliefGraphic.cs: shared-vertex projected relief, flow-based valley detail, front-to-back ordering, and slab faces.
- Runtime/FrontEnd.cs: map framing and isolated map/control canvas batches; same region-to-district entry behavior.

The 224 × 224 surface grid produces 54,209 vertices and 102,144 triangles including visible earth faces. The shared-vertex mesh remains below uGUI's vertex limit. Heights and drainage are cached per view instance. The 30 FPS cap remains; no new performance benchmark is claimed.

## Verification

Runtime compilation passed. Land/water probes matched Pacific, Golden Gate, Central Bay, South Bay, San Pablo, Carquinez, Suisun, delta branches, peninsula land, East Bay land, and the Angel Island form. The rendered slab was inspected for coast visibility, hill relief, water finish, and cut faces.

A pointer raycast reached the map graphic and a dispatched double-click entered TestDistrict. Runtime inspection there confirmed 2,596 trees/saplings, three London planes, nine native Forest tree/sapling specimens, and a native river with no custom material replacement. Back returned to the region. The final view was reopened from a fresh Play session.

Screenshot: CityForge-V5-San-Francisco-Bay-Slab.png in chat outputs. The next region task can refine this geography/relief and later establish real district boundaries and canonical terrain correspondence; those systems are not implied by this presentation pass.
