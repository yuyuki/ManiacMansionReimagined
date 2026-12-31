# Fidélité des interactions aux décors du plan V2

Audit du 28 décembre 2026 pour les 40 [fonds de pièce](../game/assets/rooms/). **Contient les solutions.** Ce document décrit les références et les écarts visuels, sans modifier les images ni le jeu. Voir aussi la [fabrication des fonds](decors-v2.md) et le [registre des événements](interactions.md).

## Comment lire les fiches

- **Référence principale** — les [objets C Retail](../Resources/Scripts/C/ObjectScripts.c), les [entrées de pièces](../Resources/Scripts/C/RoomScripts.c) et les [scripts partagés](../Resources/Scripts/C/Scripts.c). Les noms de la table reprennent les commentaires du dépôt, parfois erronés. Cliquer sur un identifiant pour vérifier le code. Les verbes locaux incluent les échecs. Un tiret signifie qu’aucun gestionnaire local n’est déclaré dans le bloc. Un script global peut tout de même agir.
- **Observer** — le C sépare notamment lire et identifier. Les [scripts Txt](../Resources/Scripts/Txt/) proposent d’autres examens. Les extraits anglais des branches d’observation sont regroupés par zone de script et liés à leur ligne. Plusieurs réponses peuvent être alternatives selon le héros, l’éclairage ou l’état. Les noms français devant les extraits sont des rapprochements par contenu, emplacement ou action. Le numéro Txt est indépendant du numéro C. Une réplique propre à la variante reste signalée comme telle.
- **Image** — comparaison du PNG et du [plan V2](../Resources/Pictures/V2_Room_Map.png). Le commentaire distingue les indices nécessaires des interprétations. Un objet absent du fond peut être prévu sur un calque. Avant retouche, vérifier la scène composée. Une absence de texte sur un fond vierge est normale si une inscription localisée est prévue.
- **Limite** — lecture statique et observation des fonds. Les zones de clic précises des variantes et les enchaînements en jeu n’ont pas été testés. Les libellés français résument les effets, sans constituer des traductions à intégrer.

## Retouches intégrées le 28 décembre 2026

Les fiches ci-dessous conservent les constats initiaux. Ce tableau indique les corrections désormais visibles. Les interactions et les variantes animées restent à tester en jeu.

