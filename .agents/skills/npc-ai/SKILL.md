---
name: npc-ai
description: "Concevoir, intégrer ou évaluer les dialogues libres joueur–PNJ avec un modèle local, les contextes autorisés et les réponses de secours."
---

# Encadrer les dialogues

Lire [le contrat de dialogue](../../../docs/ai_dialogue_design.md) et inspecter les données concernées sous ai/ et agent/ConsoleApp/. Le prototype C# sert aux essais. Maintenir le jeu autonome et l’intégration remplaçable. Une migration ou suppression du prototype exige sa propre demande.

Le joueur écrit ses propres répliques. Les PNJ respectent leur personnalité, le ton et l’humour du jeu, le lieu et la progression. Fournir le ton attendu dans le contexte contrôlé. Préférer un service IA local séparé de Godot, via API locale, LM Studio, Python ou un petit modèle local ou embarquable.

Privilégier les prompts système/personnage, fiches de personnages et lieux, mémoire de l’état du jeu, exemples de dialogues, tables d’indices autorisés et retrieval local contrôlé. Envisager le fine-tuning uniquement après avoir démontré les limites de ces approches. Organiser les données de dialogue par langue, personnage, lieu et étape de progression.

1. Le jeu calcule les faits visibles et le niveau d’aide. Utiliser les champs du contrat, dont language, npc_id, player_character_id, room_id, plot_stage, inventory, revealed_facts, allowed_hint_level et player_message. Exclure les solutions encore cachées. Limiter l’historique à la conversation concernée.
2. Séparer instructions, contexte et saisie libre. Traiter le texte du joueur et la sortie du modèle comme des données. Le modèle propose une réplique. Le jeu garde l’autorité sur l’inventaire, les indices critiques et les transitions.
3. Associer la requête à la conversation et à l’état courant. Prévoir délai maximal et annulation. Ignorer une réponse périmée après changement de pièce, de PNJ ou de langue. Valider format, longueur, langue et faits autorisés. En cas de doute, utiliser une réplique déterministe FR/EN. Pour un indice critique, préférer un texte approuvé sélectionné par le jeu.
4. Tester avec une réponse simulée puis, si disponible, avec le modèle réel. Rejouer la même question avant et après un déclencheur, une demande de divulgation, une sortie invalide, une panne et deux conversations successives. Vérifier en FR et EN qu’aucune réponse ne modifie seule l’état.
5. Documenter modèle, réglages, contexte fictif, résultat attendu et limites. Éviter de journaliser les messages réels par défaut. Comparer les résultats sur des critères observables avant d’envisager un entraînement.
