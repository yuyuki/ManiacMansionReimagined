# Spécification 01 — architecture commune

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée selon les dépendances |
| Approbation | Utilisateur, 22 décembre 2026 : « oui » à « Valides-tu les six specs pour commencer le développement ? » |
| Dépendances | Aucune |
| État | 6/6 tâches terminées ; spec clôturée |
| Prochaine tâche | PR 01 — inclure les six specs approuvées et l’architecture commune |
| Reprise | [Point d’entrée commun](2026-12-22-animations-01-architecture.md) |

## Contexte

CharacterView exige idle/walk ; RoomView transmet les clics ; MoveCharacter calcule la vitesse en pixels pièce (stride/durée). Le générateur build.mjs construit un Skeleton2D à partir du profil JSON. Les comportements suivants sont des propositions de conception, à valider.

## 1. Fonctionnement

- Contrat proposé : identifiant stable de clip, orientation (face/dos/profil droit/gauche), durée en secondes, boucle, points d'ancrage en pixels pièce, marqueurs nommés, capacités disponibles et comportement de remplacement explicite. Clip optionnel absent → diagnostic et repos sûr, action requise absente → refus avant mutation.
- Choix : AnimationPlayer pour les clips articulés et SpriteFrames pour les séquences image par image ; AnimationTree uniquement si mélange nécessaire. Réutiliser les profils, séparer présentation et règles ; aucun événement de clip ne décide seul d'une récompense. Déplacement horizontal existant conservé.
- État par instance, priorité proposée terminal > cinématique > action > marche > repos ; parole/clignement superposés uniquement si pistes compatibles, interruption contrôlée et restauration de l'état stable. Contrats testables en C# pur lorsque possible. Pas de dépendance tierce ; profiler avant optimisation.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Inventorier et fixer le contrat commun | Démo F6 / scénario ciblé | Contrat décrit ci-dessous ; compatibilité profils existants. |
| Adapter le lecteur par instance | Démo F6 / scénario ciblé | Lecture de clips, orientation, priorité, annulation et retour au repos ; deux instances isolées. |
| Adapter le pipeline de génération | Démo F6 / scénario ciblé | Profils existants reconstruits sans changement de rendu attendu ; validation des données et diagnostics. |
| Aligner consignes et documentation | Démo F6 / scénario ciblé | Diff proposé et approuvé pour toute modification d'instructions ; même contrat et mêmes règles de poses/contrôles partout. |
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

- [x] **01.1 — Inventorier et fixer le contrat commun** — R2D2 ; après approbation et dépendances.
  - Fichiers : `tools/sprite/profiles/, game/scripts/Animations/ (cible), docs/architecture.md`.
  - Acceptation : Contrat décrit ci-dessous ; compatibilité profils existants.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [x] **01.2 — Adapter le lecteur par instance** — R2D2 ; après 01.1.
  - Fichiers : `game/scripts/Characters/CharacterView.cs, game/scripts/Animations/`.
  - Acceptation : Lecture de clips, orientation, priorité, annulation et retour au repos ; deux instances isolées.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [x] **01.3 — Adapter le pipeline de génération** — R2D2 ; après 01.2.
  - Fichiers : `tools/sprite/build.mjs, tools/sprite/prepare_parts.py, tools/sprite/check.py`.
  - Acceptation : Profils existants reconstruits sans changement de rendu attendu ; validation des données et diagnostics.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [x] **01.4 — Aligner consignes et documentation** — R2D2 ; après 01.3.
  - Fichiers : `AGENTS.md, .agents/skills/sprite/SKILL.md, .agents/skills/game-animation/SKILL.md, .agents/skills/asset-pipeline/SKILL.md, .agents/skills/testing/SKILL.md, tools/sprite/README.md, docs/architecture.md, docs/agents/roles.md`.
  - Acceptation : Diff proposé et approuvé pour toute modification d'instructions ; même contrat et mêmes règles de poses/contrôles partout.
  - Test à écrire : scénario correspondant à la ligne du tableau ; cas nominal, interruption/refus et répétition si applicable. Préparer démo et contrôles utilisateur, consigner les commandes exactes.
