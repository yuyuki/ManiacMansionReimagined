# Spécification — De la sélection à la première scène jouable

Demande du 23 décembre 2026 · Bob / Spock · **Périmètre initial approuvé**
Accord utilisateur du 23 décembre 2026 sur les trois décisions initiales, le menu circulaire au clic droit et le comportement de l’inventaire. Démarrage de l’implémentation autorisé. Choix du 24 décembre pour le panneau, Lire et Inventaire uniquement.

## Contexte

`game/scripts/Opening.cs` et `game/scenes/opening.tscn` enchaînent vidéo, trio libre et jardin. Les sources de `Resources/Scripts/C/` distinguent sélection (45), introduction, clôture (44) et jardin (1). Voir `Scripts.c` (1, 115, 126, 130), `ObjectScripts.c` (44, 45) et `RoomScripts.c`.

```mermaid
flowchart LR
    subgraph Actuel
      V[Vidéo] --> L[Trio libre] --> J[Jardin]
    end
    subgraph Cible
      S[Dave et deux amis] --> I[Carton, vidéo, jeu original, remake, titre et sous-titre]
      I -->|Fin ou Échap| B[Briefing à la clôture]
      B -->|Fin ou Échap| C[Clôture jouable]
      C -->|Survol, menu, Lire ou Inventaire| C
      C -->|Sortie| G[Jardin]
    end
```

## 1. Fonctionnement proposé

- Dave reste sélectionné. Consulter les biographies, ajouter ou retirer deux amis distincts parmi Razor, Bernard, Wendy, Jeff, Michael et Syd avec retour sonore et compteur. Confirmer à deux amis.
- Carton « Il y a vingt ans, jour pour jour… », vidéo existante `game/assets/Intro/opening.ogv` (12,26 s, météore, impact, manoir, lumières), six crédits du jeu original selon le script 115, écran du remake, titre et sous-titre animés.
- À la clôture, ambiance extérieure et commandes suspendues. Dave reconnaît le manoir, part à gauche, explique l’enlèvement de Sandy par Fred, revient et avertit du danger. Bernard, si présent, tente de partir à droite puis revient à sa place après le rappel de Dave. Réactions des seuls présents dans l’ordre Razor, Syd, Jeff, Michael. Wendy reste silencieuse selon le script 126. Dave lance le sauvetage. Les trois jeunes se tournent face caméra avant la prise de contrôle.
- Dave actif. Clic gauche au sol pour marcher, noms ou touches 1–3 pour changer de jeune. Survol du panneau 265 pour afficher son nom, clic droit pour ouvrir le menu circulaire avec action de lecture et icône Inventaire. La lecture affiche l’avertissement prononcé par le jeune actif. L’icône ouvre son inventaire individuel vide, refermable par clic hors panneau ou Échap. Marcher vers la sortie 241 mène ce jeune à l’entrée 240 du jardin.

## 2. Critères et tâches locales

Chaque étape dépend de la précédente. R2D2 prépare les tests dans `tests/Opening.gd` et les contrôles visuels dans `tests/Opening.md`. GPT-6.3 Astra exclusivement pour toute animation, revue comprise.

- [ ] **1. Inventaire** — Dans `tests/Opening.md`, identifier visuellement clôture, jardin, panneau et sortie. Documenter les sources audio, biographies et manques.
- [ ] **2. Sélection** — Adapter `Opening.cs`, `opening.tscn` et `game/localization/{fr,en}.csv`. Vérifier les 15 paires possibles, Dave fixe, doublon et troisième ami refusés, retrait et remplacement possibles, biographies et compteur FR/EN.
- [ ] **3. Introduction** — Mêmes fichiers pour le parcours, les textes, le défilement et les transitions. Fin naturelle ou Échap pendant le carton, la vidéo, chaque générique, le titre ou le sous-titre ouvre une seule fois la clôture avec le trio choisi. Audio précédent arrêté, crédits conformes et lisibles en FR et EN. Vérifier l’ordre des entrées, l’alignement à droite et la présence de Bungee et de sa licence selon l’extension du 24 décembre.
- [ ] **4. Briefing** — Mise en scène et clips dans `game/scripts/Animations/`, enchaînement dans `Opening.cs` et textes dans les CSV. Tester Bernard dans chaque emplacement puis absent, Wendy avec Jeff et les 15 paires. Aucun absent ne parle. Échap pendant une marche termine le briefing sans déplacement résiduel. Même trio au repos de face, commandes rétablies une fois.
- [ ] **5. Interactions** — Adapter `Opening.cs`, `opening.tscn`, `game/scripts/Rooms/RoomView.cs` et les CSV. Vérifier le nom au survol en FR/EN, l’ouverture du menu circulaire au clic droit avec action de lecture et icône Inventaire comme seuls choix actifs pour le panneau, l’ouverture de l’inventaire du jeune actif et sa fermeture par clic hors panneau ou Échap. Relire le panneau sans gain, refuser une cible invalide sans mutation. Changer de jeune, marcher, franchir la sortie une seule fois, retrouver les autres à la clôture en les sélectionnant. Préparer les scénarios ci-dessous dans `tests/Opening.gd` et `tests/Opening.md`.

