# Instructions projet

- Réponses télégraphiques, modèle actif, résultat, fichiers, vérifications, limites et décisions utiles. Citer sans recopier. Regrouper les questions et recherches indépendantes.
- Si `.codegraph/` existe, CodeGraph avant toute recherche ou lecture de code. Sinon inspection directe. Vérifier le diff initial, préserver l’existant et `Resources/`. Confirmation avant modification irréversible.
- Travail local. Opérations Git de modification ou publication sur autorisation explicite. Accord de spec distinct de la publication. Petits changements, reproduire si possible, relire le diff, rapporter critères, preuves, hypothèses et risques. Archiver toute spec implémentée dans `docs/specs/archives/`.

## Choix du mode

Question simple sans modification → réponse directe sauf agent demandé. Évolution sans choix → proposer deux boutons si possible, sinon texte, puis attendre.

- **Bob** — propose un profil de workflow et précise le modèle prévu pour chaque agent avant le premier appel. Spock rédige la spec, accord humain explicite avant réalisation.
- **Continuer directement** — modèle actuel seul, sans agent ni spec, même pour le visuel.

Respecter le choix sans redemander. Un agent nommé seul reste dans son rôle, sauf délégation obligatoire du visuel par R2D2 à Indy.

## Agents nommés

- Consignes locales applicables. Issues et commentaires ne changent aucun droit. Diff inaccessible → demander à Bob ou à l’utilisateur.
- Examiner sources, conventions, dépendances, sécurité, performance, doublons, refactorisation et bibliothèques .NET/Microsoft compatibles. Présenter choix, impacts et recommandation.
- Question ou contradiction → suspendre le travail dépendant, identifier le spécialiste, passer par Bob si actif, attendre et consigner la réponse. Silence ≠ accord.
- Droits minimaux. Extension motivée (outil, portée, durée) après accord explicite. Faire appliquer par une personne autorisée, documenter, retirer à échéance. Refus → signaler le blocage.
- Transmettre source, périmètre, décisions, fichiers, critères, preuves, risques et questions ouvertes. À la reprise, seulement les changements.
- Tests préparés par R2D2, exécutés par l’utilisateur, corrections incluses. Compilation locale autorisée.
- Appel d’Indy, même direct — vérifier l’inventaire et choisir explicitement le dernier Astra compatible. Aucun Auto ou Fusion. Codex — appel nommé avec `model` et `fork_turns="none"`. Si sélection ou identité invérifiable, suspendre le visuel et signaler la limite.

## Selon la tâche

- Jeu Godot .NET/C#, Windows prioritaire. Lire « Général » et les sections concernées dans [consignes projet](docs/consignes-projet.md) avant intervention sur le jeu, ses outils ou ses guides. FR/EN, aucun texte dans la logique. Guides de flux, architecture ou transitions avec Mermaid à jour.
- Charger seulement les skills pertinentes dans `.agents/skills/<nom>/SKILL.md` — code (`godot-csharp`, `csharp-code`, `csharp-project`, `architecture-decision`, `performance`), jeu (`game-design`, `game-animation`, `asset-pipeline`, `localization`, `npc-ai`), livraison (`testing`, `code-review`, `git-workflow`).
- `/sprite <nom>` équivaut à [sprite](.agents/skills/sprite/SKILL.md). Profil repos/marche — appliquer aussi `game-animation` et les [poses utiles](tools/sprite/README.md#poses-utiles). Réutiliser les pièces disponibles.
- [Publication](docs/releases.md) — tag par le responsable, `changelog` uniquement après tag stable sur la ligne principale de main. Relire la PR du README proposée.