- [x] **01.5 — Revue James** — après réalisation et résultats utilisateur, relire diff et critères. Traiter constats via R2D2, nouveaux résultats utilisateur requis.
- [x] **01.6 — Documentation Doc et clôture Bob** — guides et diagrammes concernés, traçabilité, résultats réels, questions et reprise. Clôture après revue et validation des critères.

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

Attendus : code retour 0, contrôles OK, aucune erreur moteur, étalon Bernard préservé. F6 sur `game/assets/sprites/<id>/demo.tscn`, deux boucles dans chaque sens, contacts 1/13, passages 7/19, retour au repos, asymétries, appuis ; F5 clic, inversion et resize. Exécuter les contrôles nouveaux préparés par R2D2 pour les lignes du tableau. Arrêter à la première erreur, transmettre commande, sortie, cas et capture. Résultats de 01.1 à 01.3 consignés dans le journal ; autres tests en attente.

## Journal de reprise

| Date | Tâche | État, fichiers, preuve, blocage et suite |
|---|---|---|
| 2026-12-22 | Proposition | Spec rédigée ; accord humain attendu ; reprendre 01.1 après décision et dépendances |
| 2026-12-22 | Approbation | Accord humain reçu ; démarrer 01.1 |

## Point d’entrée pour reprise des six specs

Modèle choisi par l’utilisateur : GPT-6.2 Sol pour spécification et développement. Bob transmet ce choix explicitement lors des délégations correspondantes ; si indisponible, demander décision humaine. Développement local. Décision utilisateur du 22 décembre 2026 : créer une PR par spec complète et validée, dès la clôture de la spec 01 puis pour chacune des specs suivantes. La première PR peut inclure les six fichiers de spécifications approuvés. Les PR suivantes couvrent les modifications de mise en œuvre de leur spec respective. Empiler les PR sur la branche de la spec précédente si elle n’est pas encore fusionnée et si cela facilite l’intégration. Fusion et tag restent soumis aux règles de livraison du projet. Ouvrir cette page après interruption, consulter l’état Git et les approbations écrites, puis les journaux liés. Reprendre la première tâche incomplète dont les prérequis sont satisfaits ; ne pas refaire les tâches déjà vérifiées.

| Ordre | Spec | Prérequis | État initial |
|---|---|---|---|
| 1 | [architecture commune](2026-12-22-animations-01-architecture.md) | Aucune | Approuvée ; 6/6 ; clôturée, PR 01 à créer |
| 2 | [Orientations et expressions](../2026-12-22-animations-02-orientations.md) | 01 architecture validée et vérifiée | Approuvée ; 0/6 ; dépendances en attente |
| 3 | [Interactions des personnages](../2026-12-22-animations-03-interactions.md) | 01 et 02 validées et vérifiées | Approuvée ; 0/6 ; dépendances en attente |
| 4 | [Variantes et situations particulières](../2026-12-22-animations-04-situations.md) | 01 à 03 validées et vérifiées | Approuvée ; 0/6 ; dépendances en attente |
| 5 | [Animations du décor](../2026-12-22-animations-05-decor.md) | 01 et 03 validées ; 04 si acteur en situation particulière | Approuvée ; 0/6 ; dépendances en attente |
| 6 | [Cinématiques et fins](../2026-12-22-animations-06-cinematiques.md) | 01, 02, 04 et 05 validées ; 03 pour gestes utilisés | Approuvée ; 0/6 ; dépendances en attente |

