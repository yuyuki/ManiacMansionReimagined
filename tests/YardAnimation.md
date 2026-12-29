# Clôture et jardin · mouvements A–E et EXT

Depuis la racine, Godot .NET 4.8, .NET 10 et ressources importées. Fermer le jeu avant la compilation. La cible de test fournit les états préparés. Le dernier build rétablit le jeu normal.

```powershell
$g = "./Godot/Godot_v4.8-stable_mono_win64_console.exe"
try {
    dotnet build game "-p:CustomAfterMicrosoftCommonTargets=$PWD/tests/Dialogue.targets"
    if ($LASTEXITCODE) { throw "Compilation" }
    foreach ($id in "dave","bernard","razor","syd","jeff","wendy","michael") {
        & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --exterior --gestures "--actor=$id"
        if ($LASTEXITCODE) { throw $id }
        & $g --headless --fixed-fps 30 --path game --script ../tests/Opening.gd -- --exterior --gestures "--actor=$id" --skip
        if ($LASTEXITCODE) { throw $id }
    }
} finally {
    dotnet build game
}
```

Attendu pour chaque parcours FR puis EN, aucune erreur moteur ou assertion, lignes `OK gesture` puis `OK exterior`. Conserver 30 images/s pour échantillonner le contact à 0,42 s. Le test vérifie l’orientation, le maintien des chevilles à moins de 0,5 pixel et le passage de l’extrémité de l’avant-bras à moins de 2 pixels du point visé en coordonnées de pièce. Les rôles tournent entre les jeunes selon le scénario d’[ouverture](Opening.md).

Pour les captures, reprendre une commande de la boucle dans le même environnement de test, retirer `--headless` et ajouter `--capture` après `--gestures`. Comparer les images `user://contact_*.png` avec le jeu à vitesse réelle. Une reprise du même geste au même endroit remplace sa capture.

| Situation | Contrôle visuel |
|---|---|
| Panneau de chaque côté puis à l’aplomb | Pieds fixes, profil orienté ou conservé, tête de Razor dans le bon sens, bouche refermée |
| Approche de l’escalier, tapis, clé et porte | Appuis sur les marches, semelles stables pendant la flexion, genoux pleins, main sur la partie mobile du tapis puis la clé et la poignée. À la fermeture, départ près du battant ouvert |
| Boîte et fanion | Main sur le rabat pendant sa rotation, puis à l’intérieur pour la clé et le courrier. Pivot du fanion fixe. Contrôler les quatre états depuis les deux lieux |
| Livraison et colis | Pelouse dégagée avant livraison et après prise. Rotation au sol, changement de face, timbres sur le côté puis retrait. Contrôler également le ramassage par Ed en mode livraison |
| Massifs, grille, sonnette | Un seul massif écarté, briques visibles puis feuillage au repos. Deux contacts sur la grille, vibration amortie, ouverture et fermeture. Bouton enfoncé, un éclat au porche |
| Examen et interruption | Regard vers chaque cible et parole. Changement de jeune avant puis après contact, aucun mouvement résiduel. Refaire en redimensionnant la fenêtre |

La main dessinée, les occultations, le raccord pantalon–chaussure et l’absence de doublons derrière la clôture demandent une vérification visuelle. Les profils et atlas restent inchangés.
