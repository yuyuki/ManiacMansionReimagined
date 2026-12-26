# Spécification 02 — Orientations et expressions

| | |
|---|---|
| Source | Demandes directes des 22 et 23 décembre 2026, parcours Bob local |
| Statut | Périmètre initial approuvé le 22 décembre 2026. Cadence collective et extension du déplacement approuvées le 23 décembre |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? ». Décision du 23 décembre : appliquer chaque étape à tout le casting, puis validation commune. « tout est ok » : validation collective de 02.3 et accord pour démarrer 02.4 |
| Dépendances | 01 architecture validée et vérifiée |
| État | 02.1, 02.2 et 02.3 collectives validées. 02.4 préparée et revue favorablement pour les treize; validation technique complète et validation collective utilisateur encore en attente. Bernard déjà validé individuellement |
| Prochaine tâche | Contrôles utilisateur des douze personnages, puis validation collective de 02.4 |
| Reprise | [Point d’entrée commun](archives/2026-12-22-animations-01-architecture.md) |

## Contexte

Bernard sert d’étalon. Réutiliser les profils de [01bis](2026-12-22-animations-01bis-repos-marche-casting.md) et les autres modèles du [casting](2026-12-20-personnages-maniac-mansion.md). Vérifier les vues disponibles pour chaque personnage avant production.

### Déplacements relevés dans les sources locales

