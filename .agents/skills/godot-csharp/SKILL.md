---
name: godot-csharp
description: "Intégrer du C# dans Godot .NET pour les scènes, nœuds, ressources, entrées, performances et validations du jeu."
---

# Intégrer une scène

Vérifier la cohérence des versions de `game/ManiacMansionReimagined.csproj`, `game/project.godot` et de l’exécutable local avec `--version`, selon [csharp-project](../csharp-project/SKILL.md).

Lire [l’architecture](../../../docs/architecture.md), le .csproj, project.godot et la scène .tscn concernée. Identifier les noms, signaux, propriétaires et références sérialisées avant de déplacer un fichier. Préserver les UID et vérifier les références après réimport.

- Utiliser des classes partial pour les scripts Godot, avec nom de fichier correspondant. Préférer les références typées [Export] et les Resource de configuration. Vérifier les dépendances obligatoires dans _Ready et désactiver le traitement invalide avec un diagnostic utile.
- Respecter le cycle de vie. Un resize peut précéder _Ready. Associer abonnements et désabonnements quand l'émetteur survit au nœud. Tester la réentrée dans l'arbre. Annuler les tâches à la sortie et revenir sur le thread principal avant de modifier l'arbre.
- Définir un seul propriétaire par entrée. Consommer le clic GUI traité, vérifier _UnhandledInput et les contrôles superposés. Préférer InputMap pour les actions configurables. Convertir les coordonnées une fois à la frontière de la pièce.
- Utiliser _Process avec delta pour le visuel, _PhysicsProcess pour les collisions physiques. Borner le dernier pas à la cible. Éviter les chargements, recherches de nœuds et allocations répétées par image. Mesurer au profiler avant optimisation.
- Charger les ressources exportées via res:// et enregistrer dans user://. Éviter les chemins absolus, préserver la casse et les clés de traduction FR/EN. Garder les autoloads pour les services réellement persistants.

Compiler avec le skill csharp-project. Utiliser l’exécutable Godot .NET console installé dans `Godot/`, dont la version correspond aux fichiers projet. Depuis la racine, lancer `./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --quit-after 5` après import des ressources si nécessaire. Adapter le nom de l’exécutable lors d’une mise à jour. Lire aussi les erreurs moteur. Vérifier visuellement démarrage, clic sur interface et décor, redimensionnement, changement de scène et langues concernées. Distinguer les contrôles exécutés de ceux restant à faire.
