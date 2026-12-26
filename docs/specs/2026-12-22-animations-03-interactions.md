# Spécification 03 — Interactions des personnages

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée selon les dépendances |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? » |
| Dépendances | 01 et 02 validées et vérifiées |
| État | 0/6 tâches terminées ; tests à exécuter par l’utilisateur |
| Prochaine tâche | 03.1 après satisfaction des dépendances |
| Reprise | [Point d’entrée commun](archives/2026-12-22-animations-01-architecture.md) |

## Contexte

Sources locales : Resources/Scripts/Txt/ (scripts historiques), Resources/Sprites/ (BMP numérotés). Aucun atlas d'interaction identifié à ce stade. Les comportements suivants sont des propositions de conception, à valider.

## 1. Fonctionnement

- Chaque action utilise approche → alignement → geste → contact → récupération. Cible, main, point de contact et conditions fournis par la scène ; effet métier validé par le cas d'usage.
- Donner exige destinataire éligible et objet possédé ; prendre/ramasser exige cible disponible ; pousser/tirer exige cible mobile et espace libre ; échelle exige accès ; piano exige siège et instrument disponibles. En cas de refus, retour localisé FR/EN et état inchangé.
- Après contact validé, interruption conserve l'effet unique ; avant contact, annulation sans effet. Tester double clic, changement de personnage, sortie de scène. Aucune énigme nouvelle implicite.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Ramasser, tendre le bras, prendre et donner | Démo F6 / scénario ciblé | Main atteint cible ; transfert unique au marqueur de contact ; refus sans mutation. |
| Pousser et tirer | Démo F6 / scénario ciblé | Contact des mains, appuis opposés puis déplacement synchronisé de la cible si autorisé. |
| Échelle | Démo F6 / scénario ciblé | Alternance mains/pieds, ancrages aux barreaux, entrée et sortie stables ; trajet vertical limité à l'échelle. |
| Piano | Démo F6 / scénario ciblé | Approche, assise/ancrage, mains au clavier, fin et retour debout ; son démarré/arrêté avec action. |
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

- [ ] **03.1 — Ramasser, tendre le bras, prendre et donner** — R2D2 ; après approbation et dépendances.
  - Fichiers : `game/scripts/Application/, game/scripts/Animations/, game/assets/sprites/`.
  - Acceptation : Main atteint cible ; transfert unique au marqueur de contact ; refus sans mutation.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **03.2 — Pousser et tirer** — R2D2 ; après 03.1.
  - Fichiers : `game/scripts/Application/, game/assets/sprites/`.
  - Acceptation : Contact des mains, appuis opposés puis déplacement synchronisé de la cible si autorisé.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **03.3 — Échelle** — R2D2 ; après 03.2.
  - Fichiers : `game/scripts/Application/, game/scripts/Rooms/, game/assets/sprites/`.
  - Acceptation : Alternance mains/pieds, ancrages aux barreaux, entrée et sortie stables ; trajet vertical limité à l'échelle.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **03.4 — Piano** — R2D2 ; après 03.3.
  - Fichiers : `game/assets/sprites/, game/scripts/Animations/`.
  - Acceptation : Approche, assise/ancrage, mains au clavier, fin et retour debout ; son démarré/arrêté avec action.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [ ] **03.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [ ] **03.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture seulement après revue et validation des critères.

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
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 03.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; attendre les dépendances avant 03.1 |
