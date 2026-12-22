/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Configuration;
using GalacticShrine.Apparence.Templates;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Tests.Templates;

public sealed class MoteurTemplateApparenceTests {

  [Fact(DisplayName = "Moteur Template Apparence | Creer Depuis Options | Reprend Theme Et Couleurs")]
  public void MoteurTemplateApparence_CreerDepuisOptions_ReprendThemeEtCouleurs() {
    OptionsApparence options = new() {
      NomDuTheme = "Test",
      CouleurTitreBarreTitre = new Couleur(1, 2, 3, 255),
      CouleurOmbreTitreBarreTitre = new Couleur(4, 5, 6, 128)
    };

    TemplateApparence template = MoteurTemplateApparence.CreerDepuisOptions(options);

    Assert.Equal("Test", template.Nom);
    Assert.Equal(options.CouleurTitreBarreTitre, template.ObtenirCouleur("BarreTitre.Titre"));
    Assert.Equal(options.CouleurOmbreTitreBarreTitre, template.ObtenirCouleur("BarreTitre.OmbreTitre"));
  }

  [Fact(DisplayName = "Moteur Template Apparence | Charger | Remplace Le Template Actuel")]
  public void MoteurTemplateApparence_Charger_RemplaceLeTemplateActuel() {
    MoteurTemplateApparence moteur = new();
    TemplateApparence template = new() { Nom = "Nouveau" };

    moteur.Charger(template);

    Assert.Same(template, moteur.TemplateActuel);
  }
}
