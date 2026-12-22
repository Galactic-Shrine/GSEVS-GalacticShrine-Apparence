/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Configuration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Configuration.Apparence.Configuration;
using GalacticShrine.Apparence.Tests.Shared;
using GalacticShrine.Enumeration;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Tests.GsC;

public sealed class ConfigurationApparenceTests {

  [Fact(DisplayName = "Configuration Apparence GsC | Sauvegarder Charger | Conserve Les Options Principales")]
  public void ConfigurationApparenceGsC_SauvegarderCharger_ConserveLesOptionsPrincipales() {
    using RepertoireTemporaire repertoire = new();
    string chemin = repertoire.Fichier("Apparence.GsC");
    OptionsApparence options = new() {
      NomDuTheme = "Theme Test",
      AfficherBarreTitre = false,
      CoinsArrondis = false,
      SeuilAlphaCoinsArrondis = 123,
      PositionIconeBarreTitre = Cote.Droite,
      AlignementTitreBarreTitre = Alignement.Gauche,
      CouleurTitreBarreTitre = new Couleur(1, 2, 3, 255),
      CouleurOmbreTitreBarreTitre = new Couleur(4, 5, 6, 128),
      PositionBoutonsBarreTitre = Cote.Gauche,
      AfficherBoutonFermer = false,
      ActiverBoutonReduire = false
    };

    ConfigurationApparence.Sauvegarder(chemin, options);
    OptionsApparence recharge = ConfigurationApparence.Charger(chemin);

    Assert.Equal("Theme Test", recharge.NomDuTheme);
    Assert.False(recharge.AfficherBarreTitre);
    Assert.False(recharge.CoinsArrondis);
    Assert.Equal(123, recharge.SeuilAlphaCoinsArrondis);
    Assert.Equal(Cote.Droite, recharge.PositionIconeBarreTitre);
    Assert.Equal(Alignement.Gauche, recharge.AlignementTitreBarreTitre);
    Assert.Equal(new Couleur(1, 2, 3, 255), recharge.CouleurTitreBarreTitre);
    Assert.Equal(new Couleur(4, 5, 6, 128), recharge.CouleurOmbreTitreBarreTitre);
    Assert.Equal(Cote.Gauche, recharge.PositionBoutonsBarreTitre);
    Assert.False(recharge.AfficherBoutonFermer);
    Assert.False(recharge.ActiverBoutonReduire);
  }

  [Fact(DisplayName = "Configuration Apparence GsC | Charger Ou Creer | Cree Le Fichier Si Absent")]
  public void ConfigurationApparenceGsC_ChargerOuCreer_CreeLeFichierSiAbsent() {
    using RepertoireTemporaire repertoire = new();
    string cheminSansExtension = repertoire.Fichier("Apparence");

    OptionsApparence options = ConfigurationApparence.ChargerOuCreer(cheminSansExtension);

    Assert.Equal("Sombre", options.NomDuTheme);
    Assert.True(File.Exists(cheminSansExtension + ".GsC"));
  }
}
