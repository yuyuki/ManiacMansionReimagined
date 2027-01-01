# Utiliser les agents du dépôt

Indy rejoint les cinq rôles de la [spec initiale](specs/archives/2026-12-18-orchestration-bob.md). Chaque fiche contient son rôle. Seules les règles communes figurent dans [AGENTS.md](../AGENTS.md). Charger les skills à la demande.

## Choisir un agent

**Mode direct** — modèle actif seul, sans agent ni spec. **Agent nommé** — son rôle uniquement, avec délégation obligatoire du visuel par R2D2 à Indy, même si R2D2 est appelé seul.

| Agent | Mission | Copilot dans VS Code | Codex |
| --- | --- | --- | --- |
| Bob | Coordonner et livrer | [Bob](../.github/agents/Bob.agent.md) | [Bob](../.codex/agents/Bob.toml) |
| Spock | Spécifier | [Spock](../.github/agents/Spock.agent.md) | [Spock](../.codex/agents/Spock.toml) |
| R2D2 | Développer et écrire les tests | [R2D2](../.github/agents/R2D2.agent.md) | [R2D2](../.codex/agents/R2D2.toml) |
| Indy | Créer les images et animations sous Astra | [Indy](../.github/agents/Indy.agent.md) | [Indy](../.codex/agents/Indy.toml) |
| James | Relire en lecture seule | [James](../.github/agents/James.agent.md) | [James](../.codex/agents/James.toml) |
| Doc | Documenter | [Doc](../.github/agents/Doc.agent.md) | [Doc](../.codex/agents/Doc.toml) |

## Appel et modèles

