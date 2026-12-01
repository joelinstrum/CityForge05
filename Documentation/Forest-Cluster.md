# CityForge — Forest Cluster

Approved name and current visual baseline: **Forest cluster**. Recorded November 30, 2026.

A forest cluster is the complete woodland composition: a dense volumetric canopy interior surrounded by an irregular fringe of detailed **Forest Plane** trees, with some detailed trees extending inward and others scattered outside. “Forest Plane” names the individual tree family; “forest cluster” names the combined resource/composition.

The user approved the darker Forest Plane leaf treatment. Preserve this hybrid approach for future work rather than treating the earlier isolated canopy experiments as the final forest presentation.

## Approved composition

| Component | Current configuration |
|---|---|
| Interior canopy | 256 F01-D volumetric trees |
| F01-D geometry | 1,144 triangles per tree, including 24 secondary foliage lobes and 40 alpha-clipped cards |
| Detailed fringe | 84 Forest Plane trees |
| Detailed trees farther inside | 14 Forest Plane trees |
| Outliers outside the boundary | 10 Forest Plane trees |
| Total detailed trees | 108, using Forest Plane A–D |
| Lower-detail candidate | Preserved F01-C, 664 triangles, 2.6m foliage texture coverage |
| Interior texture coverage | 2.6m |

The counts describe this prototype, not a mandatory size for every future cluster. Retain irregular overlapping crowns, natural gaps, varied heights and rotations, and complementary whole-tree greens. Avoid a uniformly planted ring.

## Forest Plane family

Four dedicated prefabs and eight independent material assets live under:

`Assets/CityForge/Art/ForestPlanesHDRP/`

Prefabs are `ForestPlaneA.prefab` through `ForestPlaneD.prefab`. Their original London Plane mesh references, geometry, textures and two LOD levels are retained. Original London Plane prefabs/materials under `Assets/CityForge/Art/LondonPlanesHDRP/` remain unchanged and available for other uses.

Only the Forest Plane leaf/card materials receive the darker canopy-matched treatment. Their initial `_BaseColor` RGB is **(0.57, 0.72, 0.46)**. Bark/cap appearance is retained. The cluster adds restrained tree-to-tree tint variation. Both LODs use the dedicated Forest Plane materials.

Future leaf adjustments must target Forest Plane materials, never the original London Plane materials. Rebuild the lab cluster after editing its source materials, because the running cluster uses lab-owned shared material copies. The family setup preserves existing authored assets on subsequent runs.

## Reusable cluster definition

Asset: `Assets/CityForge/Resources/ForestCanopyLab/ForestCluster.asset`

Type: `ForestClusterDefinition`

Resource ID: `temperate-woodland-lab-v1`

| Parameter | Current value |
|---|---|
| Seed | 6117 |
| Authored boundary | Irregular 17-vertex polygon, 8,844.5m² |
| Interior tree count / density | 256 / 1.0 |
| Interior trunk setback | 4m |
| Detailed spacing | 4.6m minimum, with irregular band sampling |
| Detailed height range | 14.5–19m; outliers use 82% of that height |
| Fringe / inner / outlier counts | 84 / 14 / 10 |
| Runtime tint strength | 0.65, using the restrained Forest Plane palette |

The definition owns its boundary, seed, density/counts, detailed tree references and canopy references. It is a foundation for a future forest resource; harvesting, inventory, clearing interactions and a player-facing placement tool are not implemented.

## Opening and reviewing

Use **CityForge V5 > Forest Canopy Lab > Play isolated lab**.

Scene: `Assets/CityForge/Scenes/ForestCanopyLab.unity`

The saved lab entry selects the forest cluster. The initial native zoom-6 view pans toward its edge. The normal project Play entry is restored to Startup after the lab begins.

- **Forest cluster** selects the hybrid composition.
- **Detailed Forest Plane edge / A-B** compares the same interior with and without the detailed trees.
- **Focus woodland edge / reset view** returns to the close edge view.
- Other buttons retain the original D grove and earlier reference views.
- The cluster definition is editable in the Inspector; **Rebuild cluster from definition** regenerates it deterministically.

## Implementation and preservation

Runtime files: `ForestClusterDefinition.cs`, `ForestClusterLab.cs`, and the isolated `ForestCanopyLab.cs` host. Editor setup: `ForestClusterLabSetup.cs` and `ForestPlaneSetup.cs`.

The current cluster is **lab-only**. Production district vegetation generation has not been changed. Original London Plane assets, approved C/D canopy assets, lighting, terrain, grass and debris are preserved. Keep private art and generated Unity assets out of the public source-only repository.

Existing Forest Plane LODs use automatic projected-size selection and native crossfading. No automatic interior C/D LOD transition or distant canopy impostor is installed. C remains available as a potential lower-detail representation. No individual tree Update scripts are added; the cluster uses one controller for definition/quality changes.

## Validation and deferred work

Seeded rebuilds reproduced all 364 positions exactly. The measured minimum interior setback was 4.034m. Edge on/off and leaf before/after comparisons at zooms 5 and 6 matched camera pose, full idle resolution and lighting. Four edge headings were inspected. Forest Plane variants retain the same meshes and both LOD levels while using separate materials; all 24 original London Plane files matched their checksums.

These are visual and structural checks, not a GPU performance benchmark. Higher-detail edge trees add rendering cost; their native cheaper LODs remain available.

The user explicitly accepted deferring the directly-over-the-interior close-up problem. Do not reopen that issue as a blocker. Further canopy refinement, F02/F03, mixed-canopy variants, production integration, resource gameplay and interior LOD transitions remain future work, not completed features.

The original aerial forest photograph remains the artistic benchmark: complementary whole-crown greens, smaller foliage formations, overlapping volumes and deep natural crevices.

## Related repository documentation

- [Forest Plane family](Forest-Plane-Family.md)
- [Cluster implementation pilot](Forest-Cluster-Edge-Lab.md)
- [F01-C preserved canopy](Forest-Canopy-F01C.md)
- [F01-D secondary geometry](Forest-Canopy-F01D.md)

## Manhattan multi-cluster stress scene

A separate district stress test now places six runtime copies of this approved composition on dry land in Lower Manhattan: 1,536 D canopy trees plus 648 Forest Planes (2,184 trees total). It does not change this baseline asset or production vegetation. See [Manhattan forest stress test](Manhattan-Forest-Stress-Test.md) for the scene/menu entry, count controls, timings and placement checks.
