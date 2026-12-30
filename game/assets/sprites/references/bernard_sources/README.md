# Bernard — sources des pièces / source art

[Guide de production](../../../../../docs/specs/archives/2026-12-20-animation-personnages-2d.md)

ImageGen, modèle et graine non consignés. Ces images sont les entrées conservées de la préparation déterministe des huit pièces. Les versions antérieures mentionnées dans les consignes historiques ont été retirées. Les droits de diffusion des références externes restent à vérifier.

ImageGen, model and seed unavailable. These images are the retained inputs for deterministic preparation of the eight parts. Earlier drafts mentioned in historical prompts have been retired. Check external reference rights before distribution.

## front_idle_v1.png · back_idle_v1.png (02.1)

ImageGen intégré, 22 décembre 2026, modèle et graine non exposés. Images RGBA 1024 × 1536. Entrées conservées : `../bernard_turnaround_concept_v3.png` (les deux vues), puis `front_idle_v1.png` en complément pour harmoniser le dos. Dérivés `bernard/parts/front_idle.png` et `back_idle.png` via `python tools/sprite/prepare_parts.py bernard` ; rectangles, taille et pivots dans `tools/sprite/profiles/bernard.json`. Hauteur visible cible de 1450 pixels source (464 pixels pièce à l'échelle 0,32). Les propositions artistiques et la comparaison de l'échelle sont à valider dans `bernard/orientation_demo.tscn` avec F6 avant les animations.

Built-in ImageGen, 22 December 2026, model version and seed unavailable. RGBA 1024 × 1536. Shared reference `../bernard_turnaround_concept_v3.png`, with `front_idle_v1.png` as an additional input for the back view. Rebuild derivatives using the command above. Artwork and scale comparison require user review in Godot.

- Face — vue strictement de face, identité et proportions de la V3, bras relâchés, mains anatomiques, pieds à plat sur la même ligne, sourire neutre, transparence sans ombre. / Strict front view, preserve V3 identity and proportions, arms relaxed, accurate hands, both feet flat on one baseline, neutral smile, transparent without ground shadows.
- Dos — vue strictement de dos, conserver peau, cheveux, bretelles, poches arrière et chaussures de la V3, même pose que la face, pouces vers les cuisses, aucun visage ni nœud papillon visible, transparence sans ombre. / Strict back view, preserve skin, hair, suspenders, rear pockets and shoes, match front pose, thumbs toward thighs, no visible face or bowtie, transparent without ground shadows.

Recalage 02.1 — Les V1 brutes ont la ceinture trop haute. Dans chaque variante, `verticalFit` associe une ligne du dessin recadré à une ligne du dérivé, depuis le haut en pixels. Repères successifs : col, épaule, bord de manche, haut et bas de ceinture, doigts, genou, chaussure. Le générateur redimensionne chaque bande depuis la source avec Pillow/Lanczos. Au repos du profil, le bassin est à 593 px du sol, le pivot de torse 55 px plus haut et le centre de ceinture environ 8 px au-dessus du pivot. Avec le sol à 1454, viser 798 pour la ceinture et 1126 pour le genou. Comparer les quatre vues dans la démo.

02.1 alignment — Each `verticalFit` pair maps a cropped source row to an output row, in pixels from the top. Landmarks are collar, shoulder, sleeve edge, belt edges, fingertips, knee and shoe. Pillow resamples each band from the original crop using Lanczos. The resting side rig sets the target belt centre at row 798 and knee at 1126, with the ground at 1454. Review all four views in the demo.

## parts.png

Références historiques V1 de profil et marche V2. Demande résumée en français — cinq pièces droites, isolées à la même échelle sur fond transparent, profil droit. Tête avec cou, torse sans bras, bras droit avec manche, jambe avec ourlet, chaussure plate. Préserver lunettes, nœud papillon, bretelles et ombrage. Aucun guide ni ombre au sol.

Original prompt using the V1 profile and V2 walk
```text
Create a professional 2D cutout animation puppet parts atlas using the EXACT character design and rendering of the supplied turnaround center profile, for the rightward walk of reference 2. Transparent background. Landscape. This is a separated body parts kit, not a walk sheet. ONLY FIVE isolated parts in a SINGLE horizontal row evenly spaced, generous transparent gap between each. Each part is straight upright, facing screen RIGHT, no tilt. All drawn in proportion to each other. From LEFT to RIGHT:
1. The entire profile HEAD with neck, black hair and glasses and smile, exact match to center head of reference 1, isolated, neck ends at bottom, no shirt.
2. ARMLESS white shirt TORSO only side profile facing right, bowtie, yellow suspenders, belt, short navy pants hip ending just below belt. NO arms or sleeves or head or legs.
3. ONE complete relaxed hanging straight ARM from rounded white short shirt sleeve cap through bare elbow to loosely curled fist pointing down.
4. ONE long straight navy trouser leg, rounded top at hip joint to cuff at ankle, NO foot. 
5. ONE brown leather shoe flat in strict side profile toe pointing right, no leg.
Separate all pieces, no overlaps, no labels, no shadows on ground, no guides. High quality crisp dark outlines, rich dimensional cartoon shading.
```

## arm_left_palm_raw.png · shoe_left_raw.png

Bras gauche isolé, manche blanche, paume visible, cinq doigts et pouce à gauche avant inversion. Chaussure gauche isolée, face intérieure, pointe à droite, cuir et contour cohérents avec la droite. Fond transparent.

Original prompts for the left arm and inside shoe
- Variantes créées avec l'outil ImageGen intégré (images de travail brutes sauvegardées ici; génération non déterministe). Prompt bras: « isolated left arm for Bernard, white short sleeve, palm facing viewer, five visible fingers, thumb toward image left, same proportions, outlines, palette and pixel-art finish as the supplied Bernard parts; transparent background; no other body parts or objects ». Référence: turnaround Bernard, atlas `parts.png`, guide de correction des bras.
- Prompt chaussure: « isolated left shoe for Bernard, toe pointing right, show the inner/opposite side rather than mirroring the right shoe; preserve source palette/material and pixel-art outline, slightly different toe/heel contour and panel details; transparent background, no leg or other objects ». Référence: chaussure droite atlas et phases pied gauche de `bernard_walk_right_v4`.
