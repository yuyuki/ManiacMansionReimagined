# Spécification 01bis — Repos et marche du casting bipède

| | |
|---|---|
| Source | Demande directe du 22 décembre 2026, parcours Bob local |
| Décision de périmètre | Utilisateur, 22 décembre 2026 : « ok. vas y » à la proposition de prioriser Dr Fred, Nurse Edna et Weird Ed, puis ajout explicite de Syd et Wendy. Reprendre Bernard ensuite. Tentacules dans une tranche distincte. |
| Approbation | Utilisateur, 22 décembre 2026 : approbation explicite de la spec 01bis et de ses critères détaillés. |
| Statut | Approuvée le 22 décembre 2026 ; mise en œuvre autorisée |
| Dépendances | [01 architecture commune](archives/2026-12-22-animations-01-architecture.md), clôturée, PR #23 fusionnée |
| État | 2/8 tâches terminées ; Fred et Edna validés par l’utilisateur le 22 décembre 2026 |
| Reprise | 01bis.3 à 6 préparées, validation groupée des quatre démos attendue ; reprendre [02 orientations](2026-12-22-animations-02-orientations.md) après clôture |

## Contexte

Les quatre profils livrés sont Bernard, Dave, Jeff et Razor. Dr Fred, Nurse Edna, Weird Ed, Syd, Wendy et Sandy disposent chacun d'une planche de référence avec profil droit et contact. Aucun profil JSON, atlas de pièces ou rig de ces six personnages n'était livré au début de cette tranche. Le générateur commun produit des boucles idle et walk, avec ancrage au sol, miroir et variantes. Les planches de Fred, Syd et Wendy comportent également le profil gauche et son contact.

## 1. Fonctionnement

