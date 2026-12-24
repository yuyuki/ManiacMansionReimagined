# Assets modernises

Ce dossier contient les ressources pretes a etre integrees au jeu.

Ne pas y placer les originaux bruts sans raison: les originaux restent dans `Resources/`.

Organisation proposee:

- `rooms/`: pieces modernisees;
- `sprites/`: personnages, objets et animations modernises;
- `sounds/`: sons nettoyes ou adaptes.

Chaque asset important doit pouvoir etre relie a sa source originale et a son workflow de creation.


## Roue d’actions

`ui/actions.svg` contient 16 dessins vectoriels originaux sur une grille de 4 × 4 cases de 64 px. Godot 4.8 importe le SVG à l’échelle 1 comme texture transparente. Après modification, ouvrir le projet dans Godot pour réimporter la planche. Conserver les marges transparentes et les positions définies dans `OpeningSector.DrawIcon`, qui affiche chaque case en 32 × 32 px. La main « Prendre » reste dessinée en C#.

## Inventaire du jardin

`ui/inventory.svg` contient quatre dessins vectoriels originaux créés directement en SVG selon la maquette validée. De gauche à droite, les carrés de 128 px représentent la clé, le colis, les timbres et la lettre. Importer à l’échelle 1 dans Godot 4.8. `InventoryGrid` affiche chaque région en 68 × 68 px. Vérifier la clé avec le scénario `--yard` de `tests/Opening.gd`.

`Intro/doorbell.ogg` — Cloche en bronze du manoir au contact du bouton. Bruitage original Sound de 4,8 s, abaissé en hauteur pour une résonance plus grave. Export mono de 5,76 s sans boucle, fin en fondu. Conversion FFmpeg avec `-ac 1 -af asetrate=40000,aresample=48000,afade=t=out:st=5.3:d=0.46 -c:a libvorbis -q:a 6`. À l’écoute, le fichier local `sound39.ogg` ne correspondait pas au carillon attendu.
