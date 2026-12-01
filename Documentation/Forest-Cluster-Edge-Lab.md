# Forest cluster resource and detailed fringe pilot

Current approved terminology and composition: [Forest Cluster](Forest-Cluster.md). This reference supersedes earlier experimental descriptions where they differ.

The isolated forest lab now includes a reusable ForestClusterDefinition asset (resource ID, polygon boundary, seed, interior density/count, detailed tree mix and placement parameters). This is authoring/resource data, not harvesting or economy gameplay. The first definition lives at Resources/ForestCanopyLab/ForestCluster.asset and uses D internally, retaining C as its lower-detail candidate.

The resource owns deterministic interior positions inside an irregular polygon with a setback. A Poisson-style detailed fringe straddles the polygon boundary, with spatial density variation, rotated trees and varied heights. A smaller set extends into the interior and another set lies beyond the boundary, softening the distinction between canopy mass and individual trees. The original square D comparison grove remains separately selectable. The edge toggle compares the same resource interior positions with and without detailed trees.

Four dedicated Forest Plane variants, derived from the London Planes, are used (C/D weighted more heavily than A/B). Original prefab geometry and materials are unchanged. Uniform instance scaling varies heights; source trees are not deformed. Lab-owned shared material copies provide restrained complementary green tints. Both existing source LOD levels remain enabled with automatic projected-size selection and native crossfading. No new distant impostors or interior C/D transition is installed here. Detailed tree shadows turn off at distant zooms.

Only the lab host creates ForestClusterLab. No production district vegetation generation, terrain, lighting, grass or debris behavior is changed. One controller handles configuration/quality changes; trees have no added per-tree Update scripts. C/D canopy assets remain unchanged.

Use CityForge V5 > Forest Canopy Lab > Play isolated lab. The Forest cluster button opens the new composition; Detailed Forest Plane edge toggles A/B without changing its core. ForestCluster definition exposes boundary, seed, density/count, edge spacing, detailed height range and tint strength. Rebuilding adjusts the cluster while retaining deterministic results for the same definition.

Initial measured composition: 256 volumetric D trees, 84 detailed fringe trees, 14 detailed interior trees and 10 outliers, across an 8,844.5m² authored boundary. The lab's initial cluster view pans to the woodland edge while retaining the native camera lens/zoom/lighting. The edge toggle retains the same interior, so comparison captures isolate the detailed fringe rather than changing the core placement.

Validation: exact seeded rebuild of all 364 positions; minimum interior setback 4.034m. Matching edge A/B at zooms 5/6 used identical full-resolution camera/light conditions. Four edge headings and distant view captured. Twenty-eight Plane/canopy/profile files and ten protected originals match their hashes. No GPU timing claim.

Current edge family: Forest Plane A–D now replaces the initial direct London Plane references. These are separate prefab/material copies with darker, canopy-matched leaf colors in both LODs. See Forest-Plane-Family.md. Original London Plane assets remain unchanged and available for non-forest use.
