# V5 Splash and Main Menu

Implemented November 28, 2026. Unity was kept closed during this change.

## Flow

Startup is the first build scene. It displays the supplied harbor background and separate CityForge logo, then fades into the main menu after 3.5 seconds. Click, Enter, Space, or Escape skips the splash. The menu uses the supplied normal button artwork for Regions, Lot Editor, and Mods, with a warm brightness transition for hover/keyboard focus and a darker pressed state. No sprite swaps or position/scale changes occur. Developer/Player is at bottom left; its selection is persisted in V5-specific preferences. Settings remains bottom right. The logo badge and footer show version 0.5.

The three destination screens are explicit temporary messages; no region, lot editor, or mods functionality is claimed. The settings panel reports the current 30 FPS menu limit. The GIF is retained as a motion reference; current hover feedback is generated from the normal artwork, including keyboard focus.

## Opening and testing

On the next Unity launch, allow import/compilation, then use `CityForge V5 > Front End > Open Startup` to inspect the scene. By default Play starts at Startup even if the last river scene is open. Toggle `CityForge V5 > Front End > Play From Startup` off to play a visual-test scene directly. The previous edit scene is not replaced by this play-start override.

Check splash timeout and skip, all three hover/focus/click states, both mode selections across restart, modal Back/Escape, and layout at 16:9, 16:10, and ultrawide. UI fits a 1672 × 941 safe area while the harbor background fills the window. These interactions and final appearance have not yet been run in Unity.

## Implementation

Runtime: `Assets/CityForge/Scripts/Runtime/FrontEnd.cs`.
Editor setup/import rules: `Assets/CityForge/Scripts/Editor/FrontEndSetup.cs`.
Scene: `Assets/CityForge/Scenes/Startup.unity`.
Private artwork: `Assets/CityForge/Resources/FrontEnd/`.
Concepts and hover animation reference: `Documentation/FrontEnd-References/`.

Original PNGs are copied unchanged and sliced into sprites at runtime; there is no baked screenshot UI and no source-image repainting. Import uses full-resolution uncompressed textures without mipmaps. The front end loads no river scene. A clear-only camera with an empty culling mask prevents the Editor’s “No cameras rendering” notice; the canvas supplies all visible artwork. Its 30 FPS cap and v-sync override are scoped to the front-end component and restore their previous values on destruction.

## Verification

Runtime and editor code compile with Unity 6000.1.12f1's Roslyn compiler against installed Unity, uGUI, Input System, and Editor assemblies. All four copied PNG SHA-256 values match their source files. Startup is first in build settings; the Victorian river scene remains included and unchanged. No Unity process was started for validation. An actual Unity import/render/input check remains outstanding.
