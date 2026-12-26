# Android et dialogue

Godot 4.8 .NET, export Debug arm64 via le preset Android. Le mode classique doit rester accessible sans configuration réseau. Le panneau Dialogues ne doit montrer que les contrôles de mémoire et de fermeture.

```powershell
./Godot/Godot_v4.8-stable_mono_win64_console.exe --headless --path game --export-debug Android "$env:TEMP/Ed-dialogues.apk"
```

Le [scénario Ed](NpcDialogue.md) exerce le gestionnaire tactile avec événements synthétiques. Tap au relâchement, glissement de plus de 24 pixels, second doigt, redimensionnement, appui long de 550 ms et relâchement ont réussi sous Windows.

Sur appareil 8 Go, vérifier la rotation réelle, le changement de pièce et l’émulation souris. Un seul menu par appui long, aucun déplacement après annulation. Toucher la barre des jeunes et Dialogues, sonner et maintenir le doigt sur Ed, choisir Parler. Vérifier les choix FR/EN et l’absence de requête IA même avec une configuration Windows copiée.

Export généré le 25/12/2026, signature vérifiée par `apksigner verify`. Godot signale une erreur EditorSettings à la fermeture ADB. Aucun appareil connecté pour la validation matérielle.
