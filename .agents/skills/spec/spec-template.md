# Spécification — <titre>

| | |
|---|---|
| Source | <réunion, transcription ou ticket : titre, date, participants ; inclure un lien Markdown cliquable vers l’URL source si elle est fournie> |
| Statut | Brouillon, en attente d’approbation ; décisions requises avant le début des travaux |
| Approuvé par | <nom de la personne chargée de la revue> |

## Contexte

- <problème et personnes concernées>
- <raison de la demande>

## 1. Fonctionnement

- <comportement attendu du point de vue de l’utilisateur>

## 2. Critères de réussite

- [ ] <action ou test> → <résultat observable>
- [ ] <cas limite> → <résultat attendu>

## 3. Éléments à préserver

- <parcours, données ou comportement existants à préserver>

## Hors périmètre

- <demande exclue> — <motif>

## Hypothèses

- <élément supposé faute d’informations, et manière de le vérifier>

## Questions en suspens (maximum 3)

1. <question, personne qui doit y répondre et élément bloqué sans réponse>

## Organisation : flux de travail local

<Utiliser cette section lorsque des travaux limités au local ou des actions interdites excluent le flux de travail avec PR empilées. Omettre les sections d’organisation, de tâches et de décisions relatives aux PR empilées ci-dessous.>

- [ ] 1. <agent> — <objectif> · <fichiers> · <prérequis> · <critère de réussite>
- [ ] 2. <agent> — <objectif> · <fichiers> · après 1 · <critère de réussite>

### Contrat partagé

<Types, signatures ou décisions requis ; consigner les changements qui nécessitent une approbation.>

### Détails utiles pour la tâche <n°>

- Lire la spécification `docs/specs/<fichier>.md`.
- <contraintes propres à la tâche>
- <tests à écrire et cas limites>
- <commandes et responsable des vérifications de la section 2>

## Décisions requises avant la mise en œuvre

1. <règle non tranchée et emplacement où elle est consignée>

## Organisation : développement en parallèle, intégration par PR empilées

<Utiliser cette section pour le flux de travail avec PR empilées. Omettre la section du flux de travail local.>

- [ ] PR 1 — <objectif> · base `main`
- [ ] PR 2 — <objectif> · branche de base de la PR 2 = branche de la PR 1
- [ ] PR 3 — <objectif> · branche de base de la PR 3 = branche de la PR 2

| Phase | Responsable | Contenu | Mode |
|---|---|---|---|
| 0 | Coordinateur | Décisions, contrat, branche `<sujet>/0-contract` | Avant le lancement |
| 1 | Sessions 1, 2 et 3 | Développement et tests dans leurs propres fichiers | En parallèle |
| 2 | Sessions 1, puis 2, puis 3 | Rebasage sur la couche parente, `npm test`, `npm run build`, PR | Séquentiel et de courte durée |
| 3 | Coordinateur | Fusion de la série dans l’ordre 1 → 2 → 3 | Final |

### Phase 0 — Contrat partagé

<Fichiers du contrat (types, signatures, composants vides) avec leur code. Le contrat est figé : toute session qui doit le modifier s’arrête et demande l’accord du coordinateur.>

### Attribution des fichiers

| Fichiers | Responsable |
|---|---|
| <spécification, contrat, package.json> | Coordinateur, phase 0 uniquement |
| <fichiers de la tâche 1 et leurs tests> | Session 1 |
| <fichiers de la tâche 2 et leurs tests> | Session 2 |
| <fichiers de la tâche 3 et leurs tests> | Session 3 |
| Tous les autres fichiers | Aucun responsable : ne pas modifier |

## Tâches

### PR 1 — <titre>

- Lire la spec `docs/specs/<fichier>.md` sur la branche `<sujet>/0-contract`.
- <objectif unique, fichiers attribués et éléments à préserver>
- Phase 1 — <travail indépendant>
- Phase 2 — <travail après rebasage>
- <test devant échouer avant modification>
- <critère de réussite de la section 2>

### PR 2 — <titre>

<même structure>

### PR 3 — <titre>

<même structure>

## Décisions requises avant la phase 0

1. <règle non tranchée pendant la réunion ou dans le code> : <emplacement où elle sera consignée dans le contrat>

Ne pas inventer ces règles : aucune session ne démarre avant leur consignation.
