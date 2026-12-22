#nullable enable

namespace GalacticShrine.Apparence.Styles {

	/**
	 * <summary>
	 *   [FR] Décrit le style complet d'un bouton.
	 *   [EN] Describes a complete button style.
	 * </summary>
	 **/
	public sealed class StyleBouton {

		public string Nom { get; set; } = string.Empty;

		public CollectionEtatsVisuels Etats { get; } = new();
	}
}
