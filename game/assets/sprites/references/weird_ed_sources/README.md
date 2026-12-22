# Weird Ed · sources de profil

[Planche fournie](../weird_ed_turnaround_contact_v1.png) · [Profil et découpes](../../../../../tools/sprite/profiles/weird_ed.json) · [Aperçu Godot](../../../../../docs/casting-profiles.png)

ImageGen, 22 décembre 2026. Génération non déterministe, graine indisponible. Un atlas unique `parts.png` (1024 × 1920, RGBA) regroupe les cinq dessins à leur résolution source. La jambe gauche est dérivée par ombrage. Les surfaces cachées et les mains ouvertes sont interprétées. Droits de diffusion à vérifier.

**FR** — Dessiner sur fond transparent les pièces séparées du profil droit, tête avec cou, bras entiers côté dos de main et paume, jambes et chaussures. Refaire le buste sans bras ni emmanchure visible et dessiner une jambe entière, pantalon vert froncé rentré dans la botte noire lacée. Le maillage affine le revers et articule le pied.

**EN** — Draw the right-facing head and neck, armless uniform with epaulet and chest pocket, and two hanging arms showing the back of the hand and the palm. Draw one continuous leg with gathered green trousers tucked into a tall black lace-up boot. Pack all five transparent pieces into `parts.png` without resizing.

Depuis la racine, Python 3.12 et Pillow, Node 24, Godot 4.8 .NET. [Commandes et import](../../../../../tools/sprite/README.md#commandes).

```powershell
python tools/sprite/prepare_parts.py weird_ed
node tools/sprite/build.mjs weird_ed
```
