# Changelog

Toutes les modifications notables du dépôt `GSEVS-GalacticShrine-Apparence` doivent être documentées dans ce fichier.

Format inspiré de [Keep a Changelog](https://keepachangelog.com/fr/1.1.0/).
Ce projet utilise une logique de versionnement alignée sur les versions d'assembly du projet `.csproj`.

---

## [1.0.0.0] - 2026-07-04

### Résumé

Cette version initialise la DLL dédiée au moteur d’apparence Galactic-Shrine. Elle regroupe les modèles de thème, styles, couleurs, géométrie, surfaces et outils de rendu indépendants de WinForms/WPF.

### Dépôt

- Projet `GalacticShrine.Apparence` : dépôt `GSEVS-GalacticShrine-Apparence`.
- Modèle cible : une DLL = un dépôt GitHub dédié.

### Dépendances projet

- `GalacticShrine`
- `GalacticShrine.Images`

### Ajouté

- Ajout de `MoteurApparence` et `OptionsApparence`.
- Ajout des modèles de thème : `TemplateApparence`, `MoteurTemplateApparence` et `RapportThemeApparence`.
- Ajout des styles : fenêtre, barre de titre, boutons, fonds et états visuels.
- Ajout des types géométriques : point, taille, rectangle, épaisseur et rayon.
- Ajout des primitives graphiques : surface, toile, pinceau, stylo, dégradé, bordure et arrêts de dégradé.
- Ajout des énumérations liées au rendu, aux dégradés, aux côtés, aux boutons de fenêtre et aux sources de thème.

### Notes

- Première entrée de changelog créée à partir de l’état réel de l’archive récente.
- Les changements antérieurs éventuels ne sont pas détaillés dans ce dépôt.
