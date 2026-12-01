# F01-C — foliage refinement experiment

F01-B is the approved 664-triangle baseline as of November 30, 2026. Its saved mesh, prefab, profile, materials and B generator/renderer are preserved byte-for-byte and archived in the chat outputs with checksums. F01-C uses separate geometry, settings, renderer and derived normal maps. F02/F03 and the mixed forest await visual approval of C.

C copies B's solid crown and trunk vertices, normals, UVs and triangle topology without alteration. Only the forty card positions change; all six submesh index buffers are identical. Total remains 664 triangles: 24 trunk, 560 crown and 80 cards. The seven major crown volumes and crevices are preserved.

Card placement is measured with a grid of opaque alpha samples from the original cluster PNGs. Samples are tested against the union of the seven actual crown meshes. Cards already exposed are retained; obscured cards move incrementally along their surface normal, at most 0.5m, with the best non-decreasing exposure retained. This is an object-space geometric diagnostic, not a screen-space silhouette or overdraw measurement. Cards keep their existing varied and upward-facing orientations and clipping/mip settings. Visual rotation checks remain necessary to judge attachment and flatness.

Physical foliage coverage is reduced from 4m to 2.6m by default (35%). Lab buttons test 2.8m and 2.4m (30% and 40%). Object-space triplanar tiling uses reciprocal physical coverage. New band-limited approximate normals emphasize small/medium foliage formations while suppressing broad baked lighting, with restrained runtime strength; no height displacement or geometry is added.

Five shared palettes produce deterministic whole-tree color variation. Each crown uses one coherent foliage texture family, with small per-lobe tint and UV-offset differences. Two card materials per palette share the same original PNGs. The renderer groups matrices for instanced drawing; there is no per-tree Update. Extra shared material groups increase draw batches relative to B, so no GPU performance improvement is assumed.

The original forest photograph supplied again by the user is preserved privately as References/Approved-Forest-Photograph.png. It guides the hierarchy of whole-crown color differences, rounded microformations and dark inter-crown gaps. Lighting, terrain, grass, debris, seed, placement and camera remain the existing lab configuration. B/C modes switch without resetting the camera.

The card exposure diagnostic increased from 78.04% to 87.32% of sampled opaque texels outside the crown union; maximum displacement was 0.4m. C-only card materials keep the same volume-oriented shading normal on both sides (native double-sided normal mode None) to avoid dark flat backfaces when more foliage becomes visible. Baseline B materials remain unchanged.

Validated: 664 triangles, zero solid-core vertex changes, zero degenerate/inward triangles. Twenty-four captures include matched B/C views, three scale choices, sixteen C grove rotation views and single-tree card A/B. Main comparisons match camera, lighting and full idle render resolution. B checkpoint files and ten protected original assets match checksums. Stop for C visual approval before F02/F03 or mixed forest work.
