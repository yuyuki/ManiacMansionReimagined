---
name: changelog
description: "Après création d’un tag stable vX.Y.Z sur la ligne principale de main uniquement, régénérer les versions du README en ordre décroissant."
---

# Publier le journal

Vérifier que le tag existe déjà et cible un commit de la chaîne des premiers parents de main. Refuser les autres cas. Ne créer, déplacer ou pousser aucun tag. Lire [la procédure](../../../docs/releases.md).

Depuis la racine avec historique complet et références à jour, lancer `python .agents/skills/changelog/scripts/generate.py vX.Y.Z origin/main` en remplaçant la version. Vérifier `git diff -- README.md`, les intervalles de commits et l'absence de doublons. Relancer pour contrôler l'idempotence. Ne publier manuellement que sur demande explicite. GitHub Actions utilise le même générateur.
