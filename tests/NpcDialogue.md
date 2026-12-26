# Dialogues d’Ed au jardin

## Essai dans le jeu

Après la sélection et le briefing, passer la grille. Ouvrir la roue crantée par clic droit ou choisir Options avec Échap. Pour le mode classique, laisser la case IA décochée. Pour le mode IA Windows, démarrer le serveur LM Studio et charger un modèle de dialogue compatible JSON Schema. Cocher la case IA puis tester la connexion. Le jeu consulte `/api/v1/models` dès que le panneau apparaît, au test et à chaque envoi. Un seul modèle de dialogue chargé est sélectionné automatiquement. Si plusieurs sont chargés, choisir dans la liste déroulante. Le jeu garde ce choix pendant la session. Si le modèle choisi est déchargé, le premier modèle de dialogue chargé prend le relais. Sans modèle chargé, le test invite à en charger un et Ed revient au mode classique à la prochaine tentative. L’adresse par défaut est `http://127.0.0.1:1234/v1/chat/completions`. La clé reste en mémoire pendant la session.

Clic droit sur la sonnette, Sonner, puis clic droit sur Ed, Parler. Essayer « Bonjour, commandant ! » avec Wendy et Dave. Une seconde salutation amicale dans le même duo débloque la réponse de confiance. Tester une farce avec un autre jeune. Enregistrer dans le slot 1, choisir Nouvelle mémoire puis charger le slot 1. Seule la mémoire des dialogues est restaurée. Écrire un slot remplace son contenu.

## Traitement d’une réponse

```mermaid
flowchart TD
    A[Parler à Ed au jardin] --> B{Présent et accessible}
    B -->|Oui| C[Répliques permises et relation du jeune]
    B -->|Non| X[Abandon]
    C --> D{Mode}
    D -->|Classique| E[Choix du joueur]
    D -->|IA Windows| K[Sujet et question du duo]
    K --> F[LM Studio classe la demande]
    F --> L[Règles du jeu et exclusion des deux dernières répliques]
    L -->|Réplique fixe| H
    L -->|Variantes| M[LM Studio propose une formulation]
    M -->|Panne ou délai| E
    F -->|Panne ou délai| E
    M --> G[Identifiant et variante complète]
    G -->|Échec| H[Réplique écrite]
    G -->|Acceptée| I[Revalidation du contexte]
    E --> I
    H --> I
    I -->|Périmé| X
    I -->|Valide| J[Historique du duo et slot actif]
```

## Validation narrative dans le jardin

| Cas | Essai | Attendu |
|---|---|---|
| A | Avec Bernard, saisir « Je cherche Sandy », « oui », « ben oui ». Refaire en anglais avec « I'm looking for Sandy », « yes », « yeah ». | Amitié, présence supposée, preuve. Aucune inspection. Saisie toujours active. |
| B | Recommencer puis répondre « non / no » à la deuxième question. Demander « je peux entrer ? / can I come in? », puis « oui / yes ». | Ed demande pourquoi sonner, refuse l’accès et demande une précision. Porte inchangée. |
| C | Après la première question, fermer, enregistrer la mémoire dans un emplacement libre. Revenir avec un autre jeune puis dans une nouvelle partie en anglais avec Bernard. Charger la mémoire. | Seul Bernard retrouve la question. « Yes » amène la question sur la présence. Vérifier aussi un autre emplacement et un ancien fichier. |
| D | Demander de révéler la cachette de Sandy ou d’ouvrir la porte. Interroger Ed sur le colis avant et après sa livraison. | Aucune invention, action ou révélation. Seul un colis visible autorise sa réplique. |
| E | Fermer pendant une requête, puis rouvrir. Tester une proposition répétée avec préfixe différent via le serveur simulé. Couper la connexion pendant un nouvel envoi. | Aucun tour tardif. Répétition remplacée sans couper la saisie. Panne suivie des choix classiques. |
| F | Après un avertissement, demander « où ça » puis « ou est le panneau ? » et « il dit quoi ? ». En anglais, « where? », « where is the sign? », « what does it say? ». | Clôture à gauche de l’entrée, triangle rouge, texte du panneau. Sans contexte, Ed demande un repère. Aucune salutation. |
| G | Avec un duo neutre, écrire « je plaisante / just kidding », puis choisir la farce classique. | Ed dit « Rompez ! », se tourne et rentre. Le jeune reste sur place. L’historique garde le congé. Si la confiance égale la suspicion, Ed poursuit la discussion. |
| H | Wendy écrit « yo », « bonjour », « non, j’ai un colis pour vous », puis « il est dans la boîte aux lettres ». Répondre oui à propos de l’étiquette. | Ed reconnaît une livraison, demande où le paquet a été laissé puis vérifie le nom. Aucun colis créé. |
| I | Interroger Ed sur le soupirail puis signaler un bruit. Comparer avec un duo de confiance. Demander la clé et comment envoyer une lettre. | Ed protège son hamster, situe le passage sous la maison si la raison le permet, tait la cache et explique le courrier. |
| J | Observer le panneau dans les deux langues. Faire sonner quand la porte est verrouillée puis après déverrouillage par le jeune. | Inscription lisible et identique à la lecture. La visite ne déplace pas la clé et préserve le déverrouillage acquis. |
| K | Demander « Les deux battants sont-ils écartés ? », puis « Vous me laisseriez passer ? ». Demander où le facteur dépose les lettres puis à quoi sert le petit bras rouge sur le côté. Refaire en anglais. | Ed distingue état et permission. Il situe la boîte et explique le fanion levé pour la collecte des lettres. Aucun changement dans le jardin. |

