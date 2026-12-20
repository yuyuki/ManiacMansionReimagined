# Maniac Godot MCP

Serveur MCP local pour inspecter, créer et animer des rigs 2D natifs Godot. Le serveur communique en stdio avec le client MCP et lance un processus Godot isolé pour chaque opération. Les scènes `.tscn` produites s’ouvrent dans l’éditeur.

## Prérequis

- Windows prioritaire ; Node.js 20 ou plus récent.
- Godot 4.8 .NET local dans `Godot/` (ou définir `GODOT_PATH` vers un exécutable Godot 4.8 compatible).
- Pour `capture_animation` : session graphique et rendu Godot disponible. Le worker emploie le renderer Compatibility.
- Projet Godot avec `project.godot`; par défaut, le projet du jeu `game/`.

## Installation locale

Depuis la racine du dépôt, dans PowerShell :

```powershell
Set-Location tools/godot-mcp
npm ci
npm run build
```

`npm start` démarre le serveur. Il ne faut pas le lancer dans une console destinée aux échanges MCP : stdout est réservé au protocole. Les diagnostics sont envoyés sur stderr.

Pour une autre installation Godot ou racine projet, définir `GODOT_PATH` et `GODOT_PROJECT_ROOT` dans l’environnement du processus serveur. `GODOT_PATH` doit être absolu ; la racine doit contenir `project.godot`. Chemins de l’exemple ci-dessous calculés depuis le dépôt, sans installation globale.

## Configuration locale Codex

Ajouter le serveur à la configuration locale du projet Codex, par exemple `.codex/config.toml` (ou fusionner la section dans le fichier local déjà utilisé). Ne remplacez pas une configuration utilisateur existante : ajoutez uniquement cette entrée et adaptez le chemin de workspace si nécessaire.

```toml
[mcp_servers.maniac-godot]
command = "node"
args = ["E:/Projets/ManiacMansionReimagined/tools/godot-mcp/build/index.js"]
cwd = "E:/Projets/ManiacMansionReimagined/tools/godot-mcp"

[mcp_servers.maniac-godot.env]
GODOT_PROJECT_ROOT = "E:/Projets/ManiacMansionReimagined/game"
GODOT_PATH = "E:/Projets/ManiacMansionReimagined/Godot/Godot_v4.8-stable_mono_win64_console.exe"
```

Redémarrer le client MCP après compilation et configuration. Le SDK MCP est verrouillé à `@modelcontextprotocol/sdk` 0.6.0, protocole déclaré 2024-11-05 ; la compatibilité effective dépend du client et reste à confirmer dans sa version installée.

## Flux

```mermaid
flowchart LR
  C[Client MCP local] <-->|JSON-RPC, stdio| S[Serveur Maniac Godot MCP]
  S -->|arguments et ressources validés| G[Processus Godot local]
  G -->|inspection, pose ou rendu| S
  S -->|résultat JSON et PNG| C
  G --> F[Scène rig dédiée et capture PNG]
```

Le serveur autorise les écritures uniquement sous `res://mcp_animation/`. Les captures doivent être directement dans `res://mcp_animation/captures/<nom>.png`; ce dossier est réservé aux captures et interdit comme source de texture. Les textures d’entrée PNG sont lues depuis le projet sans modification. Une scène existante ou une capture existante exige `overwrite: true`.

## Outils

| Outil | Fonction |
|---|---|
| `get_project_info` | Version Godot, racine autorisée et racine d’écriture. |
| `inspect_scene` | Rigs pris en charge : os, sprites, textures, clips et pistes. |
| `create_rig` | Créer un rig vide dans le dossier dédié. |
| `upsert_bone` | Ajouter ou modifier un os parent/enfant. |
| `upsert_sprite` | Ajouter ou modifier un sprite attaché à un os, avec texture PNG. |
| `upsert_animation` | Ajouter/remplacer un clip avec durée, boucle et pistes de position, rotation, échelle, visibilité ou texture. |
| `sample_animation` | Évaluer une pose à un instant explicite et retourner l’état des nœuds. |
| `capture_animation` | Rendre la pose dans un PNG, également retourné comme contenu image MCP. |

