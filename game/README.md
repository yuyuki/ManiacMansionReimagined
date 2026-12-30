# Démarrage technique

Ce dossier contient le projet Godot .NET du jeu.

## Pré-requis

- Godot 4.8 stable .NET dans `Godot/` à la racine du dépôt
- `.NET SDK` compatible avec le projet `net10.0`
- Windows comme environnement principal de travail

## Ouvrir le projet

1. Lance `Godot/Godot_v4.8-stable_mono_win64.exe` depuis la racine du dépôt.
2. Choisis `Import`.
3. Sélectionne le fichier `game/project.godot`.
4. Ouvre le projet.

## Compiler le code C#

Depuis la racine du dépôt:

```powershell
dotnet build .\game\ManiacMansionReimagined.csproj
```

Cette commande vérifie que le projet C# compile avant de lancer le jeu.

## Vérifier le démarrage sans interface

Depuis la racine du dépôt, après import des ressources et compilation :

```powershell
.\Godot\Godot_v4.8-stable_mono_win64_console.exe --headless --path game --quit-after 5
```

## Lancer le prototype

Dans l’éditeur Godot:

1. Vérifie que la scène principale est bien `res://scenes/main.tscn`.
2. Lance le projet avec le bouton `Play`.
3. Vérifie que le décor et le personnage apparaissent puis clique dans la pièce pour tester le déplacement.

```mermaid
flowchart LR
    A[project.godot] --> B[scenes/main.tscn]
    B --> C[scripts/Main.cs]
    C --> D[RoomView · décor et clics]
    C --> E[CharacterView · position et orientation]
    D --> E
    E --> F[bernard.tscn · idle et walk]
```

La [scène de Bernard](assets/sprites/bernard/bernard.tscn) est partagée avec la [démo](assets/sprites/bernard/demo.tscn). Voir le [guide des animations](../docs/specs/archives/2026-12-20-animation-personnages-2d.md). Voir [l’architecture cible](../docs/architecture.md) pour la séparation progressive des responsabilités.

## Structure utile

- `game/project.godot`: configuration du projet
- `game/ManiacMansionReimagined.csproj`: projet C#
- `game/scenes/`: scènes Godot
- `game/scripts/`: scripts C#
- `game/localization/`: textes FR/EN
- `game/data/`: données de gameplay

## Notes

- Les ressources originales restent dans `Resources/`.
- Les ressources modernisées doivent aller dans `assets/`.
- Les données de dialogue se trouvent dans `ai/`. Le prototype LLM reste indépendant dans `agent/ConsoleApp/`.
