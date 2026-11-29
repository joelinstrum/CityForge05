# CityForge V5 — Product Foundation

Draft 0.1 · November 28, 2026 · Product owner: Joel · Proposals awaiting review

## Product direction

Build CityForge V5 around beautiful, believable places that players can shape and populate with their own buildings. The approved riverside Painted Lady scene establishes the visual direction: clear water, readable rocky shallows, natural banks, layered woodland, and buildings that belong in that landscape.

The three main product areas are **Regions and Districts**, **Lot Editor**, and **Mods**. Settings, save management, and help support these areas. Water belongs within district authoring; the old Experimental sandbox does not need to become a fourth product area.

## Authority and evidence

| Category | What it means for these drafts |
| --- | --- |
| Confirmed by Joel | Start separate CityForge V5; use the approved HDRP visual direction rather than URP; plan the three areas above. |
| Current V5 evidence | A forest/river scene and a static Painted Lady adaptation exist. Gameplay, lot editing, region saves, and mod management have not been migrated. |
| V4 baseline | The supplied handoff records existing behavior, prior native evidence, placeholders, and design intentions. It is a reference, not a requirement to port everything. |
| Proposed V5 requirements | Requirements and priorities below are recommendations for review. They do not imply implementation or approval. |

The handoff's statements that V5 had not yet been created are historical and superseded by the subsequent V5 work. Its Review.html is a companion presentation of the same report, not independent validation.

## Product boundaries

**Region:** the persistent geographic world, its original district cells, towns, surveys, and shared state. **District:** a detailed playable/editable area selected from that region. **Lot:** an authored blueprint with dimensions, contents, appearance, and placement rules. **Placed lot:** an instance of that blueprint in a district, with its own identity and saved overrides. **Catalog asset:** reusable content referenced by stable ID. **Mod:** an explicitly enabled package that extends or patches supported content.

A saved lot must not silently change every placed copy. Editing an instance must not mutate a shared building prefab or material. These boundaries should be established before migrating large amounts of UI.

## Shared requirements

| ID | Proposed requirement | Acceptance evidence |
| --- | --- | --- |
| CF-01 | Keep the approved native HDRP water and lighting direction across authoring and play. | The same house, materials, and river are reviewed in the district, Lot Editor, and gallery under documented lighting conditions. |
| CF-02 | Give regions, original districts, lots, placed objects, and content stable identities. | Rename, move, combine districts, and save/reopen without broken references or duplicated objects. |
| CF-03 | Keep authoritative data independent of rendered meshes and regenerable caches. | A supported cache rebuild preserves geography and authored edits. |
| CF-04 | Use transactional authoring with visible preview, commit, cancel, and dirty-state handling. | Cancel restores the prior state; leaving a dirty document offers Save, Discard, or Cancel. |
| CF-05 | Keep all V5 data separate from V4. | V5 creation and saves do not modify V4 projects or save directories. Import requires an explicit future workflow. |
| CF-06 | Present recoverable errors without destroying the previous working document. | Failed load/save/mod validation retains the prior data and identifies the failed operation. |
| CF-07 | Keep navigation and tools usable with keyboard focus, scalable text, and clear disabled-state explanations. | Typing in a field does not move the camera, delete objects, or trigger tool shortcuts. |
| CF-08 | Respect private content packaging boundaries. | Sharing a lot exports permitted metadata/references; it does not automatically include licensed source art. |

## Priority language

P0 means required for the first end-to-end authoring milestone. P1 means the next product expansion, not a launch promise. Later means deliberately deferred. The three domain PRDs use this same scale.

## First end-to-end experience — proposed

Open V5, choose a small curated river region, enter one district, open the Lot Editor, author and save a lot using an existing approved building, place it beside the river, then save and reopen the region. The house keeps its location, appearance, entrance, and lot identity. A local catalog extension can be enabled and validated through Mods without putting the region at risk.

This is an authoring-first milestone. Player growth, immigration, and economy should follow once content placement, rendering, and persistence work together.

## Visual quality and performance

Keep the approved test scene as a comparison fixture. Review daylight, dusk, night, shoreline transitions, transparent shallows, building glass, room lighting, and LOD transitions. The exact tutorial asset pack is not installed; matching its individual tree models is not a promised requirement.

The observed approximately 95–96 FPS was an Editor Play measurement of the fixed river/one-building view at 1659 × 851. It is a useful baseline, not a populated-city target. Before district scale is committed, record a foreground standalone benchmark with reference hardware, resolution, quality settings, camera route, building/vegetation/actor counts, cold/warm load time, memory, median frame time, and 95th-percentile frame time. Numeric release budgets remain undecided.

## Not in the first milestone

A complete economy, taxes, services, trade simulation, Chronicle, preservation/reputation systems, multiplayer, executable mod scripting, Workshop integration, automatic V4 save conversion, and all V4 menu placeholders. These remain possible future work, not established V5 functionality.

## Related drafts

- [Regions and Districts](01-Regions-and-Districts.md)
- [Lot Editor](02-Lot-Editor.md)
- [Mods](03-Mods.md)
- [Delivery and Decisions](04-Delivery-and-Decisions.md)
- [V4 Coverage and Sources](05-V4-Coverage-and-Sources.md)
