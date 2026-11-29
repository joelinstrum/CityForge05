# London planes in the normal River District

November 28, 2026. The three London planes below are now saved in TestDistrict.unity and appear through normal Regions → Test Region → district entry. They are no longer limited to the separate comparison scene.

| Variant | Position X / Z | Role |
| --- | --- | --- |
| D | −15 / 50 m | Broad canopy in the garden left of/behind the house |
| C | 12 / 12 m | Near-house riverbank tree, visible to the right of the facade |
| B | 58 / 25 m | Across-river tree facing the house |

Each is grounded to the district terrain and retains its 18 m normalization, original source meshes/textures, HDRP materials, and both mesh detail levels. Nearby pines were cleared for crown spacing and a readable garden sightline; the house, terrain, water, approved sun/exposure, lens, and district scale were not changed.

The current saved district has 2,588 mature/young tree instances including the three London planes. Canopy coverage was recomputed using the existing 4 m dry-land ellipse-union estimator and remains approximately 27.46% (27.5% when rounded in the HUD), within the requested 25–30% range.

Editor/LondonPlanePlanting.cs saves the normal-scene placement and updates tree statistics. TestDistrictBuilder also plants and accounts for these trees during a full district rebuild, so the intended placements survive regeneration. The separate LondonPlaneComparison scene remains available for A–D comparisons.

Validation: installed Unity compiled the placement utility; the normal district-entry path loaded the planted trees; saved-scene re-entry and the final rendered arrival view were inspected. Source geometry was not changed, and the Startup play-mode override was restored after direct scene preview. Screenshot: CityForge-V5-London-Planes-Near-House.png in chat outputs.
