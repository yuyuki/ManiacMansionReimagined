---
name: sprite
description: "Créer ou ajuster un personnage 2D de profil dans ManiacMansionReimagined, avec atlas, squelette Godot, repos, marche et contrôles visuels. Utiliser sur demande de sprite de personnage, notamment $sprite Jeff ou le texte /sprite Jeff."
---

# Sprite de personnage

Prendre le nom après la commande comme personnage cible. Distinguer une création, une correction ciblée et une simple régénération. Appliquer le choix de mode du projet déjà donné. Ne pas remplacer le personnage de la scène principale sauf demande explicite.

Pour les autres orientations et actions, suivre le [contrat commun](../../../docs/architecture.md#contrat-commun-des-animations) et [game-animation](../game-animation/SKILL.md). Ce guide traite des dessins et du générateur de profil.

## Préparer

- Lire le [guide de fabrication](../../../docs/specs/2026-12-20-animation-personnages-2d.md) et les [champs du générateur](../../../tools/sprite/README.md). Utiliser un identifiant stable en minuscules. Vérifier le diff et les fichiers existants avant écriture.
- Rechercher les sources fournies dans le dossier `Sprites/` des ressources originales (vérifier la casse), les indications des scripts et `game/assets/sprites/references/`. Vérifier l’identité sur les images. Pour des fichiers homonymes, privilégier les chemins exacts fournis. Si aucune référence d’identité n’est disponible pour un personnage existant, demander le dessin pertinent. Préserver les originaux.
- Sur un personnage déjà livré, partir de son profil JSON et de ses images retenues. Pour une correction de main, conserver le reste des pièces et des poses. Modifier la source de la pièce ou sa variante JSON. Les PNG de `parts/` et les scènes générées sont réécrits à la reconstruction. Éviter de régénérer l’atlas entier.

## Fabriquer

1. Suivre les [poses utiles](../../../tools/sprite/README.md#poses-utiles). Partir du profil droit au repos. Utiliser le contact si disponible et limiter les vues complémentaires aux ambiguïtés visibles. Reprendre le niveau de finition de Bernard, en conservant la morphologie et la palette propres au sujet. Examiner particulièrement mains et pouces, épaules, hanches, pieds et accessoires asymétriques.
2. Préparer les pièces RGBA et leurs variantes dans `game/assets/sprites/references/<id>_sources/`. Pour une génération assistée, utiliser ImageGen si disponible ou un outil autorisé, inspecter chaque sortie et noter sources, consignes FR/EN et limites. Voir [Jeff](../../../game/assets/sprites/references/jeff_sources/README.md). Les faces proche et éloignée ne se confondent pas avec les deux directions de déplacement.
3. Créer ou ajuster `tools/sprite/profiles/<id>.json`. Partir du profil le plus proche. Mesurer les rectangles, dimensions visibles, pivots, poids du bassin, appuis et rythme. Vérifier le contour à alpha ≥ 128. Pour des pieds nus, privilégier une pièce continue de la taille aux orteils avec `integratedFeet`. Si une poche de jambe n’existe que d’un côté, prévoir une face extérieure sans poche avec `oppositeLeg`. Aligner ses contours et ses articulations avant le miroir du moteur.
4. Pour toute modification du générateur commun, vérifier Bernard, Dave, Jeff et Razor. Depuis la racine, suivre les [commandes de reconstruction et de contrôle](../../../tools/sprite/README.md#commandes). Préparer les PNG, construire la scène et importer dans Godot selon les droits disponibles. En mode direct, lancer les contrôles du personnage et de Bernard. Pour un agent nommé, transmettre les tests et la démo des étapes 4 et 5 à l’utilisateur, puis examiner les résultats reçus. Un échec de portée demande un réglage de trajectoire. Ne pas neutraliser les contrôles ni mettre à jour automatiquement l’étalon.
5. Examiner visuellement les deux profils au repos, en contact et en passage. Comparer la ligne cou–épaule au modèle. En cas de bosse, [isoler le bras éloigné](../../../tools/sprite/README.md#raccord-cou-et-épaule) avant de retoucher le torse. Vérifier le poids du corps, le retour du pied, le sens des mains, les raccords et la poche en mouvement. Contrôler deux boucles en démo. Si une direction diffère, vérifier le retour vers la direction de départ.
6. Livrer le profil, les ressources, la démo, les références traçables et un aperçu. Citer résultats mesurés et limites. Conserver essais et captures de contrôle temporaires hors dépôt.
