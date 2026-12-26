# Sonnette · les six plans intérieurs

La scène utilise les six PNG fournis dans [game/assets/rooms](../game/assets/rooms/). Voir [les décors des étages](specs/archives/decors-12-13-26-38.md), le [plan V2](../Resources/Pictures/V2_Room_Map.png), les [portes 6 et 186](../Resources/Scripts/C/ObjectScripts.c#L7293), le [trajet du script 82](../Resources/Scripts/C/Scripts.c#L3150) et le [rappel du script 92](../Resources/Scripts/C/Scripts.c#L3764).

## Calques de la scène opening.tscn

Godot étire chaque fond de 1536 × 1024 dans le cadre de 1900 × 1024. Les coordonnées des pieds sont exprimées dans ce cadre depuis le coin supérieur gauche. Ed et son ombre restent indépendants.

| Fond | Pieds | Repère |
|---|---|---|
| room_26.png | (420,670) → (1130,665) → (1280,635) | Porte verte, sortie de dos |
| room_38.png | (1130,580) → (95,630) | Escalier à gauche |
| room_12.png | (162,365) → (110,600) → (1310,655) | 9 marches puis traversée vers la droite |
| room_13.png | (1740,360) → (1820,600) → (420,650) | 8 marches puis traversée vers la gauche |
| room_11.png | (925,545) → (950,850) | Avancée de face sur le palier |
| room_10.png | (1120,365) → (1000,660) → (135,710) | 8 marches puis double porte à gauche |

Le battant reprend la région (938,212) de 197 × 428 pixels de la chambre. Dans le cadre de jeu, le gond reste en (1404,212). La largeur passe de 244 à 10 pixels pour révéler le passage sombre dessiné par Godot.

[Rig](../game/assets/sprites/weird_ed/weird_ed.tscn) à 76 % dans les intérieurs, de 68 à 90 % sur le palier, cycle 0,95 s. Profil droit et miroir gauche, face et dos. Clips idle, walk, speak, fear, surprise et variantes _front, _back. Dans Opening.Ed.cs, chaque marche correspond à un demi-cycle synchronisé sur le trajet avec transfert vertical progressif. Après 3 s de marche en chambre, le bras droit rejoint la poignée en 0,28 s, accompagne le battant pendant 0,15 s puis revient au repos. Angles ajustés au rig actuel, sans verrouillage individuel des pieds ni des doigts. Contrôler particulièrement la main, la descente et le contact des semelles. La marche prime sur la bouche pendant le déplacement, sous-titres lisibles en continu.

## Fabrication du prototype

[Planche à l’échelle](../tools/ed-rooms/board.png) · [Dessin source](../tools/ed-rooms/art.html) · [Rendu](../tools/ed-rooms/render.ps1)

Les six dessins du prototype reprennent les tons nocturnes, boiseries et lumières ambrées du [jardin](../game/assets/rooms/room_01.png). Les références du dépôt restent intactes. Aucun extrait graphique du plan dans les fonds. Droits des références et du [personnage fourni](../game/assets/sprites/references/weird_ed_sources/README.md) à confirmer avant diffusion.

Depuis la racine sous Windows, PowerShell 7.4+ et Edge 159.0.4402.78, exécuter `./tools/ed-rooms/render.ps1`. Écrase la planche et les sept PNG du prototype sous `rooms/ed/`. Profil de rendu dans `%TEMP%/ed-art`. Canvas 2D local, rendu logiciel, dégradés, contours et primitives à coordonnées fixes. Aucun modèle génératif utilisé pour ces dessins, aucun prompt ni graine. L’anticrénelage peut varier selon le navigateur.

Le rendu compose d’abord la planche 1520 × 1229 avec `front_idle.png` du rig à 40 % de l’échelle de jeu sur les six vues, puis dessine séparément les fonds et le battant. La pose frontale sert de gabarit pour les six hauteurs. La planche ne simule ni les profils ni les appuis animés.

## Contrôles complémentaires

Racine du dépôt, Python 3.12 avec Pillow, Node 24, .NET 10, Godot 4.8 .NET et modèles Windows correspondants. Compiler le projet avant import.

```powershell
python tools/sprite/prepare_parts.py weird_ed --verify
node tools/sprite/build.mjs weird_ed --verify
python tools/sprite/check.py weird_ed --metadata-only
$godot = './Godot/Godot_v4.8-stable_mono_win64_console.exe'
& $godot --headless --path game --import
python tools/sprite/check.py weird_ed
& $godot --headless --path game --export-debug "Windows Desktop" "$env:TEMP/EdInterior.exe"
```

Attendre un retour 0 à chaque étape. Conserver les six .import créés par Godot, contrôler casse, UID distincts et stabilité après réouverture. En F6 sur la démo du rig puis la scène d’ouverture, vérifier repos, marche, asymétries, ombre, main, battant et reprise. En F5 puis sur l’export, comparer les six plans avec les [captures en jeu](../tests/Opening.md), vérifier les sous-titres FR/EN et le retour au jardin.