**À exécuter par l’utilisateur** après compilation et import Godot .NET 4.8, depuis la racine. R2D2 actualise les scénarios à chaque étape. F5 en FR et EN pour son, appuis et lisibilité. F6 sur `game/scenes/main.tscn` pour la cuisine.

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/Opening.gd -- --skip --credits --pairs
```

## 3. Éléments à préserver et contrat partagé

- Conserver les changements locaux, les originaux de `Resources/`, la vidéo, les réglages de marche par pièce et les scènes autonomes.
- Garder les identifiants de `Cast`, l’ordre Dave, ami 1, ami 2 et, par jeune, lieu, position et inventaire. Une transition consomme son clic ou Échap. Ignorer les fins de lecture tardives. Clés `opening.*` FR/EN.
- Réutiliser `CharacterView`, les profils Dave et Bernard de `tools/sprite/profiles/` et le [contrat commun](../architecture.md#contrat-commun-des-animations). Vérifier accessoires asymétriques en miroir, pied fixe au contact, genou et chaussure au passage, retour stable. Signaler toute orientation manquante.

## Hors périmètre et hypothèses

Boîte aux lettres, porte, autres énigmes et système complet de verbes dépassent cette première scène. La scène actuelle utilise `room_01.png` avec une portion de clôture à droite, sans panneau lisible ni aire de clôture dédiée. Aucun `room_44.png` dans `game/assets/rooms/`. Adapter les décors fournis en deux zones distinctes. Les numéros du remake diffèrent de ceux des sources C, notamment `Resources/Scripts/Txt/room1.txt` dont la sortie conduit à la pièce 2. Vérifier les correspondances dans `Resources/Sounds/`.

## Décisions approuvées le 23 décembre 2026 (utilisateur)

1. Parcours jusqu’au jardin, actions Marcher et Lire, Échap limité à la séquence en cours.
2. Script 126 comme référence du briefing, Wendy silencieuse. Le texte et l’ordre des réactions du remake (`Resources/Scripts/Txt/room1.txt`) divergent et ne sont pas retenus.
3. Adaptation des décors fournis en deux zones distinctes si la clôture manque.

## Extension — Menu circulaire

Accord utilisateur du 23 décembre 2026. Survoler un objet affiche son nom. Un clic droit sur l’objet ouvre un menu circulaire avec les actions possibles et une icône Inventaire, remplaçant le clic gauche précédemment prévu. Premier exemple retenu, panneau avec action de lecture et Inventaire. L’icône ouvre l’inventaire du jeune actif, refermable par clic hors panneau ou Échap. Concevoir les interactions supplémentaires étape par étape lors des prochaines extensions.

Référence visuelle fournie par l’utilisateur, [`game/assets/menu.png`](../../game/assets/menu.png). L’exemple présente six secteurs avec pictogrammes et libellés, Prendre, Pousser, Utiliser, Parler, Examiner et Inventaire. Reprendre cette organisation radiale et son style de présentation. Le personnage et le décor de l’image illustrent le principe. Les actions dépendent de la cible et de son état. Pour le panneau, seule l’action de lecture et l’accès à l’inventaire sont disponibles. Pour les futures cibles, définir leurs verbes pertinents avant d’étendre le parcours. Prendre, Pousser, Utiliser et Parler restent hors périmètre de cette scène.

### Premier exemple — Panneau 265

| Étape | Action et résultat observable | Clé FR/EN proposée |
|---|---|---|
| 1 | Survol du panneau à la clôture par le pointeur. Affichage « Panneau » ou « Sign ». | `opening.sign` |
| 2 | Clic droit sur le panneau. Menu circulaire proposant l’action de lecture et l’icône Inventaire du jeune actif. | `opening.read`, `opening.inventory` |
| 3 | Choix de l’action de lecture. Le menu se ferme, le jeune actif prononce l’avertissement. La lecture répétée conserve son lieu, sa position et son inventaire. | `opening.sign.warning` |
| 4 | Choix Inventaire. Affichage de l’inventaire individuel du jeune actif, vide à ce stade. | `opening.inventory.empty` |
| 5 | Clic hors panneau d’inventaire ou Échap. Fermeture de l’inventaire, retour aux commandes de la scène, sans déplacer le jeune ni déclencher une autre interaction. | — |

### Scénarios de vérification

- Survoler le panneau en FR puis EN. Nom localisé visible. Clic droit, menu circulaire avec exactement l’action de lecture et l’icône Inventaire comme choix actifs. Les autres verbes sont indisponibles.
- Sélectionner l’action de lecture deux fois successivement. Avertissement prononcé par le jeune actif à chaque lecture, position, lieu, inventaire et progression inchangés.
- Sélectionner chacun des trois jeunes à la clôture, ouvrir son inventaire et vérifier qu’il correspond au jeune actif et qu’il est vide. Fermer une fois par clic hors panneau, puis une fois par Échap après réouverture. Aucun déplacement ni effet de progression, commandes disponibles après fermeture.

### Décisions approuvées le 24 décembre 2026 (utilisateur)

1. Libellé de l’action du panneau : **Lire**.
2. Afficher uniquement les actions pertinentes : deux secteurs visibles, **Lire** et **Inventaire**.

## Extension — Crédits et sous-titre (24 décembre 2026)

- Afficher « Jeu original » ou « Original Game » avant les six crédits du script 115. Le générique du remake apparaît après la sortie du dernier crédit original.
- Ajouter après lui un générique distinct pour le remake, avec le crédit **Réalisation et développement · Jaufré Devosse** (nom de `git config user.name` au moment de la modification).
- Conserver `MANIAC MANSION` comme titre principal. Après son entrée, faire entrer `Reimagined` sur une ligne dessous, alignée à droite par rapport au titre, avec le même mouvement d’entrée.
- Utiliser la police d’affichage [Bungee](../../game/assets/fonts/Bungee-Regular.ttf) pour `Reimagined` et livrer sa [licence SIL OFL 1.1](../../game/assets/fonts/OFL.txt) avec le jeu.
- Échap ou Passer depuis le carton, les crédits de l’original, ceux du remake ou le titre conduit une seule fois au briefing et arrête les animations en cours.

## Extension — Ambiance nocturne (24 décembre 2026)

- Remplacer le dérivé d’ambiance extérieure trop court par une ambiance de nuit naturelle : vent léger, grillons irréguliers et quelques hiboux lointains, cohérente avec l’heure et le décor.
- Générer une prise évolutive de 90 secondes sans motif répétitif apparent; la lecture en jeu peut reprendre à la fin de la prise, après une durée suffisante pour ne pas rendre la boucle perceptible dans cette scène.
- Préserver `Resources/Sounds/sound38.ogg`. Conserver le WAV et les latents de génération dans `tools/audio/`; livrer la conversion Vorbis dans `game/assets/Intro/exterior.ogg`.
- Améliorer les sons de référence à la demande sans modifier les sources originales. Confirmer à l’écoute la cohérence, le niveau et la boucle en contexte de jeu.

### Ajustement après écoute du 24 décembre 2026

- À la fin de la vidéo, démarrer une seule fois le thème instrumental original [intro_theme.ogg](../../game/assets/Intro/intro_theme.ogg). Mélodie audible pendant les deux génériques et le titre. Fondu pendant les deux dernières secondes du titre, puis arrêt avant le briefing. Échap ou Passer arrête immédiatement la lecture. Une fin vidéo tardive ne la relance pas.
- Au briefing, jouer la prise extérieure v2 de 90 s à 0 dB dans la scène. Gain de +27 dB déjà appliqué au dérivé. Reprise après la prise complète, sans redémarrage au changement de jeune ou de lieu. En F5, vérifier que les grillons et les hululements se distinguent du vent et que le niveau reste confortable sans saturation.
- Conserver les sources de génération et les [paramètres de conversion](../../tools/audio/README.md). La validation auditive est à réaliser par l’utilisateur après import Godot.
