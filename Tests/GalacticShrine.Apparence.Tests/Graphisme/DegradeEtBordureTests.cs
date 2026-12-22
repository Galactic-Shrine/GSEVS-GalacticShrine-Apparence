/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Geometrie;
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Structure;
using OrientationDegrade = GalacticShrine.Enumerations.Graphisme.OrientationDegrade;
using ModeFusion = GalacticShrine.Enumerations.Graphisme.ModeFusion;
using RectangleApparence = GalacticShrine.Geometrie.Rectangle;

namespace GalacticShrine.Apparence.Tests.Graphisme;

public sealed class DegradeEtBordureTests {

  [Fact(DisplayName = "Degrade | Lineaire Horizontal | Retourne Les Couleurs Aux Extremites")]
  public void Degrade_LineaireHorizontal_RetourneLesCouleursAuxExtremites() {
    Couleur rouge = new(255, 0, 0, 255);
    Couleur bleu = new(0, 0, 255, 255);
    Degrade degrade = Degrade.Lineaire(rouge, bleu, OrientationDegrade.Horizontal);
    RectangleApparence zone = new(0, 0, 3, 1);

    Assert.Equal(rouge, degrade.ObtenirCouleur(0, 0, zone));
    Assert.Equal(bleu, degrade.ObtenirCouleur(2, 0, zone));
  }

  [Fact(DisplayName = "Toile | Dessiner Rectangle Degrade | Applique Le Degrade")]
  public void Toile_DessinerRectangleDegrade_AppliqueLeDegrade() {
    Surface surface = new(3, 1);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur rouge = new(255, 0, 0, 255);
    Couleur bleu = new(0, 0, 255, 255);
    Degrade degrade = Degrade.Lineaire(rouge, bleu, OrientationDegrade.Horizontal);

    toile.DessinerRectangle(new RectangleApparence(0, 0, 3, 1), degrade);

    Assert.Equal(rouge, surface.Image.LirePixel(0, 0));
    Assert.Equal(bleu, surface.Image.LirePixel(2, 0));
  }

  [Fact(DisplayName = "Toile | Dessiner Rectangle Arrondi Degrade | Respecte Les Coins")]
  public void Toile_DessinerRectangleArrondiDegrade_RespecteLesCoins() {
    Surface surface = new(5, 5);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur transparent = new(0, 0, 0, 0);
    Couleur rouge = new(255, 0, 0, 255);
    Couleur bleu = new(0, 0, 255, 255);
    Degrade degrade = Degrade.Lineaire(rouge, bleu, OrientationDegrade.Horizontal);

    toile.Effacer(transparent);
    toile.DessinerRectangleArrondi(new RectangleApparence(0, 0, 5, 5), new Rayon(2), degrade);

    Assert.Equal(transparent, surface.Image.LirePixel(0, 0));
    Assert.NotEqual(transparent, surface.Image.LirePixel(2, 2));
  }

  [Fact(DisplayName = "Toile | Bordure Avancee | Respecte Les Epaisseurs Par Cote")]
  public void Toile_BordureAvancee_RespecteLesEpaisseursParCote() {
    Surface surface = new(6, 6);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur fond = new(0, 0, 0, 0);
    Couleur blanc = new(255, 255, 255, 255);
    Bordure bordure = new(blanc, new Epaisseur(1, 2, 1, 2), new Rayon(0));

    toile.Effacer(fond);
    toile.DessinerBordure(new RectangleApparence(0, 0, 6, 6), bordure);

    Assert.Equal(blanc, surface.Image.LirePixel(3, 0));
    Assert.Equal(blanc, surface.Image.LirePixel(3, 1));
    Assert.Equal(fond, surface.Image.LirePixel(3, 2));
    Assert.Equal(blanc, surface.Image.LirePixel(0, 3));
    Assert.Equal(blanc, surface.Image.LirePixel(5, 3));
    Assert.Equal(blanc, surface.Image.LirePixel(3, 5));
  }

  [Fact(DisplayName = "Toile | Bordure Avancee Degrade | Applique Le Degrade")]
  public void Toile_BordureAvanceeDegrade_AppliqueLeDegrade() {
    Surface surface = new(4, 4);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur rouge = new(255, 0, 0, 255);
    Couleur bleu = new(0, 0, 255, 255);
    Degrade degrade = Degrade.Lineaire(rouge, bleu, OrientationDegrade.Horizontal);
    Bordure bordure = new(degrade, new Epaisseur(1), new Rayon(0));

    toile.DessinerBordure(new RectangleApparence(0, 0, 4, 4), bordure);

    Assert.Equal(rouge, surface.Image.LirePixel(0, 0));
    Assert.Equal(bleu, surface.Image.LirePixel(3, 0));
  }
}
