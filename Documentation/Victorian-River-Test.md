# Painted Lady riverside visual test

Requested November 28, 2026. Open `Assets/CityForge/Scenes/ForestRiverVictorian.unity`; the scene is also selected for this prototype's player build.

Source is the approved V4 Victorian Painted Lady Townhouse, stable ID `cf-building-victorian-painted-lady-townhouse-001`, installed from private v013-Game-Ready. Default Sage & Claret finish. V4 and the central library are read-only sources for this test.

The original transform hierarchies, mesh files, vertex data, UVs and material-slot assignments are retained. Near is 32,115 static triangles; Medium is 24,463; each has 41 renderer groups. All twelve furnished rooms and curtain geometry are present. Mesh/texture copies retain their GUIDs under V5's private Art/Source/V4 path. No rebaking, remodelling, source prefab mutation or game catalog registration was performed.

Thirty-four HDRP Lit materials adapt source albedo, colors, map scale/offset, normals, metallic, roughness/smoothness and glass opacity. Packed URP metallic/smoothness maps are repacked to HDRP mask channels with AO=1 in G. Baked day-room maps are retained; their authored day gains are mapped to an HDRP radiance scale of 1000 for this visual prototype. This calibration is not a full day/night or gameplay-lighting migration.

The building is placed at (-6, 4.30, 16), rotated 180 degrees so the authored +Z entrance faces south. A small feathered level pad is stored in a separate `RiverWithVictorian.asset`; the original river terrain and baseline scene remain separate. Six local scenery objects were cleared for footprint and camera clearance. The test scene uses the same 70,000-lux sun and EV12.2 exposure, with the sun azimuth changed to 35 degrees for a sunlit facade comparison.

`CityForge V5 > Place Painted Lady by River` recreates this test scene from the baseline and private source manifest. It replaces the generated test scene and materials; preserve subsequent hand edits before invoking it. The generated HDRP prefab is centered at the original origin.

This is a static architectural visual test. V4 actor scheduling, woman animation, interactive doors, palettes UI, lot placement and save systems have not been migrated. The original door transforms, nighttime room textures and source metadata remain available for subsequent adaptation. No full-city performance or production-readiness claim is made.

Validation: both tiers retain exact source triangle/renderer counts, no missing materials, and all active building shaders support HDRP. Both tiers were rendered at the same camera, then automatic LOD selection was restored. The original installed V4 noon preview was inspected as an appearance reference.