- Créer les cinq personnages articulés, chacun avec boucle `idle` et `walk` à droite et à gauche, origine au sol et cadence adaptée à ses proportions. Réutiliser `Skeleton2D`, `AnimationPlayer`, le contrat de clips et les démos existants. Échelle et stride mesurés dans les profils ; pas de valeur de vitesse imposée par personnage dans le lecteur.
- Fred : silhouette longiligne, réflecteur frontal, lunettes, peau bleue, blouse longue et pantalon. Préserver le boutonnage asymétrique à gauche (12 boutons rouges d'après la vue de face, bouton noir au col), le côté droit sans cette rangée. Prévoir variante de buste ou vêtement par sens, et déformation de la blouse en fonction des jambes.
- Edna : silhouette trapue, coiffe, lunettes, ceinture et robe longue. Reprendre le principe de robe de Razor si compatible, avec amplitudes, longueur et appuis propres à Edna. Préserver expression, grain de beauté et détail des poignets du modèle.
- Weird Ed : silhouette élancée, lunettes, cheveux noirs, uniforme vert et bottes. Préserver les deux poches, épaulettes, ceinture et raccords entre pantalons et bottes. Prévoir variante de tête si la vue gauche exige de corriger les détails asymétriques visibles.
- Syd : banane blonde asymétrique, lunettes de soleil, veste noire ouverte, tee-shirt et chaussures jaunes. Utiliser les deux profils pour conserver le sens de la mèche, mesurer les épaules et les raccords de manches de la veste.
- Wendy : cheveux bruns bouclés et coiffure asymétrique, boucles d'oreilles bleues, haut rose à manches bouffantes, pantalon foncé et baskets blanches. Respecter les proportions adultes (23 ans) et le volume du buste de V3 ; utiliser les deux profils pour la mèche et contrôler les raccords des manches, de la taille et des chaussures.
- Sandy : adulte (23 ans), cheveux blonds au carré avec barrettes rouges, bandeau vert, ventre visible, short noir et baskets blanches. Préserver le pli du genou nu, la forme du short au bassin et l'angle de la basket pendant le retour libre.
- Repos avec respiration discrète et pieds fixes. Marche à partir des contacts fournis, alternance des membres, transitions et demi-tours sans redémarrage intempestif. Les différences de démarche découlent du modèle et de ses appuis ; validation visuelle par personnage.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Identité et orientations de chaque personnage | Comparer les vues droite/gauche dans F6 à la planche | Morphologie, accessoires et couleurs cohérents ; blouse Fred avec boutons du bon côté et même nombre que de face ; mèches de Syd et Wendy dans le sens des références ; aucun détail asymétrique déplacé par miroir |
| Repos et marche | Démo F6 ; 16 poses idle, 24 walk ; contacts 1/13, passages 7/19, fermeture 24 → 1 | Respiration stable, alternance opposée des bras et jambes, raccords continus, ourlets et bottes cohérents, deux boucles par sens et retour au repos |
| Appuis et cadence | `check.py` et démo en mouvement | Contrôles de silhouette, pivots, profondeur et appuis réussis selon les tolérances existantes ; stride × scale / durée cohérent avec le déplacement |
| Contrat et reproductibilité | Tests pipeline et catalogue | RGBA et scènes reconstruits à l'identique, clips idle/walk disponibles aux deux orientations, durée positive, boucle, origine (0,0), refus des données invalides |
| Régression | Vérification des quatre profils antérieurs, F5 et lecteur | Étalon Bernard préservé, mêmes clips historiques, clic, inversion et redimensionnement corrects, deux instances isolées |

## 3. Éléments à préserver

- Originaux `Resources/`, planches de référence, rig et étalon Bernard, profils Dave/Jeff/Razor, F5 Bernard, contrat commun. Les modifications locales de Bernard 02.1 restent en attente de validation séparée ; les distinguer dans les diffs et les journaux.
- Sources et dérivés traçables : atlas RGBA et variantes retenus, consignes FR/EN, références exactes, paramètres et limites, génération reproductible des pièces et scènes. Droits de diffusion des références historiques encore à vérifier.

## Hors périmètre et hypothèses

- Green/Purple Tentacle (morphologies et appuis spécifiques), autres personnages, expressions, face/dos, interactions, introduction de nouveaux personnages dans les scènes F5, publication.
- Sources existantes : `game/assets/sprites/references/dr_fred_turnaround_contact_v3.png`, `nurse_edna_turnaround_contact_v1.png`, `weird_ed_turnaround_contact_v1.png`, `syd_turnaround_contact_v2.png`, `wendy_turnaround_contact_v3.png`. Elles suffisent pour établir le profil et le contact. Les surfaces cachées nécessaires au découpage sont à préparer à partir de ces modèles. Toute ambiguïté artistique irréductible, notamment sur un accessoire côté gauche, doit être soumise à l’utilisateur avant la tâche dépendante.

## Organisation : flux de travail local

R2D2 seul sur code et médias, GPT-6.2 Sol ; James en lecture seule ; Doc sur guides. Chaque personnage a sa propre validation utilisateur avant de passer au suivant. Les modifications communes restent conditionnées aux besoins du rig et à la compatibilité des profils antérieurs.

Fred d'abord pour la blouse asymétrique et sa variante de sens, Edna ensuite pour réutiliser les principes de déformation du vêtement long, puis Weird Ed, Syd et Wendy pour compléter les profils en pantalon. Les deux derniers réutilisent notamment les variantes de tête de Razor.

| Ordre | Tâche | Agent | Fichiers attribués | Dépendances |
|---|---|---|---|---|
| 1 | Fred, variante de blouse et démo | R2D2 | `tools/sprite/profiles/dr_fred.json`, `game/assets/sprites/references/dr_fred_sources/`, `game/assets/sprites/dr_fred/` | 01, accord sur critères |
| 2 | Edna, robe et démo | R2D2 | `tools/sprite/profiles/nurse_edna.json`, `game/assets/sprites/references/nurse_edna_sources/`, `game/assets/sprites/nurse_edna/` | 1 validée |
| 3 | Weird Ed, bottes et démo | R2D2 | `tools/sprite/profiles/weird_ed.json`, `game/assets/sprites/references/weird_ed_sources/`, `game/assets/sprites/weird_ed/` | 2 validée |
| 4 | Syd, variante de tête et démo | R2D2 | `tools/sprite/profiles/syd.json`, `game/assets/sprites/references/syd_sources/`, `game/assets/sprites/syd/` | 3 validée |
| 5 | Wendy, variante de tête et démo | R2D2 | `tools/sprite/profiles/wendy.json`, `game/assets/sprites/references/wendy_sources/`, `game/assets/sprites/wendy/` | 4 validée |
| 6 | Sandy, short et genou nu | R2D2 | `tools/sprite/profiles/sandy.json`, `game/assets/sprites/references/sandy_sources/`, `game/assets/sprites/sandy/` | 5 validée |
| 7 | Revue statique et corrections | James puis R2D2 | Diff, critères et résultats utilisateur | 6 validée |
| 8 | Guides et clôture | Doc, Bob | `tools/sprite/README.md`, `game/assets/sprites/README.md`, `docs/personnages-v1.md`, specs de reprise | 7 validée |

### Contrat partagé

Conserver les conventions `prepare_parts.py` et `build.mjs`, identifiants ASCII, profils et scènes générées à partir des sources, contrats `idle`/`walk` de [01](archives/2026-12-22-animations-01-architecture.md). R2D2 peut adapter `tools/sprite/{prepare_parts.py,build.mjs,check.py}`, `game/assets/sprites/{skirt.gd,side_texture.gd}` et les tests associés si les vêtements ou variantes l'exigent. Identifier les éventuels nouveaux chemins avant écriture. Les changements communs doivent rester compatibles avec le travail local 02.1, sans en déclarer la validation.

### Tests à préparer et vérification utilisateur

Étendre `tests/SpritePipeline.py` et `tests/AnimationContract.ps1` aux cinq nouveaux profils, à chaque étape : reproductibilité, capacités et durées, variantes nécessaires, données invalides et régressions. Préparer les démos F6 et vérifications des appuis avec le générateur. Depuis la racine, PowerShell 7.4+, .NET 10, Python 3.12/Pillow 12.2, Node.js 24, Godot 4.8 .NET. Fermer le jeu et l'éditeur avant import.

```powershell
$id = 'dr_fred' # puis nurse_edna, weird_ed, syd et wendy, selon l'étape
python tools/sprite/prepare_parts.py $id --verify
node tools/sprite/build.mjs $id --verify
python tools/sprite/check.py $id --metadata-only
python tests/SpritePipeline.py
pwsh -NoProfile -File ./tests/AnimationContract.ps1
dotnet build ./game/ManiacMansionReimagined.csproj
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
python tools/sprite/check.py $id
```

Ouvrir `game/assets/sprites/<id>/demo.tscn` avec F6 et appliquer les critères visuels. Si le générateur commun change, répéter les contrôles de rendu pour Bernard, Dave, Jeff et Razor. Exécuter également `tests/AnimationPlayback.ps1` et `tests/RoomMovement.ps1` avec `pwsh -NoProfile -File`, F6 lecteur puis F5. Attendus : codes retour 0, contrôles OK, aucune erreur moteur, vérification visuelle des deux sens. Aucun test exécuté par les agents nommés. En cas d'échec, transmettre commande, sortie, cas et capture.

## Journal de reprise

| Date | Étape | État, décision, suites |
|---|---|---|
| 2026-12-22 | Proposition Spock (GPT-6.2 Sol) | Priorité aux trois bipèdes autorisée. Références inspectées, profils inexistants ; critères et plan à valider. 02.1 Bernard préparée localement, sans validation utilisateur. Aucun test exécuté pour 01bis. |
| 2026-12-22 | Révision du périmètre | Ajout explicite de Syd et Wendy par l’utilisateur. Leurs références droite/gauche et contacts ont été inspectés, aucun profil livré. Plan porté à 7 tâches ; critères détaillés à valider. |
| 2026-12-22 | 01bis.1 Fred — réalisation et tests utilisateur | Atlas, variantes, profil, neuf pièces et démo `game/assets/sprites/dr_fred/demo.tscn` préparés. Générations `python tools/sprite/prepare_parts.py dr_fred` et `node tools/sprite/build.mjs dr_fred` réussies. Variantes de blouse 0/12 boutons et déformation `skirt.gd` ajoutées. Tests déclarés réussis par l’utilisateur (« c’est ok pour tout »), sorties détaillées non fournies. Ce retour a ensuite été précisé : démo F6 non encore exécutée. 01bis.1 reste en cours. |
| 2026-12-22 | 01bis.1 Fred — correction | F6 refusée : centrer l’épaule sur le contour peint, faire tomber le pantalon sur la chaussure et draper la blouse sur les jambes. Pivots et bas de jambe corrigés dans le profil, déformation du tissu calculée par rangée le long des cuisses et tibias. Scène régénérée (`node tools/sprite/build.mjs dr_fred`, code 0). Contrôles de raccord et de couverture préparés dans `check.py` ; résultats utilisateur et F6 des corrections en attente. |
| 2026-12-22 | 01bis.1 Fred — deuxième correction de l’ourlet | Nouveau retour F6 : pantalon non conforme à la référence V3. Contours des pièces inspectés, ourlet repositionné sur la tige avec une pente vers les lacets et un évasement modéré ; scène régénérée (`node tools/sprite/build.mjs dr_fred`, code 0). `render.gd` et `check.py` préparent une comparaison de chaque chaussure isolée et recouverte par son propre pantalon, sur trois colonnes dans le repère du pied, pour contrôler le recouvrement et l’empeigne restant visible. Vérification des captures et validation F6 par l’utilisateur en attente ; Fred reste en cours. |
| 2026-12-22 | 01bis.1 Fred — ourlet et dessus de la chaussure | Nouveau retour F6 : pantalon encore trop bas. D’après les contours des pièces, ourlet remonté de 13 à 15 px source (`hemLift` R 29/L 31), légèrement reculé et incliné vers les lacets. Recouvrement estimé de 4 à 10 px source sur le col de chaussure. Scène régénérée (`node tools/sprite/build.mjs dr_fred`, code 0). Contrôle préparé sur les masques alpha isolés : chevauchement limité au col et au moins 85 % de la zone lacée visible, pour chaque pied sur les 40 poses. Résultats de rendu et F6 utilisateur en attente. |
| 2026-12-22 | 01bis.1 Fred — validation finale utilisateur | Après la dernière remontée de l’ourlet, l’utilisateur confirme que tous les tests sont passés et que la démo est correcte. Sorties détaillées non fournies. 01bis.1 terminée ; prochaine tâche 01bis.2 Edna. |
| 2026-12-22 | 01bis — approbation de la spec | Approbation explicite de l’utilisateur reçue pour la spec 01bis et ses critères détaillés ; reprise dans l’ordre Fred puis Edna. |
| 2026-12-22 | 01bis.1 Fred — validation utilisateur | L’utilisateur confirme explicitement « Fred est validé ». 01bis.1 terminée ; prochaine tâche 01bis.2 Edna. Aucun résultat de commande ni détail de tests supplémentaires consigné. |
| 2026-12-22 | 01bis.2 Edna — préparation initiale | Profil, atlas source généré, six pièces RGBA et démo Godot créés dans les chemins Edna attribués. `python tools/sprite/prepare_parts.py nurse_edna` code 0 ; `node tools/sprite/build.mjs nurse_edna` code 0 après réglage segment 235 / footDepth 88 pour garder les appuis atteignables. Import Godot 4.8 headless code 0. Aucun test ni F6 exécuté ; validation visuelle utilisateur en attente. Prochaine étape : F6 et contrôles utilisateur, puis corrections Edna. |
| 2026-12-22 | 01bis.2 Edna — validation utilisateur | L’utilisateur confirme que l’animation Nurse Edna est OK. 01bis.2 terminée ; prochaine tâche 01bis.3 Weird Ed. Résultats détaillés de tests et F6 non consignés. |
| 2026-12-22 | 01bis.3 à 6 — mode direct | Accord utilisateur pour préparer les démos ensemble. Weird Ed seul porte les bottes avec pantalon rentré. Cheville légèrement visible chez Syd et davantage chez Wendy. Sandy complète le casting avec sa tenue, le pli du genou nu et ses appuis spécifiques. [Aperçu](../casting-profiles.png). Build, import, démos headless, SpritePipeline, AnimationContract, AnimationPlayback, RoomMovement et contrôles de rendu des quatre profils réussis. Écarts de silhouette de Bernard reproduits sur HEAD avant changements, étalon intact. Validation visuelle F6 des quatre personnages en attente. |
