# Spécification — Interactions du salon 03 et de la bibliothèque 05

| | |
|---|---|
| Source | Demande directe à Bob, 1er janvier 2027 · Spock, GPT-6.2 Sol |
| Statut | Périmètre approuvé le 1er janvier 2027 · implémentation et revue terminées · validation finale utilisateur en attente |
| Décision | Interactions locales 03 et 05, y compris retrait du tube et réparation du téléphone. Objets indisponibles pour les scénarios uniquement en mode test. |

## Contexte · audit avant travaux

Référence du dépôt · [objets C Retail](../../../Resources/Scripts/C/ObjectScripts.c#L656), [scripts globaux](../../../Resources/Scripts/C/Scripts.c#L507), [entrées et sorties](../../../Resources/Scripts/C/RoomScripts.c#L67). Numéros issus des fichiers `roomobj`. [Décors V2](../../../Resources/Pictures/V2_Room_Map.png) et [fonds 03](../../../game/assets/rooms/room_03.png) et [05](../../../game/assets/rooms/room_05.png) examinés. La variante Txt utilise d’autres numéros et répliques.

| Parcours | Origine | Remake et conséquence |
|---|---|---|
| Circulation | Portes 38, 93 et 102 | Hall 10 ↔ salon 03 ↔ bibliothèque 05 conservé. Un clic ouvre et traverse. |
| 05 · Éclairage | [Obscurité initiale](../../../Resources/Scripts/C/Scripts.c#L87), lampes 315 et 316 | Deux lampes dessinées, pièce éclairée d’emblée. Recherche dans le noir supprimée. |
| 05 · Téléphone | [103](../../../Resources/Scripts/C/ObjectScripts.c#L1197) · Bernard ou Jeff avec outils 119, puis numéro à quatre chiffres, [appel à Edna](../../../Resources/Scripts/C/Scripts.c#L763) et coupure si éloignement | Téléphone visible, sans cible. Diversion d’Edna inaccessible. |
| 05 · Panneau | [236 et 156](../../../Resources/Scripts/C/ObjectScripts.c#L1243) · ouvrir, fermer, pousser ou tirer, prendre la cassette | Pousser pour ouvrir, tirer pour fermer. Cassette vierge récupérable. Escalier toujours condamné, pictogramme sans lecture ni refus de réparation (318 et 440). Plante et fauteuil décoratifs. |
| 03 · Radio | [39 et 40](../../../Resources/Scripts/C/ObjectScripts.c#L732) · marche, arrêt, parasites, ouverture, retrait du tube par Bernard pour la pièce 21 | Radio visible, aucune commande. Tube inaccessible. Canapé 273 examinable, tentatives de déplacement et refus absents. |
| 03 · Lecteur | [207 et 47](../../../Resources/Scripts/C/ObjectScripts.c#L657) · insertion directe, alimentation requise, arrêt avant retrait, [script 104](../../../Resources/Scripts/C/Scripts.c#L4472) | Tiroir obligatoire, arrêt avant retrait conservé. Alimentation ignorée. État limité à 0, 25, 44. Enregistrements 50 et 52 absents. |
| 03 · Clé | [Clé 445](../../../Resources/Scripts/C/ObjectScripts.c#L859) trop haute. [Enregistrement en 17](../../../Resources/Scripts/C/ObjectScripts.c#L3618) puis piste 25, vitres à 4 et 5 s, lustre et clé à 6 s, réplique de proximité à 7 s | Examiner le lustre signale la clé. Casse au même rythme, clé 43 récupérable. Réplique conditionnelle absente. **Obtention normale de la clé bloquée** depuis la cassette vierge, car 17 reste un [aperçu](../../solution-test.md#6-salon-03-bibliothèque-05-cachot-04-et-sous-sol-08). Piste 25 via coffre de test. |

Sources remake · [Cibles 03](../../../game/scripts/Rooms/LoungeLayer.cs#L24) et [05](../../../game/scripts/Rooms/LibraryLayer.cs#L32) · [commandes et sons](../../../game/scripts/Opening.Rooms.cs#L24) · [cassette et minuterie](../../../game/scripts/Core/Rooms/LoungeState.cs#L126). Rendu des calques, écoute et collisions à confirmer en jeu.

## 1. Fonctionnement retenu et critères de réussite

Cases ouvertes des sections 1 et 2 · résultats à confirmer en jeu par l’utilisateur. Les tâches réalisées figurent dans [l’organisation locale](#organisation-locale).

### Salon 03

- [ ] Radio 39 · ouvrir coupe le son et montre l’emplacement du tube. Fermer le masque. Allumer ferme le poste et lance les parasites si le tube est en place. Utiliser émet un bref signal si allumée, sinon refus. Éteindre coupe le son. Quitter 03 coupe le son local, revenir rétablit les parasites si nécessaire. [Entrée et sortie](../../../Resources/Scripts/C/RoomScripts.c#L67)
- [ ] Tube 40 · radio ouverte, seul Bernard peut le prendre. Les autres reçoivent un refus. Poste vide → échec à l’allumage. Remettre le tube depuis le sac actif → tube unique en place, radio réutilisable. Mauvais objet → aucun transfert. [Règles](../../../Resources/Scripts/C/ObjectScripts.c#L747)
- [ ] Canapé · pousser ou tirer → refus, position fixe. Clé suspendue · tirer ou prendre → hors de portée. Après la chute, seule la clé au sol se ramasse. Fenêtres brisées et débris du lustre examinables. [Objets 41 à 46](../../../Resources/Scripts/C/ObjectScripts.c#L819)
- [ ] Lecteur vide → tentative d’allumage refusée. Vierge → silence et information. Arrêter avant retrait. À 7 s de la piste 25, une réplique FR/EN si au moins un jeune se trouve sous le lustre, même inactif. Une seule réplique, priorité à l’ordre des personnages de l’original, zone adaptée à la projection du lustre sur le sol. Arrêt avant 7 s → aucune réplique tardive. [Script 15](../../../Resources/Scripts/C/Scripts.c#L533)

### Bibliothèque 05

- [ ] Ajustement demandé par l’utilisateur le 1er janvier 2027 · bibliothèque seule. Première entrée par 03 ou F6 dans le noir profond. La sortie reste repérable. Torche de cuisine allumée dans la pièce → halo centré sur le pointeur pour chercher les interrupteurs. Garder le halo même avec une lampe fixe, jusqu’au départ du porteur, à l’arrêt ou à l’épuisement des piles. Réutiliser [KitchenState](../../../game/scripts/Core/Rooms/KitchenState.cs#L291).
- [ ] Allumer la lampe de gauche puis celle de droite → chaque côté s’éclaire localement, les deux lumières se cumulent. Éteindre dans les deux ordres → seul le côté concerné s’assombrit. Sans lampe ni torche → retour au noir, interface lisible. [Script 50](../../../Resources/Scripts/C/Scripts.c#L2007)
- [ ] Revue · zone sombre → aucun libellé, aucune commande liée à l’objet, clic gauche sans effet sur l’objet. Seule la porte de sortie reste accessible. Viser l’interrupteur avec la lampe torche, allumer à gauche puis couper la torche → téléphone et lampe de droite encore cachés. Épuisement des piles pendant un menu sur objet masqué → menu fermé. Lecture de l’avis 440 soumise à la lumière qui l’atteint à l’arrivée.
- [ ] Visite d’Ed et Edna dans les autres pièces · en 05, les trois jeunes restent sous le calque sombre, paroles, survol et menus au-dessus. Repasser en 03 → aucun assombrissement du salon.
- [ ] Téléphone sans objet sélectionné → Prendre, Réparer et Examiner. Avec un objet → Utiliser remplace Réparer. [Scripts du téléphone](../../../Resources/Scripts/C/ObjectScripts.c#L1197)
- [ ] Dans le salon, laisser Dave sous le lustre et changer de jeune à 6,5 s. À 7 s, réplique unique visible même si le salon est hors écran. Sons de casse réservés au salon. Aucun jeune à portée → silence.
- [ ] Particularité de la source · extinction de la lampe 316 seule en dernier écrit le bit de la pièce 04. Appliquer le résultat attendu à 05, sans modifier la lumière du cachot. [Objet 316](../../../Resources/Scripts/C/ObjectScripts.c#L1332)
- [ ] Téléphone 103 · prendre le combiné → panne signalée. Réparer sans outils → besoin d’outils pour Bernard et Jeff. Dave ou autre profil non compétent → refus même équipé. [Outils 119](../../../Resources/Scripts/C/ObjectScripts.c#L3375) dans le sac actif + Bernard ou Jeff → réparation persistante, outils conservés. Une fois réparé, décrocher donne la tonalité, se déplacer raccroche. Répéter la réparation laisse l’état intact. [Script 28](../../../Resources/Scripts/C/Scripts.c#L840)
- [ ] Lire l’avis avec lumière → escalier hors service. Dans le noir → échec de lecture. Rejoindre l’escalier → refus de passage. Réparer escalier ou avis → échec, refus spécifique avec les outils sur l’avis. Fauteuil et plante Chuck identifiables. [318 à 440](../../../Resources/Scripts/C/ObjectScripts.c#L1341)
- [ ] Retour utilisateur · [avis 440](../../../Resources/Scripts/C/ObjectScripts.c#L1366) sur l’escalier → Lire et Réparer, comme les deux scripts dédiés. Supprimer l’examen qui livrait la même information. Icône de clé plate sur chaque secteur Réparer, notamment téléphone et escalier. Distinguer le [panneau mobile 236](../../../Resources/Scripts/C/ObjectScripts.c#L1271) qui masque la cassette.

### Parcours normal et scénarios de test

- [ ] Partie normale · 05 → pousser le panneau, prendre la cassette vierge unique, tirer pour refermer. 03 → ouvrir le tiroir, insérer, allumer, éteindre et reprendre. Vitres et lustre intacts. Tiroir et verbes contextuels conservés, adaptations déjà couvertes par [OpeningFixture](../../../tests/OpeningFixture.cs#L157) et [Hall](../../../tests/Hall.gd#L265).
- [ ] Debug · Options → Mode test → clic droit au sol → Coffre. Ajouter les outils et une cassette de test 44 en plus des choix vierge et nuptiale 25 existants. Un seul exemplaire par objet, attribué au jeune actif. Remplacer la cassette précédente, y compris celle insérée, arrêter la lecture et synchroniser le panneau. Le tube s’obtient sur la radio. [Coffre actuel](../../../game/scripts/Opening.TestMode.cs#L95)
- [ ] Coffre désactivé par défaut. Exiger `#if DEBUG`, `OS.IsDebugBuild()` et mode test actif pour l’attribution. Aucun raccourci de progression en jeu normal ni accès au coffre en export de production. Prévoir des fixtures indépendantes du coffre.
- [ ] Piste 44 → son seul. Piste 25 → bris audibles et visibles à 4, 5 et 6 s, clé unique à 6 s. Arrêter à 3,9 s → aucun dégât. Arrêter à 4,5 s → première vitre seule. Rejouer → conserver les effets déjà acquis, sans second bruit de casse pour un objet déjà brisé. [Sons existants](../../../game/assets/audio/README.md#L13)

## 2. Contrat et régressions à éviter

- [ ] Règles partagées entre les trois jeunes, compétences par identifiant de personnage, sacs individuels. Approche puis effet au contact, annulation avant le geste sans mutation, double clic sans doublon. Cibles distinctes du poste, du tube et du tiroir. Portes 10 ↔ 03 ↔ 05 et sortie possible dans le noir.
- [ ] Sauvegarde et reprise · conserver radio, tube installé ou détenu, éclairage, téléphone, cassette, minuterie et clé. Ancienne sauvegarde → radio éteinte fermée avec tube, deux lampes éteintes, téléphone cassé. Éviter la duplication du tube ou des outils lors de la restauration et la répétition de la réplique après 7 s.
- [ ] Libellés, inventaire et répliques d’état FR/EN dans `game/localization/{fr,en}.csv`. Contrôler que ni les calques sombres ni les cibles du panneau, du tiroir et du téléphone ne masquent les commandes. Écouter les effets dans la pièce et vérifier la reprise de l’ambiance à la sortie.

## 3. Dépendances futures et limites

- **17 · enregistrement** — acquisition et enregistrement de l’appel hors lot. La cassette trouvée demeure vierge. Le coffre permet le scénario de la clé. Pistes musicales externes 50/52 hors lot.
- **21 · radio** — le tube peut être retiré et remis en 03. Installation et résolution en 21 reportées. [Récepteur](../../../Resources/Scripts/C/ObjectScripts.c#L4999)
- **Edna** — réparation et tonalité locales incluses. Clavier, numéro, sonnerie distante, réponse et diversion reportés. [Scripts 24 à 29](../../../Resources/Scripts/C/Scripts.c#L763)
- **16 et 08** — source normale des outils au garage reportée. Secteur supposé alimenté, car le [boîtier 08](../../../game/scripts/Opening.Rooms.cs#L58) est seulement examinable. Le disjoncteur 124 et ses effets globaux relèvent d’un autre lot. Préserver `Resources/`.

## Organisation locale

- [x] Spock · audit des sources et des deux fonds, arbitrages consignés dans cette fiche.
- [x] 1. R2D2 · [règles et refus par personnage](../../../tests/OpeningFixture.cs#L157), [roue et éclairage](../../../tests/Hall.gd#L57), [comptage et identifiants du coffre](../../../tests/DebugRooms.gd#L131) préparés.
- [x] 2. R2D2 · règles et instantanés dans [LoungeState](../../../game/scripts/Core/Rooms/LoungeState.cs). Lampes fixes, torche, propriété du tube et état de la radio distincts. Scénarios préparés pour les bornes temporelles.
- [x] 3. R2D2 et Indy · intégration dans `Opening*.cs` et les calques des pièces, traductions et ressources. Contrôles F5/F6 préparés.
- [x] 4. James puis Doc · revue des régressions, mise à jour de `docs/solution-test.md`, `docs/interactions.md`, `docs/decors-v2.md` et de la provenance des effets.
- [x] Compilation · Debug avec les fixtures et Release, zéro erreur, zéro avertissement selon le compte rendu de Sol.

### Contrôles utilisateur à exécuter après intégration

PowerShell dédié à la racine. .NET 10, Godot .NET 4.8. Fermer le jeu et importer les ressources du projet dans l’éditeur avant les contrôles. Utiliser une nouvelle partie avec Dave, Bernard et Jeff pour comparer leurs aptitudes. F6 direct utilise Dave, Razor et Bernard.

```powershell
dotnet build game "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/Dialogue.targets"
$godotRooms = './Godot/Godot_v4.8-stable_mono_win64_console.exe'
$env:APPDATA = Join-Path $env:TEMP ("hall-test-" + [guid]::NewGuid())
New-Item -ItemType Directory $env:APPDATA | Out-Null
& $godotRooms --headless --path game --fixed-fps 30 --script ../tests/Hall.gd -- --library
& $godotRooms --headless --path game --script ../tests/Hall.gd -- --panel
& $godotRooms --headless --path game --script ../tests/Hall.gd -- --lounge
& $godotRooms --headless --path game --script ../tests/Opening.gd -- --prison
& $godotRooms --headless --path game --script ../tests/Opening.gd -- --prison --en
& $godotRooms --headless --path game --script ../tests/DebugRooms.gd
```

- [ ] Utilisateur · panneau et cassette uniques, aller-retour hall, salon et bibliothèque, [scénario clé et cachot](../../../tests/Opening.md#L85) en FR/EN, attribution par le coffre. Contrôles non exécutés à la rédaction.
- [ ] Utilisateur · F5 puis F6 sur `room_03.tscn` et `room_05.tscn`. Contrôler visuellement les gestes, l’éclairage, les sons et les refus ci-dessus. Sauvegarder, changer de jeune, recharger et contrôler les acquis. En export de production, vérifier l’absence du mode test.

### Journal de reprise · 1er janvier 2027

- James · revue statique des interactions, de l’ordre des calques et de la réaction sous le lustre. Doc · [parcours](../../solution-test.md), [interactions](../../interactions.md#salon-cachot-et-sous-sol), [calques](../../decors-v2.md#calques-du-salon-et-de-la-bibliothèque) et [bruitages](../../../game/assets/audio/README.md#bruitages-du-salon-et-de-la-bibliothèque) mis à jour.

- Sol GPT-6.2 · état de torche transmis indépendamment des lampes, connexion du calque 05 et de l’icône d’Indy GPT-6.3 Astra. Scénario `Hall.gd -- --library` préparé. Attendu `OK library notice, repair and four lamp states`.
- Sol GPT-6.2 · suite à la revue, cibles et lecture soumises au halo local, téléphone sans doublon à vide, filtre 05 au-dessus des cinq bandes de profondeur, réaction du salon à 7 s même après changement de pièce. Scénarios `--library`, `--panel`, `DebugRooms.gd` et `--prison` adaptés. Contrôles en jeu à exécuter par l’utilisateur.
- Compilations Debug .NET 10 avec `tests/Dialogue.targets` et Release réussies. Zéro erreur et avertissement. Relancer l’import Godot pour les SVG avant F6.
- Résultats utilisateur en attente · menus FR/EN, lisibilité, quatre combinaisons d’éclairage, halo mobile, épuisement des piles, sons et reprise des sauvegardes.
