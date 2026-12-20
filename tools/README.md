# Outils

Ce dossier contiendra les scripts de conversion, d'inventaire, de nettoyage et de generation.

## Godot MCP 2D

Le serveur MCP local [maniac-godot-mcp](godot-mcp/README.md) inspecte des rigs 2D dédiés, édite leurs os, sprites et clips, évalue une pose et capture le rendu Godot. Il écrit uniquement sous `game/mcp_animation/`; les captures vont dans `game/mcp_animation/captures/`.

Prérequis et configuration Codex locale, exemple complet, outils, limites, licence et commandes : [guide du serveur](godot-mcp/README.md). La configuration client se fait localement, sans remplacer les réglages MCP utilisateur.

Regles:

- documenter les entrees et sorties;
- eviter les chemins absolus;
- ne jamais ecraser les ressources originales;
- produire les fichiers generes dans `assets/` ou un dossier temporaire explicite.


## Personnages 2D

[Générateur et contrôles visuels](sprite/README.md) pour les profils de Bernard, Jeff et des prochains personnages.
