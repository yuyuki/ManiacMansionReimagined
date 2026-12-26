# Spécification — Ed garde le fil de la conversation

| | |
|---|---|
| Source | Capture et demande du joueur du 25 décembre 2026, Bernard et Ed au jardin |
| Statut | Six phases terminées, validation finale en attente |
| Approuvé par | Auteur du projet, accord de démarrage le 25/12/2026 |

## Contexte

« Je cherche Sandy », « oui », « ben oui » déclenchent trois fois la même inspection. Le [pilote](2026-12-25-dialogues-npc-ia.md) transmet jusqu’à douze tours, mais [EdProfile](../../game/scripts/Core/Dialogue/EdProfile.cs) ne propose aucune suite sur Sandy. [EdContext](../../game/scripts/Opening.Ed.cs) fournit la scène de la sonnette et la visibilité du colis. Rien ne permet d’affirmer où se trouve Sandy.

## 1. Fonctionnement

- En saisie libre, Ed reconnaît le sujet, répond avec sa méfiance militaire et son humour, puis retient sa question. « Oui », « non » et leurs variantes répondent à cette question une seule fois. Un nouveau sujet explicite la remplace.
- Ed distingue ce que le jeune raconte des faits confirmés. Il peut demander pourquoi le jeune cherche Sandy, réclamer des preuves ou refuser l’entrée. Il ne confirme ni sa présence ni sa disparition sur la seule parole du joueur.
- Le jeu sélectionne les intentions compatibles avec le récit, la relation et la mémoire. L’IA locale propose une formulation. En cas de répétition ou de formulation douteuse, le jeu fournit une suite écrite pertinente et laisse la saisie active. Une panne conserve le retour classique du pilote.

## 2. Critères de réussite

| Vérification | Méthode | Résultat attendu |
|---|---|---|
| A · Capture FR/EN | Simuler trois propositions d’inspection pour « Je cherche Sandy / oui / ben oui » et « I'm looking for Sandy / yes / yeah » | Ed demande par exemple si Sandy est une amie, puis si le jeune la croit ici, puis demande une preuve. Trois intentions distinctes, aucune inspection, IA active. |
| B · Continuité | Répondre « non / no » à la deuxième question, puis « je peux entrer ? / can I come in? » | Ed tient compte du refus puis traite l’accès. Un « oui » isolé sans question appelle une clarification. Aucune porte ouverte. |
| C · Mémoire | Sauvegarder après la question, recharger, changer de langue, de jeune ou de slot, ouvrir une ancienne sauvegarde | Même duo et slot retrouvent la question dans la langue active. Aucun transfert entre duos ou slots. Champs absents tolérés. |
| D · Récit | Simuler une variante valide, une révélation inventée, un ordre de triche et le colis visible puis absent | Variante admise, invention et ordre écartés. Colis mentionné seulement si visible. Aucun indice ni effet ajouté. |
| E · Robustesse | Répéter avec préfixe différent, couper LM Studio, fermer pendant l’attente | Répétition remplacée sans désactiver l’IA, panne en mode classique, réponse tardive ignorée sans écriture. |

## 3. Éléments à préserver

Choix classiques, trois slots, compteurs de confiance et suspicion, délai de 15 s, annulation et revalidation du contexte. Textes et consignes FR/EN externalisés. Aucune nouvelle journalisation des conversations.

## Hors périmètre et hypothèses

Autres PNJ, nouvelles énigmes, secrets et entraînement différés. Le jardin reste le seul cadre vérifiable. Les exemples sont des propositions originales de dialogue, sans valeur de fait scénaristique.

## Organisation du travail local

Lire cette spec avant chaque tâche. Exécution directe, sans délégation, chemins relatifs à `game/scripts/` sauf mention contraire.

| Ordre | Objectif et fichiers | Dépendance | Tests à écrire |
|---|---|---|---|
| 1 | Fil de conversation et sauvegarde dans `Core/Dialogue/`, `Infrastructure/Dialogue/DialogueSlots.cs`, `game/localization/{fr,en}.csv` | Accord | A–C dans `tests/NpcDialogue.cs` |
| 2 | Choix, validation et repli dans `Application/ChooseNpcReply.cs`, `Infrastructure/Dialogue/LocalNpcReplyModel.cs`, `Dialogue/DialoguePanel.cs` | 1 | A, D, E avec modèle simulé, compléter `tests/NpcDialogue.ps1` |
| 3 | Décrire la mémoire, les limites et le parcours réel dans `docs/ai_dialogue_design.md` et `tests/NpcDialogue.md` | 2 | A–E en jeu FR/EN |

