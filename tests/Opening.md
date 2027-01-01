# Ouverture jouable

F5 lance `game/scenes/opening.tscn`. F6 lance les pièces jouables 01, 03, 04, 05, 07, 08, 10 et 44. Les 32 autres pièces sont des aperçus avec déplacement.

### Mode test (Debug uniquement)

Options → Mode test, désactivé au démarrage. Clic droit en jeu :

- **Coffre** : 22 choix pour 21 objets, dont la cassette vierge ou nuptiale. L’objet quitte son emplacement ou son ancien porteur. Les modifications de partie sont sauvegardables, contrairement à l’option.
- **Téléportation** : destinations jouables en turquoise. En gris, aperçu F6 avec Bernard ; **Retour** retrouve la liste et la partie.

Après compilation Debug, depuis la racine :

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --fixed-fps 30 --script ../tests/DebugRooms.gd
```

Attendre `OK grants: 22`, puis `OK debug`. Pour les captures, remplacer `--headless` par `--windowed --resolution 1140x614` et ajouter `-- --capture`. Contrôler le badge au sol puis dans le sac, la pierre en bas du mur, la porte ouverte trois secondes et les vitres du salon.

Pour isoler le passage 08 → 04 → 08, ajouter `-- --prison-key` à la commande initiale. Avec `-- --prison-key --capture` en mode fenêtré, vérifier la main à la serrure, l’arrivée au seuil droit de la prison puis la marche vers l’avant. Attendre `OK rusty key` après le retour au sous-sol.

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
    C -->|Sortie à gauche| J[Jardin panoramique]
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
| Bord gauche sous le panneau | Double clic gauche puis sélection d’un autre jeune | Un seul passage après la marche. Les autres restent à la clôture. Le premier retrouve sa position dans le jardin | opening.exit |
| Clôture à droite du jardin | Survol puis double clic gauche depuis la pelouse | « Clôture » ou « Fence ». Seul le jeune actif revient en (125,915), au repos près du passage | opening.yard.back |
| Aller-retour immédiat | Au point d’approche, double cliquer sur la sortie de chaque pièce, en laissant le second clic atteindre la pièce suivante. Répéter en sens inverse | Une traversée par double clic. Jardin (1590,866), clôture (125,915). Jeune au repos, même sélection, compagnons à leur place | opening.exit / opening.yard.back |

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

## Salon, cachot et sous-sol 03, 04, 08

Depuis la racine, avec Godot .NET 4.8 et .NET 10. Les tests ne sont pas inclus dans le build normal. Préparer les hooks de test puis demander au script de vérifier les règles et l’entrée directe F6 du salon :

```powershell
dotnet build game "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/Dialogue.targets"
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd -- --prison
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd -- --prison --en
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/RoomScenes.gd
```

Attendus du scénario : `OK lounge, cassette timing, key ownership, prison door, brick and locks`, puis `OK rooms: 40 + F5`. Vérifier en jeu en FR et EN :

| État | Action | Résultat attendu |
|---|---|---|
| 05 → 03 · Cassette | Prendre la cassette derrière le panneau, ouvrir le tiroir, insérer et allumer. Puis tester Coffre → Cassette nuptiale et réinsérer. | Silence avec la cassette vierge. Aucun changement de piste possible. Clé visible sur le lustre, inaccessible avant la chute. |
| 03 · Script 15 | Attendre 4, puis 1, puis 1 s | Fenêtre gauche, fenêtre droite, puis lustre cassé et clé visibles dans cet ordre. Prendre la clé deux fois ne crée qu’un exemplaire dans le sac actif. |
| 03 · Arrêt | Relancer la piste 25 puis l’arrêter avant le premier effet | Son coupé, cassette dans le lecteur, aucun effet futur. Les effets déjà produits restent acquis. |
| 04 · Capture | Faire capturer plusieurs jeunes par Ed et Edna, changer de personnage | Chaque captif reste dans un emplacement de cachot distinct; les autres personnages gardent pièce et position. |
| 04 · Porte 126 | Ouvrir verrouillé; utiliser la clé rouillée; entrer, revenir, fermer | L’ouverture sans clé échoue sans mutation; la clé n’est pas consommée; la porte 04/08 garde un seul état. |
| 04 · Brique 446 | Pousser quand la porte est fermée, puis attendre 3 s | Passage temporaire, puis fermeture. La brique ne duplique pas la clé et ne verrouille pas le blindage. |
| 04 · Autres objets | Examiner squelette, fenêtres, porte-bougie, badge; tester blindage, cadenas et combinaison | Badge 714 unique; les deux cadenas sont indépendants; la porte intérieure signale sa combinaison sans ouvrir la pièce 31. |
| 08 · Escalier | Monter vers le hall, puis revenir par la porte du sous-sol ouverte avec la gargouille maintenue | Le passage 08 → 10 fonctionne; le retour 10 → 08 respecte la serrure déjà jouable du hall. |
| Sauvegarde | F5 puis F6 après acquisition de clé, capture et transition 04↔08 | Personnages, pièces, états de portes, cassette et clés restaurés sans perte ni duplication. |

Statut de ces scénarios : **à exécuter par l’utilisateur**. Les commandes de test ci-dessus n’ont pas été exécutées par R2D2.

## Clôture et jardin A–E, EXT-01 à EXT-05

Depuis la racine, avec PowerShell, Godot .NET 4.8 et .NET 10. Fermer le jeu. La compilation temporaire inclut [les états préparés](OpeningFixture.cs). Le dernier build rétablit le jeu normal.

```powershell
$g = "./Godot/Godot_v4.8-stable_mono_win64_console.exe"
& $g --headless --path game --import
if ($LASTEXITCODE) { throw "Import" }
try {
    dotnet build game "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/Dialogue.targets"
    if ($LASTEXITCODE) { throw "Compilation" }
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --exterior --full-briefing
    if ($LASTEXITCODE) { throw "Extérieur FR" }
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --exterior --skip
    if ($LASTEXITCODE) { throw "Extérieur EN" }
} finally {
    dotnet build game
}
```

Attendre le code 0, la ligne `OK exterior` pour chaque langue et aucune erreur moteur ou assertion. Pour les sept jeunes, suivre la [boucle FR/EN, contacts et captures](YardAnimation.md). Conserver le mode Debug pour les assertions. Les autres commandes d’ouverture restent utilisables avec la compilation normale.

| État préparé | Action | Résultat attendu |
|---|---|---|
| A · Après briefing | Lire à gauche, à droite puis à l’aplomb. Relire après briefing complet et après Échap | Pieds fixes, bonne orientation, retour au repos, sac vide |
| B–C · Porte verrouillée | Retourner le tapis, changer de jeune à 0,13 puis 0,56 s du début du geste, prendre la clé avec un ami, ouvrir et refermer | Seul le contact engage l’effet. Un seul porteur, serrure commune, réouverture possible pour le troisième |
| D · Clé portée | Déposer, fermer, lever et abaisser le fanion, ouvrir avec un autre jeune et reprendre | Quatre combinaisons visibles, clé inaccessible boîte fermée et absente du sac du déposant |
| E · Deux vues | Examiner, écarter chaque massif, tapoter et sonner, revenir près de la boîte après un passage à la clôture | Répliques localisées, retour des effets au repos, même face du colis au retour |
| EXT-01 et 04 · Horloge simulée | Déclencher deux fois l’escalier, attendre 304 puis 305 s. Bloquer au jardin, dans la chambre, puis en l’absence d’Ed. Réessayer toutes les 5 s. Occuper Ed puis le rendre disponible aux rappels de 8 s | Une livraison et une réaction, y compris au rappel tardif. Compléter avec `--yard --ed --skip --delivery` ci-dessous pour la collecte par Ed |
| EXT-02 · Livraison préparée, visite différée neutralisée pour la durée du parcours | Retourner, examiner, détacher, prendre, changer de jeune, partir et revenir | Un colis, un lot de timbres, un seul propriétaire. Le dessin et les commentaires persistent entre deux visites |
| EXT-03 · Lettre préparée | Vérifier les refus par état et propriétaire. Timbrer dans le sac. Déposer puis partir avec la boîte ouverte, fermée fanion bas et fermée fanion haut | Un seul départ à la dernière sortie. Boîte vide, nouvelle tentative impossible |
| EXT-05 · Grille | Essayer sans capacité. Préparer la force, l’ouverture du dessous puis les outils. Cliquer sur la grille à (1073,663) puis (1073,640) une fois levée | Refus localisé, deux coups, réponse unique, ouverture et fermeture partagées. Le trou reste cliquable |

En F5, répéter à 1900 × 1024 et 950 × 512 en FR et EN. Contrôler le survol, les secteurs, la reprise après clic extérieur ou Échap, le départ à même destination et les doubles clics. Interrompre les approches et les contacts avec 1–3. Vérifier les deux scènes, les sacs et les gestes image par image. Pour le colis et les capacités, utiliser la préparation `--exterior`. Les escaliers intérieurs, la fabrication du courrier, les occupations d’Ed et le passage souterrain restent à vérifier en parcours réel à l’arrivée des scènes associées.

Avec `--full-briefing`, le scénario attend la fin de toutes les répliques après le carton. Sans cette option, Échap passe le briefing. Refaire la boucle des sept jeunes avec cette option pour couvrir les deux entrées. Le contrôle C interrompt la marche vers le tapis puis simule un genou absent sur place. Attendre la réplique d’indisponibilité, le sac vide et le tapis encore soulevable après restitution du squelette.

**Limite des résultats** — `OK exterior` couvre les assertions du parcours préparé. Pour EXT-01, le scénario déclenche l’escalier en jardin actif, repasse à la clôture avec un ami et vérifie que le jeune laissé au jardin reste à sa place pendant la livraison. Les cas chambre, absence, occupation, rappel tardif et unicité d’EXT-01/04 utilisent une instance isolée de `YardMailbox`. Compléter avec la visite d’Ed ci-dessous. Reporter séparément les résultats humains de cadrage, d’animation et de parcours depuis les futures scènes intérieures.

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

Vérifier le raccord des barreaux et la hauteur des pieds. Marcher vers la gauche pour découvrir la porte puis la boîte. Vérifier la vue entière à la molette et le retour au suivi.

| Élément | Source et observation | Intégration |
|---|---|---|
| Jardin (1) | `game/assets/rooms/room_01.png` (1672 × 941), façade éclairée, pelouse, boîte aux lettres à gauche et clôture à droite. `Resources/Pictures/room_1.jpg` représente aussi la façade. | Conserver le décor du jardin. |
| Clôture (44) | `room_44.png`, route et lune, plaque vierge | Grille à gauche. Palette de métal commune avec la grille à droite du jardin. |
| Panneau (265) | Aucun panneau lisible sur les décors inspectés. `Resources/Scripts/C/ObjectScripts.c`, `roomobj-44-265.dmp`, définit une action de lecture et un avertissement. | Plaque jaune à gauche, centre (166,550.5) en coordonnées locales de `Fence`. |
| Sortie (241) / entrée (240) | `roomobj-44-241.dmp` charge la pièce 1 à l’objet 240. Aucune sortie de clôture exploitable directement sur l’image. `Resources/Scripts/Txt/room1.txt` mène à la pièce 2 dans l’autre remake. | Sortie à gauche en (125,915), arrivée sur la pelouse en (1590,866) dans `Yard`. |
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
