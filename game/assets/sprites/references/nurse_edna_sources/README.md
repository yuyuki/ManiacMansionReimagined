# Sources du sprite Nurse Edna

## Entrées et sorties

- Référence fournie, conservée intacte : `../nurse_edna_turnaround_contact_v1.png` (face, profil droit, dos et contact de marche).
- `edna_rest_profile_v1.png` : pose droite au repos générée, 1024 × 1536, transparence RGBA.
- `parts.png` : atlas transparent généré, 1221 × 1289, puis alpha inférieur à 32 mis à zéro. Rectangles et tailles retenus dans `tools/sprite/profiles/nurse_edna.json` : tête, buste-robe, jambe-chaussure et bras proche.
- Parties cachées et surfaces arrière synthétisées. Le profil gauche utilise le miroir du personnage entier. Seule la jambe éloignée reçoit encore un assombrissement dans le profil.
- Retouches ImageGen du 22 décembre 2026 à partir des deux bras initiaux de 192 × 476 px. Le droit provenait du rectangle [770, 680, 994, 1266] de l’atlas, le gauche de son miroir ombré [0.86, 0.93]. Les deux nouvelles sources RGBA de 797 × 1974 px remplacent ces découpes dans le profil. Le miroir de la paume oriente les deux pouces vers l’avant au repos.

### Retouches des mains — consignes résumées FR / EN

- `arm_right_thumb.png` — Conserver la manche, le poignet et le dos de la main. Ajouter un pouce bleu distinct à droite des quatre doigts. / Preserve sleeve, cuff and back of hand. Add a distinct blue thumb to the right of the four fingers.
- `arm_left_palm.png` — Conserver la manche et le poignet. Montrer la paume bleue de face, ses plis, le pouce à gauche de l’image et quatre doigts détendus. / Keep sleeve and cuff. Show the blue palm facing the viewer with palm creases, thumb on image left and four relaxed fingers.
- Source et prompts générés le 22 décembre 2026 avec ImageGen. Graine non fournie. L’original n’a pas été modifié.

## Prompts

### Pose droite au repos — EN

> Create a single full-body right-facing strict side-profile resting pose sprite of the same nurse character Edna from the provided reference sheet. Preserve her recognizable face, blue skin, black rectangular glasses, small dark mole on cheek, white curled hair, nurse cap with red cross, white long-sleeve dress, dark belt with square buckle, white cuffs, and white shoes. Match the reference's comic illustration style, proportions, palette, facial expression, outline weight, and fabric shading. She is short and stout. Arms hang naturally at her sides, hands visible, legs straight and both feet planted flat on the same baseline. Face and toes point to the right. Character only, centered, no background, no cast shadow, no text, no labels, no border. Transparent background. High-resolution clean cutout with crisp antialiased edges.

### Pose droite au repos — FR

> Créer une pose unique en pied, de profil strict tourné vers la droite, au repos, pour la même infirmière Edna que sur la planche de référence. Préserver son visage reconnaissable, sa peau bleue, ses lunettes noires rectangulaires, le petit grain de beauté sur la joue, ses cheveux blancs bouclés, sa coiffe d’infirmière avec croix rouge, sa robe blanche à manches longues, sa ceinture sombre à boucle carrée, ses poignets blancs et ses chaussures blanches. Reprendre le style de bande dessinée, les proportions, la palette, l’expression, l’épaisseur des contours et les ombres du tissu de la référence. Silhouette trapue et de petite taille. Bras relâchés le long du corps, mains visibles, jambes droites, deux pieds à plat sur la même ligne de sol. Visage et pointes des pieds vers la droite. Personnage seul, centré, sans fond, ombre portée, texte, étiquette ni cadre. Fond transparent. Détourage propre haute résolution aux bords anticrénelés nets.

### Atlas 2 × 2 — EN

> Create a clean 2D rig parts atlas of the exact same Edna nurse character and style from the references. Transparent background. Arrange FOUR separate non-overlapping right-facing profile cutout parts in a spacious 2x2 grid, no labels, no text, no boxes, no shadows. TOP LEFT: head only, including nurse cap with red cross, white curled hair, blue face, black rectangular glasses, cheek mole, chin and short neck ending at the collar line. TOP RIGHT: torso only, no head and no arms; include both shoulder caps, white long-sleeve dress body, dark belt with square buckle, and the complete hanging bell-shaped dress skirt down to its hem. BOTTOM LEFT: one continuous bare blue leg with white low nurse shoe, from hip end at top to flat foot; strict right-facing side profile. BOTTOM RIGHT: one complete near-side arm from shoulder seam to blue hand, white sleeve, buttoned cuff, strict right-facing side profile, relaxed straight down. All four parts must be separate, with ample transparent padding between them, all facing right, same scale and proportions as the original Edna model, crisp matching comic outlines and shading. Do not include any background.

### Atlas 2 × 2 — FR

> Créer un atlas propre de pièces pour squelette 2D, avec exactement la même infirmière Edna et le même style que dans les références. Fond transparent. Disposer QUATRE pièces de profil droit distinctes et sans chevauchement dans une grille 2 × 2 aérée, sans étiquette, texte, boîte ni ombre. EN HAUT À GAUCHE : tête seule, avec coiffe et croix rouge, cheveux blancs bouclés, visage bleu, lunettes noires rectangulaires, grain de beauté, menton et cou court terminé à la ligne du col. EN HAUT À DROITE : buste seul, sans tête ni bras ; inclure les deux emmanchures, le corps de robe blanche à manches longues, la ceinture sombre à boucle carrée et toute la jupe évasée jusqu’à l’ourlet. EN BAS À GAUCHE : une jambe bleue continue avec chaussure blanche basse, du haut de la hanche au pied à plat, profil strict vers la droite. EN BAS À DROITE : un bras proche complet, de la couture d’épaule à la main bleue, manche blanche, poignet boutonné, profil strict vers la droite, relâché vers le bas. Les quatre pièces restent séparées avec une marge transparente suffisante, toutes tournées à droite, à la même échelle et avec les mêmes proportions que le modèle Edna, contours de bande dessinée et ombrage assortis. Aucun fond.

## Reconstruction

```powershell
python tools/sprite/prepare_parts.py nurse_edna
node tools/sprite/build.mjs nurse_edna
```

Les sorties `game/assets/sprites/nurse_edna/parts/`, `nurse_edna.tscn` et `demo.tscn` sont dérivées et régénérables.

Le profil reprend les proportions de la deuxième vue du turnaround. La tête et les manches sont redimensionnées séparément dans les variantes du profil JSON. La quatrième vue guide la foulée, le déroulé des chaussures et la flexion du coude avant. Les mains gardent les doigts ouverts de l’atlas pendant la marche.
