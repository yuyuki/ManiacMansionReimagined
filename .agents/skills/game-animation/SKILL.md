---
name: game-animation
description: "Préparer, importer et vérifier les animations de personnages et de décors Godot, sprites 2D."
---

# Produire une animation

Pour les bipèdes de profil du projet, suivre [sprite](../sprite/SKILL.md) et les [poses utiles](../../../tools/sprite/README.md#poses-utiles). Construire les clips à partir des pièces et du profil JSON. Une planche de référence ne déclenche pas un import SpriteFrames. Réserver cette voie aux animations livrées image par image. Les agents nommés préparent les contrôles pour l’utilisateur et examinent les résultats communiqués.

Appliquer le [contrat commun](../../../docs/architecture.md#contrat-commun-des-animations) aux personnages, objets et décors. Déclarer les clips et orientations réellement disponibles ; choisir explicitement repos sûr ou refus pour une demande indisponible. Respecter les priorités terminal > cinématique > action > marche > repos. Annuler la destination de marche lors d’une interruption supérieure et restaurer le repos dans l’orientation stable à la fin ou à l’annulation. Préserver la phase lors d’un miroir du même clip. Pour les actions à marqueurs, identifier le geste et son instant ; la logique du jeu valide l’effet et gère interruption et répétition. Superposer parole et clignement uniquement si leurs pistes sont compatibles (extension prévue).

1. Relever la source fournie, ses droits d’utilisation, le rôle du mouvement, les poses clés, la durée, la boucle, les transitions, la direction et les critères visuels. Conserver l’original. Documenter outils, versions, paramètres, chemins et commande de régénération dans docs si le procédé est nouveau.
2. Pour une planche 2D, vérifier dimensions, lignes, colonnes, ordre, marges, alpha, cadence et pivot. Relever les valeurs dans le code ou les métadonnées. Les garder configurables. Un recadrage par alpha exige de compenser l’offset du pivot pour stabiliser les pieds. Détecter les cases vides.
3. Choisir selon le support. Utiliser SpriteFrames avec AnimatedSprite2D pour une planche, Skeleton2D et Bone2D pour des pièces articulées. Synchroniser les pistes avec AnimationPlayer. Pour deux clips, son fondu peut suffire. Réserver AnimationTree aux mélanges et transitions qui le justifient.
4. Définir les passages repos → marche → repos, l’interruption et la reprise. Ne relancer un clip qu’au changement d’état. Aligner cadence et déplacement. Vérifier le miroir des accessoires asymétriques. Isoler l'état de lecture par instance.
5. Contrôler image par image puis à vitesse réelle sur plusieurs boucles. Vérifier silhouettes, raccord, appuis, glissement, détourage, ordre d’affichage, changements de direction et redimensionnement. Tester deux instances et une réimportation. Indiquer les contrôles visuels impossibles et joindre une capture si disponible.

## Animation par squelette 2D

En marche de profil, maintenir le volume du genou. Adapter la profondeur du pli à la raideur du pantalon et conserver le creux anatomique sur une jambe nue. Au milieu du retour libre, orienter le pied à 90° du tibia. Préserver le déroulé au sol. Voir les [contrôles de profil](../sprite/SKILL.md#genou-et-pied-de-profil).

Pour un nouveau personnage, suivre la [fiche de fabrication](../../../docs/specs/archives/2026-12-20-animation-personnages-2d.md). Les références validées sont dans `game/assets/sprites/references/`. Vérifier le chemin complet en présence de fichiers homonymes.

- Distinguer planche de référence et pièces réellement utilisées. Comparer proportions, profil, mains et accessoires. Valider une orientation avant de multiplier les vues.
- Fixer l’origine au sol. Vérifier les poses de repos locales des os, les pivots, le recouvrement des articulations et les profondeurs sur fond opaque. Attacher les éléments rigides avec Sprite2D.
- Pour un membre continu, répartir les poids du Polygon2D autour du coude ou du genou. Contrôler les UV, les chemins des os, la somme des poids par sommet et la silhouette en flexion maximale.
- Pour la marche, examiner contact, amorti, passage et point haut de chaque côté. En déplacement, comparer la vitesse du personnage à la distance parcourue par le pied en appui divisée par sa durée, à la même échelle. Contrôler aussi les fondus de départ et d’arrêt.
