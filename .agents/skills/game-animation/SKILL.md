---
name: game-animation
description: "Préparer, importer et vérifier les animations de personnages et de décors Godot, sprites 2D et clips 3D."
---

# Produire une animation

1. Relever la source fournie, ses droits d’utilisation, le rôle du mouvement, les poses clés, la durée, la boucle, les transitions, la direction et les critères visuels. Conserver l’original. Documenter outils, versions, paramètres, chemins et commande de régénération dans docs si le procédé est nouveau.
2. Pour une planche 2D, vérifier dimensions, lignes, colonnes, ordre, marges, alpha, cadence et pivot. Relever les valeurs dans le code ou les métadonnées. Exemple actuel de Main.cs : grille 8 × 2, ligne 0, 10 images/s. Les garder configurables. Un recadrage par alpha exige de compenser l’offset du pivot pour stabiliser les pieds. Détecter les cases vides.
3. Préparer SpriteFrames pour AnimatedSprite2D, AnimationPlayer pour les pistes synchronisées, AnimationTree pour les mélanges utiles. Pour un rig 3D, vérifier axes, échelle, pose de repos, correspondance des os et mouvement de racine à l’import. Ne pas appliquer deux fois la translation.
4. Définir les passages repos → marche → repos, l’interruption et la reprise. Ne relancer un clip qu’au changement d’état. Aligner cadence et déplacement. Vérifier le miroir des accessoires asymétriques. Isoler l'état de lecture par instance.
5. Contrôler image par image puis à vitesse réelle sur plusieurs boucles. Vérifier silhouettes, raccord, appuis, glissement, détourage, ordre d’affichage, changements de direction et redimensionnement. Tester deux instances et une réimportation. Indiquer les contrôles visuels impossibles et joindre une capture si disponible.
