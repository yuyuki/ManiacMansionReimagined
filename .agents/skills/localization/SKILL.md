---
name: localization
description: "Ajouter ou contrôler les textes français et anglais du jeu, les CSV, clés de traduction, dialogues et variantes d’interface."
---

# Localiser en français et anglais

Lire game/localization/fr.csv et en.csv. Leur format actuel est `key,text`. Identifier le lecteur réellement utilisé et les paramètres d’import avant tout changement. Conserver encodage, séparateur et en-tête attendus. Utiliser un parseur CSV pour les virgules, guillemets et retours à la ligne.

1. Partir d’une intention et d’un contexte d’affichage. Choisir une clé stable par sens, par exemple ui.look_around. Les identifiants de sauvegarde et de progression restent indépendants de la traduction.
2. Écrire les deux variantes dans le registre du locuteur. Préserver humour, tutoiement, niveau d’aide et ambiguïtés utiles. Éviter la concaténation de fragments. Prévoir les accords et pluriels contextuels.
3. Détecter clés dupliquées, cellules vides, différences d’ensembles FR/EN et paramètres de format absents ou incompatibles. Contrôler les références depuis les scènes et scripts. Pour un renommage, recenser les usages avant suppression.
4. Vérifier en jeu changement de langue, accents, police, texte long, touches et retour à la ligne. Tester une traduction absente et le repli prévu. Distinguer vérifications de fichiers et affichage observé.

Pour une réplique générée, combiner avec [npc-ai](../npc-ai/SKILL.md) et prévoir un texte localisé de secours.
