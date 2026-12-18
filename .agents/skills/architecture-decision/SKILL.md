---
name: architecture-decision
description: "Rédiger ou réviser une décision d’architecture (ADR) portant sur une frontière de responsabilité, une dépendance durable ou un compromis de migration."
---

# Documenter une décision durable

Rechercher les décisions antérieures et lire [l’architecture](../../../docs/architecture.md). Réserver une ADR aux choix qui influencent plusieurs fonctionnalités ou seraient coûteux à inverser. Une modification locale expliquée dans la spec suffit pour un choix mineur.

Créer si utile `docs/decisions/NNNN-sujet.md` avec le prochain numéro libre. Suivre ce plan.

- **Statut et date** — proposée, acceptée, refusée ou remplacée. Lier la spec, son approbation et le responsable lorsqu’ils existent.
- **Contexte** — décrire le problème concret, les contraintes établies et les inconnues. Le jeu reste dans un seul projet C# et le prototype LLM reste indépendant.
- **Options** — comparer les options réalistes, y compris le statu quo, selon les mêmes critères de complexité, testabilité, coût, export et réversibilité.
- **Décision** — indiquer le choix retenu et les faits qui le justifient. Illustrer les dépendances avant et après en Mermaid si elles évoluent.
- **Conséquences** — donner coûts, migration, contrôle observable, retour arrière et condition de réexamen.

Une proposition reste ouverte jusqu’à validation humaine. Si une décision change, relier les deux ADR, conserver la justification historique et actualiser les guides concernés après validation.
