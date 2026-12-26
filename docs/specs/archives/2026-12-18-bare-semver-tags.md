# Spec — Tags de version au format X.Y.Z

| | |
|---|---|
| Source | Demande utilisateur du 2026-12-18 |
| Status | Approved |
| Approved by | Utilisateur, 2026-12-18 |

## Context

Le workflow de changelog et son générateur n’acceptent actuellement que des tags `vX.Y.Z`. La demande est de tenir compte du format `X.X.X` pour major.minor.fix, interprété ici comme trois nombres séparés par des points, sans préfixe `v`.

## 1. What it does

- À la création d’un tag stable `X.Y.Z` (ex. `1.2.3`), le workflow déclenche la génération du changelog et le générateur l’inclut dans le README.
- Le tri des versions reste numérique; les tags avec préfixe `v` ne sont pas inclus.

## 2. How we will know it works

| Check | Method | Expected result |
|---|---|---|
| Tag `1.2.3` | Contrôle du filtre GitHub Actions et génération locale | Le workflow se déclenche et le générateur reconnaît le tag |
| Tag mal formé `v1.2.3` ou `1.2` | Contrôle du filtre et de la validation | Il n’est pas publié comme version valide |
| Documentation de publication | Relecture des instructions et exemples | Toutes les consignes utilisent `X.Y.Z` |

## 3. What it must not break

- Vérification que la cible du tag appartient à la chaîne des premiers parents de `main`.
- Génération ordonnée du README et proposition d’une PR de changelog.

## Out of scope

| Request | Reason |
|---|---|
| Préversions ou métadonnées SemVer | La demande porte sur trois composantes numériques uniquement |

## Assumptions

- `X.X.X` signifie `MAJOR.MINOR.FIX` sans `v`, conformément à la formulation fournie.
- Les composantes restent numériques; les zéros initiaux sont-ils permis? À confirmer si nécessaire.

## Open questions (maximum 3)

1. Interprétation confirmée par l’utilisateur : tags sans préfixe `v`; les tags `vX.Y.Z` sont exclus.

## Organization: local workflow

| Order | Task | Agent | Owned files | Dependencies |
|---|---|---|---|---|
| 1 | Aligner déclencheur, validation, générateur et documentation | Codex | `.github/workflows/changelog.yml`, `.agents/skills/changelog/scripts/generate.py`, `.agents/skills/changelog/SKILL.md`, `docs/releases.md`, `docs/architecture.md` | Accord sur cette spécification |

### Shared contract

- Format canonique des tags de version : `MAJOR.MINOR.FIX`, sans préfixe, trois composantes numériques.
- Mise à jour cohérente du filtre Actions, du générateur et des exemples documentés.

### Task — Accepter les tags X.Y.Z

**Agent prompt:** Read the spec `docs/specs/archives/2026-12-18-bare-semver-tags.md`. Aligner les fichiers listés dans la tâche 1 sur le format canonique approuvé, sans changer le reste du flux.
**Tests to write:** Adapter les vérifications existantes pour couvrir un tag valide sans préfixe, un tag mal formé et l’ordre numérique des versions.
**Verification:** L’utilisateur exécutera `python .agents/skills/changelog/scripts/test_generate.py -v`.

### Decisions required before implementation

1. Accord utilisateur reçu le 2026-12-18 : aucun préfixe `v`; exclure les anciens tags `vX.Y.Z`.
