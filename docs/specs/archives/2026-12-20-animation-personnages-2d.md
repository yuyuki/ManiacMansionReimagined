# Spécification de fabrication — personnages 2D de profil dans Godot

**20 décembre 2026 · Référence visuelle validée par l’utilisateur pour Bernard.** Cette procédure décrit le résultat retenu après revue du repos, des appuis, du pantalon, des épaules et des chaussures. Les valeurs de Bernard servent d’exemple mesurable pour les prochains personnages.

[Vidéo étalon](../bernard-profile.mp4) · [Détails du profil](../bernard-profile-details.png) · [Détails des ourlets](../bernard-profile-ourlets.png) · [Scène jouable](../../game/scenes/main.tscn) · [Générateur](../../tools/sprite/build.mjs)

## 1. Résultat attendu

Au lancement, le personnage respire légèrement, pieds fixes. Un clic dans la pièce l’oriente et le fait marcher vers la cible. Un second clic peut prolonger ou inverser le trajet sans remettre le cycle à zéro. À l’arrivée, les deux pieds se reposent et la respiration reprend. Le redimensionnement conserve la position dans le décor. La marche se lit aussi sur place dans l’éditeur.

Le premier livrable couvre le profil droit, son miroir gauche si le costume le permet, les clips `idle` et `walk`, une démo et un branchement sur le déplacement. Les expressions, le dialogue, les autres orientations et les actions avec objets nécessitent des poses et des pièces supplémentaires. Le miroir ne crée pas une vue de trois quarts.

```mermaid
flowchart TD
    A[Modèle du personnage] --> B[Profil au repos et contact si disponible]
    B --> C[Atlas et variantes des côtés cachés]
    C --> D[PNG détourés et pivots mesurés]
    D --> E[Squelette et maillages]
    F[Cycle de marche de référence] --> G[Trajectoires et appuis]
    E --> G
    G --> H[Scène avec idle et walk]
    H --> I[Démo dans les deux sens]
    I --> J{Silhouette et pieds conformes}
    J -->|Non| D
    J -->|Oui| K[CharacterView dans la pièce]
    K --> L[Contrôle au clic et à plusieurs tailles]
```

## 2. Images à réunir avant le découpage

Déposer les références sous `game/assets/sprites/references/`. Préfixer les planches partagées par l’identifiant du personnage. Dans `<id>_sources/`, conserver `parts.png` et les noms indiqués par le profil. Noter le chemin complet, la version choisie, l’auteur, les droits connus et le rôle de chaque fichier. Vérifier visuellement les homonymes. Conserver les sources originales dans `Resources/` sans les modifier.

