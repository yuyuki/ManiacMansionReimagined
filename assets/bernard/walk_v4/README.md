# Marche vers la droite V4 — 18 décembre 2026

[Animation](walk.webp) · [Repères animés](sides.webp) · [Planche de contrôle](sides.png) · [Planche finale](../../../game/assets/sprites/bernard/bernard_walk_right_v4.png)

La V4 propose 24 poses en une seconde, contre 8 dans la référence. Lire les six colonnes de gauche à droite puis passer à la ligne suivante. Le PNG transparent de 2304 × 2176 px contient quatre lignes de cellules de 384 × 544 px. Le pivot au sol est (180, 530) depuis le coin supérieur gauche de chaque cellule.

## Fabrication

```mermaid
flowchart LR
  A[Turnaround V1 et marche V2] --> B[Pièces dessinées avec image_gen]
  B --> C[Articulation des 24 poses]
  C --> D[Contrôle rouge et bleu]
  C --> E[Planche transparente V4]
```

Les deux références fournies dans `game/assets/sprites/bernard/` sont `bernard_turnaround_concept_v1.png` pour le profil et `bernard_walk_right_bras_corriges_v2.jpg` pour la coordination. Le dessin des pièces est non déterministe, sans graine disponible. Garder `parts.png` pour reproduire exactement les points d’articulation.

Depuis la racine, avec Node 24.14.0 et FFmpeg N-126416-g9997fd0606 dans le PATH, lancer `node assets/bernard/walk_v4/render.mjs`. Cette commande remplace les deux planches V4 et leurs aperçus WebP. Le script calcule la flexion des genoux à partir des chevilles et du bassin. Les deux rendus utilisent les mêmes poses.

## Contrôle

En pose 1 la jambe droite rouge avance et le bras droit recule. En pose 13 le côté gauche bleu prend le relais. Vérifier les croisements aux poses 7 et 19 et le raccord 24 → 1. Les 24 cellules sont occupées et la ligne de sol mesurée varie de 529 à 530 px. Chaque WebP contient 24 images sur 999 ms.

La foulée théorique vaut 316,8 px à taille native. À 180 px/s et 24 images/s, une échelle de 0,568 constitue un point de départ. Le glissement pendant le déroulé du pied reste à vérifier dans Godot. La scène est inchangée.

## Consigne image_gen

```text
Create a professional 2D cutout animation puppet parts atlas using the EXACT character design and rendering of the supplied turnaround center profile, for the rightward walk of reference 2. Transparent background. Landscape. This is a separated body parts kit, not a walk sheet. ONLY FIVE isolated parts in a SINGLE horizontal row evenly spaced, generous transparent gap between each. Each part is straight upright, facing screen RIGHT, no tilt. All drawn in proportion to each other. From LEFT to RIGHT:
1. The entire profile HEAD with neck, black hair and glasses and smile, exact match to center head of reference 1, isolated, neck ends at bottom, no shirt.
2. ARMLESS white shirt TORSO only side profile facing right, bowtie, yellow suspenders, belt, short navy pants hip ending just below belt. NO arms or sleeves or head or legs.
3. ONE complete relaxed hanging straight ARM from rounded white short shirt sleeve cap through bare elbow to loosely curled fist pointing down. 
4. ONE long straight navy trouser leg, rounded top at hip joint to cuff at ankle, NO foot. 
5. ONE brown leather shoe flat in strict side profile toe pointing right, no leg.
Separate all pieces, no overlaps, no labels, no shadows on ground, no guides. High quality crisp dark outlines, rich dimensional cartoon shading.
```
