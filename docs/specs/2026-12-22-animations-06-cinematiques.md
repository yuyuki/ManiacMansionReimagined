# Spécification 06 — Cinématiques et fins

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée selon les dépendances |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? » |
| Dépendances | 01, 02, 04 et 05 validées ; 03 pour gestes utilisés |
| État | 0/6 tâches terminées ; tests à exécuter par l’utilisateur |
| Prochaine tâche | 06.1 après satisfaction des dépendances |
| Reprise | [Point d’entrée commun](archives/2026-12-22-animations-01-architecture.md) |

## Contexte

game/assets/Intro/ contient trois versions MP4, meteor.png, moon.png, tree 01–05.png et prompt.md. room23.txt mentionne une trajectoire d'impact. Aucun déclencheur moderne confirmé. Les comportements suivants sont des propositions de conception, à valider.

## 1. Fonctionnement

- Séquences orchestrées par une chronologie Godot ou vidéo selon le média retenu ; courtes actions synchronisées par marqueurs, effets métier validés en dehors du rendu. Contrôle du joueur suspendu pendant les segments non interactifs et restauré sur sortie prévue.
- Proposition de saut : passer à l'état final prévu, sans reproduire les récompenses ; annulation technique libère pistes/audio/entrées. Pas de séquence canonique inventée : les variantes narratives et déclencheurs sont à valider avant écriture.
- FR/EN distincts pour textes et sous-titres, sources préservées, effets visuels et sonores originaux. Accessible à vitesse réelle, éviter flashes agressifs.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Chute de météorite | Démo F6 / scénario ciblé | Séquence d'ouverture originale ou média local autorisé validé ; transition vers jeu à état initial déterministe. |
| Radiations et explosion du manoir | Démo F6 / scénario ciblé | Effets lisibles, lumière/son cohérents, résultat de scénario unique ; reprise ou passage direct mène au même état. |
| Edsel et police spatiale | Démo F6 / scénario ciblé | Entrées/sorties lisibles, trajectoires et plans originaux ; synchronisation acteurs/objets. |
| Fins et parcours de sortie | Démo F6 / scénario ciblé | Sélection d'une fin selon état métier, textes FR/EN, fin unique, commandes restaurées ou écran terminal ; tests de répétition et saut. |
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

- [ ] **06.1 — Chute de météorite** — R2D2 ; après approbation et dépendances.
  - Fichiers : `game/assets/Intro/, game/scripts/Animations/, game/scenes/`.
  - Acceptation : Séquence d'ouverture originale ou média local autorisé validé ; transition vers jeu à état initial déterministe.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **06.2 — Radiations et explosion du manoir** — R2D2 ; après 06.1.
  - Fichiers : `game/assets/, game/scenes/, game/scripts/Application/`.
  - Acceptation : Effets lisibles, lumière/son cohérents, résultat de scénario unique ; reprise ou passage direct mène au même état.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **06.3 — Edsel et police spatiale** — R2D2 ; après 06.2.
  - Fichiers : `game/assets/, game/scenes/, game/scripts/Animations/`.
  - Acceptation : Entrées/sorties lisibles, trajectoires et plans originaux ; synchronisation acteurs/objets.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **06.4 — Fins et parcours de sortie** — R2D2 ; après 06.3.
  - Fichiers : `game/scripts/Application/, game/scenes/, game/assets/`.
  - Acceptation : Sélection d'une fin selon état métier, textes FR/EN, fin unique, commandes restaurées ou écran terminal ; tests de répétition et saut.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **06.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [ ] **06.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture seulement après revue et validation des critères.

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
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 06.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; attendre les dépendances avant 06.1 |
