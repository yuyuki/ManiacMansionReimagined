# Spec — Économie de tokens des agents

| | |
|---|---|
| Source | Demande utilisateur du 18 décembre 2026 |
| Statut | Validée le 18 décembre 2026 |
| Validé par | Utilisateur, accord explicite dans la conversation (« ok ») |

## Contexte

Réduire les tokens consommés par les agents à chaque mission, en limitant le contexte chargé et les réponses superflues.

## 1. Comportement attendu

Ajouter à `AGENTS.md` une section commune à tous les agents avec les règles suivantes :

- Être systématiquement concis. Adapter le détail à la complexité et aux exigences de la demande.
- Éviter les reformulations, répétitions, préambules et comptes rendus redondants. Référencer les fichiers plutôt que recopier leur contenu.
- Charger uniquement les instructions, skills, fichiers et extraits pertinents. Réutiliser le contexte déjà obtenu tant qu’il reste à jour.
- Cibler les recherches et limiter les sorties d’outils aux résultats utiles. Pour les logs volumineux, extraire le résumé et les anomalies, puis élargir si nécessaire.
- Regrouper les recherches indépendantes et les questions nécessaires. Limiter les délégations et transmettre aux agents le contexte pertinent, selon le workflow autorisé.
- Répondre aux questions simples directement, sans charger le skill `spec` lorsque aucun changement n’est demandé. Pour les évolutions, conserver le workflow de validation.
- Conserver les décisions, résultats de vérification, risques et limites nécessaires à une livraison fiable. Détailler davantage sur demande ou si la situation l’exige.

## 2. Critères de validation

| Vérification | Résultat attendu |
|---|---|
| Question simple | Réponse directe, sans lecture de skill superflue |
| Recherche de code | CodeGraph si disponible, extraits ciblés, élargissement si nécessaire |
| Compilation avec sortie longue | Résultat synthétique et erreurs pertinentes |
| Livraison | Résumé concis couvrant tous les critères et limites |
| Diff documentaire | Règles compatibles avec les validations, droits et obligations de rôle |

## 3. Existant à préserver

- Validation humaine des spécifications, vérifications et obligations des agents nommés.
- Qualité, exactitude et exhaustivité utile des livrables.

## Hors périmètre et hypothèses

- Réorganisation globale de `AGENTS.md` et des skills, configuration des modèles ou budgets de raisonnement, modifications des agents individuels et mesure chiffrée des économies.
- Les règles visent les tokens évitables. La consommation réelle dépend des outils et du modèle.

## Organisation locale

| Ordre | Tâche | Responsable | Fichier |
|---|---|---|---|
| 1 | Ajouter les règles et clarifier le traitement des questions simples | Agent courant | `AGENTS.md` |
| 2 | Relire le diff et vérifier les critères documentaires | Agent courant | `AGENTS.md` |

Pour cette modification documentaire, la vérification repose sur la relecture du diff. Aucun test applicatif n’est nécessaire.

## Décision avant mise en œuvre

Accord humain obtenu le 18 décembre 2026 sur les règles proposées.
