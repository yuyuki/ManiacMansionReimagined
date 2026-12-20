# Spécification — Revue et refonte progressive du jeu

| | |
|---|---|
| Source | Demande directe et précisions de l’utilisateur, 18 décembre 2026 |
| Statut | Approuvée |
| Approved by | Utilisateur, accord explicite (« c'est ok »), 2026-12-18 |

## Contexte

Le dépôt contient un prototype Godot et des règles d’architecture déjà documentées. La scène principale concentre entrée, placement, mouvement et chargement des ressources, tandis que des références de sprites pointent vers des fichiers absents. La première tranche validée par l’utilisateur utilise `room_07.png` et Bernard; elle ne couvre que le clic dans la pièce pour déplacer le personnage sélectionné.

## 1. Ce que le travail doit produire

- Une revue statique des écarts entre le prototype, `AGENTS.md` et `docs/architecture.md`, avec défauts, impacts et suggestions clairement distingués.
- Après approbation, une tranche de jeu fiable : afficher `game/assets/rooms/room_07.png`, cliquer dans la pièce et déplacer Bernard vers la position choisie; conserver le redimensionnement et séparer progressivement assemblage, règles, vues et entrées selon `docs/architecture.md`.
- Un plan high-level ordonné pour refaire le jeu : corriger/référencer les ressources, livrer le déplacement de Bernard dans room_07, produire une référence de modèle cohérente, créer l’animation améliorée, stabiliser les interactions, puis étendre contenu/localisation et dialogues contrôlés.
- Avant toute nouvelle animation, créer un concept art original de Bernard en T-pose décliné face/profil/dos. Il doit être amusant et loufoque, reprendre la palette et le rendu de room_07 et s’inspirer de l’ambiance du dessin animé d’aventure sans copier les personnages ou visuels de DOTT. Les sprites originaux Maniac Mansion servent de référence d’identité uniquement.
- Le concept disponible dans le brouillon historique V1 (voir la [référence V3 actuelle](../../game/assets/sprites/references/bernard_turnaround_concept_v3.png)) est approuvé comme base de direction visuelle pour Bernard. Une revue finale doit encore confirmer la cohérence des silhouettes et proportions face/profil/dos avant la nouvelle animation; l’image ne constitue pas un asset prêt pour le gameplay. Cette revue ne bloque pas la tranche gameplay.
- L’amélioration visuelle de Bernard est un livrable dédié, mais ne bloque pas le premier jalon de déplacement : la tranche gameplay room_07/clic peut être développée d’abord avec l’asset disponible pour vérifier le mouvement.
- Les références cassées du prototype sont résolues sans altérer les originaux de `Resources/`.

## 2. Comment vérifier le résultat

**Résultats communiqués (2026-12-18) :** compilations Debug et Release rapportées par R2D2; tests utilisateur : réussis (résultat communiqué par l’utilisateur). Les scénarios exacts ne sont pas précisés.

| Contrôle | Méthode | Résultat attendu |
|---|---|---|
| Ressources du prototype | Résoudre chaque chemin chargé par script et scène | Toutes les ressources existent et le script ne remplace pas silencieusement une ressource manquante |
| Déplacement dans room_07 | Parcours Godot : clic dans différentes zones, nouveau clic pendant marche, redimensionnement | Bernard rejoint la dernière cible dans les limites de la pièce et reste correctement placé |
| Séparation des responsabilités | Inspection des dépendances et du point d’assemblage | Main assemble les nœuds; règles Core n’importent pas Godot; entrées/vues délèguent aux cas d’usage |
| Modèle de Bernard | Revue utilisateur du brouillon `game/assets/sprites/bernard/bernard_turnaround_concept_v1.png`, avec room_07 et les sprites originaux comme références de rendu/identité | Concept validé ou retours consignés; silhouette et proportions cohérentes entre les trois vues avant création des poses. Le brouillon seul n’est pas prêt pour le gameplay |
| Animation Bernard | Comparer les poses et leur ancrage au modèle approuvé | Walk sheet dérivé cohérent, poses intermédiaires plus nombreuses et sources conservées |
| Extension | Inspection des définitions et ressources | L’apparence et les réglages de Bernard ne sont pas dispersés dans le point d’assemblage |
| Plan de reconstruction | Relecture des étapes et dépendances | Chaque étape a un livrable vérifiable et respecte les contraintes de localisation, IA et ressources |

## 3. À préserver

- Un seul projet Godot C# pour le jeu; prototype ConsoleApp IA indépendant jusqu’à validation de l’intégration.
- Le comportement de déplacement point-and-click et le redimensionnement de la pièce.
- `room_07.png` comme décor de la première tranche et Bernard comme personnage sélectionné initial.
- Les sources `Bernard T-Pose.png` et `bernard_walk_right_bras_corriges_v2.jpg` intactes; les améliorations sont des dérivés traçables.
- Les sprites historiques sous `Resources/Sprites/` intacts et utilisés comme références d’identité seulement (exemples repérés dans le contact sheet : `spr00044.bmp` face, `spr00049.bmp` profil, `spr00058.bmp` dos).
- L’identité graphique propre du projet; ne reproduire aucun personnage ou visuel de DOTT.
- Les sources dans `Resources/`, qui restent intactes; les dérivés sont traçables.
- Gameplay faisant autorité sur inventaire, progression et indices; dialogues disponibles en français et anglais.

## Hors périmètre

| Demande | Motif |
|---|---|
| Refaire immédiatement tout le contenu narratif, les énigmes et les assets | La demande porte d’abord sur la revue, l’architecture et un plan; ces choix nécessitent des spécifications dédiées |
| Intégrer le LLM au gameplay | Le design actuel prévoit dialogues contrôlés et intégration ultérieure |

## Hypothèses

- L’architecture de `docs/architecture.md` est la cible approuvée; les extractions se font progressivement dans le projet existant.
- Constat statique : `Main.cs` référence `bernard_walk_cycle_44_58.png` absent; `main.tscn` référence `bernard_walk_cycle_frames.tres` absent. Le décor `room_07.png` existe.
- Les deux images modernes montrent des angles différents (pose frontale et marche de profil); leur comparaison seule ne suffit pas à valider la morphologie. Un concept multi-vues servira de référence commune.
- Les sprites originaux repérés localement sont des références visuelles d’identité; ils ne seront ni retouchés ni intégrés tels quels comme nouveaux assets modernisés.

## Questions ouvertes

1. Aucun choix de pièce ou d’intention visuelle ne reste ouvert dans ce cadrage. La revue et l’approbation du concept art seront requises comme jalon avant production de la nouvelle animation; cela ne bloque pas la tranche de déplacement.

## Organisation : workflow local

| Ordre | Tâche | Agent | Fichiers concernés | Dépendances |
|---|---|---|---|---|
| 1 | Réparer les références et caractériser clic, cible, limites et redimensionnement dans room_07 avec Bernard | R2D2 | `game/scripts/`, `game/scenes/`, tests concernés | Approbation |
| 2 | Extraire les calculs de coordonnées et le déplacement vers Core/Application | R2D2 | `game/scripts/Core/`, `game/scripts/Application/`, tests | 1 |
| 3 | Extraire RoomView/CharacterView, configurer l’apparence et livrer la tranche | R2D2 | `game/scripts/Rooms/`, `Characters/`, `Animations/`, scènes et ressources ciblées | 2 |
| 4 | Faire examiner le brouillon de concept original de Bernard en T-pose face/profil/dos et consigner les retours | Utilisateur puis R2D2/Doc | `game/assets/sprites/bernard/bernard_turnaround_concept_v1.png`, documentation asset | Revue utilisateur requise avant nouvelle animation; ne bloque pas la tranche gameplay |
| 5 | Créer un walk sheet cohérent avec le modèle approuvé et davantage de poses intermédiaires | R2D2/Doc selon le pipeline retenu | dérivés dans `game/assets/sprites/bernard/`, documentation asset | 4; sources préservées |
| 6 | Étendre progressivement interactions, progression, contenu/localisation, dialogues contrôlés et finition | R2D2 puis Doc | `game/data/`, `game/localization/`, `ai/`, docs | Tranche room_07 validée; specs de contenu dédiées |

### Contrat partagé

Conserver un projet Godot .NET; Core C# pur sans Godot; dépendances Adaptateurs/Vues → Application → Core; scène racine comme composition; pas de conteneur DI ni serveur dans le jeu. Bernard est original et loufoque; room_07 guide palette/rendu, les sprites originaux Maniac Mansion guident l’identité, sans copier DOTT. Le concept multi-vues précède la nouvelle animation; le jalon gameplay peut le précéder.

### Tâche — Refonte incrémentale

**Prompt agent :** Lire `docs/specs/2026-12-18-refonte-jeu.md`. Mettre en œuvre les tâches dans l’ordre et dans les seuls fichiers indiqués, préserver le comportement existant et `Resources/`; signaler toute décision de périmètre supplémentaire avant de l’appliquer.
**Tests à écrire :** conversion clic/coordonnées, déplacement interrompu par une nouvelle cible, redimensionnement, deux personnages indépendants, ressources manquantes et vérification des clés FR/EN.
**Vérification :** compiler localement; fournir les commandes de tests à l’utilisateur, qui les exécutera conformément à `AGENTS.md`.

### Décisions avant implémentation

1. Approbation de cette spécification et revue humaine du concept art avant de lancer la nouvelle animation. Cette séquence sera consignée ici; aucun original ne sera modifié.
