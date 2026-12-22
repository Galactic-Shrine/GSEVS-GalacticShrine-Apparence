#nullable enable

namespace GalacticShrine.Enumerations.Graphisme {

	/**
	 * <summary>
	 *   [FR] Orientation d'un dégradé linéaire.
	 *   [EN] Orientation of a linear gradient.
	 * </summary>
	 **/
	public enum OrientationDegrade {

		/**
		 * <summary>
		 *   [FR] De gauche à droite.
		 *   [EN] From left to right.
		 * </summary>
		 **/
		Horizontal,

		/**
		 * <summary>
		 *   [FR] De haut en bas.
		 *   [EN] From top to bottom.
		 * </summary>
		 **/
		Vertical,

		/**
		 * <summary>
		 *   [FR] Du coin haut-gauche vers le coin bas-droit.
		 *   [EN] From top-left corner to bottom-right corner.
		 * </summary>
		 **/
		DiagonaleDescendante,

		/**
		 * <summary>
		 *   [FR] Du coin bas-gauche vers le coin haut-droit.
		 *   [EN] From bottom-left corner to top-right corner.
		 * </summary>
		 **/
		DiagonaleMontante
	}
}
