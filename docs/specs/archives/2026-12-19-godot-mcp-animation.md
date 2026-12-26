# Spec — MCP Godot pour les animations 2D

| | |
|---|---|
| Source | Demande directe du 19/12/2026, reprise du MCP local `E:/Projets/godot-mcp`, ajout des animations Godot dans ce projet et adaptation des instructions |
| Statut | V1 approuvée, trois décisions validées |
| Approuvé par | Utilisateur, 19/12/2026, « ok pour moi » |

## Contexte

Animer une illustration existante avec des calques, un squelette et des expressions faciales, après un essai Blender de fidélité insuffisante. Le MCP voisin Coding-Solo/godot-mcp 0.1.1 (MIT) fournit déjà un transport stdio, des opérations sur scènes et un processus Godot piloté par arguments (`src/index.ts`, `src/scripts/godot_operations.gd`). Godot local 4.8 .NET, jeu C# 2D en rendu GL Compatibility. Le déplacement actuel repose sur `CharacterView : AnimatedSprite2D` et `SpriteFramesFactory`.

## 1. Comportement attendu

- Serveur autonome `tools/godot-mcp/`, découvrable par un client MCP local, avec version Godot et inspection des scènes, ressources, nœuds, os, clips et pistes.
- Créer des scènes de rig 2D, ajouter/modifier `Skeleton2D`, `Bone2D`, `Sprite2D` attachés et `AnimationPlayer`. Position, rotation, échelle, pivot, ordre de superposition et visibilité des calques réglables.
- Créer/modifier des clips nommés, durée, boucle et clés de transformation/visibilité/texture pour les poses faciales. Évaluer une pose à un instant explicite, restituer les valeurs et capturer un PNG réel du rendu Godot. Exemple : tête fixe, bras tournant et bouche alternant entre deux textures.
- Enregistrer des scènes natives `.tscn` réouvrables dans l’éditeur Godot. Réponses structurées, erreurs explicites, aucun écrasement implicite.

## 2. Critères d’acceptation

| Contrôle | Méthode | Résultat attendu |
|---|---|---|
| MCP | Client de test stdio, initialize/tools/list/tools/call | Négociation et appels valides, stdout réservé au protocole |
| Rig | Créer deux os parent/enfant + sprites PNG et rouvrir dans Godot | Hiérarchie, textures, pivots, profondeur et transformations persistés |
| Animation | Clip de 1 s, rotation de 0 à 90° entre 0 et 1 s, interpolation linéaire | À 0,5 s, rotation de 45° ± 0,1° et déplacement cohérent du sprite enfant, relecture après sauvegarde |
| Visage | Clés discrètes aux temps 0 et 0,5 s | Texture/visibilité attendue avant et après changement, sans interpolation de texture |
| Capture | PNG 400 × 400 avec fond transparent, aux temps 0 et 0,5 s | Dimensions exactes, pixels non transparents aux emplacements attendus, différence visuelle entre les poses, aperçu PNG accessible au client |
| Sûreté | Traversée `../`, chemin absolu externe, lien/jonction hors racine, scène non autorisée, clé invalide et collision d’écriture | Refus sans fichier modifié, diagnostic exploitable ; interruption/erreur Godot sans résultat partiel annoncé comme succès |
| Régression | Comparer fichiers et ouvrir le jeu existant | Sources et sprites initiaux intacts, déplacement et affichage actuels préservés |

## 3. Existant à préserver

- Jeu `game/`, configuration projet, scène principale et chaînes C#/IA actuelles. Aucun changement de comportement du jeu requis.
- Images originales `Resources/`, concepts Bernard et travaux locaux `tools/bernard_portrait/` ; dépôt voisin en lecture seule. Modification locale préexistante d’`AGENTS.md` à conserver.

## Hors périmètre

| Besoin | Motif |
|---|---|
| Découpage artistique automatique, reconstruction du portrait, production d’animations définitives | Étape distincte après disponibilité du MCP |
| Déformation maillée, poids, IK, AnimationTree, 3D, audio, lip-sync automatique | V2 selon usage réel du rig à calques |
| Édition live de scènes ouvertes non sauvegardées, exécution de scripts arbitraires, pilotage complet de l’éditeur | Complexité et sécurité ; V1 sur fichiers dédiés |
| Installation globale, configuration MCP utilisateur, serveur HTTP, publication et fork externe | Livraison autonome locale |

## Hypothèses et choix proposés

