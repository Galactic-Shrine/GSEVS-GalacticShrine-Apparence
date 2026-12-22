#nullable enable
using System;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Représente un stylo simple pour tracer des bordures.
	 *   [EN] Represents a simple pen for drawing borders.
	 * </summary>
	 **/
	public readonly struct Stylo {

		/**
		 * <summary>
		 *   [FR] Couleur du stylo.
		 *   [EN] Color of the pen.
		 * </summary>
		 **/
		public Couleur Couleur { get; }

		/**
		 * <summary>
		 *   [FR] Épaisseur du stylo (en pixels).
		 *   [EN] Thickness of the pen (in pixels).
		 * </summary>
		 **/
		public int Epaisseur { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau stylo avec la couleur et l'épaisseur spécifiées.
		 *   [EN] Creates a new pen with the specified color and thickness.
		 * </summary>
		 **/
		public Stylo(Couleur Couleur, int Epaisseur = 1) {

			this.Couleur = Couleur;
			this.Epaisseur = Math.Max(1, Epaisseur);
		}
	}
}
