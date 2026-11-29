# Test Region — initial regional overview

November 28, 2026. Regions now opens a single built-in region named Test Region directly, without a save picker or generator.

Reference: V4 handoff section 7 and screenshots 05/06, showing cartographic relief with a framing slab and original district grid. This first step has an isometric earth cutaway, gentle relief, winding river, 8 × 8 grid, and Back/Escape navigation to the main menu. It is deterministic presentation geometry rendered through the UI, independent of the detailed HDRP district scenes. It is not yet canonical saved geography. Double-click entry to the separate HDRP River District is now supported; see Test-River-District.md. Region creation, editing, and saving remain deferred.

Implementation: RegionReliefGraphic.cs creates projected relief triangles, shaded terrain, water, soil sides, and a grid. FrontEnd.cs owns the single-region navigation. The region does not load the river/house scene. The existing 30 FPS front-end cap remains active.

Validation: offline compilation against the installed Unity/uGUI/Input System assemblies passed. Live Unity verification confirmed the overview and relief renderer, captured the visible slab, and exercised Back → Regions to confirm the navigation round trip. Screenshot: CityForge-V5-Test-Region.png in the review outputs. The relief mesh contains 38,720 vertices; no detailed district scene was loaded.

## Flatter overview

The region presentation now uses nearly level terrain with small rolling variation and shallow banks, replacing the prominent ridge and hill. The earth edge is thinner, while the river and 8 × 8 grid remain. This changes RegionReliefGraphic only; detailed district terrain, native water, lighting, and tree comparison assets are unaffected.

## Bay-inspired overview — November 29, 2026

The earlier flat river-only presentation is superseded by the Bay-inspired cartographic slab. See San-Francisco-Bay-Region.md for current scope, geography, and verification. The detailed HDRP district remains separate.
