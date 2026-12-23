# Ouverture jouable

F5 lance `game/scenes/opening.tscn`. La cuisine reste accessible par F6 dans `game/scenes/main.tscn`.

```mermaid
flowchart LR
    I[Intro] -->|Fin ou Échap| S[Sélection]
    S -->|Ajouter ou retirer| S
    S -->|Trois amis et confirmation| J[Jardin]
    J -->|Changer de personnage ou marcher| J
```

| État | Action | Résultat attendu | Clé |
|---|---|---|---|
| Vidéo | Passer ou attendre la fin | Sélection ouverte une seule fois | opening.skip |
| Deux choix | Confirmer | Départ désactivé | opening.start |
| Trois choix | Tenter un quatrième | Trio inchangé, autres cartes désactivées | opening.hint |
| Trois choix | Retirer puis remplacer un ami | Ordre et compteur actualisés | opening.start |
| Trio confirmé | Cliquer sur un nom ou taper 1, 2, 3 puis cliquer sur la pelouse | Seul le personnage actif reçoit la destination | opening.walk |

Après compilation et import, depuis la racine, vérifier les deux parcours sous Godot .NET 4.8.

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd -- --skip
```

Vérifier aussi à l’oreille le son et sa coupure, la lisibilité FR/EN et le redimensionnement. Le jardin utilise une bande de marche rectangulaire. La porte et la boîte aux lettres n’ont pas encore d’interaction.

## Proportions par scène

Dans l’inspecteur, sélectionner le nœud portant `RoomView.cs` (`Yard` dans `opening.tscn`). Relancer la scène après modification.

- **Actor Scale** règle la taille par rapport au décor et la longueur des pas. Jardin 0,44. Cuisine 1.
- **Walk Rate** multiplie la cadence et la vitesse de marche sans accélérer le repos. Jardin 1,10. Cuisine 1.

## Vidéo

Source conservée. Copie Godot Full HD Theora/Vorbis produite avec FFmpeg N-126416-g9997fd0606. Commande de création en l’absence du dérivé, sans écrasement.

```powershell
ffmpeg -n -i 'game/assets/Intro/Intro Full HD compressed.mp4' -c:v libtheora -q:v 8 -pix_fmt yuv420p -c:a libvorbis -q:a 5 game/assets/Intro/opening.ogv
```
