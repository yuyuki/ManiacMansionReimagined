# Syd · sources de profil

[Planche fournie](../syd_turnaround_contact_v2.png) · [Profil et découpes](../../../../../tools/sprite/profiles/syd.json) · [Aperçu Godot](../../../../../docs/casting-profiles.png)

ImageGen, 22 décembre 2026. Génération non déterministe, graine indisponible. Les PNG conservés permettent de reconstruire les pièces et la scène. Les surfaces cachées et les mains ouvertes sont interprétées. Droits de diffusion à vérifier.

**FR** — Dessiner sur fond transparent les pièces séparées du profil droit, tête avec cou, bras entiers côté dos de main et paume, jambes et chaussures. Refaire le buste sans bras ni emmanchure visible dans `torso.png`. Reprendre aussi la tête du profil gauche. Dans yellow.png, conserver une fine bande de peau au-dessus de la chaussure jaune.

**EN** — Make a transparent wide landscape cutout puppet parts atlas, match exactly the RIGHT facing strict side profile of the supplied character. Professional clean thin black outlines and polished shaded cartoon art identical to reference. ONE horizontal row of separated, fully opaque inside, non touching pieces, wide transparent gaps. No text no floor no shadow. From left to right: 1 exact right-facing head including neck stub, no clothing. 2 second head facing LEFT matching fifth view, with neck. Next: strict right facing side profile armless headless torso from collar to waist including rounded small pants pelvis cap below waist. Next: ONE straight hanging arm from round shoulder to relaxed fingertips showing back of hand, next a matching hanging arm showing palm. Next: ONE isolated vertical straight single pants leg from round hip to hem, NO SHOE, side view. Finally ONE isolated shoe facing right flat on ground. Blond quiff sunglasses, black bomber jacket yellow shirt, slim black trousers, yellow lace up shoe. Preserve identity exactly. No complete characters. Redraw the side torso without arms or armholes. Include a short bare ankle above the yellow shoe.

Depuis la racine, Python 3.12 et Pillow, Node 24, Godot 4.8 .NET. [Commandes et import](../../../../../tools/sprite/README.md#commandes).

```powershell
python tools/sprite/prepare_parts.py syd
node tools/sprite/build.mjs syd
```

Le profil applique `mirror` à `arm_left` avant l’ombrage pour placer le pouce vers l’avant, paume visible.
