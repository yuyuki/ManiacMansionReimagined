# Générateur de sprites de profil

Dans Codex, demander `$sprite Jeff`. Le projet reconnaît aussi le texte `/sprite Jeff` si l’interface le transmet. La [skill](../../.agents/skills/sprite/SKILL.md) accompagne la création des dessins. Les scripts reconstruisent le résultat à partir de dessins déjà préparés.

## Poses utiles

`idleArmAngle` fixe l’angle de repos des deux bras en radians avant respiration. Chez [Sandy](profiles/sandy.json), la main tombe devant le short pour dégager le contour de la hanche. Sans ce champ, les bras gardent leur décalage habituel.

`walkArmAngle` fixe l’angle moyen du balancement en radians (0,13 par défaut). Le réduire avance les deux bras sans changer l’amplitude `armSwing` ni l’alternance avec les jambes. Vérifier la position des mains aux deux contacts et au passage.

Sur une épaule nue comme celle de [Sandy](profiles/sandy.json), conserver le modelé peint sur le buste. Les réglages optionnels `shoulderFade` (bras proche) et `neckFade` (buste devant le cou) indiquent les hauteurs de transition de transparent à opaque en pixels de texture. Pour le cou, placer des sommets de `torsoUV` aux deux hauteurs sur chaque bord. Pour le bras, terminer le fondu avant la première rangée du coude. Vérifier la jonction sous le menton et le contour extérieur du bras aux deux extrêmes du balancement.

Pour un bipède comme Bernard, Dave ou Jeff, commencer par vérifier le profil JSON et les sources retenues. Une reconstruction à l’identique ne demande aucune nouvelle pose. Pour une correction, conserver les sources validées et isoler la zone concernée. Pour un nouveau personnage, réutiliser les vues disponibles et préparer uniquement ce qui manque.

| Dessin | Quand le préparer | Ce qui doit être visible |
| --- | --- | --- |
| Profil droit strict au repos | Vue de travail à reprendre ou à préparer à partir du modèle fourni | Personnage entier, regard horizontal, bras relâchés, mains lisibles, pieds légèrement décalés à plat sur la même ligne de sol. |
| Contact vers la droite | Conseillé pour préciser la démarche. À défaut, contrôler le premier contact produit par le squelette. | Même échelle et proportions. Talon droit devant, pointe droite relevée, talon gauche levé, pointe gauche au sol. Bras gauche devant, bras droit derrière. |
| Détail ou profil gauche | Si le miroir fausse un élément visible ou si une surface cachée reste ambiguë | Montrer seulement le côté manquant, par exemple la poche, une mèche ou la face intérieure d’une chaussure. |
| Face, dos, trois quarts | Pour lever un doute sur le modèle ou préparer une autre orientation | Ces vues ne participent pas au calcul des deux clips de profil. |

Une pose de référence ne fournit pas les surfaces cachées. Pour reconstruire le personnage, il faut le profil JSON, `parts.png` et les fichiers indiqués par `variants.file`. Préparer une tête avec cou, un buste avec bassin sans bras, deux bras complets (dos de main proche, paume éloignée), deux jambes et, si séparées, deux chaussures. Prévoir du recouvrement aux articulations. Les variantes dérivées par `from` ne nécessitent aucun dessin supplémentaire.

- [Bernard](profiles/bernard.json) et [Dave](profiles/dave.json) utilisent huit pièces finales, dont la jambe éloignée dérivée de la proche.
- [Jeff](profiles/jeff.json) en utilise sept. Ses pieds font partie des jambes. La troisième jambe est une texture de remplacement sans poche pour le sens gauche.
- [Razor](profiles/razor.json) utilise sept pièces, dont une seconde tête et des jambes avec pieds intégrés ; le script de robe adapte l’ourlet aux genoux.

