# Spécification 05 — Animations du décor

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée selon les dépendances |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? » |
| Dépendances | 01 et 03 validées ; 04 si acteur en situation particulière |
| État | 0/6 tâches terminées ; tests à exécuter par l’utilisateur |
| Prochaine tâche | 05.1 après satisfaction des dépendances |
| Reprise | [Point d’entrée commun](archives/2026-12-22-animations-01-architecture.md) |

## Contexte

room23.txt contient des interactions texte du télescope ; room25.txt cite le hamster ; room11.txt cite le jeu vidéo. Resources/Sprites/ et Sounds/ à identifier par action ; game/assets/rooms dispose de room_01, 04, 07. Les comportements suivants sont des propositions de conception, à valider.

## 1. Fonctionnement

- Un état métier stable pilote chaque décor ; clips de transition entre états, boucles d'ambiance séparées. Porte bloquée : feedback FR/EN sans changement de traversabilité. Passage : transfert unique après seuil. Plante : croissance par étapes, mastication déclenchée par action autorisée, rot en fin ; piscine : surface et niveau synchrones. Télescope : orientation et butées ; vitres : intacte/état modifié selon règle validée.
- Hamster : comportement visuel original et états définis par règles approuvées ; TV et arcade : animation d'écran originale, aucun jeu externe reproduit. Les effets ne créent pas de nouvelles énigmes.
- Critères artistiques : absence de saut de pivot, décor et points d'interaction stables après resize, pas de boucle sonore résiduelle en sortie.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Portes, garage, passages | Démo F6 / scénario ciblé | Ouvert/fermé, verrouillage, seuil traversable seulement après ouverture ; inversion et répétition cohérentes. |
| Plante : croissance, mastication, rot | Démo F6 / scénario ciblé | Étapes visuelles distinctes, bouche et effets synchronisés, croissance persistante si règle validée. |
| Piscine, télescope, vitres | Démo F6 / scénario ciblé | Niveau de piscine, orientation télescope, état des vitres ancrés au décor ; réentrée identique. |
| Hamster, TV et arcade | Démo F6 / scénario ciblé | Hamster visible selon état et animation, écran TV/arcade activable avec boucle et arrêt ; son isolé. |
| Interruption et reprise | Deux instances, annulation avant/après contact si applicable, sortie/réentrée | Pas de fuite d’état ou de son ; effet unique, retour stable |
| Régression | Contrôles de profil et de déplacement | Étalon Bernard préservé, appuis et orientation conformes, clic et redimensionnement corrects |

## 3. Éléments à préserver

- Sources `Resources/`, références validées et profils actuels. Aucune modification irréversible des originaux.
- F5 et déplacement de Bernard, coordonnées de pièce, clés FR/EN, projet Godot unique. Les dérivés restent régénérables.

## Hors périmètre

- Démarches des autres personnages, animations des tentacules, nouvelles énigmes ou publication.
- Reproduction exacte d’assets ou de séquences externes. Utiliser des créations originales et références autorisées du projet.

## Hypothèses et questions

- Inventaire des pièces requis avant production : provenance, droits connus, chemins exacts, variantes, ancrages, durée, marqueur, boucle et état. Les sources historiques ne constituent pas une identification vérifiée de chaque sprite.
- Décision humaine requise sur les propositions de fonctionnement et références manquantes ; enregistrer la réponse ici. Si un déclencheur narratif ou une pose ne se déduit pas d’une source autorisée, soumettre le choix précis avant la tâche dépendante.

## Organisation : flux de travail local

Contrat partagé : appliquer [01](archives/2026-12-22-animations-01-architecture.md). Les fichiers ci-dessous définissent la responsabilité envisagée ; identifier les chemins exacts des nouveaux fichiers avant écriture. R2D2 seul sur le code et les médias, James en lecture seule, Doc sur guides concernés. Lire cette spec et l’accord daté à chaque reprise.

- [ ] **05.1 — Portes, garage, passages** — R2D2 ; après approbation et dépendances.
  - Fichiers : `game/assets/rooms/, game/scripts/Rooms/, game/scripts/Application/`.
  - Acceptation : Ouvert/fermé, verrouillage, seuil traversable seulement après ouverture ; inversion et répétition cohérentes.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **05.2 — Plante : croissance, mastication, rot** — R2D2 ; après 05.1.
  - Fichiers : `game/assets/rooms/, game/scripts/Animations/`.
  - Acceptation : Étapes visuelles distinctes, bouche et effets synchronisés, croissance persistante si règle validée.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **05.3 — Piscine, télescope, vitres** — R2D2 ; après 05.2.
  - Fichiers : `game/assets/rooms/, game/scripts/Rooms/`.
  - Acceptation : Niveau de piscine, orientation télescope, état des vitres ancrés au décor ; réentrée identique.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **05.4 — Hamster, TV et arcade** — R2D2 ; après 05.3.
  - Fichiers : `game/assets/rooms/, game/scripts/Animations/`.
  - Acceptation : Hamster visible selon état et animation, écran TV/arcade activable avec boucle et arrêt ; son isolé.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **05.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [ ] **05.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture seulement après revue et validation des critères.

## Vérification utilisateur

Depuis la racine, PowerShell 7.4+, .NET 10, Godot 4.8 .NET, Python 3.12, Pillow 12.2, Node.js 24 et carte graphique. Fermer le jeu et l’éditeur avant import. R2D2 prépare les nouveaux scénarios dans `tests/` et transmet les commandes précises des démonstrations ajoutées.

```powershell
pwsh -NoProfile -File ./tests/RoomMovement.ps1
dotnet build ./game/ManiacMansionReimagined.csproj
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --quit-after 5
python tools/sprite/check.py bernard
python tools/sprite/check.py dave
python tools/sprite/check.py jeff
python tools/sprite/check.py razor
```

Attendus : code retour 0, contrôles OK, aucune erreur moteur, étalon Bernard préservé. F6 sur `game/assets/sprites/<id>/demo.tscn`, deux boucles dans chaque sens, contacts 1/13, passages 7/19, retour au repos, asymétries, appuis ; F5 clic, inversion et resize. Exécuter les contrôles nouveaux préparés par R2D2 pour les lignes du tableau. Arrêter à la première erreur, transmettre commande, sortie, cas et capture. Aucun résultat de test acquis à ce stade.

## Journal de reprise

| Date | Tâche | État, fichiers, preuve, blocage et suite |
|---|---|---|
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 05.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; attendre les dépendances avant 05.1 |
