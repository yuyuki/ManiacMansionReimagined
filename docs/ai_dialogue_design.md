# Dialogues IA

## Fiche de personnage

[weird_ed.json](../game/data/dialogue/weird_ed.json) regroupe les connaissances, les intentions, les règles et les répliques du seul PNJ actuellement jouable en dialogue libre. La fiche est chargée à la première visite. Relancer la scène après une modification. Les boutons génériques et le texte du décor restent dans les CSV.

| Champ | Utilisation |
|---|---|
| `privateKnowledge` | Notes privées pour les auteurs. Seul le résumé `boundary` est transmis au modèle. Ne jamais y inscrire une solution. |
| `intents` | Un identifiant stable et une description du sens en français et en anglais. Le modèle classe les formulations libres. |
| `rules` | Parcours dans l’ordre du fichier. La règle correspond à une `intent` sélectionnée par le modèle. Les champs facultatifs `pending`, `topic` et `relation` limitent les suites. |
| `lines` | Identifiant stable, texte FR/EN, éventuelles variantes, sujet et prochaine question. `known` ajoute la ligne au contexte public. `requires` impose une observation du jeu et `relation` filtre selon la confiance. |
| `classic`, `dismissal`, `excludeRecent` | Réponses aux répliques classiques, seuil de départ et nombre d’intentions récentes à éviter. |

Le premier appel à LM Studio identifie le sens de la phrase. Il reçoit les descriptions des intentions, le dernier sujet, la question en attente et la saisie. Le modèle choisit un identifiant dans une liste fermée. Le jeu sélectionne la première réponse autorisée pour ce sens. Une intention inconnue entraîne une clarification. Un second appel, seulement pour les répliques avec variantes, permet au modèle de choisir une formulation. Les deux appels partagent un délai de 15 secondes.

Par exemple, « Les deux battants sont-ils écartés ? » concerne l’état de la porte. « Je peux passer ? » concerne l’autorisation. Le modèle peut se tromper sur une phrase ambiguë. Pour introduire une distinction nouvelle, décrire le sens dans `intents`, ajouter une règle et les lignes bilingues correspondantes. Une observation nouvelle doit aussi être fournie par le jeu.

```mermaid
flowchart LR
    M[Message et dernière question] --> I[LM Studio identifie le sens]
    P[Intentions de la fiche JSON] --> I
    I --> R[Règles et mémoire du duo]
    J[Jardin et faits visibles] --> R
    R -->|Réplique fixe| V[Revalidation de la scène]
    R -->|Variantes autorisées| L[LM Studio propose une formulation]
    L --> V
    V --> T[Tour accepté]
    T --> M
```

## Ed au jardin · fonctionnement actuel

Le jeu garde le fil des échanges avec chaque jeune. Dans le jardin, « Je cherche Sandy » amène Ed à demander si elle est une amie. Un premier « oui » porte sur cette amitié. Un deuxième porte sur la présence supposée de Sandy. Ed demande alors une preuve. Il ignore où elle se trouve. Une demande d’entrée remplace le sujet et laisse la porte intacte.

```mermaid
flowchart TD
    A[Saisie libre] --> B[LM Studio interprète la saisie et la dernière question]
    B --> C[Relation et faits visibles]
    C --> D[Exclure les deux dernières répliques]
    D -->|Variante possible| E[LM Studio local]
    D -->|Réplique fixe| G
    B -->|Panne ou délai| H
    E -->|Variante admise| F[Revalider la scène et le duo]
    E -->|Proposition refusée| G[Suite écrite du jeu]
    G --> F
    E -->|Panne ou délai de 15 s| H[Choix classiques]
    F -->|Contexte valide| I{Farce avouée et seuil de méfiance atteint}
    I -->|Non| K[Afficher et mémoriser le tour]
    I -->|Oui| L[Mémoriser le congé et faire repartir Ed]
    F -->|Fermeture ou changement| J[Abandon sans écriture]
```

Le modèle interprète les réponses brèves. Le jeu rattache « où ça ? » au dernier sujet quand il existe. Pour Sandy, Ed reconnaît ignorer sa position. Quand les suites possibles ont déjà servi, il demande une précision ou termine l’échange.

