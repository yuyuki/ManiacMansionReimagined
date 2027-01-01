# Décors du plan V2 · 28 décembre 2026

[Contrôle de fidélité des 40 décors](decors-interactions.md) · Interactions, sources et retouches à prévoir avant intégration.

Les 31 fonds fixes complètent les neuf images existantes de [game/assets/rooms](../game/assets/rooms/). Les 40 repères du [plan V2](../Resources/Pictures/V2_Room_Map.png) ont désormais un PNG. Les variantes absentes du plan, les gros plans d’interface et les animations restent séparés. Les pièces 03, 04, 05, 07 et 08 ont maintenant une scène jouable avec F6.

## Tester une pièce avec F6

Dans Godot .NET 4.8, compiler le projet, ouvrir [scenes/rooms](../game/scenes/rooms/) puis lancer `room_NN.tscn` avec **F6**. Les numéros suivent le plan V2. **F5** conserve la sélection des personnages.

- [01 · Jardin](../game/scenes/rooms/room_01.tscn) et [44 · Clôture](../game/scenes/rooms/room_44.tscn) héritent de `opening.tscn`. Les interactions sont disponibles immédiatement. Les touches 1, 2 et 3 sélectionnent Dave, Razor et Bernard. Au départ du jardin, Dave a franchi le portail et ses amis sont encore à la clôture. La route utilise `room_44.png` en plein cadre. Cliquer à gauche sous le panneau pour entrer par la droite du jardin. Le shader commun de `opening.tscn` harmonise les reflets des barreaux des deux PNG. La caméra suit le jeune actif uniquement à l’horizontale, même dans les marches. Molette vers le bas pour la vue entière, vers le haut pour revenir au suivi. Double toucher sur écran tactile.
  - **01 · Vue rapprochée** — [Panorama](../game/assets/rooms/details/yard_panorama.png) de 2 172 × 724 px, généré avec ImageGen le 1er janvier 2027 à partir de [la vue entière](../game/assets/rooms/room_01.png). Consigne résumée — redessiner en 3:1 les lignes 383 à 940, de la corniche du porche à la pelouse, en conservant la composition, le double battant, les accessoires et la clôture. Génération non déterministe, graine indisponible. Le zoom ×1,69 cadre toute la hauteur du panorama. La vue entière reste disponible pour la tour et la lune.
  - **Raccord** — Dans [opening.tscn](../game/scenes/opening.tscn), `panorama_uv` recale les hauteurs du linteau, du seuil, des marches et de la boîte sur les coordonnées historiques. Le calque interactif partage ce matériau pour réutiliser les détails du nouveau dessin. Après remplacement, contrôler les deux vues avec F6, le paillasson, le battant, le colis, la grille d’aération et le fanion.
