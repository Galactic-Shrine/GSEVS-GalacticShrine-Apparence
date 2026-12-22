/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Structure;

using ImageApparence = GalacticShrine.Images.Image;
using PointApparence = GalacticShrine.Geometrie.Point;
using RectangleApparence = GalacticShrine.Geometrie.Rectangle;
using RayonApparence = GalacticShrine.Geometrie.Rayon;
using ModeFusion = GalacticShrine.Enumerations.Graphisme.ModeFusion;

namespace GalacticShrine.Apparence.Tests.Graphisme;

public sealed class SurfaceEtToileTests {

  [Fact(DisplayName = "Surface | Constructeur | Cree Une Image Rgba32")]
  public void Surface_Constructeur_CreeUneImageRgba32() {
    Surface surface = new(4, 3);

    Assert.Equal(4, surface.Largeur);
    Assert.Equal(3, surface.Hauteur);
    Assert.NotNull(surface.Image);
  }

  [Fact(DisplayName = "Toile | Effacer | Remplit La Surface")]
  public void Toile_Effacer_RemplirSurface() {
    Surface surface = new(2, 2);
    Toile toile = new(surface);
    Couleur couleur = new(1, 2, 3, 4);

    toile.Effacer(couleur);

    Assert.Equal(couleur, surface.Image.LirePixel(0, 0));
    Assert.Equal(couleur, surface.Image.LirePixel(1, 1));
  }

  [Fact(DisplayName = "Toile | Dessiner Rectangle | Respecte Les Limites De La Surface")]
  public void Toile_DessinerRectangle_RespecteLesLimitesDeLaSurface() {
    Surface surface = new(3, 3);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur fond = new(0, 0, 0, 0);
    Couleur rouge = new(255, 0, 0, 255);

    toile.Effacer(fond);
    toile.DessinerRectangle(new RectangleApparence(1, 1, 5, 5), rouge);

    Assert.Equal(fond, surface.Image.LirePixel(0, 0));
    Assert.Equal(rouge, surface.Image.LirePixel(1, 1));
    Assert.Equal(rouge, surface.Image.LirePixel(2, 2));
  }

  [Fact(DisplayName = "Toile | Dessiner Bordure | Trace Les Quatre Cotes")]
  public void Toile_DessinerBordure_TraceLesQuatreCotes() {
    Surface surface = new(4, 4);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur fond = new(0, 0, 0, 0);
    Couleur blanc = new(255, 255, 255, 255);

    toile.Effacer(fond);
    toile.DessinerBordure(new RectangleApparence(0, 0, 4, 4), new Stylo(blanc));

    Assert.Equal(blanc, surface.Image.LirePixel(0, 0));
    Assert.Equal(blanc, surface.Image.LirePixel(3, 0));
    Assert.Equal(blanc, surface.Image.LirePixel(0, 3));
    Assert.Equal(blanc, surface.Image.LirePixel(3, 3));
    Assert.Equal(fond, surface.Image.LirePixel(1, 1));
  }

  [Fact(DisplayName = "Toile | Dessiner Image | Copie Les Pixels Sources")]
  public void Toile_DessinerImage_CopieLesPixelsSources() {
    Surface surface = new(3, 3);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    ImageApparence source = new(1, 1);
    Couleur couleur = new(4, 5, 6, 255);

    source.DefinirPixel(0, 0, couleur);
    toile.DessinerImage(source, new RectangleApparence(0, 0, 1, 1), new PointApparence(2, 2));

    Assert.Equal(couleur, surface.Image.LirePixel(2, 2));
  }

  [Fact(DisplayName = "Toile | Dessiner Rectangle Arrondi | Ne Remplit Pas Les Coins Exterieurs")]
  public void Toile_DessinerRectangleArrondi_NeRemplitPasLesCoinsExterieurs() {
    Surface surface = new(5, 5);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur fond = new(0, 0, 0, 0);
    Couleur couleur = new(10, 20, 30, 255);

    toile.Effacer(fond);
    toile.DessinerRectangleArrondi(new RectangleApparence(0, 0, 5, 5), new RayonApparence(2), couleur);

    Assert.Equal(fond, surface.Image.LirePixel(0, 0));
    Assert.Equal(couleur, surface.Image.LirePixel(2, 2));
  }
}

public sealed class ToileRenduAvanceTests {

  [Fact(DisplayName = "Toile | Dessiner Ligne | Trace Une Diagonale")]
  public void Toile_DessinerLigne_TraceUneDiagonale() {
    Surface surface = new(3, 3);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur rouge = new(255, 0, 0, 255);

    toile.DessinerLigne(new PointApparence(0, 0), new PointApparence(2, 2), new Stylo(rouge));

    Assert.Equal(rouge, surface.Image.LirePixel(0, 0));
    Assert.Equal(rouge, surface.Image.LirePixel(1, 1));
    Assert.Equal(rouge, surface.Image.LirePixel(2, 2));
  }

  [Fact(DisplayName = "Toile | Remplir Ellipse | Remplit Le Centre")]
  public void Toile_RemplirEllipse_RemplitLeCentre() {
    Surface surface = new(5, 5);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    Couleur fond = new(0, 0, 0, 0);
    Couleur blanc = new(255, 255, 255, 255);

    toile.Effacer(fond);
    toile.RemplirEllipse(new RectangleApparence(0, 0, 5, 5), blanc);

    Assert.Equal(blanc, surface.Image.LirePixel(2, 2));
    Assert.Equal(fond, surface.Image.LirePixel(0, 0));
  }

  [Fact(DisplayName = "Toile | Dessiner Image Redimensionnee | Echantillonne Les Pixels")]
  public void Toile_DessinerImageRedimensionnee_EchantillonneLesPixels() {
    Surface surface = new(4, 4);
    Toile toile = new(surface) { ModeFusion = ModeFusion.Remplacer };
    ImageApparence source = new(2, 2);
    Couleur rouge = new(255, 0, 0, 255);
    Couleur bleu = new(0, 0, 255, 255);

    source.DefinirPixel(0, 0, rouge);
    source.DefinirPixel(1, 1, bleu);
    toile.DessinerImageRedimensionnee(source, new RectangleApparence(0, 0, 4, 4));

    Assert.Equal(rouge, surface.Image.LirePixel(0, 0));
    Assert.Equal(bleu, surface.Image.LirePixel(3, 3));
  }
}
