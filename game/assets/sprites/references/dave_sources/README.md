# Dave · Profil / Side view

[Modèle / Model](../dave_turnaround_contact_v1.png) · [Atlas](parts.png) · [Profil / Rig](../../../../../tools/sprite/profiles/dave.json) · [Démo / Demo](../../dave/demo.tscn) · [Vidéo / Video](../../../../../docs/dave-profile.mp4)

Le [sprite 321 fourni](../../../../../Resources/Sprites/spr00321.bmp) confirme les cheveux bruns, le blouson bleu, le haut gris rayé et les baskets blanches. Le modèle du dépôt guide les proportions. L’[atlas de Bernard](../bernard_sources/parts.png) sert de guide de découpage. Droits des sources à vérifier avant diffusion.

The supplied sprite identifies the brown hair, blue jacket, striped shirt and white shoes. The existing model sets proportions. Bernard's atlas guides part separation. Confirm source rights before distribution.

## ImageGen · Consigne résumée / Prompt summary

Reprendre le deuxième dessin du modèle de Dave en profil droit strict. Isoler sur fond transparent, en une rangée, tête souriante avec cou, buste sans bras avec col relevé et bassin, bras droit main détendue vue de dos, bras gauche paume visible, jambe de jean droite et deux baskets de profil pointant à droite. Pouces vers la droite, doigts vers le bas. Conserver les contours et les ombres peintes.

Match Dave's second pose in strict right profile. Separate one row of transparent cutouts, smiling head with neck, armless jacket with raised collar and hip stub, right arm showing the back of the hand, left arm showing the palm, straight jeans leg and two flat sneakers facing right. Thumbs to the right, fingers down. Preserve outlines and painted shading.

Modèle exact et graine indisponibles. FFmpeg N-126416 a réduit le halo du PNG généré avec `format=rgba,lut=a='clip((val-64)*255/128,0,255)'`. L’atlas RGBA de 2172 × 724 px conserve le seuil de découpe à 128. Réutiliser cet atlas pour [reconstruire les pièces et la scène](../../../../../tools/sprite/README.md) avec `$id = 'dave'`.

Exact model and seed unavailable. The FFmpeg filter above removes low-alpha haze while preserving the 128 threshold. Rebuild from the saved atlas for repeatable results. The two shoes have very similar stitching. The jeans use one silhouette for both legs.