Pour les nouvelles créations, voir les [poses utiles](../../tools/sprite/README.md#poses-utiles). Le tableau recense les références de Bernard. Il ne constitue pas une liste de dessins à fournir pour chaque personnage.

| Référence de Bernard | Exemple exact | Ce qu’on doit pouvoir y lire |
|---|---|---|
| Modèle de face, profil droit strict, dos | [Turnaround V3](../../game/assets/sprites/references/bernard_turnaround_concept_v3.png) · 2172 × 724 | Même échelle, ligne de sol, proportions, palette, coiffure, accessoires, ceinture et hauteur des ourlets. Une pose en T ne décrit pas le bras pendant la marche. |
| Contact de profil en pied | [Contact V1](../../game/assets/sprites/references/bernard_walk_right_contact_v1.png) · 1024 × 1536 | Talon avant, pointe arrière, bras opposés aux jambes, position du bassin, pli du genou, forme de la manche. |
| Cycle latéral complet | [Marche V4](../../game/assets/sprites/references/bernard_walk_right_v4.png) · 2304 × 2176 | Six colonnes, quatre lignes, cellules de 384 × 544, pivot local (180, 530). Lire les 24 poses par ligne de gauche à droite. Réutilisable comme guide du rythme pour une silhouette comparable. |
| Repos de profil | [Exemple validé](../bernard-profile-details.png) | Bras relâchés, mains lisibles, pieds décalés, épaules et accessoires dégagés. À défaut de dessin séparé, produire une première pose avec les pièces, puis la comparer au modèle avant la marche. |
| Détails des faces masquées | [Paume](../../game/assets/sprites/references/bernard_sources/arm_left_palm_raw.png) · [Chaussure intérieure](../../game/assets/sprites/references/bernard_sources/shoe_left_raw.png) | Vérifier le pouce, les doigts, les coutures et les semelles. Demander une vue opposée si une asymétrie change le dessin. |
| Pièces séparées à découper | [Atlas source](../../game/assets/sprites/references/bernard_sources/parts.png) · 2172 × 724 | Tête avec cou, torse sans bras, bras avec main et manche, jambe avec ourlet, chaussure à plat. Pièces droites, sans chevauchement ni ombre portée, fond transparent. |

**Pour lancer un autre bipède**, partir du profil droit au repos. Si le contact manque, examiner celui du premier rendu. Le cycle V4 sert de référence de mouvement. Si le personnage boite, porte une charge ou a une morphologie très différente, utiliser un cycle adapté. Pour une jupe, une cape ou des cheveux longs, prévoir des calques supplémentaires et préciser ce qu’ils recouvrent.

En cas de divergence, suivre le modèle pour l’identité, le contact pour la silhouette en mouvement et le cycle pour la chronologie. Relever les tailles sur les pièces réellement détourées. Une mesure prise sur la planche V4 ne se transpose pas directement dans le squelette.

## 3. Préparation et traçabilité

1. Choisir un identifiant conforme à `[a-z][a-z0-9_]*`, par exemple `dave`. Créer `references/<id>_sources/`, `game/assets/sprites/<id>/parts/` et `tools/sprite/profiles/<id>.json`. Les références et les essais ne doivent pas être chargés par le personnage.
2. Préparer les dessins manuellement ou avec un outil d’image. Pour une génération assistée, utiliser le profil et, si disponible, la pose de contact. Demander un seul atlas, puis les faces manquantes. Vérifier chaque main, chaque chaussure et l’absence de morceau voisin. Conserver les entrées retenues, l’outil, la version, les consignes et la graine si disponible. Les sorties génératives peuvent varier. Les [consignes historiques FR/EN](../../game/assets/sprites/references/bernard_sources/README.md) et les [références de pose](../../game/assets/sprites/references/bernard_turnaround_concept_v3.md) documentent Bernard.
3. Définir les rectangles en pixels depuis le coin supérieur gauche, droite et bas exclus. Exporter en PNG RGBA. Contrôler l’alpha sur fond clair et sombre. Une pièce vide, coupée, contaminée par un fond ou une ombre au sol doit être reprise. Après un recadrage, soustraire l’origine du rectangle au pivot. Après redimensionnement, multiplier aussi le pivot par chaque facteur.
4. Comparer les dimensions **visibles** des côtés au seuil alpha 128. Deux canevas de même largeur peuvent contenir des chaussures de tailles différentes. Pour Bernard, la chaussure arrière est corrigée par (274/245, 117/106). Conserver le dessin de sa face intérieure et recalculer la semelle après mise à l’échelle.

### Découpe de Bernard

[Script de préparation](../../tools/sprite/prepare_parts.py) · [Pièces finales](../../game/assets/sprites/bernard/parts/). Les pivots ci-dessous sont dans le repère du PNG avant mise à l’échelle.

| Pièce | Rectangle ou opération | Taille PNG | Pivot X, Y |
|---|---|---|---|
| `head.png` | 82, 101, 500, 583 | 418 × 482 | 206, 440 |
| `torso.png` | 600, 120, 840, 640 | 240 × 520 | 126, 394 |
| `arm_right.png` | 1040, 115, 1210, 657 | 170 × 542 | 85, 90 |
| `arm_left.png` | Recadrer la paume par alpha, hauteur 542, miroir horizontal du bras gauche | 190 × 542 | 98, 90 |
| `leg.png` | 1440, 73, 1630, 677 | 190 × 604 | 94, 49 |
| `leg_left.png` | Assombrir le RVB de la jambe de 0,96 à 0,88 suivant X, conserver l’alpha | 190 × 604 | 94, 49 |
| `shoe.png` | 1807, 334, 2093, 460 | 286 × 126 | 78, 55 |
| `shoe_left.png` | Recadrer la face intérieure par alpha, largeur 286 | 286 × 136 | 85, 58 |

Les deux variantes brutes utilisent un redimensionnement proportionnel Lanczos. Le bras gauche en marche vers la droite montre la paume et le pouce côté droit de l’écran. Vérifier cette anatomie sur le personnage cible avant toute inversion.

## 4. Montage dans Godot 4.8 .NET

Le fichier `<id>.tscn` contient une racine Node2D, un enfant Skeleton2D et un AnimationPlayer nommé exactement `AnimationPlayer`. L’origine de la racine est au sol sous le bassin. X augmente vers la droite, Y vers le bas. Les calculs utilisent des pixels de dessin et des radians. Le squelette de Bernard est à 0,32. La projection de la pièce s’applique séparément au parent.

| Parent → os | Position locale de repos | Fonction |
|---|---|---|
| Skeleton → Hip | (0, −588) | Translation verticale du bassin |
| Hip → Chest → Head | (0, −55), puis (−14, −375) | Inclinaison du tronc et contre-mouvement de tête |
| Chest → ArmR, ArmL | (−56, −243), (10, −269) | Épaules proche et éloignée |
| Arm → Forearm | (0, 203) | Coude, main incluse dans le dessin |
| Hip → Thigh → Shin → Foot | (0, 0), (0, 265), (0, 265) | Hanche, genou, cheville de chaque côté |
| Foot → Toe | (151, 59) pour Bernard | Pivot de l’avant-pied quand `toe` est défini |

- Faire correspondre la transformation de repos de chaque Bone2D à sa position locale. Les sommets du Polygon2D sont dans le repère du squelette. Les UV sont dans le PNG. Les chemins des os sont relatifs au Skeleton2D. Chaque sommet a des poids positifs ou nuls de somme 1.
- De l’arrière vers l’avant, placer bras éloigné, chaussure éloignée, jambe éloignée, chaussure proche, jambe proche, torse, tête et bras proche. Les indices Z de Bernard sont 0, 1, 2, 5, 6, 7, 8 et 9. Examiner sur fond opaque.
- La tête est un Sprite2D. Avec `toe`, les chaussures séparées sont des Polygon2D pondérés entre Foot et Toe. Sans `toe`, les chaussures séparées sont des Sprite2D. Avec `integratedFeet`, le maillage de jambe inclut le pied. Pour les bras et jambes, répartir plusieurs rangées de sommets de part et d’autre du coude ou du genou. Le modèle échantillonne à ±80, ±40 et 0 px avec un mélange sur 120 px. Adapter ces distances à l’épaisseur et à la longueur des membres.
- Couper le torse suivant le bas de la ceinture. La poche appartient à la cuisse visible. Dans `hipProfile`, faire décroître l’influence de Chest de 1 à 0 sous la ceinture et arrondir la silhouette. Contrôler l’absence de marche d’escalier, de poche double et de trou lorsque la jambe avance.
- Abaisser ou reculer le pivot de manche si elle masque la bretelle. Contrôler les deux extrêmes. Ne pas déplacer tout le torse pour dégager un accessoire.
- Au bas du pantalon, augmenter progressivement le poids de Foot jusqu’à 1. L’ourlet touche le bord supérieur de la chaussure et remonte côté lacets. Ajuster séparément les deux côtés. Pour Bernard, relever le tissu de 37 et 31 px. Contrôler le raccord lorsque le talon se lève.

## 5. Animation et calcul des appuis

### Repos

Boucle de 3 s, 16 intervalles et une clé de fermeture identique au début. Bassin à Y = −593. Chevilles à (−18, −65) et (18, −65), semelles horizontales. Le torse respire de ±5 px autour de −55. La tête oscille de ±0,022 rad avec un déphasage de 0,8 rad. Les bras accompagnent faiblement la respiration. Le sol, la ceinture et les raccords sont les premiers points à examiner au ralenti.

### Marche

La racine reste sur place pendant le clip. Pour Bernard, la marche dure 1 s avec 24 intervalles, interpolation linéaire et copie de la première pose à 1 s. La gauche est décalée de 12 poses. Pour lire la planche, ajouter 1 à l’indice du code.

| Indices du pied droit | Mouvement à reproduire |
|---|---|
| 0–2 | Contact du talon, pointe relevée. Angle −0,27 puis −0,13 puis 0 rad. Bassin en amortissement. |
| 3–9 | Appui à plat. Le corps passe au-dessus du pied. Le bassin atteint son point haut autour de 7. |
| 10–13 | Talon levé, pointe en appui. Pour Bernard, `toe.roll` impose 0,03, 0,11, 0,26 puis 0,45 rad. La rotation locale de Toe compense au maximum 0,18 rad. L’autre talon entre en contact à 12. |
| 14–17 | Décollage et flexion du genou. Le pied reste derrière, atteint 0,74 rad puis se redresse. Pour Bernard, la flexion résiduelle vaut 0,06, 0,03, 0,01 puis 0 rad. |
| 18–21 | Passage sous le corps, puis extension vers l’avant. La pointe remonte. |
| 22–23 → 0 | Descente vers le talon suivant sans saut de hauteur. |

Le bras du côté de la jambe avancée repart vers l’arrière. Vérifier les silhouettes opposées aux poses 1 et 13 et les croisements aux poses 7 et 19. Lire `pelvis`, `contact` et `recovery` dans `build.mjs`, puis `soles` et `toe` dans le profil JSON. Aux indices 10 à 13, `toe.roll` remplace les angles de `contact` si `toe` est présent. Relever les points de semelle sur le contour opaque du talon à la pointe, relativement au pivot de la cheville et après application de l’échelle de la chaussure.

Pour chaque pose, calculer dans cet ordre les valeurs suivantes.

1. Pendant l’appui, la cheville recule de 34 px de dessin par intervalle avant correction de la rotation. Pour Bernard, partir de `x = 204 − 34 × indice`. Sans flexion, ajouter `angle × (65 + |angle| × k)` avec k = 30 si l’angle est négatif, 82 sinon. En appui avec flexion, ajouter uniquement `a × (1 − cos(angle)) + b × sin(angle)` où (a, b) est le pivot `toe.pivot`. En vol, reprendre les données de `recovery` et multiplier X par `stride / 816`.
2. Pour chaque point de semelle (u, v), calculer `u × sin(angle) + v × cos(angle)`. En flexion, `step()` mélange cette hauteur rigide avec celle du point tourné autour de `toe.pivot` selon `toeWeight(u)`. Le maximum des hauteurs ainsi obtenues donne la distance verticale sous la cheville. Avec le sol à zéro, `y = −maximum − hauteur_de_vol`. Hauteur de vol nulle tant que le pied porte le poids.
3. Calculer la distance d entre hanche et cheville. Elle doit rester entre la différence absolue et la somme des longueurs de cuisse et de tibia. Si la cible est hors de portée, ajuster la hauteur du bassin ou la foulée avant de générer la scène.
4. Bernard a deux segments de 265 px. Pour ces segments égaux, `b = acos(d / 530)`, `cuisse = −atan2(dx, dy) − b`, `genou = 2b` et `cheville = angle − cuisse − genou`. Les rotations sont locales. Le générateur accepte une seule longueur `segment`. Pour le généraliser à des segments différents A et B, il faudrait remplacer le premier b par `acos((A² + d² − B²) / (2Ad))` et le genou par `acos((d² − A² − B²) / (2AB))`. Éviter la cible d = 0 et borner les arguments à [−1, 1] après vérification de portée.
5. Contrôler les contacts entre les clés. Si le pied glisse à plat, vérifier la distance parcourue dans le décor par cycle. S’il traverse le sol en rotation, revoir les points de semelle et le pivot. Si le genou se retourne, contrôler le sens de flexion et les angles locaux.

## 6. Intégration dans le jeu

[CharacterView](../../game/scripts/Characters/CharacterView.cs) porte le mouvement. Dans [main.tscn](../../game/scenes/main.tscn), le nœud Bernard est un Node2D avec ce script. Son champ `Rig` pointe sur l’instance enfant de [bernard.tscn](../../game/assets/sprites/bernard/bernard.tscn). Ne pas instancier la démo dans la pièce. Elle possède son propre déplacement.

- Exporter `Stride`, la distance parcourue pendant un cycle complet dans les coordonnées de la pièce. Pour Bernard, 34 × 24 × 0,32 = **261,12 px**. La vitesse vaut Stride divisé par la durée de `walk`. Une modification de l’échelle du dessin exige de recalculer Stride. Le redimensionnement de la fenêtre est déjà géré par RoomView.
- Lancer `idle` au démarrage. Au premier déplacement, jouer `walk` à partir de 0,175 s pour passer près de l’appui central. Fondu par défaut de 0,15 s. Lors d’un autre clic en marche, conserver le temps du clip. Inverser le X de Rig pour la gauche et appliquer les variantes asymétriques prévues par le profil. En fin de trajet, laisser AnimationPlayer continuer le repos.
- Le miroir échange visuellement les côtés. Prévoir des dessins gauches si le personnage porte du texte ou un objet qui doit rester du même côté anatomique.
- Pour essayer un autre modèle dans la même pièce, changer l’instance enfant et la foulée. `Main.cs` cherche encore le nœud nommé Bernard. Pour plusieurs personnages sélectionnables, prévoir séparément le choix du personnage actif.

## 7. Reproduction et adaptation

Depuis la racine du dépôt sous Windows, utiliser Python 3.12 avec Pillow 12.2.0, Node.js 24.14, Godot 4.8 .NET et le SDK .NET 10. Pour un agent nommé, transmettre les essais de lancement et de rendu à l’utilisateur. Les deux premières commandes remplacent respectivement les huit PNG puis la scène et la démo de Bernard. Elles sont facultatives pour jouer. Conserver toute retouche manuelle dans les entrées ou le générateur avant régénération.

```powershell
python tools/sprite/prepare_parts.py bernard
node tools/sprite/build.mjs bernard
dotnet restore game/ManiacMansionReimagined.csproj
dotnet build game/ManiacMansionReimagined.csproj --no-restore
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --import
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --quit-after 5
python tools/sprite/check.py bernard
```

La dernière commande nécessite une fenêtre graphique. Le lancement de cinq images vérifie seulement le démarrage. Voir les [contrôles visuels](../../tools/sprite/README.md#contrôles-visuels) pour la marche et les appuis.

**Fiche à remplir pour un nouveau personnage**

| Ordre | Données à fournir | Vérification avant la suite |
|---|---|---|
| 1. Identité | Identifiant, profil au repos, provenance, asymétries, contact et cycle si disponibles | Présenter les vues à même hauteur et relever les écarts |
| 2. Découpe | Sources, rectangles, dimensions visibles, pivots, côtés proche et éloigné | Huit pièces de base ou équivalent adapté, aucune zone vide involontaire |
| 3. Squelette | Échelle, longueurs, positions locales, ordre Z, rangées de poids, découpe de ceinture | Repos de profil conforme, sans couture ouverte |
| 4. Mouvement | Durées, décalage gauche, trajectoires, contour des deux semelles, amplitude du bras | Deux cycles lisibles sans rupture au raccord |
| 5. Jeu | Scène, Rig, Stride, phase de départ, sens, fondus, éventuelles limites du miroir | Contrôles de la section 8 dans une pièce réelle |

Le [générateur commun](../../tools/sprite/README.md) lit un fichier JSON par personnage. Demander `$sprite Jeff` avec la [skill sprite](../../.agents/skills/sprite/SKILL.md). Pour une création, adapter le profil le plus proche puis relancer les commandes avec le nouvel identifiant. Exécuter séparément `python tools/sprite/check.py <id>` et `python tools/sprite/check.py bernard`. Garder les sorties séparées.

### Variante pieds nus et vêtement asymétrique

Voir [Jeff](../../game/assets/sprites/references/jeff_sources/README.md). Pour une jambe nue, dessiner du short aux orteils en continu. Avec `integratedFeet`, le pied reste un os du squelette et contrôle le bas du même Polygon2D. Le haut du mollet suit le tibia. Le poids du pied passe progressivement de 0 à 1 à hauteur de cheville. Calculer le contour plantaire dans le repère du pivot après décalage des rangées. Vérifier la courbe au passage et en poussée.

Préparer la face extérieure droite, la face intérieure éloignée et, si nécessaire, la face extérieure gauche. Les trois dessins ont la même orientation avant le miroir. Mesurer la silhouette opaque au seuil alpha 128. Un PNG de même taille peut contenir un membre plus étroit. Activer `oppositeLeg` et vérifier la présence de la poche uniquement du côté prévu. Pour Jeff, sept PNG suffisent, dont trois jambes complètes.

## 8. Recette et non-régression

| Contrôle | Méthode et résultat attendu |
|---|---|
| Sources | Deux préparations à versions et entrées identiques redonnent les mêmes huit PNG et la même scène. Aucun fichier de travail consommé par le jeu. |
| Import | Réimporter, rouvrir le projet et examiner les diagnostics. Aucun chemin manquant, os introuvable, texture vide ou UID dupliqué. |
| Repos | F6 sur [demo.tscn](../../game/assets/sprites/bernard/demo.tscn). Observer un cycle complet. Pieds immobiles, deux chaussures de taille comparable, bretelle visible, poche unique et hanche arrondie. |
| Marche | Examiner les 24 poses, les deux directions et deux boucles à vitesse normale. Vérifier le talon, la pointe, la flexion du genou, le pouce, les plis et le raccord 24 → 1. |
| Appuis | Sur sol horizontal, échantillonner les clés et dix subdivisions par intervalle en appui. Cible pour Bernard à échelle native du décor, écart vertical inférieur à 1 px et absence de glissement visible à plat. |
| Entrées | F5. Cliquer à droite, prolonger le trajet, inverser avant l’arrivée, puis cliquer sur la position actuelle. Orientation immédiate, aucune reprise à zéro pendant la marche, retour au repos à destination. |
| Projection | Redimensionner en marche. La cible reste dans la pièce et les pieds sur le sol. Un clic hors du décor ne déplace pas le personnage. |
| Isolation | Instancier deux personnages, laisser l’un respirer et faire marcher l’autre. Vérifier qu’aucun changement de temps, d’orientation ou de position ne se propage. |
| Livraison | Garder les références retenues, les sources nécessaires, le générateur, les pièces, la scène et un aperçu. Retirer les essais seulement après avoir vérifié leurs consommateurs et la régénération. |

Le dessin source, les dialogues, les règles de déplacement dans la pièce et les ressources des autres personnages restent indépendants. Les critères ci-dessus décrivent les vérifications à reproduire pour chaque nouveau modèle.
