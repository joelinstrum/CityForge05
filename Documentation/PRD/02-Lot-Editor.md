# PRD — Lot Editor

Draft 0.1 · Proposed V5 scope · Depends on Product Foundation

## Problem and outcome

Players need to turn individual buildings and props into reusable, correctly sized lots without losing the quality seen in the river scene. The editor must make dimensions, frontage, entrances, and placement behavior understandable, and keep building customization separate from shared source assets.

Success means a player can build a lot around the approved Painted Lady, save it to a personal library, place multiple copies in a district, and customize one copy without changing the others.

## Main journeys

1. Lot Editor → New → set dimensions/classification → browse Buildings → place a building → add details → Save.
2. Lot Editor → Open → change contents or appearance → preview → Save a new revision.
3. District → select placed lot → Customize → apply permitted changes → save district.

## P0 requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| LE-01 | Provide an independent 3D authoring workspace with library access, viewport, tools, and inspector. | Orbit, pan, zoom, selection, and typing do not conflict; leaving dirty work offers Save, Discard, or Cancel. |
| LE-02 | Define lot ID, name, width/depth, orientation, frontage, and level/follow-slope behavior. | Dimensions show tiles and metres; the 8 × 20 m Painted Lady can be evaluated on a 2 × 5 lot using the proposed inherited 4 m tile. |
| LE-03 | Browse a curated HDRP-compatible building and prop catalog. | Search/filter results represent available content; previews use actual materials; unavailable content cannot be accidentally placed. |
| LE-04 | Place and edit contents with move, rotate, delete, duplicate, and snapping. | Preview is separate from commit; transforms remain local to the lot; cancel restores the previous state. |
| LE-05 | Support undo and redo of meaningful edits. | A completed placement or gesture is one coherent action; undo/redo restores object identities and transforms. |
| LE-06 | Save reusable lots with stable content references. | Save/reopen restores dimensions, contents, appearance, and entrance/frontage metadata; invalid data is explained before replacement. |
| LE-07 | Preview the lot under documented HDRP lighting. | Daytime appearance agrees with the district comparison fixture; preview resources do not leak or change world lighting when closed. |
| LE-08 | Place saved lots into the district with clearance validation. | Building stairs, overhangs, and reserved approach space are included; the system does not stretch the model to fit. |
| LE-09 | Isolate blueprint, instance, and source-asset edits. | Customizing instance A does not modify instance B, the saved blueprint, shared prefab, or material. |
| LE-10 | Handle missing content without discarding authored data. | Missing IDs and packages are listed; recovery preserves object records and prevents accidental destructive overwrite. |

The 4 m tile and V4 maximum of 32 tiles per dimension are inherited candidates. Confirm the supported V5 size range before exposing it as a permanent format constraint.

## P1 requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| LE-11 | Add Playable, Template, and Growth Layout authoring types. | Each type has clear placement/selection eligibility; growth layouts validate use, density, era, wealth, and frontage. |
| LE-12 | Expand galleries to trees, landscaping, fences, characters, vehicles, and props. | Each category has relevant properties; character/vehicle previews do not display irrelevant building capacity fields. |
| LE-13 | Add favorites, recents, grid/list browsing, and paged previews. | Clear Filters keeps favorites; empty results disable placement; opening/closing galleries preserves the active lot draft. |
| LE-14 | Add per-building appearance, windows, and supported signage. | Palette/tint/weathering and window changes persist across existing LODs; signage uses compatible named mounts and offers Original/None where supported. |
| LE-15 | Add paths, fence runs, surround-lot operations, and repeated placements. | Finish/cancel gestures are consistent; clearing a guide does not erase committed content; a surround operation is undoable. |
| LE-16 | Add ground paint with bounded storage and undo. | Painted local coordinates rotate correctly when placed in a district; empty data is pruned; save/reopen preserves strokes. |
| LE-17 | Add privileged catalog-property editing separately from instance customization. | Shared defaults, entrance measurements, row alignment, growth eligibility, and scale changes require an explicit catalog save. |
| LE-18 | Add in-district cosmetic customization through the same editing vocabulary. | Only permitted properties can change; return to the district preserves selection and camera context. |

Building Structure height editing was a V4 placeholder. Do not imply procedural building deformation is available. Character and vehicle metadata do not imply an unrestricted scripting language.

## Editing and content contracts

A lot stores stable lot/object IDs, schema version, classification, dimensions, placement rules, and content references with local position/elevation/yaw/scale and supported overrides. A placed instance has a separate identity and world transform. Favorites and recents are user preferences, not region data.

Building source dimensions and entrances must use a consistent native coordinate space. Catalog default scale and explicit instance scale are distinct. Display the actual measured footprint, including required approach/row alignment. Compatible row packing must respect clearance rather than conceal overhang through geometry distortion.

Building appearance requires an explicit supported-material mapping. Existing room textures, UVs, palette regions, door anchors, and available LODs should survive adaptation. V5 currently has the Painted Lady's two static mesh tiers; full actor, door, palette UI, and day/night gameplay behavior are not migrated.

Catalog-authoring changes must not be applied by merely hovering a preview. An Edit Building dialog edits a sub-draft: Apply changes the lot draft; Save commits the lot or district. Cancel restores the previous building settings.

## Failures and recovery

Opening another lot while dirty prompts first. Deleting a library lot requires confirmation and explains whether instances remain available. A failed save leaves the draft open. Missing assets are never silently removed. A read-only recovery view may show placeholders while retaining original IDs and transforms; unrestricted saving over that source is blocked until the user chooses an explicit recovery copy.

Export initially covers metadata and permitted references. Package inclusion and asset redistribution follow the Mods contract and content rights; exporting a lot must not sweep private licensed textures into an archive.

## Verification and success measures

- Author, save, reopen, and place a Painted Lady lot without geometry deformation or missing materials.
- Place two copies; customize one; reopen and confirm the other and the blueprint remain unchanged.
- Exercise undo/redo, abandoned drags, dirty navigation, failed save, and missing-content recovery.
- Review footprint, entrance, stairs, facade lighting, dusk/night appearance, and every supported LOD.
- Measure editor responsiveness and preview resource use with a representative catalog. Agree numeric budgets after measurement.
