# Spécification — De la clôture au seuil du manoir

| | |
|---|---|
| Source | Demande directe du 24/12/2026 via Bob, avancer scène par scène après l’intro et créer chaque animation manquante au besoin |
| Complément | Toutes les interactions et animations des deux extérieurs, boîte aux lettres comprise |
| Statut | Implémentation extérieure achevée le 29/12/2026 · Validation utilisateur à venir · Sol pour le jeu, GPT‑6.3 Astra pour les animations et leur revue |
| Approuvé par | Utilisateur via Bob, 24/12/2026, « je valide » |
| Suivi demandé | « comment comptes-tu faire pour ne pas oublier ce genre d'interaction temporel : "Le colis arrive plus tard, quand le jardin est vide et qu’Ed est dans sa chambre." ? » |

## Contexte

[Ouverture](2026-12-23-ouverture.md) et [contrôles existants](../../../tests/Opening.md) couvrent déjà la clôture, le panneau et l’aller. Dans [Opening.cs](../../../game/scripts/Opening.cs), Lire appelle la parole dans l’orientation courante. Au jardin, seul le sol répond. Les [sources locales](../../../Resources/Scripts/C/ObjectScripts.c) identifient le retour 240, le paillasson 21, la clé 22 et la porte 28. Les actions d’ouverture et d’utilisation de la clé conservent son propriétaire. Le lot reprend cette règle.

## 1. Fonctionnement proposé

Chaque ligne concerne le jeune actif. Survol pour le nom, clic droit pour les actions disponibles et Inventaire. Clés sous `opening.`, communes aux deux langues.

| Lieu et cible | Action et condition | Effet et retour visible | Clés FR/EN |
|---|---|---|---|
| Clôture, panneau 265 | Lire, à toute distance | Se tourner sur place vers le panneau, parler une fois puis revenir au repos. Relire librement | `sign`, `read`, `sign.warning` |
| Clôture, passage 241 | Clic gauche | Marche puis arrivée du seul acteur en (1590,866) au jardin | `exit` |
| Jardin, porte verrouillée, acteur sans clé | Ouvrir | Refus localisé, serrure et sacs inchangés | `yard.door`, `yard.open`, `yard.locked` |
| Jardin, paillasson à plat | Soulever | La main relève le coin du tapis. Il reste replié et révèle la clé cachée dessous | `yard.mat`, `yard.lift` |
| Jardin, clé visible au sol | Prendre | Au contact de la main, clé retirée et ajoutée au seul sac actif | `yard.key`, `yard.take` |
| Jardin, porte verrouillée, porteur de la clé | Déverrouiller | Au contact de la serrure, porte ouverte pour le groupe. Clé conservée, jeune au seuil | `yard.unlock`, `yard.door` |
| Jardin, porte refermée et déverrouillée | Ouvrir, tout jeune | Pousser le battant, retrouver la porte ouverte et s’arrêter au seuil | `yard.open`, `yard.door` |
| Jardin, porte ouverte | Examiner | Réplique de fin d’étape, déplacement libre dans le jardin | `yard.inspect`, `yard.threshold` |
| Jardin, clôture à droite 240 | Clic gauche | Marche puis retour près du passage, côté clôture | `yard.back` |
| Deux lieux, menu ouvert | Inventaire puis Échap ou clic extérieur | Sac individuel puis reprise immobile | `inventory`, `inventory.empty` |
| Jardin, approche annulée ou geste indisponible | Changer de jeune avant contact ou tenter le geste manquant | Annulation ou refus localisé, décor et sacs préservés | `yard.unavailable` pour le refus |

### Autres cibles du jardin — propositions originales

Le trio peut se laisser la clé dans la boîte. Les manipulations restent facultatives pour ouvrir. Chaque jeune peut examiner une cible visible. La première colonne donne aussi le suffixe de sa clé de nom sous `opening.yard.`. Employer le même préfixe pour chaque verbe et retour du tableau. Chaque examen oriente le regard et anime la parole du jeune actif.

