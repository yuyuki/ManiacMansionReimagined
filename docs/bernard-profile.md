# Bernard de profil — repos et marche

[Capture en jeu](bernard-room.jpg) · [Vidéo de 10 s](bernard-profile.mp4) · [Détails du profil](bernard-profile-details.png) · [Ourlets](bernard-profile-ourlets.png) · [Spécification de fabrication](specs/archives/2026-12-20-animation-personnages-2d.md)

Dans Godot 4.8 .NET, ouvrir `game/project.godot`. F5 lance l’ouverture du jeu. Pour la [cuisine jouable](../game/scenes/rooms/room_07.tscn), lancer F6 sur la scène 07. Cliquer à droite, puis à gauche du personnage. F6 sur la [démo](../game/assets/sprites/bernard/demo.tscn) montre le cycle automatique dans les deux sens.

```mermaid
flowchart LR
    A[Huit pièces PNG] --> B[bernard.tscn]
    B --> C[Démo]
    B --> D[Jeu]
    C --> E[Repos 3 s puis deux cycles et miroir]
    D --> F[Repos]
    F -->|Clic dans la pièce| G[Marche]
    G -->|Nouvelle cible| G
    G -->|Arrivée| F
```

Le [personnage](../game/assets/sprites/bernard/bernard.tscn) partage ses clips entre les deux scènes. Le jeu projette les pieds dans la pièce et parcourt 261,12 pixels de décor par seconde. La démo ajoute son propre fond et son ombre. Le demi-tour utilise un miroir instantané. Le visage reste fixe.

Pour reconstruire la scène depuis la racine, lancer `node tools/sprite/build.mjs bernard`. Le générateur remplace le personnage et sa démo. Reporter les ajustements dans le script avant de relancer. Pour la vidéo, enregistrer la démo en 960 × 540 à 30 images/s pendant 300 images avec le mode Movie Maker de Godot puis encoder la séquence PNG en H.264 avec FFmpeg.
