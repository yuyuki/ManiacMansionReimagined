# Dr Fred — sources des pièces / source art

ImageGen intégré, 22 décembre 2026 ; modèle et graine non exposés. Référence du projet [Fred V3](../dr_fred_turnaround_contact_v3.png). Les droits de diffusion des références historiques restent à vérifier. Les PNG de source sont conservés sans retouche ; la découpe et le redimensionnement sont déterministes.

Built-in ImageGen, 22 December 2026; model version and seed unavailable. Project reference: Fred V3 linked above. Historical reference distribution rights require verification. Source PNGs are kept intact; crops and resampling are deterministic.

## parts.png (1536 × 1024, RGBA)

- FR — un atlas horizontal isolant six pièces : tête bleue de profil droit avec lunettes et réflecteur, blouse droite sans boutons, blouse gauche à douze boutons rouges orientée à droite avant miroir, bras avec manche blanche et dos de main bleu, jambe gris sombre et chaussure blanche. Respecter les proportions et la finition du modèle, transparence sans ombre.
- EN — one horizontal atlas of six isolated parts: right-profile blue head with glasses and reflector, plain right coat, left coat with twelve red buttons oriented right before mirroring, sleeved arm with blue back of hand, dark-grey trouser leg and white shoe. Match reference proportions and finish, transparent with no shadows.

## inside.png (2172 × 724, RGBA)

- FR — deux variantes à partir du même atlas et de V3 : bras complet avec paume visible, pouce à gauche avant inversion ; chaussure blanche de profil droit, face intérieure, semelle à plat.
- EN — two variants based on the same atlas and V3: complete arm with visible palm, thumb on the left before reflection; right-facing inside shoe with flat sole.

## Reconstruction / rebuild

```powershell
python tools/sprite/prepare_parts.py dr_fred
node tools/sprite/build.mjs dr_fred
```

Profil `tools/sprite/profiles/dr_fred.json` : rectangles en pixels, mise à l'échelle 0,41, pivots, semelles, cadence (1,12 s), respiration (3,2 s) et stride (688 px source, 282,08 px pièce). La variante de blouse garde le même canevas UV pour la réflexion et bénéficie de la déformation de la partie inférieure de `skirt.gd`. Les pièces et les scènes générées sont dans `game/assets/sprites/dr_fred/`. Démo `demo.tscn` à ouvrir avec F6 pour examiner les deux sens et les raccords. Génération réussie ; contrôle visuel utilisateur et tests en attente.

Profile coordinates are in source pixels; scale, stance, stride, sole points and timing are in the JSON file. The coat uses the same UV canvas in each direction and follows the leg-driven fabric deformation. Generated parts and scenes are stored under `game/assets/sprites/dr_fred/`. Rebuild successful; user checks and visual approval pending.
