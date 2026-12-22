# Wendy · sources de profil

[Planche fournie](../wendy_turnaround_contact_v3.png) · [Profil et découpes](../../../../../tools/sprite/profiles/wendy.json) · [Aperçu Godot](../../../../../docs/casting-profiles.png)

ImageGen, 22 décembre 2026. Génération non déterministe, graine indisponible. Les PNG conservés permettent de reconstruire les pièces et la scène. Les surfaces cachées et les mains ouvertes sont interprétées. Droits de diffusion à vérifier.

**FR** — Dessiner sur fond transparent les pièces séparées du profil droit, tête avec cou, bras entiers côté dos de main et paume, jambes et chaussures. Refaire le buste sans bras ni emmanchure visible dans `torso.png`. Reprendre aussi la tête du profil gauche, les boucles bleues et les manches bouffantes. Dégager la cheville au-dessus de la basket blanche.

**EN** — Make a transparent wide landscape cutout puppet parts atlas, match exactly the RIGHT facing strict side profile of the supplied character. Professional clean thin black outlines and polished shaded cartoon art identical to reference. ONE horizontal row of separated, fully opaque inside, non touching pieces, wide transparent gaps. No text no floor no shadow. From left to right: 1 exact right-facing head including neck stub, no clothing. 2 second head facing LEFT matching fifth view, with neck. Next: strict right facing side profile armless headless torso from collar to waist including rounded small pants pelvis cap below waist. Next: ONE straight hanging arm from round shoulder to relaxed fingertips showing back of hand, next a matching hanging arm showing palm. Next: ONE isolated vertical straight single pants leg from round hip to hem, NO SHOE, side view. Finally ONE isolated shoe facing right flat on ground. Adult 23 year old woman, curly dark bob, blue earring, fitted pink top, puff sleeve attached to each arm. Charcoal fitted trouser leg, white sneaker including small flesh ankle stub. Preserve identity exactly. No complete characters. Redraw the side torso without arms or armholes. Leave several centimetres of ankle visible.

Depuis la racine, Python 3.12 et Pillow, Node 24, Godot 4.8 .NET. [Commandes et import](../../../../../tools/sprite/README.md#commandes).

```powershell
python tools/sprite/prepare_parts.py wendy
node tools/sprite/build.mjs wendy
```

[Raccords en marche](../../../../../docs/wendy-fit.png) · Le pivot de tête place le cou derrière le col. Le contour `torsoUV` suit le bord du haut rose. Les rangées `hipProfile` et `legUV` maintiennent le pantalon sous ce bord avant de suivre la cuisse.

Les deux captures montrent la marche vers la droite. À gauche, la jambe droite avance et laisse voir un fin croissant de la hanche éloignée. À droite, la jambe gauche avance et le contour proche masque le second arrondi. Le décalage de l’os `FarHip` revient à zéro au repos.

[Marche et ralenti](../../../../../docs/wendy-walk.mp4) · Capture Godot 4.8 de 122 instants du clip `walk`, vue complète et détail synchronisés. Montage FFmpeg à 60 images/s, deux cycles à vitesse normale puis un à vitesse réduite au quart. Les poids de hanche et de genou répartissent la flexion du legging sur les deux jambes.

[Contact droit, de gauche à droite](../../../../../docs/wendy-contact-comparison.png) · Planche V3, ancien rendu, nouveau rendu. La jambe arrière garde les appuis du cycle Godot.

**Variante ImageGen** — `leg.png` reprend la pièce de jambe issue du rectangle [1652,94,1814,654] de `parts.png`, préparée en 186 × 574. Lisser le tissu sous la fesse, sans pli oblique. Garder la couture, le genou et la cheville. Les deux jambes utilisent la nouvelle pièce. L’atlas initial reste intact.

**EN** — Smooth the charcoal leggings below the rounded seat, removing the diagonal fold. Keep the seam, knee and ankle. Both legs use the revised transparent piece.
