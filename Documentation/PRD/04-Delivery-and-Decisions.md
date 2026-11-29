# CityForge V5 — Delivery and Decisions

Draft 0.1 · Recommended sequence, not an approved release schedule

## Delivery sequence

| Stage | Deliverable | Exit evidence |
| --- | --- | --- |
| 0 — Contracts and fixtures | Stable identity/data boundaries; approved river/house comparison fixture; small benchmark scene; provisional catalog/mod contracts. | Document ownership and save relationships are clear; fixture is preserved; baseline measurements are reproducible. |
| 1 — Author and place | Minimal Lot Editor, curated content, one river district, placement preview, undo, save/reopen. | Complete the Foundation end-to-end journey; two placed copies remain independent; failed saves preserve data. |
| 2 — Regions and local mods | Region selector/overview, reliable district transitions, real local Mods manager and dependency checks. | Return through overview without lost edits; a valid package works; a missing package does not damage a save. |
| 3 — World authoring | Seeded geography/import, terrain and water tools, forests, connected districts, roads/bridges/zoning. | Scale and water feasibility gates pass; boundary and persistence fixtures pass. |
| 4 — Living city | Selected growth/immigration, bounded residents/traffic/wildlife, calibrated day/night, expanded content packages. | Population ledger and visual actor limits are distinct; populated moving-camera benchmarks meet agreed budgets. |
| Later | Broader economy/governance, Chronicle, preservation, online distribution, scripted mods. | Each receives its own reviewed requirements before implementation. |

Stages are dependencies, not calendar estimates. Do not estimate a full V4 migration from file counts. P0 across the three PRDs describes the first integrated authoring milestone; it may be delivered across stages 0–2.

## Decisions to settle before implementation

| ID | Question | Recommendation for review | Needed by |
| --- | --- | --- | --- |
| DEC-01 | Is the first playable milestone authoring-first or simulation-first? | Authoring-first: prove buildings, terrain, persistence, and HDRP together, then growth. | Stage 0 |
| DEC-02 | What hardware, resolution, and frame-time/memory budgets define acceptable play? | Benchmark the user's Mac first; approve representative district and camera fixtures before setting numbers. | Stage 0 |
| DEC-03 | What is the initial district size and region cell count? | Start bounded and curated; restore V4 scale options only after measurement. | Stage 0 |
| DEC-04 | How are saved blueprints related to placed instances? | Snapshot placement state with a source lot/version reference; offer explicit later update, never silent replacement. | Stage 1 |
| DEC-05 | Is V4 save/lot import part of the first milestone? | V5-native data first; design a separate non-destructive importer later. Reuse approved content assets now. | Stage 1 |
| DEC-06 | Which building customization controls ship first? | Placement plus already-supported appearance data; defer catalog authoring, signage expansion, and actor logic. | Stage 1 |
| DEC-07 | What mod packaging, namespace, and compatibility rules apply? | Local declarative packages first; explicit ownership/patches; asset packages after a pipeline spike. | Stages 0–2 |
| DEC-08 | Which generated and editable water shapes are feasible in HDRP? | Keep native water; test graded channels, joins, shore edits, and combined boundaries before promising parity. | Stage 3 |
| DEC-09 | Which V4 visual/UI direction should carry forward? | Retain familiar vocabulary and clear navigation; review an updated layout against the new scene before copying old artwork/layouts. | Stage 1 |
| DEC-10 | Which gameplay systems follow authoring? | Choose one coherent town-founding/growth loop; defer economy/government placeholders. | Stage 4 |

## Integration responsibilities

Regions owns world state and placed instances. Lot Editor owns reusable blueprints and local authoring transactions. Catalogs own content definitions. Mods resolves supported extensions into a validated catalog before a session opens. Rendering presents that state without becoming its source of truth. Simulation consumes committed state and does not run against an unfinished placement draft.

Save and content contracts are shared prerequisites. They should not be reinvented independently by each area. P0 tests need both happy paths and interrupted/error paths, especially save failure, missing content, cancellation, and source/instance isolation.

## Review checklist

Review scope and decisions first. Then assess whether each requirement describes an observable user result, has testable acceptance evidence, and belongs in the right phase. Only after that should implementation tasks and estimates be generated. These drafts do not authorize restoring every V4 system or publishing any private assets.
