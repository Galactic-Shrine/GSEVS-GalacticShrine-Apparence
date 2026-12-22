#nullable enable
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Représente un pinceau simple à couleur unie.
	 *   [EN] Represents a simple solid-color brush.
	 * </summary>
	 **/
	public readonly struct Pinceau {

		/**
		 * <summary>
		 *   [FR] Couleur du pinceau.
		 *   [EN] Color of the brush.
		 * </summary>
		 **/
		public Couleur Couleur { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau pinceau avec la couleur spécifiée.
		 *   [EN] Creates a new brush with the specified color.
		 * </summary>
		 **/
		public Pinceau(Couleur Couleur) => this.Couleur = Couleur;

		/**
		 * <summary>
		 *   [FR] Conversion implicite d'une couleur en pinceau.
		 *   [EN] Implicit conversion from a color to a brush.
		 * </summary>
		 **/
		public static implicit operator Pinceau(Couleur Couleur) => new(Couleur);
	}
}
