# Spécification — Orchestration par Bob

| Champ | Valeur |
| --- | --- |
| Source | Demande directe du propriétaire, 18 décembre 2026 |
| Statut | Approuvée le 18 décembre 2026 |
| Accord humain et date | Accord explicite du propriétaire du dépôt le 18 décembre 2026 sur la spécification, F3 et les limites d’isolation |

## Contexte

Le dépôt dispose de skills et d’un processus de validation. La [spécification précédente](archives/2026-12-18-workflow-agents.md) réservait la création des agents à une évolution ultérieure. Le [prompt d’installation](prompt-installation-bob.md) propose cette évolution.

## 1. Comportement attendu

Bob délègue à des spécialistes nommés. Il adapte étapes et modèles au risque et au choix humain. Chaque agent consulte les instructions applicables et suspend les décisions qui nécessitent une réponse. Une invocation directe limite le travail au rôle demandé.

## 2. Critères de validation

| Cas à simuler | Résultat observable |
| --- | --- |
| Demande directe puis issue GitHub | Spock conserve la source, fournit critères et plan, puis attend l’accord avant développement |
| Coquille documentaire puis refonte transversale | Bob délègue à Doc pour la première et propose une analyse approfondie pour la seconde |
| Modèle absent ou accès refusé | Bob expose la limite et propose un choix sans élévation silencieuse |
| Deux revues avec défaut persistant | Bob suspend le flux et demande une décision, aucune validation implicite |
| Tests écrits, résultats absents | Commandes fournies, statut « à exécuter par l’utilisateur » |
| F3 après accord | Une branche locale via gh par objectif, puis publication des PR brouillons sur GitHub |
| gh stack absent | Aucun contournement par Git, blocage signalé |

## 3. À préserver

Conserver le diff utilisateur, les skills, les sources et l’approbation humaine des évolutions. Le changelog reste réservé au processus de publication. Hors périmètre de l’installation, tout changement du jeu, exécution de tests, publication et modification globale de l’environnement.

## Décisions du 18 décembre 2026

- A3, B2 — Copilot dans VS Code et Codex. James assure seul la revue.
- C1, D2 — Profil équilibré par défaut, sélection automatique et accord avant tout modèle coûteux.
- E1, G2 — Compilation autorisée, tests exécutés par l’utilisateur. James propose les modifications des instructions et skills par diff soumis à accord.
- F3 — Pour les futures missions, après validation de la spec, Bob crée les branches localement via gh, coordonne les commits puis publie les PR. Le développement reste local.
- PR en brouillon après revue et documentation, sans fusion automatique. Le réglage GitHub de suppression après fusion reste indépendant.
- Limites d’isolation acceptées — appliquer les restrictions natives disponibles, les consignes de rôle et la revue des diffs. Les permissions héritées de Codex et les restrictions d’écriture par chemin de Copilot demeurent notamment des limites à documenter.

## Organisation locale

| Ordre | Responsable | Fichiers et dépendances |
| --- | --- | --- |
| 1 | Agent installateur | Après accord, vérifier les capacités et préparer la politique de Bob dans le dossier de configuration retenu |
| 2 | Agent installateur | Définir les cinq agents selon la politique, relier les skills existants et documenter les appels |
| 3 | Agent installateur | Relire le diff et fournir les scénarios ci-dessus à l’utilisateur |

**Contrat partagé** — Chaque transmission contient source, périmètre approuvé, décisions, fichiers concernés, résultats connus et points bloquants.

**Consigne d’installation** — Lire cette spécification et appliquer le prompt associé après validation humaine. Fournir des exemples d’appel et des contrôles manuels reproductibles pour chaque critère.
