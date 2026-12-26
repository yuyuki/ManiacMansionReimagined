# Spécification 04 — Variantes et situations particulières

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée selon les dépendances |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? » |
| Dépendances | 01 à 03 validées et vérifiées |
| État | 0/6 tâches terminées ; tests à exécuter par l’utilisateur |
| Prochaine tâche | 04.1 après satisfaction des dépendances |
| Reprise | [Point d’entrée commun](archives/2026-12-22-animations-01-architecture.md) |

## Contexte

sandy_turnaround_contact_v2.png présent ; room2.txt mentionne Sandy et son placement. Les sources exactes des autres situations restent à inventorier. Les comportements suivants sont des propositions de conception, à valider.

## 1. Fonctionnement

- Combinaison : variante de tenue avec pièces réutilisées si dimensions compatibles, maillage spécifique si volume différent. Port : prise à deux mains et posture de charge ; aucune nouvelle démarche de personnage hors périmètre.
- Mort : présentation non graphique, conséquence déclenchée par le scénario. Sandy : poses d'attente et libération selon l'état narratif, pas de nouveau parcours de progression dans cette tranche.
- Hypothèses artistiques : visibilité de l'identité sous combinaison, mode de port et scénarios exacts de mort/libération à confirmer sur sources et validation humaine.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Combinaison | Démo F6 / scénario ciblé | Changement de tenue sur état autorisé, même origine, identité et retour au repos ; test de réentrée. |
| Port de météorite | Démo F6 / scénario ciblé | Charge attachée aux mains, silhouette lisible et posture adaptée ; disparition de la charge seulement au dépôt validé. |
| Mort | Démo F6 / scénario ciblé | Transition finale unique, acteur indisponible après événement métier ; réentrée stable. |
| Sandy | Démo F6 / scénario ciblé | Poses contextuelles captive, libérée et réaction ; alignement avec accessoires et transitions. |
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

- [ ] **04.1 — Combinaison** — R2D2 ; après approbation et dépendances.
  - Fichiers : `game/assets/sprites/references/, tools/sprite/profiles/, game/scripts/Animations/`.
  - Acceptation : Changement de tenue sur état autorisé, même origine, identité et retour au repos ; test de réentrée.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **04.2 — Port de météorite** — R2D2 ; après 04.1.
  - Fichiers : `game/assets/sprites/, game/scripts/Application/`.
  - Acceptation : Charge attachée aux mains, silhouette lisible et posture adaptée ; disparition de la charge seulement au dépôt validé.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **04.3 — Mort** — R2D2 ; après 04.2.
  - Fichiers : `game/assets/sprites/, game/scripts/Application/`.
  - Acceptation : Transition finale unique, acteur indisponible après événement métier ; réentrée stable.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **04.4 — Sandy** — R2D2 ; après 04.3.
  - Fichiers : `game/assets/sprites/references/, game/assets/sprites/sandy/, game/scripts/Animations/`.
  - Acceptation : Poses contextuelles captive, libérée et réaction ; alignement avec accessoires et transitions.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **04.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [ ] **04.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture seulement après revue et validation des critères.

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
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 04.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; attendre les dépendances avant 04.1 |
