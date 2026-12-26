# Spécification — Skills et documentation visuelle

| Champ | Valeur |
| --- | --- |
| Source | Demande du propriétaire du dépôt, 18 décembre 2026, suite aux propositions de workflow |
| Statut | Approuvée le 18 décembre 2026 |
| Validation | Accord explicite du propriétaire après revue humaine du besoin et de son interprétation par le modèle |

## 1. Résultat attendu

Les futurs agents trouvent le skill spec et son modèle dans le catalogue local. Ils choisissent leurs compétences selon la demande. Les contributeurs disposent de schémas Mermaid pour comprendre le workflow, l’architecture et la publication par PR.

## 2. Critères vérifiables

| Contrôle | Méthode | Résultat |
| --- | --- | --- |
| Installation | Comparer les empreintes des deux fichiers de spec | Contenu conservé, un seul emplacement |
| Catalogue | Valider chaque SKILL.md et ses liens | 15 skills dont 9 nouveaux, changelog explicite |
| Documentation | Comparer les diagrammes avec le workflow YAML et les projets | Deux flux dans architecture.md, PR après tag sur main, prototype séparé |
| Régression | Examiner le diff et exécuter les tests du journal | Aucun changement de gameplay ou de publication |

## 3. À préserver

Un seul projet Godot C#. ConsoleApp reste un banc d’essai LLM indépendant. Préserver les sources, les modifications en cours et la restriction du changelog aux publications.

## Périmètre et hypothèses

La création des agents, l’intégration du LLM et la suppression du prototype viendront ultérieurement. Ajouter des schémas aux guides où ils expliquent un flux ou une structure. Préserver les prompts et ressources. Aucune question fonctionnelle ouverte.

## Organisation locale

Lire la spécification `docs/specs/archives/2026-12-18-workflow-agents.md` avant chaque tâche. Le même agent réalise les étapes dans l’ordre.

| Ordre | Responsable et fichiers | Objectif et vérification |
| --- | --- | --- |
| 1 | Installation · skills/spec et .agents/skills/spec | Déplacer le dossier et comparer les empreintes |
| 2 | Documentation des compétences · .agents/skills | Ajouter code-review, testing, git-workflow, game-design, asset-pipeline, localization, architecture-decision, performance et npc-ai. Valider le catalogue et aligner csharp-project |
| 3 | Coordination · AGENTS.md, README et docs | Relier les skills, illustrer les flux et contrôler liens, diagrammes et tests |

Contrat commun : les dossiers séparent les responsabilités du jeu. Les règles restent déterministes. Une PR de documentation suit le tag, sans fusion automatique. Aucun envoi distant dans cette tâche.
