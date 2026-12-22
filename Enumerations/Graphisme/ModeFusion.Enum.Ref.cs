#nullable enable

namespace GalacticShrine.Enumerations.Graphisme {

	/**
	 * <summary>
	 *   [FR] Mode de fusion utilisé par la toile interne.
	 *   [EN] Blending mode used by the internal canvas.
	 * </summary>
	 **/
	public enum ModeFusion {

		/**
		 * <summary>
		 *   [FR] Le pixel source remplace le pixel destination.
		 *   [EN] The source pixel replaces the destination pixel.
		 * </summary>
		 **/
		Remplacer,

		/**
		 * <summary>
		 *   [FR] Le pixel source est mélangé avec le pixel destination.
		 *   [EN] The source pixel is blended with the destination pixel.
		 * </summary>
		 **/
		SourceSurDestination
	}
}
