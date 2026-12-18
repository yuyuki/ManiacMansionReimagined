# Sprites modernisés

Inventaire des sprites disponibles dans `game/assets/sprites/`.

## Bernard

- [bernard_walk_right_bras_corriges_v2.jpg](bernard/bernard_walk_right_bras_corriges_v2.jpg) : planche de marche existante utilisée dans la [scène du prototype](../../scenes/main.tscn) pour Bernard. Elle comporte huit poses réparties en quatre colonnes et deux rangées, sur fond blanc opaque.
  - Godot construit l’animation en mémoire à l’aide de [SpriteFramesFactory](../../scripts/Animations/SpriteFramesFactory.cs). Le traitement rend transparent le fond presque blanc connecté au coin supérieur gauche et découpe les huit cellules dans l’ordre de lecture, à 10 images par seconde. Le fichier JPEG source reste intact.
  - Le pivot des pieds est configuré dans la scène. Vérifier la transparence, l’alignement des pieds et la continuité de la marche dans `room_07` avant de valider le rendu.
- [Bernard T-Pose.png](bernard/Bernard%20T-Pose.png) : image existante servant de référence visuelle secondaire.
- [bernard_turnaround_concept_v1.png](bernard/bernard_turnaround_concept_v1.png) : référence artistique face, profil et dos approuvée comme direction visuelle du personnage. Sa validation finale précède toute nouvelle animation. Il s’agit d’un concept distinct de la planche utilisée pour le prototype. Voir sa [provenance et son prompt de génération](bernard/bernard_turnaround_concept_v1.md).

## Notes

- Les ressources originales restent dans `Resources/Sprites/` et servent de références d’identité visuelle. La provenance détaillée des images modernes existantes reste à documenter.
- Ajouter ici chaque nouveau sprite modernisé pour garder l’inventaire à jour.
