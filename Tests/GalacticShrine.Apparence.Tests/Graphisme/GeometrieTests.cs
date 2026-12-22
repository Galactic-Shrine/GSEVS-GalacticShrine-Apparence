/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using RectangleApparence = GalacticShrine.Geometrie.Rectangle;
using TailleApparence = GalacticShrine.Geometrie.Taille;
using PointApparence = GalacticShrine.Geometrie.Point;

namespace GalacticShrine.Apparence.Tests.Graphisme;

public sealed class GeometrieTests {

  [Fact(DisplayName = "Rectangle | Intersecter | Retourne La Zone Commune")]
  public void Rectangle_Intersecter_RetourneZoneCommune() {
    RectangleApparence a = new(0, 0, 10, 10);
    RectangleApparence b = new(5, 2, 10, 3);

    RectangleApparence intersection = a.Intersecter(b);

    Assert.Equal(new RectangleApparence(5, 2, 5, 3), intersection);
  }

  [Fact(DisplayName = "Rectangle | Contient | Exclut Droite Et Bas")]
  public void Rectangle_Contient_ExclutDroiteEtBas() {
    RectangleApparence rectangle = new(10, 20, 5, 6);

    Assert.True(rectangle.Contient(10, 20));
    Assert.True(rectangle.Contient(14, 25));
    Assert.False(rectangle.Contient(15, 25));
    Assert.False(rectangle.Contient(14, 26));
  }

  [Fact(DisplayName = "Geometrie | Egalite Et ToString | Utilisent Les Valeurs")]
  public void Geometrie_EgaliteEtToString_UtilisentLesValeurs() {
    Assert.Equal(new PointApparence(1, 2), new PointApparence(1, 2));
    Assert.Equal("1;2", new PointApparence(1, 2).ToString());
    Assert.Equal(new TailleApparence(8, 9), new TailleApparence(8, 9));
    Assert.Equal("8x9", new TailleApparence(8, 9).ToString());
  }
}
