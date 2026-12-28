---
name: asset-pipeline
description: "Préparer, convertir, inventorier et importer des images, sons et médias dans Godot en conservant les sources et la traçabilité."
---

# Gérer les ressources

## Décors de pièces

- Utiliser [room_07.png](../../../game/assets/rooms/room_07.png) comme référence visuelle obligatoire. Même taille 1536 × 1024, vue frontale, volumes ombrés, contours nets, grain fin, couleurs saturées, sol dégagé. Documenter toute exception de style ou de dimensions.
- Repérer la pièce dans [V2_Room_Map.png](../../../Resources/Pictures/V2_Room_Map.png). Recadrer une copie temporaire, retirer le numéro du rendu et recomposer sans étirer. Comparer les deux faces des portes et leurs dispositifs avec les pièces voisines.
- Avant génération, relever dans [les scripts C](../../../Resources/Scripts/C/) objets, actions, répliques de lecture et d’examen, destinations, changements d’état et indices cachés. Recouper les variantes Txt par contenu, leur numérotation diffère. Distinguer identité confirmée et interprétation graphique.
- Pour tout personnage représenté dans un décor (portrait, photo, affiche, écran, emballage), consulter la [fiche de la pièce](../../../docs/decors-interactions.md) et vérifier son identité dans les sources. Si elle est établie, joindre à la génération la [référence graphique du personnage](../../../game/assets/sprites/references/) et préserver ses traits distinctifs. Si elle reste incertaine, le signaler sans attribuer de nom. Distinguer une consigne artistique d’une identification par le jeu.
- Contrôler le résultat à la taille de jeu, à côté du modèle et des autres représentations du même personnage. Consigner dans la fiche la source, le modèle utilisé et les écarts restants. Suivre les [raccords des portraits](../../../docs/decors-v2.md#portraits-et-personnages).
- Préserver la lisibilité des cibles sans dévoiler les solutions. Prévoir des calques pour les éléments animés ou amovibles. Contrôler le rendu et consigner les écarts comme dans [les quatre intérieurs](../../../docs/specs/archives/decors-12-13-26-38.md).

## Procédure générale

Les sources du dépôt se trouvent notamment dans `Resources/` (images de pièces, sprites, sons, scripts et références). ComfyUI est adapté à la génération, transformation et amélioration des images, Python aux conversions et traitements. Préserver la composition, la lisibilité et l’intention des décors tout en améliorant leur qualité visuelle.

1. Relever le chemin et la casse réels, la provenance, le format, la licence connue et les scènes consommatrices. L’[inventaire initial](../../../docs/resource_inventory.md) est un repère historique. Vérifier le disque avant de décider.
2. Conserver la source intacte. Séparer fichier de travail, sortie dérivée et ressource livrée dans game/assets/. Éviter les doublons lourds et les fichiers temporaires dans le projet. Résoudre les collisions de noms avant génération.
3. Documenter les versions des outils, les paramètres, la commande ou les étapes, l’entrée et la sortie. Si génération IA, conserver le prompt pertinent, les références autorisées et la graine si disponible. Signaler les étapes non déterministes.
4. Comparer source et sortie. Pour un décor, vérifier cadrage, points d’interaction et absence de numéro visible sur le dérivé. Pour un personnage de profil, suivre [sprite](../sprite/SKILL.md). Distinguer modèle, atlas source et pièces livrées. Contrôler transparence, pivots et faces cachées. Pour un son, vérifier à l’écoute le niveau, la saturation, la cohérence avec la scène, la durée et le raccord. Pour une ambiance, privilégier des variations naturelles et une durée suffisante pour ne pas entendre la même séquence revenir pendant le jeu. Ne jamais identifier un son original par son seul numéro : vérifier son contenu avant attribution.

   Pour les profils livrés, préférer les modes `--verify` de `prepare_parts.py` et `build.mjs` pour comparer les dérivés sans écriture ; `check.py --metadata-only` contrôle les métadonnées sans Godot. Vérifier le diff avant reconstruction. La vérification complète du pipeline utilise une copie temporaire (voir [commandes](../../../tools/sprite/README.md#commandes)).

5. Réimporter dans Godot. Vérifier les UID, les chemins res://, les références après réouverture et l’export ciblé. Inspecter le diff des paramètres d’import et exclure le cache .godot. Pour les clips, appliquer [game-animation](../game-animation/SKILL.md).