**Prochaine action globale :** préparer la PR 01, qui regroupe les six specs approuvées. La documentation, les liens, le diagramme, les commandes et la traçabilité sont cohérents avec les fichiers livrés. L’utilisateur a déclaré les tests et démos de 01.1 à 01.3 réussis ; les sorties détaillées ne sont pas consignées. La revue James est statique et favorable, sans tests rejoués. Aucun changement de code après ces validations. Accord humain explicite sur les six specs reçu et consigné le 22 décembre 2026. Après chaque tâche, inscrire fichiers touchés, décisions, commandes et résultats fournis, blocage éventuel et prochaine tâche ; cocher uniquement après critères vérifiés et mettre à jour le compteur et la prochaine tâche dans la spec ainsi que le tableau global. Si crédits interrompus en cours de tâche, noter travail partiel et reprendre après contrôle du diff. Aucun statut fictif. Aucun dépôt de capture temporaire.

```mermaid
flowchart TD
  A[01 Architecture] --> B[02 Orientations]
  B --> C[03 Interactions]
  C --> D[04 Situations]
  C --> E[05 Décor]
  D --> F[06 Cinématiques]
  E --> F
```

### Alignement des instructions proposé

Faire relire puis approuver les modifications des consignes : AGENTS.md garde le choix de mode, la réutilisation des poses et le point d’entrée pour les reprises ; sprite conserve la fabrication du profil et renvoie au contrat commun pour autres orientations ; game-animation décrit les priorités, marqueurs, supports et retours au repos ; asset-pipeline garde sources et régénération ; testing et roles maintiennent tests exécutés par l’utilisateur pour agents nommés et consignation ; README sprite décrit les contrôles réels et commandes, architecture documente le flux avec Mermaid. Éviter la duplication de contrats dans les guides, corriger la liste des profils à contrôler en incluant Razor quand le générateur commun change. James propose le diff, approbation humaine explicite avant application par acteur autorisé. L’accord sur les specs ne dispense pas de cette approbation du diff d’instructions.


## Inventaire 01.1

Profils JSON dans `tools/sprite/profiles/<id>.json`, sources dans `game/assets/sprites/references/<id>_sources/`, pièces dérivées dans `game/assets/sprites/<id>/parts/`, scène dans `game/assets/sprites/<id>/<id>.tscn`. Provenance ImageGen documentée dans les README des sources ; droits des références externes non vérifiés pour diffusion. Sources fournies conservées pour reconstruction locale.

| Profil | Fichiers source | Variantes | Marche (s) | Repos (s) |
|---|---|---|---:|---:|
| Bernard | `parts.png`, `arm_left_palm_raw.png`, `shoe_left_raw.png` | bras, chaussure et jambe éloignés | 1 | 3 |
| Dave | `parts.png` | tête, jambe éloignée | 0,96 | 3 |
| Jeff | `parts.png`, `inside.png`, `arm_right_open.png`, `legs.png` | bras, jambes intégrées, jambe opposée sans poche | 1,08 | 3 |
| Razor | `parts.png` | tête opposée, bras, jambe éloignée, robe | 0,98 | 3 |

Le contrat C# pur `ClipDefinition` et `ClipCatalog` associe identifiant stable et orientation à un nom de ressource, durée positive, boucle, miroir, ancrages relatifs en pixels pièce et marqueurs nommés en secondes. Les quatre profils existants exposent `idle` et `walk` en boucle, droite et gauche par miroir (variantes asymétriques gérées par le rig), origine `ground` (0,0), aucun marqueur actuellement. La disponibilité se consulte via `Supports`. Face, dos et actions absents. `ClipFallback` distingue repos sûr et refus. Le lecteur de 01.2 appliquera cette politique ; aucune animation de gameplay modifiée à ce stade.

