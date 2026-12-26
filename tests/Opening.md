# Ouverture jouable

F5 lance `game/scenes/opening.tscn`. La cuisine reste accessible par F6 dans `game/scenes/main.tscn`.

```mermaid
flowchart LR
    S -->|Ajouter ou retirer| S
    S[Sélection] -->|Dave et deux amis| C[Carton]
    C --> V[Vidéo]
    V -->|Fin| O[Générique original]
    O --> R[Générique remake]
    R --> T[Titre et sous-titre]
    T --> B[Briefing]
    B --> J[Jeu]
    T -. Échap .-> B
    B -. Échap .-> J
    C -. Échap .-> V
    V -. Échap .-> O
    O -. Échap .-> T
    R -. Échap .-> T
    B -->|Fin ou Échap| C[Clôture]
    C -->|Clic droit sur le panneau| M[Lire ou Inventaire]
    M -->|Lecture ou fermeture| C
    C -->|Portail| J[Jardin]
    J -->|Clic gauche sur la clôture à droite| C
    J -->|Sélectionner un jeune resté derrière| C
```

| État | Action | Résultat attendu | Clé |
|---|---|---|---|
| Introduction | Échap depuis le carton, la vidéo, un générique puis le titre | Avance d’une étape : vidéo, générique original, titre, briefing, jeu | opening.skip |
| Briefing | Taper 1–3, cliquer au sol puis Échap pendant une marche | Aucun ordre de jeu, arrêt du dialogue et de la marche, trio de face avec Dave actif | opening.brief.* |
| Sélection initiale | Tenter de retirer Dave | Dave reste en position 1, compteur 0/2 | opening.dave |
| Aucun ou un ami choisi | Confirmer | Départ désactivé | opening.start |
| Deux amis choisis | Tenter un troisième | Trio inchangé, autres cartes désactivées, compteur 2/2 | opening.hint |
| Deux amis choisis | Retirer puis remplacer un ami | Ordre et compteur actualisés, signal sonore à chaque modification | opening.start |
| Tous les états de sélection | Ouvrir Biographie, y compris d’une carte désactivée | Description du personnage, sans modification du trio | opening.bio.* |
| Tous les états de sélection | Basculer FR/EN | Compteur, libellés, biographies et ordre conservés | opening.language |
| Après briefing | Cliquer sur un nom ou taper 1, 2, 3 puis cliquer sur la pelouse | Seul le personnage actif reçoit la destination | opening.walk |
| Panneau jaune à gauche | Survol puis clic droit | « Panneau » ou « Sign », deux secteurs actifs, loupe pour Lire et sac pour Inventaire | opening.sign |
| Porte du jardin | Clic droit puis survol de chaque ic�ne | Roue compacte sans liser� blanc. Sac � gauche, porte en haut � droite, �il en bas � droite. Infobulles Inventaire, Ouvrir et Examiner dans la langue active. | opening.yard.inspect |
| Menu | Relire deux fois avec chaque jeune | Avertissement de ce jeune, sans déplacement ni gain | opening.sign.warning |
| Inventaire | Fermer par Échap puis, à la réouverture, par clic au sol | Nom du jeune et 3 rangées de 8 cases vides, aucun mouvement au clic de fermeture | opening.inventory.title |
| Hors objet | Clic droit sur le ciel, la pelouse, une marge ou un portrait | Seul l’inventaire du personnage actif apparaît. Échap ou clic extérieur pour fermer. | opening.inventory.title |
| Portail éclairé à droite | Double clic gauche puis sélection d’un autre jeune | Un seul passage après la marche. Les autres restent à la clôture. Le premier retrouve sa position dans le jardin | opening.exit |
| Clôture à droite du jardin | Survol puis double clic gauche depuis la pelouse | « Clôture » ou « Fence ». Seul le jeune actif revient en (1530,815), au repos près du passage | opening.yard.back |
| Aller-retour immédiat | Au point d’approche, double cliquer en (1650,700) dans la pièce, en laissant le second clic atteindre la pièce suivante. Répéter en sens inverse | Une traversée par double clic. Jardin (1590,866), clôture (1530,815). Jeune au repos, même sélection, compagnons à leur place | opening.exit / opening.yard.back |

