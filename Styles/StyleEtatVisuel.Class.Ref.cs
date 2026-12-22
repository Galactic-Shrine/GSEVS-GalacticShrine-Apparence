#nullable enable
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Geometrie;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Styles {

	/**
	 * <summary>
	 *   [FR] Style appliqué pour un état visuel donné.
	 *   [EN] Style applied for a given visual state.
	 * </summary>
	 **/
	public sealed class StyleEtatVisuel {

		public StyleFond Fond { get; set; } = StyleFond.Transparent();

		public Bordure? Bordure { get; set; }

		public Rayon Rayon { get; set; } = new(0);

		public Couleur? CouleurTexte { get; set; }

		public double Opacite { get; set; } = 1.0;
	}
}
