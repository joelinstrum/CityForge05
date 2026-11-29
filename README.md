# CityForge V5

Unity **6000.1.12f1**, HDRP **17.1.0**, with native HDRP water. This is the separate V5 prototype; CityForge V4 and its saves remain independent.

## Current checkpoint

- Splash screen and main menu, followed by region selection and district entry.
- Shared authoritative elevation/water data for regional relief and playable district terrain; no independently generated district geography.
- Movable, grid-snapped region selection, district hover highlighting, and double-click entry into 2 × 2 km districts.
- Six camera zoom levels, directional panning, Shift + arrows for tilt/rotation, and reduced rendering resolution during navigation with native-resolution UI.
- Approved blended grass surface and soft dry/damp sandy shores.
- Native physical sky copied from the approved river scene; the local tree-grove pilot is retained.
- The modeled-grass stress experiment was rejected and is **not enabled during normal play**. Its isolated tooling and measured results remain for reference.

## Public source-only checkout

This repository intentionally includes only project-owned C# and shader source, Python terrain tools, Unity/package configuration, and text documentation. It does **not** include licensed NatureManufacture models/textures/shaders, building art, UI images, generated scenes/materials/profiles, elevation rasters, generated region binaries, Unity caches, saves, or player builds. The deny-by-default `.gitignore` keeps these private files local.

A fresh clone is therefore **not a self-contained playable project**. Before opening or building the accepted checkpoint, restore the matching private asset set with its original `.meta` GUIDs, including:

- `Assets/NatureManufacture Assets`, private CityForge artwork, and UI/building dependencies;
- `Assets/Settings`, `Assets/CityForge/Scenes`, and `Assets/CityForge/Resources` (including RegionalRelief/DistrictSky.asset and the approved terrain-cover profile);
- the appropriate `Assets/StreamingAssets/Regions` data and private geographical source inputs, if regenerating terrain.

Use the exact Unity version above. Package dependencies are pinned in `Packages/manifest.json` and `packages-lock.json`. Existing editor setup utilities can rebuild selected resources when their private inputs are present; they are not a replacement for the complete matching asset set. Some historical setup/benchmark utilities contain workstation-specific input/output paths and need adjustment on another machine.

The local project remains fully intact; Git initialization does not move or delete excluded assets. Do not force-add private art or generated data to this public repository. No third-party asset redistribution rights are conveyed.

## Documentation and tooling

Start with [product foundation](Documentation/PRD/00-Product-Foundation.md), [regional terrain pipeline](Documentation/Regional-Terrain-Pipeline.md), [region selection](Documentation/Region-Selection.md), [shared terrain cover](Documentation/Shared-Terrain-Cover.md), and [forest integration and stress results](Documentation/Native-Forest-Integration.md). The original visual foundation is documented in [V5-Foundation](Documentation/V5-Foundation.md).

`Tools/RegionalTerrain` contains the geographic import, NOAA acquisition and partitioning tools. Install its listed Python dependencies in an isolated environment before using those tools. Generated geographic files remain outside source control.

## Validation at this checkpoint

The local Unity project compiles and district entry has been checked after removing modeled grass: zero grass stress components/prototypes and the earlier tree grove restored. The physical sky, native water, grass/sand surface and camera controls were reviewed in the local project. Standalone performance results describe specific tested scenes and camera settings; see the documentation for conditions and limitations. A public clone cannot reproduce those visual checks without the private assets.