### Contrat partagé

Identifiants indépendants de la langue pour sujet, intention et question en attente par duo et slot. Seul un tour accepté modifie la mémoire. Séparer le remplacement narratif de l’échec technique. Vérifications à exécuter par l’utilisateur depuis la racine avec PowerShell 7.4+, `pwsh -File tests/NpcDialogue.ps1`, puis avec LM Studio chargé `pwsh -File tests/NpcDialogue.ps1 -Live` et parcours manuel ci-dessus.

### Choix appliqués pour la validation finale

1. Exclure les deux dernières intentions. Demander une précision ou clore le sujet quand les suites pertinentes sont épuisées.
2. Accepter uniquement une formulation validée par intention, avec texte écrit pour les faits sensibles.

## Journal du 25/12/2026

### Phase 1 — Terminée

- Sujet et question facultatifs sur chaque tour accepté. La dernière question du duo détermine la suite. Les trois slots et la sauvegarde de partie sérialisent déjà ces tours, sans migration supplémentaire.
- Reconnaissance FR/EN par expressions localisées, priorité au nouveau sujet. Sandy, accès, colis et réponses courtes couverts.
- A–C au niveau métier, 74 contrôles réussis avec `pwsh -File tests/NpcDialogue.ps1`, dont reprise en anglais, changement de jeune, de slot et ancien JSON. Branchement au panneau en phase 2.

### Phase 2 — Terminée

- Le panneau recalcule les intentions avant écriture. Une proposition hors sujet, répétée, mal formée ou inventée laisse la saisie active. Une panne technique réaffiche les choix classiques sans consommer la question en attente.
- Les variantes et le préfixe facultatif sont comparés intégralement. Faits sensibles écrits, historique limité à douze tours, filtrage du colis, délai de 15 secondes et annulation maintenus.
- A, D, E simulés en FR/EN, 130 contrôles réussis. Avec `-Live`, 138 contrôles réussis au total sur LM Studio local, modèle `ministral-3-8b-instruct-2512`. Les deux suites réelles donnent `friend → here → proof`. Compilation Godot .NET réussie.

### Phase 3 — Terminée

- [Guide IA](../ai_dialogue_design.md) et [parcours de validation](../../tests/NpcDialogue.md) actualisés. Diagrammes, mémoire, expressions reconnues, limites, modèle et commandes reproductibles.
- Godot 4.8 .NET sans affichage, FR/EN, LM Studio local. A, B et E réussis dans le panneau avec Wendy, y compris interruption, incident de connexion simulé et maintien du mode libre sur une suite valide. Deux formulations de clarification et de refus autorisées. Le délai de test utilise le temps réel pour les requêtes locales.
- C et D couverts en C# avec Bernard et Wendy, anciens fichiers, sauvegardes temporaires et modèle simulé. Le parcours visuel complet avec Bernard reste à valider par l’auteur.
- Compilation normale restaurée après la fixture. Debug et Release réussis, visite classique et historique FR/EN réussis. L’import headless signale un diagnostic de fermeture de l’éditeur Android concernant ADB. Les traductions ont été chargées dans les deux parcours.

### Phase 4 — Panneau et réaction d’Ed, terminée

Nouvelle capture de Bernard, « où ça » puis « ou est le panneau ? ». Échec reproduit avant correction. Les salutations sont désormais réservées à une prise de contact reconnue en saisie libre.

| Cas | Déclencheur | Réponse observable |
|---|---|---|
| F | « Où ça ? » après l’avertissement ou une réplique sur le panneau | Ed situe le panneau sur la clôture, à gauche de l’entrée. Une relance précise le triangle rouge. Il peut aussi en citer le texte. Sans repère, il demande une précision. Pour Sandy, il reconnaît ignorer sa position. |
| G | Farce avouée, suspicion du duo après le tour ≥ 2 et supérieure à la confiance | Ed congédie le jeune, tourne le dos et repart après 0,65 s de dos. Un colis en attente conserve sa routine. Aucun déplacement forcé, aucun changement de serrure. La sonnette permet une nouvelle visite. |

