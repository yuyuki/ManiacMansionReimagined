# Spécification — Escalade des blocages de R2D2

| | |
|---|---|
| Source | Demande directe de l’utilisateur, 18 décembre 2026 |
| Statut | Approuvée |
| Approved by | Utilisateur, accord explicite, 2026-12-18 |

## Contexte

Les consignes définissent la sélection des modèles par Bob, mais ne décrivent pas explicitement comment traiter une difficulté de progression de R2D2. Une règle de transmission doit permettre à Bob d’évaluer le blocage et, si nécessaire, de proposer un modèle plus puissant, sans retirer à l’utilisateur son contrôle sur les modèles coûteux.

## 1. Ce que le travail doit produire

- Quand R2D2 ne peut pas avancer, il transmet à Bob le blocage concret, ce qui a été tenté, l’impact sur la tâche et le choix ou l’aide nécessaire.
- Bob évalue le blocage et peut proposer un modèle plus puissant adapté; il indique le modèle disponible dans l’inventaire de session, son coût connu et l’effet attendu.
- Dans le workflow, Bob privilégie la génération la plus récente disponible dans chaque famille de modèles (exemples fournis : Sol 6.2, Astra 6.3), sous réserve de l’inventaire réel, de la compatibilité avec la tâche et les capacités du moteur, ainsi que du coût de session.
- Tout recours à un modèle coûteux reste soumis à l’accord explicite de l’utilisateur avant l’appel. Si l’inventaire ou le coût ne peut être confirmé, Bob le signale et demande un choix avant de poursuivre.
- L’instruction doit figurer dans le contrat de rôles, la politique Bob et les définitions natives Bob/R2D2 concernées.

## 2. Comment nous saurons que cela fonctionne

| Contrôle | Méthode | Résultat attendu |
|---|---|---|
| Transmission R2D2 | Relecture des instructions et scénario où une dépendance empêche l’avancement | R2D2 rapporte le blocage et les tentatives à Bob, sans choisir seul un modèle supérieur |
| Proposition Bob | Scénario de blocage résoluble par un modèle plus puissant | Bob peut proposer un choix concret fondé sur l’inventaire et le coût de session |
| Version proposée | Vérifier les consignes avec plusieurs générations d’une même famille | Bob privilégie la plus récente réellement disponible et compatible; les coûts et l’accord requis restent vérifiés |
| Accord de coût | Vérifier les règles des profils et définitions natives | Aucun appel coûteux avant accord explicite; règles inchangées si coût inconnu ou modèle indisponible |
| Cohérence des instructions | Comparer fichiers de rôle, politique et agents natifs | Formulation cohérente, aucun modèle coûteux imposé par défaut |

## 3. À préserver

- Sélection selon l’inventaire réel, les coûts connus et les capacités du moteur.
- Préférence pour la génération la plus récente de chaque famille, sans la transformer en obligation si elle n’est pas disponible ou compatible.
- Accord explicite préalable pour tout modèle coûteux; aucun choix de modèle par défaut forcé dans les définitions natives.
- Pouvoir de l’utilisateur de choisir un profil ou un modèle et règles existantes de délégation et de reprise.

## Hors périmètre

| Demande | Motif |
|---|---|
| Modifier le choix Astra 6.3 approuvé pour la tâche de refonte du jeu | Décision distincte de cette règle générale; elle ne modifie pas les instructions |
| Modifier les profils, seuils de coût ou permissions des agents | Non demandé |

## Hypothèses

- Une difficulté « à avancer » désigne un blocage concret après tentative raisonnable, par exemple une limite d’outil, une ambiguïté technique ou une analyse qui n’aboutit pas.
- Les définitions natives à synchroniser sont les fichiers Copilot et Codex des rôles Bob et R2D2.

## Questions ouvertes

Aucune.

## Organisation : workflow local

| Ordre | Tâche | Agent | Fichiers concernés | Dépendances |
|---|---|---|---|---|
| 1 | Ajouter la règle de transmission et de proposition dans le contrat et la politique | Doc | `docs/agents/roles.md`, `docs/agents/bob-policy.md` | Accord sur la spec |
| 2 | Aligner les définitions natives Bob et R2D2 | Doc | `.github/agents/{Bob,R2D2}.agent.md`, `.codex/agents/{Bob,R2D2}.toml` | 1 |

### Contrat partagé

R2D2 signale le blocage à Bob avec contexte utile. Bob peut alors recommander un modèle supérieur compatible avec l’inventaire et le coût de session. Pour toute sélection, il privilégie la génération la plus récente disponible et compatible dans la famille choisie; l’accord explicite demeure requis avant tout appel coûteux. Le choix Astra 6.3 de la tâche jeu reste distinct et ne change pas cette politique d’instructions.

### Tâche — Formaliser l’escalade des blocages

**Prompt agent :** Lire `docs/specs/archives/2026-12-18-escalade-blocage-r2d2.md`. Mettre à jour uniquement les instructions listées, de façon cohérente; appliquer la préférence de génération récente sous réserve d’inventaire et de compatibilité, et préserver l’accord préalable aux modèles coûteux. Le choix Astra 6.3 approuvé pour la tâche jeu reste indépendant et ne modifie pas les instructions.
**Tests à écrire :** Aucun test logiciel; vérifier par relecture les scénarios du tableau de critères.
**Vérification :** Comparer les règles entre les six fichiers listés; confirmer qu’un blocage mène à un rapport R2D2, à une proposition Bob facultative et à aucun appel coûteux sans accord explicite.

### Décisions requises avant implémentation

1. Approbation explicite de cette spécification; la décision sera consignée ici avec auteur et date.
