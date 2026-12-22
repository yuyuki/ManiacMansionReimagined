# Spécification 02 — Orientations et expressions

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée selon les dépendances |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? » |
| Dépendances | 01 architecture validée et vérifiée |
| État | 0/6 tâches terminées ; tests à exécuter par l’utilisateur |
| Prochaine tâche | 02.1 après satisfaction des dépendances |
| Reprise | [Point d’entrée commun](2026-12-22-animations-01-architecture.md) |

## Contexte

Références disponibles : bernard_turnaround_concept_v3.png, dave_turnaround_contact_v1.png, jeff_turnaround_contact_v1.png, razor_turnaround_contact_v4.png. Les profils existants produisent repos/marche de profil ; aucun clip nouveau confirmé. Les comportements suivants sont des propositions de conception, à valider.

## 1. Fonctionnement

- Face/dos : repos et gestes sur place ; déplacement latéral actuel gardé. Profil gauche par miroir avec variantes si asymétrie (poche de Jeff, tête de Razor).
- Parole : synchronisation début/fin, alternance de bouche simple, aucune dépendance à une synthèse vocale. Surprise : recul du buste et ouverture du visage ; peur : posture contractée et expression, pas d'effet sur les règles. Choix artistiques originaux soumis à revue.
- Réutiliser les pièces et vues existantes ; demander seulement silhouette, détail de main, face cachée ou expression impossible à déduire. Aucun cycle de marche complet demandé.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Préparer orientations à partir des modèles | Démo F6 / scénario ciblé | Face, dos, deux profils : même identité, échelle et origine au sol ; asymétries correctes. |
| Repos et clignements | Démo F6 / scénario ciblé | Pieds stables, clignement bref sans redémarrage du repos ; dos sans yeux visibles. |
| Parole, peur et surprise | Démo F6 / scénario ciblé | Parole démarre/s'arrête avec dialogue ; peur et surprise lisibles, retour au repos, interruption testée. |
| Qualité sur les quatre profils existants | Démo F6 / scénario ciblé | Adapter Dave, Jeff et Razor aux références utiles, contrôler les deux côtés et les transitions ; marche actuelle inchangée. |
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

Contrat partagé : appliquer [01](2026-12-22-animations-01-architecture.md). Les fichiers ci-dessous définissent la responsabilité envisagée ; identifier les chemins exacts des nouveaux fichiers avant écriture. R2D2 seul sur le code et les médias, James en lecture seule, Doc sur guides concernés. Lire cette spec et l’accord daté à chaque reprise.

- [ ] **02.1 — Préparer orientations à partir des modèles** — R2D2 ; après approbation et dépendances.
  - Fichiers : `game/assets/sprites/references/bernard_sources/, tools/sprite/profiles/bernard.json`.
  - Acceptation : Face, dos, deux profils : même identité, échelle et origine au sol ; asymétries correctes.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **02.2 — Repos et clignements** — R2D2 ; après 02.1.
  - Fichiers : `tools/sprite/, game/assets/sprites/bernard/`.
  - Acceptation : Pieds stables, clignement bref sans redémarrage du repos ; dos sans yeux visibles.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **02.3 — Parole, peur et surprise** — R2D2 ; après 02.2.
  - Fichiers : `game/assets/sprites/bernard/, game/scripts/Animations/`.
  - Acceptation : Parole démarre/s'arrête avec dialogue ; peur et surprise lisibles, retour au repos, interruption testée.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **02.4 — Qualité sur les quatre profils existants** — R2D2 ; après 02.3.
  - Fichiers : `tools/sprite/profiles/, game/assets/sprites/`.
  - Acceptation : Adapter Dave, Jeff et Razor aux références utiles, contrôler les deux côtés et les transitions ; marche actuelle inchangée.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **02.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [ ] **02.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture seulement après revue et validation des critères.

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
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 02.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; attendre les dépendances avant 02.1 |

