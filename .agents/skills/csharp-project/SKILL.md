---
name: csharp-project
description: "Gérer les projets et solutions .NET, la compatibilité Godot, NuGet, les builds, tests et vérifications de mises à jour."
---

# Maintenir les projets .NET

Déterminer les projets touchés avec les .csproj et `dotnet sln <solution> list`. Le jeu et l'outil ConsoleApp ont des hôtes distincts. Garder LLamaSharp et CUDA dans l’outil. Vérifier les références transitives et éviter les cycles.

1. Relever `dotnet --info`, global.json s’il existe, SDK du projet, TargetFramework et version de l’éditeur .NET installé dans `Godot/` à la racine. Les fichiers `game/ManiacMansionReimagined.csproj` et `game/project.godot` font foi pour les versions. Vérifier leur cohérence avec l’exécutable local (`--version`).
2. En cas de demande de dernière version, consulter [les versions Godot](https://godotengine.org/download/archive/), [le SDK Godot](https://www.nuget.org/packages/Godot.NET.Sdk/) et [le support .NET](https://dotnet.microsoft.com/platform/support/policy/dotnet-core). Dater la comparaison, séparer stable et préversion, relever les ruptures et la compatibilité des modèles d’export. Un audit de version n’autorise pas une migration.
3. Justifier chaque package par un besoin vérifié, contrôler licence, maintenance, vulnérabilités et plateformes. Épingler les versions directes, respecter les verrous existants. Éviter les changements globaux de SDK, analyseurs, nullable ou formatage dans une correction locale.
4. Conserver un seul projet Godot C#. Organiser Core et Application par dossiers. Placer les scénarios externes hors de game sans créer de projet .NET supplémentaire. ConsoleApp est un prototype LLM indépendant et temporaire. Ne pas le référencer depuis le jeu ni le supprimer pendant une tâche de maintenance. Documenter les prérequis.

Depuis la racine, pour chaque projet modifié, exécuter restore puis build --no-restore en Debug, et Release pour une livraison. Exemples :

```powershell
dotnet restore game/ManiacMansionReimagined.csproj
dotnet build game/ManiacMansionReimagined.csproj --no-restore
dotnet build agent/ConsoleApp/ConsoleApp.csproj
```

Lancer dotnet test sur les projets de tests concernés et vérifier le nombre de tests exécutés. Signaler l’absence de tests. Contrôler le diff des dépendances, les nouveaux avertissements et l’absence de bin, obj, .godot, secrets et chemins locaux. Pour le jeu, compléter par le démarrage Godot et vérifier l’export ciblé si modifié.
