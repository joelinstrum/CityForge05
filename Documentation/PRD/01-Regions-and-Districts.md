# PRD — Regions and Districts

Draft 0.1 · Proposed V5 scope · Depends on Product Foundation

## Problem and outcome

Players need a coherent geographic home for their cities, and a detailed district where terrain, water, infrastructure, and lots feel like one place. V4 already contains much of this interaction design. V5 must preserve its useful data and editing rules while proving that detailed HDRP environments remain practical beyond a single scene.

Success means a player can create or open a region, enter a district, place an authored lot, save, return to the overview, and reopen the same district with its edits intact.

## Main journeys

1. Regions → New Region → choose a validated template and name → inspect preview → Create → overview → select district → Enter.
2. Regions → Open → inspect overview → enter district → edit nature or city → Save → return to overview.
3. Later: preview a connected group of original district cells → apply combination → enter the combined district without filling excluded cells.

## P0 requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| RD-01 | Provide New, Open, and recent-region access with clear save identity. | Duplicate names remain distinguishable; missing/corrupt files produce a recoverable message. |
| RD-02 | Start with a curated river-region template and one bounded detailed district. | A new region owns its saved data; editing it does not change the template or approved visual fixture. |
| RD-03 | Offer a lightweight region overview showing geography and selectable district boundaries. | Overview and detailed terrain agree on shoreline, orientation, and district identity. |
| RD-04 | Load districts through a blocking, truthful progress state. | Repeated entry cannot create duplicate districts; tools unlock only after visible terrain, water, lots, materials, and required resources are ready. No fabricated ETA. |
| RD-05 | Provide a district camera, selection, Save, Back, and distinct Nature/City tool groups. | Keyboard movement respects text focus; Back handles unsaved edits; camera state survives an overview round trip. |
| RD-06 | Place, move, rotate, inspect, and remove saved lots. | Preview explains blocked placement; commit preserves footprint/entrance orientation; moving retains instance identity. |
| RD-07 | Support level-pad and follow-slope placement rules explicitly. | Terrain effects are previewed and bounded; cancellation leaves both terrain and other lots unchanged. |
| RD-08 | Persist canonical terrain, water definitions, lot instances, and authored changes. | Save/reopen restores the same edited district; a failed write leaves a usable prior save/backup. |
| RD-09 | Keep native HDRP water compatible with saved geography. | The curated river retains its shape, shallows, and visual quality after load and terrain edits. |
| RD-10 | Scope updates to affected content. | Moving one lot or editing a small terrain area does not rebuild every lot or reroll surrounding vegetation. |

P0 placement includes a stable instance ID, source lot ID/version or snapshot, local object identities, world transform, explicit instance scale, appearance overrides, and frontage/terrain requirements. The exact snapshot/version policy is a decision in the shared log.

## P1 requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| RD-11 | Restore seeded region generation with name, era, environment, topography, water, resources, and per-cell woodland choices. | Identical supported recipe/version/seed produces identical canonical geography; reopening uses saved geography rather than a newer generator. |
| RD-12 | Restore validated terrain import with preview, quarter-turn rotation, and relief options. | Import failure is non-destructive; a committed save embeds required source data and opens after the original import file is removed. |
| RD-13 | Combine two to four edge-connected original cells. | Reject disconnected/diagonal/wrapped/overlapping selections; original IDs remain stable; an L-shaped excluded cell remains absent from terrain, collision, roads, water, and vegetation. |
| RD-14 | Add terrain raising, lowering, leveling, smoothing, and explicit large-area flattening. | Preview/undo bounds are clear; authored grades persist; neighboring lot behavior follows documented placement rules. |
| RD-15 | Add pond/lake/marsh outlines and stream/canal paths. | Open and closed shapes use appropriate finish gestures; cancel removes only the active draft; extending a channel preserves its identity. |
| RD-16 | Add persistent forest additions and removal masks. | Cleared areas stay cleared after load; later explicit additions/removals apply in order; combining districts does not reshuffle trees. |
| RD-17 | Add roads, paths, bridges, and zoning using compatible lot definitions. | Infrastructure keeps stable IDs; bridge crossings do not create accidental ground junctions; zone eligibility respects era, use, dimensions, and frontage. |
| RD-18 | Restore town naming/capital selection and resource/suitability overlays. | Town markers use valid geography; surveys remain distinct from presentation and eligibility; discovered information does not silently change placement permission. |
| RD-19 | Restore day/night and seasonal presentation across the district. | Building interiors, fixtures, vegetation, and water are reviewed together under calibrated HDRP settings. |

Arbitrary graded channels need a water-geometry/rendering feasibility test before their P1 implementation is scheduled. One successful flat-river WaterSurface does not establish support for every river grade or district union.

## Simulation expansion — later decision

V4 distinguishes Player and Developer modes. Player growth can depend on arrivals and compatible parcels; authoring can bypass those restrictions. Preserve this distinction if restored. Population is persistent aggregate state, while visible residents are a bounded representation. Pausing future immigration must not rewind existing arrivals or replay a backlog on resume.

Road traffic, wildlife, vessels, construction, and interior actors need separate bounded budgets. Existing V4 immigration and founding systems are references, not a commitment to copy their specific population tuning. Utilities and most government/economic screens were unavailable; do not ship their labels as apparently working tools.

## Data and failure rules

Region data owns canonical heights, water, original cell IDs, combinations, town records, surveys, infrastructure, vegetation edits, zoning, and placed lots. Derived relief, meshes, thumbnails, and caches can be rebuilt. Region overview relief may exaggerate presentation without altering saved heights.

Use a versioned V5 schema with atomic save replacement and recovery backups. On district entry failure, return to a usable overview; on region failure, return to region selection. Do not overwrite a failed-to-load region. Cancellation must be implemented at explicit safe boundaries; universal immediate cancellation is not assumed.

## Verification and success measures

- A new river region completes the full create → enter → place → save → overview → reopen journey with no lost edits or duplicated instances.
- Cancellation and save/load failure fixtures preserve the last committed state.
- A representative moving-camera district benchmark establishes acceptable load time, memory, and frame-time budgets before increasing district size.
- P1 fixtures cover imported geography, an L-shaped district union, shoreline edits, a bridge crossing, forest clearing, and incompatible zoning.

V4 used 512/1024/2048 m district options and commonly an 8 × 8 region grid. Those are reference dimensions. V5 defaults remain pending the scale benchmark.

## November 29 map-template decision

The accepted San Francisco Bay selection is preserved as the first versioned pre-created map archive: 14×14 km, 7×7 districts of 2 km, plus the authoritative surrounding geography. See Map-Templates.md. The user deferred the New Region chooser; no chooser or runtime template loader is implemented by this save. Future New Region creation should offer available pre-created maps and create an independent player-region save. Lower Manhattan is a candidate next map and has not been prepared yet. This updates the initial river-only template assumption without removing the protected river visual fixture.