- [room3.txt, lignes 290–306](../../Resources/Scripts/Txt/room3.txt#L290-L306) — Dave, X = 460, regarde vers Y = 1 puis 200 puis 1. Pour prendre son élan devant la porte, il passe de Y = 125 à 144 puis revient à 125.
- [room5.txt, lignes 63–67](../../Resources/Scripts/Txt/room5.txt#L63-L67) et [142–146](../../Resources/Scripts/Txt/room5.txt#L142-L146) — Sandy monte à X = 147 (136 → 118) et descend à X = 410 (118 → 143). Purple la suit dans cette seconde séquence.
- [Scripts.c, lignes 3881–3893](../../Resources/Scripts/C/Scripts.c#L3881-L3893) — Purple rejoint (47, 57), puis (45, 66), puis (12, 66). Le trajet combine profondeur et déplacement latéral.
- Les scripts distinguent trajet et regard. [room11.txt, lignes 66–67](../../Resources/Scripts/Txt/room11.txt#L66-L67) impose `DIR_UP` après le déplacement. Ces extraits attestent les trajets, sans montrer la sélection automatique des images par le moteur. La règle face/dos ci-dessous traduit la demande du 23 décembre.

## 1. Fonctionnement

- Appliquer les orientations, le repos, les gestes et les expressions compatibles aux onze bipèdes (Bernard, Dave, Jeff, Michael, Razor, Syd, Wendy, Sandy, Dr Fred, Nurse Edna, Weird Ed) et aux deux Tentacules (Green et Purple). Même règle pour un clic, un PNJ ou un trajet scripté. Conserver les sauts des Tentacules et adapter leurs expressions à leur morphologie.
- Suivre le déplacement réel de l’ancrage au sol dans la pièce. **Monter** (Y diminue) éloigne le personnage du joueur vers le fond du décor, en marche de dos. **Descendre** (Y augmente) le rapproche du joueur vers le bas de l’écran, en marche de face. Le cycle accompagne la translation. Le rebond du corps ou la hauteur d’un saut ne change jamais le sens du trajet.
- En déplacement horizontal, garder le profil du sens parcouru et les variantes asymétriques (poche de Jeff, tête de Razor). Pour les diagonales, proposition à valider : suivre l’axe dominant du segment en coordonnées de pièce, conserver l’axe précédent à égalité (horizontal au départ). Respecter les deux composantes du trajet.
- À l’arrêt, garder le dernier sens stable au repos, sauf orientation explicitement demandée par la scène. Regarder, parler ou gesticuler sur place ne déclenche aucun déplacement. Réutiliser le [contrat commun](../architecture.md#contrat-commun-des-animations) pour les interruptions et clips indisponibles.
- Parole : synchronisation début/fin, alternance de bouche simple, aucune dépendance à une synthèse vocale. Surprise : recul du buste et ouverture du visage ; peur : posture contractée et expression, pas d'effet sur les règles. Choix artistiques originaux soumis à revue.
- Réutiliser les pièces et vues existantes ; demander seulement silhouette, détail de main, face cachée ou expression impossible à déduire. Aucun cycle de marche complet demandé.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Préparer orientations à partir des modèles | Démo F6 / scénario ciblé | Face, dos, deux profils : même identité, échelle et origine au sol ; asymétries correctes. |
| Repos et clignements | Démo F6 / scénario ciblé | Pieds stables, clignement bref sans redémarrage du repos ; dos sans yeux visibles. |
| Parole, peur et surprise | Démo F6 / scénario ciblé | Parole démarre/s'arrête avec dialogue ; peur et surprise lisibles, retour au repos, interruption testée. |
| Aller-retour en profondeur | Rejouer le trajet de Dave à X = 460, Y = 125 → 144 → 125 | Face à l’aller, dos au retour. Arrivée exacte sans dérive latérale, appuis synchronisés, repos de dos. |
| Quatre directions pour chaque personnage | Démo par personnage, deux cycles par sens, puis inversion et arrêt | Onze marches bipèdes et deux locomotions par sauts. Vérifier vues, asymétries, expressions compatibles et ancrage. Aucun glissement ni marche de profil en profondeur. |
| Trajet mixte et regard | Trajet de Purple, diagonale à égalité, arrêt puis regard imposé | Face puis gauche sur les deux segments de Purple. Orientation stable à égalité. Le regard final ne déplace pas l’ancrage. |
| Interruption et reprise | Deux instances, annulation avant/après contact si applicable, sortie/réentrée | Pas de fuite d’état ou de son ; effet unique, retour stable |
| Régression | Contrôles de profil et de déplacement | Étalon Bernard préservé, appuis et orientation conformes, clic et redimensionnement corrects |

## 3. Éléments à préserver

- Sources `Resources/`, références validées et profils actuels. Aucune modification irréversible des originaux.
- F5 et déplacement de Bernard, coordonnées de pièce, clés FR/EN, projet Godot unique. Les dérivés restent régénérables.

## Hors périmètre

- Refonte des marches latérales, zoom automatique selon Y, nouvelles énigmes ou publication. Meteor et figurants hors casting restent exclus.
- Reproduction exacte d’assets ou de séquences externes. Utiliser des créations originales et références autorisées du projet.

## Hypothèses et questions

- Inventaire des pièces requis avant production : provenance, droits connus, chemins exacts, variantes, ancrages, durée, marqueur, boucle et état. Les sources historiques ne constituent pas une identification vérifiée de chaque sprite.
- Décision humaine requise sur les propositions de fonctionnement et références manquantes ; enregistrer la réponse ici. Si un déclencheur narratif ou une pose ne se déduit pas d’une source autorisée, soumettre le choix précis avant la tâche dépendante.

## Organisation : flux de travail local

Contrat partagé : appliquer [01](archives/2026-12-22-animations-01-architecture.md). Les fichiers ci-dessous définissent la responsabilité envisagée ; identifier les chemins exacts des nouveaux fichiers avant écriture. R2D2 seul sur le code et les médias, James en lecture seule, Doc sur guides concernés. Lire cette spec et l’accord daté à chaque reprise.

### Cadence par étape — décision du 23 décembre

Bernard sert de premier personnage pour chaque phase. Après sa réalisation, appliquer la même phase aux douze autres personnages, avec revue James, démos F6 et contrôles utilisateur du lot complet. L’accord explicite de l’utilisateur pour l’ensemble du lot clôture la phase et autorise la suivante. Consigner les résultats par personnage. Adapter les critères aux Tentacules selon leur morphologie et justifier chaque animation ou expression inapplicable.

Décision complémentaire du 23 décembre pour 02.4 : réaliser Bernard seul puis soumettre sa démo et ses contrôles à l’utilisateur avant toute extension. Après une tentative R2D2 Sol 6.2 sans livraison, l’utilisateur a explicitement autorisé R2D2 Astra 6.3. L’utilisateur confirme ensuite avoir testé `DepthWalkDemo.tscn` (« c'est ok ») et demande de faire les autres personnages; Bernard est validé individuellement et l’extension au reste du casting est autorisée.

Transition : les lots 02.1, 02.2 et 02.3 sont validés collectivement. L’utilisateur confirme « tout est ok » le 23 décembre après la demande combinant la validation F6 de 02.3 et l’accord d’extension. Les sorties détaillées par personnage ne sont pas communiquées. L’accord autorise le démarrage de 02.4.

- [x] **02.1 — Préparer orientations à partir des modèles** — Lot préparé par R2D2, seconde revue James favorable, validation utilisateur collective reçue.
  - Fichiers : `game/assets/sprites/references/`, `tools/sprite/profiles/`, `tools/sprite/`, `game/assets/sprites/`, `tests/`.
  - Acceptation : Face, dos, deux profils : même identité, échelle et origine au sol ; asymétries correctes.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [x] **02.2 — Repos et clignements** — Lot préparé par R2D2 Astra sur les douze personnages restants. Seconde revue James favorable, validation collective reçue. Bernard déjà validé individuellement.
  - Fichiers : `tools/sprite/`, `game/assets/sprites/`, `tests/`.
  - Acceptation : Pieds ou appuis stables, clignement bref sans redémarrage du repos ; dos sans yeux visibles selon la morphologie. Validation collective du repos et des clignements applicables.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [x] **02.3 — Parole, peur et surprise** — Lot préparé par R2D2 Astra sur les treize personnages. Deux P3 James corrigés; seconde revue favorable. Compilation .NET code 0; `ExpressionCast: OK` pour les treize personnages après correction. L’utilisateur confirme « tout est ok » le 23 décembre, validation collective reçue; détails F6 par personnage non communiqués.
  - Fichiers : `game/assets/sprites/`, `tools/sprite/`, `game/scripts/Animations/`, `tests/`.
  - Acceptation : Parole démarre/s'arrête avec dialogue ; peur et surprise lisibles, retour au repos, interruption testée.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **02.4 — Déplacement en profondeur** — Bernard préparé avec R2D2 Astra 6.3 et validé individuellement par l’utilisateur après F6 de `DepthWalkDemo.tscn` (« c'est ok »). Les douze autres personnages préparés par R2D2 Astra; seconde revue James favorable, P3 corrigés, aucun défaut résiduel. Compilation .NET Debug code 0, zéro avertissement. Tests, import Godot et contrôles visuels de l’utilisateur en attente; validation collective de 02.4 non reçue.
  - Fichiers : `tools/sprite/profiles/`, `game/assets/sprites/`, `game/scripts/Animations/`, `tests/`.
  - Préparer les cycles face/dos et le déplacement de Bernard. Présenter sa démo et les contrôles utilisateur, puis attendre la validation explicite de Bernard avant de préparer les dix autres bipèdes et les deux Tentacules avec leur locomotion dédiée. Présenter ensuite le casting complet pour validation collective.
  - Acceptation : Consigner par personnage les quatre sens, le repos, les expressions, les transitions et les résultats des trajets du tableau. Signaler toute vue manquante ou expression inapplicable avec justification.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **02.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [ ] **02.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture seulement après revue et validation des critères.

## Vérification utilisateur

Depuis la racine, PowerShell 7.4+, .NET 10, Godot 4.8 .NET, Python 3.12, Pillow 12.2, Node.js 24 et carte graphique. Fermer le jeu et l’éditeur avant import. R2D2 prépare les nouveaux scénarios dans `tests/` et transmet les commandes précises des démonstrations ajoutées.

```powershell
pwsh -NoProfile -File ./tests/RoomMovement.ps1
dotnet build ./game/ManiacMansionReimagined.csproj
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --quit-after 5
python tools/sprite/check.py bernard
python tools/sprite/check.py dave
python tools/sprite/check.py jeff
python tools/sprite/check.py razor
```

Les quatre commandes `check.py` ci-dessus contrôlent les profils historiques. Pour chaque lot, compléter les commandes et démos F6 pour les sept autres bipèdes et les deux Tentacules avec les critères applicables de l’étape. R2D2 transmet les chemins exacts et la liste des contrôles par personnage pour une validation utilisateur commune. Pour 02.4, en F5, cliquer au-dessus puis au-dessous des pieds dans une zone accessible, inverser en cours de marche et répéter après redimensionnement. Vérifier l’orientation et la position finale. En F6, contrôler aussi les trajets scriptés du tableau pour les PNJ.

Attendus : code retour 0, contrôles OK, aucune erreur moteur, étalon Bernard préservé. F6 sur `game/assets/sprites/<id>/demo.tscn`, deux boucles dans chaque sens, pour les marches de profil à 24 poses, contacts 1/13 et passages 7/19, retour au repos, asymétries, appuis ; F5 clic, inversion et resize. Exécuter les contrôles nouveaux préparés par R2D2 pour les lignes du tableau. Arrêter à la première erreur, transmettre commande, sortie, cas et capture.

### Lot 02.1 collectif — procédure de contrôle

```powershell
python tests/SpritePipeline.py
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script res://assets/sprites/orientation_test.gd
```

Attendus : `SpritePipeline: OK (11 biped profiles, 2 tentacle profiles)`, import sans erreur et `OrientationCast: OK`. Les commandes vérifient notamment reproductibilité, transparence, échelle, appuis et présence des quatre orientations. Pour les onze bipèdes, contrôler aussi les profils de marche existants :

```powershell
$ids = 'bernard', 'dave', 'jeff', 'michael', 'razor', 'syd', 'wendy', 'sandy', 'dr_fred', 'nurse_edna', 'weird_ed'
foreach ($id in $ids) {
    python tools/sprite/check.py $id
    if ($LASTEXITCODE -ne 0) { break }
}
```

Ouvrir en F6 `game/assets/sprites/<id>/orientation_demo.tscn` pour les onze identifiants ci-dessus ainsi que `green_tentacle` et `purple_tentacle`. Les deux profils latéraux des bipèdes réutilisent les squelettes historiques. Les Tentacules utilisent les vues adaptées à leur morphologie, avec profil miroir. Vérifier pour chaque personnage identité, proportions, échelle, ligne du sol, asymétries et silhouette, notamment les contours de face et de dos sur fond sombre (cheveux, mains, espace entre les membres, absence de frange blanche). Examiner les mèches claires de Fred et d’Edna à l’échelle du jeu. Transmettre le résultat par personnage et valider le lot. Validation collective confirmée le 23 décembre, sorties détaillées non communiquées.

### Lot 02.2 collectif — procédure de contrôle

Reprendre les commandes du lot 02.1 (pipeline, import Godot, `orientation_test.gd` et les onze contrôles de profil `check.py`), puis exécuter depuis la racine :

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script res://assets/sprites/idle_cast_test.gd
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script res://assets/sprites/bernard/idle_test.gd
pwsh -NoProfile -File ./tests/RoomMovement.ps1
pwsh -NoProfile -File ./tests/AnimationPlayback.ps1
```

Attendus : `IdleCast: OK`, `OrientationIdle: OK`, code retour 0, aucune erreur Godot, déplacements historiques préservés en F5. Pour les treize personnages, ouvrir `game/assets/sprites/<id>/idle_demo.tscn` avec F6 et observer deux boucles dans les quatre orientations. Vérifier respiration, pieds ou base immobiles, absence de dérive, clignement de 150 ms sur les vues de face et de profil qui montrent les yeux, continuité de la respiration pendant le clignement, réouverture et asymétries, notamment à gauche. Contrôler aussi les contours après redimensionnement et l’interruption du repos par la marche chez les bipèdes, avec réouverture des yeux. Les yeux derrière des lunettes opaques (Syd, Nurse Edna, Weird Ed), les ventouses des deux Tentacules et les vues de dos ne nécessitent pas de clignement visible. Consigner le résultat par personnage et valider le lot. Validation collective confirmée le 23 décembre, sorties détaillées non communiquées. Conserver cette procédure pour les régressions.

### Lot 02.3 collectif — procédure de contrôle

Reprendre les commandes des lots 02.1 et 02.2, puis exécuter depuis la racine :

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game res://scripts/Animations/ExpressionDemo.tscn -- --verify-expressions
```

Attendu : `ExpressionCast: OK`. En F6 sur `game/scripts/Animations/ExpressionDemo.tscn`, flèches pour changer de personnage, Espace pour interrompre/rejouer, L pour basculer FR/EN. Vérifier lèvres/bouche sur les profils, gestes de buste de dos et des Tentacules, peur/surprise, retour au repos, appuis et isolation entre instances. Générations Node et compilation .NET Debug réussies. L’utilisateur confirme « tout est ok » après contrôle F6 du lot le 23 décembre; détails par personnage non communiqués.

## Journal de reprise

| Date | Tâche | État, fichiers, preuve, blocage et suite |
|---|---|---|
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 02.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; attendre les dépendances avant 02.1 |
| 2026-12-22 | 02.1 — préparation et première revue | Dépendance 01 clôturée. R2D2 (GPT-6.2 Sol) a préparé les sources face/dos de Bernard, leurs dérivés et la [démo des quatre orientations](../../game/assets/sprites/bernard/orientation_demo.tscn). James (GPT-6.2 Sol) a relevé un écart de hauteur de ceinture de 30 à 46 px et un ancrage hors PNG accepté par le générateur. |
| 2026-12-22 | 02.1 — correction et seconde revue | R2D2 (GPT-6.3 Astra) a recalé les vues face/dos sur les proportions du profil, borné les ancrages dans `build.mjs` et ajouté les cas de régression dans `tests/SpritePipeline.py`. Générations `python tools/sprite/prepare_parts.py bernard` et `node tools/sprite/build.mjs bernard` réussies (code 0), `git diff --check` code 0. Sources V1, profils historiques et stash préservés. Seconde revue statique James (GPT-6.3 Astra) favorable, aucun bloquant résiduel. |
| 2026-12-22 | 02.1 — vérification utilisateur en attente | Depuis la racine, exécuter `python tools/sprite/prepare_parts.py bernard --verify`, `node tools/sprite/build.mjs bernard --verify`, `python tests/SpritePipeline.py`, `pwsh -NoProfile -File ./tests/AnimationContract.ps1`, puis l'import Godot et les quatre contrôles `check.py` ci-dessus. Ouvrir la démo des orientations en F6 et vérifier identité, échelle, ligne du sol, épaules, ceinture, genoux, mains de dos et asymétries. Aucun test, import ou F6 exécuté par les agents. 02.1 reste à valider avant 02.2. |
| 2026-12-23 | Révision du périmètre | Trajets vérifiés dans les scripts locaux. Extension aux 13 personnages et déplacement face/dos demandés. Choix des diagonales proposé. Accord initial conservé pour le périmètre précédent. Vérification de 02.1 toujours en attente. |
| 2026-12-23 | 02.1 — validation utilisateur | L’utilisateur confirme « c'est ok pour tout » après transmission des commandes et de la procédure F6. 02.1 validée. Sorties détaillées non communiquées. Reprise de 02.2 dans le périmètre initial approuvé. |
| 2026-12-23 | 02.2 — préparation et première revue | R2D2 (GPT-6.2 Sol) a préparé le repos animé de Bernard dans quatre orientations. Clignement de 150 ms intégré au clip de 3 s, dos sans yeux, respiration face/dos avec appuis fixes. [Démo F6](../../game/assets/sprites/bernard/idle_demo.tscn) et `idle_test.gd` ajoutés. Générations `python tools/sprite/prepare_parts.py bernard` et `node tools/sprite/build.mjs bernard` réussies (code 0), `git diff --check` code 0. James (GPT-6.2 Sol) a relevé un diagnostic de refus incohérent dans `SpritePipeline.py` et une superposition face/dos lors des captures miroir de `render.gd`. |
| 2026-12-23 | 02.2 — corrections et revues | R2D2 (GPT-6.3 Astra) a distingué les orientations absentes et vides, ajouté les cas de régression et isolé les pièces du squelette lors des captures miroir. Seconde revue James (GPT-6.3 Astra) favorable, avec un P3 sur la validation tardive de `ground` dans `build.mjs`. R2D2 Astra a avancé cette validation et ajouté deux cas de génération Node directe. Revue ciblée James Astra favorable, aucun défaut résiduel identifié. `git diff --check` ciblé code 0. |
| 2026-12-23 | 02.2 — vérification utilisateur en attente | Reprendre les commandes utilisateur de 02.1, puis `./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script res://assets/sprites/bernard/idle_test.gd` (attendu `OrientationIdle: OK`). F6 sur `idle_demo.tscn`, vérifier deux boucles, appuis fixes, clignements brefs face/profils, dos sans yeux, contours des lunettes et redimensionnement. Régression F5, `RoomMovement.ps1`, `AnimationPlayback.ps1` et quatre profils historiques. Aucun test, import ni F6 exécuté par les agents. 02.3 attend les résultats utilisateur. |
| 2026-12-23 | Décision — cadence collective | Demande utilisateur : « après cette étape, ce serait bien de faire chaque étape pour tout les personnages une fois qu'une étape est faite pour un personnage et ensuite, je valide pour tout les personnages ». Finir la vérification en cours de 02.2 Bernard, puis reprendre 02.1 et 02.2 par lots successifs sur les treize personnages. À partir de ces lots, une validation utilisateur commune par phase conditionne la suivante. 02.1 Bernard reste acquise. 02.2 Bernard attend ses résultats utilisateur. 02.3 attend la clôture collective de 02.2. L’extension fonctionnelle du déplacement reste soumise à accord. |
| 2026-12-23 | 02.2 — validation Bernard | L’utilisateur confirme « c'est ok ». 02.2 Bernard validée individuellement. Sorties détaillées non communiquées. Reprise de 02.1 collective. |
| 2026-12-23 | 02.1 collective — préparation et correction du détourage | R2D2 (GPT-6.2 Sol) a préparé les profils, les vues et démos des douze personnages restants. Détourage signalé visuellement mauvais (liserés blancs, interstices). R2D2 (GPT-6.3 Astra) a corrigé le pipeline alpha et les masques pour 26 vues, examinées sur fond sombre. Génération nominale Python des douze personnages réussie. Cas de régression préparés dans `tests/SpritePipeline.py` et `game/assets/sprites/orientation_test.gd`. |
| 2026-12-23 | 02.1 collective — corrections et seconde revue | James (GPT-6.3 Astra) a relevé deux P3. R2D2 Astra a ajouté dans `build.mjs` le refus de `idleExpressions` pour les Tentacules, avec un cas de régression dans `SpritePipeline.py`, et complété `orientation_test.gd` pour vérifier les échelles des profils et des squelettes. Seconde revue James (GPT-6.3 Astra) favorable, aucun défaut résiduel identifié. Tests, import Godot et F6 non exécutés par les agents. Contrôles utilisateur du lot ci-dessus à exécuter, notamment les mèches fines de Fred et Edna. 02.2 collective attend la validation de 02.1 collective. Extension fonctionnelle du déplacement 02.4 toujours soumise à accord. |
| 2026-12-23 | 02.1 collective — validation utilisateur et reprise de 02.2 | L’utilisateur confirme « c'est ok ». Lot 02.1 validé, sorties détaillées non communiquées. R2D2 (GPT-6.3 Astra) prépare 02.2 collective sur les douze personnages après Bernard, dont les deux Tentacules. Bernard 02.2 déjà validée individuellement. Tests, import Godot et F6 non exécutés par les agents. 02.2 collective en cours, validation commune attendue avant 02.3. Extension 02.4 toujours soumise à accord. |
| 2026-12-23 | 02.2 collective — préparation et première revue | R2D2 (GPT-6.3 Astra) a préparé douze repos et démos, ainsi que seize variantes de paupières pour les sept bipèdes restants aux yeux visibles (Dave, Jeff, Michael, Razor, Wendy, Sandy, Dr Fred). Syd, Nurse Edna et Weird Ed portent des lunettes opaques, tandis que les deux Tentacules ont des ventouses : le clignement visible est inapplicable. Bernard préservé. Première revue James (GPT-6.3 Astra) favorable avec un P3 dans `game/assets/sprites/idle_cast_test.gd:22` : un prérequis manquant peut laisser un faux `IdleCast: OK`. Correction R2D2 en cours. Tests, import et F6 non exécutés par les agents. Validation collective attendue avant 02.3. Extension 02.4 toujours soumise à accord. |
| 2026-12-23 | 02.2 collective — correction et seconde revue | R2D2 (GPT-6.3 Astra) a corrigé le P3 dans `game/assets/sprites/idle_cast_test.gd:20` pour détecter les prérequis manquants. Seconde revue statique James (GPT-6.3 Astra) favorable, aucun défaut résiduel ni régression de clignement, miroir ou Bernard identifié. Implémentation et revue techniques terminées. Aucun test, import Godot ni F6 exécuté par les agents. Validation utilisateur collective en attente, préalable à 02.3. Extension 02.4 toujours soumise à accord. |
| 2026-12-23 | 02.2 collective — validation utilisateur et reprise de 02.3 | L’utilisateur confirme « c'est ok ». Lot 02.2 validé, sorties détaillées non communiquées. Tests, import Godot et F6 non exécutés par les agents. Deux phases collectives clôturées sur six. R2D2 (GPT-6.3 Astra) prépare 02.3 sur les treize personnages. Validation commune de 02.3 attendue après implémentation et revue. Extension 02.4 toujours soumise à accord. |
| 2026-12-23 | 02.3 collective — préparation et première revue | R2D2 (GPT-6.3 Astra) a préparé les scripts, rigs et démo d’expression des treize personnages. En l’absence de gestionnaire narratif des dialogues, les méthodes `BeginDialogue` et `EndDialogue` fournissent les points d’intégration de la parole. Démo FR/EN, sans synthèse vocale. Générations Node et compilation .NET Debug réussies. James (GPT-6.3 Astra) a rendu une première revue favorable sans bloquant, avec deux P3 dans `ExpressionChecks.cs` : vérifier la réaction de la seconde instance pendant la pulsation, puis terminer une réplique pendant l’ouverture de la bouche et contrôler la remise à zéro de la mâchoire et de la réaction. Corrections R2D2 Astra en cours. Aucune suite de tests, import Godot ni F6 exécuté. Commandes et critères du lot à compléter après correction. Validation utilisateur collective en attente avant 02.4, dont l’extension reste soumise à accord. |
| 2026-12-23 | 02.3 collective — corrections et seconde revue | Les deux contrôles sont présents dans `ExpressionChecks.cs` (réaction seconde instance et syllabe ouverte avant `EndDialogue`). Revue statique finale James Astra favorable, aucun autre défaut identifié. Aucun test, import Godot ou F6 exécuté. Validation utilisateur collective en attente; 02.4 non commencée et toujours soumise à accord. |
| 2026-12-23 | 02.3 — erreur utilisateur et correction | La première exécution a chargé des `*.text.translation` périmés, antérieurs aux CSV modifiés; import Godot headless code 0. Le contrôle a ensuite révélé un fondu qui conservait jaw/reaction après annulation d’une réaction. `CharacterView.ApplyClip` applique maintenant immédiatement les transitions speak/fear/surprise; `ExpressionDemo` ne retire le signal viewport que s’il a été connecté. Compilation `dotnet build` code 0, zéro avertissement/erreur; `ExpressionCast: OK` pour les treize personnages sans erreur moteur après correction. F6 et validation visuelle utilisateur restent en attente. |
| 2026-12-23 | 02.3 — validation collective et accord 02.4 | Après demande combinant validation F6 collective de 02.3 et accord pour l’extension, l’utilisateur confirme « tout est ok ». 02.3 validée collectivement; l’extension 02.4 est autorisée. Pas de résultats F6 détaillés par personnage communiqués. Le plan initial de traiter le lot complet est ensuite précisé par l’utilisateur : Bernard seul d’abord, puis validation avant extension. |
| 2026-12-23 | 02.4 — cadence Bernard d’abord et blocage R2D2 | L’utilisateur précise : « Sol pour bernard. ensuite je valide et si c'est pas bon Astra ». 02.4 commence donc par Bernard seul avec R2D2 Sol 6.2; validation utilisateur requise avant toute extension au casting. Astra seulement si le résultat de Bernard ne convient pas. R2D2 Sol a été relancé sur ce périmètre, puis a terminé sans modification; interruption rapportée après exploration CodeGraph, aucun obstacle technique identifié. Aucun test, import ni F6 exécuté. Reprise attendue avec R2D2 Sol; pas de revue Astra à ce stade. |
| 2026-12-23 | 02.4 — autorisation R2D2 Astra | Après tentative Sol sans livraison, l’utilisateur autorise explicitement « Utilise Astra avec [@R2D2] ». R2D2 GPT-6.3 Astra prend 02.4 sur Bernard uniquement. |
| 2026-12-23 | 02.4 — validation Bernard et extension | L’utilisateur confirme avoir testé `DepthWalkDemo.tscn` et que « c'est ok », puis demande « fait le pour les autres personnage ». Bernard 02.4 validé individuellement en F6; extension autorisée aux douze autres personnages. Les résultats détaillés par personnage ne sont pas encore communiqués; validation collective du lot complet reste à obtenir. |
| 2026-12-23 | 02.4 — lot collectif préparé et revu | R2D2 Astra prépare les douze autres personnages. James effectue la seconde revue; P3 corrigés, aucun défaut résiduel. Compilation .NET Debug code 0, zéro avertissement. Tests, import Godot et F6 utilisateur non exécutés. Contrôles à lancer depuis la racine : `pwsh -NoProfile -File ./tests/RoomMovement.ps1`; `dotnet build ./game/ManiacMansionReimagined.csproj`; `python tests/SpritePipeline.py` (attendu `SpritePipeline: OK`); `./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import`; `./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game res://scripts/Animations/DepthWalkDemo.tscn -- --verify-depth-cast` (après import, attendu `DepthCast: OK`, incluant BernardDepth); pour chaque personnage, `python tools/sprite/check.py <id>`. Démo F6 par personnage : `game/scripts/Animations/DepthWalkDemo.tscn`; contrôles F5 de clic au-dessus/dessous des pieds, inversion en cours de marche et redimensionnement. Attendus : code 0, aucun défaut moteur, directions face/dos conformes au déplacement Y, appuis et ancrage stables, orientation de repos conservée. Validation collective utilisateur toujours attendue. |
