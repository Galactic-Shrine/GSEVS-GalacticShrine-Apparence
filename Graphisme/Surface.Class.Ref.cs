#nullable enable

using GalacticShrine.Enumerations.Images;
using GalacticShrine.Exceptions;
using GalacticShrine.Images;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Surface de rendu interne du moteur Apparence.
	 *   [EN] Internal rendering surface of the Apparence engine.
	 * </summary>
	 **/
	public sealed class Surface {

		/**
		 * <summary>
		 *   [FR] Image interne de la surface.
		 *   [EN] Internal image of the surface.
		 * </summary>
		 **/
		public Image Image { get; }

		/**
		 * <summary>
		 *   [FR] Largeur de la surface.
		 *   [EN] Width of the surface.
		 * </summary>
		 **/
		public int Largeur => Image.Largeur;

		/**
		 * <summary>
		 *   [FR] Hauteur de la surface.
		 *   [EN] Height of the surface.
		 * </summary>
		 **/
		public int Hauteur => Image.Hauteur;

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle surface avec la largeur et la hauteur spécifiées.
		 *   [EN] Creates a new surface with the specified width and height.
		 * </summary>
		 **/
		public Surface(int Largeur, int Hauteur) => Image = new Image(Largeur, Hauteur, FormatPixel.Rgba32);

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle surface avec l'image spécifiée.
		 *   [EN] Creates a new surface with the specified image.
		 * </summary>
		 **/
		public Surface(Image Image) => this.Image = Image ?? throw new GsArgumentNulException(nameof(Image));
	}
}
