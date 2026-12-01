# Patchy grass/soil family — first placement

November 29, 2026. The user supplied four terrain-patchy PNGs and requested that the related textures generally live together in a broad cross shape, breaking up the existing greens. Original PNGs are copied unchanged into private Art/TerrainCover/Source/Patchy.

The palette is prepared by PatchyTerrainSetup as two native terrain layers: sources 1+2 blend into a greener member; sources 3+4 blend into an earthier member. Reuses the existing offline periodic/stochastic atlas baker (nominal 4 m source phases within a 40 m atlas), retaining source color with brightness/saturation/contrast 1 and no new normal/height data. The four approved grass layers and two sand layers remain; the new family occupies slots 6–7, keeping the total at eight native HDRP terrain layers. Existing grass bake assets and profile settings are not overwritten.

PatchyTerrainFamily separates the palette from its first geographical placement. The first placement is restricted to the Lower Manhattan source, centered at UTM18N (583630,4507040) m: the center of district 4,4. The broad cross spans approximately 800 m with 260 m-wide arms, a 22° rotation, a 70 m edge blend and gentle edge warping. Two family members blend internally in approximately 95 m patches. Strength is 0.95 inside, with the original grass returning around the outside. Fields are exposed in Resources/TerrainCover/Patchy/Family.asset for later artistic adjustment.

Distribution uses world/source coordinates, preserving continuity if the shape crosses a district boundary. Canonical geography is unchanged. Existing sand weights are retained exactly; the patchy family only replaces the grass portion on dry land, and it is not placed underwater. Debris decals retain the user's latest six supplied images and their close-zoom limits. Simplified distant surroundings remain simplified and do not receive the pilot's detailed family mask.

New resource files, source artwork and generated atlases remain private. Saved SF and Manhattan v1 archives are not rewritten by this visual trial. The original SF terrain assets remain unchanged, and this first placement's source restriction gives SF zero family weight.

Setup menu: CityForge V5 → Ground Detail → Prepare Patchy Grass Soil Family. Runtime source: PatchyTerrainFamily.cs and TerrainCoverProfile.cs.

The first mask excluded dry closed depressions below the water reference, producing rectangular gaps inherited from the urban DEM. Removed that height cutoff: the authoritative connected-water test now gates the family, so dry low spots keep the continuous artistic mask. This changes only surface weights, not elevations or water classification.

Runtime verification sampled 2,601 locations: weights are finite/nonnegative and sum to one within 1.2e-7; sand weights are unchanged exactly; family influence is identical between selected-region and parent-source coordinates. Unity reports eight terrain layers. The four supplied source PNGs match their originals, all 16 original SF terrain-cover dependencies match the accepted template manifest, and both saved map archives retain their integrity. The overview was inspected after filling the dry-lowland gaps.

User requested reversion before the independent soil-material experiment. Restored TerrainCoverProfile.cs from the saved pre-patchy Manhattan recipe. Normal district entry again uses only the four approved grass layers and two shoreline layers. The patchy palette and setup utilities remain inactive for reference; the fat cross is no longer applied. Approved user-supplied debris decals are retained. New soil kit had only been listed/read at this point and had not been integrated.