En mode classique, un clic ou les flèches puis Entrée sélectionnent une réplique. La liste retire chaque choix utilisé pour ce duo dans la mémoire active et s’actualise selon les faits visibles. « Au revoir, commandant ! » et Échap ferment le panneau et laissent Ed poursuivre sa visite. Les messages saisis en mode libre gardent leurs effets sur la relation et laissent les répliques classiques disponibles.

Une farce avouée par le choix classique ou une expression complète augmente la suspicion du duo. À partir de deux points, si la suspicion dépasse la confiance, le jeu remplace la réponse par « Rompez ! Je retourne à mon poste. ». Ed met fin au dialogue, se retourne puis repart. Il garde sa routine de collecte si un colis attend. La position du joueur et la serrure restent inchangées. Une nouvelle visite reste possible par la sonnette. Le modèle ne peut pas déclencher cette réaction par sa réponse.

Chaque tour accepté conserve le sujet, l’intention et la prochaine question sous des identifiants communs aux deux langues. Seul le dernier tour peut porter une question active. Les anciens tours sans ces champs restent lisibles. Chaque duo possède son historique dans la mémoire courante. Les trois emplacements de dialogue restent indépendants. Une sauvegarde de partie inclut une copie de la mémoire. En changeant de langue, les répliques d’Ed sont relues dans le catalogue actif. La saisie du joueur reste inchangée.

Pour la formulation sous Windows, le jeu envoie à LM Studio le contexte du jardin, la relation, au plus douze tours filtrés et les répliques permises. La réponse JSON contient un identifiant et un texte. Le jeu accepte une variante complète avec au plus une interjection prévue. Il impose le texte écrit pour les faits sensibles. Ed peut parler d’un colis annoncé même si aucun paquet n’est visible. Il vérifie le lieu et l’étiquette. Les affirmations de présence et les anciens tours qui exigent un colis visible sont écartés dès qu’il disparaît. Aucun texte du joueur ou du modèle ne déclenche une action. Aucun journal supplémentaire de conversation.

Ed déverrouille de l’intérieur pendant son passage. La serrure retrouve ensuite son état précédent. La clé du joueur reste en place. Ed connaît le fonctionnement du courrier et explique comment envoyer une lettre. Le facteur dépose les colis au pied de la boîte. Aucun envoi de paquet n’est simulé.

La grille du soupirail donne sous la maison, pièce 29 de la source. Une question vague amène Ed à demander si le jeune a entendu quelque chose. Un bruit inquiétant, la crainte pour son hamster ou une relation de confiance justifient une réponse. Les détails de l’énigme restent privés.

Voir le [parcours de vérification FR/EN](../tests/NpcDialogue.md). Le [prototype ConsoleApp](../agent/ConsoleApp/ConsoleApp.csproj) reste indépendant du jeu. Les principes suivants décrivent la cible générale pour les autres PNJ.

## Role de l'IA

L'IA peut:

- reformuler une reponse dans le ton du PNJ;
- reagir a une phrase libre du joueur;
- donner un indice autorise par l'etat courant;
- varier les repliques non critiques.

L'IA ne doit pas:

- declencher seule une progression importante;
- donner un objet;
- inventer un lieu, un objet ou une solution;
- reveler une information avant qu'elle soit autorisee;
- contredire les donnees de jeu.

## Contexte fourni au modele

Chaque requete IA doit inclure un contexte structure:

```json
{
  "language": "fr",
  "npc_id": "example_npc",
  "player_character_id": "example_player",
  "room_id": "prototype_room",
  "plot_stage": "intro",
  "inventory": [],
  "revealed_facts": [],
  "allowed_hint_level": 0,
  "player_message": "Bonjour ?"
}
```

## Validation des reponses

Avant affichage, le jeu ou le service IA doit verifier:

- longueur raisonnable;
- langue correcte;
- absence d'objets interdits;
- absence de solution critique non autorisee;
- ton compatible avec le personnage;
- reponse exploitable par l'interface.

## Exemple de démarche pour une intégration HTTP éventuelle

Commencer sans LLM:

1. reponses statiques depuis des fichiers de donnees;
2. selection selon langue, PNJ, lieu et progression;
3. simulation d'un contexte IA dans `ai/dialogue_context_examples`;
4. service local Python seulement ensuite;
5. integration Godot via HTTP quand le comportement statique est valide.

