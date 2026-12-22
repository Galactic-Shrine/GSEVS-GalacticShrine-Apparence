#nullable enable
using GalacticShrine.Geometrie;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Styles {

	/**
	 * <summary>
	 *   [FR] Décrit le style d'une barre de titre.
	 *   [EN] Describes a title bar style.
	 * </summary>
	 **/
	public sealed class StyleBarreTitre {

		public int Hauteur { get; set; } = 32;

		public StyleFond Fond { get; set; } = StyleFond.Transparent();

		public Couleur CouleurTitre { get; set; } = new Couleur(255, 255, 255, 255);

		public Rayon Rayon { get; set; } = new(0);
	}
}
