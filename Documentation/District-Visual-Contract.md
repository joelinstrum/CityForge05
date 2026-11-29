# District Visual Contract — Approved Riverside on an Earth Slab

November 28, 2026. Supersedes the 12° lens / distant-camera presentation from Scale-and-Zoom.md. The user's priority is the approved Victorian riverside quality carried into a detailed district slab, rather than a visually simplified map.

## What changed and what was corrected

The initial scale expansion changed more than camera angle: it used a 12° lens, much longer fog/shadow distances, lower physical grass density, and a replacement tree distribution. It also started from ForestRiver rather than the approved Victorian composition. Those changes made the district visually diverge from the reference.

TestDistrictBuilder now starts from the read-only ForestRiverVictorian scene and saves a separate TestDistrict scene before making changes. It preserves the house and original mature/young tree composition in the original 320 × 380 m area. The local terrain is sampled from the approved terrain asset, retaining the house's graded pad. Ground cover in that area is resampled from the approved saved detail layers at approximately the original physical cell spacing (1,648 cells across 1,024 m, about 0.62 m per cell). The expanded area is generated around it at real scale; source meshes and textures are not stretched or deformed.

The district retains the approved 59° perspective lens, 70,000 lux sun at pitch 36°/yaw 35°, EV12.2 exposure, 320 m fog mean free path, native HDRP River WaterSurface, rocky shores, original materials and room maps. Near-camera shadow distance is at least the original 150 m and expands with camera distance, rather than holding a 16 km shadow range. Native planar reflections update on camera movement at close zooms, throttled to at most one request per 0.4 s; screen-space reflections remain native HDRP.

## Earth slab and scale

The detailed district is 1,024 × 1,024 m. Its new mesh has terrain-following earth sides, three soil strata, and an underside at y = −38 m. Runtime slab bounds measure 1,024 × 56.24 × 1,024 m. It is actual world geometry below the detailed terrain, not the earlier projected region-overview graphic. The district has 2,603 mature/young tree instances and estimated dry-land canopy coverage of 27.5109231%, using the existing 4 m ellipse-union sampling method. Local dense woodland can exceed that percentage; the target is district-wide.

CityScale's 16 m city tile / 4 m lot subdivision definitions remain. Medium/Large are still definitions, not newly implemented worlds. The earlier region-overview relief remains a navigation placeholder, not yet a representation derived from these detailed heights.

## Camera behavior

Six destination half-heights remain 1,200 / 600 / 300 / 150 / 75 / 37.5 m. Their framing is calibrated at the focus plane using the original 59° lens; this is ordinary perspective, not orthographic or the previous narrow approximation. No world geometry is resized to make the view fit.

The arrival/Home view is now Zoom 6 beside the approved house, with a 5° tilt and 40° heading. Default zoom pitches are 45 / 45 / 40 / 30 / 20 / 5 degrees, easing between them. Shift + Up/Down takes manual control of pitch; later zooming retains that manually chosen pitch until Home resets the view. Zoom and rotation preserve the focus point. Focus height is terrain/water level plus 6 m to keep the house/sky framed naturally.

At overview zooms 1–4 with pitch >=25°, a dark background and camera-local fog disable make the slab readable against empty space. Close views restore the physical sky and original atmosphere. The 30 FPS cap remains. No new FPS benchmark is claimed.

## Verification

- Runtime and editor code compile in installed Unity.
- The rebuilt district includes the Painted Lady and the new earth mesh, plus the native river with no replacement shader.
- All six focus-plane half-height tests project to viewport y = 1 within floating-point tolerance using the restored 59° lens.
- Manual tilt is retained across zoom changes; Home restores the close riverside view.
- Runtime inspection confirms fog mean free path 320 m, exposure 12.2, sun rotation (36,35,0), 2,603 trees, 27.51% estimated canopy, and a 30 FPS cap.
- Rendered close and slab-overview screenshots were inspected. The original approved scenes, source models, and source terrain assets remain separate from the district-owned terrain/profile/slab assets.

Files: Editor/TestDistrictBuilder.cs, Editor/DistrictSlabBuilder.cs, Runtime/TestDistrictController.cs. Screenshots: CityForge-V5-Restored-District-Close.png and CityForge-V5-Restored-District-Slab.png in the chat outputs.

Shift + Left/Right now continuously rotates the camera around the existing focus in the same direction as Q/E, at 55 degrees per second. Shifted arrows do not pan; unmodified arrows still pan. Both Shift keys are supported, and opposite turn inputs cancel.

Current vegetation additions: see London-Planes-Near-House.md and Native-Forest-Integration.md. The normal district now includes the three London planes, nine native beech specimens, and 28 fern clumps; the measured total is 2,596 trees/saplings at about 27.47% estimated canopy. The earlier 2,603-tree figure describes the initial restored baseline.