Depuis la racine, sous Godot .NET 4.8 et .NET 10. Arrêter à la première erreur. Premier parcours naturel en FR, second avec Échap en EN et revue des répliques des 15 paires en FR. Les deux vérifient la sélection dans les deux langues.

```powershell
dotnet build game/ManiacMansionReimagined.csproj
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd -- --skip --credits --pairs
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --mailbox
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard
```

Le scénario vérifie aussi l’unicité des clés `opening.*` dans chaque CSV et compare les deux noms de passage et les deux aides aux traductions importées. En F5, contrôler le son, la lisibilité des aides FR/EN et les zones de survol à 1900 × 1024 puis 950 × 512. Depuis le jardin, un clic sur la pelouse hors de la clôture doit déclencher une marche ordinaire.

## Sonnette et descente d’Ed

À exécuter par l’utilisateur depuis la racine, PowerShell 7.4+, .NET 10 et Godot .NET 4.8. Fermer le jeu avant chaque compilation. La compilation temporaire prépare les visites et la livraison. Les captures graphiques sont enregistrées dans `user://opening_ed_*.png`.

```powershell
$g = './Godot/Godot_v4.8-stable_mono_win64_console.exe'
./tests/NpcDialogue.ps1
& $g --headless --path game --import
try {
    dotnet build game "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/Dialogue.targets"
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard --ed --dialogue-ui
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard --ed --rooms
    & $g --headless --fixed-fps 60 --path game --script ../tests/Opening.gd -- --yard --ed --skip --delivery
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --mailbox
    & $g --fixed-fps 60 --path game --script ../tests/Opening.gd -- --yard --ed --rooms --capture --skip
} finally {
    dotnet build game -t:Rebuild
}
```

Attendre le code de sortie 0 et les messages OK. Les cinq visites de `--rooms` préparent le contact dans une pièce différente à chaque passage. Le premier appel passe par la roue du jardin. `--skip` choisit l’anglais.

| Critère | Manipulation et résultat attendu |
|---|---|
| A | Annuler l’approche du bouton puis sonner. Sonner une seconde fois 1,25 s plus tard. Un son par contact. À +3 s, chambre et deux répliques. Après sortie de chambre, porte du jardin fermée jusqu’à +42 s. |
| B | Sonner à +3 s du trajet. À +6 s, escalier. À +8 s, réponse en marche. Suivi continu jusqu’au jardin à +41 s, ouverture à +42 s. Refaire avec Échap pendant le suivi et vérifier la reprise immédiate du jeune sans décaler l’arrivée. |
| C | Sonner en rafale puis à 4 s et 1 s de l’arrivée sur deux visites. Conserver la première échéance. Couper la caméra et le texte à l’arrivée. Son seul au seuil. Après retour, « Encore ? » tant qu’Ed attend le colis. |
| D | F6 sur `game/scenes/opening.tscn`, puis F5 en FR et EN. Examiner la chambre et les cinq plans capturés, pieds sur les marches, sens de marche, échelle, gonds fixes, rotation de la roue en 13, passage ouvert en 11, main sur la poignée en 10, sous-titres et retour à la caméra extérieure. |
| E | Pendant le trajet, changer de jeune, revenir à la clôture puis sauvegarder par F5 et charger par F6. Même trajet restant et même inventaire. Dans Options, temps suspendu. Échap en chambre conserve les cinq étapes, Échap en suivi libère la vue. Une nouvelle partie retrouve la première réaction. |
| F | Vérifier avertissement, farce, conversation, livraison hors champ et prise du colis. Prendre le colis avant Ed, détacher les timbres, déposer la clé, vérifier le verrou. Après récupération par Ed, attendre son retour puis sonner, son seul. |

