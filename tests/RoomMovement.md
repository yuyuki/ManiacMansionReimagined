# Déplacement dans room_07

À exécuter par l’utilisateur depuis la racine du dépôt, avec PowerShell 7.4+, .NET 10 et Godot 4.8 .NET. Fermer le jeu et l’éditeur avant l’import.

```powershell
pwsh -NoProfile -File ./tests/RoomMovement.ps1
dotnet build ./game/ManiacMansionReimagined.csproj
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --quit-after 5
./Godot/Godot_v4.8-stable_mono_win64_console.exe --path game res://scenes/main.tscn
```

Le script doit terminer avec un code de sortie 0 et une ligne « OK » par contrôle. Il compile en mémoire les deux fichiers C# indépendants de Godot. Il contrôle les clés FR/EN et simule une référence absente dans une copie en mémoire de la scène. Vérifier également l’absence d’erreur de chargement dans la console du moteur.

| État initial | Action | Résultat attendu |
|---|---|---|
| Scène ouverte | Attendre deux secondes | La pièce est centrée. Le personnage est immobile à 18 % de sa largeur et ses pieds sont à 84 % de sa hauteur. |
| Personnage immobile | Cliquer à droite, puis à gauche avant l’arrivée | Il inverse sa marche et s’arrête à l’abscisse du dernier clic sans repartir. Les huit poses restent entières, sans rectangle blanc. |
| Marche en cours | Cliquer dans une bande noire, puis redimensionner la fenêtre | La cible d’origine reste au même endroit du décor, les pieds suivent le sol et la taille du personnage reste proportionnelle au décor. |
| Personnage immobile | Cliquer à une extrémité de la pièce | L’ancrage des pieds s’arrête à 24 pixels du bord en coordonnées de pièce. |
| Scène ouverte dans l’éditeur | Dans une copie non enregistrée, enlever WalkSheet et lancer la scène courante | La console signale explicitement la planche absente. Aucun mouvement ne démarre. |
| Scène d’origine | Fermer puis relancer le jeu | Le personnage réapparaît à sa position initiale et réagit une seule fois à chaque clic. |
