# Consignes métier

## Général

- Maniac Mansion modernisé, humour absurde, personnages, énigmes point-and-click et progression par indices. Windows prioritaire, Linux si compatible.
- [Architecture](architecture.md) — Godot .NET/C# local dans `Godot/`, jeu dans `game/`, médias livrés dans `game/assets/`, IA dans `ai/`, outils dans `tools/`, documentation dans `docs/`. Séparer gameplay, dialogues, ressources et IA. Inspecter code et ressources avant décision importante, documenter les choix.
- Préserver les sources de `Resources/`. Confirmation avant modification irréversible. Dérivés traçables via `asset-pipeline`.
- FR/EN pour tous les textes, prompts et dialogues. Aucun texte codé dans la logique.
- Guides Markdown de flux, architecture ou transitions — schéma Mermaid à jour avec vocabulaire du projet, existant, cible et résumé.
- Selon le périmètre, vérifier lancement Windows, chemins portables, FR/EN, cohérence des dialogues, fidélité des dérivés et reproductibilité IA.

## Pièces

- Pièces Godot — chaque décor `game/assets/rooms/room_NN.png` doit avoir au moins une scène `game/scenes/rooms/room_NN.tscn` lançable directement avec F6. Réutiliser la logique jouable dès qu’elle existe. Sinon, proposer un aperçu avec déplacement. Préserver F5 et vérifier la couverture avec [le guide des pièces](decors-v2.md#tester-une-pièce-avec-f6).
- Décors de pièces — même style et même taille que [room_07.png](../game/assets/rooms/room_07.png) (1536 × 1024), sauf exception motivée. Partir du [plan V2](../Resources/Pictures/V2_Room_Map.png) et vérifier les objets, indices, répliques d’examen et raccords avant génération. Voir [asset-pipeline](../.agents/skills/asset-pipeline/SKILL.md#décors-de-pièces).

## Audio

- Audio — vérifier à l’écoute que la source correspond au lieu, à l’heure et à l’action. Ne pas se fier au seul numéro d’un son original. Pour une ambiance, privilégier une scène sonore crédible, variée et assez longue pour éviter une répétition perceptible pendant le jeu. Améliorer les dérivés à la demande sans modifier les sources, et documenter provenance, durée et raccord ou fin.

## IA

- IA locale, explicable et interchangeable à privilégier. Dialogues libres via `npc-ai`. Progression, objets, événements et indices sous contrôle du jeu.
- Documenter chaque technique IA pour les non-experts (objectif, outils, entrées, sorties, étapes ou commandes, limites, validation, exemples).
## Animations

- Profil — appliquer [sprite](../.agents/skills/sprite/SKILL.md) et ses contrôles de raccord, genou et pied au repos et en marche dans les deux sens. Ne demander ni cycle dessiné pour une marche standard, ni vues disponibles. Préparer le profil droit à partir du modèle fourni si nécessaire. Pour les autres morphologies et actions, analyser appuis et gestes.
- Animations — [contrat commun](architecture.md#contrat-commun-des-animations) et [point d’entrée des six specs](specs/archives/2026-12-22-animations-01-architecture.md#point-dentrée-pour-reprise-des-six-specs). Après interruption, consulter l’état Git, les accords et le journal. Reprendre la première tâche incomplète dont les prérequis sont vérifiés.