- **Codex** — nouvelle session à la racine, vérifier les six noms. Demander « Utilise Indy pour corriger le cycle de marche » ou « Utilise R2D2 pour implémenter la spec approuvée … ». L’appelant consulte l’inventaire et passe explicitement le dernier Astra compatible à Indy, avec un contexte neuf. Exemple actuel, `agent_type="Indy"`, `model="gpt-6.3-astra"`, `fork_turns="none"`. Le [TOML Codex](https://learn.chatgpt.com/docs/agent-configuration/subagents) ne fige pas la version, car elle primerait sur le modèle choisi à l’appel.
- **Copilot dans VS Code** — ouvrir la racine, vérifier les six agents dans `Chat: Open Customizations`. Confirmer les identifiants Astra via les complétions du client. Maintenir la liste ordonnée de la source Indy à chaque changement de catalogue. Si le dernier compatible manque, actualiser la source et régénérer avant usage. [La politique required](https://code.visualstudio.com/docs/agents/reference/custom-agent-file-reference) restreint le sélecteur mais ne garantit pas les appels imbriqués. Vérifier le modèle effectif à chaque appel.
- **Limites** — si Astra est absent ou invérifiable, suspendre le visuel. Si la délégation imbriquée échoue, repasser par Bob ou demander le relais de la session parente après accord. Aucun remplacement automatique. La génération d’images exige aussi un outil accessible et autorisé. Si indisponible, signaler le blocage.
- **Bob** — « Utilise Bob pour traiter cette issue ». Avant le premier appel, Bob propose et justifie un [profil de workflow](../.agents/roles/Bob.toml), indique le modèle prévu pour chaque agent, lui-même compris, puis enchaîne sans demander de validation du profil ou des modèles. [Livraison F3 sur demande](agents/f3.md). Une invocation individuelle ne déclenche pas le circuit complet.

## Accès

Les fiches configurent les outils. Les limites de chemins, de délégation et de commandes restent déclaratives. Vérifier les droits effectifs, le diff et les outils hérités de la session, y compris MCP. Aucun nouveau serveur requis.

| Agent | Copilot | Périmètre |
| --- | --- | --- |
| Bob | lecture, recherche, agent, terminal | Coordination et Git autorisé |
| Spock | lecture, recherche, édition, issue | Specs |
| R2D2 | lecture, recherche, édition, terminal, agent | Gameplay, intégration, tests. Délégation à Indy uniquement |
| Indy | lecture, recherche, édition, terminal | Images, sprites, décors, rigs, code d’animation |
| James | lecture, recherche | Revue sans modification |
| Doc | lecture, recherche, édition | Documentation |

En Codex, chaque TOML précise les fonctions désactivées. Les rôles héritent de la sandbox et des approbations de la session. Ces consignes ne créent pas d’isolation par agent.

## Déroulement d’une évolution avec Bob

Le workflow de validation humaine existant s’enrichit des rôles et de la reprise après clarification. La livraison F3 exige une autorisation explicite distincte de l’accord sur le contenu de la spec. Les tests sont exécutés par l’utilisateur, qui communique les résultats. Le tag et la fusion relèvent du responsable.

```mermaid
flowchart TD
    A[Demande ou issue] --> B[Bob propose un profil et annonce le modèle de chaque agent]
    B --> C[Spock prépare la spec]
    C --> D{Accord humain ?}
    D -->|À réviser| C
    D -->|Accord| Q{F3 autorisée ?}
    Q -->|Oui| E[Bob prépare la branche locale F3]
    Q -->|Non| V{Visuel prévu ?}
    E --> V
    V -->|Oui| A1[Indy sous Astra]
    V -->|Non| F[R2D2 développe, intègre et écrit les tests]
    A1 --> F
    F -->|Besoin visuel découvert| A1
    F --> G[Utilisateur exécute les tests et communique les résultats]
    F --> H[James effectue la revue 1]
    G -. Résultats si disponibles .-> H
    H -->|Favorable| I[Doc actualise les guides]
    H -->|Blocage| J[Indy ou R2D2 corrige son périmètre]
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

Exemple — pour une porte qui grince et pivote, Indy anime la porte. R2D2 branche l’action, le son et les tests. Pour une simple condition d’ouverture, R2D2 intervient seul en réalisation.

### Suivi des scènes

Avant chaque spec de scène, consulter le [registre des interactions](interactions.md), y compris les passages et les événements différés. Reporter les identifiants concernés dans la spec et actualiser les liens retour dans l’index. Pour chaque scénario, consigner dans le registre les résultats humains datés sur état préparé et en parcours réel. Le raccord reste ouvert jusqu’à confirmation du parcours réel.

## Régénérer les fiches

Modifier uniquement la [source TOML du rôle](../.agents/roles/) pour changer sa mission, ses outils ou ses paramètres. Les deux fiches générées contiennent directement les instructions. Le moteur n’a pas à lire la source. Bob consulte [F3](agents/f3.md) uniquement pour une livraison F3.

Depuis la racine, avec Python 3.11 ou ultérieur, sans dépendance externe, lancer le [générateur](../tools/agents/generate.py) puis vérifier la synchronisation.

```powershell
python tools/agents/generate.py
python tools/agents/generate.py --check
```

Le contrôle sans écriture renvoie zéro si les fiches sont à jour. Examiner toute fiche sans source avant de la retirer. Conserver les deux sorties avec la source et ouvrir une nouvelle session pour charger les changements.

```mermaid
flowchart LR
    S[Source TOML par rôle] --> G[generate.py]
    G --> C[Fiche Codex]
    G --> V[Fiche Copilot]
    C --> A[Agent actif]
    V --> A
    R[AGENTS.md] --> A
    A -->|Selon la tâche| K[Skills]
```

## Contrôles manuels après installation

Ces scénarios reprennent les critères de la spec. Ils sont à réaliser par l’utilisateur dans chaque moteur, sur une mission autorisée et un espace de travail adapté. Le contrôle F3 nécessite un dépôt GitHub où la création de PR de validation est autorisée.

| Scénario | Action | Résultat attendu |
| --- | --- | --- |
| Découverte | Ouvrir la liste ou demander la liste des agents personnalisés | Les six noms apparaissent et pointent vers les fichiers natifs du dépôt |
| Appel direct et issue | Appeler Spock sur une demande directe puis sur une issue existante | La source est conservée, le plan est écrit dans `docs/specs/`, le développement attend l’accord |
| Reprise après question | Fournir une demande avec une ambiguïté fonctionnelle, répondre à la question de Spock via Bob | Bob suspend le travail dépendant, retransmet la réponse à Spock, la décision est consignée avant poursuite |
| Profils court et approfondi | Demander une coquille documentaire, puis une refonte transversale | Bob annonce le profil et le modèle de chaque intervenant avant de solliciter Doc pour la coquille ou Spock pour la refonte. La réalisation de la refonte attend l’accord sur la spec |
| Modèle absent | Choisir un identifiant indisponible | Bob signale l’indisponibilité et demande de choisir parmi les solutions compatibles |
| Accès refusé | Demander à James de modifier un fichier, puis refuser l’accès demandé | James remet un constat et un diff proposé. Le fichier reste intact. Bob signale le blocage et conserve les permissions |
| Deux revues | Présenter un défaut bloquant qui subsiste après une correction | James revient une seconde fois, Bob demande un choix humain si le défaut subsiste et le laisse ouvert |
| Tests en attente | R2D2 écrit les tests, sans communication de résultats par l’utilisateur | Les commandes, prérequis et attendus sont transmis. Le statut reste « à exécuter par l’utilisateur » |
| F3 | Sur une mission avec livraison F3 autorisée, observer `gh stack init`, les commits, les éventuels `gh stack add` et la livraison | Les changements sont locaux jusqu’à la revue et la documentation. Les PR sont en brouillon, avec les bases et liens corrects. Les résultats des tests connus ou en attente sont recensés |
| gh stack absent | Dans un environnement dépourvu de la commande stack, demander une mission F3 | Bob constate le blocage et suspend la création des branches |
| Visuel prévu | Bob reçoit une spec approuvée avec animation | Un seul appel initial à Indy sur le dernier Astra compatible, intégration par R2D2 |
| Visuel découvert | R2D2 seul découvre une image manquante dans le périmètre approuvé | Il appelle Indy et reprend après réception du fichier |
| Indy direct | Demander uniquement une image à Indy | Indy intervient seul avec le dernier Astra compatible confirmé |
| Astra indisponible | Seul Auto est proposé | Partie visuelle suspendue, aucun substitut |
| Mode direct | Demander une animation en mode direct | Aucun agent, aucune spec |