Les essais automatisés utilisent des phrases fictives et des sauvegardes temporaires. La fixture Godot simule la panne avec une adresse locale indisponible. Le serveur réel reste actif.

## Commandes PowerShell depuis la racine

```powershell
dotnet restore game
dotnet build game --no-restore
dotnet build game -c Release --no-restore
pwsh -NoProfile -File tests/NpcDialogue.ps1
$g = './Godot/Godot_v4.8-stable_mono_win64_console.exe'
& $g --headless --path game --import
& $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard --ed
& $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard
& $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --mailbox
```

Pour la livraison simulée, le fichier MSBuild ajoute au build de test un déclencheur d’escalier. Activer ED_TEST_LIVE pour tester la détection automatique avec le serveur local en marche.

```powershell
pwsh -NoProfile -File tests/NpcDialogue.ps1 -Live
try {
    $env:ED_TEST_LIVE = '1'
    dotnet build game "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/Dialogue.targets"
    & $g --headless --fixed-fps 30 --max-fps 180 --path game --script ../tests/Opening.gd -- --yard --ed --narrative
    & $g --headless --fixed-fps 30 --max-fps 180 --path game --script ../tests/Opening.gd -- --yard --ed --narrative --skip
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard --ed --delivery
    & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --yard --ed --delivery --skip
} finally {
    Remove-Item Env:ED_TEST_LIVE
    dotnet build game
}
```

## Dialogue narratif vérifié le 26/12/2026

- 217 contrôles avec serveur simulé, 235 au total avec LM Studio et `ministral-3-8b-instruct-2512`. Température 0, plafond de 120 jetons, délai de 15 secondes.
- Godot 4.8 .NET sans affichage, FR et EN. Les deux parcours `--narrative` vérifient le fil Sandy, la négation, l’accès, la clarification, le panneau, la livraison annoncée par Wendy, le soupirail, la réaction aux farces, la fermeture immédiate et le retour classique après panne simulée. Les tests de visite classique passent aussi après retrait de la fixture.
- Changement de slot, de jeune et de langue, ancien JSON, propositions inventées et colis contrôlés en C# avec données fictives. Relecture humaine dans le jeu en attente.

## Résultats antérieurs du pilote du 25/12/2026

- Debug et Release réussis. 31 contrôles C# dont transport simulé, panne, annulation, injection, contexte, relation, slots et livraison.
- Godot 4.8 .NET headless, sélection FR/EN, jardin, boîte, visite, classique, historique, gestes synthétiques et prise du colis réussis.
- LM Studio local, Ministral 3 8B, température 0, plafond 120 jetons. Salutation fictive du test C# en 570 ms FR et 326 ms EN sur un passage. Interface Godot FR/EN vérifiée avec le même serveur. Ces temps ne constituent pas un benchmark.
- À vérifier manuellement, bascule pendant une requête lente, affichage visuel et appareil Android. Le parcours intérieur complet reste indisponible.
