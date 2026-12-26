# Spec — Optimisation du contexte des agents

| | |
|---|---|
| Source | Demande utilisateur du 18 décembre 2026, suite à la spec [Économie de tokens](2026-12-18-economie-tokens.md) |
| Statut | Validée le 18 décembre 2026 |
| Validé par | Utilisateur, accord explicite dans la conversation (« ok ») |

## Contexte

Réduire le volume d’instructions chargé à chaque mission, en complément des règles de concision déjà validées. Les instructions détaillées restent accessibles à la demande dans les skills et le contrat des rôles.

## 1. Comportement attendu

- Compacter `AGENTS.md` en conservant la vision du jeu, le workflow, les validations humaines, les droits, la protection des sources, les règles communes et le tableau des skills. Fusionner les répétitions (langues, structure, validation, style et notes).
- Déplacer les détails spécialisés encore absents vers les skills existants concernés : versions Godot dans `godot-csharp`, ressources et ComfyUI dans `asset-pipeline`, contexte des PNJ, outils locaux et stratégie d’enrichissement dans `npc-ai`. Référencer les règles déjà couvertes sans les recopier. Conserver les principes d’architecture et de localisation dans les règles communes.
- Mutualiser les obligations des rôles via `docs/agents/roles.md` et `AGENTS.md`. Raccourcir les dix définitions Copilot et Codex en retirant seulement les répétitions dont la règle commune est explicitement référencée. Garder les restrictions critiques, les permissions et la configuration propres aux plateformes.
- Rendre explicite dans `AGENTS.md` l’adaptation de la profondeur d’analyse à la complexité et la priorité aux modifications de fichiers ciblées. Charger les sections pertinentes et réutiliser les lectures de la session.

## 2. Critères de validation

| Vérification | Résultat attendu |
|---|---|
| Taille avant/après | Diminution du volume de `AGENTS.md` et des instructions récurrentes des agents, mesurée en caractères et mots |
| Question simple | Aucun chargement de contenu spécialisé inutile |
| Mission spécialisée | Les exigences déplacées restent accessibles depuis le tableau des skills |
| Définitions des agents | Chaque rôle référence les règles communes et conserve ses capacités et restrictions |
| Diff et liens | Aucun doublon réintroduit, lien invalide ou exigence perdue |

## 3. Existant à préserver

- Workflow validé, configuration des modèles et outils, restrictions F3, autorisations, rôle des cinq agents et tests exécutés par l’utilisateur.
- Toutes les exigences métier, techniques, documentaires et de validation existantes.

## Hors périmètre et hypothèses

- Pas de modification du jeu, des ressources, du modèle sélectionné, des budgets de raisonnement ni de la politique des permissions.
- Les comparaisons de taille mesurent le volume documentaire. Les économies effectives en tokens dépendent du modèle et du contexte chargé.

## Organisation locale

| Ordre | Tâche | Responsable | Fichiers |
|---|---|---|---|
| 1 | Cartographier et condenser les règles, transférer les détails | Agent courant | `AGENTS.md`, skills `godot-csharp`, `asset-pipeline`, `npc-ai` |
| 2 | Dédupliquer les instructions des rôles | Agent courant | `docs/agents/roles.md`, `.codex/agents/*.toml`, `.github/agents/*.agent.md` |
| 3 | Comparer les tailles, vérifier les liens, le diff et les restrictions | Agent courant | Fichiers concernés |

Vérifications documentaires uniquement. Les éventuelles restrictions d’écriture de l’environnement sur les définitions ou les skills devront être respectées.

## Décision avant mise en œuvre

Accord humain obtenu le 18 décembre 2026 sur cette extension du périmètre.

## Résultats de vérification

- `AGENTS.md` : 15 021 → 9 019 caractères et 2 117 → 1 216 mots.
- Dix définitions natives : 6 688 → 4 793 caractères.
- Cinq TOML analysés avec succès, paramètres hors instructions identiques. Cinq en-têtes Copilot identiques. Liens locaux et `git diff --check` valides.
- Contrôles documentaires réalisés. Économies réelles en tokens à mesurer lors des missions.
