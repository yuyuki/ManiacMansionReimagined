# Audio des pièces

## Musique d’exploration

`mansion.ogg` accompagne les intérieurs jouables et les aperçus F6. Une même piste continue entre les pièces. Elle se met en pause dehors et pendant la lecture audible de la cassette au salon. Le jardin et la clôture gardent leur ambiance nocturne.

Composition instrumentale originale générée avec Sound le 30 décembre 2026. Consigne sans référence musicale fournie au générateur — exploration nocturne, mystère et humour, pizzicati, clarinette basse et célesta, 80 BPM demandés. Source locale hors dépôt dans `%LOCALAPPDATA%\ManiacMansionReimagined\MusicSource\music-144s-6a497c99acc6.wav` (144 s). Une nouvelle génération peut différer.

FFmpeg normalise le WAV (loudnorm, −23 LUFS, plafond −3 dBTP, LRA 9), rééchantillonne à 48 kHz et assemble les secondes 6 à 138 puis un fondu croisé de 6 s entre la fin et le début (acrossfade, courbes qsin). Export Vorbis qualité 5, boucle Godot de 138 s, lecteur à −6 dB. Raccord contrôlé à l’écoute. Pour tester dans le hall (`room_10.tscn`), utiliser F6 puis 2 et 1 pour alterner extérieur et intérieur.

## Bruitages du salon et de la bibliothèque

[Opening.RoomSounds.cs](../../scripts/Opening.RoomSounds.cs) synthétise cinq effets au chargement de la scène. PCM mono 16 bits à 22 050 Hz, bruit pseudo-aléatoire de graine 305. Les sons ponctuels ont une rampe de 85 échantillons à chaque extrémité.

| Effet | Source et durée | En jeu |
|---|---|---|
| Parasites | Bruit blanc, 3 s en boucle | Radio allumée dans le salon. Ouvrir ou éteindre coupe le son. Revenir au salon relance les parasites si le poste est resté allumé. |
| Signal | Sinusoïde à 1 150 Hz, 0,33 s | **Utiliser** sur le poste allumé, une fois par action. |
| Tonalité | Sinusoïdes à 350 et 440 Hz, 1 s en boucle | Décrocher après réparation en 05. Marcher raccroche. |
| Vitre | Bruit et résonance à 2 857 Hz, 0,86 s | Une fois par vitre, à 4 et 5 s de la piste 25 dans le salon. |
| Lustre | Bruit et résonances à 108 et 1 945 Hz, 1,15 s | À 6 s de la piste 25 dans le salon, à la première chute. |

Écoute à réaliser avec F6 dans les pièces 03 et 05. Contrôler les niveaux, les raccords des deux boucles, l’arrêt à la sortie et l’absence de second bris sur un objet déjà cassé.

## Cassette du salon

Les numéros 25 et 44 désignent les pistes dans les scripts C d’origine. À l’écoute, les fichiers de même numéro dans `Resources/Sounds/` donnent un gargouillis et un choc sourd. Ils restent intacts.

Deux créations Sound validées le 30 décembre 2026 remplacent ces bruitages. Sources locales dans `%LOCALAPPDATA%\ManiacMansionReimagined\CassettePreview\`. Une nouvelle génération peut différer.

| Piste et fichier | Source Sound | Intention et fin |
|---|---|---|
| 25 · `tentacle_call.wav` | `music-8s-7c99bbb2dbc1.wav` | Appel nuptial de 8 s. Roucoulement, montée aiguë pendant les bris à 4, 5 et 6 s, puis retombée grave. |
| 44 · `bad_melody.ogg` | `music-9s-a6ffac53b665.wav` | Valse maladroite de 9 s sur gramophone. Trompette en sourdine, piano désaccordé et dernière note trop basse. |

FFmpeg applique `loudnorm=I=-21:TP=-3:LRA=11`, puis un fondu de sortie de 120 ms et un export WAV mono à 48 kHz. La piste 44 est ensuite encodée en Vorbis qualité 6. Dans `opening.tscn`, les deux lecteurs jouent une fois à −6 dB, sans boucle.
