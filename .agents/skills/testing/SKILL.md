---
name: testing
description: "Définir et exécuter des tests de régression, d’intégration Godot et de comportement des règles C# à partir de critères approuvés."
---

# Vérifier un changement

En mode direct, exécuter les vérifications disponibles. Dans le cadre des agents nommés, R2D2 prépare les tests et l’utilisateur les exécute, y compris les contrôles de rendu Godot. Ne déclarer un résultat que sur preuve.

Les contrôles sans moteur (`--verify`, `--metadata-only`, tests C# purs et pipeline en copie temporaire) sont également des tests à exécuter par l’utilisateur avec un agent nommé. La génération autorisée de dérivés et la compilation sont consignées séparément des résultats de test. Pour l’animation, suivre le [guide des commandes](../../../tools/sprite/README.md#commandes) et le [contrat commun](../../../docs/architecture.md#contrat-commun-des-animations).

Pour chaque critère, écrire un scénario « Étant donné… Quand… Alors… ». Déduire l’attendu de la spécification ou d’une observation indépendante. Avant une correction, reproduire l’échec si possible. Pour une refactorisation, enregistrer le comportement existant.

| Risque | Contrôle le plus direct |
| --- | --- |
| Règle de jeu | Cas nominal, borne, refus sans mutation, répétition |
| État partagé | Deux instances, modification de l’une, comparaison de l’autre |
| Scène | Chargement, clic, redimensionnement, sortie puis réentrée |
| Dialogue | Réponse simulée valide, invalide, tardive et indisponible |
| Rendu | Capture comparable et contrôle à vitesse réelle en FR et EN |

Utiliser les outils déjà disponibles. Garder les scénarios, jeux de données et scripts externes dans tests/ si nécessaire. Respecter le projet Godot unique. Sans infrastructure adaptée, livrer une procédure reproductible avec état initial, actions et observations attendues.

Consulter [csharp-project](../csharp-project/SKILL.md) pour la compilation et [godot-csharp](../godot-csharp/SKILL.md) pour le démarrage. Contrôler les erreurs moteur et le nombre de tests réellement exécutés. Isoler les sauvegardes de test. Rapporter pour chaque scénario le résultat attendu, obtenu ou non vérifié, et les limites de l’environnement.
