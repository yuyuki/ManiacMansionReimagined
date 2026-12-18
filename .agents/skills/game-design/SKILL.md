---
name: game-design
description: "Concevoir ou examiner une interaction point-and-click, les conditions d’une énigme, la progression et la distribution des indices."
---

# Décrire une interaction jouable

Identifier ce que le joueur peut observer avant d’agir, son objectif et l’information qui lui manque. Examiner les données de lieux, objets et personnages existantes. Relever les identifiants stables et les hypothèses à valider.

Écrire une ligne par transition avec personnage, lieu, action, cible, préconditions, effet unique, retour visible et clé FR/EN. Pour un refus, préciser ce qui reste inchangé. Pour une action répétée, vérifier que ni récompense ni événement ne se dupliquent.

Exemple de contrôle abstrait : une sortie verrouillée reste fermée sans la capacité requise. L’observation donne une piste. Après déverrouillage, répéter l’action conserve la sortie ouverte.

Dessiner les dépendances Mermaid pour une énigme à plusieurs étapes. Rechercher cycles sans point d’entrée, objet consommé trop tôt, changement de personnage bloquant et indices révélés avant le déclencheur. Prévoir une voie de récupération ou documenter une conséquence irréversible voulue.

Livrer la table, un parcours de réussite et un parcours d’échec. Faire valider les choix narratifs modifiant la spec. Le jeu décide des transitions et du niveau d’aide autorisé. Transmettre uniquement les faits permis à [npc-ai](../npc-ai/SKILL.md).
