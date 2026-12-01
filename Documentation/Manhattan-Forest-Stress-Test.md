# Manhattan forest cluster stress test

Dedicated scene: Assets/CityForge/Scenes/ManhattanForestStressTest.unity. Open through CityForge V5 > Forest Canopy Lab > Play Manhattan cluster stress test. This uses the authoritative Lower Manhattan map, district (3,3) in zero-based source coordinates, with the existing native district camera, lighting, terrain, water, debris and panning behavior.

Six runtime copies of the approved forest-cluster definition are placed on separated dry footprints. Each contains 256 F01-D canopy trees and 108 Forest Plane trees. Total: 1,536 canopy + 648 detailed = 2,184 trees. Seeds vary per cluster; boundaries are rotated. Original cluster definitions, Forest Plane/London Plane assets and C/D canopy profiles/meshes are unchanged.

Controls select zero, one, three or six active clusters, return to a district overview, visit individual cluster edges, and run the benchmark. The approved one-cluster artistic lab remains separate. Both scenes restore the normal Startup Play entry after launching.

The benchmark warms each case for three seconds, then samples six seconds: zero/one/three/six clusters at the same district overview, all six with a close idle view, and all six while panning at 45m/s. Native idle/movement frame-rate caps and adaptive render resolution remain enabled. Per-frame results include wall-frame intervals, CPU/GPU FrameTimingManager samples, Editor-wide draw/triangle counters, resolution and movement-frame counts. GPU counters are reported only when valid samples are available. These are Editor measurements, not a standalone build benchmark.

The shared D renderer handles the volumetric cores with per-cluster frustum checks. Detailed trees retain their native two LODs and distance/zoom shadow policy. No new interior C/D LOD transitions, impostors or mass-forest optimizations are introduced to disguise the current system's load. Per-cluster material copies remain as in the approved resource implementation.

Placement checks found all 2,184 trunk positions above the water datum. The minimum ground clearances by cluster were 6.132 / 2.905 / 1.091 / 1.784 / 7.331 / 7.027 metres. Centres are (0,-260), (-260,-260), (325,-260), (-455,130), (0,130) and (325,130) in district-local X/Z metres, with at least 235m separation.

No production vegetation generation or saved map selection was changed. The stress scene and runtime profile copies are independent of the approved cluster and map templates.

Measured first Editor run: overview average FPS 23.6 / 23.1 / 21.5 / 20.8 for 0 / 1 / 3 / 6 clusters. Six-cluster close idle 22.0 FPS; adaptive pan 47.2 FPS. The empty district itself was below the idle cap. GPU samples were sparse, so do not infer a GPU bottleneck from these values. The six-cluster overview reported 5,742 draw calls and 13.1m pass-inclusive triangles. All 53 approved asset/profile files matched their pre-test hashes. See the chat output Manhattan-Forest-Stress-Report.md and raw JSON for the full conditions.

Follow-up lightweight check without per-frame GPU/render counter reads: empty overview 25.9 FPS, six-cluster overview 24.3 FPS, six-cluster adaptive pan 55.8 FPS. P95 intervals were 64.6 / 65.6 / 29.6ms. Prefer these FPS values as the interaction estimate; the instrumented pass adds overhead. Retain both raw outputs and do not claim standalone-build or GPU-bottleneck conclusions.

## Standalone release comparison — November 30

The standalone macOS app was built successfully with no warnings/errors and verified running natively as ARM64 on M1 Max (universal executable). A lightweight mode now skips FrameTiming capture/query and Editor render counters; `-forestReport /absolute/path/report.json` enables automatic startup and JSON export. The stress scene explicitly references HDRP/Unlit to retain the lab debug shader in Player builds. Normal project build-scene list and architecture setting were preserved/restored.

Matched render targets: 3318×1792 idle, 1106×597 pan. Same poses, counts, 3s warm-up/6s sampling, 45m/s pan, 30/60 FPS native caps. Editor was stopped while the Player ran. Runtime VSync was zero.

| Case | Matched Editor FPS | App pass 1 / 2 FPS |
|---|---:|---:|
| Empty overview | 26.6 | 29.8 / 30.0 |
| One cluster | 26.2 | 29.8 / 29.8 |
| Three clusters | 25.4 | 29.8 / 29.8 |
| Six clusters | 24.4 | 29.2 / 29.8 |
| Close idle, six active | 25.5 | 27.2 / 28.0 |
| Close pan, six active | 53.8 | 59.5 / 59.7 |

The result supports the current cluster approach, not unlimited forest counts or populated-city performance. Close idle P95 remained about 66ms in both app passes; profile those hitches and detailed-tree batching next. No CPU/GPU bottleneck is established by these lightweight timings.

The first build crashed inside native optional DetailedBuildReport generation. A fresh Editor session and build without that optional report succeeded. The Player itself logged no exceptions or missing-shader errors, and its terrain, debris, canopy and Forest Plane edges were visually inspected. All 53 approved forest asset hashes and ten protected scene/terrain hashes were unchanged. The user-facing report and three raw JSON files are in the chat outputs, named Manhattan-Forest-Standalone-Report.md, Manhattan-Forest-Standalone.json, Manhattan-Forest-Standalone-Repeat.json and Manhattan-Forest-Editor-Matched.json.
