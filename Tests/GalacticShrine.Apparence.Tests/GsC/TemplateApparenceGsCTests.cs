/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Configuration.Apparence.Templates;
using GalacticShrine.Apparence.Templates;
using GalacticShrine.Apparence.Tests.Shared;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Tests.GsC;

public sealed class TemplateApparenceGsCTests {

  [Fact(DisplayName = "Template Apparence GsC | Sauvegarder Charger | Conserve Nom Version Couleurs Et Images")]
  public void TemplateApparenceGsC_SauvegarderCharger_ConserveNomVersionCouleursEtImages() {
    using RepertoireTemporaire repertoire = new();
    string chemin = repertoire.Fichier("Theme.GsC");
    TemplateApparence template = new() {
      Nom = "Theme Test",
      Version = "2.0.0"
    };
    template.DefinirCouleur("Fenetre.Fond", new Couleur(10, 20, 30, 40));
    template.DefinirCouleur("Accent.Principal", new Couleur(200, 100, 50, 255));
    template.DefinirImage("Logo.Principal", "Images/Logo.GsI");

    TemplateApparenceGsC.Sauvegarder(chemin, template);
    TemplateApparence recharge = TemplateApparenceGsC.Charger(chemin);

    Assert.Equal("Theme Test", recharge.Nom);
    Assert.Equal("2.0.0", recharge.Version);
    Assert.Equal(new Couleur(10, 20, 30, 40), recharge.ObtenirCouleur("Fenetre.Fond"));
    Assert.Equal(new Couleur(200, 100, 50, 255), recharge.ObtenirCouleur("Accent.Principal"));
    Assert.True(recharge.EssayerObtenirImage("Logo.Principal", out string logo));
    Assert.Equal("Images/Logo.GsI", logo);
  }

  [Fact(DisplayName = "Template Apparence GsC | Charger Ou Creer | Cree Le Fichier Si Absent")]
  public void TemplateApparenceGsC_ChargerOuCreer_CreeLeFichierSiAbsent() {
    using RepertoireTemporaire repertoire = new();
    string cheminSansExtension = repertoire.Fichier("ThemeDefaut");

    TemplateApparence template = TemplateApparenceGsC.ChargerOuCreer(cheminSansExtension);

    Assert.Equal("Sombre", template.Nom);
    Assert.True(File.Exists(cheminSansExtension + ".GsC"));
    Assert.True(template.Couleurs.Count > 0);
    Assert.True(template.Images.Count > 0);
  }
}
