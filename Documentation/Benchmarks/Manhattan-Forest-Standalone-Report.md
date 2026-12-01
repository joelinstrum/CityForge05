# Manhattan forest — standalone performance test

November 30, 2026. Private local release build of `ManhattanForestStressTest.unity` using Unity 6000.1.12f1, HDRP 17.1 and Metal on Apple M1 Max. The running process was confirmed ARM64; the app executable contains both ARM64 and x86_64 slices. Build completed with zero warnings and errors. Development build and profiler connection were disabled.

Six approved clusters contain 1,536 F01-D canopy trees and 648 Forest Planes: 2,184 trees. Placement, materials, lighting, camera, terrain, debris and existing LODs are unchanged. The production vegetation system remains untouched.

## Matched comparison

Both environments render 3318 × 1792 while idle and 1106 × 597 while panning. The same six cases use three seconds of warm-up and six seconds of sampling each. Pan speed is 45m/s between the same two cluster edges. Idle target is 30 FPS; movement target is 60 FPS. Runtime VSync was reported as zero. Results are capped interaction performance, not uncapped throughput.

| Case | Editor average FPS | App pass 1 FPS | App pass 2 FPS | App P95 frame ms, pass 1 / 2 |
|---|---:|---:|---:|---:|
| 0 clusters / district overview | 26.6 | 29.8 | 30.0 | 34.2 / 33.3 |
| 1 clusters / district overview | 26.2 | 29.8 | 29.8 | 34.2 / 34.3 |
| 3 clusters / district overview | 25.4 | 29.8 | 29.8 | 34.2 / 34.2 |
| 6 clusters / district overview | 24.4 | 29.2 | 29.8 | 33.5 / 34.2 |
| All clusters / zoom 6 idle | 25.5 | 27.2 | 28.0 | 66.4 / 66.6 |
| All clusters / zoom 6 pan | 53.8 | 59.5 | 59.7 | 17.4 / 17.2 |

FPS is 1000 divided by the mean frame interval. P95 measures the slower tail of frame intervals. These are lightweight wall-frame measurements; no per-frame Editor draw-call/triangle counter reads or FrameTiming capture calls are performed. FrameTiming queries are also skipped in this mode. These results do not establish CPU/GPU bottlenecks. They supersede the earlier instrumented Editor FPS as the direct comparison.

The Editor was stopped during each app run. The app was closed during the Editor run. First-pass screenshots were inspected in the app: native terrain, foliage, ground debris, lighting and adaptive panning rendered successfully. No exceptions or missing-shader errors were found in its log. The second pass runs without screenshot capture during sampling.

## Interpretation

The standalone result is encouraging for this six-cluster scene. Adaptive panning approaches the existing 60 FPS cap. The close idle view is the most expensive app case, averaging 27.2–28.0 FPS with P95 intervals around 66ms in both passes. Those occasional slow frames warrant profiling before adding much more close-view detail. The empty district is itself capped, so near-identical empty/one/three-cluster FPS does not imply those trees are free. This short M1 Max test is not a populated-city, long-session or lower-end-device benchmark.

Keep the approved appearance. Next performance work should identify the close-view cost and inspect detailed-tree draw/material batching before changing canopy geometry or starting seasonal variants.

## Repeat the test

Private local application: `work/standalone/CityForgeForestStress.app` in this chat workspace. Launch with arguments:

```
-screen-width 3318 -screen-height 1792 -screen-fullscreen 0 -forestReport /absolute/path/report.json -logFile /absolute/path/player.log
```

The app waits eight seconds after district initialization, runs all six cases automatically and writes JSON. It then returns to six-cluster overview for manual review. Without `-forestReport`, use the count, visit and benchmark controls manually. The public `lightweightBenchmark` flag selects the lightweight path in the stress controller; it is enabled automatically by the report argument. Normal Editor instrumentation remains available when that flag is false.

Build only `Assets/CityForge/Scenes/ManhattanForestStressTest.unity`, using release macOS settings. Normal project scene list and architecture setting were restored. A serialized HDRP/Unlit shader reference on this test scene prevents stripping of the lab renderer's debug shader. No production component was changed.

The first build hit a native Unity crash in detailed build reporting. A fresh Editor session and a build without optional DetailedBuildReport succeeded. The full crash log remains in private work files; it was not a runtime forest failure.

## Preservation

All 53 approved forest asset/profile hashes and all 10 protected original scene/terrain hashes matched their pre-test records. Original London Planes, Forest Plane materials, C/D baselines, cluster definition and saved map templates were preserved. No assets were published or pushed.

Raw evidence: `Manhattan-Forest-Standalone.json`, `Manhattan-Forest-Standalone-Repeat.json` and `Manhattan-Forest-Editor-Matched.json` beside this report.