| Pièces | Changements sur les fonds fixes |
|---|---|
| 04, 08, 10 | Deux cadenas sur le blindage du cachot. Porte du sous-sol sans cadenas extérieur, porte du hall sans poignée côté escalier. |
| 05, 07, 17 | Panneau d’interdiction sur l’escalier, lampe et tronçonneuse plus lisibles, vase translucide et lecteur vide. |
| 14, 16 | Esquisses inquiétantes, toile inachevée et pot de décapant. Voiture sur cales, outils et pictogramme du tentacule. |
| 19, 21 | Fred repris du cadre de 11, lit et miroir en cœur dans le reflet, avis du météore en 21. Trappes au-dessus des échelles vers [09](../Resources/Scripts/C/ObjectScripts.c#L4549) et [20](../Resources/Scripts/C/ObjectScripts.c#L4965) respectivement. En 21, monter ouvre la trappe 192. En 20, [descendre](../Resources/Scripts/C/ObjectScripts.c#L4756) exige la trappe ouverte. |
| 24, 26, 29, 31 | Éponge et rideau fermé, tirelire en verre rose, grille haute avec sol sec avant la casse, périscope avec oculaire. |
| 36, 37 | Tentacule vert sur la boîte, trois parfums et bocal vide, porte en bois. Restes défraîchis sur la table. |

Retouches locales ImageGen à partir des PNG précédents et de la [référence du Tentacule vert](../game/assets/sprites/references/green_tentacle_turnaround_contact_v1.png) pour 16 et 36. Raccords par zones pour 10, 19, 21 et 26. Copies contrôlées par empreinte et rechargement des 40 fonds dans Godot 4.8 .NET isolé. Calendrier 25 et portrait familial 27 inchangés.

## Priorités de correction

| Priorité | Pièces | Risque pour le joueur |
|---|---|---|
| Progression | [04](#piece-04), [08](#piece-08), [10](#piece-10), [31](#piece-31) | Mauvais nombre de cadenas, fausse poignée ou confusion entre les deux accès du cachot. |
| Progression | [14](#piece-14), [27](#piece-27), [15](#piece-15) | Du décapant pris pour de la peinture rend la tache incompréhensible. |
| Progression | [36](#piece-36), [29](#piece-29), [24](#piece-24), [23](#piece-23) | Le joueur ne voit pas où passe le liquide ou ne trouve pas l’éponge. |
| Indice | [19](#piece-19), [21](#piece-21), [25](#piece-25), [28](#piece-28), [40](#piece-40) | Miroir absent, avis, date, visée ou adresse manquants à l’écran. |
| Identification | [36](#piece-36), [14](#piece-14), [37](#piece-37) | Nourriture pour chat, portrait sans rapport avec la réaction ou restes trop frais. |

## Deux vérifications détaillées

### Réserve et révélateur

| Cible | Fait vérifiable | Décision graphique proposée |
|---|---|---|
| Boîte 95 | [C](../Resources/Scripts/C/ObjectScripts.c#L6985) la nomme *Tentacle Chow*. [Observer dans Txt](../Resources/Scripts/Txt/room27.txt#L74) évoque ses publicités amusantes. [Donner](../Resources/Scripts/C/Scripts.c#L4088) contribue à nourrir le Tentacule vert. | **Remplacer l’empreinte par le Tentacule vert**, selon la demande du créateur. La couleur et le dessin exact du logo ne sont pas prouvés par cette réplique. |
| Grille 98 | [C](../Resources/Scripts/C/ObjectScripts.c#L7033) refuse ouvrir, tirer et prendre. [Txt](../Resources/Scripts/Txt/room27.txt#L185) la décrit comme soudée au sol, même après la casse à l’examen. Prendre après la casse signale le verre. | **Conserver une grille de sol** devant l’étagère. Aucun passage praticable. Garder les éclats sur un calque indépendant. |
| Flacon 94 | [Prendre](../Resources/Scripts/C/ObjectScripts.c#L6968) cache le flacon et fait apparaître la flaque 32 en dessous. | Faire suivre du regard la chute, les éclats et l’écoulement. Ne pas mettre le flacon intact dans l’inventaire. |
| Conserves, boissons et bocal | [Txt](../Resources/Scripts/Txt/room27.txt#L106) doute de l’âge des conserves, énumère raisin, orange et citron vert, puis rappelle l’utilité d’un bocal. | Distinguer visuellement les trois parfums et donner un contour de verre transparent au bocal. |

```mermaid
flowchart LR
  A["36 · Prendre le révélateur"] --> B["36 · Verre sur la grille"]
  B --> C["29 · Flaque sous le plancher"]
  C -->|Bocal| D["Refus, flaque intacte"]
  D --> C
  E["24 · Prendre l’éponge"] --> F["29 · Absorber le révélateur"]
  C --> F
  F --> G["23 · Verser dans le bac vide"]
  G --> H["23 · Utiliser la pellicule"]
  I["01 · Pellicule"] --> H
```

**Contrôle à jouer** — avant la casse, aucune flaque. Après la casse, vérifier le refus du [bocal](../Resources/Scripts/C/ObjectScripts.c#L6408), puis l’absorption avec l’éponge. Revenir en 36 et 29 sans recréer de flacon ni de flaque. En 23, contrôler le [bac déjà rempli](../Resources/Scripts/C/ObjectScripts.c#L5320) avant de tenter le développement.

### Dessins et décapant de l’atelier

| Cible | C Retail | Variante Txt et conséquence visuelle |
|---|---|---|
| Toile et chevalet | [362 et 363](../Resources/Scripts/C/ObjectScripts.c#L2991) identifient le chevalet et la peinture inachevée, sans sujet confirmé. | [Zone 2](../Resources/Scripts/Txt/room7.txt#L20) renvoie l’examen au traitement générique. L’usage d’un pinceau chargé change l’image. Garder la composition de la V2, avec une partie visiblement inachevée. |
| Feuille et profil | [364 à 366](../Resources/Scripts/C/ObjectScripts.c#L3001) comprennent le libellé ambigu « Cafe », la substance violette et un croquis. Aucune identité de modèle établie. | [Zone 5](../Resources/Scripts/Txt/room7.txt#L84) à droite, vers x = 280, jugée inquiétante. Le pinceau chargé y active une autre image. Le profil de droite est un rapprochement spatial probable. La petite feuille de fruits n’est pas justifiée. |
| Pinceau 166 et pot 167 | [Deux en-têtes identiques](../Resources/Scripts/C/ObjectScripts.c#L2949), mais [la tache 68](../Resources/Scripts/C/ObjectScripts.c#L6192) identifie explicitement 167 comme décapant. En C, l’utiliser ailleurs peut le gaspiller. | [Txt](../Resources/Scripts/Txt/room7.txt#L177) distingue un vieux pinceau et un grand pot de décapant. Montrer un produit qui dissout la peinture. Ne pas imposer le pinceau chargé de Txt à la solution C. |
| Fruits et traînée | [Fruits en cire](../Resources/Scripts/C/ObjectScripts.c#L2932) et [substance violette sèche](../Resources/Scripts/C/ObjectScripts.c#L3010). | Garder le vrai bol distinct de la peinture. La trace déclenche un refus de toucher. Aucun contenu de coffre confirmé. |

## Suggestions pour le remake

1. **Observer en deux temps.** Au premier examen, nommer ce qui est visible. Après un changement, décrire sa conséquence. Exemple proposé après la casse en 36, « Le liquide a filé entre les barreaux. » / “The liquid ran through the bars.” Ce texte serait un ajout au remake.
2. **Laisser agir le décor.** Un bruit de gouttes sous les pieds après la casse ou un reflet sur le verre aide à relier deux pièces sans révéler l’usage de l’éponge.
3. **Protéger les essais irréversibles.** Proposer une sauvegarde automatique discrète avant une perte définitive ou une fin de partie. Conserver les réactions originales et tester la reprise avec le même inventaire.
4. **Tester les indices à la taille du jeu.** Avec et sans éclairage, puis en FR et EN, vérifier les objets proches, les petits textes, les refus et les retours dans la pièce. Ne jamais afficher de code variable avant l’action qui le révèle.

## Index des 40 fonds

[01 Jardin](#piece-01) · [02 Fond de piscine](#piece-02) · [03 Salon](#piece-03) · [04 Cachot](#piece-04) · [05 Bibliothèque](#piece-05)

[06 Piscine](#piece-06) · [07 Cuisine](#piece-07) · [08 Sous-sol](#piece-08) · [09 Grenier du coffre](#piece-09) · [10 Hall](#piece-10)

[11 Palier des portraits](#piece-11) · [12 Palier du Tentacule](#piece-12) · [13 Galerie de la statue](#piece-13) · [14 Atelier](#piece-14) · [15 Grenier électrique](#piece-15)

[16 Garage](#piece-16) · [17 Salon de musique](#piece-17) · [18 Arcade](#piece-18) · [19 Chambre d’Edna](#piece-19) · [20 Chambre du Tentacule vert](#piece-20)

[21 Chambre radio](#piece-21) · [22 Cabinet médical](#piece-22) · [23 Chambre noire](#piece-23) · [24 Salle de bains](#piece-24) · [25 Gymnase](#piece-25)

[26 Chambre d’Ed](#piece-26) · [27 Bureau de la machine à écrire](#piece-27) · [28 Observatoire](#piece-28) · [29 Vide sanitaire](#piece-29) · [30 Laboratoire](#piece-30)

[31 Entrée du laboratoire](#piece-31) · [33 Manoir lointain](#piece-33) · [36 Réserve](#piece-36) · [37 Salle à manger](#piece-37) · [38 Couloir supérieur](#piece-38)

[40 Publicité télévisée](#piece-40) · [41 Bureau de l’éditeur](#piece-41) · [42 Plateau TV](#piece-42) · [44 Clôture](#piece-44) · [51 Chambre du météore](#piece-51)

<a id="piece-01"></a>
## 01 · Jardin

[Image](../game/assets/rooms/room_01.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L8) · [Variante Txt 2](../Resources/Scripts/Txt/room2.txt) · [Index](#index-des-40-fonds)

**Image** — La boîte, le fanion et le paquet sont visibles. Ne pas laisser le paquet peint après ramassage. À l’échelle de la façade, tapis, sonnette, buissons et grille sont difficiles à distinguer. Contrôler les calques du jardin avant de redessiner.

**Interactions** — Soulever le tapis découvre la clé. Examiner la sonnette identifie les habitants. Distinguer courrier entrant, pli affranchi et colis pour Ed. Les timbres se détachent, la pellicule mène aux plans. La grille rouillée communique avec 29. Txt la dit soudée mais un personnage entraîné peut l’ouvrir, contrairement à la grille de 36. Voir le registre pour la sonnette et les délais.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [132](../Resources/Scripts/C/ObjectScripts.c#L35) Stamps | tirer, prendre, utiliser | — |
| [17](../Resources/Scripts/C/ObjectScripts.c#L63) Mailbox | ouvrir, fermer, utiliser | — |
| [18](../Resources/Scripts/C/ObjectScripts.c#L84) Mailbox Flag | ouvrir, fermer, tirer, pousser, utiliser | — |
| [19](../Resources/Scripts/C/ObjectScripts.c#L119) Bushes | ouvrir, tirer, prendre | — |
| [20](../Resources/Scripts/C/ObjectScripts.c#L130) Grating | ouvrir, fermer, pousser, tirer, réparer, déverrouiller, utiliser, rejoindre | — |
| [21](../Resources/Scripts/C/ObjectScripts.c#L183) Door mat | tirer, prendre, pousser | — |
| [22](../Resources/Scripts/C/ObjectScripts.c#L202) Front Door Key | prendre, utiliser | — |
| [23](../Resources/Scripts/C/ObjectScripts.c#L223) Undeveloped Film | prendre, ouvrir, utiliser, lire, donner | Kodak. · Looks like photographs of Ed's plans. |
| [24](../Resources/Scripts/C/ObjectScripts.c#L270) Package | prendre, donner, lire, ouvrir, tirer | To: Weird Ed |
| [240](../Resources/Scripts/C/ObjectScripts.c#L315) Exit to Room 44 | rejoindre | — |
| [25](../Resources/Scripts/C/ObjectScripts.c#L326) Envelope | lire, prendre | It's a blank envelope. · It's addressed to: 222 Skyscraper Way. |
| [263](../Resources/Scripts/C/ObjectScripts.c#L347) Mailbox | ouvrir, fermer, utiliser, lire | Solicitors will be eaten. |
| [264](../Resources/Scripts/C/ObjectScripts.c#L384) Bushes | — | — |
| [27](../Resources/Scripts/C/ObjectScripts.c#L389) Contract | prendre, lire, donner | — |
| [28](../Resources/Scripts/C/ObjectScripts.c#L410) Front Door | ouvrir, fermer, déverrouiller, utiliser, verrouiller, rejoindre | — |
| [29](../Resources/Scripts/C/ObjectScripts.c#L464) Tombstone | lire | And good riddance! |
| [30](../Resources/Scripts/C/ObjectScripts.c#L474) Tombstone | lire | Another one bites the dust! |
| [31](../Resources/Scripts/C/ObjectScripts.c#L484) Tombstone | — | — |
| [386](../Resources/Scripts/C/ObjectScripts.c#L489) Doorbell | pousser, utiliser, lire | This is the home of Dr. Fred, Nurse Edna, Weird Ed, Dead Cousin Ted, Green Tentacle and Purple Tentacle. |

**Observer dans Txt**

- **Fanion** · [object0_a](../Resources/Scripts/Txt/room2.txt#L356) — It's a mailbox flag.
- **Buissons** · [hotspot3_a](../Resources/Scripts/Txt/room2.txt#L395), [hotspot1_a](../Resources/Scripts/Txt/room2.txt#L830) — It's a patch of bushes.
- **Paillasson** · [object3_a](../Resources/Scripts/Txt/room2.txt#L415), [object5_a](../Resources/Scripts/Txt/room2.txt#L575) — It says 'Go Away!'
- **Boîte aux lettres** · [AnyClickOntoMailbox](../Resources/Scripts/Txt/room2.txt#L447) — It's rather old. · It's empty. · There's something in the mailbox.
- **Sonnette** · [hotspot5_a](../Resources/Scripts/Txt/room2.txt#L608) — It says, 'This is the home of Dr. Fred, · Nurse Edna, Weird Ed, Dead Cousin Ted, · Green Tentacle and Purple Tentacle.'
- **Grille extérieure** · [object2_a](../Resources/Scripts/Txt/room2.txt#L625) — It's welded shut.
- **Passage** · [object6_a](../Resources/Scripts/Txt/room2.txt#L658) — It leads under the house.
- **Paquet** · [object7_a](../Resources/Scripts/Txt/room2.txt#L680) — To: Weird Ed
- **Pellicule** · [object8_a](../Resources/Scripts/Txt/room2.txt#L694) — 'Kodak.'
- **Timbres** · [object9_a](../Resources/Scripts/Txt/room2.txt#L715) — Hmm, they're uncanceled.
- **Contrat** · [object11_a](../Resources/Scripts/Txt/room2.txt#L762) — It's a book publishing contract... · ...and it's worth MILLIONS! · It's a recording contract for Green Tentacle. · Wow! It's a recording contract for ME! · It's a recording contract for Razor. · It's a recording contract for Syd.
- **Clé** · [object12_a](../Resources/Scripts/Txt/room2.txt#L807) — It looks like an ordinary house key.

<a id="piece-02"></a>
## 02 · Fond de piscine

[Image](../game/assets/rooms/room_02.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L47) · [Variante Txt 29](../Resources/Scripts/Txt/room29.txt) · [Index](#index-des-40-fonds)

**Image** — Clé lumineuse, radio, fauteuil, bonde, bouton et trois barres lisibles. La plaque du bouton est vide. Ajouter l’avertissement traduit, garder les piles dans la radio.

**Interactions** — Le bassin doit être vidé pour descendre. Récupérer la clé et ouvrir la radio pour les piles. Les barres et le liquide suscitent un refus. Lire donne un avertissement. [Pousser ou utiliser](../Resources/Scripts/C/ObjectScripts.c#L598) déclenche une fin de partie. Synchroniser eau et objets avec 06 et 29.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [108](../Resources/Scripts/C/ObjectScripts.c#L521) Glowing Key | prendre, utiliser | — |
| [109](../Resources/Scripts/C/ObjectScripts.c#L535) Radio | prendre, ouvrir, allumer, éteindre | — |
| [134](../Resources/Scripts/C/ObjectScripts.c#L576) Batteries | utiliser | — |
| [138](../Resources/Scripts/C/ObjectScripts.c#L589) Ladder | rejoindre | — |
| [275](../Resources/Scripts/C/ObjectScripts.c#L598) Red Button | pousser, utiliser, lire | DO NOT PRESS UNDER ANY CIRCUMSTANCES! |
| [326](../Resources/Scripts/C/ObjectScripts.c#L613) Pool Chair | prendre | — |
| [327](../Resources/Scripts/C/ObjectScripts.c#L623) Drain | — | — |
| [328](../Resources/Scripts/C/ObjectScripts.c#L628) Exposed cooling rods | rejoindre, identifier | I'm not going to touch cooling rods! |
| [329](../Resources/Scripts/C/ObjectScripts.c#L642) Radioactive | identifier | I'm not going to touch that goo! |

**Observer dans Txt**

- **Radio** · [object0_a](../Resources/Scripts/Txt/room29.txt#L31) — It's a high-tech radio.
- **Clé** · [object1_a](../Resources/Scripts/Txt/room29.txt#L63) — It's a glowing key!
- **Bouton** · [hotspot2_a](../Resources/Scripts/Txt/room29.txt#L85) — 'DO NOT PRESS UNDER ANY CIRCUMSTANCES!'
- **Fauteuil** · [hotspot3_b](../Resources/Scripts/Txt/room29.txt#L117) — It's a floatable pool chair.
- **Bonde** · [hotspot4_b](../Resources/Scripts/Txt/room29.txt#L145) — It's the pool's drain.
- **Barres** · [hotspot5_b](../Resources/Scripts/Txt/room29.txt#L166) — They're radioactive cooling rods.
- **Fuite** · [hotspot6_b](../Resources/Scripts/Txt/room29.txt#L187) — That is disgusting goo!

<a id="piece-03"></a>
## 03 · Salon

[Image](../game/assets/rooms/room_03.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L67) · [Variante Txt 4](../Resources/Scripts/Txt/room4.txt) · [Index](#index-des-40-fonds)

**Image** — Le paysage est identifié comme le château de Brunwald dans Txt. Garder la silhouette d’un château. Le tiroir sous la radio doit fonctionner comme la porte du meuble. Le lecteur est caché au repos.

**Interactions** — Ouvrir la radio donne accès au tube que Bernard peut extraire pour 21. Le canapé résiste. La clé en hauteur est inaccessible. Prévoir lecture de cassette, fenêtres brisées, lustre tombé et clé rouillée récupérable selon le son joué. Arrêter avant de reprendre la cassette.

**Adaptation du 31 décembre 2026** — Le tiroir à ouvrir est un ajout. Dans les scripts d’origine, le lecteur 207 accepte directement la cassette 156 et le script 104 lit son unique enregistrement. Les illustrations originales `game/assets/ui/cassette.png` et `cassette_deck.png` ont été générées avec ImageGen sous GPT-6, puis importées à 256 px maximum. La même cassette apparaît derrière le panneau de la bibliothèque, dans le sac et sous la radio.

**Jeu actuel** — La cassette de la bibliothèque est vierge. Le coffre de débogage propose aussi le chant nuptial. Lui seul brise les vitres puis le lustre. La clé suspendue à son bras droit tombe au sol et devient accessible.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [207](../Resources/Scripts/C/ObjectScripts.c#L657) Cassette Player | allumer, éteindre, utiliser | — |
| [273](../Resources/Scripts/C/ObjectScripts.c#L698) Couch | pousser, tirer | — |
| [38](../Resources/Scripts/C/ObjectScripts.c#L708) Door | ouvrir, fermer, rejoindre | — |
| [39](../Resources/Scripts/C/ObjectScripts.c#L732) Old Fashioned Radio | ouvrir, fermer, réparer, allumer, éteindre, utiliser | — |
| [40](../Resources/Scripts/C/ObjectScripts.c#L799) Radio Tube | prendre, utiliser | — |
| [41](../Resources/Scripts/C/ObjectScripts.c#L819) Glass Chandelier | — | — |
| [42](../Resources/Scripts/C/ObjectScripts.c#L824) Broken Chandelier | — | — |
| [43](../Resources/Scripts/C/ObjectScripts.c#L829) Old Rusty Key | prendre, utiliser | — |
| [44](../Resources/Scripts/C/ObjectScripts.c#L844) Cabinet Door | ouvrir, fermer | — |
| [445](../Resources/Scripts/C/ObjectScripts.c#L859) Key | tirer, prendre | — |
| [45](../Resources/Scripts/C/ObjectScripts.c#L869) Window | — | — |
| [46](../Resources/Scripts/C/ObjectScripts.c#L874) Window | — | — |
| [47](../Resources/Scripts/C/ObjectScripts.c#L879) Cassette Tape | prendre, allumer, éteindre | — |
| [93](../Resources/Scripts/C/ObjectScripts.c#L909) Door | ouvrir, fermer, rejoindre | — |

**Observer dans Txt**

- **Radio** · [hotspot3_a](../Resources/Scripts/Txt/room4.txt#L60), [object2_a](../Resources/Scripts/Txt/room4.txt#L124) — It sure is old.
- **Fenêtres** · [hotspot5_a](../Resources/Scripts/Txt/room4.txt#L164), [hotspot6_a](../Resources/Scripts/Txt/room4.txt#L182) — It's dark outside. · It's broken from the noise.
- **Canapé** · [hotspot7_a](../Resources/Scripts/Txt/room4.txt#L198) — Cozy.
- **Lustre** · [object8_a](../Resources/Scripts/Txt/room4.txt#L206) — It looks expensive.
- **Tableau** · [hotspot8_b](../Resources/Scripts/Txt/room4.txt#L214) — That's castle Brunwald.
- **Tube** · [object3_c](../Resources/Scripts/Txt/room4.txt#L238) — These things will work with anything. · This looks pretty technical.
- **Lecteur** · [object5_d](../Resources/Scripts/Txt/room4.txt#L255) — Nice! Looks like it can only play tapes, though.
- **Clé en hauteur** · [object9_c](../Resources/Scripts/Txt/room4.txt#L408) — I can't reach it.

<a id="piece-04"></a>
## 04 · Cachot

[Image](../game/assets/rooms/room_04.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L98) · [Variante Txt 32](../Resources/Scripts/Txt/room32.txt) · [Index](#index-des-40-fonds)

**Image** — Écart critique. Le blindage gauche vers 31 doit avoir deux cadenas indépendants, puis une seconde porte à combinaison. Le dessin ne montre qu’un cadenas évident. La porte droite vers 08 est distincte, comme le confirment les [coordonnées Txt](../Resources/Scripts/Txt/room32.txt#L260). Prévoir la brique mobile et le chandelier vide.

**Interactions** — La clé lumineuse agit sur les deux cadenas. La clé rouillée ouvre vers le sous-sol. Pousser la brique déclenche une ouverture temporaire. Le squelette provoque une remarque, le badge de la police des météores porte le numéro 714 et peut être présenté au Tentacule violet.

**Jeu actuel** — Le cachot 04 est jouable via F6 et reçoit les jeunes capturés. Les captifs restent sélectionnables et peuvent marcher. La porte 126 mène au sous-sol 08; clé rouillée et brique ouvrent le passage selon leurs règles, avec l’état partagé conservé. Le blindage, ses cadenas et la porte à combinaison ne donnent pas accès à la pièce 31. Voir les [contrôles préparés](../tests/Opening.md#salon-cachot-et-sous-sol-03-04-08), à exécuter par l’utilisateur.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [126](../Resources/Scripts/C/ObjectScripts.c#L938) Door | ouvrir, fermer, déverrouiller, utiliser, rejoindre | — |
| [127](../Resources/Scripts/C/ObjectScripts.c#L975) Outer Door | ouvrir, fermer | — |
| [128](../Resources/Scripts/C/ObjectScripts.c#L998) Top Padlock | déverrouiller, utiliser, fermer, verrouiller | — |
| [129](../Resources/Scripts/C/ObjectScripts.c#L1027) Bottom Padlock | déverrouiller, utiliser, verrouiller, fermer | — |
| [130](../Resources/Scripts/C/ObjectScripts.c#L1057) Inner Door | ouvrir, déverrouiller, pousser, tirer, utiliser, verrouiller, rejoindre | — |
| [193](../Resources/Scripts/C/ObjectScripts.c#L1103) Badge | prendre, lire, donner | Meteor Police, badge number 714. |
| [340](../Resources/Scripts/C/ObjectScripts.c#L1125) Skeleton | rejoindre, identifier | I wonder if I know him. |
| [341](../Resources/Scripts/C/ObjectScripts.c#L1142) Barred Window | — | — |
| [343](../Resources/Scripts/C/ObjectScripts.c#L1147) Barred Window | — | — |
| [345](../Resources/Scripts/C/ObjectScripts.c#L1152) Candle Holder | — | — |
| [446](../Resources/Scripts/C/ObjectScripts.c#L1157) Loose Brick | pousser | — |

**Observer dans Txt**

- **Vers le sous-sol** · [hotspot2_a](../Resources/Scripts/Txt/room32.txt#L259) — It's the dungeon door.
- **Blindage extérieur** · [hotspot3_a](../Resources/Scripts/Txt/room32.txt#L267), [hotspot1_a](../Resources/Scripts/Txt/room32.txt#L382) — It's a huge outer door to Dr. Fred's lab.
- **Cadenas** · [ClickOntoLock](../Resources/Scripts/Txt/room32.txt#L295) — It's a heavy, metal padlock.
- **Porte intérieure** · [object2_a](../Resources/Scripts/Txt/room32.txt#L359) — It's the inner door to the lab. · It requires a combination.
- **Squelette** · [hotspot6_a](../Resources/Scripts/Txt/room32.txt#L403) — I wonder if I know him.
- **Brique** · [hotspot7_a](../Resources/Scripts/Txt/room32.txt#L410) — This brick appears to be a bit loose.
- **Zones latérales** · [hotspot4_b](../Resources/Scripts/Txt/room32.txt#L427), [hotspot8_b](../Resources/Scripts/Txt/room32.txt#L439) — 'Made in Sweden.'
- **Chandelier** · [hotspot5_b](../Resources/Scripts/Txt/room32.txt#L433) — It's a large, empty candle holder.
- **Badge** · [object5_a](../Resources/Scripts/Txt/room32.txt#L445) — 'Meteor Police, badge number 714.'

<a id="piece-05"></a>
## 05 · Bibliothèque

[Image](../game/assets/rooms/room_05.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L108) · [Variante Txt 5](../Resources/Scripts/Txt/room5.txt) · [Index](#index-des-40-fonds)

**Image** — L’escalier semble praticable alors qu’il est condamné. Ajouter l’avis hors service. Fermé, le panneau coulissant se confond avec les autres boiseries. La plante a un nom, Chuck.

**Interactions** — Dans cette adaptation, seule l’action Pousser est disponible quand le panneau est fermé. Elle révèle la cassette. Panneau ouvert, seule l’action Tirer permet de le refermer. Les deux lampes ont des commandes distinctes. Le téléphone cassé demande outils et compétence en électronique. La conversation s’interrompt si le personnage s’éloigne. L’escalier reste inutilisable.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [102](../Resources/Scripts/C/ObjectScripts.c#L1173) Door | ouvrir, fermer, rejoindre | — |
| [103](../Resources/Scripts/C/ObjectScripts.c#L1197) Phone | utiliser, prendre, réparer | — |
| [156](../Resources/Scripts/C/ObjectScripts.c#L1243) Cassette Tape | prendre, utiliser, donner | — |
| [236](../Resources/Scripts/C/ObjectScripts.c#L1271) Loose Panel | ouvrir, fermer, pousser, tirer | — |
| [315](../Resources/Scripts/C/ObjectScripts.c#L1295) Lamp | allumer, éteindre | — |
| [316](../Resources/Scripts/C/ObjectScripts.c#L1318) Lamp | allumer, éteindre | — |
| [318](../Resources/Scripts/C/ObjectScripts.c#L1341) Staircase | rejoindre, réparer, utiliser | — |
| [319](../Resources/Scripts/C/ObjectScripts.c#L1356) Chuck the plant | — | — |
| [320](../Resources/Scripts/C/ObjectScripts.c#L1361) Chair | — | — |
| [440](../Resources/Scripts/C/ObjectScripts.c#L1366) Sign | lire, réparer | Staircase out of order. |

**Observer dans Txt**

- **Téléphone** · [object1_c](../Resources/Scripts/Txt/room5.txt#L231) — It's covered in dust.
- **Panneau** · [object2_a](../Resources/Scripts/Txt/room5.txt#L315) — It appears to be loose.
- **Fauteuil** · [hotspot6_a](../Resources/Scripts/Txt/room5.txt#L354) — Cozy.
- **Escalier** · [hotspot7_d](../Resources/Scripts/Txt/room5.txt#L364) — Looks dangerous.
- **Zone du panneau** · [hotspot3_a](../Resources/Scripts/Txt/room5.txt#L383) — This looks like the beginning of a beautiful friendship.
- **Avis** · [hotspot2_b](../Resources/Scripts/Txt/room5.txt#L417) — 'Staircase out of order.' · It's too dark to read.

<a id="piece-06"></a>
## 06 · Piscine

[Image](../game/assets/rooms/room_06.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L124) · [Variante Txt 28](../Resources/Scripts/Txt/room28.txt) · [Index](#index-des-40-fonds)

**Image** — Les pavés, la porte grillagée, le portillon, la radio et le fauteuil concordent. L’eau a l’air normale. L’examen Txt précise sa radioactivité. Éviter un symbole donnant la solution.

**Interactions** — Le personnage refuse de se mouiller. Tant que la piscine est pleine, la radio est hors de portée et la descente impossible. La vanne 29 change cet état. Le portillon mène au garage ou à sa variante détruite. Prévoir une vue vidée depuis le bord.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [104](../Resources/Scripts/C/ObjectScripts.c#L1391) Door | ouvrir, fermer, déverrouiller, utiliser, verrouiller, rejoindre | — |
| [105](../Resources/Scripts/C/ObjectScripts.c#L1437) Gate | rejoindre, ouvrir, fermer, pousser | — |
| [106](../Resources/Scripts/C/ObjectScripts.c#L1468) Swimming Pool | rejoindre, utiliser | — |
| [107](../Resources/Scripts/C/ObjectScripts.c#L1497) Radio | identifier | I can't reach it. |
| [139](../Resources/Scripts/C/ObjectScripts.c#L1507) Ladder | rejoindre | — |
| [272](../Resources/Scripts/C/ObjectScripts.c#L1517) Ladder | rejoindre | — |
| [323](../Resources/Scripts/C/ObjectScripts.c#L1527) Pool Chair | identifier | I can't reach it. |
| [324](../Resources/Scripts/C/ObjectScripts.c#L1537) Old Tree | — | — |

**Observer dans Txt**

- **Bassin** · [hotspot4_a](../Resources/Scripts/Txt/room28.txt#L115) — It's a swimming pool filled with radioactive water.

<a id="piece-07"></a>
## 07 · Cuisine

[Image](../game/assets/rooms/room_07.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L142) · [Variante Txt 25](../Resources/Scripts/Txt/room25.txt) · [Index](#index-des-40-fonds)

**Image** — Variante A retenue le 29/12/2026, 1536 × 1024. ImageGen à partir du fond 07 du commit `73e22eb` et des fonds 10 et 37. Consigne résumée — conserver le plan frontal, ouvrir les deux angles en biais, montrer le hall bleu à gauche et la salle à manger rouge à droite, conserver les trois couteaux fixes et les coulures, retirer les objets mobiles. Génération non déterministe, modèle précis et graine indisponibles. La lampe et la tronçonneuse sont maintenant sur le calque interactif.

**Interactions** — Le four est refusé, les couteaux sont collés. Ouvrir le réfrigérateur donne accès aux aliments et débris. La lampe dépend des piles, la tronçonneuse manque d’essence. Le robinet remplit les récipients. Le micro-ondes chauffe le bocal et permet le traitement de l’enveloppe. Le hamster y subit une conséquence irréversible.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [100](../Resources/Scripts/C/ObjectScripts.c#L1547) Old Batteries | prendre, utiliser | — |
| [234](../Resources/Scripts/C/ObjectScripts.c#L1567) Sealed Envelope | ouvrir, prendre, utiliser | — |
| [276](../Resources/Scripts/C/ObjectScripts.c#L1592) Window | — | — |
| [277](../Resources/Scripts/C/ObjectScripts.c#L1597) Very dull knives | prendre | — |
| [279](../Resources/Scripts/C/ObjectScripts.c#L1607) Stove | utiliser, ouvrir, fermer, allumer, éteindre | — |
| [280](../Resources/Scripts/C/ObjectScripts.c#L1622) Blood | identifier | Yuck! |
| [48](../Resources/Scripts/C/ObjectScripts.c#L1632) Door | ouvrir, fermer, rejoindre | — |
| [49](../Resources/Scripts/C/ObjectScripts.c#L1656) Door | ouvrir, fermer, rejoindre | — |
| [50](../Resources/Scripts/C/ObjectScripts.c#L1680) Jar of Water | prendre | — |
| [51](../Resources/Scripts/C/ObjectScripts.c#L1699) Flashlight | prendre, allumer, éteindre, utiliser, donner | — |
| [52](../Resources/Scripts/C/ObjectScripts.c#L1745) Microwave Oven | ouvrir, fermer, utiliser, allumer, éteindre | — |
| [53](../Resources/Scripts/C/ObjectScripts.c#L1809) Hamster | prendre | — |
| [54](../Resources/Scripts/C/ObjectScripts.c#L1821) Exploded Hamster | prendre, donner | — |
| [55](../Resources/Scripts/C/ObjectScripts.c#L1848) Faucet | allumer, éteindre, utiliser | — |
| [56](../Resources/Scripts/C/ObjectScripts.c#L1873) Refridgerator | ouvrir, tirer, fermer, pousser | — |
| [57](../Resources/Scripts/C/ObjectScripts.c#L1893) Cheese | prendre, donner | — |
| [58](../Resources/Scripts/C/ObjectScripts.c#L1910) Lettuce | prendre, donner | — |
| [59](../Resources/Scripts/C/ObjectScripts.c#L1927) Broken Bottles | prendre, donner | — |
| [60](../Resources/Scripts/C/ObjectScripts.c#L1944) Can of Pepsi | prendre, lire, utiliser, donner | 12 fluid ounces (354 ml) |
| [61](../Resources/Scripts/C/ObjectScripts.c#L1977) Chainsaw | prendre, allumer, utiliser | — |

**Observer dans Txt**

- **Micro-ondes** · [hotspot2_a](../Resources/Scripts/Txt/room25.txt#L159) — These things are powerful.
- **Tronçonneuse** · [object3_a](../Resources/Scripts/Txt/room25.txt#L355) — Heh, heh, heh.
- **Réfrigérateur** · [hotspot3_a](../Resources/Scripts/Txt/room25.txt#L374) — There's red stuff oozing out of it.
- **Lampe** · [object5_a](../Resources/Scripts/Txt/room25.txt#L483) — It needs batteries.
- **Four** · [hotspot5_a](../Resources/Scripts/Txt/room25.txt#L502) — I don't think it's been used for awhile.
- **Couteaux** · [hotspot7_a](../Resources/Scripts/Txt/room25.txt#L519) — They're very dull.
- **Fromage** · [object7_a](../Resources/Scripts/Txt/room25.txt#L622) — It's quite moldy.
- **Piles** · [object8_a](../Resources/Scripts/Txt/room25.txt#L645) — I doubt these would last long.
- **Laitue** · [object9_a](../Resources/Scripts/Txt/room25.txt#L668) — It's very dirty.
- **Canette** · [object10_a](../Resources/Scripts/Txt/room25.txt#L691) — '12 fluid ounces (354 ml)'
- **Bouteilles** · [object11_a](../Resources/Scripts/Txt/room25.txt#L714) — What a mess!
- **Bocal** · [object12_b](../Resources/Scripts/Txt/room25.txt#L767) — The jar is filled with tap water. · The jar is filled with radioactive pool water.
- **Enveloppe** · [object13_b](../Resources/Scripts/Txt/room25.txt#L815) — It's a blank envelope. · It's addressed to: 222 Skyscraper Way.
- **Hamster** · [object14_b](../Resources/Scripts/Txt/room25.txt#L838) — Oh, how cute!
- **Trace** · [hotspot9_a](../Resources/Scripts/Txt/room25.txt#L885) — Yuck!

<a id="piece-08"></a>
## 08 · Sous-sol

[Image](../game/assets/rooms/room_08.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L162) · [Variante Txt 31](../Resources/Scripts/Txt/room31.txt) · [Index](#index-des-40-fonds)

**Image** — Erreur de ma retouche précédente. Le cadenas dessiné à gauche suggère les cadenas du laboratoire alors que la porte donne sur le côté droit du cachot. Aligner cette face sur 04, sans déplacer les deux cadenas du laboratoire. Deux interrupteurs semblent utilisables, un seul interrupteur mural est nommé.

**Interactions** — Distinguer la lumière locale de l’alimentation générale derrière le coffret. Prévoir la clé argentée comme objet mobile. L’examen du réacteur en indique la provenance, la chaleur empêche de le manipuler. La coupure de courant conditionne les fils en 15.

**Jeu actuel** — Le sous-sol 08 est jouable via F6. L’escalier relie le hall et la porte 122 partage son état avec la porte 126 du cachot. Cette intégration n’ouvre pas le laboratoire 31. Les transitions et la sauvegarde sont décrites dans le [scénario FR/EN](../tests/Opening.md#salon-cachot-et-sous-sol-03-04-08); contrôles en attente d’exécution utilisateur.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [121](../Resources/Scripts/C/ObjectScripts.c#L1999) Stairs | rejoindre | — |
| [122](../Resources/Scripts/C/ObjectScripts.c#L2009) Door | ouvrir, fermer, verrouiller, déverrouiller, utiliser, rejoindre | — |
| [123](../Resources/Scripts/C/ObjectScripts.c#L2044) Fuse Box | ouvrir, fermer | — |
| [124](../Resources/Scripts/C/ObjectScripts.c#L2060) Circuit Breaker | allumer, éteindre, fermer, lire | MAIN POWER |
| [125](../Resources/Scripts/C/ObjectScripts.c#L2116) Silvey Key | prendre, utiliser | — |
| [325](../Resources/Scripts/C/ObjectScripts.c#L2132) Light Switch | allumer, éteindre | — |
| [337](../Resources/Scripts/C/ObjectScripts.c#L2151) Radioactive | identifier | Yuck! I'm not touching that! |
| [338](../Resources/Scripts/C/ObjectScripts.c#L2162) Furnace | rejoindre, identifier | It's too hot! |
| [339](../Resources/Scripts/C/ObjectScripts.c#L2177) Nuclear Reactor | rejoindre, éteindre, lire, identifier | Made in Chernobyl · It's too hot! |

**Observer dans Txt**

- **Coffret** · [object2_a](../Resources/Scripts/Txt/room31.txt#L89), [hotspot4_a](../Resources/Scripts/Txt/room31.txt#L129) — It's a fuse box.
- **Disjoncteur** · [hotspot3_a](../Resources/Scripts/Txt/room31.txt#L168) — It's too dark to read. · 'MAIN POWER'
- **Réacteur** · [hotspot6_a](../Resources/Scripts/Txt/room31.txt#L230) — It's too dark to read. · 'Made in Chernobyl'
- **Fuite** · [hotspot7_b](../Resources/Scripts/Txt/room31.txt#L252) — It's disgusting!

<a id="piece-09"></a>
## 09 · Grenier du coffre

[Image](../game/assets/rooms/room_09.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L178) · [Variante Txt 18](../Resources/Scripts/Txt/room18.txt) · [Index](#index-des-40-fonds)

**Image** — Le portrait à droite doit couvrir le coffre. Le visage chauve et la moustache sont une interprétation. L’examen Txt réagit à sa laideur. L’inscription minuscule ne doit pas devenir lisible à l’œil nu.

**Interactions** — Déplacer le tableau pour accéder au coffre à combinaison. Prévoir le numéro selon l’état du jeu et la vue à distance depuis 28. L’enveloppe scellée et la pièce doivent suivre l’état du coffre et du courrier. Trappe vers 19.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [196](../Resources/Scripts/C/ObjectScripts.c#L2206) Hatch | ouvrir, prendre, fermer, tirer, rejoindre | — |
| [197](../Resources/Scripts/C/ObjectScripts.c#L2246) Painting | ouvrir, fermer | — |
| [198](../Resources/Scripts/C/ObjectScripts.c#L2263) Wall Safe | utiliser, fermer | — |
| [200](../Resources/Scripts/C/ObjectScripts.c#L2282) Quarter | utiliser | — |
| [201](../Resources/Scripts/C/ObjectScripts.c#L2293) Sealed Envelope | prendre, utiliser, ouvrir, lire | It's a blank envelope. · It's addressed to: 222 Skyscraper Way. |
| [293](../Resources/Scripts/C/ObjectScripts.c#L2329) Light Switch | allumer, éteindre, tirer | — |
| [414](../Resources/Scripts/C/ObjectScripts.c#L2359) Scrawled Number | lire | It's too tiny to read! |

**Observer dans Txt**

- **Portrait** · [object1_a](../Resources/Scripts/Txt/room18.txt#L69) — It's too dark to see anything. · Boy is he ugly!
- **Inscription** · [object5_a](../Resources/Scripts/Txt/room18.txt#L84) — It's too dark to read. · It's too tiny to read!
- **Coffre** · [object2_a](../Resources/Scripts/Txt/room18.txt#L178) — It's a combination wall safe.

<a id="piece-10"></a>
## 10 · Hall

[Image](../game/assets/rooms/room_10.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L188) · [Variante Txt 3](../Resources/Scripts/Txt/room3.txt) · [Index](#index-des-40-fonds)

**Image** — Le 29/12/2026, retouche ImageGen du PNG précédent (plan V2, style 07, 1536 × 1024). Consigne réutilisable « Remplacer uniquement les deux fleurons dorés par des gargouilles de pierre gris mauve accroupies, ailées, griffues, face à face, hautes de 120 px. Conserver cadrage, vases, portes et absence de poignée à droite de l’escalier. » Génération non déterministe, graine inconnue. Vérification dans Godot à 950 × 512. Le cadran est décoratif, la lecture donne l’heure de la machine.

**Interactions** — Une seule gargouille, 342, répond à pousser ou tirer. Elle commande la porte 36, identifiant d’objet du hall, vers la pièce 08. Distinguer maintien et relâchement. L’horloge donne l’heure exacte. Les vases sont nommés sans action locale particulière. Les plantes des vases reprennent la remarque de la variante Txt. Voir le [registre du hall](interactions.md#hall).

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [209](../Resources/Scripts/C/ObjectScripts.c#L2375) Stairs | rejoindre | — |
| [269](../Resources/Scripts/C/ObjectScripts.c#L2386) Grandfather Clock | lire | It's the correct time. |
| [270](../Resources/Scripts/C/ObjectScripts.c#L2397) Vase | — | — |
| [271](../Resources/Scripts/C/ObjectScripts.c#L2402) Vase | — | — |
| [321](../Resources/Scripts/C/ObjectScripts.c#L2407) Front Door | ouvrir, fermer, rejoindre | — |
| [34](../Resources/Scripts/C/ObjectScripts.c#L2428) Door | ouvrir, fermer, rejoindre | — |
| [342](../Resources/Scripts/C/ObjectScripts.c#L2453) Gargoyle | pousser, tirer | — |
| [344](../Resources/Scripts/C/ObjectScripts.c#L2464) Gargoyle | — | — |
| [35](../Resources/Scripts/C/ObjectScripts.c#L2469) Door: Kitchen | ouvrir, fermer, rejoindre | — |
| [36](../Resources/Scripts/C/ObjectScripts.c#L2499) Door: Basement | ouvrir, fermer, rejoindre | — |
| [37](../Resources/Scripts/C/ObjectScripts.c#L2518) Door | ouvrir, fermer, rejoindre | — |

**Observer dans Txt**

- **Gargouille** · [hotspot2_a](../Resources/Scripts/Txt/room3.txt#L77) — Hmm. It seems loose.
- **Porte du sous-sol** · [hotspot5_a](../Resources/Scripts/Txt/room3.txt#L136) — There's no handle here!
- **Horloge** · [hotspot7_a](../Resources/Scripts/Txt/room3.txt#L146) — It's the correct time.
- **Plantes** · [hotspot6_a](../Resources/Scripts/Txt/room3.txt#L156), [hotspot9_b](../Resources/Scripts/Txt/room3.txt#L186) — The plants look unhealthy.
- **Ornement** · [hotspot8_b](../Resources/Scripts/Txt/room3.txt#L215) — It is spooky-looking.

<a id="piece-11"></a>
## 11 · Palier des portraits

[Image](../game/assets/rooms/room_11.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L205) · [Variante Txt 6](../Resources/Scripts/Txt/room6.txt) · [Index](#index-des-40-fonds)

**Image** — Les cadres sont Fred et Edna, à conserver comme références pour 19 et 21. Les appliques sont repérées. Le clavier visible ne justifie pas à lui seul une saisie.

**Interactions** — Les portraits résistent aux tentatives de déplacement. Vérifier la porte blindée avec sa face 13. Portes latérales vers atelier et musique, escalier vers 10. Les scripts Txt de ce palier gèrent surtout les passages.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [146](../Resources/Scripts/C/ObjectScripts.c#L2548) Stairs | rejoindre | — |
| [147](../Resources/Scripts/C/ObjectScripts.c#L2559) Door | ouvrir, fermer, rejoindre | — |
| [148](../Resources/Scripts/C/ObjectScripts.c#L2584) Door | ouvrir, fermer, rejoindre | — |
| [149](../Resources/Scripts/C/ObjectScripts.c#L2609) Door | ouvrir, fermer, rejoindre | — |
| [150](../Resources/Scripts/C/ObjectScripts.c#L2634) Painting of Fred | ouvrir, tirer | — |
| [151](../Resources/Scripts/C/ObjectScripts.c#L2644) Painting of Edna | ouvrir, tirer | — |
| [354](../Resources/Scripts/C/ObjectScripts.c#L2655) Wall Lamp | allumer, éteindre | — |
| [355](../Resources/Scripts/C/ObjectScripts.c#L2678) Wall Lamp | allumer, éteindre | — |

Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-12"></a>
## 12 · Palier du Tentacule

[Image](../game/assets/rooms/room_12.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L215) · [Variante Txt 12](../Resources/Scripts/Txt/room12.txt) · [Index](#index-des-40-fonds)

**Image** — Trois fenêtres et une plante à gauche. Le paysage et le papier décollé sont décoratifs jusqu’à preuve contraire. La remarque admirative Txt provient d’une zone à gauche, attribution exacte à confirmer.

**Interactions** — La première montée peut déclencher le blocage par le Tentacule vert. Distinguer faim puis soif. Une nourriture ordinaire ne suffit pas forcément. Une boisson donnée trop tôt peut être perdue. Prévoir le passage libéré et l’accès à la chambre noire.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [179](../Resources/Scripts/C/ObjectScripts.c#L2707) Stairs | rejoindre | — |
| [180](../Resources/Scripts/C/ObjectScripts.c#L2720) Stairs | rejoindre | — |
| [181](../Resources/Scripts/C/ObjectScripts.c#L2735) Door | ouvrir, fermer, rejoindre | — |
| [378](../Resources/Scripts/C/ObjectScripts.c#L2760) Lowly plant | — | — |
| [379](../Resources/Scripts/C/ObjectScripts.c#L2765) Window | — | — |
| [380](../Resources/Scripts/C/ObjectScripts.c#L2770) Window | — | — |
| [381](../Resources/Scripts/C/ObjectScripts.c#L2775) Window | — | — |

**Observer dans Txt**

- **Zone gauche** · [hotspot3_c](../Resources/Scripts/Txt/room12.txt#L121) — It sure is lovely.

<a id="piece-13"></a>
## 13 · Galerie de la statue

[Image](../game/assets/rooms/room_13.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L246) · [Variante Txt 9](../Resources/Scripts/Txt/room9.txt) · [Index](#index-des-40-fonds)

**Image** — La plaque au socle est indispensable. Les portraits et le paysage ne sont pas identifiés comme membres de la famille dans les objets locaux. Préserver les deux portes en bois et le blindage.

**Interactions** — La statue est trop lourde. L’examen invite à chercher sa plaque qui demande un retour au Louvre, port payé. L’escalier peut susciter un refus lié au monstre. La plaque doit pouvoir être lue indépendamment du corps de la statue.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [160](../Resources/Scripts/C/ObjectScripts.c#L2785) Door | ouvrir, fermer, rejoindre | — |
| [161](../Resources/Scripts/C/ObjectScripts.c#L2810) Stairs | rejoindre | — |
| [162](../Resources/Scripts/C/ObjectScripts.c#L2826) Door | ouvrir, fermer, rejoindre | — |
| [163](../Resources/Scripts/C/ObjectScripts.c#L2851) Door | ouvrir, fermer, rejoindre | — |
| [360](../Resources/Scripts/C/ObjectScripts.c#L2876) Statue | pousser, tirer, prendre, lire | Maybe there's a plaque somewhere. |
| [361](../Resources/Scripts/C/ObjectScripts.c#L2892) Plaque on statue | lire | Si trouve, envoyez-le au Louvre, poste paye. |

**Observer dans Txt**

- **Plaque** · [hotspot4_a](../Resources/Scripts/Txt/room9.txt#L148) — It's too dark to read. · 'Si trouve, envoyez-le au Louvre, poste paye.'
- **Statue** · [hotspot5_b](../Resources/Scripts/Txt/room9.txt#L170) — Maybe there's a plaque somehwere.

<a id="piece-14"></a>
## 14 · Atelier

[Image](../game/assets/rooms/room_14.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L256) · [Variante Txt 7](../Resources/Scripts/Txt/room7.txt) · [Index](#index-des-40-fonds)

**Image** — À reprendre. Pomme, bol dessiné et profil académique sont des inventions. La V2 montre une nature morte inachevée, une petite feuille au motif de visage et un profil à droite. Conserver un dessin inquiétant, sans inventer l’identité du modèle. La caisse ne doit pas suggérer un coffre ouvrable. Le pot bleu est du décapant.

**Interactions** — Bol de fruits en cire, vieux pinceau et grand pot de décapant sont transportables. Les fruits sont le plat préféré du Tentacule vert. L’en-tête du bloc 167 répète le nom du pinceau. La tache 68 en 27 confirme son rôle. La traînée violette séchée provoque un refus de toucher. Voir le détail comparatif.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [164](../Resources/Scripts/C/ObjectScripts.c#L2908) Door | ouvrir, fermer, rejoindre | — |
| [165](../Resources/Scripts/C/ObjectScripts.c#L2933) Bowl of wax fruit | prendre, donner | — |
| [166](../Resources/Scripts/C/ObjectScripts.c#L2950) Paint Brush | prendre | — |
| [167](../Resources/Scripts/C/ObjectScripts.c#L2961) Paint Brush | prendre, utiliser, donner | — |
| [362](../Resources/Scripts/C/ObjectScripts.c#L2992) Easel | — | — |
| [363](../Resources/Scripts/C/ObjectScripts.c#L2997) Unfinished Painting | — | — |
| [364](../Resources/Scripts/C/ObjectScripts.c#L3002) Cafe | — | — |
| [365](../Resources/Scripts/C/ObjectScripts.c#L3007) Dried Purple Slime | identifier | I'M not going to touch that slime! |
| [366](../Resources/Scripts/C/ObjectScripts.c#L3018) Sketch | — | — |

**Observer dans Txt**

- **Dessin probable** · [hotspot5_c](../Resources/Scripts/Txt/room7.txt#L93) — It sure is spooky.
- **Trace violette** · [hotspot7_c](../Resources/Scripts/Txt/room7.txt#L133) — I'M not going to touch that slime! Même refus en examinant ou en essayant de prendre.
- **Fruits** · [object1_c](../Resources/Scripts/Txt/room7.txt#L154) — It's a bowl of wax fruit.
- **Pinceau** · [object2_c](../Resources/Scripts/Txt/room7.txt#L186) — It's an old paint brush.
- **Décapant** · [object3_c](../Resources/Scripts/Txt/room7.txt#L218) — It's a large can of paint remover.

<a id="piece-15"></a>
## 15 · Grenier électrique

[Image](../game/assets/rooms/room_15.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L266) · [Variante Txt 24](../Resources/Scripts/Txt/room24.txt) · [Index](#index-des-40-fonds)

**Image** — Les fils sont à distinguer du bois sous le plâtre. Montrer trois états visuels possibles, coupure, réparation et obscurité. La fenêtre reste barricadée.

**Interactions** — Réparer avec les outils après coupure générale en 08. Sous tension le personnage reçoit une décharge. Vérifier aussi la branche dans le noir. La réparation intervient dans la séquence de Fred et de la borne Meteor Mess. Les planches résistent aux outils.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [202](../Resources/Scripts/C/ObjectScripts.c#L3027) Hatch | ouvrir, fermer, tirer, rejoindre | — |
| [204](../Resources/Scripts/C/ObjectScripts.c#L3061) Wires | réparer, utiliser, ouvrir, fermer, allumer, éteindre, pousser, tirer, prendre | — |
| [399](../Resources/Scripts/C/ObjectScripts.c#L3102) Boarded up Window | ouvrir, tirer, réparer, utiliser | — |
| [401](../Resources/Scripts/C/ObjectScripts.c#L3124) Light | allumer, éteindre | — |
| [415](../Resources/Scripts/C/ObjectScripts.c#L3143) Wires | — | — |

**Observer dans Txt**

- **Fils** · [hotspot5_a](../Resources/Scripts/Txt/room24.txt#L41) — It's broken electrical wires.
- **Zone des travaux** · [hotspot4_a](../Resources/Scripts/Txt/room24.txt#L127) — Looks like this job was done in a rush.
- **Fils réparés** · [object1_c](../Resources/Scripts/Txt/room24.txt#L147) — The wires are fixed now.

<a id="piece-16"></a>
## 16 · Garage

[Image](../game/assets/rooms/room_16.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L276) · [Variante Txt 30](../Resources/Scripts/Txt/room30.txt) · [Index](#index-des-40-fonds)

**Image** — La voiture a des roues complètes malgré les cales. La V2 accentue les cales. Distinguer outils et poignée de robinet amovible. La plaque et les autocollants demandent des lectures localisées.

**Interactions** — Porte lourde, force requise. Ouvrir le coffre, y placer le météore selon la fin, refermer avant le démarrage avec la clé jaune. La poignée sert en 24. C lit THX 1138 sur la plaque, Txt lit ED SEL. Garder C par défaut. Les deux autocollants évoquent le tentacule à bord et Weird Ed.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [101](../Resources/Scripts/C/ObjectScripts.c#L3154) &lt; Unnamed &gt; | — | — |
| [110](../Resources/Scripts/C/ObjectScripts.c#L3159) Gate | ouvrir, tirer, fermer, pousser, rejoindre | — |
| [111](../Resources/Scripts/C/ObjectScripts.c#L3187) Garage Door | ouvrir, tirer, déverrouiller | — |
| [112](../Resources/Scripts/C/ObjectScripts.c#L3208) Garage Door | ouvrir, tirer, déverrouiller | — |
| [113](../Resources/Scripts/C/ObjectScripts.c#L3224) Garage Door | ouvrir, déverrouiller | — |
| [114](../Resources/Scripts/C/ObjectScripts.c#L3240) Garage Door | ouvrir, tirer, déverrouiller | — |
| [115](../Resources/Scripts/C/ObjectScripts.c#L3256) Garage Door | ouvrir, tirer, déverrouiller | — |
| [116](../Resources/Scripts/C/ObjectScripts.c#L3272) Garage Door | ouvrir, tirer, déverrouiller | — |
| [117](../Resources/Scripts/C/ObjectScripts.c#L3288) Garage Door | ouvrir, fermer, tirer, déverrouiller | — |
| [118](../Resources/Scripts/C/ObjectScripts.c#L3326) Trunk | ouvrir, fermer, verrouiller, déverrouiller, utiliser | — |
| [119](../Resources/Scripts/C/ObjectScripts.c#L3375) Tools | prendre, utiliser | — |
| [12](../Resources/Scripts/C/ObjectScripts.c#L3394) Meteor | prendre | — |
| [120](../Resources/Scripts/C/ObjectScripts.c#L3404) Water Faucet | prendre, utiliser | — |
| [153](../Resources/Scripts/C/ObjectScripts.c#L3419) &lt; Not Named &gt; | — | — |
| [26](../Resources/Scripts/C/ObjectScripts.c#L3424) Cement Slab | ouvrir, tirer, fermer, rejoindre | — |
| [268](../Resources/Scripts/C/ObjectScripts.c#L3451) License Plate | lire | THX 1138 |
| [330](../Resources/Scripts/C/ObjectScripts.c#L3462) Weird Edsel | utiliser | — |
| [331](../Resources/Scripts/C/ObjectScripts.c#L3486) Modified Rocket Engine | utiliser | — |
| [332](../Resources/Scripts/C/ObjectScripts.c#L3497) Modified Rocket Engine | utiliser | — |
| [333](../Resources/Scripts/C/ObjectScripts.c#L3508) Sign | lire | Tentacle on board! |
| [334](../Resources/Scripts/C/ObjectScripts.c#L3519) Bumper Sticker | lire | I heart Weird Ed. |
| [335](../Resources/Scripts/C/ObjectScripts.c#L3530) Shelf | — | — |

**Observer dans Txt**

- **Portillon** · [hotspot1_a](../Resources/Scripts/Txt/room30.txt#L5) — It's a gate to the pool.
- **Porte** · [object1_a](../Resources/Scripts/Txt/room30.txt#L130) — It's a heavy garage door.
- **Poignée** · [object2_a](../Resources/Scripts/Txt/room30.txt#L165) — It's a water faucet handle.
- **Autocollant** · [hotspot3_a](../Resources/Scripts/Txt/room30.txt#L186) — 'I heart Weird Ed.'
- **Panneau** · [hotspot4_a](../Resources/Scripts/Txt/room30.txt#L207) — 'Tentacle on board!'
- **Plaque** · [hotspot2_a](../Resources/Scripts/Txt/room30.txt#L228) — 'ED SEL'
- **Coffre** · [hotspot7_a](../Resources/Scripts/Txt/room30.txt#L293) — It's the edsel's trunk.
- **Outils** · [object4_a](../Resources/Scripts/Txt/room30.txt#L410) — It's a box of tools.
- **Météore** · [object5_a](../Resources/Scripts/Txt/room30.txt#L424) — The Meteor is in the trunk.
- **Étagère** · [hotspot5_c](../Resources/Scripts/Txt/room30.txt#L455) — It's a garage shelf.
- **Zone au sol** · [hotspot6_b](../Resources/Scripts/Txt/room30.txt#L504) — I wonder why this is here.
- **Voiture** · [hotspot8_c](../Resources/Scripts/Txt/room30.txt#L525) — It's a strange-looking edsel.
- **Zone des moteurs** · [hotspot9_b](../Resources/Scripts/Txt/room30.txt#L563) — Woah!

<a id="piece-17"></a>
## 17 · Salon de musique

[Image](../game/assets/rooms/room_17.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L295) · [Variante Txt 8](../Resources/Scripts/Txt/room8.txt) · [Index](#index-des-40-fonds)

**Image** — Le vase vert doit paraître en verre fragile. Le disque sur le haut-parleur et celui du phonographe représentent des états distincts. Une cassette visible dans le lecteur ne doit pas suggérer une cassette gratuite.

**Interactions** — Syd ou Razor peuvent jouer du piano. Le magnétophone prend une cassette, enregistre selon la source et doit être arrêté avant retrait. Le vase peut casser sous l’effet du son. La TV présente l’éditeur en 40. Les descriptions de disques et de cassettes dépendent du contenu.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [152](../Resources/Scripts/C/ObjectScripts.c#L3541) Door | ouvrir, fermer, rejoindre | — |
| [154](../Resources/Scripts/C/ObjectScripts.c#L3565) Vase | prendre | — |
| [155](../Resources/Scripts/C/ObjectScripts.c#L3579) Old Record | prendre, utiliser | — |
| [157](../Resources/Scripts/C/ObjectScripts.c#L3594) TV | allumer, utiliser, éteindre | — |
| [158](../Resources/Scripts/C/ObjectScripts.c#L3618) Cassette Recorder | allumer, éteindre, utiliser | — |
| [159](../Resources/Scripts/C/ObjectScripts.c#L3659) Cassette Tape | prendre, allumer, éteindre | — |
| [231](../Resources/Scripts/C/ObjectScripts.c#L3690) Record on Victrola | prendre, allumer, éteindre | — |
| [356](../Resources/Scripts/C/ObjectScripts.c#L3724) Piano Bench | — | — |
| [357](../Resources/Scripts/C/ObjectScripts.c#L3729) Piano | utiliser | — |
| [358](../Resources/Scripts/C/ObjectScripts.c#L3743) Victrola | allumer, éteindre, utiliser | — |
| [359](../Resources/Scripts/C/ObjectScripts.c#L3796) Speaker | — | — |

**Observer dans Txt**

- **Disque** · [object1_a](../Resources/Scripts/Txt/room8.txt#L66) — It's too dark to read. · It says: 'Loom soundtrack album.'
- **Cassette** · [object2_a](../Resources/Scripts/Txt/room8.txt#L111) — It's a blank cassette tape. · It's a cassette tape with old-fashioned music recorded on it. · It's a cassette tape with a loud, screeching noise recorded on it. · It's a cassette tape with some killer piano music recorded on it.
- **Autre disque** · [object5_a](../Resources/Scripts/Txt/room8.txt#L192) — It's too dark to read. · 'Tentacle mating calls.'
- **Disque posé** · [object3_c](../Resources/Scripts/Txt/room8.txt#L693) — It's too dark to read. · It says: 'Loom soundtrack album'.
- **Vase** · [object4_c](../Resources/Scripts/Txt/room8.txt#L732) — It's a fragile-looking glass vase. · It's broken from the noise.

<a id="piece-18"></a>
## 18 · Arcade

[Image](../game/assets/rooms/room_18.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L318) · [Variante Txt 11](../Resources/Scripts/Txt/room11.txt) · [Index](#index-des-40-fonds)

**Image** — Conserver six bornes dans l’ordre des objets 169 à 174, six monnayeurs et six états. Les pictogrammes seuls ne permettent pas de reconnaître chaque titre. L’affiche spatiale et la table sont distinctes.

**Interactions** — Les bornes prennent des pièces de 25 cents. Ouverture des caisses et contenu à suivre séparément. La table de air hockey est en panne. Meteor Mess donne accès au classement lié au laboratoire. C nomme une affiche Star Wars, Txt évoque un autre jeu. Ne pas fusionner ces références.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [168](../Resources/Scripts/C/ObjectScripts.c#L3806) Door | ouvrir, fermer, rejoindre | — |
| [169](../Resources/Scripts/C/ObjectScripts.c#L3831) Video Fever | utiliser, allumer, éteindre | — |
| [170](../Resources/Scripts/C/ObjectScripts.c#L3854) Disco Crazy | utiliser, allumer, éteindre | — |
| [171](../Resources/Scripts/C/ObjectScripts.c#L3876) Alien Slime | utiliser, allumer, éteindre | — |
| [172](../Resources/Scripts/C/ObjectScripts.c#L3898) Die Enemy Die | utiliser, allumer, éteindre | — |
| [173](../Resources/Scripts/C/ObjectScripts.c#L3921) Meteor Mess | utiliser, allumer, éteindre | — |
| [174](../Resources/Scripts/C/ObjectScripts.c#L3944) Kil Thrill | utiliser, allumer, éteindre | — |
| [215](../Resources/Scripts/C/ObjectScripts.c#L3966) Coin Box | prendre, utiliser, ouvrir, fermer, verrouiller, déverrouiller | — |
| [216](../Resources/Scripts/C/ObjectScripts.c#L4016) Coin Box | prendre, utiliser, ouvrir, fermer, déverrouiller | — |
| [217](../Resources/Scripts/C/ObjectScripts.c#L4065) Coin Box | prendre, utiliser, ouvrir, fermer, verrouiller, déverrouiller | — |
| [218](../Resources/Scripts/C/ObjectScripts.c#L4114) Coin Box | prendre, utiliser, ouvrir, fermer, déverrouiller | — |
| [219](../Resources/Scripts/C/ObjectScripts.c#L4163) Coin Box | prendre, utiliser, ouvrir, fermer, déverrouiller | — |
| [220](../Resources/Scripts/C/ObjectScripts.c#L4212) Coin Box | prendre, utiliser, ouvrir, fermer, déverrouiller | — |
| [221](../Resources/Scripts/C/ObjectScripts.c#L4262) Quater | prendre | — |
| [222](../Resources/Scripts/C/ObjectScripts.c#L4274) Quater | prendre | — |
| [223](../Resources/Scripts/C/ObjectScripts.c#L4287) Quater | prendre | — |
| [224](../Resources/Scripts/C/ObjectScripts.c#L4299) Quater | prendre | — |
| [225](../Resources/Scripts/C/ObjectScripts.c#L4312) Quater | prendre | — |
| [226](../Resources/Scripts/C/ObjectScripts.c#L4325) Quater | prendre | — |
| [367](../Resources/Scripts/C/ObjectScripts.c#L4338) Air Hockey Table | utiliser | — |
| [368](../Resources/Scripts/C/ObjectScripts.c#L4349) Star Wars Poster | lire | A Lucasfilm Ltd. Production. |
| [431](../Resources/Scripts/C/ObjectScripts.c#L4359) Video Fever | utiliser, allumer, éteindre | — |
| [432](../Resources/Scripts/C/ObjectScripts.c#L4389) Disco Crazy | utiliser, allumer, éteindre | — |
| [433](../Resources/Scripts/C/ObjectScripts.c#L4423) Alien Slime | utiliser, allumer, éteindre | — |
| [434](../Resources/Scripts/C/ObjectScripts.c#L4453) Die Enemy Die | utiliser, allumer, éteindre | — |
| [435](../Resources/Scripts/C/ObjectScripts.c#L4483) Meteor Mess | utiliser, allumer, éteindre | — |
| [436](../Resources/Scripts/C/ObjectScripts.c#L4514) Kill Thrill | utiliser, allumer, éteindre | — |

**Observer dans Txt**

- **Affiche** · [hotspot2_a](../Resources/Scripts/Txt/room11.txt#L90) — It's too dark to read. · The New Adventures of Zak McKracken · What a great game!
- **Table de air hockey** · [hotspot3_a](../Resources/Scripts/Txt/room11.txt#L116) — This game is broken.
- **Borne 1** · [hotspot4_c](../Resources/Scripts/Txt/room11.txt#L918) — It's too dark to read. · It's the video game 'Video Fever'.
- **Borne 2** · [hotspot5_d](../Resources/Scripts/Txt/room11.txt#L993) — It's too dark to read. · It's the video game 'Disco Crazy'.
- **Borne 3** · [hotspot6_c](../Resources/Scripts/Txt/room11.txt#L1068) — It's too dark to read. · It's the video game 'Alien Slime'.
- **Borne 4** · [hotspot7_c](../Resources/Scripts/Txt/room11.txt#L1143) — It's too dark to read. · It's the video game 'Die Enemy Die'.
- **Borne 5** · [hotspot8_d](../Resources/Scripts/Txt/room11.txt#L1225) — It's too dark to read. · It's the video game 'Meteor Mess'.
- **Borne 6** · [hotspot9_c](../Resources/Scripts/Txt/room11.txt#L1289) — It's too dark to read. · It's the video game 'Kill Thrill'.

<a id="piece-19"></a>
## 19 · Chambre d’Edna

[Image](../game/assets/rooms/room_19.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L328) · [Variante Txt 17](../Resources/Scripts/Txt/room17.txt) · [Index](#index-des-40-fonds)

**Image** — Il manque le miroir de plafond mentionné dans Txt en plus du miroir fissuré. La vue au périscope décrit un lit en cœur, le dessin ne donne cette forme qu’au coussin. Harmoniser avec le portrait de Fred en 11.

**Interactions** — Le parfum sent mauvais, le portrait de Fred est fixé, le lit suscite un refus. Prévoir petite clé, téléphone, lumière et présence d’Edna selon la séquence. L’échelle mène à la trappe 09. Aucun numéro de téléphone fixe dans le décor.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [210](../Resources/Scripts/C/ObjectScripts.c#L4549) Door | rejoindre | — |
| [294](../Resources/Scripts/C/ObjectScripts.c#L4561) Desk | — | — |
| [295](../Resources/Scripts/C/ObjectScripts.c#L4566) Cracked Mirro | — | — |
| [296](../Resources/Scripts/C/ObjectScripts.c#L4571) Mirror | — | — |
| [297](../Resources/Scripts/C/ObjectScripts.c#L4576) Light | allumer, éteindre | — |
| [298](../Resources/Scripts/C/ObjectScripts.c#L4595) Bed | utiliser | — |
| [299](../Resources/Scripts/C/ObjectScripts.c#L4606) Picture of Dr. Fred | ouvrir, tirer | — |
| [301](../Resources/Scripts/C/ObjectScripts.c#L4617) Plant | — | — |
| [302](../Resources/Scripts/C/ObjectScripts.c#L4622) Plant | — | — |
| [437](../Resources/Scripts/C/ObjectScripts.c#L4627) Perfume | — | — |
| [438](../Resources/Scripts/C/ObjectScripts.c#L4632) Pillow | — | — |
| [70](../Resources/Scripts/C/ObjectScripts.c#L4637) Door | ouvrir, fermer, rejoindre | — |
| [72](../Resources/Scripts/C/ObjectScripts.c#L4662) Phone | — | — |
| [74](../Resources/Scripts/C/ObjectScripts.c#L4667) Small Key | prendre, utiliser | — |

**Observer dans Txt**

- **Clé** · [object1_a](../Resources/Scripts/Txt/room17.txt#L259) — It's a small key.
- **Zone du miroir** · [hotspot3_b](../Resources/Scripts/Txt/room17.txt#L292) — I can't say I'm surprised.
- **Miroir au plafond** · [hotspot7_b](../Resources/Scripts/Txt/room17.txt#L349) — It's a ceiling mirror.
- **Portrait** · [hotspot8_b](../Resources/Scripts/Txt/room17.txt#L370) — That's Dr. Fred alright.
- **Forme en cœur** · [hotspot10_b](../Resources/Scripts/Txt/room17.txt#L403) — It's heart shaped.
- **Parfum** · [object3_a](../Resources/Scripts/Txt/room17.txt#L424) — It's Edna's perfume. And it smells TERRIBLE!

<a id="piece-20"></a>
## 20 · Chambre du Tentacule vert

[Image](../game/assets/rooms/room_20.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L346) · [Variante Txt 16](../Resources/Scripts/Txt/room16.txt) · [Index](#index-des-40-fonds)

**Image** — Le cadre abstrait est censé évoquer sa mère. Les affiches renvoient à un concert et au disco. La clé jaune doit ressembler à une clé de voiture. Seule la trappe mène à 21.

**Interactions** — Distinguer stéréo, cassette, démo et disque de cris nuptiaux. Les deux enceintes ont une marque lisible. L’examen du cadre livre une dédicace maternelle. Retirer le support pendant la lecture change l’état sonore. Le lit est jugé inconfortable.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [131](../Resources/Scripts/C/ObjectScripts.c#L4688) Mondo Stereo | allumer, éteindre | — |
| [192](../Resources/Scripts/C/ObjectScripts.c#L4735) Hatch | ouvrir, prendre, fermer, tirer, rejoindre | — |
| [194](../Resources/Scripts/C/ObjectScripts.c#L4767) Yellow Key | prendre, utiliser | — |
| [195](../Resources/Scripts/C/ObjectScripts.c#L4783) Cassette Tape | prendre, allumer, éteindre | — |
| [235](../Resources/Scripts/C/ObjectScripts.c#L4815) Record | prendre, utiliser, lire | Tentacle mating calls. |
| [238](../Resources/Scripts/C/ObjectScripts.c#L4836) Demo Tape | prendre | — |
| [393](../Resources/Scripts/C/ObjectScripts.c#L4851) Left Speaker | — | — |
| [394](../Resources/Scripts/C/ObjectScripts.c#L4862) Right Speaker | lire | THX Sound |
| [396](../Resources/Scripts/C/ObjectScripts.c#L4872) Poster | lire | See Ron Gilbert Live at the Forum! |
| [397](../Resources/Scripts/C/ObjectScripts.c#L4883) Poster | — | — |
| [398](../Resources/Scripts/C/ObjectScripts.c#L4888) Bed | — | — |
| [439](../Resources/Scripts/C/ObjectScripts.c#L4893) Picture | lire | To my slimiest son, love MOM |

**Observer dans Txt**

- **Enceintes** · [hotspot1_b](../Resources/Scripts/Txt/room16.txt#L63), [hotspot3_a](../Resources/Scripts/Txt/room16.txt#L85) — It's too dark to read. · 'THX Sound'
- **Dédicace** · [hotspot4_a](../Resources/Scripts/Txt/room16.txt#L107) — It's too dark to read. · 'To my slimiest son, love MOM.'
- **Affiche** · [hotspot7_a](../Resources/Scripts/Txt/room16.txt#L129) — It's too dark to read. · 'See Ron Gilbert Live at the Forum!'
- **Clé** · [object4_a](../Resources/Scripts/Txt/room16.txt#L241) — It looks like a car key.
- **Disque** · [object5_a](../Resources/Scripts/Txt/room16.txt#L273) — 'Tentacle mating calls.'
- **Autre affiche** · [hotspot5_b](../Resources/Scripts/Txt/room16.txt#L359) — It's too dark to read. · I think it speaks for itself.
- **Chaîne** · [hotspot6_d](../Resources/Scripts/Txt/room16.txt#L381) — Wow! This thing is sweet.
- **Lit** · [hotspot8_b](../Resources/Scripts/Txt/room16.txt#L637) — It doesn't look very comfortable.
- **Inscription** · [hotspot9_b](../Resources/Scripts/Txt/room16.txt#L658) — It's too dark to read.

<a id="piece-21"></a>
## 21 · Chambre radio

[Image](../game/assets/rooms/room_21.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L370) · [Variante Txt 15](../Resources/Scripts/Txt/room15.txt) · [Index](#index-des-40-fonds)

**Image** — L’avis aux deux yeux doit évoquer le météore violet recherché, sans graver son numéro variable. La radio doit présenter un emplacement de tube vide puis rempli.

**Portrait 388** — [Le script identifie Edna](../Resources/Scripts/C/ObjectScripts.c#L4976). Ouvrir ou tirer indique que le cadre est solidement fixé. Portrait repris avec ImageGen d’après la [vue de face du projet](../game/assets/sprites/references/nurse_edna_turnaround_contact_v1.png). Visage bleu, lunettes noires rectangulaires, boucles blanches et coiffe à croix rouge sur fond bleu nuit. Insertion de 189 × 189 px en (374, 221) dans le cadre existant. Le portrait 151 du palier 11 reste à harmoniser.

**Interactions** — Bernard peut installer le tube de 03. Selon sa compétence, le personnage identifie le W-88 ou soupçonne seulement une pièce absente. La lecture de l’affiche donne le contact de la police. Prévoir la pièce de dix cents et l’échelle vers 20.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [189](../Resources/Scripts/C/ObjectScripts.c#L4909) Door | ouvrir, fermer, rejoindre | — |
| [190](../Resources/Scripts/C/ObjectScripts.c#L4934) Dime | prendre, utiliser | — |
| [191](../Resources/Scripts/C/ObjectScripts.c#L4950) Radio Tube | prendre | — |
| [214](../Resources/Scripts/C/ObjectScripts.c#L4965) Ladder | rejoindre | — |
| [388](../Resources/Scripts/C/ObjectScripts.c#L4977) Picture of Nurse Edna | ouvrir, tirer | — |
| [389](../Resources/Scripts/C/ObjectScripts.c#L4988) Water Poster | lire | — |
| [390](../Resources/Scripts/C/ObjectScripts.c#L4999) Tube Socket | réparer, utiliser | — |
| [391](../Resources/Scripts/C/ObjectScripts.c#L5019) Radio | réparer, allumer, éteindre | — |
| [392](../Resources/Scripts/C/ObjectScripts.c#L5073) Bed | — | — |

**Observer dans Txt**

- **Monnaie** · [object1_a](../Resources/Scripts/Txt/room15.txt#L68) — '1977'
- **Avis de recherche** · [hotspot2_a](../Resources/Scripts/Txt/room15.txt#L92) — It's too dark to read. · 'WANTED: For terrible acts of violence.' · 'One murderous purple slimy meteor.' · 'If found, call 3412.' · 'If found, call 1138.' · 'If found, call 9111.' · 'If found, call 1977.' · 'If found, call 0525.'
- **Radio** · [hotspot5_a](../Resources/Scripts/Txt/room15.txt#L185) — It's a high-tech radio.
- **Portrait** · [hotspot3_b](../Resources/Scripts/Txt/room15.txt#L202) — I'd hate to wake up to THAT every morning.
- **Support** · [hotspot4_c](../Resources/Scripts/Txt/room15.txt#L226) — It's missing a type W-88 vacuum tube. · It might be missing a part.
- **Tube** · [object2_c](../Resources/Scripts/Txt/room15.txt#L299) — There's a radio tube in the socket.

<a id="piece-22"></a>
## 22 · Cabinet médical

[Image](../game/assets/rooms/room_22.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L388) · [Variante Txt 10](../Resources/Scripts/Txt/room10.txt) · [Index](#index-des-40-fonds)

**Image** — Le manuscrit ressemble à une pile de livres, le tableau et les deux diplômes sont visibles. Distinguer planche médicale et dossier. L’illustration d’un cerveau est une interprétation, la lecture plaisante sur un cœur de caramel.

**Interactions** — L’avis sur les mémoires du météore varie selon le lecteur et la réécriture. La machine en 27 permet la correction. Le tableau décrit la structure d’un météore. Diplômes de Fred et de momification, squelette effrayant et dossier médical ont des réactions propres.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [175](../Resources/Scripts/C/ObjectScripts.c#L5083) Door | ouvrir, fermer, rejoindre | — |
| [176](../Resources/Scripts/C/ObjectScripts.c#L5108) Desk | ouvrir, tirer, fermer, pousser | — |
| [177](../Resources/Scripts/C/ObjectScripts.c#L5124) Manuscript | réparer, prendre, lire, utiliser | — |
| [369](../Resources/Scripts/C/ObjectScripts.c#L5157) Mail-A-Med Degree | lire | Presented to Doctor Fred. |
| [370](../Resources/Scripts/C/ObjectScripts.c#L5167) Docs 'R Us Diploma | lire | Degree for mumifying and bandaging. |
| [371](../Resources/Scripts/C/ObjectScripts.c#L5178) Desk Lamp | allumer, éteindre | — |
| [372](../Resources/Scripts/C/ObjectScripts.c#L5198) Desk | ouvrir, fermer | — |
| [373](../Resources/Scripts/C/ObjectScripts.c#L5214) Black Board | lire | It looks like formulas describing the structure of a meteor! That's strange. |
| [374](../Resources/Scripts/C/ObjectScripts.c#L5225) Examination | pousser, tirer | — |
| [375](../Resources/Scripts/C/ObjectScripts.c#L5236) Real Skeleton | identifier | Oooh! That's scary! |
| [376](../Resources/Scripts/C/ObjectScripts.c#L5247) Medical Diagram | lire | Chewy carmel center. |
| [377](../Resources/Scripts/C/ObjectScripts.c#L5258) Medical Cabinet | ouvrir, déverrouiller | — |
| [412](../Resources/Scripts/C/ObjectScripts.c#L5269) Medical Chart | lire | WOW! That's neat!! · Yuck. That's disgusting! |

**Observer dans Txt**

- **Manuscrit** · [object2_a](../Resources/Scripts/Txt/room10.txt#L115) — It looks like someone's memoir, · but the writing is terrible! · It's written by a meteor? · How strange! · This is great stuff! · The whole world should see it. · This is the worst junk I've ever read.
- **Tableau noir** · [hotspot4_a](../Resources/Scripts/Txt/room10.txt#L144) — It's too dark to read. · It looks like formulas... · ...describing the structure of a meteor! · That's strange.
- **Diplôme** · [hotspot5_a](../Resources/Scripts/Txt/room10.txt#L171) — It's too dark to read. · 'Degree for mummifying and bandaging.'
- **Certificat** · [hotspot6_a](../Resources/Scripts/Txt/room10.txt#L193) — It's too dark to read. · 'Presented to Doctor Fred.'
- **Dossier** · [hotspot8_a](../Resources/Scripts/Txt/room10.txt#L236) — It's too dark to read. · Yuck. That's disgusting!
- **Planche médicale** · [hotspot11_a](../Resources/Scripts/Txt/room10.txt#L298) — It's too dark to read. · 'Chewy carmel center.'

<a id="piece-23"></a>
## 23 · Chambre noire

[Image](../game/assets/rooms/room_23.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L398) · [Variante Txt 13](../Resources/Scripts/Txt/room13.txt) · [Index](#index-des-40-fonds)

**Image** — Séparer le plateau, le papier et l’agrandisseur. Le liquide ne doit pas sembler déjà présent. Conserver les tiroirs verrouillés et la lampe rouge.

**Interactions** — Mettre le contenu de l’éponge dans le bac vide. Un bac plein refuse un nouveau remplissage. Distinguer eau et révélateur. Utiliser la pellicule lance le développement. Les tiroirs suggèrent des expériences dans Txt sans donner accès à des photos gratuites.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [182](../Resources/Scripts/C/ObjectScripts.c#L5290) Door | ouvrir, fermer, rejoindre | — |
| [382](../Resources/Scripts/C/ObjectScripts.c#L5315) Enlarger | — | — |
| [383](../Resources/Scripts/C/ObjectScripts.c#L5320) Developer Tray | utiliser | — |
| [384](../Resources/Scripts/C/ObjectScripts.c#L5358) Desk | — | — |
| [385](../Resources/Scripts/C/ObjectScripts.c#L5363) File Drawers | ouvrir, déverrouiller | — |
| [413](../Resources/Scripts/C/ObjectScripts.c#L5379) Red Light | allumer, éteindre | — |

**Observer dans Txt**

- **Tiroirs** · [hotspot5_a](../Resources/Scripts/Txt/room13.txt#L36) — I wonder if photos of experiments are kept in here.
- **Bac** · [hotspot2_c](../Resources/Scripts/Txt/room13.txt#L62) — It's a tray to develop film.
- **Agrandisseur** · [hotspot3_b](../Resources/Scripts/Txt/room13.txt#L426) — It's an enlarger for photographs.

<a id="piece-24"></a>
## 24 · Salle de bains

[Image](../game/assets/rooms/room_24.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L409) · [Variante Txt 21](../Resources/Scripts/Txt/room21.txt) · [Index](#index-des-40-fonds)

**Image** — L’éponge est introuvable sur le fond. Le rideau est déjà tiré sur le côté et Ted absent. Prévoir un rideau fermé, Ted et le numéro variable sur des calques liés à la séquence. Ne pas confondre lavabo et douche.

**Interactions** — Ouvrir ou fermer le rideau, actionner la chasse, soulever le couvercle, remplir bocal ou éponge au lavabo. La douche exige la poignée de 16. L’éponge peut absorber le contenu du bocal ou le révélateur en 29. L’état de l’eau intervient aussi en 25.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [212](../Resources/Scripts/C/ObjectScripts.c#L5404) Water Faucet | utiliser | — |
| [233](../Resources/Scripts/C/ObjectScripts.c#L5417) Sink | allumer, éteindre, utiliser | — |
| [239](../Resources/Scripts/C/ObjectScripts.c#L5442) &lt;No Name&gt; | — | — |
| [266](../Resources/Scripts/C/ObjectScripts.c#L5447) Shower Curtain | ouvrir, fermer, tirer | — |
| [309](../Resources/Scripts/C/ObjectScripts.c#L5471) Cracked Mirror | — | — |
| [311](../Resources/Scripts/C/ObjectScripts.c#L5476) Toilet | ouvrir, fermer, utiliser | — |
| [312](../Resources/Scripts/C/ObjectScripts.c#L5498) Pull Chain | tirer, utiliser | — |
| [313](../Resources/Scripts/C/ObjectScripts.c#L5509) Toilet | — | — |
| [80](../Resources/Scripts/C/ObjectScripts.c#L5514) Door | ouvrir, fermer, rejoindre | — |
| [81](../Resources/Scripts/C/ObjectScripts.c#L5538) Toilet Lid | ouvrir, fermer | — |
| [82](../Resources/Scripts/C/ObjectScripts.c#L5554) Shower Curtain | ouvrir, tirer, fermer | — |
| [83](../Resources/Scripts/C/ObjectScripts.c#L5570) Shower Curtain | ouvrir, tirer, fermer | — |
| [84](../Resources/Scripts/C/ObjectScripts.c#L5585) Shower Curtain | ouvrir, tirer, fermer | — |
| [85](../Resources/Scripts/C/ObjectScripts.c#L5601) Water Faucet | ouvrir, allumer, fermer, éteindre, réparer, utiliser | — |
| [86](../Resources/Scripts/C/ObjectScripts.c#L5641) &lt;No Name&gt; | — | — |
| [87](../Resources/Scripts/C/ObjectScripts.c#L5646) &lt;No Name&gt; | — | — |
| [88](../Resources/Scripts/C/ObjectScripts.c#L5651) &lt;No Name&gt; | — | — |
| [89](../Resources/Scripts/C/ObjectScripts.c#L5656) &lt;No Name&gt; | — | — |
| [90](../Resources/Scripts/C/ObjectScripts.c#L5661) Sponge | prendre, utiliser, donner | — |

**Observer dans Txt**

- **Robinet de douche** · [object2_a](../Resources/Scripts/Txt/room21.txt#L233) — The handle's missing. · It's the shower's water faucet.
- **Éponge** · [object7_c](../Resources/Scripts/Txt/room21.txt#L590) — It's an old, grimey sponge.

<a id="piece-25"></a>
## 25 · Gymnase

[Image](../game/assets/rooms/room_25.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L425) · [Variante Txt 20](../Resources/Scripts/Txt/room20.txt) · [Index](#index-des-40-fonds)

**Image** — Le calendrier ne montre pas la date entourée. Prévoir mai 1972 et le jour de la mort de Ted sans en inventer la valeur. Le sarcophage fermé doit pouvoir masquer le corps et l’oreiller.

**Interactions** — La TV ne capte pas le câble. Le calendrier résiste à l’arrachage. L’affiche présente la momie élue en 982 avant notre ère. Ouvrir le sarcophage, examiner son contenu et utiliser la machine pour gagner en force. Vérifier ensuite la grille 01 et la porte du garage.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [304](../Resources/Scripts/C/ObjectScripts.c#L5698) TV | allumer | — |
| [305](../Resources/Scripts/C/ObjectScripts.c#L5712) Pillow | — | — |
| [306](../Resources/Scripts/C/ObjectScripts.c#L5717) Playboy Calar | lire, tirer, prendre | May 1972, and Ted's Deathday is circled! |
| [307](../Resources/Scripts/C/ObjectScripts.c#L5733) Poster | lire | Miss Mummy of 982 BC. |
| [308](../Resources/Scripts/C/ObjectScripts.c#L5744) Surplus Body | identifier | Yuck! |
| [76](../Resources/Scripts/C/ObjectScripts.c#L5755) Door | ouvrir, fermer, rejoindre | — |
| [77](../Resources/Scripts/C/ObjectScripts.c#L5780) Sarcophagus | ouvrir, fermer | — |
| [78](../Resources/Scripts/C/ObjectScripts.c#L5796) Hunk-O-Matic | utiliser | — |
| [79](../Resources/Scripts/C/ObjectScripts.c#L5807) Door | ouvrir, fermer, rejoindre | — |

**Observer dans Txt**

- **Calendrier** · [hotspot3_a](../Resources/Scripts/Txt/room20.txt#L75) — It's too dark to read. · May 1972, and Ted's Deathday is circled!
- **Zone du corps de rechange** · [hotspot4_a](../Resources/Scripts/Txt/room20.txt#L106) — Yuck! Même réaction en examinant, prenant ou utilisant.
- **Affiche** · [hotspot5_a](../Resources/Scripts/Txt/room20.txt#L127) — It's too dark to read. · Miss Mummy of 982 BC.
- **Appareil** · [object3_a](../Resources/Scripts/Txt/room20.txt#L197) — This looks like it could supply a good workout.
- **Contenu du sarcophage** · [object5_a](../Resources/Scripts/Txt/room20.txt#L264) — Only the bear essentials for the afterlife.
- **Oreiller** · [object4_b](../Resources/Scripts/Txt/room20.txt#L285) — I guess even after death it doesn't hurt to be comfortable.

<a id="piece-26"></a>
## 26 · Chambre d’Ed

[Image](../game/assets/rooms/room_26.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L437) · [Variante Txt 19](../Resources/Scripts/Txt/room19.txt) · [Index](#index-des-40-fonds)

**Image** — La tirelire rose devrait évoquer le verre. Le hamster est peint sur le fond. Garder la carte et les trois pièces masquées au bon moment. Le plan stratégique ne représente pas les photos recherchées.

**Interactions** — La tirelire est fixée, sa casse doit révéler trois pièces de dix cents. Le hamster peut être emporté et rendu. La carte porte une indication de sens. Le plan est incompréhensible, le fanion a son cri de ralliement. Les deux maquettes ont des réactions distinctes dans Txt.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [1](../Resources/Scripts/C/ObjectScripts.c#L5842) Hamster | prendre, utiliser, donner | — |
| [2](../Resources/Scripts/C/ObjectScripts.c#L5863) Piggy Bank | prendre, ouvrir, fermer, réparer | — |
| [257](../Resources/Scripts/C/ObjectScripts.c#L5897) Penant | lire | L.F.L.U. Rah! |
| [258](../Resources/Scripts/C/ObjectScripts.c#L5908) Fighter Jet | — | — |
| [259](../Resources/Scripts/C/ObjectScripts.c#L5913) X-Wing Model | — | — |
| [260](../Resources/Scripts/C/ObjectScripts.c#L5918) Strategic Plan | lire | Hmm. It doesn't make any sense. |
| [261](../Resources/Scripts/C/ObjectScripts.c#L5929) Bed | — | — |
| [262](../Resources/Scripts/C/ObjectScripts.c#L5934) Window | — | — |
| [3](../Resources/Scripts/C/ObjectScripts.c#L5939) Dime | prendre, utiliser | — |
| [4](../Resources/Scripts/C/ObjectScripts.c#L5953) Dime | prendre, utiliser | — |
| [5](../Resources/Scripts/C/ObjectScripts.c#L5969) Dime | prendre, utiliser | — |
| [6](../Resources/Scripts/C/ObjectScripts.c#L5985) Door | ouvrir, fermer, rejoindre | — |
| [71](../Resources/Scripts/C/ObjectScripts.c#L6011) Card Key | prendre, lire, utiliser | This side up. |

**Observer dans Txt**

- **Plan** · [hotspot2_a](../Resources/Scripts/Txt/room19.txt#L224) — It's too dark to read. · Hmm. It doesn't make any sense.
- **Fanion** · [hotspot3_a](../Resources/Scripts/Txt/room19.txt#L246) — 'L.F.L.U. Rah!'
- **Hamster** · [object2_a](../Resources/Scripts/Txt/room19.txt#L293) — Oh, how cute!
- **Carte** · [object3_a](../Resources/Scripts/Txt/room19.txt#L339) — 'This side up.'
- **Tirelire** · [object1_a](../Resources/Scripts/Txt/room19.txt#L389) — It's a glass piggy bank.
- **Pièce 1** · [object4_a](../Resources/Scripts/Txt/room19.txt#L421) — '1944'
- **Pièce 2** · [object5_a](../Resources/Scripts/Txt/room19.txt#L453) — '1966'
- **Pièce 3** · [object6_a](../Resources/Scripts/Txt/room19.txt#L485) — '1982'
- **Maquette 1** · [hotspot5_b](../Resources/Scripts/Txt/room19.txt#L518) — Cool model.
- **Maquette 2** · [hotspot6_b](../Resources/Scripts/Txt/room19.txt#L527) — I wish I had one of those.

<a id="piece-27"></a>
## 27 · Bureau de la machine à écrire

[Image](../game/assets/rooms/room_27.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L461) · [Variante Txt 22](../Resources/Scripts/Txt/room22.txt) · [Index](#index-des-40-fonds)

**Image** — La tache rouge masque la porte. La plante décorative de gauche doit rester distincte du pot vide à droite. Rendre lisibles croissance, bouche et accès en hauteur sans afficher une porte anticipée.

**Interactions** — Le décapant de 14 révèle le passage vers 15. La machine sert au manuscrit et à l’adresse de l’éditeur si elle est connue. Eau radioactive pour la croissance, révélateur mortel, soda pour les rots. La plante peut mordre. Son état conditionne la montée vers 28.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [211](../Resources/Scripts/C/ObjectScripts.c#L6037) Door | utiliser, identifier | It bit me! |
| [290](../Resources/Scripts/C/ObjectScripts.c#L6053) Fireplace | — | — |
| [291](../Resources/Scripts/C/ObjectScripts.c#L6058) Family Portrait | ouvrir, tirer | — |
| [292](../Resources/Scripts/C/ObjectScripts.c#L6069) Pot for plant | utiliser | — |
| [409](../Resources/Scripts/C/ObjectScripts.c#L6108) Typewriter | réparer, utiliser | — |
| [410](../Resources/Scripts/C/ObjectScripts.c#L6143) Desk | — | — |
| [411](../Resources/Scripts/C/ObjectScripts.c#L6148) Plant | — | — |
| [66](../Resources/Scripts/C/ObjectScripts.c#L6153) Door | ouvrir, fermer, rejoindre | — |
| [67](../Resources/Scripts/C/ObjectScripts.c#L6178) Man-eating plant | utiliser, rejoindre | — |
| [68](../Resources/Scripts/C/ObjectScripts.c#L6193) Paint Blotch | utiliser | — |
| [69](../Resources/Scripts/C/ObjectScripts.c#L6207) Door | ouvrir, fermer, rejoindre | — |

**Observer dans Txt**

- **Porte cachée** · [hotspot2_a](../Resources/Scripts/Txt/room22.txt#L33) — It was hidden by the paint!
- **Peinture** · [hotspot3_c](../Resources/Scripts/Txt/room22.txt#L53), [object1_c](../Resources/Scripts/Txt/room22.txt#L526) — Paint is all over the wall!
- **Machine** · [hotspot4_c](../Resources/Scripts/Txt/room22.txt#L99) — It's an antique typewriter.
- **Portrait** · [hotspot6_b](../Resources/Scripts/Txt/room22.txt#L456) — One big happy family.
- **Pot** · [hotspot7_b](../Resources/Scripts/Txt/room22.txt#L500) — It's empty.
- **Plante** · [object3_c](../Resources/Scripts/Txt/room22.txt#L576) — No, you can't whisper in my ear! · It's burping like crazy! · The radioactive water made it grow tremendously! · It looks like I could climb it.

<a id="piece-28"></a>
## 28 · Observatoire

[Image](../game/assets/rooms/room_28.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L496) · [Variante Txt 23](../Resources/Scripts/Txt/room23.txt) · [Index](#index-des-40-fonds)

**Image** — Deux boutons et une fente visibles. Le diagramme doit montrer un impact terrestre. Le trou au sol est le seul retour. Conserver des vues de lunette séparées.

**Interactions** — Insérer dix cents, choisir une direction et observer. Les commandes refusent une mauvaise pièce ou une rotation impossible. L’orientation donne des vues différentes, dont l’inscription minuscule du grenier. Si la plante disparaît, le retour peut être bloqué.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [232](../Resources/Scripts/C/ObjectScripts.c#L6237) Hole | rejoindre | — |
| [402](../Resources/Scripts/C/ObjectScripts.c#L6257) Astronomy Chart | lire | It shows the trajectory of a meteorite impacting Earth. |
| [403](../Resources/Scripts/C/ObjectScripts.c#L6267) Control Panel | lire | Insert dime. |
| [404](../Resources/Scripts/C/ObjectScripts.c#L6276) Left Button | lire | Rotate left. |
| [405](../Resources/Scripts/C/ObjectScripts.c#L6302) Right Button | lire, pousser | Rotate right. |
| [406](../Resources/Scripts/C/ObjectScripts.c#L6329) Really Powerful Telescope | utiliser | — |
| [407](../Resources/Scripts/C/ObjectScripts.c#L6339) Coin Slot | lire, utiliser | Donations kindly accepted. |

**Observer dans Txt**

- **Diagramme** · [hotspot8_a](../Resources/Scripts/Txt/room23.txt#L30) — It's too dark to read. · It shows the trajectory of a meteorite impacting Earth.
- **Bouton droit** · [hotspot4_a](../Resources/Scripts/Txt/room23.txt#L57) — Rotate right.
- **Fente** · [hotspot1_a](../Resources/Scripts/Txt/room23.txt#L199) — 'Donations kindly accepted.'
- **Bouton gauche** · [hotspot3_a](../Resources/Scripts/Txt/room23.txt#L220) — Rotate left.
- **Télescope** · [hotspot6_a](../Resources/Scripts/Txt/room23.txt#L315) — That's the second biggest telescope I've ever seen.
- **Commandes** · [hotspot5_a](../Resources/Scripts/Txt/room23.txt#L394) — It's the telescope control panel.

<a id="piece-29"></a>
## 29 · Vide sanitaire

[Image](../game/assets/rooms/room_29.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L506) · [Variante Txt 36](../Resources/Scripts/Txt/room36.txt) · [Index](#index-des-40-fonds)

**Image** — Trois cibles à distinguer. Grille verticale gauche vers 01, caillebotis haut sous 36 et vanne à droite. La petite trace cyan au sol doit être masquée avant la casse puis après absorption. Rendre le caillebotis supérieur plus évident.

**Interactions** — La grille d’entrée et celle du jardin partagent leur état. Le caillebotis est hors d’atteinte. L’éponge récupère la flaque de révélateur, le bocal échoue. La vanne modifie le niveau de la piscine et met en jeu le refroidissement du réacteur.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [213](../Resources/Scripts/C/ObjectScripts.c#L6373) Grate | ouvrir, tirer, fermer, pousser, rejoindre | — |
| [267](../Resources/Scripts/C/ObjectScripts.c#L6397) Floor Grating | identifier | I can't reach it. |
| [32](../Resources/Scripts/C/ObjectScripts.c#L6408) Puddle of Developer | prendre, utiliser | — |
| [33](../Resources/Scripts/C/ObjectScripts.c#L6431) Water Valve | ouvrir, allumer, fermer, éteindre | — |

Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-30"></a>
## 30 · Laboratoire

[Image](../game/assets/rooms/room_30.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L521) · [Variante Txt 34](../Resources/Scripts/Txt/room34.txt) · [Index](#index-des-40-fonds)

**Image** — Le distributeur, les trois sièges et le panneau à quatre boutons sont présents. Distinguer le lecteur de carte du sas de la fente à monnaie et du casier contenant la tenue de protection.

**Interactions** — Le distributeur attend 25 cents. Le Zom-b-Matic demande un enfant. Ouvrir le casier donne accès à la tenue. La carte déverrouille le sas vers 51. Le panneau lance la séquence de destruction selon les boutons pressés. Ne pas peindre l’ordre sur le fond.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [136](../Resources/Scripts/C/ObjectScripts.c#L6459) Door | ouvrir, rejoindre | — |
| [137](../Resources/Scripts/C/ObjectScripts.c#L6470) Locker | ouvrir, fermer | — |
| [145](../Resources/Scripts/C/ObjectScripts.c#L6486) Cold Can of Pepsi | ouvrir, utiliser, prendre, lire | 12 fluid ounces (354 ml) |
| [237](../Resources/Scripts/C/ObjectScripts.c#L6512) Door | ouvrir, fermer, rejoindre, déverrouiller, utiliser, verrouiller | — |
| [253](../Resources/Scripts/C/ObjectScripts.c#L6547) Radiation Suit | utiliser, prendre | — |
| [349](../Resources/Scripts/C/ObjectScripts.c#L6590) Pepsi Machine | lire, utiliser | Please insert one quarter. |
| [350](../Resources/Scripts/C/ObjectScripts.c#L6613) Zom-B-matic | lire | Please insert one kid. |
| [351](../Resources/Scripts/C/ObjectScripts.c#L6624) Girl Zombie | — | — |
| [352](../Resources/Scripts/C/ObjectScripts.c#L6629) Boy Zombie | — | — |
| [408](../Resources/Scripts/C/ObjectScripts.c#L6634) Card Slot | lire, déverrouiller, utiliser, verrouiller | Insert card key to unlock door. |
| [417](../Resources/Scripts/C/ObjectScripts.c#L6655) Control Panel | lire | To initiate destruct sequence: Press buttons in proper order. |
| [418](../Resources/Scripts/C/ObjectScripts.c#L6666) Button 1 | pousser | — |
| [419](../Resources/Scripts/C/ObjectScripts.c#L6679) Button 2 | pousser | — |
| [420](../Resources/Scripts/C/ObjectScripts.c#L6692) Button 3 | pousser | — |
| [421](../Resources/Scripts/C/ObjectScripts.c#L6705) Button 4 | pousser | — |

**Observer dans Txt**

- **Lecteur** · [hotspot9_a](../Resources/Scripts/Txt/room34.txt#L186) — 'Insert card key to unlock door.'
- **Machine** · [hotspot10_a](../Resources/Scripts/Txt/room34.txt#L207) — 'Please insert one kid.'
- **Distributeur** · [hotspot1_a](../Resources/Scripts/Txt/room34.txt#L212) — 'Please insert one quarter.'
- **Casier** · [hotspot11_a](../Resources/Scripts/Txt/room34.txt#L250), [object2_a](../Resources/Scripts/Txt/room34.txt#L317) — It's a metal locker.
- **Tenue** · [object3_a](../Resources/Scripts/Txt/room34.txt#L284) — It's a radiation suit.
- **Panneau** · [hotspot3_a](../Resources/Scripts/Txt/room34.txt#L338) — To initiate destruct sequence: · Press buttons in proper order.
- **Canette** · [object5_a](../Resources/Scripts/Txt/room34.txt#L371) — '12 fluid ounces (354 ml)'
- **Boutons** · [hotspot5_b](../Resources/Scripts/Txt/room34.txt#L400), [hotspot6_a](../Resources/Scripts/Txt/room34.txt#L424), [hotspot7_a](../Resources/Scripts/Txt/room34.txt#L448), [hotspot8_a](../Resources/Scripts/Txt/room34.txt#L472) — It's a button.

<a id="piece-31"></a>
## 31 · Entrée du laboratoire

[Image](../game/assets/rooms/room_31.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L563) · [Variante Txt 33](../Resources/Scripts/Txt/room33.txt) · [Index](#index-des-40-fonds)

**Image** — Le clavier à gauche répond à la porte intérieure du cachot. La manivelle dessinée à droite de l’écran doit se lire comme un périscope avec oculaire. Préserver la porte droite.

**Interactions** — Le plan représente le manoir. Utiliser le périscope révèle un lit en cœur en 19. La porte vers 30 peut rester coincée et dépendre d’un événement global. Ne pas proposer une nouvelle énigme de code en examinant le schéma.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [133](../Resources/Scripts/C/ObjectScripts.c#L6723) Door | ouvrir, fermer, rejoindre | — |
| [135](../Resources/Scripts/C/ObjectScripts.c#L6749) Door | ouvrir, fermer, rejoindre | — |
| [347](../Resources/Scripts/C/ObjectScripts.c#L6779) Control Panel | — | — |
| [348](../Resources/Scripts/C/ObjectScripts.c#L6784) Periscope | utiliser | — |
| [416](../Resources/Scripts/C/ObjectScripts.c#L6795) Map of House | — | — |

**Observer dans Txt**

- **Plan** · [hotspot1_b](../Resources/Scripts/Txt/room33.txt#L556) — It's a map of the mansion.

<a id="piece-33"></a>
## 33 · Manoir lointain

[Image](../game/assets/rooms/room_33.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L592) · [Variante Txt 40](../Resources/Scripts/Txt/room40.txt) · [Index](#index-des-40-fonds)

**Image** — Vue de séquence, maison éloignée et éteinte. Les fenêtres éclairées appartiennent à une autre variante, 47. Le numéro Txt correspond à une séquence de présentation, pas à une définition d’objet.

**Interactions** — Aucune action locale spécifique sur la lune, l’arbre ou la maison dans les blocs inspectés. Réserver les effets de ciel et de lumière aux séquences.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [10](../Resources/Scripts/C/ObjectScripts.c#L6815) &lt;No Name&gt; | — | — |
| [11](../Resources/Scripts/C/ObjectScripts.c#L6820) &lt;No Name&gt; | — | — |
| [7](../Resources/Scripts/C/ObjectScripts.c#L6825) &lt;No Name&gt; | — | — |
| [73](../Resources/Scripts/C/ObjectScripts.c#L6830) &lt;No Name&gt; | — | — |
| [8](../Resources/Scripts/C/ObjectScripts.c#L6835) &lt;No Name&gt; | — | — |
| [9](../Resources/Scripts/C/ObjectScripts.c#L6840) &lt;No Name&gt; | — | — |

Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-36"></a>
## 36 · Réserve

[Image](../game/assets/rooms/room_36.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L608) · [Variante Txt 27](../Resources/Scripts/Txt/room27.txt) · [Index](#index-des-40-fonds)

**Image** — Remplacer la patte par un Tentacule vert selon la direction artistique demandée. Garder la grille horizontale soudée devant l’étagère. Le petit bocal doit se lire comme du verre vide. Le flacon du haut doit pouvoir disparaître.

**Interactions** — La prise du flacon le brise. Les éclats restent en haut, la flaque apparaît en 29. Les deux aliments passent par le script 98, les boissons par 99. Le bocal ne récupère pas la flaque. Voir la fiche détaillée.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [314](../Resources/Scripts/C/ObjectScripts.c#L6889) Shelves | — | — |
| [91](../Resources/Scripts/C/ObjectScripts.c#L6894) Door | ouvrir, fermer, rejoindre | — |
| [92](../Resources/Scripts/C/ObjectScripts.c#L6923) Door | ouvrir, fermer, déverrouiller, utiliser, verrouiller, rejoindre | — |
| [94](../Resources/Scripts/C/ObjectScripts.c#L6970) Bottle of Developer | prendre | — |
| [95](../Resources/Scripts/C/ObjectScripts.c#L6986) Tentacle Chow | prendre, donner | — |
| [96](../Resources/Scripts/C/ObjectScripts.c#L7002) Canned Goods | prendre, donner | — |
| [97](../Resources/Scripts/C/ObjectScripts.c#L7018) Fruit Drinks | prendre, donner | — |
| [98](../Resources/Scripts/C/ObjectScripts.c#L7034) Grate | ouvrir, tirer, prendre | — |
| [99](../Resources/Scripts/C/ObjectScripts.c#L7049) Glass Jar | prendre, utiliser, donner | — |

**Observer dans Txt**

- **Révélateur** · [object2_a](../Resources/Scripts/Txt/room27.txt#L44) — It's a bottle of film developer.
- **Nourriture pour tentacules** · [object3_a](../Resources/Scripts/Txt/room27.txt#L74) — I love the cute commercials for this.
- **Conserves** · [object4_a](../Resources/Scripts/Txt/room27.txt#L106) — God knows how old these are.
- **Boissons** · [object5_a](../Resources/Scripts/Txt/room27.txt#L138) — It comes in grape, orange, and lime flavors.
- **Bocal** · [object6_a](../Resources/Scripts/Txt/room27.txt#L173) — A jar is always useful.
- **Grille** · [hotspot4_a](../Resources/Scripts/Txt/room27.txt#L215) — It's welded into the floor.

<a id="piece-37"></a>
## 37 · Salle à manger

[Image](../game/assets/rooms/room_37.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L619) · [Variante Txt 26](../Resources/Scripts/Txt/room26.txt) · [Index](#index-des-40-fonds)

**Image** — Les deux plats sont trop appétissants. La dinde est en décomposition et le rôti a une semaine. Préserver la tache de sauce et les trois chandeliers. Face droite en bois à raccorder à la face grise en 36.

**Interactions** — Les restes se prennent et peuvent être donnés. L’examen évoque un vieux repas de Thanksgiving et le dégoût. La lumière est hors de portée. La tache provoque un refus de s’occuper de la nappe. Ne pas créer de puzzle de nettoyage.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [281](../Resources/Scripts/C/ObjectScripts.c#L7081) Chair | — | — |
| [282](../Resources/Scripts/C/ObjectScripts.c#L7086) Chair | — | — |
| [283](../Resources/Scripts/C/ObjectScripts.c#L7091) Candle | prendre | — |
| [284](../Resources/Scripts/C/ObjectScripts.c#L7102) Candle | prendre | — |
| [285](../Resources/Scripts/C/ObjectScripts.c#L7113) Candle | prendre | — |
| [286](../Resources/Scripts/C/ObjectScripts.c#L7123) Light | allumer, éteindre, utiliser | — |
| [441](../Resources/Scripts/C/ObjectScripts.c#L7134) Gravy Stain | prendre | — |
| [62](../Resources/Scripts/C/ObjectScripts.c#L7145) Door | ouvrir, fermer, rejoindre | — |
| [63](../Resources/Scripts/C/ObjectScripts.c#L7170) Old Rotting Turkey | prendre, donner | — |
| [64](../Resources/Scripts/C/ObjectScripts.c#L7186) Week old Roast | prendre, donner | — |
| [65](../Resources/Scripts/C/ObjectScripts.c#L7202) Door | ouvrir, fermer, rejoindre | — |

**Observer dans Txt**

- **Dinde** · [object2_a](../Resources/Scripts/Txt/room26.txt#L50) — I wouldn't be surprised... · ...if this was leftover from Thanksgiving dinner.
- **Rôti** · [object3_a](../Resources/Scripts/Txt/room26.txt#L83) — Ewww.

<a id="piece-38"></a>
## 38 · Couloir supérieur

[Image](../game/assets/rooms/room_38.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L629) · [Variante Txt 14](../Resources/Scripts/Txt/room14.txt) · [Index](#index-des-40-fonds)

**Image** — Six passages et trois plantes sèches sont présents. Le masque rouge est un repère visuel. Les plantes ont des identifiants distincts malgré leur ressemblance.

**Interactions** — Conserver les destinations de chaque porte, radio, Edna, Ed, sport et machine à écrire. Escalier vers 12. Les passages d’Ed et d’Edna relèvent des scripts de déplacement. Pas de preuve locale d’arrosage des plantes du couloir.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [184](../Resources/Scripts/C/ObjectScripts.c#L7232) Door: Radio Room | ouvrir, fermer, rejoindre | — |
| [185](../Resources/Scripts/C/ObjectScripts.c#L7257) Door: Nurse Edna | ouvrir, fermer, rejoindre | — |
| [186](../Resources/Scripts/C/ObjectScripts.c#L7293) Door: Weird Ed | ouvrir, fermer, rejoindre | — |
| [187](../Resources/Scripts/C/ObjectScripts.c#L7326) Door: Gym | ouvrir, fermer, rejoindre | — |
| [188](../Resources/Scripts/C/ObjectScripts.c#L7351) Door: Typewriter Room | ouvrir, fermer, rejoindre | — |
| [208](../Resources/Scripts/C/ObjectScripts.c#L7376) Stairs | rejoindre | — |
| [300](../Resources/Scripts/C/ObjectScripts.c#L7387) Plant | — | — |
| [303](../Resources/Scripts/C/ObjectScripts.c#L7392) Plant | — | — |
| [310](../Resources/Scripts/C/ObjectScripts.c#L7397) Plant | — | — |

Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-40"></a>
## 40 · Publicité télévisée

[Image](../game/assets/rooms/room_40.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L649) · [Variante Txt 44](../Resources/Scripts/Txt/room44.txt) · [Index](#index-des-40-fonds)

**Image** — Écran rapproché, aucun déplacement. Le bandeau vide est intentionnel mais l’adresse est un indice indispensable. Prévoir le nom de l’éditeur et 222 Skyscraper Way à l’écran en lecture localisée.

**Interactions** — La publicité est vue depuis la télévision en 17. Vérifier l’acquisition de l’adresse avant la frappe en 27. Ne pas rendre les livres, le cadre ou les touches du téléviseur cliquables sur la seule foi de l’image.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [249](../Resources/Scripts/C/ObjectScripts.c#L7432) &lt;No Name&gt; | — | — |

Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-41"></a>
## 41 · Bureau de l’éditeur

[Image](../game/assets/rooms/room_41.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L660) · [Variante Txt 37](../Resources/Scripts/Txt/room37.txt) · [Index](#index-des-40-fonds)

**Image** — Décor de réception du courrier. Les cadres et le disque sont des interprétations. Les documents, l’éditeur et ses gestes doivent suivre l’envoi.

**Interactions** — La réponse dépend du contenu envoyé, notamment manuscrit ou démo. Les actions sur le téléphone, la corbeille et le bureau ne sont pas attestées ici comme actions du joueur. Relier la réponse au courrier en 01.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [242](../Resources/Scripts/C/ObjectScripts.c#L7442) &lt;No Name&gt; | — | — |
| [274](../Resources/Scripts/C/ObjectScripts.c#L7447) &lt;No Name&gt; | — | — |

Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-42"></a>
## 42 · Plateau TV

[Image](../game/assets/rooms/room_42.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L681) · [Variante Txt 38](../Resources/Scripts/Txt/room38.txt) · [Index](#index-des-40-fonds)

**Image** — Séquence de télévision. Le rideau, la perche, les fauteuils et la flèche sont des repères. Ajouter le numéro de plateau en traduction si nécessaire. La tache rose seule ne prouve pas une interaction.

**Interactions** — Pas de bloc roomobj pour 42. Suivre la scène et ses invités dans les scripts. Ne pas recycler les actions de la plante ou de la substance violette d’une autre pièce.


Aucune réplique d’examen spécifique relevée dans les branches Txt analysées.

<a id="piece-44"></a>
## 44 · Clôture

[Image](../game/assets/rooms/room_44.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L701) · [Variante Txt 1](../Resources/Scripts/Txt/room1.txt) · [Index](#index-des-40-fonds)

**Image** — Le panneau est vierge pour permettre la traduction. Garder sa cible et l’avertissement menaçant. Ne pas confondre avec la sonnette qui énumère les occupants.

**Interactions** — Lire le panneau avertit les intrus de mutilations. Le passage mène au jardin 01. Le décor de lune et la route ne justifient pas d’autres commandes. Voir le registre extérieur.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [241](../Resources/Scripts/C/ObjectScripts.c#L7607) ( Exit to room 1 ) | rejoindre | — |
| [265](../Resources/Scripts/C/ObjectScripts.c#L7618) Sign | lire | WARNING!! Trespassers will be horribly mutilated. |

**Observer dans Txt**

- **Panneau** · [hotspot1_a](../Resources/Scripts/Txt/room1.txt#L100) — WARNING!!
- **Suite** · [hotspot1_a](../Resources/Scripts/Txt/room1.txt#L102) — Trespassers will be... · ...horribly mutilated.

<a id="piece-51"></a>
## 51 · Chambre du météore

[Image](../game/assets/rooms/room_51.png) · [Entrée C](../Resources/Scripts/C/RoomScripts.c#L796) · [Variante Txt 35](../Resources/Scripts/Txt/room35.txt) · [Index](#index-des-40-fonds)

**Image** — Le mécanisme est vide. Météore, levier, rayons et flaque violette doivent être séparés. Distinguer la porte du laboratoire et l’issue du garage.

**Interactions** — Le levier déclenche une séquence liée à Fred. Le météore ne peut pas être pris tant qu’il est retenu. La tenue intervient dans la séquence. Refus de toucher la substance violette. L’issue dépend de l’état du garage, 16 ou 52.

| Objet C | Verbes locaux | Lecture ou identification en C |
|---|---|---|
| [143](../Resources/Scripts/C/ObjectScripts.c#L7800) Switch | éteindre, pousser, tirer, utiliser | — |
| [144](../Resources/Scripts/C/ObjectScripts.c#L7816) Door | ouvrir, fermer, rejoindre | — |
| [251](../Resources/Scripts/C/ObjectScripts.c#L7844) Door | ouvrir, fermer, rejoindre | — |
| [252](../Resources/Scripts/C/ObjectScripts.c#L7869) Meteor | prendre, utiliser | — |
| [353](../Resources/Scripts/C/ObjectScripts.c#L7897) Purple Slime | identifier | I'm not going to touch that slime! |

**Observer dans Txt**

- **Interrupteur** · [object2_a](../Resources/Scripts/Txt/room35.txt#L156) — It's a large switch.