| Cible | Verbe et condition | Effet visible et animation | Retour FR/EN |
|---|---|---|---|
| Boîte `mailbox` | Ouvrir si fermée, fermer si ouverte | Main sur le rabat, bascule puis arrêt en butée. Contenu accessible à l’ouverture | `open`, `close`, `empty` ou `keyInside` |
| Boîte ouverte vide | Déposer la clé si portée | Main dans la boîte, transfert du sac à la boîte au lâcher. Le verrou de la porte garde son état | `depositKey` |
| Clé dans la boîte ouverte | Prendre | Main dans la boîte, transfert unique au sac du jeune actif. Boîte vide | `take`, `key` |
| Fanion `flag` | Lever si bas, baisser si haut | Main au pivot, rotation du fanion rouge indépendante du rabat. État visible par les autres | `raise`, `lower` |
| Colis `parcel`, après livraison | Examiner puis retourner à volonté | S’accroupir, pivoter la boîte au sol. Étiquette de livraison ou gribouillage visible selon la face | `turn`, `label`, `scribble` |
| Massifs `shrubs`, gauche et droite | Écarter | Main dans les feuilles. Le massif visé plie, révèle un instant le soubassement et reprend sa forme | `part`, `rustle` |
| Grille basse `vent` à droite des marches | Tapoter | Deux coups des doigts, vibration de la grille, réplique unique, grille en place | `tap`, `echo` |
| Sonnette `bell`, ajout visible proposé sur le montant | Sonner | Index sur bouton, bouton enfoncé puis relâché, lumière du porche qui vacille une fois. Ignorer les répétitions pendant ce retour | `ring`, `flash` |
| Porte ouverte | Fermer | Tirer le battant. La serrure reste déverrouillée | `close` |
| Fenêtres, tour, lune, luminaires, mur, marches, clôture du jardin | Examiner | Le jeune pointe ou lève le regard vers la cible. Une observation propre à chaque cible | `windows`, `tower`, `moon`, `lights`, `wall`, `steps`, `fence` avec suffixe `.look` |

**Variantes proposées.** Gestes et capacités identiques pour les sept jeunes. Adapter l’appui et la portée à chacun. Après le premier examen du colis, chacun peut commenter le dessin selon son intérêt. Dave donne une consigne, Bernard cherche une explication, Razor et Syd apportent chacun leur humour, Jeff plaisante, Wendy imagine une histoire et Michael remarque un détail visuel. Clés `yard.scribble.<id>`. Même information utile en FR et EN. Le panneau garde ses deux secteurs.

## 2. Critères de réussite

- **A** — Après briefing complet ou passé, chaque jeune lit depuis les deux côtés, pieds fixes, bouche au repos en fin de phrase. À l’aplomb, conserver l’orientation. Deux choix sur le panneau, aucun gain.
- **B** — Dave passe, essaie la porte, soulève le tapis et revient. Un ami rejoint le jardin, voit la clé et la prend. Dave échoue encore. Le porteur ouvre et garde l’unique clé, Dave retrouve la porte ouverte. Sur le coin replié, seule l’icône Inventaire reste active. Double clic au passage et à chaque geste, un seul effet. Vérifier un départ déjà au point d’approche.
- **C** — Changer de jeune avant puis après chaque contact. Seul le second cas conserve l’effet. Un clic hors cible sur la pelouse déclenche la marche ordinaire. Vérifier les zones après redimensionnement, la clé inaccessible tant qu’elle reste cachée puis prioritaire sur le tapis, l’aide et les menus FR/EN, le retour au repos et l’absence de mouvement résiduel.

- **D** — Dave dépose la clé, ferme la boîte et lève le fanion. Un autre jeune voit le fanion, baisse celui-ci, ouvre la boîte et prend la clé. Dave retrouve son sac vide et la serrure fermée. Le second ouvre. Vérifier les quatre combinaisons rabat/fanion, la clé masquée et inaccessible boîte fermée, la fermeture puis réouverture de la porte par un tiers, les interruptions et la conservation d’une seule clé entre sol, boîte et sacs.
- **E** — Contrôler chaque ligne du tableau supplémentaire avec les sept jeunes, leurs approches accessibles, les deux langues et les changements de lieu. Avant livraison, aucun colis visible, survolable ou cliquable dans les deux scènes. Préparer un état livré dans le test dédié. Le colis conserve sa face, les feuilles, la grille et la lumière retrouvent leur repos. Aucun effet sur les sacs. Vérifier le retour au jardin après une manipulation depuis la clôture.

