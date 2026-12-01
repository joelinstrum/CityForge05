# CityForge V5 — next session handoff

Recorded November 30, 2026. Working project: `/Users/joelinstrum/dev/CityForge - V5`. Unity 6000.1.12f1, HDRP 17.1, Metal; Apple M1 Max. Source branch: `codex/district-forest-canopy`, based on `main`. Read AGENTS.md, V5-Foundation.md, District-Visual-Contract.md and Forest-Cluster.md before editing. V4 is separate and must remain untouched.

## Current approved state

- Districts retain the five approved base grass textures, native shore/sand/water, latest user-edited natural debris at zooms 5–6 and original terrain elevation. Noon presentation is 70,000 lux, sun pitch 60°/yaw 315°, EV13, shadow softness 0.5 and shadow dimmer 0.6.
- Adaptive panning uses one-third render width/height, reduced terrain detail and camera LOD bias; full detail returns when movement settles. Surrounding source geography is rendered at low detail with the existing edge fade.
- SF and Lower Manhattan are saved private map templates. Manhattan preview uses an isolated save and does not overwrite SF. The New Region template chooser is explicitly deferred. See Map-Templates.md and Lower-Manhattan-Map.md.
- The patchy/thinning-grass cross and both independent soil exposure treatments were rejected and rolled back. Their authored implementation/utilities remain inactive for possible later work. Do not reconnect them to BayDistrictView without a new request. See the final rollback section of Independent-Soil-Surface.md.

## Forest cluster — approved terminology and baseline

A forest cluster is a dense F01-D canopy interior with a detailed Forest Plane fringe, inward trees and outliers. The resource definition is private `Assets/CityForge/Resources/ForestCanopyLab/ForestCluster.asset`, ID `temperate-woodland-lab-v1`, seed 6117. Default composition: 256 canopy + 108 Forest Planes = 364 trees, with an irregular 17-vertex boundary.

F01-D has 1,144 triangles per tree, including 24 secondary rounded lobes and 40 alpha-clipped foliage cards. Preserve F01-C as the 664-triangle, 2.6m texture-coverage lower-detail candidate; automatic C/D LOD transitions are not implemented. Forest Plane A–D have their own darker materials; original London Planes remain unchanged. Detailed trees retain native two-level LODs. Read Forest-Cluster.md and Forest-Plane-Family.md for full settings and dependencies.

The hybrid cluster remains lab-only. Existing district-wide source tree planting is separate; the new canopy composition has not replaced production vegetation. The user explicitly accepted deferring the directly-over-the-interior close-up weakness. F02/F03, seasonal versions, resource/harvesting gameplay and player placement remain future work.

## Scenes and review entry points

- Artistic scene: `Assets/CityForge/Scenes/ForestCanopyLab.unity`; menu CityForge V5 → Forest Canopy Lab → Play isolated lab.
- Stress scene: `Assets/CityForge/Scenes/ManhattanForestStressTest.unity`; menu CityForge V5 → Forest Canopy Lab → Play Manhattan cluster stress test.
- Stress controls select 0/1/3/6 clusters, overview or individual cluster edges. Six clusters contain 1,536 canopy and 648 Forest Planes, 2,184 trees total, in Lower Manhattan district (3,3), zero-based. All placements are dry.
- The normal Startup Play entry is restored after entering a lab. Normal build-scene list remains Startup, ForestRiverVictorian, TestDistrict.

## Latest performance evidence

Matched release app and Editor render targets: 3318×1792 idle and 1106×597 moving. Each case warms for 3s and measures 6s. Same lighting, poses, counts and 45m/s pan; native target caps 30 FPS idle / 60 moving; runtime VSync zero. Apple M1 Max, macOS 15.7.3. The release executable is universal, confirmed running ARM64, with development/profiler options off.

| Case | Editor FPS | App pass 1 / 2 FPS |
|---|---:|---:|
| Empty overview | 26.6 | 29.8 / 30.0 |
| One cluster | 26.2 | 29.8 / 29.8 |
| Three clusters | 25.4 | 29.8 / 29.8 |
| Six clusters | 24.4 | 29.2 / 29.8 |
| Close idle | 25.5 | 27.2 / 28.0 |
| Close pan | 53.8 | 59.5 / 59.7 |

Close idle P95 was about 66ms in both app passes: occasional hitches remain despite good averages. No CPU/GPU bottleneck conclusion is supported by these wall-frame measurements. They are short capped interaction tests, not populated-city or low-end-device guarantees. The Player was closed for Editor sampling and Editor Play stopped for Player sampling.

The lightweight benchmark skips FrameTiming capture/query and Editor draw/triangle reads. `-forestReport /absolute/path/report.json` enables automatic lightweight testing after an 8s startup wait and saves JSON, then returns to six-cluster overview. Without the argument, the app is manually reviewable. The old instrumented benchmark remains available when `lightweightBenchmark` is false; its FPS has extra instrumentation overhead. See Benchmarks/Manhattan-Forest-Standalone-Report.md and the three JSON files alongside it.

The first build crashed inside native optional DetailedBuildReport generation, not forest runtime. Restarting the Editor and building without that report succeeded with zero warnings/errors. For the Unity Pipeline CLI, an empty options array still enables DetailedBuildReport; a single whitespace option (`[" "]`) bypassed that default. The first restart hung restoring the last scene; backed up Library/LastSceneManagerSetup.txt, launched with an empty scene setup and four job workers. Do not start a duplicate Editor while one is importing or reloading.

## Private local artifacts and source-only boundary

The public repository intentionally excludes licensed art, generated meshes/materials/scenes, Resources, StreamingAssets geography, source PNGs, private template archives, binaries and Unity caches. This PR alone cannot reproduce the visuals on a clean checkout: the installed private V5 library is required. The local assets remain in place. Do not force-add or push them. Source-owned C#, metadata, the two authored bake shaders, settings, documentation and benchmark JSON are tracked.

Private templates: `PrivateMapTemplates/san-francisco-bay-v1/` and `PrivateMapTemplates/lower-manhattan-v1/`. Native map data: `Assets/StreamingAssets/Regions/`. Approved forest art: `Assets/CityForge/Art/ForestPlanesHDRP/` and `Resources/ForestCanopyLab/`. Original London Planes are under `Assets/CityForge/Art/LondonPlanesHDRP/`.

Chat workspace: `/Users/joelinstrum/Documents/Codex/2026-11-29/ok`. Private app: `work/standalone/CityForgeForestStress.app`; build/log/crash evidence: `work/standalone/`. User-facing reports and JSON: `outputs/`. Live Editor log: `/Users/joelinstrum/Documents/Codex/2026-11-28/ok/work/v5/LiveEditor.log` (the default Library/Logs/Unity/Editor.log may be stale).

Latest preservation checks: all 53 approved forest assets/profiles and all ten protected original scenes/terrain files matched their pre-test SHA256 records. Both Player runs logged zero exceptions; native terrain, canopy, Forest Plane edges, lighting and debris were visually inspected. Final source compiled successfully. No change was pushed before the explicit commit/PR request.

## Recommended next step

Profile the close idle hitches and detailed-tree submission/material batching in a controlled standalone development capture. Compare an empty district and identical six-cluster close view; collect reliable CPU/GPU timings before choosing an optimization. Preserve the approved appearance and separate Forest Plane materials. Avoid further geometry changes, seasons or production integration until that cost is understood. No profiling optimization has been applied yet.