Coordonnées en pixels, angles en degrés, temps en secondes, échelle sans unité. Temps des clés croissants, dans la durée du clip. Les pistes de texture et visibilité sont discrètes; les transformations sont interpolées. Les clips sont évalués depuis l’état initial à chaque échantillonnage.

## Exemple complet : bras et bouche

Préparer deux PNG de test non transparents dans `game/assets/mcp-demo/`: `mouth-closed.png` et `mouth-open.png`. Depuis le client MCP, appeler les outils dans cet ordre. Chaque appel indiqué est un objet d’arguments complet.

1. **`create_rig`** — créer `res://mcp_animation/demo.tscn` :

```json
{"scene":"res://mcp_animation/demo.tscn"}
```

2. **`upsert_bone`** — créer l’os racine `Torso`. Comme la scène existe déjà, fournir `overwrite: true` à chaque appel modificateur :

```json
{"scene":"res://mcp_animation/demo.tscn","path":"Torso","position":[200,200],"rotation":0,"scale":[1,1],"zIndex":0,"visible":true,"overwrite":true}
```

3. **`upsert_bone`** — ajouter le bras enfant :

```json
{"scene":"res://mcp_animation/demo.tscn","path":"Torso/Arm","position":[40,0],"rotation":0,"scale":[1,1],"zIndex":1,"visible":true,"overwrite":true}
```

4. **`upsert_sprite`** — ajouter la bouche comme sprite attaché au torse. Laisser `texture` indiquer le premier PNG :

```json
{"scene":"res://mcp_animation/demo.tscn","path":"Torso/Mouth","position":[0,20],"rotation":0,"scale":[1,1],"zIndex":2,"visible":true,"texture":"res://assets/mcp-demo/mouth-closed.png","overwrite":true}
```

5. **`upsert_animation`** — créer un clip d’une seconde : le bras tourne de 0 à 90 degrés, la bouche alterne à 0 et 0,5 s.

```json
{"scene":"res://mcp_animation/demo.tscn","name":"Wave","duration":1,"loop":true,"tracks":[{"node":"Torso/Arm","property":"rotation","keys":[{"time":0,"value":0},{"time":1,"value":90}]},{"node":"Torso/Mouth","property":"texture","keys":[{"time":0,"value":"res://assets/mcp-demo/mouth-closed.png"},{"time":0.5,"value":"res://assets/mcp-demo/mouth-open.png"}]}],"overwrite":true}
```

6. **`sample_animation`** — évaluer à 0,5 s :

```json
{"scene":"res://mcp_animation/demo.tscn","clip":"Wave","time":0.5}
```

7. **`capture_animation`** — rendre un aperçu 400 × 400 :

```json
{"scene":"res://mcp_animation/demo.tscn","clip":"Wave","time":0.5,"output":"res://mcp_animation/captures/demo.png","width":400,"height":400}
```

La scène et le PNG apparaissent dans le projet après l’opération. Modifier la scène dans l’éditeur puis la faire réenregistrer par le MCP peut perdre des modifications : conserver une copie avant réenregistrement, car le serveur accepte uniquement son format déclaratif strict.

## Limites et sûreté

- Rigs dédiés sur fichiers, calques rigides; pas de déformation, IK, AnimationTree, 3D, audio, lip-sync automatique ni édition de scènes ouvertes non sauvegardées.
- Seules les scènes exactement conformes au format produit par ce serveur sont reconnues. Les scènes arbitraires ou modifiées dans l’éditeur peuvent être refusées.
- Aucun script de scène utilisateur n’est chargé; opérations et ressources passent par validation de chemins et classes prises en charge.
- Écritures temporaires et remplacement contrôlé avec vérification de changement concurrent au sein d’une opération. Pas de comparaison atomique (CAS) interprocessus : éviter les modifications simultanées par plusieurs serveurs/éditeurs.
- Erreur explicite si Godot échoue, si le rendu n’est pas disponible ou si le format/chemin n’est pas pris en charge. Capture max 2048 × 2048; fichiers max 16 MiB.

## Licence et provenance

Le transport stdio et le worker isolé reprennent des motifs ciblés de `Coding-Solo/godot-mcp` 0.1.1, sous MIT. Les adaptations sont indiquées en tête du code. Voir [LICENSE](LICENSE); la notice et les conditions MIT doivent accompagner toute redistribution des portions concernées.