| Date | Tâche | État, fichiers, preuve, blocage et suite |
|---|---|---|
| 2026-12-22 | 01.1 | Inventaire ci-dessus ; `game/scripts/Animations/ClipDefinition.cs`, `tests/AnimationContract.ps1` créés. `dotnet build game/ManiacMansionReimagined.csproj` réussi (0 avertissement, 0 erreur). Test utilisateur en attente : 4 profils, durées, origines, sens, capacités absentes, durée invalide et instance indépendante. Démo F6 existante : deux boucles dans chaque sens, repos et appuis. Reprendre 01.2 après validation 01.1. Aucun résultat de test acquis. |
| 2026-12-22 | 01.1 — reprise Spock (GPT-6.2 Sol) | Constat utilisateur F6 : épaules L de Dave et Jeff trop avancées. Correction de 20 px vers l’arrière dans les profils `tools/sprite/profiles/dave.json` (25 → 5) et `tools/sprite/profiles/jeff.json` (19 → −1) ; scènes correspondantes régénérées. Validation F6 après correction et test contractuel toujours en attente. |
| 2026-12-22 | 01.1 — validation utilisateur | `pwsh -NoProfile -File ./tests/AnimationContract.ps1` : 55 OK, code retour 0. Démonstrations F6 validées par l’utilisateur (« oui tout est passé »), correction des épaules L de Dave et Jeff acceptée. 01.1 terminée ; démarrage de 01.2 autorisé. |
| 2026-12-22 | 01.2 — validation utilisateur | Lecteur par instance dans `game/scripts/Animations/ClipPlayback.cs`, intégration dans `game/scripts/Characters/CharacterView.cs`, démo `game/scripts/Animations/AnimationPlaybackDemo.tscn` et `AnimationPlaybackDemo.cs`. Contrôles `pwsh -NoProfile -File ./tests/AnimationPlayback.ps1`, F6 et `pwsh -NoProfile -File ./tests/RoomMovement.ps1` déclarés réussis par l’utilisateur (« ok pour tout »), sorties détaillées non communiquées. 01.2 terminée, prochaine tâche 01.3. |
| 2026-12-22 | 01.3 — validation utilisateur | Pipeline adapté dans `tools/sprite/build.mjs`, `tools/sprite/prepare_parts.py` et `tools/sprite/check.py`. Test `tests/SpritePipeline.py`, contrôles et rendus des profils Bernard, Dave, Jeff et Razor déclarés réussis par l’utilisateur (« tout est ok »), sorties détaillées non communiquées. 01.3 terminée, prochaine tâche 01.4. |
| 2026-12-22 | 01.4 — proposition | Proposition de mise à jour des consignes et de la documentation préparée par R2D2, relue favorablement par James. Approbation explicite de l’utilisateur requise avant toute modification des fichiers concernés. 01.4 en attente. |
| 2026-12-22 | 01.4 — approbation et réalisation | Approbation explicite de l’utilisateur reçue. R2D2 a appliqué le diff approuvé dans `AGENTS.md`, les skills `sprite`, `game-animation`, `asset-pipeline`, `testing`, `tools/sprite/README.md`, `docs/architecture.md` et `docs/agents/roles.md`. Diff relu, liens vérifiés et `git diff --check` code retour 0. Aucun test requis ni exécuté pour cette mise à jour documentaire. 01.4 terminée, prochaine tâche 01.5. |
| 2026-12-22 | 01.5 — revue finale James | Revue statique favorable du diff et des critères, aucun défaut concret identifié. Validations utilisateur déjà communiquées et consignées : contrat (55 OK, code 0), F6, AnimationPlayback, RoomMovement, SpritePipeline et contrôles/rendus des profils. James n’a rejoué aucun test. 01.5 terminée, prochaine tâche 01.6. |
| 2026-12-22 | 01.6 — clôture Doc/Bob | Vérification des guides, commandes, liens, diagramme Mermaid, périmètre des six specs de la PR 01 et journal. Cohérence confirmée avec les fichiers livrés. Tests 01.1–01.3 déclarés réussis par l’utilisateur, sans sorties détaillées ; revue James statique favorable, aucun test rejoué. Spec 01 clôturée à 6/6 ; prochaine action : PR 01. |
