# Solution de test

Guide de parcours pour vérifier les scènes actuellement jouables. Il décrit les actions, les résultats attendus et les limites du remake. La [solution complète du forum](https://www.jeuxvideo.com/forums/1-9578-685740-1-0-1-0-0.htm) concerne *Maniac Mansion Deluxe* ; ses codes, objets et énigmes ne sont pas tous implémentés ici.

## Portée actuelle

Le parcours testable couvre la sélection, l’introduction, la clôture, le jardin, la livraison d’Ed, le hall (10), la cuisine (07), le salon (03), la bibliothèque (05), le cachot (04) et le sous-sol (08). La salle à manger et le laboratoire restent inaccessibles.

Références détaillées : [interactions extérieures](interactions.md#exterieurs), [scénarios de la sonnette et d’Ed](../tests/Opening.md#sonnette-et-descente-ded), [salon, cachot et sous-sol](../tests/Opening.md#salon-cachot-et-sous-sol-03-04-08), [spec approuvée](specs/archives/2026-12-30-cachot-liberation.md), [hall](specs/archives/2026-12-29-hall.md), [cuisine](specs/archives/2026-12-29-cuisine-07.md), [inventaire des décors et interactions](decors-interactions.md).

## Parcours principal

### 1. Sélection et introduction

1. Démarrer avec Dave et choisir deux amis distincts.
2. Vérifier les biographies, le compteur, l’ajout et le retrait des amis. Dave reste sélectionné.
3. Laisser jouer l’introduction jusqu’au briefing. Vérifier le son, les crédits, le titre et les réactions du trio.
4. Répéter en anglais et utiliser Échap pendant les étapes de l’introduction : chaque pression avance d’une seule étape.

**Réussite :** trio conservé, textes localisés, aucune étape ni audio lancé deux fois. Les contrôles détaillés et commandes de test figurent dans [tests/Opening.md](../tests/Opening.md).

### 2. Clôture et entrée au jardin

1. Avec chaque jeune, lire le panneau ; le menu ne propose que Lire et Inventaire.
2. Ouvrir puis fermer l’inventaire individuel. Changer de jeune : les sacs restent séparés.
3. Cliquer au bord gauche de la route sous le panneau. Le jeune arrive à droite du jardin. Marcher vers la gauche pour découvrir le perron. Revenir par la clôture à droite.
4. Lire le panneau à nouveau et examiner les cibles visibles.

**Réussite :** déplacement du seul personnage actif, avertissement localisé, retour au bon lieu et aucune mutation de l’inventaire lors d’une lecture.

### 3. Jardin, porte et sonnette

1. Essayer la porte fermée sans clé : le personnage reste dehors.
2. Soulever le tapis, prendre la clé et déverrouiller la porte. La clé reste dans le sac ; la serrure reste déverrouillée après fermeture.
3. Faire entrer puis sortir les personnages un par un. Vérifier l’état commun de la porte et les positions sauvegardées.
4. Sonner. Le bouton s’anime et revient au repos ; attendre la scène d’Ed.
5. Pour la livraison, choisir **Monter** sur l’escalier du hall et attendre 305 secondes hors du jardin. Revenir au jardin dès la sonnerie, récupérer le colis, l’examiner, le retourner et détacher les timbres disponibles. Refaire une prise pour vérifier qu’il n’y a pas de doublon.
6. Faire sonner pendant l’attente et pendant le trajet d’Ed, puis appuyer sur Échap pendant le suivi. Contrôler que le joueur reprend la main et que l’arrivée d’Ed garde son échéance.

**Réussite :** refus sans clé, porte persistante, inventaires individuels, livraison unique, réactions cohérentes d’Ed et reprise de contrôle sans décaler son trajet. Les délais et cas préparés sont dans [Opening.md](../tests/Opening.md#sonnette-et-descente-ded).

### 4. Hall (pièce 10)

1. Entrer depuis le jardin porte ouverte ; refaire porte fermée et confirmer le refus.
2. Examiner l’horloge, les vases, les plantes, la tache, l’escalier, les portes et les deux gargouilles.
3. Pousser ou tirer la gargouille mobile. Pendant qu’un personnage la maintient, en sélectionner un autre et franchir la porte sans poignée. Relâcher, puis marcher : la porte doit se refermer.
4. Pour la cuisine et le salon, un clic ouvre et traverse. Au clic droit, vérifier **Ouvrir** et **Examiner** porte fermée, puis **Entrer**, **Fermer** et **Examiner** porte ouverte. Maintenir la gargouille et essayer la sortie vers le sous-sol 08; le cachot et le sous-sol restent des lieux distincts.
5. Revenir au jardin, changer de personnage, sauvegarder et charger. Refaire le parcours.

**Réussite :** état partagé des portes, maintien de la gargouille malgré le changement de personnage, fermeture au relâchement ou au déplacement, retour au jardin et restauration des lieux, positions, inventaires et états.

#### Ed croise un jeune dans le hall

1. Lancer [room_10.tscn](../game/scenes/rooms/room_10.tscn) avec **F6**. Laisser Dave dans le hall, éventuellement en train de maintenir la gargouille.
2. Sélectionner Razor (**2**), quitter la route par la gauche et sonner. Rester au jardin. Quand Ed atteint le hall, la caméra revient sur Dave. Ed le capture et interrompt son trajet. Dave se retrouve au cachot, la gargouille est relâchée et Razor reste au jardin.
3. Reprendre Razor et sonner à nouveau. Si le hall est vide, Ed atteint la porte.
4. Recommencer en sélectionnant Dave (**1**) après la scène de la chambre et avant qu’Ed arrive dans le hall. Cliquer sur la porte d’entrée ouverte pendant la descente pour fuir. La capture hors écran, elle, est automatique.

Après le don du colis, [la sonnette](../Resources/Scripts/C/ObjectScripts.c#L489) retentit sans déclencher de nouveau départ. L’alliance permet toujours la visite pour le fromage.

### 5. Cuisine (pièce 07)

#### Edna et le cachot

1. Lancer [room_07.tscn](../game/scenes/rooms/room_07.tscn) avec **F6**. Edna tourne le dos à Dave devant le frigo ouvert. En F5, le délai de cinq minutes commence à la première entrée dans le manoir. L’ouverture par Edna ne déclenche pas la visite d’Ed.
2. Cliquer au sol vers l’évier. À l’appel d’Edna, cliquer immédiatement sur la porte gauche pour fuir. Revenir en cuisine. Edna est partie, le frigo est fermé.
3. Recommencer et rester sur place après l’appel. Au contact, seul le jeune poursuivi rejoint le [cachot 04](../game/scenes/rooms/room_04.tscn). Tester la marche, la sauvegarde, le chargement et le changement de jeune avec **1–3**. Les interactions de libération et le passage vers le sous-sol sont décrits ci-dessous.
4. Autre possibilité pour explorer la cuisine tranquillement, attendre cinq minutes à l’entrée sans avancer. Edna repart. La sauvegarde conserve le temps restant, sauf pendant une poursuite où elle est indisponible.

#### Objets et portes

Pour ce parcours, commencer après le départ d’Edna. Une fois le frigo ouvert, quitter la cuisine avant la visite d’Ed pour éviter sa poursuite.

1. Depuis le hall, ouvrir la porte de la cuisine puis choisir **Entrer**. Côté cuisine, fermer la porte et vérifier que **Entrer** disparaît. Rouvrir, revenir au hall puis rentrer dans la cuisine.
2. Examiner la fenêtre et la trace rouge au sol. Tenter de prendre les couteaux, puis d’ouvrir, d’allumer et d’utiliser le four. Les couteaux restent en place et le four reste fermé et éteint.
3. Ouvrir le réfrigérateur. Lire la canette de Pepsi avant de la prendre et vérifier la contenance annoncée (12 onces liquides, 354 ml). Prendre aussi le fromage, la laitue et les bouteilles cassées. Fermer puis rouvrir le réfrigérateur. Les quatre objets restent dans le sac du personnage actif.
4. Prendre la lampe et tenter de l’allumer sans piles. Après le refus, ramasser les vieilles piles. Dans l’inventaire, choisir **Utiliser** sur la lampe puis sélectionner les piles. Elles disparaissent du sac. Allumer puis éteindre la lampe.
5. Prendre la tronçonneuse. Dans l’inventaire, tenter de l’allumer puis de l’utiliser. Les deux essais échouent faute d’essence.
6. Examiner, ouvrir puis refermer la porte de la salle à manger. Vérifier que le menu ne propose jamais d’entrer.

#### Visite d’Ed et fromage

Après le départ d’Edna, la [première ouverture par un jeune](../Resources/Scripts/C/ObjectScripts.c#L1877) déclenche une visite unique après [63 secondes de jeu](../Resources/Scripts/C/Scripts.c#L3152). Fermer les menus et attendre la fin d’un éventuel trajet lié à la sonnette. Refermer ou rouvrir le frigo ne relance pas le compteur.

- **Cuisine vide** — sortir dans le hall avec tous les jeunes. Ed prend le fromage et referme les portes. Refaire en prenant le fromage avant de sortir. Ed constate sa disparition et le fromage reste dans le sac. Échap termine cette scène avec les mêmes effets.
- **Intrus** — laisser un jeune dans la cuisine. Ed le poursuit au lieu de prendre le fromage. Au contact, le jeune rejoint le cachot. Pour fuir, attendre près de la porte gauche et cliquer dessus dès l’avertissement. Changer de jeune ne permet pas de fuir.
- **Allié** — avant d’ouvrir le frigo, choisir **Monter** dans le hall. Attendre la livraison hors du jardin (305 s), rejoindre le jardin et prendre le colis avant Ed. Quand Ed attend devant la porte, clic droit sur lui puis **Donner** avec le porteur du colis. Revenir dans la cuisine, ouvrir le frigo et rester. Ed salue le jeune puis cherche son fromage. L’alliance survit au chargement. Si Ed récupère le colis seul, il ne devient pas allié.

#### Micro-ondes et objets à rapporter

Vérifier que l’appareil vide refuse de démarrer. Sur une partie neuve, il n’y a ni hamster, ni bocal, ni enveloppe dans la cuisine. Les parcours suivants attendent l’accès aux pièces d’origine.

- **Réserve 36** — prendre le bocal vide et le remplir au robinet ouvert de la cuisine.
- **Grenier 09** — récupérer l’enveloppe scellée. Dans le sac, **Ouvrir** donne 25 cents une seule fois. À froid, l’enveloppe devient une **enveloppe déchirée**, inutilisable pour l’envoi.
- **Pour conserver l’enveloppe** — placer l’enveloppe scellée et le bocal d’eau dans le micro-ondes, fermer et allumer pendant 4 secondes. Rouvrir, **Prendre** l’enveloppe puis **Ouvrir** dans le sac. Vérifier les 25 cents et l’enveloppe intacte. Le bocal reste chaud 60 secondes. Les timbres s’ajoutent séparément.
- **Chambre d’Ed 26** — reporter le test du hamster jusqu’à l’accès à cette pièce.

Le [test Godot](../tests/Kitchen.gd) simule les objets des pièces 09 et 36 dans une sauvegarde isolée. Il ne valide pas leur acquisition dans le jeu.

#### Écarts avec la cuisine du jeu d’origine

Comparaison avec les [scripts C de la pièce 07](../Resources/Scripts/C/RoomScripts.c#L142). Les étapes ci-dessus décrivent le remake. Le tableau indique ce qui manque pour retrouver le parcours d’origine.

| Interaction | Jeu d’origine | Remake actuel |
|---|---|---|
| [Edna au réfrigérateur](../Resources/Scripts/C/ObjectScripts.c#L449) | La première entrée dans le manoir place Edna devant le réfrigérateur ouvert. Si elle est encore là quand le jeune avance dans la cuisine, elle peut [le poursuivre et l’envoyer au cachot](../Resources/Scripts/C/Scripts.c#L6396). | Poursuite à hauteur de la tronçonneuse, fuite vers le hall ou capture. Transfert direct au cachot. |
| [Visite d’Ed](../Resources/Scripts/C/Scripts.c#L6304) | Ed vient chercher du fromage. Il le prend s’il en reste et réagit à sa disparition sinon. | Visite après 63 s. [Poursuite ou salut](../Resources/Scripts/C/Scripts.c#L3429) selon l’alliance. Trajet depuis la chambre raccourci. |
| [Salle à manger](../Resources/Scripts/C/ObjectScripts.c#L1668) | La porte de droite mène à la salle à manger (37), puis le parcours continue vers la réserve (36). | Le passage s’arrête à la porte. |
| [Bocal](../Resources/Scripts/C/ObjectScripts.c#L7049) et [robinet](../Resources/Scripts/C/Scripts.c#L2958) | Rapporter le bocal de la réserve. Le robinet permet aussi de mouiller l’éponge. | Bocal absent de la cuisine. Seul le bocal vide accepte l’eau. |
| [Enveloppe](../Resources/Scripts/C/ObjectScripts.c#L2293) | Rapporter l’enveloppe scellée du grenier du coffre (09). [L’ouvrir](../Resources/Scripts/C/Scripts.c#L3095) donne 25 cents. Seul le chauffage préalable à la vapeur permet de la réutiliser. | Ouverture à froid et à chaud testées avec une sauvegarde préparée. Envoi à intégrer. |
| [Micro-ondes](../Resources/Scripts/C/Scripts.c#L2795) | Une coupure de courant bloque le démarrage. L’appareil peut aussi [chauffer le révélateur](../Resources/Scripts/C/Scripts.c#L2076) et [faire exploser le hamster](../Resources/Scripts/C/Scripts.c#L425). | Essais avec les objets rapportés différés. Courant et révélateur hors parcours. |
| [Lampe](../Resources/Scripts/C/ObjectScripts.c#L1554) | Les vieilles piles [s’épuisent après 60 secondes d’éclairage](../Resources/Scripts/C/Scripts.c#L6270). La lampe [éclaire les pièces sombres](../Resources/Scripts/C/Scripts.c#L2007) et peut passer à un autre jeune. | Les piles durent 60 s cumulées. Éteindre suspend la consommation. Don possible entre jeunes présents. Dans la bibliothèque, le faisceau suit le pointeur tant que le porteur est sur place. |
| [Contenu du réfrigérateur](../Resources/Scripts/C/ObjectScripts.c#L1892) | Donner des aliments à un autre jeune, [nourrir la Tentacule verte ou la plante](../Resources/Scripts/C/Scripts.c#L4088) et [offrir le Pepsi](../Resources/Scripts/C/Scripts.c#L4124). | Dans le sac, choisir **Donner** puis le portrait d’un jeune présent. Les destinataires non joueurs restent hors parcours. |

La [tronçonneuse](../Resources/Scripts/C/ObjectScripts.c#L1976) manque déjà d’essence dans l’original. Son refus de démarrer est attendu. Dans l’original, Syd ajoute une réplique qui invite à chercher du carburant. Sélectionner Syd au départ pour tester sa réplique.

### 6. Salon (03), bibliothèque (05), cachot (04) et sous-sol (08)

Consulter les [commandes du salon et de la bibliothèque](specs/archives/2027-01-01-audit-salon-bibliotheque.md#contrôles-utilisateur-à-exécuter-après-intégration) et le [scénario FR/EN du cachot](../tests/Opening.md#salon-cachot-et-sous-sol-03-04-08).

1. Rejoindre le salon depuis le hall ou lancer [room_03.tscn](../game/scenes/rooms/room_03.tscn) avec **F6**. Au lancement direct, les deux portes sont fermées. Un clic suffit pour ouvrir et traverser la porte de gauche vers le hall ou la double porte de droite vers la [bibliothèque 05](../game/scenes/rooms/room_05.tscn).
   - Apporter la lampe de cuisine équipée de ses piles. En Debug, on peut aussi prendre **Lampe** et **Vieilles piles** dans **Options → Mode test → clic droit au sol → Coffre**, puis les combiner dans le sac. Dans le noir, seule la sortie reste accessible. Allumer la lampe de poche et déplacer le pointeur sur les pieds des deux lampadaires pour trouver leurs interrupteurs.
   - Allumer à gauche puis couper la torche. Le téléphone et l’interrupteur de droite restent cachés. Rallumer la torche, allumer à droite et comparer les deux halos. Éteindre chaque lampe séparément. Vérifier également l’extinction de la torche après 60 s cumulées.
   - Sur l’avis fixé à l’escalier, vérifier **Lire** et **Réparer** avec son icône de clé plate. Garder l’avis éclairé jusqu’à l’arrivée du jeune pour le lire. Déplacer le faisceau dans le noir pendant l’approche et comparer la réponse. L’escalier reste condamné.
   - Sous les livres, repérer le quatrième panneau en partant de la gauche (celui derrière le lampadaire compte). Éclairé, il affiche « Panneau » au survol. Le clic gauche approche le personnage. Au clic droit, choisir **Pousser** pour révéler la cassette ou **Tirer** sur le haut du panneau pour refermer. Prendre la cassette et revenir par la porte de gauche.
   - Sous la radio du salon, cliquer sur le lecteur pour ouvrir le tiroir, puis une seconde fois pour insérer la cassette. Dès le premier clic, le personnage rejoint le lecteur et tend la main. Le tiroir s’ouvre au contact. Au second clic, il dépose la cassette et le tiroir se referme.
   - Allumer. La cassette de la bibliothèque reste silencieuse et rien ne casse. Le lecteur ne change pas son contenu. La clé rouillée est visible sur le bras droit du lustre, hors de portée.
   - Le salon de musique 17 est encore un aperçu. Pour tester la suite, activer **Options → Mode test** en Debug. Clic droit au sol → **Coffre → Cassette nuptiale**. La cassette unique rejoint le sac du jeune actif. Ouvrir le tiroir, insérer la cassette et allumer.
   - **Éteindre** laisse la cassette en place. **Prendre** la retire une fois le lecteur arrêté.
2. À 4, 5 puis 6 secondes, vérifier les deux fenêtres, le lustre et la chute de la clé rouillée dans cet ordre. Laisser un jeune sous le lustre jusqu’à 7 s pour entendre sa réaction. Prendre la clé avec le jeune actif. Sur une sauvegarde antérieure, essayer la **Cassette de test 44** du coffre. Seul le son doit changer, les vitres et le lustre restent intacts.
3. Faire capturer plusieurs jeunes par Ed ou Edna. Dans [room_04.tscn](../game/scenes/rooms/room_04.tscn), sélectionner puis déplacer chaque captif. Les autres jeunes gardent leur lieu, position et sac.
4. En 04, essayer la porte 126 sans clé puis l’utiliser avec la clé rouillée. La clé reste dans le sac. Entrer dans le [sous-sol 08](../game/scenes/rooms/room_08.tscn), revenir au cachot, puis tester la brique 446 et la fermeture après trois secondes.
5. Examiner squelette, fenêtres, chandelier et badge; vérifier ses 714 et les deux cadenas indépendants. La porte intérieure demande une combinaison; le laboratoire 31 reste hors du parcours.
6. Dans 08, monter vers le hall, maintenir la gargouille pour revenir par la porte du sous-sol, puis sauvegarder et charger après l’acquisition, la capture et le passage 04↔08.

#### Radio et téléphone

- **Salon** — allumer la radio puis **Utiliser** pour entendre un bip. Ouvrir coupe les parasites. Essayer de prendre le tube avec Dave puis avec Bernard. Seul Bernard y parvient. Le poste vide refuse de démarrer. Rouvrir, sélectionner le tube dans le sac de Bernard et l’utiliser sur le poste. Allumer, quitter le salon puis revenir pour contrôler la reprise des parasites. La radio de la pièce 21 reste à raccorder.
- **Bibliothèque** — éclairer le téléphone à droite et choisir **Prendre** pour constater la panne. La source des outils au garage reste à intégrer. En Debug, attribuer la **Trousse à outils** au jeune actif via le coffre. Sélectionner la trousse puis **Utiliser** sur le téléphone. Dave refuse, Bernard ou Jeff répare et conserve la trousse. **Prendre** donne alors la tonalité. Marcher raccroche. Sauvegarder et recharger pour vérifier la réparation. La numérotation et l’appel à Edna restent à intégrer.

**Réussite** — objets uniques dans les sacs individuels, personnages sélectionnables dans le cachot, porte commune 04/08 et progression conservées après sauvegarde. Contrôles en jeu à exécuter par l’utilisateur.

## Vérifications transversales

- Rejouer les étapes en français et en anglais.
- Contrôler chaque action avec chacun des trois personnages ; aucun inventaire ni position ne doit être transféré par erreur.
- Tester clics répétés, cible indisponible, Échap, changement de personnage, sauvegarde puis chargement.
- Lancer séparément [le hall](../game/scenes/rooms/room_10.tscn), [la cuisine](../game/scenes/rooms/room_07.tscn), [le salon](../game/scenes/rooms/room_03.tscn), [la bibliothèque](../game/scenes/rooms/room_05.tscn), [le cachot](../game/scenes/rooms/room_04.tscn) et [le sous-sol](../game/scenes/rooms/room_08.tscn) avec F6. Vérifier les interactions dès l’arrivée et le passage dans les deux sens. Avec F5, reprendre le parcours depuis l’introduction.
- Distinguer une réplique ou animation attendue d’un effet d’état : refus, objets pris une fois, porte, progression d’Ed et personnage actif.

## Repère pour la solution historique complète

La [solution du forum](https://www.jeuxvideo.com/forums/1-9578-685740-1-0-1-0-0.htm) décrit la route suivante. Ce résumé sert de carte pour les tests futurs ; chaque étape ci-dessous reste hors du parcours attendu tant que la pièce et ses interactions ne sont pas jouables.

| Étape de la version du forum | But et dépendances à contrôler quand la scène sera implémentée |
|---|---|
| Cuisine, salle à manger et réserve | Éviter Edna dans la cuisine, traverser la salle à manger et récupérer le bocal dans la réserve. |
| Hall, musique et pièces secrètes | Cassette et disques pour briser des objets ; clés et objets cachés ouvrent les accès suivants. |
| Tentacule verte | La nourrir avec plusieurs aliments et de l’eau, ou utiliser fruits en plastique puis jus ; récupérer disque et clé jaune. |
| Garage et salle de bains | Renforcer Dave, récupérer outils et poignée de douche ; utiliser la douche pour obtenir le code blindé. |
| Piscine et sous-sol | Ouvrir la grille avec la force, manipuler la valve et l’éponge ; récupérer radio et clé lumineuse sans toucher au bouton rouge. |
| Ed et Edna | Profiter de la sortie d’Ed pour prendre hamster et carte ; se faire emprisonner pour accéder aux objets de la chambre d’Edna, puis libérer les personnages. |
| Plante, coffre-fort et arcade | Faire grandir la plante, relever le code au télescope, ouvrir le coffre ; traiter l’enveloppe pour obtenir le jeton et relever le score de Fred. |
| Tentacule mauve et laboratoire | Obtenir l’aide d’un personnage ou le contrat, entrer avec les codes et la clé lumineuse, récupérer la combinaison anti-radiations. |
| Météore et fins | Passer la carte, désactiver son contrôle puis choisir la branche du contrat ou l’éjection du météore par la voiture de sport. |

Branches de personnages indiquées par la source : Wendy transforme le manuscrit en contrat ; Syd ou Razor préparent une démo ; Bernard peut appeler la police anti-météore et, comme Jeff, réparer le téléphone. La solution du forum donne des codes variables selon la partie. Ne pas figer une seule valeur dans les tests sans vérifier le comportement du remake. Comparer les interactions prévues au [registre des décors](decors-interactions.md) et aux scènes réellement présentes avant de noter une différence comme un bug.

## État de validation

Ce document est un parcours de référence, pas un rapport d’exécution. Consigner les résultats observés dans les scénarios de test concernés ; ne marquer un critère réussi qu’après l’avoir exécuté dans le jeu.
