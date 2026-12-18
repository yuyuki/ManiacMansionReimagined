---
name: git-workflow
description: "Préparer des diffs, commits conventionnels, branches et pull requests traçables. Utiliser pour organiser une livraison Git ou relire son historique."
---

# Organiser une livraison Git

- Relever la branche, son amont, le statut et les diffs indexés et non indexés. Préserver les changements étrangers à la tâche. En présence de travail imbriqué, isoler les portions concernées avant tout commit autorisé.
- Pour une branche demandée, suivre la convention du dépôt. Préférer un objectif par changement, par exemple feat/dialogue-context. L’approbation de la spécification autorise le périmètre convenu. Vérifier séparément la portée des opérations Git demandées avant de créer une branche, committer, pousser, ouvrir une PR ou publier.
- Proposer un titre Conventional Commits sous la forme `type(portée): résultat observable`. Employer feat, fix, refactor, test, docs, perf ou chore selon l’effet principal. Exemple : `fix(room): conserver la destination après redimensionnement`. Expliciter les incompatibilités et la migration requise.
- Relire le diff final et les fichiers nouveaux, lancer git diff --check et vérifier les fichiers indexés. Dans la PR, lier la spec et résumer résultat, scénarios, captures utiles et risques. Un titre de squash lisible améliore le journal.
- Pour une publication, suivre [la procédure](../../../docs/releases.md). Le responsable choisit le tag après intégration sur main. Le journal arrive ensuite par PR. Ne pas appeler changelog pendant le développement courant.