## 3. Éléments à préserver

Trio, sélection 1–3, inventaires individuels, positions des autres, échelles et vitesses par pièce, ambiance continue, cuisine F6 et sources intactes. [Contrat animation](../../architecture.md#contrat-commun-des-animations) et [journal](2026-12-22-animations-01-architecture.md#point-dentrée-pour-reprise-des-six-specs) applicables. Portée proposée pour Astra limitée aux besoins de ce lot, avec vérification des prérequis par personnage.

## Périmètre approuvé et dépendances

État partagé durant la partie. Sur [le jardin](../../../game/assets/rooms/room_01.png), boîte et fanion abaissé à gauche, colis distinct au sol, grille visible à droite de l’escalier, double porte et paillasson peints au palier (x ≈ 820, y ≈ 620). La [scène](../../../game/scenes/opening.tscn) réserve la marche au bas de l’image. Prévoir un trajet depuis la pelouse vers la boîte, les massifs et le pied de l’escalier, puis jusqu’au palier, avec calques locaux pour les états. Contrôler les occultations aux sept tailles. Les éléments du jardin vus derrière la clôture restent en arrière-plan.

**Ressources et suites.** Les [fiches d’objets](../../../Resources/Scripts/C/ObjectScripts.c) répertorient aussi courrier, timbres, pellicule, contrat, tombes et sonnette. L’image livrée permet de distinguer le colis. L’emplacement de la sonnette demande un ajout graphique. Tombes et autres documents demandent un contexte ou un autre cadrage. Les [scripts texte](../../../Resources/Scripts/Txt/room1.txt) abordent déjà l’introduction dans leur première pièce. Le lot extérieur couvre les états et effets du journal avec prérequis préparés. Les lots suivants fournissent les pièces intérieures, leurs cinématiques et le raccord en partie réelle. Conserver les états de la porte, de la clé, de la boîte, du fanion, du colis et de la grille entre deux visites.

**Correction documentaire transmise par Bob.** « Jardin vide » désigne ici la pièce active. Un jeune resté sur place pendant que le joueur en dirige un autre ailleurs permet de vérifier cette distinction. Le contrôle E couvre la grille au repos. Son état conditionnel et les actions supplémentaires sur le colis relèvent du journal ci-dessous.

**Calques.** `Fence` et `Yard` partagent la texture. [OpeningFence.cs](../../../game/scripts/Rooms/OpeningFence.cs) superpose barreaux, poteaux éclairés et panneau. Reconstituer localement la pelouse derrière le colis peint et le fond sous le fanion abaissé. Utiliser les mêmes calques d’état sur les deux vues, sous la teinte et les barreaux de la clôture. Vérifier l’absence de doublon à chaque changement de lieu. Seules les cibles au premier plan reçoivent les clics.

### Journal des événements différés

Accord du 24/12 transmis par Bob sur les interactions extérieures et les animations associées. Lecture orientée, retour, coin du tapis replié, clé conservée et transférable par la boîte, arrêt au seuil. Le complément transmis par Bob couvre également la prise du colis et les timbres, l’envoi de courrier, la réaction d’Ed et la grille conditionnelle. Les lignes ci-dessous priment sur les limites du tableau initial.

| Identifiant et événement | Condition à tracer | Effet | Contrôle du lot extérieur | Raccord à vérifier | Preuve sur état préparé | Preuve en parcours réel |
|---|---|---|---|---|---|---|
| EXT-01 · Livraison | Pièce active et présence d’Ed | Une livraison persistante par événement | Distinguer jardin actif, chambre d’Ed active, Ed absent et jeune resté au jardin. Horloge simulée, aucune livraison avant échéance ou si une condition bloque. Au réessai autorisé, une livraison qui persiste au retour, aucun doublon aux rappels suivants | Gestion des lieux et présence des personnages · [escalier](../../../Resources/Scripts/C/ObjectScripts.c#L2723) · [événement différé](../../../Resources/Scripts/C/Scripts.c#L4576) | À exécuter | À exécuter |
| EXT-02 · Colis et timbres | Disponibilité et propriétaire | Prise unique de chaque objet | Vérifier le nombre d’exemplaires après nouvelle commande et retour sur place | Inventaires et événements de livraison | À exécuter | À exécuter |
| EXT-03 · Courrier | Disponibilité du courrier et conditions d’envoi | Un envoi par courrier | Vérifier refus, succès et répétition avec états préparés | Producteurs et destinataires du courrier | À exécuter | À exécuter |
| EXT-04 · Réaction d’Ed | Événement reçu et disponibilité du personnage | Une réaction par événement reçu | Vérifier la réaction différée et le rappel tardif | Scène d’Ed et gestion des occupations | À exécuter | À exécuter |
| EXT-05 · Grille | État du passage et capacité ou équipement du jeune | Une transition par commande acceptée | Tester refus, ouverture et fermeture avec prérequis simulés | Acquisition des capacités et accès à la pièce voisine | À exécuter | À exécuter |

**Méthode proposée pour accord technique.** Pour chaque ligne, R2D2 note ici la source, le scénario préparé, la pièce responsable du raccord et le résultat humain daté. À chaque nouvelle scène, Bob vérifie les lignes qui la citent et reporte leur identifiant dans la spec de cette scène. Deux résultats distincts à consigner, contrôle par état préparé puis parcours réel. Garder la ligne ouverte jusqu’au résultat humain du parcours réel. Choix de stockage et de notification à instruire lors de l’analyse technique.

## État de réalisation au 24/12/2026

État relevé sur les modifications locales présentes. « Implémenté » décrit le code ou le scénario de contrôle disponible, pas un résultat exécuté ni une validation visuelle.

| Lot | État observé | Reste à faire |
|---|---|---|
| Clôture, panneau et aller-retour (étapes 1–2, critères A et passage de B) | Implémentation présente dans `Opening.cs` et `OpeningFence.cs`. `Opening.gd` couvre lecture, passage, retour et reclic au raccord. | Exécuter le parcours FR/EN et contrôler orientation, repos et interactions à plusieurs tailles. Aucune preuve d’exécution communiquée. |
| Tapis, clé et porte (étapes 3–4, critères B–C) | États, actions, zones et gestes présents dans `YardEntrance.cs`, `YardDetails.cs`, `YardVisuals.cs` et `YardGesture.cs`. Le scénario `--yard` couvre massif, sonnette, tapis, clé, déverrouillage, fermeture/réouverture et retour. | Tester les transferts et annulations avec plusieurs jeunes, les doubles clics, les départs déjà au contact, les changements de taille/langue et les poses en F5/F6. Ces résultats ne sont pas consignés. |
| Boîte, clé transférable et fanion (étape 5, critère D) | Les états et actions existent dans `YardMailbox.cs` et sont dessinés par `YardLayer.cs`. `--mailbox` prépare des contrôles d’ouverture/fermeture et de fanion. | Le scénario actuel ne prouve pas le transfert de clé entre sacs, les quatre combinaisons rabat/fanion, les interruptions ni la porte par un tiers. À compléter et exécuter. |
| Colis, massifs, grille, sonnette et observations (étape 6, critère E) | Cibles et états apparaissent dans `YardDetails.cs`; le colis, la grille et les calques sont rendus par `YardLayer.cs`. `--yard` couvre massifs et sonnette. | Le contrôle n’établit pas toutes les actions de E, les sept personnages, le colis livré, ses timbres, ni la persistance entre visites. Compléter le scénario et contrôler visuellement. |
| Journal EXT-01 à EXT-05 (étape 7) | Une logique d’événement différé et des états courrier/colis existent dans `YardMailbox.cs`. | Aucun scénario dédié aux événements différés n’est présent dans les commandes actuelles. Préparer les états, couvrir chaque condition et consigner séparément preuve préparée et parcours réel. EXT-01 à EXT-05 restent ouverts. |
| Traductions, interfaces et animation | FR/EN et ressources UI/son ont des changements locaux; des contrôles de traduction et captures sont préparés. | Exécuter les contrôles; vérifier tous les retours, menus, animations et raccords en situation. Aucun résultat de test, build ou revue James n’est consigné dans cette reprise. |

**Commandes préparées dans `tests/Opening.md`** : `--yard` et `--mailbox` en plus des parcours d’ouverture. Elles sont à exécuter par l’utilisateur après build/import. Les captures produites par le script ne remplacent pas le contrôle visuel. Le test courant fixe l’acteur jardin à Wendy; il ne couvre donc pas à lui seul les variantes des sept jeunes.

## Organisation — flux local

R2D2 lit `docs/specs/archives/2026-12-24-interactions-cloture-jardin.md` et l’accord daté avant chaque tâche. R2D2 utilise Sol pour le jeu. James relit chaque diff. R2D2 et James utilisent exclusivement GPT‑6.3 Astra pour réaliser et relire les animations selon la [spec d’ouverture](2026-12-23-ouverture.md).

| Ordre | Responsable et fichiers | Tests à préparer |
|---|---|---|
| 1 | Sol · `game/scripts/Opening.cs`, `game/scripts/Rooms/OpeningFence.cs`, `game/localization/{fr,en}.csv`, `tests/Opening.gd`, `tests/Opening.md` | Étendre l’aller en trajet réversible, vérifier B sur les passages et les clés uniques via les traductions importées |
| 2 après 1 | Astra · `game/scripts/Characters/CharacterView.cs`, branchement dans `Opening.cs`, mêmes tests | A, réutiliser orientations et parole. Vérifier les deux profils et les variantes asymétriques |
| 3 puis 4 pour chaque cible dans l’ordre tapis, clé, porte | Sol · nouveau `game/scripts/Core/Rooms/YardEntrance.cs`, `Opening.cs`, CSV et mêmes tests | État partagé, propriétaire unique, commande liée à l’acteur et à l’état initial, refus et doublons de B–C |
| 4 après 3 pour la cible en cours | Astra · `game/scripts/Animations/`, `game/scenes/opening.tscn`, `game/assets/rooms/`, profils concernés sous `tools/sprite/profiles/` et dérivés si requis, mêmes tests | Réutiliser les pièces. Créer uniquement le geste manquant. B–C image par image puis à vitesse réelle, appuis aux marches, main sur le coin du tapis, la clé puis la serrure, repos stable |
| 5 après le seuil | Sol puis Astra par cible · nouveau `game/scripts/Core/Rooms/YardMailbox.cs`, `Opening.cs`, CSV, fichiers d’animation de 4 et mêmes tests | D, boîte puis fanion. Contrôler le transfert entre sacs, le pivot et le contact avec le rabat |
| 6 après 5 | Sol puis Astra par cible · nouveau `game/scripts/Rooms/YardDetails.cs`, mêmes fichiers d’intégration et tests | E, colis, massifs, grille, sonnette puis observations. Geste créé et relu au besoin avant la cible suivante |
| 7 dans ce lot | Sol puis Astra · mêmes fichiers de jeu et d’animation, `tests/Opening.gd`, `tests/Opening.md` | Chaque ligne du journal avec états préparés, y compris les conditions de refus. Renseigner les preuves et les raccords ouverts |

**Contrat partagé.** Sol gère la progression et les zones en coordonnées de pièce. Astra fournit le marqueur de contact. Le jeu valide une seule fois la commande encore active au contact. Annuler les rappels tardifs. Éviter les superpositions de zones avec le sol. Consigner les résultats humains dans le journal.

**À exécuter par l’utilisateur** après compilation et import Godot .NET 4.8, F5 en FR/EN pour A–E, cas livré via la préparation du scénario E. Depuis la racine, scénario automatisé attendu sans assertion.

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd -- --skip --pairs
```

Si un profil change, exécuter `python tools/sprite/check.py dave` en remplaçant `dave` par chaque identifiant modifié. Attendre le code 0, puis F6 sur `game/assets/sprites/<id>/demo.tscn` pour deux cycles par sens. Vérifier la tête de Razor au miroir, les pieds en appui et le volume des genoux au passage.

### Reprise

29/12/2026 · Reprise demandée via Bob, périmètre du 24/12. Sol et Astra. Consulter [parcours et commandes](../../../tests/Opening.md) et [contacts des sept jeunes](../../../tests/YardAnimation.md). Les identifiants du dépôt et les secteurs globaux Changer de jeune et Options suivent l’ouverture actuelle. Lire et Inventaire sont les deux commandes propres au panneau. Le coin relevé donne accès au sac et aux commandes globales.

| Lot | Préparation et raccord |
|---|---|
| A–C | Orientation à la lecture et à l’examen, approche du battant selon son état, choix avant et après le contact, reprise avec un autre jeune, traduction des secteurs. Couverture dans `Opening.gd --exterior`. |
| D–E | Parcours à trois, boîte et fanion, retour par la clôture, observations et commandes avec `--actor=<id>`, `--skip` en anglais. Contacts via `--gestures`. |
| EXT-01, EXT-04 | `YardMailbox`, horloge dans `CheckExteriorClock` dans `OpeningFixture.cs`. Escalier, jardin, chambre, absence, occupation, rappels et unicité. Visite réelle sur état préparé via `--yard --ed --skip --delivery`. Reprendre aux escaliers et dans la chambre. |
| EXT-02 | `PrepareExterior` simule la livraison et suspend la réaction programmée pendant l’examen. Vérifier prise, détachement, propriétaire et persistance. Reprendre au déclencheur intérieur. |
| EXT-03 | `CheckLetterRequirements` et sac préparé. Refus, timbrage, dépôt, départ et envoi unique. Reprendre chez les producteurs et destinataires du courrier. |
| EXT-05 | `GiveStrength`, `UseTools` et `SetVentFromBelow`. Cliquer au centre peint à y=663 puis à y=640 quand la grille est levée. L’ouverture reste accessible au clic. Reprendre dans la pièce inférieure et lors de l’acquisition des capacités. |

Revue du 29/12 · Le parcours D transfère la clé avant le premier déverrouillage et vérifie le refus de l’ancien porteur. Pour A, ajouter `--full-briefing` pour laisser finir les répliques. Pour C, le parcours interrompt aussi l’approche et retire temporairement un os requis pour simuler un geste indisponible. EXT-01 passe par `AdvanceEd` en jardin actif puis à la clôture avec un jeune resté au jardin. La simulation isolée de `YardMailbox` couvre les blocages supplémentaires et les rappels d’EXT-04.

**Revues du 29/12/2026.** Avis favorable de James après correction du suivi de la grille et du second contact (Astra), de la roue du panneau et du transfert de clé avant déverrouillage (Sol). La seconde lecture statique des scénarios lève les réserves sur le critère C et EXT-01 en état préparé. Lors du refus simulé en C, relever les éventuels avertissements d’`AnimationPlayer` pendant le renommage temporaire de `KneeR`.

**Gestes de profil.** Les [dessins de référence](../../../tools/sprite/README.md#poses-utiles) servent à comparer les silhouettes. La reconstruction utilise le profil JSON, `parts.png` et les fichiers de variantes référencés par `variants.file`. Le [geste calculé](../../../game/scripts/Animations/YardGesture.cs) adapte les appuis et la portée aux pièces existantes. Vérifier les deux orientations, les accessoires asymétriques et les contacts à l’image avec les sept jeunes.

Compilations locales Debug du 29/12 avec `tests/Dialogue.targets` et standard réussies, zéro erreur et zéro avertissement. Tests et import Godot, captures, contrôle visuel et parcours réels à exécuter par l’utilisateur. Compléter les deux colonnes du journal séparément selon les résultats datés reçus.

[Registre et raccords par scène](../../interactions.md) · [États préparés](../../../tests/OpeningFixture.cs) · [Contrôle des gestes](../../../tests/YardAnimation.gd).

### Historique de l’accord

24/12/2026 · Accord humain recueilli par Bob. Implémentation locale des étapes 1–6 partiellement présente; couverture de contrôle incomplète. Première suite : compléter la préparation des transferts et des événements EXT, puis transmettre les commandes à l’utilisateur. Parcours, build/import, revue et contrôles visuels restent à consigner selon leurs résultats réels.
