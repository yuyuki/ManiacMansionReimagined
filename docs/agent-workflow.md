# Utiliser les agents du dépôt

L’installation ajoute cinq rôles à l’organisation existante, conformément à la [spécification approuvée](specs/2026-12-18-orchestration-bob.md). Les définitions natives pointent vers le [contrat des rôles](agents/roles.md) et les règles communes d’[AGENTS.md](../AGENTS.md). Les skills restent dans `.agents/skills/`.

## Choisir un agent

Le mode « Continuer directement » travaille sans agent ni spec. Un appel explicite à un spécialiste reste limité à son rôle. Pour les animations, consulter les [poses utiles](../tools/sprite/README.md#poses-utiles).

| Agent | Mission | Copilot dans VS Code | Codex |
| --- | --- | --- | --- |
| Bob | Coordonner et livrer | [Bob](../.github/agents/Bob.agent.md) | [Bob](../.codex/agents/Bob.toml) |
| Spock | Spécifier | [Spock](../.github/agents/Spock.agent.md) | [Spock](../.codex/agents/Spock.toml) |
| R2D2 | Développer et écrire les tests | [R2D2](../.github/agents/R2D2.agent.md) | [R2D2](../.codex/agents/R2D2.toml) |
| James | Relire en lecture seule | [James](../.github/agents/James.agent.md) | [James](../.codex/agents/James.toml) |
| Doc | Documenter | [Doc](../.github/agents/Doc.agent.md) | [Doc](../.codex/agents/Doc.toml) |

### GitHub Copilot dans VS Code

1. Ouvrir la racine du dépôt dans VS Code et choisir le moteur Copilot local dans le sélecteur de session.
2. Ouvrir la palette de commandes, choisir `Chat: Open Customizations`, puis vérifier les cinq agents dans la section Agents. Ouvrir une nouvelle conversation si nécessaire pour rafraîchir la liste.
3. Sélectionner l’agent souhaité dans le sélecteur d’agents, vérifier le modèle et son coût dans le sélecteur de modèles, puis saisir une demande. Bob utilise la délégation native du moteur pour appeler ses spécialistes.

Le [format des agents VS Code](https://code.visualstudio.com/docs/agents/reference/custom-agent-file-reference) et la [délégation aux sous-agents](https://code.visualstudio.com/docs/agents/run/subagents) décrivent les mécanismes natifs. Si une version du moteur ne permet pas de choisir le modèle d’un spécialiste à la délégation, sélectionner le spécialiste et le modèle dans sa propre conversation à la demande de Bob. Lui transmettre ensuite le résultat pour reprendre la coordination.

### Codex

Ouvrir une session locale Codex depuis la racine du dépôt. Les cinq fichiers TOML sont découverts comme [agents personnalisés de projet](https://developers.openai.com/codex/subagents). Dans l’extension IDE ou la CLI, demander explicitement un agent par son nom. L’interface de session permet de consulter les sous-agents, par exemple `/subagents` dans la CLI. Les définitions n’imposent aucun modèle, ce qui laisse la sélection à l’appel et à la session.

Versions relevées lors de l’installation le 18 décembre 2026 : Codex CLI `0.179.0-alpha.5.1`, GitHub CLI `2.106.0`. L’aide de `gh stack init` confirme la création locale avec `--base` et celle de `gh stack submit` confirme que `--auto` crée des PR en brouillon. Bob vérifie la disponibilité de ces commandes et les droits sur le dépôt cible à chaque mission F3.

Si le moteur ne permet pas à un sous-agent Bob de déléguer à son tour, signaler la limite et obtenir l’accord de l’utilisateur avant d’utiliser la session parente comme relais pour les appels nommés sur demande de Bob et pour lui communiquer leurs transmissions. Si les agents personnalisés sont absents de l’inventaire, rafraîchir la session et vérifier la racine du projet. Si la limitation persiste, demander un choix sur les étapes manuelles avant d’avancer.

### Exemples de demandes

Dans Copilot, sélectionner l’agent indiqué et utiliser la demande correspondante. Dans Codex, conserver son nom dans la demande pour utiliser la définition de projet.

| Agent | Exemple |
| --- | --- |
| Bob | « Utilise Bob pour traiter l’issue `<URL de l’issue>`, profil équilibré. » |
| Bob | « Utilise Bob, profil approfondi, pour préparer une évolution de l’inventaire. Demande-moi de valider la spec et tout modèle coûteux. » |
| Spock | « Utilise uniquement Spock pour spécifier ce besoin et attendre ma validation. » |
| R2D2 | « Utilise uniquement R2D2 pour implémenter la spec approuvée `<chemin>`. Fournis-moi les commandes de test. » |
| James | « Utilise uniquement James pour relire le diff concernant `<spec approuvée>`. » |
| Doc | « Utilise uniquement Doc pour actualiser les guides concernés par ce diff. » |

## Modèles et choix manuel

Situation vérifiée le 18 décembre 2026. La session Codex de l’installation propose les identifiants ci-dessous. Le sélecteur Copilot de VS Code 1.151.0 affiche les cinq agents et propose Copilot Fusion, avec l’effort Standard sélectionné. Claude Sonnet 5.5, GPT-6.1 Sol et GPT-6 Luna apparaissent désactivés avec une invitation à changer d’offre. La requête `models.list` au CLI Copilot local (1.0.120) indique que ce client n’est pas authentifié. Les autres noms Copilot du tableau correspondent au catalogue public de GitHub. Confirmer leur disponibilité et leurs identifiants exacts dans les complétions `.agent.md` ou le sélecteur avant toute utilisation.

| Niveau de capacité | Identifiants Codex constatés | Modèles Copilot documentés à vérifier dans le sélecteur | Repli à examiner |
| --- | --- | --- | --- |
| Léger | `gpt-6-luna`, `gpt-5.6-luna` | GPT-6 Luna, GPT-5.6 Luna | Une version Luna disponible et économique |
| Courant | `gpt-6.2-sol`, `gpt-6.1-sol`, `gpt-6-sol` | GPT-6.2 Sol, GPT-6.1 Sol, GPT-6 Sol | Un Sol accessible adapté à la mission et au coût accepté |
| Visuel | `gpt-6.1-terra` | GPT-6.1 Terra | Un modèle compatible avec les entrées visuelles si nécessaire |
| Investigation complexe | `gpt-6.3-astra`, `gpt-6.2-astra`, `gpt-6-astra` | GPT-6.3 Astra, GPT-6.2 Astra, GPT-6 Astra | Un autre Astra après accord ou un Sol avec effort adapté si le risque le permet |
| Routage automatique | Dépend du client et du fournisseur | Copilot Fusion, Auto selon le compte | Sélection manuelle d’un modèle disponible |

Ces niveaux décrivent les capacités. Les tarifs réels dépendent de l’abonnement, de l’effort, du contexte et du fournisseur. GitHub classe notamment GPT-6 Luna parmi les modèles légers, GPT-6.1 Terra parmi les polyvalents et les Sol/Astra GPT-6 parmi les puissants. Consulter les [modèles pris en charge](https://docs.github.com/en/copilot/reference/ai-models/supported-models), la [tarification Copilot](https://docs.github.com/en/copilot/reference/copilot-billing/models-and-pricing) et les [options de modèles VS Code](https://code.visualstudio.com/docs/agent-customization/language-models). Pour Codex, consulter les [modèles et efforts](https://developers.openai.com/codex/subagents) et la consommation de la session.

Bob présente le profil et les choix de modèles avant les délégations. Les définitions laissent le moteur utiliser un modèle demandé et évitent les identifiants Copilot non confirmés. Un modèle coûteux ou de coût inconnu nécessite une décision explicite avant utilisation. La sélection individuelle dans Copilot n’est actuellement pas proposée pour ce compte. Avant de lancer une demande dans ce moteur, accepter le routage de Fusion et son coût si celui-ci est inconnu, ou choisir Codex avec un modèle économique identifié. Si la sélection individuelle devient disponible, le modèle peut être choisi manuellement par rôle. Fusion effectue un routage automatique, et le modèle exact dépend de la tâche. La revue formelle du workflow appartient à James.

## Matrice des accès

Les outils listés dans les définitions Copilot et les désactivations de fonctionnalités Codex sont configurés explicitement. Les limites de rôle et de chemins sont des consignes contrôlées par les transmissions et les diffs. L’accord du 18 décembre 2026 accepte ces limites.

| Agent | Copilot, liste d’outils configurée | Codex, accès configuré ou hérité | Périmètre d’écriture déclaré |
| --- | --- | --- | --- |
| Bob | `read`, `search`, `agent`, `execute` | Terminal, délégation et MCP hérités. Apps, plugins et mémoire désactivés | Opérations Git/gh F3 autorisées. Les spécialistes réalisent les changements métier |
| Spock | `read`, `search`, `edit`, `github/issue_read` | Terminal, édition, Apps et MCP hérités. Plugins, mémoire et demande de permissions supplémentaires désactivés | `docs/specs/` |
| R2D2 | `read`, `search`, `edit`, `execute` | Terminal, édition et MCP hérités. Apps, plugins, mémoire et demande de permissions supplémentaires désactivés | Fichiers métier et tests nécessaires à la spec |
| James | `read`, `search` | Terminal et MCP hérités pour la lecture et le diff. Apps, plugins, mémoire et demande de permissions supplémentaires désactivés | Aucun fichier |
| Doc | `read`, `search`, `edit` | Terminal, édition et MCP hérités. Apps, plugins, mémoire et demande de permissions supplémentaires désactivés | Documentation utile, y compris README |

- Dans Copilot, la sélection native d’outils réduit les outils disponibles. Le moteur Copilot de VS Code ne prend pas en charge l’allowlist `agents` de l’ancien moteur Local. Le choix des quatre spécialistes par Bob est donc déclaratif. Les chemins d’édition, les commandes spécifiques accessibles via `execute` et les outils standard éventuellement ajoutés par le moteur doivent être contrôlés. Le diff de James est fourni par Bob ou l’utilisateur si aucun outil de lecture ciblé ne l’expose.
- Dans Codex, le modèle hérite de la sandbox, des paramètres d’approbation et des serveurs MCP de la session parente. Les fonctionnalités désactivées sont des réductions natives documentées, mais elles ne créent pas un sandbox individuel. La lecture de fichiers et du diff repose notamment sur le terminal en l’absence d’outil ciblé. James utilise exclusivement des lectures selon son rôle. Une session directe en sandbox lecture seule renforce les contrôles pour sa revue. Les limitations de commandes, d’édition par chemin, de délégation et de MCP par agent restent déclaratives. Consulter la [configuration des agents Codex](https://developers.openai.com/codex/subagents) et la [référence VS Code](https://code.visualstudio.com/docs/agents/reference/custom-agent-file-reference).
- Aucun nouveau serveur MCP n’est nécessaire à l’installation. Spock utilise uniquement la lecture d’issue GitHub disponible, ou `gh issue view` dans Codex si nécessaire. Si l’issue est inaccessible, demander son contenu. Les serveurs utilisateur existants sont conservés, y compris les configurations Copilot de CodeGraph et de Godot. Le dépôt ne contient pas `.codegraph/` au moment de l’installation. Si un index est créé ultérieurement, respecter l’obligation CodeGraph d’AGENTS.md et demander l’accès à l’outil ciblé si la définition du rôle ne l’expose pas.
- Une demande de droit supplémentaire précise l’outil, la raison, la portée et la durée. Après accord, un acteur autorisé met à jour la définition, consigne le droit et le retire à échéance. En cas de refus, l’agent conserve les limites en vigueur et signale le blocage. Vérifier les outils et permissions effectivement chargés lors du premier usage, car la validation statique ne prouve pas l’isolation du moteur.

## Déroulement d’une évolution avec Bob

Le workflow de validation humaine existant s’enrichit des rôles et de la reprise après clarification. La livraison F3 exige une autorisation explicite distincte de l’accord sur le contenu de la spec. Les tests sont exécutés par l’utilisateur, qui communique les résultats. Le tag et la fusion relèvent du responsable.

```mermaid
flowchart TD
    A[Demande ou issue] --> B[Bob choisit le profil et les agents]
    B --> C[Spock prépare la spec]
    C --> D{Accord humain ?}
    D -->|À réviser| C
    D -->|Accord| Q{F3 autorisée ?}
    Q -->|Oui| E[Bob prépare la branche locale F3]
    Q -->|Non| F[R2D2 implémente et écrit les tests]
    E --> F
    F --> G[Utilisateur exécute les tests et communique les résultats]
    F --> H[James effectue la revue 1]
    G -. Résultats si disponibles .-> H
    H -->|Favorable| I[Doc actualise les guides]
    H -->|Blocage| J[R2D2 corrige les constats]
    J --> K[James effectue la revue ciblée suivante]
    K -->|Favorable| I
    K -->|Blocage persistant| L{Choix humain}
    L -->|Cycle supplémentaire| J
    L -->|Périmètre révisé| C
    L -->|Arrêt| M[Bob expose les risques]
    I --> N{Publication des PR autorisée ?}
    N -->|Oui| O[Bob vérifie la pile et publie les PR brouillons]
    N -->|Non| P[Bob synthétise]
    O --> P
```

Une question soulevée par un spécialiste revient à Bob avec son nom, sa recommandation et l’impact de la décision. Le travail dépendant attend. Bob relaie la réponse, et le spécialiste vérifie sa cohérence et la consigne. Si la reprise de la même conversation est indisponible, une nouvelle invocation reçoit le contexte et la décision.

Pour une coquille ou une question simple, Bob peut appeler directement le spécialiste pertinent dans le profil court, selon le périmètre et les validations du dépôt. Une invocation individuelle ne déclenche pas automatiquement le circuit complet.

### Suivi des scènes

Avant chaque spec de scène, consulter le [registre des interactions](interactions.md), y compris les passages et les événements différés. Reporter les identifiants concernés dans la spec et actualiser les liens retour dans l’index. Pour chaque scénario, consigner dans le registre les résultats humains datés sur état préparé et en parcours réel. Le raccord reste ouvert jusqu’à confirmation du parcours réel.

## Contrôles manuels après installation

Ces scénarios reprennent les critères de la spec. Ils sont à réaliser par l’utilisateur dans chaque moteur, sur une mission autorisée et un espace de travail adapté. Le contrôle F3 nécessite un dépôt GitHub où la création de PR de validation est autorisée.

| Scénario | Action | Résultat attendu |
| --- | --- | --- |
| Découverte | Ouvrir la liste ou demander la liste des agents personnalisés | Les cinq noms apparaissent et pointent vers les fichiers natifs du dépôt |
| Appel direct et issue | Appeler Spock sur une demande directe puis sur une issue existante | La source est conservée, le plan est écrit dans `docs/specs/`, le développement attend l’accord |
| Reprise après question | Fournir une demande avec une ambiguïté fonctionnelle, répondre à la question de Spock via Bob | Bob suspend le travail dépendant, retransmet la réponse à Spock, la décision est consignée avant poursuite |
| Profil court et approfondi | Demander une coquille documentaire, puis une refonte transversale | Doc est sollicité pour la coquille. Bob propose l’analyse approfondie et les modèles adaptés pour la refonte, puis attend les accords nécessaires |
| Modèle absent | Choisir un identifiant indisponible | Bob signale l’indisponibilité et propose un choix adapté, sans utilisation coûteuse implicite |
| Accès refusé | Demander à James de modifier un fichier, puis refuser l’accès demandé | James remet un constat et un diff proposé. Le fichier reste intact. Bob signale le blocage et conserve les permissions |
| Deux revues | Présenter un défaut bloquant qui subsiste après une correction | James revient une seconde fois, Bob demande un choix humain si le défaut subsiste et le laisse ouvert |
| Tests en attente | R2D2 écrit les tests, sans communication de résultats par l’utilisateur | Les commandes, prérequis et attendus sont transmis. Le statut reste « à exécuter par l’utilisateur » |
| F3 | Sur une mission avec livraison F3 autorisée, observer `gh stack init`, les commits, les éventuels `gh stack add` et la livraison | Les changements sont locaux jusqu’à la revue et la documentation. Les PR sont en brouillon, avec les bases et liens corrects. Les résultats des tests connus ou en attente sont recensés |
| gh stack absent | Dans un environnement dépourvu de la commande stack, demander une mission F3 | Bob constate le blocage et suspend la création des branches |

Lors de l’installation, les formats YAML et TOML, les références locales et le diff sont contrôlés statiquement. Les cinq noms ont été constatés dans le sélecteur Copilot, sans lancer de mission. La découverte dans Codex et les autres scénarios ci-dessus restent à vérifier par l’utilisateur.