Le miroir inverse tout le personnage. `oppositeLeg` remplace la jambe proche de Jeff et `oppositeHead` la tête de Razor. Pour tout autre accessoire asymétrique, prévoir la variante et son changement de côté dans la scène avant de valider les deux sens. Voir le [contrat commun](../../docs/architecture.md#contrat-commun-des-animations).

### Poses à vérifier dans Godot

Le générateur calcule 16 poses de respiration et 24 de marche. La clé de fermeture répète la première. Aucune planche de 40 dessins à fournir.

1. Au repos, vérifier la respiration, les pieds fixes et les raccords.
2. En numérotant de 1 à 24, comparer les contacts 1 et 13 puis les passages 7 et 19. Les jambes échangent leurs rôles après 12 poses. Le bras opposé avance. Suivre chaque main avant et après le croisement pour distinguer une occultation naturelle d’une pièce absente.
3. Vérifier amorti, remontée du bassin, poussée sur l’avant-pied et retour du pied libre. Examiner le raccord 24 → 1, deux boucles dans chaque sens, le demi-tour et l’arrêt. Vérifier les accessoires après le retour au sens initial.

Les captures de `check.py` commencent à zéro. Les poses 1 et 13 correspondent à `walk_00.png` et `walk_12.png`. Examiner les passages autour de `walk_06.png` et `walk_18.png`. Le suffixe `_reverse` indique le sens gauche. La démo démarre la marche à 0,175 s dans le clip. Son premier affichage ne correspond donc pas au premier contact.

Pour une démarche spéciale, une action ou une morphologie différente, identifier d’abord ce que le squelette doit faire. Demander uniquement les appuis, contacts avec l’objet ou silhouettes impossibles à déduire.

### Genou et retour du pied

Les phases sont numérotées de 0 à 23 par jambe, avec un décalage de 12 pour la gauche.

- `preserveKnee` ajoute un os à mi-angle entre cuisse et tibia. Il conserve la largeur du genou en flexion.
- `calfVolume` règle l’élargissement du mollet en flexion sur une jambe nue. Les poids sont plus forts sous le genou pour ne pas entraîner le short. Voir [Jeff](profiles/jeff.json). Ce réglage exige `preserveKnee` et exclut `trouserEase`.
- `calfBlend` répartit ce volume de façon symétrique à 20, 40 et 80 px de part et d’autre du pli. Les trois poids décroissent entre 1 et 0. [Sandy](profiles/sandy.json) utilise cette option pour adoucir le creux sans déplacer la rotule.
- `kneeWeights` règle l’influence de l’os du genou à 20 et 40 px de l’articulation. Les paires `front` et `rear` sont décroissantes et comprises entre 0 et 1. Pour le legging de [Wendy](profiles/wendy.json), contrôler la continuité de la courbe de la cuisse à la rotule aux phases 5 à 8 et 17 à 20, y compris entre deux clés.
- `trouserEase` exige `preserveKnee`. Le recul du bord arrière au centre du genou vaut ce nombre de pixels de dessin multiplié par le carré du sinus de la demi-flexion. Le pli s’étale sur les rangées voisines. Prendre [Michael](profiles/michael.json) comme référence pour un pantalon raide. Omettre le champ pour une jambe nue comme celle de Jeff.
- `squareSwingFoot` ajuste ensemble l’angle du pied et la hauteur de cheville pour conserver la garde au sol. Vérifier 90° entre tibia et semelle ou plante aux phases 15 à 18. Avec `toe`, mettre les deux dernières valeurs de `release` à zéro. Examiner les transitions 14 et 19 à 20, le pli arrière et le col des chaussures dans les deux sens.

## Commandes

En mode direct, exécuter les contrôles disponibles. Avec un agent nommé, transmettre les commandes de test et la démo à l’utilisateur. Distinguer les résultats mesurés des vérifications en attente.

Depuis la racine avec Python 3.12, Pillow 12.2, Node.js 24 et Godot .NET 4.8. Le contrôle utilise une carte graphique et la fenêtre Godot, sans option headless. Pour un autre exécutable, ajouter `--godot <chemin>` à la commande de contrôle.

### Vérification des dérivés sans écriture ni Godot

```powershell
$id = 'jeff'
python tools/sprite/prepare_parts.py $id --verify
node tools/sprite/build.mjs $id --verify
python tools/sprite/check.py $id --metadata-only
python tests/SpritePipeline.py
```

Les trois premières commandes comparent les pixels RGBA, les scènes reconstruites et les métadonnées du clip. `SpritePipeline.py` vérifie les quatre profils dans une copie temporaire, y compris les refus et la reproductibilité. Attendus : code retour 0, aucune écriture des dérivés livrés ; le test affiche `SpritePipeline: OK`.

### Reconstruction et contrôle visuel

```powershell
$id = 'jeff'
python tools/sprite/prepare_parts.py $id
node tools/sprite/build.mjs $id
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
python tools/sprite/check.py $id
python tools/sprite/check.py bernard
```

Les deux premières commandes réécrivent les PNG de `parts/`, puis `<id>.tscn` et `demo.tscn`. Avant de les lancer, vérifier les retouches locales. Corriger les sources, le profil ou le générateur pour que les modifications survivent à la reconstruction. Pour changer uniquement le rythme, commencer à `build.mjs` si les PNG sont à jour. Pour une simple vérification, utiliser les commandes ci-dessus puis importer pour les contrôles visuels. Si le générateur commun change, contrôler la reproductibilité et les rendus de Bernard, Dave, Jeff et Razor séparément. Arrêter la séquence à la première erreur pour éviter de tester d’anciens fichiers.

Ouvrir `game/assets/sprites/<id>/demo.tscn` et lancer F6. F5 conserve Bernard. Pour garder les captures, ajouter `--output <nouveau-dossier>` hors du projet. En cas d’échec, indiquer le personnage, le sens, le clip, l’indice, la mesure obtenue et la capture si disponible.

### Contrôles du lecteur commun

```powershell
pwsh -NoProfile -File ./tests/AnimationContract.ps1
pwsh -NoProfile -File ./tests/AnimationPlayback.ps1
pwsh -NoProfile -File ./tests/RoomMovement.ps1
```

F6 sur `game/scripts/Animations/AnimationPlaybackDemo.tscn` vérifie deux instances, refus, interruption, annulation et réentrée. Un avertissement de clip absent y est intentionnel. Attendus : messages `OK` et aucune erreur moteur. En F5, vérifier clic, inversion pendant la marche, arrêt et resize de Bernard. Les démos de profil restent les contrôles visuels des silhouettes et appuis.

```mermaid
flowchart LR
    A[Sources RGBA] --> B[prepare_parts.py]
    C[Profil JSON] --> B
    C --> D[build.mjs]
    B --> V[Vérification des pixels et scènes]
    D --> V
    V --> M[Contrat de métadonnées]
    M --> G
    B --> E[Pièces]
    D --> F[Personnage et démo]
    E --> G[Import Godot]
    F --> G
    G --> H[render.gd]
    H --> I[check.py]
    J[Silhouettes validées de Bernard] --> I
```

## Créer un profil

Dupliquer uniquement [bernard.json](profiles/bernard.json) ou [jeff.json](profiles/jeff.json) sous un nouvel identifiant ASCII minuscule. Les identifiants acceptent aussi chiffres et tirets bas après la première lettre. Le champ `name` nomme la racine Godot. Le nom du fichier détermine les répertoires. Mesurer sur le dessin cible. Voir la [spécification](../../docs/specs/archives/2026-12-20-animation-personnages-2d.md).

| Champs | Signification et unités |
|---|---|
| `atlas`, `crops` | Taille exacte de `references/<id>_sources/parts.png` en RGBA, puis rectangles [gauche, haut, droite exclue, bas exclu]. |
| `variants` | `file` du même dossier et `box` facultative avant redimensionnement à `size`, ou `from` pour une pièce déjà préparée. `mirror` retourne horizontalement la pièce. `shade` applique un dégradé de multiplicateurs RVB de gauche à droite. Placer les dépendances de `from` et `fitTo` avant leurs utilisations. `fitTo` recadre et aligne les parties opaques sur le canevas d’une pièce existante. |
| `head`, `torso`, `torsoUV` | Pivots locaux XY dans les PNG et contour du torse sous forme de couples UV successifs en pixels. `headOffset` est relatif au buste. `headLayer` est relatif au niveau 4. |
| `arms`, `leg` | Largeur, hauteur, pivot X et Y. Même canevas pour les jambes. `shoulders` donne les attaches au buste, `armLength` la longueur jusqu’au coude, `segment` la longueur commune cuisse et tibia. R désigne le côté proche du profil source, L le côté éloigné. |
| `hipProfile`, `waist` | Chaque rangée contient une hauteur et un tableau `[poids du buste, largeur relative, poids arrière facultatif]`. Le poids arrière (0 à 1) stabilise le contour du short et rejoint le poids normal au centre. Le décalage XY dépend du poids normal. Les rangées précèdent le genou moins 80 px. |
| `farHipOffset` | Facultatif, 0 par défaut. Une valeur positive applique aussi le profil de taille à la jambe éloignée. L’os `FarHip` recule proportionnellement à l’avance du genou proche, avec un coefficient en pixels source. Comparer les contacts 0 et 12 de Wendy. |
| `ankleRows`, `hemLift` | Chaque rangée indique Y, poids du pied, décalage X, largeur, pente avant et trois luminosités facultatives. Monter l’ourlet côté lacets. Pour une jambe continue, monter le poids du pied jusqu’à 1 à hauteur de cheville et garder ce poids jusqu’aux orteils. |
| `feet`, `leftScale`, `soles`, `footDepth` | Pivots des pieds, échelle de la variante arrière, points de contact XY autour de chaque cheville après mise à l’échelle et profondeur au repos. Supprimer `feet` et `leftScale` si le pied est intégré. |
| `toe` | Option de flexion commune aux deux pieds. `pivot` en pixels XY depuis la cheville après mise à l’échelle. `roll` donne les quatre angles du pied aux phases 10 à 13 en radians. Les orteils compensent cette rotation jusqu’à `flexLimit` si présent. `release` donne les trois flexions résiduelles en vol aux phases 14 à 16. |
| `integratedFeet` | Pour Jeff, chaque PNG et chaque maillage de jambe vont de la taille aux orteils. Les os Foot restent actifs. Ne pas fournir `shoe` ou `shoe_left`. Les rangées doivent couvrir toute la hauteur du PNG. |
| `oppositeLeg` | Active la variante extérieure `leg_reverse` dans le sens gauche. La dessiner orientée vers la droite avant le miroir Godot. La jambe éloignée reste la face intérieure. |
| `scale`, `stride`, `cycle`, `rest` | Échelle, longueur de deux pas en pixels de dessin, secondes par cycle de marche et de repos. Dans CharacterView, régler Stride à `stride × scale`. |
| `armSwing`, `lean`, `stance`, `breath`, `hipDrop` | Amplitude des bras et inclinaison en radians, demi-écart des pieds au repos, respiration et abaissement supplémentaire en marche en pixels de dessin. |
| `frontElbowFlex` | Flexion supplémentaire du coude en radians quand le bras avance. Maximale au sommet du balancement avant, nulle au repos et en arrière. Valeur par défaut de 0. |

Le modèle commun reste celui d’un bipède de profil en 24 poses, avec 16 poses de repos. Pour un costume ou des membres de structure différente, étendre les maillages et la cinématique avant de réutiliser le générateur.

## Contrôles visuels

### Raccord cou et épaule

1. Comparer les deux profils au modèle, au repos et aux deux extrêmes du balancement des bras. Repérer toute bosse supplémentaire entre le cou et la poitrine.
2. Garder la pose fixe et masquer temporairement `Skeleton/arm_left` dans Godot. Si la bosse disparaît, ajuster `shoulders.L` dans le profil avant de régénérer la scène. Mesurer le recul et la hauteur sur le personnage concerné. Si elle persiste, isoler les autres pièces avant de modifier le dessin.
3. Rétablir le bras et comparer les mêmes poses. Vérifier que l’épaule reste raccordée au buste et que le bras ne traverse pas le cou. Les contrôles automatiques des pivots ne détectent pas ce défaut de silhouette.

### Appuis et silhouettes

Avec `toe`, les os ToeR et ToeL déforment la chaussure de Dave et Bernard ou le pied intégré de Jeff. Pendant la poussée, le talon se lève et le pivot de l’avant-pied reste en place dans le décor. Le contrôle mesure son déplacement horizontal entre les phases 9 et 13 (tolérance 1,1 px), vérifie la flexion aux phases 12 et 13 puis le retour de la flexion locale à zéro dès la phase 17, même si le pied reste incliné en vol. Examiner aussi la courbure de la semelle sur la vidéo.

Les 40 poses sont rendues dans chaque sens sur fond transparent. Contrôler le cadre, la présence de matière à 3 px des pivots, la continuité de la silhouette et la hauteur au sol. Isoler ensuite les deux pieds du profil source. Tolérance de 1 px pour les 60 appuis, de 1,1 px de glissement horizontal pendant l’appui à plat. Avec `oppositeLeg`, le contrôle de la face opposée compare les limites visibles à 2 px près et sept sections à 4 px près, puis vérifie que la cuisse change après réflexion.

`bernard-reference.json` contient les empreintes des 40 silhouettes du profil droit approuvé, prises avant la généralisation sur fond transparent à 480 × 560. Chaque bloc de 8 × 8 pixels vaut un bit selon son opacité moyenne. Tolérance de cinq blocs par pose. Cette référence est indépendante des builds. Les contrôles ne jugent ni l’identité ni la qualité du dessin. Vérifier les mains, le naturel des appuis et les accessoires sur la vidéo.

## Robe et marche de [Razor](profiles/razor.json) et [Nurse Edna](profiles/nurse_edna.json)

Pour la robe longue d’Edna, activer `skirt` et `longDress` ensemble. La ceinture reste fixe sur le buste. Les genoux guident le volume médian et les tibias guident chaque bord de l’ourlet. Le talon arrière soulève le tissu pendant le retour du pied. Vérifier les poses 02 à 06 et 14 à 18 dans les deux sens. Les marges de tissu sont calibrées sur le dessin d’Edna. Le mode `longCoat` reste réservé à la blouse de Fred.

Avec `skirt`, le torse rectangulaire inclut la robe. [Le script](../../game/assets/sprites/skirt.gd) conserve le haut, puis adapte la largeur et la hauteur de l’ourlet aux genoux après chaque mélange. Avec `oppositeHead`, fournir `head_reverse` sur le même canevas, orientée à droite avant le miroir.

- `legUV` associe à une hauteur du maillage le couple [ligne de texture, centre X]. Aligner la rotule sur le pivot du genou. Conserver les lignes de texture croissantes et les points de semelle inchangés.
- `hipShift` règle le déplacement horizontal en pixels de dessin, compensé dans le calcul des appuis. `sway` règle le balancement du buste en radians.
- `dropCurve` donne les douze abaissements du bassin par pas. `recovery` donne les dix triplets [X, hauteur libre, angle] du retour du pied, en pixels de dessin et radians, sans remise à l’échelle.
