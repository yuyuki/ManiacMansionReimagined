# Sandy · profil V2

Pour contrôler le short, aligner les poses sur le bassin, masquer les bras et comparer le repos aux deux contacts et aux passages. Le contour arrière suit une courbe de Bézier cubique dans le repère du bassin, de la ceinture à l’ourlet, avec les points (−68, −82), (−99, −38), (−103, 12) et (−77, 70). Les rangées de `hipProfile` et `legUV` échantillonnent cette courbe. Le poids arrière décroît progressivement vers la cuisse pour laisser l’avant du short suivre le pas.

[Modèle fourni](../sandy_turnaround_contact_v2.png) → ImageGen → [atlas RGBA](parts.png) → [profil](../../../../../tools/sprite/profiles/sandy.json) → [démo F6](../../sandy/demo.tscn).

Le deuxième dessin donne les proportions au repos, le quatrième sert à comparer le contact. Le profil gauche utilise le miroir. Les deux bras ont des mains distinctes. Les jambes partagent le même dessin, assombri au second plan. Le profil aligne la rotule, conserve le pli arrière et redresse la basket par rapport au tibia pendant le retour libre.

Pour reconstruire depuis l’atlas conservé, suivre les [commandes](../../../../../tools/sprite/README.md#commandes) avec `$id = 'sandy'`. Une nouvelle génération IA peut varier. Comparer les phases 14 à 20, le raccord du short et les appuis à [l’aperçu](../../../../../docs/sandy-profile.png).

## Consigne ImageGen

Créer sur fond transparent six pièces séparées en ligne à partir du profil droit de Sandy V2, adulte de 23 ans. Respecter les traits, les ombres et les proportions. Tête blonde avec barrettes rouges et cou, buste sans bras avec bandeau vert et taille du short, bras droit main de dos, second bras paume visible, jambe de profil du short noir à la cheville, basket blanche à plat avec amorce de cheville. Intérieurs opaques, sans texte ni ombre portée.

Create a wide transparent cutout sprite parts atlas from this supplied Sandy V2 artwork. Match EXACT second view profile, same face hair proportions, polished cartoon shading black ink. Adult 23. ONE horizontal row of SIX separate non touching pieces, generous gaps. From left to right: 1 exact right facing head with blonde bob and red clips, neck stub. 2 armless headless side profile torso facing right, from base of neck to hips, green bandeau top bare midriff and waistband of black shorts including rounded black pelvis cap. 3 ONE hanging straight bare arm rounded shoulder to relaxed fingertips back of hand visible. 4 matching hanging arm palm visible. 5 ONE vertical straight bare leg in strict side view from rounded black shorts hip through bare knee and calf to ankle, NO foot. 6 ONE flat white sneaker facing right with tiny skin ankle stub. No other pieces, no complete characters, no shadows or text. All interiors opaque. Keep faithful to reference.