- Préférence TypeScript/Node + SDK MCP (version compatible verrouillée) et worker GDScript exécuté par Godot local : reprend l’architecture éprouvée du voisin sans ajouter de dépendance au jeu C#. Alternative serveur .NET/C# possible mais nécessite réécrire le transport et les ponts existants. Reprendre seulement fonctions utiles, conserver licence et copyright MIT si code copié, identifier provenance et adaptations.
- Une racine projet autorisée au démarrage, par défaut `game/`, rig et captures créés dans un sous-dossier dédié `res://mcp_animation/`. Assets importés en lecture seule depuis ce projet, scènes sans scripts ni dépendances exécutables ; les imports nécessaires et le cache Godot peuvent être générés. Les images originales ne sont pas modifiées. Tests sur projet fixture isolé.
- Rendu graphique via Godot hors mode headless, viewport hors écran si possible ; mode headless réservé aux opérations sans rendu. Vérifier disponibilité GPU/session Windows, erreur explicite sinon. Linux si compatible.

## Organisation locale

| Ordre | Tâche | Agent | Fichiers | Dépendances |
|---|---|---|---|---|
| 1 | Serveur MCP, validation et worker | R2D2 | `tools/godot-mcp/` | Accord humain |
| 2 | Revue fonctionnelle, sécurité, licence | James | Lecture seule du diff | 1 |
| 3 | Corrections éventuelles | R2D2 | Mêmes fichiers | 2 |
| 4 | Guide et instructions ciblées | Doc | `tools/godot-mcp/README.md`, `tools/README.md`, proposition d’adaptation `AGENTS.md` si nécessaire | 2–3 |

### Contrat commun proposé

- Outils `get_project_info`, `inspect_scene`, `create_rig`, `upsert_bone`, `upsert_sprite`, `upsert_animation`, `sample_animation`, `capture_animation` ; chemins `res://` relatifs à la racine autorisée, noms et NodePath validés. Opérations limitées aux classes et propriétés prévues. Coordonnées locales en pixels, angles en degrés, temps en secondes, échelle sans unité. Pistes de valeur continues ou discrètes selon la propriété. Durée positive, temps dans [0,durée], valeurs finies. Réévaluation depuis l’état initial à chaque lecture.
- Processus Godot distinct par opération, arguments sans shell, timeout et limites de taille/dimensions ; résultat JSON identifié, stderr diagnostique. Capture PNG également retournée en contenu image MCP. Sérialiser les mutations, vérifier chemins canonisés (y compris liens/jonctions), dépendances et extensions avant chargement ; refuser scènes avec scripts ou ressources exécutables. Sauvegarde par fichier temporaire puis remplacement contrôlé, accord d’écrasement explicite et détection de changement concurrent. En cas d’erreur, préserver le fichier précédent.

### Tâche — Serveur et vérifications

**Consigne R2D2 :** lire cette spec après validation, implémenter le contrat et tests dans `tools/godot-mcp/` (package verrouillé, sources TS, worker GDScript, fixtures PNG et projet Godot de test). Couvrir tous les critères du tableau, dont collision, liens, erreurs de processus, rendu et persistance ; tests d’intégration utilisant réellement Godot, pas seulement des mocks. Comparer les bibliothèques nécessaires et réutiliser les mécanismes ciblés du voisin. Aucun test exécuté par l’agent.

**Vérification utilisateur proposée :** dans `tools/godot-mcp/`, Node LTS compatible, `npm ci`, `npm run build`, `npm test` ; fournir une variable `GODOT_PATH` pointant sur `Godot/Godot_v4.8-stable_mono_win64_console.exe` (chemin absolu), session graphique pour la capture. L’implémentation doit fournir ces scripts et préciser les commandes PowerShell. Attendus : critères ci-dessus, captures lisibles et sortie de test explicite ; statut « à exécuter par l’utilisateur » jusqu’au retour des résultats. Compilation locale autorisée.

### Tâche — Documentation et livraison

Guide de démarrage, exemple de configuration MCP locale à copier, outils illustrés par création/animation/capture d’un rig factice, chemins portables, limites, licence et dépannage. Schéma Mermaid client → serveur stdio → processus Godot → scène/PNG. Instructions ciblées pour que les agents privilégient ce MCP lors du travail d’animation Godot, sur accord explicite si modification d’`AGENTS.md`. Aucun réglage global appliqué. Revue James avant livraison locale ; pas de branche, commit ou PR.

## Décisions à obtenir avant implémentation

1. Valider V1 autonome sur fichiers, avec TypeScript/GDScript, rig de calques rigides, édition des clips et captures graphiques (contrat commun). Compromis : possibilité d’inspecter et itérer sur la pose sans ouvrir l’éditeur, édition live et déformation reportées.
2. Valider racine et sous-dossier d’écriture dédiés, sources en lecture seule, écrasement explicite et exemple de configuration locale (hypothèses et contrat).
3. Valider l’ajout d’instructions ciblées au projet si nécessaire, sur diff proposé par James et préservation de la modification locale en cours.