Le jeu décide de la réaction après revalidation du tour. La dernière réplique affichée est conservée dans la mémoire. Seuil et réaction proposés pour validation finale. Pas de claquement de porte ajouté.

Vérifications FR/EN du 25/12/2026, 158 contrôles simulés et 166 au total avec LM Studio. Godot sans affichage, visites classiques et parcours narratif réussis. L’essai vérifie le panneau, le congé mémorisé, la pose de dos, le départ et la position inchangée du jeune. Compilation normale restaurée, Debug et Release réussis. Contrôle visuel et combinaison farces avec livraison encore à vérifier.

### Phase 5 — Connaissances et conversation de Wendy, 26/12/2026

La [fiche JSON d’Ed](../../game/data/dialogue/weird_ed.json) contient 79 répliques et libellés, 46 groupes d’expressions et 89 règles FR/EN. Configuration pour Ed, seul PNJ actuellement doté du dialogue libre. Les notes privées restent locales au jeu. Les limites de divulgation et les informations publiques visibles alimentent le contexte de LM Studio. Voir le [guide](../ai_dialogue_design.md) et les [parcours H à J](../../tests/NpcDialogue.md).

| Cas | Comportement vérifié |
|---|---|
| H · Wendy | « Yo », « bonjour », « non, j’ai un colis pour vous », puis annonce du dépôt dans la boîte. Ed comprend le changement de sujet, demande le lieu, puis vérifie le nom sur l’étiquette. Aucun colis créé. |
| I · Savoir et motivation | Ed connaît les lieux, sa famille, la cache habituelle et le courrier. Il garde la clé secrète. Il explique où mène la grille en cas de confiance ou d’inquiétude pour son hamster. Les colis arrivent près de la boîte. Seules les lettres peuvent être expédiées. |
| J · Décor et porte | Panneau inscrit FR/EN, texte conforme à la lecture. Ed déverrouille de l’intérieur pour passer. Il préserve le déverrouillage du joueur, y compris pendant sa visite. |

Références locales, [panneau de la clôture](../../Resources/Scripts/C/ObjectScripts.c#L7617), [grille du jardin](../../Resources/Scripts/C/ObjectScripts.c#L129), [dessous de la maison](../../Resources/Scripts/C/ObjectScripts.c#L6369). Le motif du hamster et la préservation du déverrouillage sont des choix du remake.

201 contrôles simulés, 209 avec Ministral 3 8B Instruct local. Godot FR/EN, scénario de Wendy, visite classique et jardin réussis. Boîte aux lettres testée en français. Contrôle visuel du panneau dans les deux langues et du dialogue de Wendy en français. Debug et Release réussis. Profil inclus dans les préréglages d’export, export non exécuté. L’interprétation reste limitée aux expressions et variantes de la fiche. Aucun comparatif de modèles de raisonnement.

### Phase 6 · Interprétation du sens et fanion · 26/12/2026

Cette phase remplace les groupes d’expressions de la phase 5. La fiche décrit 51 intentions en FR/EN et 76 règles. LM Studio interprète la saisie avec le sujet et la question en cours. Le jeu filtre les répliques selon le jardin, les connaissances et la relation du duo. Seules les variantes autorisées nécessitent un second appel. Une intention inconnue entraîne une clarification. Une panne ramène aux choix classiques.

**K · Reformulations et courrier** — Ed distingue la localisation de la porte, son état et la permission d’entrer. Il explique le rôle du fanion latéral quand il situe la boîte ou parle de son fonctionnement. Pour expédier une lettre adressée, timbrée et cachetée, la déposer, refermer la boîte puis lever le fanion. Les colis arrivent au pied de la boîte.

[Parcours K](../../tests/NpcDialogue.md) vérifié avec Ministral 3 8B Instruct local. 217 contrôles simulés, 235 avec LM Studio. Debug, Release, visites classiques FR/EN et test de la boîte avec fanion réussis. Dix reformulations FR/EN et les deux parcours Godot narratifs réussis, dont la livraison de Wendy. Une formulation ambiguë peut encore être mal classée. Les sujets restent ceux de la fiche. Aucun modèle de raisonnement comparé.

### Validation finale

En attente du retour de l’auteur sur A–K. Aucun accord final enregistré.
