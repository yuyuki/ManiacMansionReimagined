# Spécification — La sonnette et la descente d’Ed

| | |
|---|---|
| Source | Demande directe du 26 décembre 2026, vérifier le délai et les sonneries répétées dans l’original, prévoir la création des images nécessaires |
| Statut | Brouillon soumis à validation humaine |
| Approuvé par | En attente du nom, de la date et des choix en fin de document |

## Contexte

Aujourd’hui, Ed commence à ouvrir trois secondes après la sonnerie. Si le joueur insiste, il entend à nouveau la sonnette. L’original utilise ces trois secondes pour **commencer la scène dans la chambre**. Le trajet laisse ensuite le temps de fouiller le jardin, de s’éloigner ou de rappeler Ed. [Visite actuelle](../../game/scripts/Opening.Ed.cs#L55) · [Départ unique](../../game/scripts/Core/Rooms/YardMailbox.cs#L70) · [Registre EXT-04](../interactions.md#ext-04)

## 1. Fonctionnement

### Repères de l’original

Base de calcul de 60 unités par seconde d’après les commentaires des scripts locaux. Les délais ci-dessous s’additionnent aux déplacements, à la lecture et aux éventuelles attentes de disponibilité. Il s’agit d’une analyse des scripts, sans chronométrage en jeu.

| Repère | Ce que voit le joueur | Source |
|---|---|---|
| Contact effectif avec le bouton, t = 0 | Le son part. Ed disponible dans sa chambre commence une visite si la sonnette est active. | [Objet 386](../../Resources/Scripts/C/ObjectScripts.c#L488) |
| t + 3 s | Vue de la chambre 26. À la première réaction, Ed remarque la sonnerie puis se demande si son colis est arrivé en allant vers la porte. Lors d’un départ ultérieur, il s’étonne de devoir redescendre. | [82, mémoire 68](../../Resources/Scripts/C/Scripts.c#L3150) |
| Sortie de la chambre | Attente de 1 s si Ed ouvre sa porte, puis 1,5 s si la scène se déroule normalement. Retour au personnage contrôlé. | [82, porte et fin de scène](../../Resources/Scripts/C/Scripts.c#L3191) |
| Fin de scène + 0, 5, 10, 15 et 20 s | Ed traverse successivement le couloir supérieur 38, l’escalier 12, le couloir 13, le palier 11 et le hall 10. Cinq étapes de 5 s chacune. Le joueur peut agir entre les cinématiques. | [82, pièces et destinations](../../Resources/Scripts/C/Scripts.c#L3229) |
| Fin de scène + 25 s | Retour de la caméra au jardin. Une seconde après le cadrage, ouverture si nécessaire. Ed apparaît au seuil 0,5 s plus tard. | [90, arrivée](../../Resources/Scripts/C/Scripts.c#L3613) |
| Coup supplémentaire pendant le départ | Après 3 s, la caméra suit Ed dans sa pièce du moment. Après 2 s de marche, il répond avec impatience. Retour au jeu à la fin de la réplique. Le passage au script 90 coupe la relance. | [92, réponse](../../Resources/Scripts/C/Scripts.c#L3764) · [Arrêt](../../Resources/Scripts/C/Scripts.c#L3284) |

Porte de chambre fermée, séquence complète, sans blocage, le cumul des attentes fixes jusqu’au début de l’ouverture vaut **3 + 1 + 1,5 + 25 + 1 = 31,5 s**. La durée réelle varie. Après livraison, le [script 106](../../Resources/Scripts/C/Scripts.c#L4595) attend la disponibilité d’Ed avant de lancer le même départ. Les deux déclencheurs partagent ensuite le trajet.

### Contrat de jeu proposé

Le joueur au jardin utilise la commande de sonnette existante. Chaque action validée au contact produit un seul son. Une commande annulée avant le contact reste sans effet. Les clés ci-dessous identifient les répliques automatiques de `game/data/dialogue/weird_ed.json`, accessibles par `EdProfile.Line`. Texte FR/EN fixe, indépendant du modèle local, de l’historique, des options et des faits accessibles au dialogue libre.

| Acteur et condition | Transition et retour visible | Clé et exemple FR / EN |
|---|---|---|
| Jeune au jardin, Ed disponible en 26, première visite | Après 3 s, Ed se tourne, parle, marche vers la sortie en parlant, ouvre et franchit la porte. Mémoriser sa première réaction une fois. | `bellHeard` « Tiens, la sonnette ! » / “Was that the bell?” puis `bellPackage` « Mon colis, peut-être ? » / “Could that be my parcel?” |
| Même action après le retour d’Ed, sonnette encore active | Même départ avec une seule réplique, même si le jeune a changé. | `bellAgain` « Encore ? » / “Again?” |
| Jeune qui ressonne pendant l’attente initiale ou le trajet | Programmer une relance liée à la visite. À +3 s, montrer Ed là où il se trouve alors. À +5 s, si le trajet continue, Ed répond en marchant. Revenir au cadrage du joueur. | `bellComing` « J’arrive, j’arrive ! » / “I’m on my way! Hold on!” |
| Relances rapprochées | Proposition D2. Conserver la première échéance tant qu’une réponse est en cours. Après la réponse, une autre relance reste possible. | Son à chaque contact, une seule `bellComing` par relance traitée |
| Ed au seuil, dehors, occupé hors trajet, en retour ou sonnette désactivée | Son seul. Conserver la visite, son temps restant, la porte, le colis et les inventaires. | Aucune réplique de trajet |
| Livraison automatique | Garder les contrôles de présence et la sonnerie hors champ. En cas de déclenchement simultané, un seul départ. | Même choix de répliques en chambre |

```mermaid
flowchart LR
    A[Actuel · sonnette] --> B[3 s puis ouverture]
    C[Cible · sonnette ou départ de livraison] --> D[3 s puis chambre 26]
    D --> E[38 → 12 → 13 → 11 → 10]
    E --> F[Cadrage jardin puis visite existante]
    E -->|Nouvel appui| G[3 s puis suivi dans la pièce courante]
    G -->|2 s si visite encore en trajet| H[Réplique puis retour au joueur]
    F -->|Fin des relances| I[Annuler tout rappel en attente]
```

Le temps de jeu avance pendant le suivi. Conserver le temps déjà parcouru, y compris si Ed change de pièce entre le coup et la prise de caméra. À échéance commune, l’arrivée prime sur la relance et la scène de chambre prime sur un rappel précoce. Reporter un rappel déjà échu à la fin de la chambre si le trajet continue. Une pause réelle suspend les compteurs. Une accélération s’applique une seule fois.

Pendant les plans intérieurs, suspendre les commandes du joueur et garder sa pièce, son équipe, son cadrage et son inventaire. Au retour, rétablir les contrôles et les déplacements valides. Une scène passée avec Échap rejoint sa fin logique une seule fois. La passer en chambre conserve les cinq étapes. Une nouvelle partie annule les rappels, libère la caméra et réinitialise la première réaction. Conserver ces états lors d’un changement de jeune ou de zone et des restaurations d’état existantes.

### Images à créer et à réutiliser

Les [descriptions des pièces](../../Resources/Scripts/C/RoomScripts.c#L188) et la [chambre 26](../../Resources/Scripts/C/RoomScripts.c#L437) donnent les fonctions des lieux. Les [plans du dépôt](../../Resources/Pictures/) guident les raccords. Les images de pièces disponibles dans ce dossier concernent 1, 4 et 7. Les six intérieurs demandent des **illustrations originales de cinématique**. Produire une vue par lieu, décor et personnage sur des couches séparées. La chambre sert au départ, les cinq autres vues apparaissent à la demande lors des relances.

| Sortie proposée dans `game/assets/rooms/ed/` | Fonction et contrôles au cadrage de jeu |
|---|---|
| `room_26.png` | Chambre d’Ed, lit, accessoires militaires et cage. Trajet libre jusqu’à la porte. Créer le battant détouré `door_26.png` avec pivot au gond et fond de passage visible. |
| `room_38.png` | Couloir de l’étage supérieur. Départ devant la chambre, marche vers la gauche jusqu’à l’escalier. |
| `room_12.png` | Escalier entre les étages. Descente vers la droite, pieds sur les marches. Premier plan transparent pour la rampe si elle passe devant Ed. |
| `room_13.png` | Grand couloir intermédiaire. Marche vers la gauche, issue et perspective lisibles. |
| `room_11.png` | Palier du grand escalier. Descente vers le premier plan, raccord avec le hall. |
| `room_10.png` | Hall d’entrée. Approche de la porte côté intérieur vers la gauche, cohérence avec la lumière et le seuil du jardin. |

Créer les caches de premier plan nécessaires en PNG RGBA alignés sur le fond. Prévoir un cadre utile de 1900 × 1024, conforme à [project.godot](../../game/project.godot#L20), avec marge pour le suivi si nécessaire. Garder lisibles les pieds, la tête, les sous-titres et le sens des déplacements. Aucun texte incrusté, numéro de pièce, interface ou Ed peint dans le fond. Utiliser une composition originale cohérente avec les décors livrés. Vérifier les ouvertures et les parcours à partir des objets, des plans et des coordonnées du script 82 avant peinture. Les coordonnées SCUMM servent de repères de trajet.

Réemployer le [jardin](../../game/assets/rooms/room_01.png), sa porte animée, la sonnette, le [rig d’Ed](../../game/assets/sprites/weird_ed/weird_ed.tscn) et ses [sources](../../game/assets/sprites/references/weird_ed_sources/README.md). Inventorier ses orientations et clips utilisables. Réserver toute pièce complémentaire à un manque visible démontré, par exemple un masque de main au contact du battant. Contrôler le raccord repos, marche, appui, passage, retour au repos, les asymétries, l’ombre et les occultations. Pour la parole, garantir la lecture même si seule la pose de repos est disponible. [Contrat commun](../architecture.md#contrat-commun-des-animations)

À la réalisation, produire une planche des six cadrages avec Ed à l’échelle puis les fonds et calques séparés. Conserver les sources de travail hors du jeu et livrer uniquement les dérivés utiles sous `game/assets/`. Tracer dans `docs/sonnette-ed-images.md` la provenance, les droits connus, les références autorisées, les outils et versions, paramètres, étapes de fabrication, prompt et graine si disponibles, sorties, dimensions, pivots, zones de marche et scène consommatrice. Vérifier chaque import Godot, la casse des chemins, les UID, la réouverture et l’export Windows. Garder `Resources/` intact.

## 2. Critères de réussite

| Vérification | Méthode et résultat attendu |
|---|---|
| A · Premier appel | Horloge contrôlée à 30 et 60 images/s. À 2,99 s, jardin. À 3 s, chambre et deux répliques successives. Après la chambre, journaliser les cinq pièces toutes les 5 s. Porte fermée, ouverture à +26 s après la scène selon D1, tolérance d’une image. |
| B · Relance | Sonner 3 s après la sortie de chambre. À +3 s de la relance, voir l’escalier 12 puis entendre ou lire Ed à +5 s. Comparer à un trajet témoin, même échéance d’arrivée, une seule ouverture. |
| C · Limites | Resonner avant la chambre, en rafale, puis à 4 s et à 1 s de la fin du trajet sur des parcours distincts. Vérifier D2, interruption du plan en cours et absence de texte tardif. Resonner au seuil et après le retour selon D3. |
| D · Six vues | Captures de la chambre et des cinq relances réparties sur cinq visites de test. Vérifier plans, échelle, transparence, porte, rampes, appuis, suivi et retour exact au joueur. Aucun écran vide au changement de vue. |
| E · Horloges et interruptions | Répéter avec pause, vitesse modifiée, Échap, changement de jeune, retour à la clôture, redémarrage en plein rappel et reprise d’état. Vérifier temps restant, contrôle rendu, caméra, son et acteur uniques. |
| F · Livraison et dialogue | Départ manuel puis automatique, colis présent ou pris entre-temps. Vérifier une seule récupération, timbres conservés, serrure et clé cohérentes. Tester avertissement, farce, colis et conversation au seuil en FR et EN. Aucune réplique de cinématique proposée dans le panneau ou transmise comme fait au modèle. |

## 3. Éléments à préserver

Conserver le son au geste, les échéances de livraison, les interactions pendant la descente, le contrôle du colis à la prise, la visite extérieure et les conditions du dialogue déjà en chantier. Respecter les changements locaux existants. La fenêtre actuelle de 12 s au jardin commence après la sortie. La durée du trajet en est indépendante.

## Hors périmètre

Exploration jouable des six pièces, rencontres intérieures avec les jeunes, scénario de la faim, nouvelles énigmes, doublage, modification du modèle de dialogue et refonte du retour d’Ed. Les réactions à l’arrivée suivent le parcours du projet.

## Hypothèses et limites

La cadence des scripts fournit une référence reproductible. La vitesse de lecture et les attentes liées aux personnages peuvent allonger une partie originale. Les scripts ne tranchent pas à eux seuls le traitement des relances concurrentes par l’interpréteur. Le verrou après colis diffère de la disponibilité actuelle après retour. Les décisions D1 à D3 tranchent ces écarts.

## Organisation du travail local

| Ordre | Tâche | Agent | Fichiers attribués | Dépendances |
|---|---|---|---|---|
| 1 | Horloge, motifs et mémoire | R2D2 | `game/scripts/Core/Rooms/YardMailbox.cs`, `YardEntrance.cs`, `tests/NpcDialogue.cs`, `tests/NpcDialogue.ps1` | Accord D1–D3 |
| 2 | Création des images | R2D2 | `game/assets/rooms/ed/`, `docs/sonnette-ed-images.md` | Accord sur les vues, préparables en parallèle de 1 |
| 3 | Mise en scène et textes | R2D2 | `game/scripts/Opening.Ed.cs`, `Opening.cs`, `game/scenes/opening.tscn`, `game/data/dialogue/weird_ed.json`, `tests/Opening.gd` | 1 et 2 |
| 4 | Parcours et registre | R2D2 | `tests/Opening.md`, `docs/interactions.md` | 3 et retours utilisateur pour les résultats |

### Contrat partagé

Le jeu distingue départ, relance et son seul. Une visite détient sa phase, le temps restant, la pièce courante, le rappel éventuel et l’identité de la visite. La mémoire de première réaction dure toute la partie. Le rendu affiche l’état du jeu et rend la caméra. Conserver les contrats de livraison et d’inventaire ainsi que les instantanés existants. Les marqueurs visuels synchronisent le geste avec l’effet unique, y compris lors d’une interruption.

1. Lire `docs/specs/2026-12-26-sonnette-ed.md`. Écrire les tests A–C et E sur une horloge simulée et les deux sources de départ. Le départ actuel à 3 s et l’absence de rappel font échouer A et B. Couvrir les changements de pièce pendant une relance.
2. Lire `docs/specs/2026-12-26-sonnette-ed.md`. Vérifier les ressources puis créer les vues et découpes du tableau. Contrôler les six imports et les compositions de D, aujourd’hui absents.
3. Lire `docs/specs/2026-12-26-sonnette-ed.md`. Raccorder le suivi, les répliques et l’ouverture extérieure. Remplacer les attentes de [30 s après l’appel](../../tests/Opening.gd#L291) et de [14 s après la préparation de la livraison](../../tests/Opening.gd#L336) par des attentes bornées sur les phases attendues. Ajouter des assertions temporelles indépendantes et des captures pour A–F. Vérifier les deux langues et les annulations.
4. Lire `docs/specs/2026-12-26-sonnette-ed.md`. Documenter les commandes, les étapes visibles et les résultats effectivement communiqués. Actualiser EXT-04 avec le trajet et les relances.

### Vérification après réalisation

Compilation locale autorisée. Tests et inspection visuelle **à exécuter par l’utilisateur** depuis la racine, PowerShell 7.4+, .NET 10 et Godot .NET 4.8. Les options de scénario ci-dessous existent déjà, leurs assertions seront complétées au lot 3.

```powershell
dotnet build game/ManiacMansionReimagined.csproj
./tests/NpcDialogue.ps1
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard --ed
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 60 --path game --script ../tests/Opening.gd -- --yard --ed --skip --delivery
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --mailbox
```

En F5, vérifier la première visite, une relance en escalier, puis une visite après retour. En F6, ouvrir la scène d’ouverture et contrôler les raccords et les sous-titres dans les deux langues. Attendre la sortie sans erreur et la validation visuelle A–F avant de consigner le résultat.

### Décisions requises avant la mise en œuvre

1. **D1 · Durée.** Retenir les cinq étapes de 5 s et les attentes de l’original, ou raccourcir le trajet pour le jardin actuel ? Recommandation au §1, durée originale et six vues.
2. **D2 · Sonneries rapprochées.** Conserver la première relance en attente ou repartir du dernier coup ? Recommandation au §1, première relance conservée afin qu’Ed réponde même si le joueur insiste.
3. **D3 · Après le colis.** Quand Ed récupère le colis ou le reçoit, ignorer ensuite les appels comme dans [87](../../Resources/Scripts/C/Scripts.c#L3512) et [90](../../Resources/Scripts/C/Scripts.c#L3651), ou conserver les visites du projet ? Recommandation au §1, conserver les visites pour garder le dialogue accessible. Avant le colis, tout nouveau départ après retour utilise `bellAgain`.

Approbation explicite requise. Consigner les réponses dans le contrat partagé avec auteur et date avant réalisation.
