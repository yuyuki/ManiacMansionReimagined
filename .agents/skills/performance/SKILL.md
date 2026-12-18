---
name: performance
description: "Diagnostiquer les ralentissements, saccades, allocations, consommation mémoire ou latence de dialogue dans Godot .NET."
---

# Mesurer avant d’optimiser

Définir un scénario répétable et une mesure perceptible. Exemple : traverser la même pièce, tourner puis redimensionner la fenêtre. Relever plateforme, matériel, moteur, configuration Debug ou Release, résolution, synchronisation et état du modèle local.

1. Séparer démarrage à froid et régime établi. Répéter le parcours dans les mêmes conditions. Relever le temps par image en millisecondes, les pics et le percentile 95 si assez d’échantillons. Pour 60 images/s, le budget indicatif est de 16,7 ms. Valider la cible avec la spec.
2. Localiser le coût avec les moniteurs et le profiler Godot, puis un outil .NET adapté pour le code managé si disponible. Distinguer CPU, GPU, chargements, allocations et pauses GC. Pour un dialogue, chronométrer attente, premier texte et réponse complète séparément.
3. Tester une hypothèse à la fois. Vérifier les recherches et créations répétées par image, les ressources rechargées, les abonnements conservés et les appels bloquants. Mesurer aussi la mémoire après plusieurs sorties de scène.
4. Rejouer le même scénario après modification et rapporter valeurs avant/après, dispersion et compromis. Contrôler la qualité visuelle, le déterminisme et la réactivité. Sans mesure comparable, présenter l’hypothèse comme non confirmée.
