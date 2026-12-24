# Audio de l’ouverture

Sources WAV et latents Sound conservés ici. Dérivés Godot sous `game/assets/Intro/`. Les sources de `Resources/` restent intactes. Les dérivés doivent être écoutés en contexte avant validation.

Les consignes françaises traduisent les prompts anglais utilisés dans Sound. La graine (« seed ») identifie le tirage de génération, sans garantir un résultat identique si le modèle change. Pour reproduire les conversions, partir des WAV conservés et utiliser FFmpeg `N-126416-g9997fd0606-20260905` depuis la racine du dépôt. Les commandes ci-dessous remplacent les dérivés OGG.

```mermaid
flowchart LR
    S[Signal de sélection] --> C[Carton silencieux]
    C --> V[Son de la vidéo]
    V --> O[Générique original]
    O --> R[Générique remake]
    R --> T[Titre et sous-titre]
    T -->|Fin ou Échap| B[Briefing et ambiance extérieure]
    B --> G[Jeu]
    B -. Échap .-> G
    C -. Échap .-> V
    V -. Échap .-> O
    O -. Échap .-> T
    R -. Échap .-> T
    N -->|Fin de la prise de 90 s| N
```

Le lecteur `Intro/ThemeMusic` joue les 32 premières secondes du thème, sans reprise entre les deux génériques ni au titre. Le fondu accompagne les deux secondes de pause après l’entrée de « Reimagined ». Échap avance d’une étape de l’introduction; Passer rejoint directement le briefing. Le lecteur `Exterior` démarre au briefing avec un gain de 0 dB et continue à la clôture et au jardin.

## Ambiance nocturne extérieure (prise retenue)

- Nouvelle prise complète générée le 24/12/2026 : `tools/audio/exterior_nature_night_v3.wav` et `tools/audio/exterior_nature_night_v3.dat`; WAV PCM stéréo 48 kHz, sans graine imposée.
- Dérivé de jeu : `game/assets/Intro/exterior.ogg`, Vorbis stéréo, environ 90 s; reprise seulement à la fin de la prise.
- Consigne FR — Ambiance de nuit naturelle dans le jardin calme d’une vieille maison. Le résultat doit évoquer clairement un jardin vivant, jamais seulement du bruit. Fond discret de grillons distincts, qui chantent par phrases courtes et irrégulières avec de vraies pauses. Ajouter quatre ou cinq hululements de hiboux nets mais lointains, graves et espacés. Seulement quelques brises douces qui font bruisser les feuilles et l’herbe pendant quelques secondes, puis retombent; aucun souffle continu, bruit blanc, ventilateur ou machine. Faire évoluer naturellement l’activité des grillons et l’intervalle des hiboux pendant 90 secondes. Début et fin doux. Sans musique, parole, personnes, circulation, pluie ni effet synthétique.
- Prompt : “A complete, natural outdoor night ambience in a quiet garden beside an old house. The sound must be clearly identifiable as a living nighttime garden, never just noise. Keep a quiet bed of distinct small crickets chirping in irregular short phrases, with real pauses. Add four or five clear but distant owl hoots, spaced far apart, low and natural. Add only occasional gentle breezes that can be heard as leaves and grass softly rustling for a few seconds, then dying away. The wind must not be a constant hiss or broadband whoosh; no fan-like or mechanical sound. Evolve naturally across all 90 seconds, changing the cricket activity and placing the owl calls at irregular intervals. Begin and end softly, with a natural fade. No music, speech, people, traffic, machines, rain, or synthetic effects.”
- Conversion du nouveau dérivé, gain `+22 dB` (crête source `-30,3 dBFS`, cible `-8,3 dBFS`; moyenne mesurée `-34,1 dBFS`) : `ffmpeg -y -i tools/audio/exterior_nature_night_v3.wav -af volume=22dB -c:a libvorbis -q:a 4 game/assets/Intro/exterior.ogg`.
- Contrôle F5 utilisateur : grillons et hululements clairement reconnaissables, feuilles seulement pendant les brises, absence de souffle continu, niveau et raccord après 90 s.

## Musique instrumentale originale

- Durée : 45 secondes; piste séparée de l’ambiance, jouée pendant les crédits et le titre.
- Dérivé de jeu : `game/assets/Intro/intro_theme.ogg`, Vorbis stéréo.
- Source retenue : `tools/audio/intro_theme.wav` et `tools/audio/intro_theme.dat` (nouvelle prise générée le 24/12/2026, sans graine imposée).
- Consigne FR — Musique de fond instrumentale pour le générique d’ouverture d’un jeu d’aventure mystérieux, gothique et fantaisiste. Il doit s’agir sans ambiguïté d’une musique composée, jamais de bruit ni d’ambiance : mélodie originale, claire et mémorable au célesta et aux cordes pizzicato, soutenue par des cordes chaleureuses tenues, une pulsation douce et régulière et des changements d’accords délibérés. Curieuse, fantaisiste, légèrement inquiétante, élégante et cinématographique, tempo modéré autour de 92 BPM, arrangement de musique de jeu orchestral soigné, phrases mélodiques avec début, développement et cadence satisfaisante. Aucun effet sonore, vent, insecte, parasite, partie sans texture mélodique, voix ou parole. Les 45 secondes restent tonales et rythmiques.
- Prompt : “Instrumental background music for the opening credits of a playful gothic mystery adventure game. This must be unmistakably composed music, never noise or ambience: a clear, memorable original melody on celesta and pizzicato strings, supported by warm sustained strings, a steady gentle pulse and deliberate chord changes. Curious, whimsical, slightly spooky, elegant and cinematic, moderate tempo around 92 BPM, polished orchestral game score, melodic phrases with a beginning, development and satisfying cadence. No sound effects, no wind, no insects, no static, no texture-only sections, no vocals. Entire 45 seconds remains musically tonal and rhythmic.”
- Conversion : `ffmpeg -y -i tools/audio/intro_theme.wav -c:a libvorbis -q:a 5 game/assets/Intro/intro_theme.ogg`.
- Contrôle F5 utilisateur : mélodie clairement audible sous les crédits et le titre, niveau d’ensemble et arrêt au briefing.

## Signal de sélection

- Durée : 0,3 s; fichier de jeu `game/assets/Intro/selection.wav`.
- Seed : `3421023`.
- Consigne FR — Signal de confirmation de 0,3 seconde pour la sélection d’un personnage dans un jeu 2D. Un seul bip synthétique doux et clair, avec une légère étincelle montante et une extinction rapide. Son sec et centré, sans fond sonore, parole ni musique.
- Prompt : “A very short, clean 0.3 second 2D game user-interface confirmation sound for selecting a character: one bright soft synthetic blip with a tiny upward sparkle and quick fade, dry and centered, no background, no speech, no music.”
