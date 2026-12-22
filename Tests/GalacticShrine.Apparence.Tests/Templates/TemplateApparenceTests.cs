/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Apparence.Templates;
using PaletteApparence = global::GalacticShrine.Apparence.Couleurs.Palette;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Tests.Templates;

public sealed class TemplateApparenceTests {

  [Fact(DisplayName = "Template Apparence | Couleurs | Definit Et Obtient Une Couleur")]
  public void TemplateApparence_Couleurs_DefinitEtObtientUneCouleur() {
    TemplateApparence template = new();
    Couleur couleur = new(10, 20, 30, 40);

    template.DefinirCouleur("Fenetre.Fond", couleur);

    Assert.True(template.EssayerObtenirCouleur("fenetre.fond", out Couleur actuelle));
    Assert.Equal(couleur, actuelle);
    Assert.Equal(couleur, template.ObtenirCouleur("FENETRE.FOND"));
  }

  [Fact(DisplayName = "Template Apparence | Couleur Ou Defaut | Retourne Defaut Si Absente")]
  public void TemplateApparence_CouleurOuDefaut_RetourneDefautSiAbsente() {
    TemplateApparence template = new();
    Couleur defaut = new(1, 2, 3, 4);

    Couleur actuelle = template.ObtenirCouleurOuDefaut("Inconnue", defaut);

    Assert.Equal(defaut, actuelle);
  }

  [Fact(DisplayName = "Template Apparence | Images | Definit Et Obtient Une Reference")]
  public void TemplateApparence_Images_DefinitEtObtientUneReference() {
    TemplateApparence template = new();

    template.DefinirImage("Logo.Principal", "Images/Logo.GsI");

    Assert.True(template.EssayerObtenirImage("logo.principal", out string chemin));
    Assert.Equal("Images/Logo.GsI", chemin);
  }

  [Fact(DisplayName = "Template Apparence | Creer Palette | Copie Les Couleurs")]
  public void TemplateApparence_CreerPalette_CopieLesCouleurs() {
    TemplateApparence template = new();
    Couleur couleur = new(7, 8, 9, 10);
    template.DefinirCouleur("Accent.Principal", couleur);

    PaletteApparence palette = template.CreerPalette();

    Assert.Equal(couleur, palette.Obtenir("accent.principal"));
  }
}
