# Générateur de sprites de profil

Dans Codex, demander `$sprite Jeff`. Le projet reconnaît aussi le texte `/sprite Jeff` si l’interface le transmet. La [skill](../../.agents/skills/sprite/SKILL.md) accompagne la création des dessins. Les scripts reconstruisent le résultat à partir de dessins déjà préparés.

## Commandes

Depuis la racine avec Python 3.12, Pillow 12.2, Node.js 24 et Godot .NET 4.8. Le contrôle utilise une carte graphique et la fenêtre Godot, sans option headless. Pour un autre exécutable, ajouter `--godot <chemin>` à la commande de contrôle.

```powershell
$id = 'jeff'
python tools/sprite/prepare_parts.py $id
node tools/sprite/build.mjs $id
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
python tools/sprite/check.py $id
python tools/sprite/check.py bernard
```

Les deux premières commandes remplacent les pièces puis les scènes du seul identifiant demandé. Ouvrir `game/assets/sprites/<id>/demo.tscn` et lancer F6. F5 conserve Bernard. Pour garder les captures, ajouter `--output <nouveau-dossier>` hors du projet. Les anciens points d’entrée de Bernard restent disponibles.

```mermaid
flowchart LR
    A[Sources RGBA] --> B[prepare_parts.py]
    C[Profil JSON] --> B
    C --> D[build.mjs]
    B --> E[Pièces]
    D --> F[Personnage et démo]
    E --> G[Import Godot]
    F --> G
    G --> H[render.gd]
    H --> I[check.py]
    J[Silhouettes validées de Bernard] --> I
```

## Créer un profil

Dupliquer uniquement [bernard.json](profiles/bernard.json) ou [jeff.json](profiles/jeff.json) sous un nouvel identifiant ASCII minuscule. Les identifiants acceptent aussi chiffres et tirets bas après la première lettre. Le champ `name` nomme la racine Godot. Le nom du fichier détermine les répertoires. Mesurer sur le dessin cible. Voir la [spécification](../../docs/specs/2026-12-20-animation-personnages-2d.md).

| Champs | Signification et unités |
|---|---|
| `atlas`, `crops` | Taille de `references/<id>_sources/parts.png`, puis rectangles [gauche, haut, droite exclue, bas exclu]. |
| `variants` | `file` du même dossier et `box` facultative avant redimensionnement à `size`, ou `from` pour une pièce déjà préparée. Options `mirror` et `shade` pour les multiplicateurs de couleur gauche et droit. `fitTo` recadre et aligne les parties opaques sur le canevas d’une pièce existante. |
| `head`, `torso`, `torsoUV` | Pivots locaux XY dans les PNG et contour du torse sous forme de couples UV successifs en pixels. `headOffset` est relatif au buste. `headLayer` est relatif au niveau 4. |
| `arms`, `leg` | Largeur, hauteur, pivot X et Y. Même canevas pour les jambes. `shoulders` donne les attaches au buste, `armLength` la longueur jusqu’au coude, `segment` la longueur commune cuisse et tibia. R désigne le côté proche du profil source, L le côté éloigné. |
| `hipProfile`, `waist` | Rangées de texture, poids du buste et largeur relative. Décalage XY à soustraire en fonction du poids du buste. Les rangées doivent précéder le genou moins 80 px. |
| `ankleRows`, `hemLift` | Chaque rangée indique Y, poids du pied, décalage X, largeur, pente avant et trois luminosités facultatives. Monter l’ourlet côté lacets. Pour une jambe continue, monter le poids du pied jusqu’à 1 à hauteur de cheville et garder ce poids jusqu’aux orteils. |
| `feet`, `leftScale`, `soles`, `footDepth` | Pivots des pieds, échelle de la variante arrière, points de contact XY autour de chaque cheville après mise à l’échelle et profondeur au repos. Supprimer `feet` et `leftScale` si le pied est intégré. |
| `toe` | Option de flexion commune aux deux pieds. `pivot` en pixels XY depuis la cheville après mise à l’échelle. `roll` donne les quatre angles du pied aux phases 10 à 13 en radians. Les orteils compensent cette rotation jusqu’à `flexLimit` si présent. `release` donne les trois flexions résiduelles en vol aux phases 14 à 16. |
| `integratedFeet` | Pour Jeff, chaque PNG et chaque maillage de jambe vont de la taille aux orteils. Les os Foot restent actifs. Ne pas fournir `shoe` ou `shoe_left`. Les rangées doivent couvrir toute la hauteur du PNG. |
| `oppositeLeg` | Active la variante extérieure `leg_reverse` dans le sens gauche. La dessiner orientée vers la droite avant le miroir Godot. La jambe éloignée reste la face intérieure. |
| `scale`, `stride`, `cycle`, `rest` | Échelle, longueur de deux pas en pixels de dessin, secondes par cycle de marche et de repos. Dans CharacterView, régler Stride à `stride × scale`. |
| `armSwing`, `lean`, `stance`, `breath`, `hipDrop` | Amplitude des bras et inclinaison en radians, demi-écart des pieds au repos, respiration et abaissement supplémentaire en marche en pixels de dessin. |

Le modèle commun reste celui d’un bipède de profil en 24 poses, avec 16 poses de repos. Pour un costume ou des membres de structure différente, étendre les maillages et la cinématique avant de réutiliser le générateur.

## Contrôles visuels

Avec `toe`, les os ToeR et ToeL déforment la chaussure de Dave et Bernard ou le pied intégré de Jeff. Pendant la poussée, le talon se lève et le pivot de l’avant-pied reste en place dans le décor. Le contrôle mesure son déplacement horizontal entre les phases 9 et 13 (tolérance 1,1 px), vérifie la flexion aux phases 12 et 13 puis le retour à plat dès la phase 17. Examiner aussi la courbure de la semelle sur la vidéo.

Les 40 poses sont rendues dans chaque sens sur fond transparent. Contrôler le cadre, la présence de matière à 3 px des pivots, la continuité de la silhouette et la hauteur au sol. Isoler ensuite les deux pieds du profil source. Tolérance de 1 px pour les 60 appuis, de 1,1 px de glissement horizontal pendant l’appui à plat. Le contrôle de la face opposée compare les limites visibles à 2 px près et sept sections à 4 px près, puis vérifie que la cuisse change après réflexion.

`bernard-reference.json` contient les empreintes des 40 silhouettes du profil droit approuvé, prises avant la généralisation sur fond transparent à 480 × 560. Chaque bloc de 8 × 8 pixels vaut un bit selon son opacité moyenne. Tolérance de cinq blocs par pose. Cette référence est indépendante des builds. Les contrôles ne jugent ni l’identité ni la qualité du dessin. Vérifier les mains, le naturel des appuis et les accessoires sur la vidéo.
