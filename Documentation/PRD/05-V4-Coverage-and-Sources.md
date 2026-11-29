# CityForge V5 — V4 Coverage and Sources

Draft 0.1 · Traceability and evidence limits

## Sources reviewed

Primary supplied handoff: `/Users/joelinstrum/Documents/Codex/2026-11-28/p/outputs/CityForge-V4-Reference-for-V5/CityForge-V4-Unity-Handoff.md`.

Companion: `Review.html` in that directory. It presents the same handoff with linked evidence; it is not a new runtime test.

The bundled technical note `Reference/Documentation/03_Technical/Content_Catalog_Mods.md` describes V4's catalog overlay rules. Current V5 constraints come from its `AGENTS.md`, `Documentation/V5-Foundation.md`, and `Documentation/Victorian-River-Test.md`, plus the user's subsequent choices in this chat.

The V4 handoff snapshot identifies commit `638f24954752e3789bd6bdbeb261ca99c8f4a758`. Source-confirmed behavior and prior native evidence in that report are not equivalent to freshly testing the system in V5. These PRDs are a requirements review; they do not certify a migration or new gameplay tests.

## Coverage map

| V4 area | V5 destination | Proposed treatment |
| --- | --- | --- |
| Startup/main menu/settings | Foundation/navigation | Three user-named main areas; utility navigation stays supporting. |
| Region creation/environment/resource choices | Regions RD-11 | P1; preserve determinism and stored geography; scale defaults uncommitted. |
| Terrain import | Regions RD-12 | P1; preview, embedded payload, safe failure. |
| Relief overview/towns/surveys | Regions RD-03, RD-18 | Overview early; richer town/survey tools later. |
| Connected district unions | Regions RD-13 | P1; stable original cells and holes remain intact. |
| Blocking load pipeline | Regions RD-04 | P0; truthful readiness and safe failure. |
| Lots/placement/terrain rules | Regions RD-06–08; Lot Editor LE-08 | P0; source and instance ownership explicit. |
| Terrain/water/forest tools | Regions RD-14–16 | P1; no URP shader migration; HDRP feasibility gate. |
| Roads/bridges/paths/zones | Regions RD-17 | P1; stable identity and compatible parcels. |
| Rail/transit/air/utilities | Deferred | V4 placeholders do not become V5 working features by default. |
| Founding/growth/immigration/population | Regions simulation expansion | Later reviewed loop; aggregate people distinct from visible actors. |
| Animals/traffic/interior actors | Regions simulation expansion | Bounded budgets and explicit state ownership before integration. |
| Sun/sky/seasons/interior emissions | Foundation CF-01; Regions RD-19 | HDRP calibration, not copying URP noon numbers. |
| Full-screen Lot Editor/save library | Lot Editor LE-01–10 | P0 core authoring workflow. |
| Gallery filters/previews/favorites | Lot Editor LE-03, LE-12–13 | Curated preview early; full gallery expansion P1. |
| Appearance/windows/signage | Lot Editor LE-14 | Supported mappings only; Structure height was unavailable. |
| Building properties/entrance/row alignment | Lot Editor LE-08, LE-17 | Correct placement early; privileged catalog tools later. |
| Fences/paths/repeat guides/ground paint | Lot Editor LE-15–16 | P1 coherent transactions and persisted local coordinates. |
| Templates/growth layouts | Lot Editor LE-11 | P1; actual growth eligibility, no model stretching. |
| Mods menu | Mods MOD-01 | Replace placeholder with a real manager. |
| JSON catalog extensions | Mods MOD-02–10 | P0 validated packages; explicit deterministic patch rules. |
| Executable mod rules/online distribution | Deferred | Not established by V4 catalog JSON. |
| Region binary saves / lot JSON | Shared CF-02–06 | Preserve identity/atomicity principles; explicit versioned V5 format, not implied binary compatibility. |
| Chronicle/culture/reputation/preservation/full economy | Deferred | Design intentions, not implemented V4 baseline. |
| Experimental/Water Systems menu placeholders | Foundation/navigation | Sandbox remains a fixture; water tools belong in districts. |

## Carry-forward safeguards

Keep approved source meshes and textures intact; adapt materials locally for HDRP. Do not copy URP rendering dependencies into V5. Existing LODs, room textures, palette regions, entrances, and source dimensions are content contracts to inspect, not evidence that their old runtime controllers already work in V5.

Keep V4 and its saved work unchanged. Its old cache locations, old application data, and packaging history do not create a new cleanup or migration task. The current work adds requirements documents only.

## Document status

All six files are first drafts. There are no delivery dates, finalized launch targets, or approved simulation/scale commitments. Requirement IDs are stable within this draft pack so future implementation tasks can reference them. Change scope and acceptance criteria through review rather than treating every historical note as a launch requirement.
