#nullable enable
using System.Collections.Generic;
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Geometrie;

namespace GalacticShrine.Apparence.Styles {

	/**
	 * <summary>
	 *   [FR] Décrit le style complet d'une fenêtre.
	 *   [EN] Describes a complete window style.
	 * </summary>
	 **/
	public sealed class StyleFenetre {

		public string Nom { get; set; } = string.Empty;

		public StyleFond Fond { get; set; } = StyleFond.Transparent();

		public Bordure? Bordure { get; set; }

		public Rayon Rayon { get; set; } = new(0);

		public StyleBarreTitre BarreTitre { get; set; } = new();

		public Dictionary<string, StyleBouton> Boutons { get; } = new(System.StringComparer.OrdinalIgnoreCase);
	}
}
