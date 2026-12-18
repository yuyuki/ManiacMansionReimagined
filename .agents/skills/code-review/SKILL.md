---
name: code-review
description: "Relire un diff, une PR ou une livraison par rapport à la spécification approuvée et signaler les régressions vérifiables."
---

# Revue de code

1. Identifier la base de comparaison et la spécification approuvée. Pour le travail local, examiner aussi les changements indexés et fichiers nouveaux. Pour une branche, comparer depuis l’ancêtre commun avec sa cible. Ne pas modifier le diff pendant une demande de revue seule.
2. Pour chaque critère, suivre le chemin réel depuis l’entrée jusqu’à l’état ou l’affichage. Vérifier les consommateurs des contrats modifiés, y compris scènes sérialisées, références de ressources et sauvegardes. Distinguer les défauts introduits des problèmes préexistants.
3. Chercher un contre-exemple reproductible. Pour une scène, simuler une sortie pendant une requête et une deuxième entrée. Pour une règle, essayer un refus et vérifier l’absence de mutation. Consulter [testing](../testing/SKILL.md) pour les cas limites.
4. Présenter les constats par impact décroissant. Pour chacun, donner fichier et ligne, précondition, action, conséquence et correction minimale. Une perte de sauvegarde bloque la livraison. Une préférence de nommage reste une suggestion.
5. Conclure par les critères couverts et les risques non vérifiés. Si aucun défaut démontré, le dire explicitement. Ne jamais présenter une lecture statique comme un test exécuté.