## Inventaire des ressources pour la clôture et le jardin

Inspection du 23 décembre 2026, état des ressources avant la mise en scène de la clôture.

| Élément | Source et observation | Intégration |
|---|---|---|
| Jardin (1) | `game/assets/rooms/room_01.png` (1672 × 941), façade éclairée, pelouse, boîte aux lettres à gauche et clôture à droite. `Resources/Pictures/room_1.jpg` représente aussi la façade. | Conserver le décor du jardin. |
| Clôture (44) | La clôture est visible vers x=1480–1672, y=555–730 dans `room_01.png`. Aucun décor de clôture autonome trouvé. | Même fond assombri, grille et portail au premier plan dans `OpeningFence.cs`. |
| Panneau (265) | Aucun panneau lisible sur les décors inspectés. `Resources/Scripts/C/ObjectScripts.c`, `roomobj-44-265.dmp`, définit une action de lecture et un avertissement. | Plaque jaune à gauche, centre (250,566) en coordonnées locales de `Fence`. |
| Sortie (241) / entrée (240) | `roomobj-44-241.dmp` charge la pièce 1 à l’objet 240. Aucune sortie de clôture exploitable directement sur l’image. `Resources/Scripts/Txt/room1.txt` mène à la pièce 2 dans l’autre remake. | Ouverture à droite en (1530,815), arrivée sur la pelouse en (1590,866) dans `Yard`. |
| Biographies | `ObjectScripts.c`, objets de sélection 243–248 et 387 (Wy correspond à Wendy). | Résumés FR/EN dans les clés `opening.bio.*`. |
| Son de sélection | `Scripts.c`, script 109 et `ObjectScripts.c` référencent le son 54. Fichier absent de `Resources/Sounds/`. | Signal bref généré avec Sound, `game/assets/Intro/selection.wav`, PCM 48 kHz stéréo, 0,3 s. |
| Introduction | Vidéo `game/assets/Intro/opening.ogv` avec sa propre bande son. Le script 115 mentionne le son 58. | Thème instrumental généré avec Sound, `tools/audio/intro_theme.wav` et `.dat`. Le jeu utilise `game/assets/Intro/intro_theme.ogg`, 45 s, pendant environ 32 s. |
| Ambiance extérieure | L’ancien son 38 est associé aux scripts originaux 52 et 126. `Resources/Sounds/sound38.ogg` reste intact. | Prise Sound `tools/audio/exterior_night_v2.wav` et `.dat`, [conversion à +27 dB](../tools/audio/README.md) vers `game/assets/Intro/exterior.ogg`, Vorbis stéréo de 90 s, lecteur à 0 dB. |
| Sous-titre | [Bungee Regular](../game/assets/fonts/Bungee-Regular.ttf), The Bungee Project Authors, [SIL OFL 1.1](../game/assets/fonts/OFL.txt). | Vérifier que la police et la licence accompagnent chaque distribution. Inclure le fichier texte dans les filtres d’export ou le joindre à la distribution. |

### Contrôles de sélection à exécuter

