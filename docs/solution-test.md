# Solution de test

Guide de parcours pour vérifier les scènes actuellement jouables. Il décrit les actions, les résultats attendus et les limites du remake. La [solution complète du forum](https://www.jeuxvideo.com/forums/1-9578-685740-1-0-1-0-0.htm) concerne *Maniac Mansion Deluxe* ; ses codes, objets et énigmes ne sont pas tous implémentés ici.

## Portée actuelle

Le parcours testable couvre la sélection, l’introduction, la clôture, le jardin, la livraison d’Ed et le hall (pièce 10). Les pièces suivantes ne constituent pas encore une aventure complète : ne pas considérer l’absence d’une énigme plus tardive comme un échec de ce parcours.

Références détaillées : [interactions extérieures](interactions.md#exterieurs), [scénarios de la sonnette et d’Ed](../tests/Opening.md#sonnette-et-descente-ded), [spécification du hall](specs/2026-12-29-hall.md), [inventaire des décors et interactions](decors-interactions.md).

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
3. Franchir la sortie vers le jardin, puis revenir à la clôture.
4. Lire le panneau à nouveau et examiner les cibles visibles.

**Réussite :** déplacement du seul personnage actif, avertissement localisé, retour au bon lieu et aucune mutation de l’inventaire lors d’une lecture.

### 3. Jardin, porte et sonnette

1. Essayer la porte fermée sans clé : le personnage reste dehors.
2. Soulever le tapis, prendre la clé et déverrouiller la porte. La clé reste dans le sac ; la serrure reste déverrouillée après fermeture.
3. Faire entrer puis sortir les personnages un par un. Vérifier l’état commun de la porte et les positions sauvegardées.
4. Sonner. Le bouton s’anime et revient au repos ; attendre la scène d’Ed.
5. Si le test inclut la livraison, déclencher l’événement demandé, récupérer le colis, l’examiner, le retourner et détacher les timbres disponibles. Refaire une prise pour vérifier qu’il n’y a pas de doublon.
6. Faire sonner pendant l’attente et pendant le trajet d’Ed, puis appuyer sur Échap pendant le suivi. Contrôler que le joueur reprend la main et que l’arrivée d’Ed garde son échéance.

**Réussite :** refus sans clé, porte persistante, inventaires individuels, livraison unique, réactions cohérentes d’Ed et reprise de contrôle sans décaler son trajet. Les délais et cas préparés sont dans [Opening.md](../tests/Opening.md#sonnette-et-descente-ded).

### 4. Hall (pièce 10)

1. Entrer depuis le jardin porte ouverte ; refaire porte fermée et confirmer le refus.
2. Examiner l’horloge, les vases, les plantes, la tache, l’escalier, les portes et les deux gargouilles.
3. Pousser ou tirer la gargouille mobile. Pendant qu’un personnage la maintient, en sélectionner un autre et franchir la porte sans poignée. Relâcher, puis marcher : la porte doit se refermer.
4. Ouvrir et fermer les accès cuisine et salon. Tenter le sous-sol : l’accès reste bloqué dans ce périmètre.
5. Revenir au jardin, changer de personnage, sauvegarder et charger. Refaire le parcours.

**Réussite :** état partagé des portes, maintien de la gargouille malgré le changement de personnage, fermeture au relâchement ou au déplacement, retour au jardin et restauration des lieux, positions, inventaires et états.

## Vérifications transversales

- Rejouer les étapes en français et en anglais.
- Contrôler chaque action avec chacun des trois personnages ; aucun inventaire ni position ne doit être transféré par erreur.
- Tester clics répétés, cible indisponible, Échap, changement de personnage, sauvegarde puis chargement.
- Lancer directement la scène du hall avec F6. Vérifier aussi F5, qui doit conserver le parcours depuis l’introduction.
- Distinguer une réplique ou animation attendue d’un effet d’état : refus, objets pris une fois, porte, progression d’Ed et personnage actif.

## Repère pour la solution historique complète

La [solution du forum](https://www.jeuxvideo.com/forums/1-9578-685740-1-0-1-0-0.htm) décrit la route suivante. Ce résumé sert de carte pour les tests futurs ; chaque étape ci-dessous reste hors du parcours attendu tant que la pièce et ses interactions ne sont pas jouables.

| Étape de la version du forum | But et dépendances à contrôler quand la scène sera implémentée |
|---|---|
| Jardin puis cuisine | Clé sous le paillasson, entrée au manoir, objets de cuisine et de la réserve ; éviter Edna. |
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