- [10 · Hall](../game/scenes/rooms/room_10.tscn) lance Dave près de la double porte ouverte. Les autres restent à la clôture. Clic gauche pour franchir une porte ouverte, clic droit ou appui long pour choisir une action. [Parcours et interactions](interactions.md#hall).
- [03 · Salon](../game/scenes/rooms/room_03.tscn) lance Dave dans le salon. Ouvrir le poste pour voir le tube, puis comparer Dave et Bernard au retrait. Sous la radio, contrôler le tiroir du lecteur et les effets de la piste 25 via le coffre de débogage.
- [05 · Bibliothèque](../game/scenes/rooms/room_05.tscn) lance Dave dans le noir près de la porte du salon. Repérer le reflet de la poignée de sortie, puis [équiper la torche et chercher les deux interrupteurs](solution-test.md#6-salon-03-bibliothèque-05-cachot-04-et-sous-sol-08). Contrôler les halos séparés puis cumulés, la lecture de l’avis au centre, le panneau à gauche et le téléphone à droite.
- [04 · Cachot](../game/scenes/rooms/room_04.tscn) lance Dave dans le cachot. Marche, inventaire, changement de jeune et interactions de porte sont disponibles. La porte 126 mène au [sous-sol 08](../game/scenes/rooms/room_08.tscn) quand elle est ouverte.
- [07 · Cuisine](../game/scenes/rooms/room_07.tscn) lance Dave devant la porte et Edna au frigo. Les deux autres jeunes restent à la clôture. F6 fonctionne en français et en anglais. La porte du hall relie les deux pièces; la porte vers 37 n’offre pas encore de passage. Voir [cuisine et test](interactions.md#cuisine).
- [08 · Sous-sol](../game/scenes/rooms/room_08.tscn) lance Dave dans le sous-sol. La porte vers 04 partage son état avec le cachot; l’escalier rejoint le hall.
- Les scènes génériques héritent de `main.tscn`, conservée pour ces prototypes et les contrôles de déplacement. Cliquer pour déplacer Bernard sur le décor. Le placement et la marche sont génériques, sans obstacles ni interactions propres à la pièce. Ajuster les paramètres de `RoomView` dans la scène héritée si nécessaire.

```mermaid
flowchart TD
    F05[F6 sur room_05] --> Lib[Bibliothèque 05 dans le noir]
    Lib -->|Torche au pointeur| S05[Deux interrupteurs indépendants]
    S05 -->|Éclairage local| P05[Panneau, avis et téléphone]
    Lib <-->|Double porte| L
    F3[F6 sur room_03] --> L[Opening démarre au salon 03]
    F6[F6 sur room_07] --> K[Opening démarre en cuisine 07]
    K <-->|Porte du hall ouverte| H[Hall 10]
    K -->|Capture| C[Cachot 04]
    F4[F6 sur room_04] --> C
    L <-->|Porte 38 ouverte| H
    F8[F6 sur room_08] --> B[Sous-sol 08]
    C <-->|Porte 126/122 ouverte| B
    B <-->|Gargouille maintenue| H
    P0[F6 sur une scène générique] --> P[Prototype générique main.tscn]
    F5[F5] --> O[Opening et sélection]
```

Après ajout d’un décor, créer la scène du même numéro et vérifier depuis la racine du dépôt, après import et compilation.

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/RoomScenes.gd
```

Le contrôle ouvre chaque scène, vérifie le lieu et le groupe à l’extérieur ou le décor et la marche ailleurs, puis revient à la sélection. Résultat attendu pour le plan actuel — `OK rooms: 40 + F5`.

## Calques du salon et de la bibliothèque

Les fonds 03 et 05 conservent leur cadrage de 1 536 × 1 024 px. [LoungeArt](../game/scripts/Rooms/LoungeArt.cs) dessine la grille ouverte, le tube et le témoin du poste. [LibraryArt](../game/scripts/Rooms/LibraryArt.cs) masque les ampoules éteintes et dessine les interrupteurs et le témoin de réparation. [LibraryLighting](../game/scripts/Rooms/LibraryLighting.cs) applique le noir et les halos sur le décor et les personnages, sous les paroles et la roue. Comparer les deux côtés avec une seule lampe fixe, puis les deux ensemble. Le salon doit retrouver sa luminosité dès le retour.

Indy, GPT-6.3 Astra · [tube et outils](../game/assets/ui/lounge_items.svg) en deux cases de 128 px, [clé plate de Réparer](../game/assets/ui/repair.svg) en 64 × 64 px. Les SVG sont les sources vectorielles importées par Godot. Contrôler les contours et la lisibilité à taille réelle en FR/EN.

## Inventaire et raccords

Les numéros suivent [RoomScripts.c](../Resources/Scripts/C/RoomScripts.c). Les lectures, actions et destinations proviennent de [ObjectScripts.c](../Resources/Scripts/C/ObjectScripts.c) et des [scripts globaux](../Resources/Scripts/C/Scripts.c). La colonne Txt indique la scène analogue dans les [variantes textuelles](../Resources/Scripts/Txt/), avec une numérotation propre. Les coordonnées sont données en pixels depuis le coin supérieur gauche du plan. Hauteur commune de 128 px.

Les objets visibles sont peints dans les fonds. Les changements indiqués constituent les calques à prévoir lors de l’intégration. Pour chaque objet mobile, préparer le fond découvert et le premier plan indépendant. Les textes de lecture, chiffres variables et inscriptions sont à composer en FR et EN.

| Décor | X, Y, largeur | Txt | Raccords, indices et changements d’état |
|---|---|---|---|
| [02 · Fond de piscine](../game/assets/rooms/room_02.png) | 2140, 828, 320 | 29 | Échelle vers 06. Clé lumineuse, radio et piles à détacher. Plaque d’avertissement du bouton rouge, fuite et barres de refroidissement. |
| [03 · Salon](../game/assets/rooms/room_03.png) | 1002, 961, 640 | 4 | 10 à gauche, doubles portes vers 05. Radio et tube, tiroir du lecteur, vitres, lustre et clé au sol après la chute. |
| [05 · Bibliothèque](../game/assets/rooms/room_05.png) | 1648, 961, 640 | 5 | Retour 03. Avis sur l’escalier condamné, téléphone réparable, deux lampadaires, plante et panneau mobile cachant la cassette. |
| [06 · Piscine](../game/assets/rooms/room_06.png) | 1933, 692, 560 | 28 | Porte grillagée vers 36, portillon vers 16, échelle vers 02. Eau, fauteuil et radio liés à la vidange. Garage détruit 52 hors carte. |
| [08 · Sous-sol](../game/assets/rooms/room_08.png) | 1634, 1244, 656 | 31 | Escalier vers 10, porte vers 04. Coffret fermé, interrupteur, alimentation générale, clé, four et réacteur à gérer par état. |
| [09 · Grenier du coffre](../game/assets/rooms/room_09.png) | 1418, 9, 320 | 18 | Trappe vers 19. Portrait mobile, coffre, monnaie et enveloppe masqués. Chiffres trop petits pour une lecture directe. |
| [14 · Atelier](../game/assets/rooms/room_14.png) | 168, 692, 320 | 7 | Porte vers 11. Fruits en cire, pinceau, toile inachevée, esquisses et trace violette. Coffre interprété d’après le plan. |
| [15 · Câblage](../game/assets/rooms/room_15.png) | 2278, 286, 320 | 24 | Trappe vers 27. Fils coupés puis réparés, éclairage, fenêtre condamnée. |
| [16 · Garage](../game/assets/rooms/room_16.png) | 2007, 557, 400 | 30 | Portillon vers 06. Voiture, coffre vers 51, outils, robinet, plaque, autocollants et porte coulissante à séparer. |
| [17 · Musique](../game/assets/rooms/room_17.png) | 1137, 692, 464 | 8 | Porte vers 11. Piano, vase, banc, disque, pavillon, enregistreur, cassette et écran TV. Prévoir lecteur vide et état enregistrement. |
| [18 · Arcade](../game/assets/rooms/room_18.png) | 552, 423, 640 | 11 | Porte vers 13. Six bornes et monnayeurs distincts, affiches stylisées. Jeux, scores et pièces à superposer. |
| [19 · Chambre d’Edna](../game/assets/rooms/room_19.png) | 1236, 144, 352 | 17 | 38 à gauche, échelle vers 09 à droite. Miroir fissuré, parfum, téléphone, plante, portrait de Fred, oreiller et clé cachée. |
| [20 · Chambre du Tentacule vert](../game/assets/rooms/room_20.png) | 776, 9, 640 | 16 | Trappe vers 21. Clé jaune, chaîne, disques, démo et deux enceintes. Affiches et dédicace maternelle à localiser. |
| [21 · Radio](../game/assets/rooms/room_21.png) | 861, 144, 368 | 15 | Échelle vers 20, porte vers 38. Portrait d’Edna, avis de recherche, radio et support du tube W-88. Monnaie à gérer séparément. |
| [22 · Cabinet médical](../game/assets/rooms/room_22.png) | 68, 423, 480 | 10 | Porte vers 13. Manuscrit, deux diplômes, schéma du météore, anatomie, squelette et armoire fermée. Lectures à localiser. |
| [23 · Chambre noire](../game/assets/rooms/room_23.png) | 1300, 557, 320 | 13 | Porte vers 12. Lampe rouge, agrandisseur, papier, bain et tiroirs verrouillés. Prévoir les étapes du développement. |
| [24 · Salle de bains](../game/assets/rooms/room_24.png) | 2273, 11, 320 | 21 | Porte bleue vers 25. Chaînette, abattant, miroir, lavabo, rideau, robinet incomplet et éponge. Numéro variable à superposer. |
| [25 · Gymnase](../game/assets/rooms/room_25.png) | 1790, 11, 480 | 20 | Bois vers 38, bleu vers 24. Calendrier de mai 1972 et date entourée à composer, téléviseur, sarcophage, affiche de momie et appareil de musculation. |
| [27 · Machine à écrire](../game/assets/rooms/room_27.png) | 1891, 286, 384 | 22 | Porte vers 38. Cheminée, portrait familial, machine, deux pots, croissance vers 28 et peinture cachant le passage vers 15. |
| [28 · Observatoire](../game/assets/rooms/room_28.png) | 1951, 144, 320 | 23 | Ouverture vers 27. Monnayeur, deux boutons de rotation, trajectoire et lunette orientable. Vue à travers la lunette séparée. |
| [29 · Vide sanitaire](../game/assets/rooms/room_29.png) | 18, 1244, 960 | 36 | Grille vers 01, caillebotis, flaque de révélateur et vanne de vidange. Échelle longitudinale comprimée pour conserver le passage entier. |
| [30 · Laboratoire](../game/assets/rooms/room_30.png) | 1474, 1383, 640 | 34 | 31 à gauche, sas vers 51 à droite. Distributeur, casier à combinaison, sièges, lecteur de carte et quatre boutons. Aucun ordre affiché. |
| [31 · Entrée du laboratoire](../game/assets/rooms/room_31.png) | 1055, 1383, 416 | 33 | Porte blindée vers 04 et porte vers 30. Clavier, plan de la maison, console et périscope. Vue du lit à superposer. |
| [33 · Manoir lointain](../game/assets/rooms/room_33.png) | 1310, 1097, 640 | 40 | Vue nocturne éteinte. Lumières et événements célestes sur calques futurs. Variante 47 hors carte. |
| [36 · Réserve](../game/assets/rooms/room_36.png) | 1815, 828, 320 | 27 | 37 à gauche et porte grillagée vers 06. Révélateur, nourriture, conserves, jus, bocal et grille soudée. |
| [37 · Salle à manger](../game/assets/rooms/room_37.png) | 851, 828, 960 | 26 | 07 à gauche, 36 à droite. Deux chaises, trois chandeliers, tache de sauce, dinde et rôti à détacher. |
| [40 · Publicité TV](../game/assets/rooms/room_40.png) | 1604, 692, 320 | 44 | Écran rapproché. Titre, chaîne et adresse de l’éditeur à composer dans la langue active. |
| [41 · Bureau de l’éditeur](../game/assets/rooms/room_41.png) | 11, 10, 320 | 37 | Bureau, ordinateur, téléphone et vue de nuit. Courrier et occupant à ajouter selon la séquence. |
| [42 · Plateau TV](../game/assets/rooms/room_42.png) | 11, 140, 560 | 38 | Coulisses, rideau, flèche, fauteuils, micro et bureau. Indication du plateau et intervenants séparés. |
| [44 · Clôture](../game/assets/rooms/room_44.png) | 985, 1097, 320 | 1 (panneau) | Retour vers 01. Panneau de mise en garde vierge pour la traduction, route et lune. |
| [51 · Chambre du météore](../game/assets/rooms/room_51.png) | 2116, 1383, 480 | 35 | Sas vers 30, issue vers 16 ou 52 selon état. Interrupteur, pince, électrodes et trace violette. Météore séparé. |

## Portraits et personnages

Pour chaque création ou retouche, identifier le sujet avant de dessiner. Joindre sa référence du casting au plan V2 et à la cuisine. À la taille de jeu, le personnage doit rester reconnaissable sans lire sa légende. Comparer les traits du visage, la coiffure et les accessoires entre pièces. La pose et le cadre peuvent varier.

| Sujet | Preuve et raccord | Contrôle visuel |
|---|---|---|
| [Edna](../game/assets/sprites/references/nurse_edna_turnaround_contact_v1.png) | [11 · objet 151](../Resources/Scripts/C/ObjectScripts.c#L2643) et [21 · objet 388](../Resources/Scripts/C/ObjectScripts.c#L4976) | Visage bleu et large, lunettes noires rectangulaires, boucles blanches, coiffe à croix rouge. [21 corrigée](decors-interactions.md#piece-21), 11 à harmoniser. |
| [Fred](../game/assets/sprites/references/dr_fred_turnaround_contact_v3.png) | [11 · objet 150](../Resources/Scripts/C/ObjectScripts.c#L2633) et [19 · objet 299](../Resources/Scripts/C/ObjectScripts.c#L4605) | Comparer les deux portraits à la planche de Fred avant toute nouvelle retouche. |
| [Tentacule vert](../game/assets/sprites/references/green_tentacle_turnaround_contact_v1.png) | [36 · boîte 95](decors-interactions.md#piece-36) | Le contenu est confirmé. Le choix du Tentacule vert pour remplacer la patte est une consigne artistique. |

Pour les cadres sans identité établie, notamment en 13, conserver la mention « interprétation » dans la fiche. Pour un portrait de groupe, vérifier chaque personnage identifié séparément.

## Fabrication

1. Extraire chaque rectangle du plan dans une copie temporaire avec System.Drawing sous PowerShell. Préserver les sources du dépôt. Aucune licence supplémentaire établie.
2. Présenter [la cuisine](../game/assets/rooms/room_07.png) puis le rectangle à ImageGen. Générer chaque image séparément en PNG opaque 1536 × 1024. Génération non déterministe, version du modèle et graine non communiquées.
3. Compléter la consigne commune avec les objets du tableau et la disposition V2. Pour les paysages 33 et 44 et le téléviseur 40, remplir le cadre sans intérieur ni sol artificiel.

**FR** — Recomposer tout le second visuel sans étirement. Reprendre uniquement le cadrage frontal et le rendu de la cuisine, contours nets, volumes ombrés, teintes saturées, grain fin, ombres bleues. Garder le tiers inférieur dégagé pour la marche, les accès et les objets lisibles. Exclure numéro jaune, interface, textes, acteurs et sorties supplémentaires.

**EN** — Create a finished 1536x1024 landscape 3:2 point and click adventure background. Use FIRST reference kitchen ONLY for precise rendering style, frontal framing, scale and free walking floor lower 34%, crisp dark outlines, rich dimensional bevels, saturated local colors, fine grain, soft blue shadows. Redraw SECOND reference in that style, carefully recompose full width without stretching. Preserve its layout, exits, palette and props. NO yellow room number, NO lettering, UI, characters, added exits or foreground clutter.

## Contrôles et écarts

- Inspection visuelle des 31 images. Retouche des accès parasites en 02, 20, 28 et 41, du sol en 06 et 33 et du blindage en 08. Aucun numéro de pièce conservé.
- Les portraits anonymes, les pictogrammes des bornes et les affiches sans sujet identifié sont des interprétations. La couleur d’un battant peut varier entre ses faces, notamment 21 et 38 ou 36 et 37. Le portillon paraît turquoise côté piscine et jaune côté garage, selon le plan. Les serrures et les ouvertures devront suivre le même état des deux côtés.
- Vérification dans un projet temporaire Godot 4.8 .NET stable avec les mêmes chemins `res://assets/rooms/`. Import headless, réouverture puis export de débogage Windows x86_64. Chargement des 31 textures dans le projet et dans l’exécutable exporté, contrôle des dimensions et de la correspondance UID–chemin. Les 40 UID des décors livrés sont distincts.
- Aucun test de parcours avec les personnages ni d’export du jeu complet. Les fonds seuls ne définissent ni les collisions ni les zones cliquables.