- À partir de Dave seul, vérifier les 15 paires dans chaque langue. Le script `Opening.gd` vérifie les limites, le retrait, le remplacement, les biographies et l’ordre des cartes.
- En F5, vérifier le retour sonore sur ajout et retrait, la distinction visuelle de Dave, la lisibilité des sept biographies et l’absence de chevauchement à 1900 × 1024 et 950 × 512.
- Attendus des scripts, messages `OK selection`, `OK opening`, et `OK briefing` avec `--pairs`. Aucune erreur moteur. Pour les captures, remplacer `--headless` par `--windowed --resolution 950x512` et ajouter `--capture` après `--`. Images dans `user://opening_*.png`.
- En F5, parcourir le générique en FR puis EN. « Jeu original » ou « Original Game » défile avant les six crédits du script 115. Après leur sortie, écran « Remake » pendant cinq secondes avec « Réalisation et développement · Jaufré Devosse » ou « Direction and development · Jaufré Devosse ». Contrôler l’accent et les espacements à 1900 × 1024 et 950 × 512.
- Vérifier l’entrée de MANIAC MANSION par la droite, puis seulement après son arrêt, celle de Reimagined en Bungee turquoise. Même mouvement de 2,5 s. Vérifier la lisibilité et l’alignement des bords droits du texte, sans chevauchement ni découpe. Avec `--capture` sur le parcours naturel, comparer les captures `opening_original.png`, `opening_remake.png` et `opening_title.png`.
- Depuis la vidéo, appuyer sur Échap : générique original. Réappuyer : titre, sans générique remake. Réappuyer pendant l’entrée du titre : briefing; un nouvel Échap termine le briefing et passe au jeu. Vérifier aussi Échap depuis chacun des génériques et du carton; chaque pression avance d’une seule étape. Passer conserve son raccourci direct au briefing. Le scénario `--credits` accélère les transitions EN et simule la fin vidéo. Attendre le message `OK original and remake credits, title and skip transitions`.
- En F5 à vitesse normale, écouter la vidéo puis la mélodie dès le début des crédits. Le thème reste continu jusqu’au titre et diminue pendant les deux dernières secondes. Échap le coupe immédiatement. Au briefing, seule l’ambiance extérieure doit rester audible.
- Laisser tourner au-delà de 90 s après le début du briefing. Vérifier que les grillons et les hululements sont identifiables, que le bruissement des feuilles vient par brèves brises sans souffle continu, et que le raccord reste discret, sans saturation. Les changements de jeune ou de décor ne doivent pas relancer la prise. Les assertions sur les lecteurs ne mesurent pas la qualité du son.
- Vérifier Bernard en 2 puis 3, puis absent avec Wendy et Jeff. Dave se déplace à gauche et revient. Bernard seul tente de partir à droite puis revient après le rappel. Réactions des présents dans l’ordre Razor, Syd, Jeff, Michael. Wendy reste silencieuse. Échap pendant la fuite doit replacer tout le monde de face et libérer les commandes.
- Observer les accessoires en miroir, le contact du pied, le genou en flexion, le recouvrement pantalon–chaussure et le retour au repos. Contrôles complémentaires depuis la racine avec `python tools/sprite/check.py dave`, puis `python tools/sprite/check.py bernard`. Voir les [prérequis et démos F6](../tools/sprite/README.md#commandes).
- Vérifier à la souris les bords, le centre vide et les deux secteurs du menu, puis les deux fermetures de l’inventaire. Le script émet certains signaux directement et ne valide pas la précision du pointage.
- Statut des scénarios automatiques et visuels : à exécuter par l’utilisateur après compilation et import.

## Proportions par scène

Dans l’inspecteur, sélectionner le nœud portant `RoomView.cs` (`Fence` ou `Yard` dans `opening.tscn`). Relancer la scène après modification.

- **Actor Scale** règle la taille par rapport au décor et la longueur des pas. Clôture 0,64. Jardin 0,44. Cuisine 1.
- **Walk Rate** multiplie la cadence et la vitesse de marche sans accélérer le repos. Extérieurs 1,10. Cuisine 1.

## Vidéo

Source conservée. Copie Godot Full HD Theora/Vorbis produite avec FFmpeg N-126416-g9997fd0606. Commande de création en l’absence du dérivé, sans écrasement.

```powershell
ffmpeg -n -i 'game/assets/Intro/Intro Full HD compressed.mp4' -c:v libtheora -q:v 8 -pix_fmt yuv420p -c:a libvorbis -q:a 5 game/assets/Intro/opening.ogv
```
