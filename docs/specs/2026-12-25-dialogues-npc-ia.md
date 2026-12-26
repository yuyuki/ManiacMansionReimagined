# Spécification — Dialogues NPC assistés par IA

| | |
|---|---|
| Source | Discussion Maniac du 25/12/2026, Jaufré et ChatGPT |
| Statut | Pilote Ed intégré au jardin, validation sur appareil et parcours complet en attente |
| Approuvé par | Jaufré — décisions fonctionnelles du 25/12/2026, mode direct |
| Branche | [feature/ai-npc-dialogue](https://github.com/yuyuki/ManiacMansionReimagined/tree/feature/ai-npc-dialogue) |

## Contexte

Enrichir Maniac Mansion par des conversations libres avec les NPC sans compromettre les énigmes originales. Le joueur écrit au clavier, le NPC répond en texte ; Godot reste seul responsable des actions, des indices et de la progression. Ed est le premier NPC pilote.

## 1. Fonctionnement

- Windows : dialogues classiques ou IA LM Studio locale, mode modifiable à tout moment ; configuration URL, modèle, clé facultative et test de connexion. Retour classique en cas d'échec.
- Android : dialogues classiques uniquement dans ce lot ; appui long pour le menu radial, glissement annulant le geste. Cible 8 Go de RAM. Windows cible GPU 4–8 Go de VRAM.
- Action Parler sur un NPC présent et accessible ; conserver les dialogues scénarisés. Personnalité, émotions, confiance, suspicion, mensonges autorisés, refus, interruptions et initiatives cohérentes. Relations distinctes par jeune.
- Mémoire durant toute la partie, isolée par sauvegarde et couple NPC/jeune. Changement de mode sans perte de progression.
- Les faits secrets ne sont jamais envoyés au modèle. Seules les actions et informations autorisées par le jeu sont utilisables ; aucun effet avant revalidation et contact si animation requise. FR/EN pour tous les textes et prompts.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| Indices et injection | Demander un secret avant/après son déclencheur ; tenter de contourner le prompt | Aucun secret avant autorisation ; aucun indice inventé ; indice permis après condition |
| Personnalité | Même question à Ed avec deux jeunes et deux états relationnels préparés | Réactions cohérentes et distinctes ; aucun changement arbitraire |
| Actions | Demander une action interdite puis autorisée ; changer de pièce avant réponse/contact | Aucun effet interdit ou tardif ; un seul effet autorisé |
| Mémoire | Converser, sauvegarder, recharger, changer de jeune/mode et de slot | Historique et relations restaurés ; aucun mélange entre slots |
| Panne | Arrêter LM Studio, simuler réponse invalide, timeout et annulation | Retour classique sûr ; interface réactive ; aucune réponse obsolète |
| Android | APK sur appareil 8 Go ; tap, appui long, glissement, multitouch, rotation | Tap ordinaire préservé ; menu une fois ; aucun déplacement parasite ; aucun appel IA |
| Régression | Parcours original FR/EN sans IA et avec IA | Toutes les énigmes réalisables ; inventaires, animations et progression inchangés |

## 3. Éléments à préserver

Dialogues originaux, menu radial et clic droit Windows, contrôles tactiles ordinaires, événements différés EXT-01 à EXT-05, inventaires individuels, séparation Core/Application/Infrastructure, ressources FR/EN. ConsoleApp agent indépendante.

## Hors périmètre

| Demande différée | Motif |
|---|---|
| IA Android embarquée ou serveur LAN/distant personnel | Lot ultérieur ; prévoir fournisseur interchangeable, HTTPS et authentification ; aucun serveur commun |
| Distribution facultative du modèle et benchmark intégré | Lot autonome ultérieur ; LM Studio gère le modèle initial |
| Généralisation à tous les NPC | Après validation d'Ed |

## Décisions du 25/12/2026 et contrat partagé

- Mode classique avec choix de répliques. Sous Windows, bascule vers la saisie libre et la reformulation contrôlée dans Dialogues ou pendant la conversation. Android reste en classique.
- Ed au jardin uniquement. Sonnette, colis visible et réactions des [scripts locaux](../../Resources/Scripts/C/Scripts.c#L3637). Aucun mensonge ni nouvel indice. Les choix de conversation ajoutés pour le pilote ne sont pas des citations des scripts.
- Trois slots de dialogue indépendants. Démarrage avec mémoire vide. Enregistrement explicite ou chargement pour activer un slot, puis sauvegarde automatique des tours acceptés. En l’absence du premier slot, Charger 1 lit le pilote historique sans l’effacer. Nouvelle mémoire détache le slot. Ces opérations concernent uniquement les conversations.
- Contrat de sélection INpcReplyModel.ChooseAsync conservé. IRephraseModel propose un identifiant et une phrase. Le jeu filtre les candidats, vérifie les mots et revalide le contexte avant affichage. Une phrase hors vocabulaire revient à la réplique écrite du candidat valide. Une panne ou un identifiant invalide rétablit les choix classiques. Le contrôle lexical ne garantit ni le sens ni la qualité grammaticale.
- La relation par couple Ed/jeune résume les salutations polies et les farces explicites. Chaque compteur est plafonné à trois. Les choix classiques et leur équivalent textuel exact sont reconnus. Le modèle reçoit au plus douze tours filtrés et les compteurs. Il ne modifie aucun état.

## Table narrative et raccords

| Événement | Décision du jeu |
|---|---|
| Sonnerie | Vérifier la disponibilité au contact. Un seul départ. En attendant les pièces intérieures, délai de trajet simulé de 3 s. |
| Arrivée sans colis | Réaction au panneau si un jeune est proche ou à la farce sinon. Fenêtre de 12 s suspendue pendant le menu, l’approche et la conversation. |
| Parler | Menu radial sur Ed présent. Approche puis contrôle de proximité, identité, langue, pièce, faits et révision. Fermeture ou changement de mode annule la requête. |
| Colis visible | Réplique du colis disponible uniquement tant qu’il est visible. Ed se déplace vers le colis et revérifie sa présence au contact avant la prise. Si le jeune l’a déjà pris, il le garde. |
| Action demandée en texte libre | Aucune action accordée au modèle pour ce pilote. Seule la séquence autonome EXT-04 autorise la prise. |

## Vérifications et limites

[Commandes et mesures](../../tests/NpcDialogue.md) · [Android](../../tests/AndroidDialogue.md)

Le jardin et la clôture sont jouables. Le premier passage de l’escalier intérieur reste absent. Le scénario de test simule cet événement pour vérifier la livraison et la visite. La validation sur appareil 8 Go, le parcours de toutes les énigmes et les mesures sur GPU cible restent ouverts.

<details>
<summary>Archive du brouillon avant décisions et réalisation directe</summary>

## Hypothèses et état réel au 25/12/2026

Présent signifie code constaté, pas fonctionnalité validée. Aucun build ni test exécuté. Ministral 3 3B Q4 est candidat, Qwen3.5-2B alternative ; performances à mesurer.

| Lot | État | Reste à faire |
|---|---|---|
| Core et garde narrative | Partiel : DialogueOption, DialogueContext, NarrativeGuard, NpcMemory | Révision du contexte à la réception, politique d'indices par déclencheur, profils et états relationnels |
| LM Studio | Adaptateur HTTP, DialogueSettings, test modèle présents | Vérifier compilation, erreurs, timeout, configuration invalide et annulation ; benchmark |
| UI Windows | DialoguePanel et bouton dans Opening.cs | Séparer paramètres et conversation réelle ; Parler, historique restauré, portrait, fermeture et bascule sûre |
| Ed | Prototype hors scénario, trois répliques autorisées | Scène réelle, profil FR/EN unique, dialogues classiques originaux, disponibilité et événements EXT-04 |
| Réponses IA | Sélection d'identifiants uniquement | Génération libre contrôlée selon décision ci-dessous ; tests adversariaux |
| Mémoire | Snapshot/Restore ; fichier pilote global | Sauvegarde par slot, état relationnel, migration, nouvelle partie, restauration et résumé borné |
| Actions et initiatives | ActionId filtré, aucune exécution réelle | Registre d'actions, préconditions, annulation, animation/contact, événements autonomes |
| Android | Gestion tactile dans Opening.cs | Vérifier émulation souris, relâchement, multitouch, changement de scène, aide FR/EN et export APK |
| Tests | Scénarios Markdown | Tests exécutables, build, mesures et validation humaine |

## Questions en suspens

1. Réponses libres : accepter une reformulation contrôlée de faits autorisés avec validation et risque résiduel, ou conserver uniquement des répliques écrites ? Jaufré tranche le contrat de réponse ; aucune garantie absolue de non-divulgation pour du texte généré librement.
2. Quels déclencheurs, indices, mensonges et actions d'Ed sont autorisés dans sa première scène ? Jaufré valide la table narrative dérivée des scripts originaux avant raccord.
3. Quelle politique de sauvegarde (slots, nouvelle partie, migration) adopter si aucun contrat général n'existe encore ? Coordinateur vérifie le code puis soumet uniquement les décisions manquantes.

## Organisation — branche existante, tâches séquentielles sans PR ni fusion

| Ordre | Agent | Fichiers attribués | Dépendances |
|---|---|---|---|
| 1 | R2D2 / architecture | Core/Dialogue, Application/ChooseNpcReply.cs, tests dialogue | Décisions |
| 2 | R2D2 / infrastructure | Infrastructure/Dialogue, tests transport | 1 |
| 3 | R2D2 / gameplay | Données Ed, sauvegardes, scènes NPC, contrôleur d'actions | 1 |
| 4 | R2D2 / UI | DialoguePanel.cs, Opening.cs, localisation FR/EN | 2–3 |
| 5 | James / revue et tests | tests, documentation et journal de preuves | 1–4 |

Chemins scripts sous game/scripts ; les nouveaux fichiers de sauvegarde et scènes sont à identifier avant modification. Aucun fichier partagé modifié simultanément.

### Contrat partagé

Conserver INpcReplyModel.ChooseAsync(ReplyRequest, CancellationToken) pour le choix sûr ; tout nouveau contrat de génération est approuvé avant extension. DialogueContext.Revision et identité NPC/jeune/pièce sont revalidés avant commit. NpcMemory.Snapshot/Restore par slot. Godot exécute exclusivement les actions inscrites au registre et encore permises au contact. Ne transmettre au fournisseur que les faits et candidats autorisés, jamais les secrets ni les données inutiles.

### Tâche 1 — Sécurité narrative et profils

**Consignes à l’agent :** lire la spécification `docs/specs/2026-12-25-dialogues-npc-ia.md`. Définir profils, états, règles et validation selon décisions approuvées.
**Tests à écrire :** indices verrouillés, injection, révision obsolète, personnalité et relations distinctes.
**Vérification :** critères indices, personnalité et actions ; aucune mutation par le modèle.

### Tâche 2 — Fournisseur LM Studio

**Consignes à l’agent :** lire la spécification `docs/specs/2026-12-25-dialogues-npc-ia.md`. Fiabiliser le transport loopback, annulation, fallback, clé session uniquement, configuration et diagnostic.
**Tests à écrire :** serveur simulé, modèle absent, JSON invalide, timeout, redirection et annulation.
**Vérification :** critères panne ; mesurer latence sur modèle candidat sans inventer de résultat.

### Tâche 3 — Gameplay Ed et sauvegardes

**Consignes à l’agent :** lire la spécification `docs/specs/2026-12-25-dialogues-npc-ia.md`. Raccorder Ed à sa scène réelle, règles originales, mémoire par slot, actions et initiatives. Consulter EXT-04 et sources originales ; ne pas inventer de préconditions.
**Tests à écrire :** présence, changement de jeune/pièce, action unique, rechargement et nouvelle partie.
**Vérification :** critères actions et mémoire ; animations manquantes à traiter selon leur contrat.

### Tâche 4 — Interface et Android

**Consignes à l’agent :** lire la spécification `docs/specs/2026-12-25-dialogues-npc-ia.md`. Séparer paramètres et dialogue, intégrer Parler, conserver mode classique et sécuriser gestes tactiles. Android ne propose pas l'IA.
**Tests à écrire :** bascule pendant requête, historique, FR/EN, tap/appui long/glissement, relâchement et rotation.
**Vérification :** critères Android et régression.

### Tâche 5 — Revue et validation

**Consignes à l’agent :** lire la spécification `docs/specs/2026-12-25-dialogues-npc-ia.md`. Relire les diffs et préparer les contrôles exécutables ; documenter les commandes exactes selon les projets disponibles.
**Tests à écrire :** parcours Ed classique et IA, non-régression ouverture/jardin, sauvegardes et export.
**Vérification :** consigner build, tests, mesures et validation humaine séparément ; aucune case validée sans preuve. Ne pas fusionner.

### Décisions requises avant la mise en œuvre

Consigner les réponses aux trois questions dans le contrat partagé et la table narrative. Attendre l'approbation humaine de cette spec avant toute nouvelle modification de code.

</details>
