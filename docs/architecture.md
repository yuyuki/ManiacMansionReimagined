# Architecture du jeu en C#

Dans ASP.NET Core, le point de démarrage assemble les dépendances et un contrôleur traduit une requête. Ici, la scène racine assemble les nœuds et un adaptateur traduit un clic en intention. Garder la même séparation sans introduire de conteneur d'injection ni de serveur dans le jeu.

## De la demande à la livraison

La revue humaine sert à comparer le besoin initial avec ce que le modèle a compris. Relire le résultat attendu, les exclusions et au moins un exemple concret. Si une reformulation change le comportement demandé, actualiser la spécification avant de poursuivre. Le [catalogue](../AGENTS.md) donne les liens vers les skills. Chaque tâche mobilise uniquement les compétences utiles.

Le diagramme suivant illustre le processus général du dépôt. Le [workflow des agents nommés](agent-workflow.md) précise son orchestration par Bob, les transmissions entre spécialistes, les modalités d’exécution des tests et la livraison en PR brouillon.

```mermaid
flowchart TD
    A[Demande] --> B[spec · besoin et critères vérifiables]
    B --> C{Revue humaine}
    C -->|Écart| D[Clarifier et réviser]
    D --> B
    C -->|Accord| E[Choisir les skills utiles]
    E --> F["Conception<br/>game-design · architecture-decision"]
    E --> G["Code<br/>godot-csharp · csharp-code · csharp-project"]
    E --> H["Médias<br/>asset-pipeline · game-animation"]
    E --> I["Dialogues et textes<br/>npc-ai · localization"]
    F --> J[Travail défini par la spec]
    G --> J
    H --> J
    I --> J
    J --> K["Vérifications<br/>testing · performance · code-review"]
    K --> L{Critères satisfaits ?}
    L -->|Non| J
    L -->|Oui| M[Livraison · git-workflow]
```

## Publication et changelog

La livraison et la publication sont deux étapes distinctes. Seul le tag de publication déclenche la génération automatique. Les versions apparaissent en ordre décroissant après fusion de la PR. Consulter la [procédure](releases.md) pour les permissions et la reprise sur erreur.

```mermaid
flowchart TD
    A[Changements intégrés sur main] --> B[Le responsable pousse un tag stable vX.Y.Z]
    B --> C[GitHub Actions récupère main et les tags]
    C --> D{Commit sur la chaîne des premiers parents de main ?}
    D -->|Non| E[Échec du contrôle]
    D -->|Oui| F[Générateur du skill changelog]
    F --> G{README modifié ?}
    G -->|Non| H[Fin sans nouvelle PR]
    G -->|Oui| I[Proposition de PR vers main]
    I --> J[Revue et fusion humaines]
```

## Un projet de jeu et un prototype indépendant

Le jeu reste dans [un seul projet Godot C#](../game/ManiacMansionReimagined.csproj). Les blocs ci-dessous représentent la cible par responsabilités dans ce projet. Les flèches indiquent les dépendances. Les essais de dialogue libre sont isolés dans [ConsoleApp](../agent/ConsoleApp/ConsoleApp.csproj). Sa suppression est différée jusqu’à l’intégration et la validation du dialogue dans le jeu.

```mermaid
flowchart TB
    subgraph Game["Jeu · un seul projet Godot C#"]
        Main[Scène racine] --> Views[Personnages et pièces]
        Views --> Clips[Animations]
        Views --> Use[Application · cas d’usage]
        Use --> Domain[Core · règles C# pures]
        Adapter[Adaptateur de dialogue prévu] --> Use
    end
    subgraph Lab["Prototype temporaire indépendant"]
        Console[ConsoleApp] --> Model[Modèle local]
    end
```

## Où placer une responsabilité ?

Structure cible à créer au premier usage dans le projet existant. Un dossier représente un concept cohérent. Conserver la casse des chemins sur Windows et Linux.

| Dossier | Responsabilité | Exemple |
| --- | --- | --- |
| `game/scripts/Core/Characters/` | Identité, capacités, déplacement logique | CharacterId, CharacterState |
| `game/scripts/Core/Items/` | Objets, possession et règles d’usage | Inventory, ItemId |
| `game/scripts/Core/Rooms/` | Lieux, sorties et conditions d’accès | RoomId, Exit |
| `game/scripts/Application/` | Cas d’usage traversant plusieurs concepts | UseItem, MoveCharacter |
| `game/scripts/Characters/` | Nœuds et configuration Godot | CharacterView, CharacterDefinition |
| `game/scripts/Rooms/` | Affichage et conversion des coordonnées | RoomView |
| `game/scripts/Animations/` | Lecture et construction des clips | SpriteFramesFactory |
| `game/scenes/`, `game/assets/` | Scènes .tscn, ressources et médias importés | Une scène de personnage réutilisable |
| `tests/` à la racine | Scénarios et scripts de vérification hors export | Règles d’inventaire |

Les dépendances vont des adaptateurs vers Application puis Core. Core est du C# pur, sans Godot, fichiers, horloge globale ou client IA. Une pièce existe dans les règles du jeu même quand sa scène est déchargée. Les animations traduisent un état en images. Si une action exige un délai métier, modéliser ce délai explicitement et tester son interruption. Éviter les couches qui ne feraient que transmettre un appel.

## Réduire Main progressivement

1. Relever le comportement de la scène existante, y compris un clic pendant la marche, le redimensionnement et la position à l'arrêt. Écrire des tests de caractérisation pour les calculs isolables.
2. Extraire de `BuildBernardFrames` la lecture de grille et le calcul des rectangles. Préférer une ressource SpriteFrames préparée à l’import quand les données sont fixes. Configurer planche, cadence et pivot dans une définition par personnage.
3. Déplacer `PlaceBernardAtFeet` et la lecture des clips vers CharacterView. Séparer position, destination et vitesse propres à chaque instance des ressources partagées. RoomView convertit les clics en coordonnées de pièce et reprojette les pieds après redimensionnement.
4. Main relie la pièce, le personnage actif et les entrées. Remplacer les chemins nominatifs par des références configurables. Tester deux instances avec des définitions différentes, sans condition sur le nom ni classe dérivée pour chaque personnage.

Critère d’extension : étant donné deux personnages, quand le joueur en déplace un puis change de sélection, alors leurs positions et animations restent indépendantes. Ajouter une apparence exige uniquement une définition et ses ressources. Valider chaque extraction séparément.
