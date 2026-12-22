using GalacticShrine.Enumerations.Styles;
using GalacticShrine.Apparence.Styles;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Tests.Styles;

public sealed class StyleTests {

  [Fact(DisplayName = "CollectionEtatsVisuels | Obtenir | Cree Un Etat A La Demande")]
  public void CollectionEtatsVisuels_Obtenir_CreeUnEtatALaDemande() {
    CollectionEtatsVisuels collection = new();

    StyleEtatVisuel normal = collection.Obtenir(EtatVisuel.Normal);
    StyleEtatVisuel survol = collection[EtatVisuel.Survol];

    Assert.NotNull(normal);
    Assert.NotNull(survol);
    Assert.Same(normal, collection.Normal);
  }

  [Fact(DisplayName = "StyleFond | Uni | Conserve Couleur Et Opacite")]
  public void StyleFond_Uni_ConserveCouleurEtOpacite() {
    Couleur couleur = new(1, 2, 3, 4);

    StyleFond fond = StyleFond.Uni(couleur, 0.5);

    Assert.Equal(couleur, fond.Couleur);
    Assert.Equal(0.5, fond.Opacite);
    Assert.False(fond.EstTransparent);
  }

  [Fact(DisplayName = "StyleFenetre | Constructeur | Contient Barre Titre Et Boutons")]
  public void StyleFenetre_Constructeur_ContientBarreTitreEtBoutons() {
    StyleFenetre fenetre = new() { Nom = "Test" };
    fenetre.Boutons["Primaire"] = new StyleBouton { Nom = "Primaire" };

    Assert.Equal("Test", fenetre.Nom);
    Assert.NotNull(fenetre.BarreTitre);
    Assert.True(fenetre.Boutons.ContainsKey("Primaire"));
  }
}
