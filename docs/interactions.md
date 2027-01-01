# Registre des interactions

[Solution de test du parcours jouable](solution-test.md) ·
[Audit des 40 décors](decors-interactions.md) · Objets, verbes, réponses à « Observer », indices et écarts graphiques par pièce. Voir notamment [l’atelier et le décapant](decors-interactions.md#piece-14) et [la réserve et le révélateur](decors-interactions.md#piece-36).

## Index par scène

| Scène à préparer | Actions, passages et raccords à vérifier |
|---|---|
| Clôture (44) | [Panneau et trajet aller-retour](#exterieurs), inventaire, cohérence du jardin derrière les barreaux, [livraison](#ext-01) |
| Jardin (1) | [Retour, tapis, clé, porte, boîte, fanion, buissons, sonnette et observations](#exterieurs), [livraison](#ext-01), [colis et timbres](#ext-02), [courrier](#ext-03), [Ed](#ext-04), [grille](#ext-05) |
| Entrée du manoir (10) | [Porte et serrure partagées](#exterieurs), [HAL-01 à 04](#hall), [passage depuis le seuil](../Resources/Scripts/C/ObjectScripts.c#L455) et [retour](../Resources/Scripts/C/ObjectScripts.c#L2428) |
| Bibliothèque (05) | [Torche, lampes, avis, téléphone et panneau mobile](#salon-cachot-et-sous-sol) |
| Salon (03) | [Radio, cassette, effets temporisés et clé rouillée](#salon-cachot-et-sous-sol), accès depuis le hall |
| Cachot (04) et sous-sol (08) | [Capture, libération, porte partagée et sortie vers le hall](#salon-cachot-et-sous-sol) |
| Cuisine (07) | [Cuisine jouable](#cuisine), porte du hall, inventaires individuels, [audit et scripts C](decors-interactions.md#piece-07) |
| Escalier (12) → couloir (38) | [Premier passage et départ de l’horloge](#ext-01) |
| Chambre d’Ed (26) et trajet vers le jardin | [Présence d’Ed et pièce active](#ext-01), [propriétaire du colis](#ext-02), [réaction et déplacement](#ext-04) |
| Scènes de préparation et de réception du courrier | [Timbres](#ext-02), [enveloppe et destinataire](#ext-03) |
| Sous le manoir (29), lieux d’acquisition des outils | [Deux faces de la grille](#ext-05) |

## Délais à reprendre

Repères des scripts locaux, durées du jeu à confirmer. [EXT-01](#ext-01) démarre au premier passage de l’escalier. [Horloge du jardin](../game/scripts/Core/Rooms/YardMailbox.cs#L110) en état préparé, premier contrôle après 5 min 5 s, puis nouvel essai toutes les 5 s en cas de blocage. [EXT-04](#ext-04) contrôle Ed 8 s après la livraison, puis toutes les 8 s si nécessaire. Conserver l’échéance lors des changements de jeune et de pièce. Vérifier la reprise après interruption de chaque attente.

## Exterieurs

[Spec et critères A–E](specs/archives/2026-12-24-interactions-cloture-jardin.md) · [Parcours FR/EN](../tests/Opening.md) · [Contacts et captures des sept jeunes](../tests/YardAnimation.md) · [Entrées du jeu](../game/scripts/Opening.cs#L603).

Accord du 24/12/2026. Implémentation extérieure du 29/12, contrôles A–E à exécuter par l’utilisateur. Le jeune actif agit. Un changement avant le contact annule le geste. Après le contact, l’effet persiste. Ignorer double clic et rappel tardif. Un geste indisponible entraîne un refus `yard.unavailable` sans modifier la scène ni les sacs. Clés FR/EN sous `opening.`.

| ID · lieu | Déclencheur et condition | Effet et clés | Critères à vérifier |
|---|---|---|---|
| EXT-06 · Clôture | Lire le panneau à distance | Se tourner sur place, parler puis reprendre le repos. Conserver le sens à l’aplomb. `sign`, `read`, `sign.warning` | A |
| EXT-07 · Clôture → jardin | Cliquer au bord gauche sous le panneau | Marche puis arrivée du seul jeune en (1590,866). `exit` | B |
| EXT-08 · Jardin → clôture | Cliquer sur la [sortie à droite](../Resources/Scripts/C/ObjectScripts.c#L314) | Retour près du passage. `yard.back` | B |
| EXT-09 · Deux lieux | Inventaire puis Échap ou clic extérieur | Sac personnel puis repos. `inventory`, `inventory.title` | C |
| EXT-10 · Jardin | Retourner le tapis à plat (clic gauche ou roue) | Coin replié, clé révélée. `yard.turn` ; clic gauche ou roue sur la clé pour la prendre. | B–C |
| EXT-11 · Jardin | Prendre la clé visible | Du sol au seul sac actif. `yard.take`, `yard.key` | B–C |
| EXT-12 · Jardin | Ouvrir la porte verrouillée sans clé | Refus, serrure et sacs intacts. `yard.locked` | B |
| EXT-13 · Jardin | [Déverrouiller avec sa clé](../Resources/Scripts/C/ObjectScripts.c#L428) | Porte ouverte pour tous, clé conservée, arrêt au seuil. `yard.unlock` | B |
| EXT-14 · Jardin | Fermer la porte ouverte | Battant fermé, serrure déverrouillée. `yard.close` | D |
| EXT-15 · Jardin | Ouvrir la porte déverrouillée | Tout jeune retrouve le seuil. `yard.open` | D |
| EXT-16 · Jardin | Examiner la porte ouverte | Réplique puis marche libre. `yard.threshold`. Passage intérieur à raccorder | B |
| EXT-17 · Jardin | Ouvrir la boîte | Contenu accessible. `yard.empty`, `yard.keyInside`, `yard.letterInside` ou `yard.keyAndLetter` | D |
| EXT-18 · Jardin | Fermer la boîte | Contenu masqué et inaccessible. `yard.close` | D |
| EXT-19 · Jardin | Déposer sa clé dans la boîte ouverte | Transfert unique, serrure intacte. `yard.depositKey` | D |
| EXT-20 · Jardin | Prendre la clé dans la boîte ouverte | Transfert unique au sac actif. `yard.take` | D |
| EXT-21 · Jardin | Lever le fanion bas | Fanion haut pour tous, rabat indépendant. `yard.raise` | D |
| EXT-22 · Jardin | Baisser le fanion haut | Fanion bas pour tous. `yard.lower` | D |
| EXT-23 · Jardin | Écarter le buisson gauche ou droit | Soubassement visible puis feuilles au repos. `yard.rustle` | E |
| EXT-24 · Jardin | Tapoter la grille | Deux coups puis repos, passage intact. `yard.echo` | E |
| EXT-25 · Jardin | Sonner hors animation | Bouton relâché après pression, lumière vacillante une fois, voir [EXT-04](#ext-04). `yard.ring` | E |
| EXT-26 · Jardin | Examiner chaque cible visible, dont fenêtres, tour, lune, luminaires, mur, marches et clôture | Regard et commentaire propre à la cible. `yard.<cible>.look` pour ces sept détails | E |

Le [transfert de la clé](../game/scripts/Core/Rooms/YardEntrance.cs) peut précéder le déverrouillage. Contrôler le refus avec un sac vide, puis le parcours à trois du critère D.

```mermaid
flowchart LR
    A[Retourner le paillasson] --> B[Prendre la clé]
    B --> C[Déposer la clé dans la boîte ouverte]
    C --> D[Un autre jeune reprend la clé]
    B --> E[Déverrouiller la porte]
    D --> E
    F[Essayer sans clé] -->|Refus| B
    F -->|Clé déposée| D
    E --> G[Un troisième jeune ferme puis rouvre]
```

## Hall

[Spec du 29/12/2026](specs/archives/2026-12-29-hall.md) · [Objets et sources](decors-interactions.md#piece-10) · [Test Godot](../tests/Hall.gd). Contrôle manuel du parcours réel ouvert.

| ID | Action et résultat |
|---|---|
| HAL-01 | Après EXT-13 ou EXT-15, entrer par la porte ouverte. Sortir par la double porte à gauche. Seul le personnage actif change de pièce. La porte, la clé, les sacs et les positions persistent. Quitter la vue du jardin traite aussi EXT-03. |
| HAL-02 | Lire l’heure locale, examiner les deux plantes, les vases, la tache, les portes, les marches et les deux statues. |
| HAL-03 | Pousser ou tirer la statue gauche maintient la porte sans poignée ouverte. Changer de jeune conserve la pose. Relâcher ou marcher la ferme. Passage vers 08 à raccorder. |
| HAL-04 | La porte de la cuisine ouvre, ferme et mène à la scène 07; le seul jeune actif traverse. Salon et escalier restent limités au hall. La première action Monter sur l’escalier programme EXT-01 en attendant l’accès au palier. |
| HAL-05 | Pendant EXT-04, [Ed détecte un jeune dans le hall](../Resources/Scripts/C/Scripts.c#L3431). Priorité au jeune actif dans le hall, sinon au premier présent dans l’ordre du groupe. [Hors écran](../Resources/Scripts/C/Scripts.c#L3340), la caméra revient au hall et la capture est automatique. Un jeune contrôlé sur place peut fuir. Le trajet vers la porte est interrompu, la capture libère la gargouille si nécessaire. |

```mermaid
flowchart LR
    C[Clôture 44] <--> J[Jardin 01]
    J <-->|Porte ouverte| H[Hall 10]
    J -->|Sonnette avant le colis| E[Ed descend]
    E -->|Hall vide| J
    E -->|Jeune dans le hall| P[Poursuite]
    P -->|Capture| D[Cachot 04]
    P -->|Fuite par la porte ouverte| J
    H -->|Pousser ou tirer| M[Statue maintenue]
    M -->|Changer de jeune| M
    M -->|Relâcher ou marcher| H
    M -.->|Passage différé| S[Sous-sol 08]
```

Compiler puis lancer depuis la racine dans un PowerShell dédié. Ajouter `-- --en` pour l’anglais ou `-- --friend=wendy` pour tester un autre équipier. Pour HAL-05, ajouter `-- --intercept` (capture hors écran), `-- --intercept --follow` (seconde sonnerie) ou `-- --intercept --flee` (fuite). Chaque exécution écrit une sauvegarde dans un dossier de test.

```powershell
$env:APPDATA = Join-Path $env:TEMP ("hall-test-" + [guid]::NewGuid())
New-Item -ItemType Directory $env:APPDATA | Out-Null
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --fixed-fps 30 --quit-after 14000 --script ../tests/Hall.gd
```

## Cuisine

[Spec approuvée le 29/12/2026](specs/archives/2026-12-29-cuisine-07.md) · [Objets et scripts sources](decors-interactions.md#piece-07) · [Test Godot](../tests/Kitchen.gd).

Un clic gauche sur la porte entre le hall et la cuisine fait avancer le jeune actif, ouvre la porte si nécessaire et le fait traverser. La roue permet aussi d’ouvrir sans traverser. La porte reste ouverte des deux côtés jusqu’à sa fermeture explicite.

Le [calque de cuisine](../game/scripts/Rooms/KitchenLayer.cs) anime les battants à partir du décor 07. Le fond 1536 × 1024 montre les deux portes ouvertes. Le calque anime chaque battant depuis ses gonds et dessine séparément tous les objets ramassables, y compris la lampe et la tronçonneuse. Entre le seuil et le point d’arrivée, le personnage marche de profil à hauteur constante. Les coordonnées dépendent de ce cadrage. Les [dix icônes SVG](../game/assets/ui/kitchen.svg) sont dessinées à la main en deux rangées de cinq cases de 128 px. Les objets partagent ces dessins entre la scène et le sac.

Dans le sac, cliquer sur la lampe ou la tronçonneuse ouvre ses actions. Pour la lampe, le micro-ondes et le robinet, **Utiliser** ouvre le sac du personnage actif. Choisir un objet lance la combinaison. Par exemple, choisir la lampe puis **Utiliser** et les piles. Échap ou un clic hors du sac annule. On peut toujours sélectionner l’objet avant la cible. Le four et la tronçonneuse conservent leurs répliques directes. Le réfrigérateur propose **Ouvrir** ou **Fermer** selon son état et **Examiner**. Le robinet utilise aussi **Ouvrir** et **Fermer**.

Le four reste fermé et éteint comme dans le script C de l’objet 279. **Ouvrir** et **Allumer** déclenchent une réplique de refus. La roue ne propose ni **Fermer** ni **Éteindre**. Dans le réfrigérateur, les débris se ramassent et la trace rouge reste sur les étagères et le bac.

Le micro-ondes distingue **Utiliser** avec un objet, **Allumer** et **Éteindre** conformément aux scripts C. Le bocal de la réserve 36 se remplit au robinet ouvert. Le micro-ondes doit être ouvert pour placer l’enveloppe (code 2) et le bocal d’eau (code 4); une fois la porte fermée, **Allumer** lance un cycle de 4 s pour la combinaison 6. L’enveloppe ressort collante et le bocal d’eau est trop chaud pendant 60 s. Inventaires personnels et états de la cuisine sont sauvegardés. La porte de la salle à manger s’ouvre et se ferme, sans passage vers 37. Le [parcours de test](solution-test.md#micro-ondes-et-objets-à-rapporter) distingue les objets à rapporter des pièces 09, 26 et 36. Les [icônes complémentaires](../game/assets/ui/kitchen_extras.svg) représentent le hamster, ses restes et la pièce de 25 cents.

Le sac permet de donner la lampe, le hamster et les objets du frigo à un autre jeune présent. Les piles durent 60 secondes d’éclairage cumulé. Ouvrir l’enveloppe dans le sac donne une seule pièce de 25 cents. À froid, l’enveloppe se déchire et reste inutilisable, même après rechargement.

Les [rencontres](../game/scripts/Opening.Encounters.cs) démarrent à la première entrée dans le manoir. Edna attend 300 s. La pièce entière étant visible, la position du jeune (x ≥ 580) remplace le défilement de caméra du script 148. Au contact à moins de 65 pixels, le jeune rejoint le cachot. Les poursuites laissent le déplacement et la sortie disponibles, avec le changement de jeune et la sauvegarde suspendus jusqu’à leur résolution. Le joueur peut reprendre ses amis après la capture. Le passage 04–08 s’ouvre avec la clé rouillée; le laboratoire 31 reste hors périmètre.

Le don du colis à Ed au jardin crée l’alliance du script 87. La récupération autonome du colis ne suffit pas. Le choix **Donner** apparaît sur Ed pendant son attente si le jeune actif porte le colis.

Le premier jeune qui ouvre le frigo programme la [visite d’Ed](solution-test.md#visite-ded-et-fromage). Ajouter `-- --extras` à la commande de test ci-dessous pour la variante avec fromage et piles, ou `-- --cold` pour l’ouverture à froid. Le scénario par défaut teste le chauffage. Les tests de l’enveloppe préparent une sauvegarde avec le bocal et l’enveloppe dans le sac de Dave. Utiliser un dossier de test neuf pour chaque lancement.

```mermaid
flowchart LR
    H[Hall 10] <-->|Clic gauche, ouverture puis passage| K[Cuisine 07]
    H -->|Première entrée| N[Edna au frigo pendant 300 s]
    N -->|Le jeune avance| P[Poursuite]
    P -->|Fuite| H
    P -->|Contact| C[Cachot 04]
    K -->|Un jeune ouvre le frigo| A[Attente de 63 s]
    A -->|Jeune présent sans alliance| P
    A -->|Cuisine vide ou allié salué| E[Ed prend le fromage ou remarque son absence]
    E -->|Ferme les deux portes| R[Retour au jeune actif]
    K -->|Porte vers 37 ouverte| D[Salle à manger 37, passage différé]
```

Variantes de rencontre à ajouter après `--` dans la commande ci-dessous. `--encounters` teste la capture par Edna et la reprise au cachot, `--escape` la fuite puis la capture par Ed, `--evade` la durée d’attente d’Edna puis la fuite devant Ed et `--ally` la livraison, le don, le chargement et le salut.

Lancer depuis la racine dans un PowerShell dédié. Le test écrit ses sauvegardes dans un dossier isolé. Ajouter `-- --en` pour les textes anglais.

```powershell
$env:APPDATA = Join-Path $env:TEMP ("kitchen-test-" + [guid]::NewGuid())
New-Item -ItemType Directory $env:APPDATA | Out-Null
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --fixed-fps 30 --quit-after 34000 --script ../tests/Kitchen.gd
```

## Salon, cachot et sous-sol

[Spec approuvée le 30/12/2026](specs/archives/2026-12-30-cachot-liberation.md) · [Scénarios et commandes FR/EN](../tests/Opening.md#salon-cachot-et-sous-sol-03-04-08) · [Audit des décors et scripts C](decors-interactions.md#piece-03).

Les pièces 03, 04, 05 et 08 sont reliées dans `Opening` et peuvent aussi être lancées directement par F6. L’état des sacs, de la cassette et des portes est conservé pendant les changements de pièce et les sauvegardes. La salle de laboratoire 31 reste inaccessible.

| Interaction | Parcours et résultat attendu | État des vérifications |
|---|---|---|
| BIB-01 · Éclairage | La sortie reste accessible dans le noir. La torche allumée d’un jeune présent suit le pointeur. Chaque lampadaire éclaire son côté. Une cible sombre perd son libellé et ses actions. | [Hall.gd](../tests/Hall.gd) avec `--library`, rendu des quatre états à confirmer. |
| BIB-02 · Avis et escalier | [Avis 440](../Resources/Scripts/C/ObjectScripts.c#L1366) → Lire et Réparer. La lecture exige de la lumière à l’arrivée. Toute réparation échoue. L’escalier refuse le passage. | Vérifier les deux icônes et les refus en FR/EN. |
| BIB-03 · Téléphone | Prendre signale la panne. Bernard ou Jeff avec la trousse du coffre répare et conserve les outils. Prendre donne ensuite la tonalité, marcher raccroche. | Contrôler les refus, la reprise après sauvegarde et le son. Appel à Edna reporté. |
| BIB-04 · Panneau mobile | Éclairer le panneau sous les livres. Pousser l’ouvre, Tirer le ferme. Prendre la cassette unique. | [Hall.gd](../tests/Hall.gd) avec `--panel` à exécuter. |
| SAL-01 · Cassette 05 → 03 | Cassette vierge et silencieuse. En mode test, la piste 44 joue sans dégâts. La cassette nuptiale déclenche les bris à 4, 5 et 6 s, puis une réaction à 7 s si un jeune reste sous le lustre. Éteindre annule les effets en attente. | Minuterie et changement de jeune à vérifier avec `--prison`. |
| SAL-03 · Radio | Allumer puis Utiliser donne un bip. Ouvrir coupe le son. Seul Bernard peut retirer le tube. Le réinstaller dans le poste ouvert rétablit le fonctionnement. | Refus, reprise des parasites et propriété unique du tube à confirmer. |
| SAL-02 · Clé rouillée | La clé du lustre devient accessible après la séquence de la piste 25 et va une fois dans le sac du jeune actif. Elle n’est pas donnée par la piste 44. | Test préparé; acquisition en parcours réel à confirmer. |
| CCH-01 · Captures | Ed et Edna peuvent envoyer plusieurs jeunes au cachot. Chaque captif garde sa position d’arrivée; sélection et marche sont disponibles, sans déplacer les autres. | Tests de règles et sauvegarde préparés; parcours réel à confirmer. |
| CCH-02 · Porte 126 ↔ 122 | La clé rouillée déverrouille le passage 04–08 sans être consommée. La brique 446 ouvre les deux côtés pendant trois secondes. Le trajet depuis la brique est trop long : placer un autre jeune au seuil avant de pousser. | [Test Godot](../tests/DebugRooms.gd) : sortie en solo bloquée, équipier passé de 04 à 08. |
| CCH-03 · Blindage | Deux cadenas restent indépendants. La porte intérieure demande une combinaison; pas d’entrée dans 31. | Contrôles préparés; retour visuel et en jeu à confirmer. |
| SS-01 · Escalier 08–10 | Depuis le sous-sol, [monter librement](../Resources/Scripts/C/ObjectScripts.c#L1998) et déboucher devant la porte 36 du hall. Elle se referme sauf si un jeune tient la gargouille. Dans l’autre sens, [la porte doit être ouverte](../Resources/Scripts/C/ObjectScripts.c#L2498). | [Sortie sans gargouille](../tests/DebugRooms.gd) et [aller-retour avec gargouille](../tests/Hall.gd). |
| SAVE-01 · Sauvegarde | Reprendre après acquisition, capture et transition 04↔08 sans perdre ni dupliquer les objets ou états. | Scénarios préparés; sauvegarde/chargement en jeu à confirmer. |

Contrôles en jeu à exécuter par l’utilisateur. Voir les [commandes 03 et 05](specs/archives/2027-01-01-audit-salon-bibliotheque.md#contrôles-utilisateur-à-exécuter-après-intégration) et le [parcours de test](solution-test.md#6-salon-03-bibliothèque-05-cachot-04-et-sous-sol-08).

```mermaid
flowchart LR
    H[Hall 10] <-->|Porte 38 ouverte| L[Salon 03]
    L <-->|Double porte| Lib[Bibliothèque 05]
    Lib -->|Torche au pointeur| I[Interrupteurs gauche et droit]
    I -->|Éclairer le panneau| T[Cassette vierge]
    T -->|Lecture silencieuse| L
    I -->|Outils de test et Bernard ou Jeff| Tel[Téléphone réparé]
    L -->|Piste 25 : fenêtres, lustre, clé| K[Clé rouillée dans le sac actif]
    E[Ed ou Edna] -->|Capture| C[Cachot 04]
    C <-->|Porte 126 / 122 déverrouillée| B[Sous-sol 08]
    B <-->|Gargouille maintenue| H
    C -->|Blindage toujours fermé| X[Laboratoire 31 inaccessible]
```

## Événements et passages conditionnels

Accord utilisateur du 24/12/2026 transmis par Bob pour le [lot extérieur élargi](specs/archives/2026-12-24-interactions-cloture-jardin.md). Les cinq événements sont implémentés côté extérieur. Les [états préparés](../tests/OpeningFixture.cs) simulent les prérequis intérieurs. Exécuter les [scénarios EXT](../tests/Opening.md) puis consigner séparément les résultats sur état préparé et en parcours réel dans le [journal](specs/archives/2026-12-24-interactions-cloture-jardin.md#journal-des-événements-différés). Les cinq lignes restent ouvertes jusqu’à confirmation humaine.

### EXT-01

**Livraison · déclencheur provisoire dans le hall.** Dans le remake, choisir Monter sur l’escalier du hall programme la livraison après 305 s. À remplacer à l’ouverture du palier. Le [premier passage de l’escalier 12 vers 38](../Resources/Scripts/C/ObjectScripts.c#L2723) lance une seule horloge. À l’échéance, la pièce active doit être différente du [jardin 1](../Resources/Scripts/C/ObjectScripts.c#L30) et de la [chambre 26](../Resources/Scripts/C/ObjectScripts.c#L5837). Ed doit être dans sa chambre. Un jeune resté au jardin pendant que le joueur en dirige un autre ailleurs permet la livraison. Sonnerie et apparition unique du colis dans le jardin. Depuis la route, seule la sonnerie est perceptible. Transmettre l’événement à [EXT-04](#ext-04). [Événement différé et réessais](../Resources/Scripts/C/Scripts.c#L4576)

| ID | État préparé · à exécuter | Parcours réel · à exécuter |
|---|---|---|
| EXT-01 | Horloge simulée. Contrôler avant échéance, jardin actif, chambre active et Ed absent séparément. Lever le blocage avec un jeune au jardin. Une livraison au réessai, aucun doublon au retour ou au rappel tardif | Repasser par l’escalier, attendre dans une pièce bloquante, changer de jeune puis revenir au jardin après le réessai |

### EXT-02

**Colis et timbres · livraison à déclencher depuis l’intérieur.** Avant livraison, masquer le colis dans les deux vues et ignorer survol et clic. Après livraison, examiner et retourner le colis au sol. Conserver sa face, étiquette ou dessin, avec les commentaires par jeune (`opening.yard.turn`, `label`, `scribble.<id>` sous le même préfixe). Prendre le colis ou détacher les timbres disponibles au contact. Suivre séparément leurs propriétaires, y compris si Ed récupère le colis. [Colis](../Resources/Scripts/C/ObjectScripts.c#L269) · [Timbres](../Resources/Scripts/C/ObjectScripts.c#L34)

| ID | État préparé · à exécuter | Parcours réel · à exécuter |
|---|---|---|
| EXT-02 | Colis absent puis livré, timbres attachés puis retirés. Répéter chaque commande et revenir sur place. Un exemplaire par objet | Après EXT-01, contrôler les sacs, la récupération par Ed et les timbres disponibles pour EXT-03 |

### EXT-03

**Courrier · préparation et réception à raccorder.** Au dépôt dans la boîte ouverte, vérifier que le jeune possède l’enveloppe scellée, adressée et affranchie. Refus sans perte si une condition manque. Retirer la lettre du sac au dépôt. L’expédier une seule fois au départ du jardin, boîte fermée et fanion levé. Raccorder la préparation et la réception chez le destinataire. Délai de réception à préciser. [Envoi](../Resources/Scripts/C/ObjectScripts.c#L360)

| ID | État préparé · à exécuter | Parcours réel · à exécuter |
|---|---|---|
| EXT-03 | Boîte fermée, adresse ou timbre manquant, dépôt valide puis départ avec rabat ouvert, fanion bas et enfin boîte fermée fanion haut | Préparer le courrier, affranchir, poster au jardin et contrôler une seule réception |

### EXT-04

**Réaction d’Ed · occupations en chambre à raccorder.** À chaque contact validé, la sonnette retentit. Après EXT-01, vérifier la présence d’Ed en chambre, répéter le son si le jardin est hors champ et lancer le même départ qu’au bouton. Un seul départ par visite. [Attente](../Resources/Scripts/C/Scripts.c#L4595) · [Sonnette](../Resources/Scripts/C/ObjectScripts.c#L489) · [Départ](../Resources/Scripts/C/Scripts.c#L3163) · [Arrivée](../Resources/Scripts/C/Scripts.c#L3637)

À +3 s, Ed se tourne dans sa chambre (26). Il évoque son colis la première fois puis dit « Encore ? » aux visites suivantes. Après la sortie, le joueur reprend la main. Ed traverse les pièces 38, 12, 13, 11 et 10 en 5, 10, 12, 5 et 9 s. Il ouvre la porte blindée depuis le couloir sans composer de code ([objets 160 et 149](../Resources/Scripts/C/ObjectScripts.c#L2785)). Retour au jardin à +41 s, ouverture à +42 s, attente de 12 s après la sortie. Vérifier la disponibilité du colis au contact.

Pendant le trajet, le premier rappel déclenche un plan dans la pièce courante à +3 s, puis la réponse à +5 s. La chambre a priorité sur une relance précoce. La réplique dure 2 s. Le suivi continue jusqu’au jardin sauf en cas de rencontre dans le hall (HAL-05). Échap coupe uniquement le suivi et conserve l’échéance de la rencontre. Au seuil, pendant le retour et dès qu’Ed possède le colis, la sonnette produit le son seul. [Parcours et captures](../tests/Opening.md#sonnette-et-descente-ded)

| ID | État préparé · à exécuter | Parcours réel · à exécuter |
|---|---|---|
| EXT-04 | Ed absent puis disponible, occupé ou en route. Rafale, rappel tardif, sauvegarde et reprise. Même échéance avec ou sans rappel | Suivre Ed jusqu’au jardin. Vérifier le retour au même jeune, les sonneries, la prise unique du colis et les appels après son retour |

### EXT-05

**Grille · acquisition des outils et passage souterrain à raccorder.** Au jardin, ouvrir si le jeune a la force requise ou si les outils ont débloqué la grille pour tous. Refus sans changement sinon. Fermer une grille ouverte. Synchroniser les deux côtés au contact, conserver le déblocage. [Jardin](../Resources/Scripts/C/ObjectScripts.c#L129) · [Sous le manoir](../Resources/Scripts/C/ObjectScripts.c#L6373)

| ID | État préparé · à exécuter | Parcours réel · à exécuter |
|---|---|---|
| EXT-05 | Simuler force et outils séparément. Vérifier refus, ouverture et fermeture, une transition par commande acceptée | Acquérir les outils, débloquer et vérifier le passage et les deux faces avec deux jeunes |

## Suivi par scène

Avant chaque spec de scène, consulter l’index, y compris les portes, retours, objets partagés et événements déclenchés ailleurs. Reporter les identifiants concernés dans la spec, relier celle-ci depuis le registre et ajouter les nouvelles scènes à l’index. Conserver les identifiants à chaque révision.

Pour chaque ID, consigner ici le scénario ou le test, la version, la date et le résultat transmis par l’utilisateur, séparément sur état préparé et en parcours réel. Pour une action locale, indiquer « sans objet » si aucun état préparé n’est nécessaire. En cas d’interruption, noter le dernier état atteint, le blocage et le prochain contrôle. Garder la ligne ouverte jusqu’à confirmation humaine du parcours réel.

```mermaid
flowchart LR
    A[Index par scène] --> B[Spec avec identifiants]
    B --> C[Contrôle sur état préparé]
    C --> D[Raccord des scènes]
    D --> E[Parcours réel par le joueur]
    E -->|Résultat confirmé| F[Clôture dans le registre]
    E -->|Interruption ou échec| A
```
