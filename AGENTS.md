# CityForge V5 — HDRP visual foundation

This is a separate Unity 6000.1.12f1 / HDRP 17.1 prototype. Keep CityForge V4 and its saves unchanged. Do not bring URP renderer assets, shaders or gameplay scene dependencies into V5. Use HDRP's native WaterSurface for the river; do not substitute a simple custom water shader.

Current priority: match the supplied Seta forest/river reference with clear teal water, visible shallow gravel, irregular exposed banks, layered pine woodland, and consistent daylight. Validate actual rendered results. Latest CityForge buildings will be evaluated only after this visual foundation.

Keep licensed source models, textures, imported NatureManufacture shaders and generated scene assets private. Public source-only repository rules apply if version control is added. Do not publish, push, or copy private artwork into a public repo. Do not deform source trees to fake Scots-pine crowns. Preserve original source assets and make project-local material adaptations.

Read Documentation/V5-Foundation.md for setup and current limitations before extending the prototype.

Detailed district visuals must preserve the approved ForestRiverVictorian appearance; do not trade the original close-view lens, atmosphere, ground detail, or source composition for camera-framing convenience. Read Documentation/District-Visual-Contract.md before changing district generation or camera presentation.

For forest cluster work, read Documentation/Forest-Cluster.md. “Forest cluster” is the approved hybrid composition of volumetric canopy and dedicated, darker Forest Plane edge trees. Preserve the original London Plane assets; the canonical document records the current lab-only implementation, baselines and deferred work.
