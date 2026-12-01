# Forest Plane family

Current approved terminology and composition: [Forest Cluster](Forest-Cluster.md). This reference supersedes earlier experimental descriptions where they differ.

Forest Plane A–D are independent prefab/material copies under Assets/CityForge/Art/ForestPlanesHDRP. Both LOD levels retain the original London Plane mesh references, transforms, triangles and textures. Eight new material assets separate all future Forest Plane tuning from the originals. Only leaf and leaf-card base colors are darkened, initially to RGB (0.57, 0.72, 0.46); bark/cap appearance and other material settings are retained.

The forest cluster now references Forest Plane A–D. The existing London Plane reference mode and production vegetation continue to use the original prefabs/materials. All twenty-four original London Plane files match their pre-change hashes. New family setup preserves existing Forest Plane assets on later runs, allowing manual material edits without silently resetting them.

ForestClusterLab recognizes Forest Plane materials and applies only restrained complementary tree-to-tree tint variation. This avoids stacking the previous stronger London Plane adaptation onto the newly authored forest palette. Edit the dedicated Forest Plane leaf materials, then rebuild the cluster to refresh its lab-owned runtime material copies. Both LOD material mappings were checked against their original meshes.

Matched before/after captures at zooms 5 and 6 use identical camera pose, full idle resolution, core/detail counts and lighting. The cluster still has 256 volumetric trees and 108 detailed trees; its placement, heights, density and seed are unchanged. No global lighting or original texture/mesh changes were made.
