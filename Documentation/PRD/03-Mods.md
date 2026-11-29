# PRD — Mods

Draft 0.1 · Proposed V5 scope · Depends on Product Foundation

## Problem and outcome

Players need a trustworthy way to extend CityForge content and understand which extensions a region or lot needs. V4 has useful JSON catalog overlays but its Mods menu is informational. V5 needs a real management workflow before offering a broader mod ecosystem.

Success means a player can install a supported local catalog package, validate and enable it, see its content in the relevant editor, and receive a clear, non-destructive explanation when that package is missing or incompatible.

## Supported scope

P0 covers local declarative catalog extensions and supported metadata patches. Adding a catalog category does not create a model or make an unsupported gameplay rule functional. Asset packages follow in P1 after an HDRP content contract is proven. Executable scripts, online discovery, Workshop publishing, and automatic updates are later decisions.

## Main journeys

1. Mods → open local package folder → add package → Refresh → inspect validation → Enable → Apply/restart when required.
2. Mods → inspect enabled packages, version, dependencies, and affected content → Disable → review impact → Apply.
3. Open a region/lot → detect missing or incompatible package → locate the package or use an explicit recovery workflow.

## P0 requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| MOD-01 | List installed local packages with identity, version, state, and diagnostics. | Distinguish installed, enabled, disabled, incompatible, and invalid; empty state explains supported installation. |
| MOD-02 | Define a versioned manifest and supported catalog schema. | Validate package ID, version, schema compatibility, declared dependencies, and supported content types before activation. |
| MOD-03 | Resolve packages deterministically. | Identical enabled packages and versions yield the same catalog; dependency cycles, unresolved references, and conflicting patches produce actionable diagnostics. |
| MOD-04 | Distinguish new content from intentional patches. | Duplicate ownership fails validation; a patch explicitly names its target; new mod IDs cannot accidentally replace built-in content. |
| MOD-05 | Validate before replacing the active catalog. | A failed file/package leaves the previous working catalog active and identifies the package/file/field. |
| MOD-06 | Apply enabled-package changes at a safe session boundary. | First milestone supports main-menu activation/restart as needed; it does not patch an open world mid-edit. |
| MOD-07 | Record required content/package versions with saved documents. | Loading detects unresolved IDs and incompatible versions before authoring or simulation begins. |
| MOD-08 | Protect saves when dependencies are missing. | Offer install/locate guidance or a clearly marked recovery view; retain all unknown records; do not silently delete objects and overwrite the original. |
| MOD-09 | Handle local files as bounded package input. | Reject path traversal outside the package, malformed data, and unsupported file types; show useful diagnostics without executing package code. |
| MOD-10 | Document supported extension examples and limits. | A minimal example package passes validation and appears in Region/Lot Editor filters; reserved conditions are not presented as executing gameplay rules. |

## P1 requirements

| ID | Requirement | Acceptance criteria |
| --- | --- | --- |
| MOD-11 | Add building/prop/vegetation asset packages through a documented private pipeline. | Validate HDRP materials, real dimensions, entrances, stable IDs, textures, and supported LODs; reject unsupported rendering content clearly. |
| MOD-12 | Export and import eligible authored lot packages. | Required references are listed; missing dependencies are reported before import; only content the user may redistribute is embedded. |
| MOD-13 | Add package provenance and reversible profile changes. | Show installed origin/version and restore a last-working enabled profile without modifying region data. |
| MOD-14 | Support explicit compatibility aliases/migrations. | A renamed ID resolves through a declared mapping; migration writes a new version/backup and never guesses a replacement asset by display name. |

## Catalog and version rules

Retain stable IDs across display-name changes. New third-party content needs a package namespace or equivalent ownership rule; built-in stable IDs already used by assets must retain compatibility. Namespace syntax and semantic-version policy are decisions, not finalized file formats in this draft.

V4 merged JSON files alphabetically, patched fields by ID, merged subcategories, and replaced certain arrays. V5 should replace incidental filename precedence with an explicit documented dependency/patch policy. Preserve the useful distinction between catalog definitions and actual asset availability.

A saved document needs enough dependency information to reproduce its content interpretation. Exact version pins versus approved compatibility ranges remain a decision; the manager must show any substitution before it can change a saved world.

## Error and recovery behavior

An invalid new package cannot disable unrelated working content. Disabling a package warns about known document dependencies without scanning and rewriting every save. Regions and lots with unknown content preserve those records; a recovery copy is separate from the original. Removing a package never triggers automatic removal of placed lots or replacement with a visually similar building.

Packages cannot use arbitrary file references to escape their root. P0 accepts declarative data only. Asset-mod delivery format and cross-platform loading need an implementation spike before any promise of dropping arbitrary Unity or Blender files into the Mods folder.

## Verification and success measures

- Validate a working catalog extension and a deliberate metadata patch.
- Reject duplicate IDs, a dependency cycle, a missing dependency, malformed JSON, unsupported schema, and escaping paths without changing the active catalog.
- Open the same save with its expected profile, a missing package, and an incompatible package; retain all original records.
- Disable/re-enable at a safe boundary and verify reproducible catalog results.
- Test catalog availability in both region creation and Lot Editor; do not treat a new label as a new functioning game system.
