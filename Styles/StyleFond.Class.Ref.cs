#nullable enable
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Styles {

	/**
	 * <summary>
	 *   [FR] Décrit le fond d'un élément : couleur unie, dégradé ou transparence.
	 *   [EN] Describes an element background: solid color, gradient or transparency.
	 * </summary>
	 **/
	public sealed class StyleFond {

		public Couleur? Couleur { get; set; }

		public Degrade? Degrade { get; set; }

		public double Opacite { get; set; } = 1.0;

		public bool EstTransparent => Couleur is null && Degrade is null;

		public static StyleFond Transparent() => new();

		public static StyleFond Uni(Couleur Couleur, double Opacite = 1.0) => new() { Couleur = Couleur, Opacite = Opacite };

		public static StyleFond AvecDegrade(Degrade Degrade, double Opacite = 1.0) => new() { Degrade = Degrade, Opacite = Opacite };
	}
}
