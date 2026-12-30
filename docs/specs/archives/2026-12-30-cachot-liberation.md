# Spécification — Clé du salon, cachot et libération

- **Source** — Demande directe du 30/12/2026, clé en 03 puis interactions de la prison.
- **Accord** — Utilisateur, 30/12/2026 (« ok »). Périmètre et critères approuvés, mise en œuvre autorisée.
- **Suivi** — Vérifications utilisateur en attente.

## Contexte

- Déjà fonctionnels en 04 — capture par Ed ou Edna, déplacement, sélection et sauvegarde.
- À intégrer — raccord de 03 et 08 à `Opening`, [libération du captif](../solution-test.md).

## 1. Fonctionnement

- Pièces 03, 04 et 08 jouables dans `Opening` et directement avec F6.
- Transitions — conserver le jeune actif, l’état de chaque jeune, les sacs individuels et les portes partagées.
- FR/EN — textes, retours d’action et répliques. Action impossible sans perte d’objet ni changement d’état.

### Salon 03 ↔ pièce 10

1. Rejoindre le salon depuis 10 (porte 38 côté salon) ou démarrer en 03 avec F6.
2. Prendre la cassette, l’insérer dans le lecteur alimenté et lancer la piste 25 « Tentacle Mating Call ».
3. Script 15 — après 4 s, fenêtres brisées. À 1 s d’intervalle, chandelier cassé puis clé rouillée visible.
4. Ramasser la clé unique dans le sac du jeune actif.

- Fin de lecture après 5 min. Arrêt manuel immédiat du son et des effets en attente.
- Signaler tout écart imposé par le modèle du jeu avant de modifier ces règles.

### Cachot 04 ↔ sous-sol 08

- Jeune capturé sélectionnable et libre de marcher.
- Porte 126 ↔ porte 122 en 08 — état commun, passage dans les deux sens si ouverte.
- Clé rouillée — déverrouillage de 126.
- Brique mobile 446 — ouverture temporaire des deux portes liées selon le script 132.
- Blindage 127 — deux cadenas indépendants, états persistants, accès à 31 bloqué.
- Porte intérieure 130 — combinaison distincte des cadenas.
- [Actions locales](../decors-interactions.md#piece-04) — badge 193, squelette 340, fenêtres 341/343 et chandelier 345.

## 2. Critères de réussite

**À vérifier par l’utilisateur en FR et EN**

- [ ] Démarrer en 03 par F6 puis via 10. Vérifier l’ordre et les délais des effets, puis la prise unique de la clé par le jeune actif.
- [ ] Arrêter la lecture en cours. Vérifier la coupure du son et l’annulation des effets restants.
- [ ] Essayer une autre piste et une action invalide. La clé reste cachée.
- [ ] Tester Ed puis Edna, puis plusieurs captures. Seul le jeune touché rejoint une place libre en 04. Les autres gardent leur pièce et leurs objets.
- [ ] Sélectionner et déplacer chaque captif.
- [ ] Essayer la porte fermée sans clé, puis la déverrouiller avec la clé. Passage possible une fois ouverte.
- [ ] Actionner la brique. Vérifier la durée d’ouverture des deux portes selon le script 132.
- [ ] Faire l’aller-retour 04 ↔ 08. Vérifier les personnages et les états partagés.
- [ ] Tester chaque objet et verbe de l’audit selon les scripts C. Vérifier les réponses, les deux cadenas indépendants et la combinaison distincte.
- [ ] Cliquer hors cible. Vérifier que la partie conserve son état.
- [ ] Sauvegarder et reprendre avec F5/F6 avant et après acquisition, capture, verrouillage et transition. Vérifier sacs, positions, pièces et états sans perte ni doublon.
- [ ] Contrôler visuellement les scènes 03, 04 et 08 et les textes dans les deux langues.

## 3. Éléments à préserver

- Poursuites, captures et libération de la gargouille à la capture d’Ed.
- Souris, tactile, clavier, sélection, inventaires individuels et dialogues.
- Compatibilité des sauvegardes. Transitions et sauvegardes gérées par le jeu.
- F5 — sélection actuelle. F6 — `room_03.tscn`, `room_04.tscn`, `room_08.tscn`.
- Scripts C de `Resources/` en lecture seule — piste, délais, objets 126–130 et 446, lien avec 122.

## Hors périmètre

- Entrée en 31 par le blindage et la combinaison — dépendances absentes de `Opening`.
- Autres pièces de la cassette ou du laboratoire — lot limité à 03, 04 et 08.
- Refonte des trois décors — fonds déjà disponibles.

## Organisation — travail local

- [x] 1. **R2D2** — intégrer états, interactions, transitions et traductions FR/EN.
  - `game/scripts/Opening*.cs`, `game/scripts/Core/Rooms/`, `game/scripts/Rooms/`
  - `game/scenes/rooms/room_{03,04,08}.tscn`, traductions et tests
- [x] 1a. **R2D2** — préparer les tests de la section 2 dans `tests/Opening.md`; exécution utilisateur en attente.
- [x] 2. **James** — relire indépendamment le diff et les comportements en lecture seule.
- [x] 2a. Traiter les constats de revue avant validation. Le P2 initial sur la musique était obsolète dans le code courant; la seconde revue a confirmé l’appel `UpdateMansionMusic()` après l’arrêt des deux pistes. Aucun changement complémentaire nécessaire.
- [x] 3. **Doc** — après revue favorable, aligner les guides sur la livraison.
  - `docs/solution-test.md`, `docs/decors-interactions.md`, `docs/decors-v2.md`, `docs/interactions.md`

## Résultats de livraison

- Build complet `dotnet build game/ManiacMansionReimagined.csproj --no-restore -t:Rebuild -v:minimal` — réussi, 0 erreur; deux avertissements CS8632 dans `PrisonState.cs`.
- `git diff --check` — aucune erreur. Import Godot — code retour 0, avec un diagnostic `EditorSettings` dans le journal.
- Tests automatiques et parcours visuels — préparés dans `tests/Opening.md`, non exécutés; résultats à communiquer par l’utilisateur.
- James — revue statique favorable après confirmation que l’arrêt manuel relance déjà la musique de fond.

### Vérifications utilisateur dans l’ordre

- [ ] Compiler sans erreur avec `dotnet build game/ManiacMansionReimagined.csproj --no-restore -clp:ErrorsOnly`.
- [ ] Contrôler les scènes avec `./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --script ../tests/RoomScenes.gd`. Résultat attendu — `OK rooms: 40 + F5`.
- [ ] Exécuter les scénarios préparés par R2D2 dans `tests/Opening.md` et communiquer les résultats de la section 2.
