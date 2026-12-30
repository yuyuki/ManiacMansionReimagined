# Sprites modernisés

## Bernard

- [Scène réutilisable](bernard/bernard.tscn) et [huit pièces transparentes](bernard/parts/). La [scène principale](../../scenes/main.tscn) pilote le repos et la marche au clic.
- [Démo autonome](bernard/demo.tscn) pour examiner les deux sens de marche avec F6.
- [Références](references/) pour les proportions, le contact et la chronologie. [Sources du découpage](references/bernard_sources/) pour reconstruire les pièces.
- [Fiche de fabrication](../../../docs/specs/archives/2026-12-20-animation-personnages-2d.md) et [aperçu](../../../docs/bernard-profile.md).

Conserver les originaux de `Resources/`. Pour chaque nouveau personnage, créer un dossier distinct et préfixer les noms des références avec son identifiant.

## Jeff

- [Scène](jeff/jeff.tscn) · [Démo F6](jeff/demo.tscn) · [Vidéo](../../../docs/jeff-profile.mp4) · [Sources](references/jeff_sources/README.md).
- Les pieds nus font partie des jambes. La poche du short est visible uniquement sur la face extérieure droite.

## Dave

- [Scène](dave/dave.tscn) · [Démo F6](dave/demo.tscn) · [Sources](references/dave_sources/README.md).

## Weird Ed, Syd et Wendy

[Aperçu des deux directions](../../../docs/casting-profiles.png) · Ouvrir la démo avec F6 pour voir le repos et deux cycles de marche par sens.

| Démo | Détail à contrôler | Sources |
|---|---|---|
| [Weird Ed](weird_ed/demo.tscn) | Pantalon rentré dans les bottes, jambe et botte continues | [Pièces](references/weird_ed_sources/README.md) |
| [Syd](syd/demo.tscn) | Fine bande de peau au-dessus de la chaussure jaune, mèche au demi-tour | [Pièces](references/syd_sources/README.md) |
| [Wendy](wendy/demo.tscn) | Cheville dégagée, raccord à la taille et coiffure au demi-tour | [Pièces](references/wendy_sources/README.md) |

## Sandy

[Démo F6](sandy/demo.tscn) · [Aperçu](../../../docs/sandy-profile.png) · [Pièces](references/sandy_sources/README.md). Vérifier le short à la taille, le pli du genou nu et la basket en retour libre.

## Autres personnages

Utiliser la [skill sprite](../../../.agents/skills/sprite/SKILL.md) et le [générateur commun](../../../tools/sprite/README.md). Chaque personnage a son profil JSON. Consulter les [poses utiles](../../../tools/sprite/README.md#poses-utiles) avant de demander des dessins.
