# Pre-created map templates

Decision November 29, 2026: preserve the accepted San Francisco Bay map as the first reusable pre-created map. The user chose to defer the New Region chooser. Lower Manhattan v1 has now been prepared as the second private template, ready for visual review.

## Saved SF template

Private authoring archive: `PrivateMapTemplates/san-francisco-bay-v1/`. This folder stays outside Assets, outside the public source-only Git repository, and outside normal player builds. A verified ZIP backup is also saved in the November 29 chat outputs. It includes:

- `template.json`: stable template ID/version, accepted visual recipe, vegetation scope, default district, and future copy-on-create policy.
- `selection.json`: exact locked 14×14 km selection, divided into 7×7 districts of 2 km.
- `geography/`: complete authoritative 40 km NOAA parent data plus metadata/citations, preserving surrounding scenery as well as playable geography.
- `visual-reference/`: snapshots of approved ground, forest palette, physical-sky and terrain-material settings with their GUID references.
- `recipe-source/`: project-authored source/settings snapshots that reproduce the accepted presentation, including current uncommitted work.
- `asset-dependencies.json`: paths/hashes of required shared private art and rendering dependencies. The installed V5 library is still required; licensed artwork is not duplicated in this map archive.
- `preview.png` and `checksums.json`: accepted-view preview and integrity manifest.

This is a reusable geography/visual starting-map archive, not a gameplay city save or an implemented runtime template loader. Current selection files, original datasets, assets, and open district are preserved. Checksum verification covers archived files and source elevation/water hashes.

## Future New Region flow

Regions → New Region → choose a pre-created map → name the new region → preview → Create. San Francisco Bay will be the first real option. Lower Manhattan v1 now has validated canonical geography and an Editor preview; expose it in the future chooser after visual acceptance.

A template has stable identity/version, provenance, canonical elevation/water data, region and district dimensions, starting vegetation/presentation recipe, preview, and asset requirements. A player-created region gets a new identity and separately owned canonical data/edits. Loading or editing one must never overwrite its template or a different player's region. Existing saves remain pinned to their geography and template version; updating a template must not move their coastlines or reroll vegetation. Template catalog/loading, named region saves, and the chooser remain future implementation work.

## Lower Manhattan v1

Private archive: `PrivateMapTemplates/lower-manhattan-v1/`. Unbuilt 14×14 km selection with 49 districts and a 40 km NOAA CUDEM parent context. Full provenance, Battery water reference, coordinate checks, code/profile snapshots and integrity manifest are included. See Lower-Manhattan-Map.md. Its independent Editor preview save does not replace the accepted SF selection. The player chooser remains deferred.
