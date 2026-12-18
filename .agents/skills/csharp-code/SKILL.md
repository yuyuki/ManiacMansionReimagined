---
name: csharp-code
description: "Concevoir, modifier et tester le code C# du jeu et des outils, notamment les règles métier et la séparation des responsabilités."
---

# Écrire du C# maintenable

Lire [l’architecture](../../../docs/architecture.md) pour le jeu. Partir d’un exemple observable et de ses cas limites.

## DDD proportionné

- Employer le vocabulaire du domaine dans les types et les tests. Distinguer identité stable (CharacterId), valeur immutable (position) et définition partagée. Ne jamais utiliser un libellé traduit comme clé.
- Placer chaque invariant chez son propriétaire. Par exemple, Inventory contrôle les doublons et expose une vue en lecture seule. Définir les frontières d’agrégat selon les changements qui doivent rester atomiques. Vérifier les préconditions avant mutation.
- Garder les DTO de sauvegarde et de dialogue aux frontières. Traduire les réponses externes en intentions validées. Prévoir un résultat explicite pour un refus attendu et une exception contextualisée pour une défaillance exceptionnelle.

## Revue SOLID, KISS, DRY et YAGNI

- S — isoler les raisons de changer. Un import de sprites et une règle de déplacement évoluent séparément.
- O — étendre par configuration ou composition. Introduire une stratégie quand un comportement varie réellement.
- L — tester les mêmes préconditions et garanties sur chaque implémentation. Éviter les sous-types qui refusent des opérations du contrat.
- I — limiter les contrats aux besoins du consommateur. Un lecteur d’inventaire ne doit pas pouvoir le vider.
- D — injecter les dépendances externes par constructeur en C# pur. Assembler dans l'hôte. Éviter service locator et état statique mutable.
- Préférer une fonction directe à une abstraction spéculative. Mutualiser une règle partagée après avoir vérifié que les usages évoluent ensemble.

## Vérifier

Respecter la convention locale, PascalCase public et _camelCase privé. Rendre la nullabilité explicite, limiter la mutabilité et éviter les suppressions d’avertissements. Propager CancellationToken pour les E/S asynchrones, observer les erreurs et éviter .Result et .Wait().

Tester le comportement public en Arrange–Act–Assert avec temps et hasard contrôlés si nécessaires. Couvrir succès, limite, refus sans mutation et isolation entre instances. Pour un refactoring, conserver les tests de comportement et distinguer les corrections fonctionnelles.
