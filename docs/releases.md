# Publier une version

Le tag fixe la version. Le skill et GitHub Actions partagent le même [générateur Python](../.agents/skills/changelog/scripts/generate.py). Le workflow fonctionne sans modèle ni clé d’API. Il ne modifie ni le .csproj ni le commit déjà étiqueté.

```mermaid
flowchart TD
    A[Changements intégrés sur main] --> B[Le responsable pousse un tag stable X.Y.Z]
    B --> C[GitHub Actions récupère main et les tags]
    C --> D{Commit sur la chaîne des premiers parents de main ?}
    D -->|Non| E[Échec du contrôle]
    D -->|Oui| F[Générateur du skill changelog]
    F --> G{README modifié ?}
    G -->|Non| H[Fin sans nouvelle PR]
    G -->|Oui| I[Proposition de PR vers main]
    I --> J[Revue et fusion humaines]
```

## Mise en service

1. Fusionner les instructions, le script et [le workflow](../.github/workflows/changelog.yml) dans main avant le premier tag. Vérifier que les Actions sont actives.
2. Dans Settings → Actions → General → Workflow permissions, autoriser « Allow GitHub Actions to create and approve pull requests » si la politique du dépôt le permet. Voir [la documentation GitHub](https://docs.github.com/en/repositories/managing-your-repositorys-settings-and-features/enabling-features-for-your-repository/managing-github-actions-settings-for-a-repository). Le workflow demande uniquement contents et pull-requests en écriture. Il ne valide ni ne fusionne sa PR.
3. Protéger les tags de publication `*.*.*` avec une règle GitHub réservée aux responsables de publication. Le fichier du workflow est chargé depuis la révision taguée. Le contrôle Git du générateur ne remplace donc pas cette protection.

## Préparer puis publier

Choisir un tag stable `MAJEUR.MINEUR.CORRECTIF` (par exemple `0.1.0`) en augmentant le correctif pour une réparation, le mineur pour une fonctionnalité compatible et le majeur pour une rupture de compatibilité. Vérifier notamment les sauvegardes. Rédiger des titres de commits explicites, idéalement avec une fusion squash et un titre décrivant le résultat.

Après validation du build et du jeu, le responsable de publication peut utiliser ces commandes en remplaçant la version d’exemple. Vérifier le commit affiché avant les deux dernières commandes.

```powershell
git fetch origin main --tags
git log -1 --oneline origin/main
git tag -a 0.1.0 origin/main -m "Release 0.1.0"
git push origin refs/tags/0.1.0
```

Git associe un tag à un commit. La convention retenue accepte les commits figurant sur la chaîne des premiers parents de main, y compris si main a avancé depuis. Elle exclut les commits internes d’une branche fusionnée par un merge. Un fast-forward rend les historiques indiscernables.

## Contrôler le résultat

- À la création du tag distant, Actions récupère main et l’historique complet. Les préversions sont ignorées et une cible hors de la ligne principale fait échouer la validation.
- Chaque version reprend les titres et identifiants courts des commits de premier parent depuis le tag stable précédent dans l’histoire. Le premier tag couvre tout l’historique antérieur. Un merge classique peut donc afficher seulement son titre de fusion. Les entrées automatiques du journal sont filtrées.
- Le README racine reçoit un bloc entre `<!-- changelog:start -->` et `<!-- changelog:end -->` au premier passage. Les versions sont affichées en ordre numérique décroissant. Conserver les notes manuelles hors du bloc. Relire les titres avant fusion.
- Fusionner la PR `automation/changelog-X.Y.Z` pour mettre main à jour. Si plusieurs versions se succèdent avant fusion, garder la PR qui contient toutes les versions et fermer les précédentes devenues inutiles. En cas de divergence sur une branche existante, contrôler le diff avant de relancer. Le workflow ne force aucune mise à jour.
- En cas d’échec, consulter Actions et relancer l’exécution après correction des permissions. Pour reproduire localement après le tag, utiliser `python .agents/skills/changelog/scripts/generate.py 0.1.0 origin/main` depuis une copie propre de main à jour avec les tags. Vérifier `git diff -- README.md`.

Les tests utilisent uniquement des dépôts temporaires et ne nécessitent aucune publication.

```powershell
python .agents/skills/changelog/scripts/test_generate.py -v
```
