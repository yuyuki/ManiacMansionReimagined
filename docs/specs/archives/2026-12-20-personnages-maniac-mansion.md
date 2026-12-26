# Spécification — Déplacement des personnages de Maniac Mansion

| | |
|---|---|
| Source | Demandes utilisateur des 20 décembre 2026 |
| Statut | Approuvée le 20 décembre 2026 ; mise en œuvre autorisée |
| Approuvé par | Utilisateur, réponses « oui » aux trois décisions le 20 décembre 2026 |

## Contexte
La procédure de profil 2D et de marche de Bernard sert de référence dans [la spec d’animation](2026-12-20-animation-personnages-2d.md). Les autres personnages concernés doivent pouvoir se déplacer, y compris les personnages non jouables (PNJ). Leur contrôle peut différer du clic joueur, mais leur animation doit rester adaptée à leur locomotion.

## 1. Fonctionnement
- Couvrir Dave, Syd, Michael, Wendy, Razor, Sandy, Dr Fred, Nurse Edna, Weird Ed, Green Tentacle et Purple Tentacle. Bernard sert de référence et Jeff reste hors de cette évolution ; le Meteor est explicitement hors périmètre.
- Fournir pour chaque personnage une pose de repos et une locomotion lisible. Reprendre le principe de marche de Bernard pour les humains ; donner aux filles jouables une démarche plus féminine, définie par la silhouette et le mouvement sans caricature.
- Les Tentacles avancent par sauts, dans l’esprit de *Day of the Tentacle* ; leur animation dédiée remplace `walk` si nécessaire.
- Les jouables répondent au déplacement point-and-click existant. Les PNJ peuvent utiliser un contrôleur distinct (chemin, destination ou états de scène) qui commande les mêmes états de locomotion ; l’animation décrit le mouvement, le contrôleur décide où et quand se déplacer.
- Produire les scènes et dérivés sous `game/assets/sprites/`, sans modifier les sources de `Resources/`.

### Références visuelles des personnages

Images originales issues de `Resources/Sprites/`, identifiées visuellement. Noms recoupés avec l’onglet `Actors` de [ManiacMansion.xlsx](../../Resources/ManiacMansion.xlsx).

| Personnage | Image originale | Périmètre |
|---|---|---|
| Dave | ![Dave](../../Resources/Sprites/spr00321.bmp) | À réaliser |
| Syd | ![Syd](../../Resources/Sprites/spr00059.bmp) | À réaliser |
| Michael | ![Michael](../../Resources/Sprites/spr00326.bmp) | À réaliser |
| Wendy | ![Wendy](../../Resources/Sprites/spr00077.bmp) | À réaliser |
| Razor | ![Razor](../../Resources/Sprites/spr00235.bmp) | À réaliser |
| Sandy | ![Sandy](../../Resources/Sprites/spr00291.bmp) | À réaliser |
| Dr Fred | ![Dr Fred](../../Resources/Sprites/spr00517.bmp) | À réaliser |
| Nurse Edna | ![Nurse Edna](../../Resources/Sprites/spr00426.bmp) | À réaliser |
| Weird Ed | ![Weird Ed](../../Resources/Sprites/spr00578.bmp) | À réaliser |
| Green Tentacle | ![Green Tentacle](../../Resources/Sprites/spr00531.bmp) | À réaliser |
| Purple Tentacle | ![Purple Tentacle](../../Resources/Sprites/spr00576.bmp) | À réaliser |
| Bernard | ![Bernard](../../Resources/Sprites/spr00044.bmp) | Référence |
| Jeff | ![Jeff](../../Resources/Sprites/spr00331.bmp) | Hors périmètre |
| Meteor | ![Meteor](../../Resources/Sprites/spr00775.bmp) | Hors périmètre |

## 2. Critères de réussite
| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Couverture | Inventaire des scènes et personnages ci-dessus | Les onze sont présents ; aucun asset de Meteor requis |
| Locomotion | Lecture en boucle en profil droit puis miroir, ou variante dédiée | Repos stable ; marche humaine cohérente ; Tentacles décollent et atterrissent clairement, sans glissement au contact |
| Contrôle PNJ | Scène de démonstration avec un PNJ non sélectionnable | Un chemin/état le fait se déplacer et s’arrêter sans entrée joueur ; son clip suit son état de mouvement |
| Identité | Comparaison visuelle aux références documentées | Silhouettes, vêtements et couleurs distinctifs reconnaissables |

## 3. Éléments à préserver
- Sources de `Resources/`, contrôles point-and-click, calibrage et scènes existants de Bernard et Jeff.
- Contrat des clips/scènes et méthode d’appuis de la spec d’animation 2D ; documenter toute exception de locomotion.

## Hors périmètre
| Demande | Motif |
|---|---|
| Meteor, vues face/¾, expressions, gestes d’objets, dialogues et IA | Autres besoins ; Meteor explicitement exclu |
| Reproduction pixel pour pixel des sprites d’origine | Style graphique et références à confirmer |

## Hypothèses
- « Tous ces personnages » reprend le roster déjà proposé dans ce brouillon, sauf Meteor ; cela n’inclut pas les figurants non listés.
- Un clip commun peut servir à la marche des jouables et PNJ, tandis que leurs contrôleurs restent distincts.

## Décisions approuvées le 20 décembre 2026
1. Roster approuvé : les onze personnages listés ; figurants non listés exclus.
2. Style approuvé : personnages articulés inspirés de Bernard.
3. Contrôleur PNJ approuvé : démonstration minimale par chemin, destination ou états ; déclencheurs narratifs détaillés hors périmètre actuel.

## Organisation : flux de travail local
| Ordre | Tâche | Agent | Fichiers attribués | Dépendances |
|---|---|---|---|---|
| 1 | Réunir les références, noter provenance et droits | R2D2 | `game/assets/sprites/references/` | Décisions 1–2 |
| 2 | Créer scènes, pièces et clips de locomotion | R2D2 | Dossiers dédiés sous `game/assets/sprites/` | Tâche 1 |
| 3 | Intégrer jouables et démontrer le mouvement autonome d’un PNJ | R2D2 | Scènes/scripts de personnages, scène de démo | Tâche 2, décision 3 |
| 4 | Documenter le pipeline et les exceptions | Doc | README concerné | Tâches 1–3 |

### Contrat partagé
Identifiants stables et conventions de scènes selon la spec d’animation 2D. Chaque scène expose un état immobile et une locomotion adaptée ; les contrôleurs joueur et PNJ pilotent ces états sans modifier les sources originales.

### Tâche — Personnages et locomotion
**Consignes à l’agent :** lire cette spec avant d’intervenir ; respecter le roster approuvé, garder Bernard/Jeff intacts, créer des dérivés traçables et séparer locomotion visuelle et commande de déplacement.
**Tests à écrire :** couverture des onze scènes, transitions repos/marche/saut, miroir, appuis des Tentacles, PNJ sans entrée joueur et non-régression du clic joueur.
**Vérification :** l’utilisateur exécutera après implémentation `dotnet build game/ManiacMansionReimagined.csproj` puis l’import et le lancement Godot selon la recette de la spec d’animation ; résultat attendu : aucune ressource manquante et critères de la section 2 observés dans les scènes de démonstration.

### Décisions requises avant la mise en œuvre
Aucune. Les décisions figurent ci-dessus.
