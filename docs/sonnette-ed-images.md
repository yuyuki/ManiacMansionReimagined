# Sonnette · les six plans intérieurs

La scène utilise les six PNG fournis dans [game/assets/rooms](../game/assets/rooms/). Voir [les décors des étages](specs/archives/decors-12-13-26-38.md), le [plan V2](../Resources/Pictures/V2_Room_Map.png), les [portes 6 et 186](../Resources/Scripts/C/ObjectScripts.c#L7293), le [trajet du script 82](../Resources/Scripts/C/Scripts.c#L3150) et le [rappel du script 92](../Resources/Scripts/C/Scripts.c#L3764).

## Calques de la scène opening.tscn

Godot étire chaque fond de 1536 × 1024 dans le cadre de 1900 × 1024. Les coordonnées des pieds sont exprimées dans ce cadre depuis le coin supérieur gauche. Ed et son ombre restent indépendants.

| Fond | Pieds | Repère |
|---|---|---|
| room_26.png | (420,670) → (1136,665) → (1260,592) | Poignée, ouverture, franchissement et fermeture |
| room_38.png | (1130,575) → (126,606) → (20,566) | 0 à 5 s · passage de gauche |
| room_12.png | (294,142) → (100,601) → (1240,563) → (1470,678) | 5 à 15 s · descente, traversée et départ derrière la rampe |
| room_13.png | (1640,145) → (1814,587) → (510,605) → (472,500) | 15 à 27 s · escalier, roue de la porte blindée et passage de dos |
| room_11.png | (930,502) → (950,839) → (950,1085) | 27 à 32 s · sortie de face puis premières marches |
| room_10.png | (1040,180) → (1000,661) → (193,745) | 32 à 41 s · volée courbe et poignée de gauche avant le plan extérieur |

Le temps part de la sortie de chambre. Les 41 s remplacent les 25 s du script original pour laisser voir les appuis et les gestes. Le rappel ne remet pas le trajet à zéro. L’ouverture extérieure commence à 42 s.

Les battants utilisent les pixels des fonds et un quadrilatère dont le bord libre se raccourcit en profondeur. Le gond de la chambre reste en (1404,208). Le [script 82](../Resources/Scripts/C/Scripts.c#L3256) ouvre les deux faces 160 et 149. L’[objet 160](../Resources/Scripts/C/ObjectScripts.c#L2785) ne demande aucun code dans ce sens. Le tour de roue illustre cette ouverture. La porte reste ouverte côté palier.

```mermaid
flowchart LR
    A[26 · Chambre] --> B[38 · Couloir]
    B --> C[12 · Escalier et rampe]
    C --> D[13 · Porte blindée]
    D --> E[11 · Palier]
    E --> F[10 · Hall]
    F --> G[1 · Jardin]
```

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
