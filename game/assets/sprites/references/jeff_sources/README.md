# Jeff — sources et fabrication / sources and production

[Modèle et contact](../jeff_turnaround_contact_v1.png) · [Profil mesuré](../../../../../tools/sprite/profiles/jeff.json) · [Démo](../../jeff/demo.tscn) · [Vidéo](../../../../../docs/jeff-profile.mp4)

Les sprites fournis [de face](../../../../../resources/Sprites/spr00379.bmp) et [de profil](../../../../../resources/Sprites/spr00380.bmp) donnent la coiffure, le costume et les pieds nus. L’[atlas de Bernard](../bernard_sources/parts.png) guide le style. ImageGen a préparé les dessins en plusieurs passes. Modèle exact et graine indisponibles. Pour reconstruire les PNG actuels, réutiliser les fichiers conservés. Une génération à partir des consignes peut varier.

The supplied front and side sprites define Jeff's identity. Bernard's atlas guides the drawing style. ImageGen produced the artwork in several passes. The exact model and seed are unavailable. Use the retained sources for repeatable builds.

## Consignes résumées / Prompt summaries

| Sortie | Français | English |
|---|---|---|
| `parts.png` | Adapter le surfeur blond au style de Bernard. Séparer tête, torse, bras, jambe et pied. Garder la tête et le torse pour le montage final. | Adapt the blond surfer to Bernard's shading. Separate head, shirt, arm, leg and foot. Retain the head and shirt for the final rig. |
| `jeff_turnaround_contact_v1.png` | Reprendre cet atlas. Dessiner face, profil droit, dos et contact de marche sur une ligne de sol commune. | Use the atlas to draw front, right profile, back and heel strike at a common scale. |
| `inside.png` | Dessiner la paume gauche ouverte, la face intérieure du short et le pied intérieur. Conserver le bras gauche. | Draw the relaxed open left palm, inner shorts and foot. Use the left arm. |
| `arm_right_open.png` | Remplacer le poing par une main ouverte, vue de dos, doigts détendus sous le poignet. | Replace the fist with an open right hand, back facing the viewer and relaxed fingers. |
| `legs.png` | Réunir short, genou, mollet, cheville et pied en une seule pièce continue. Trois jambes de profil à droite à même échelle, extérieure avec poche, extérieure sans poche, intérieure avec voûte plantaire. | Draw three continuous waist-to-toe legs facing right, matching in scale. Show the outside with a cargo pocket, the other outside without the pocket, and the inside with an arch. |

La planche de modèle précède les corrections des mains et des jambes. Les sources finales priment. Les trois jambes font 272 × 682 px après découpe. Pour la marche à gauche, le maillage proche reçoit la face extérieure sans poche. La face intérieure reste en arrière-plan. Le clip parcourt 237,864 px par cycle de 1,08 s. Les orteils ne disposent pas d’os individuels.

The model sheet predates the hand and leg corrections. Final parts take precedence. All three leg textures use 272 × 682 px. The near mesh uses the pocketless exterior for leftward motion. The inner leg stays behind. One 1.08 s cycle covers 237.864 px. Toes are not individually rigged.
