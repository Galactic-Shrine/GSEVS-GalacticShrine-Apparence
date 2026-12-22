#nullable enable
using GalacticShrine.Geometrie;
using GalacticShrine.Exceptions;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Décrit une bordure avancée : épaisseur par côté, rayon et couleur ou dégradé.
	 *   [EN] Describes an advanced border: per-side thickness, radius and color or gradient.
	 * </summary>
	 **/
	public sealed class Bordure {

		/**
		 * <summary>
		 *   [FR] Couleur unie de la bordure.
		 *   [EN] Solid border color.
		 * </summary>
		 **/
		public Couleur Couleur { get; }

		/**
		 * <summary>
		 *   [FR] Dégradé optionnel de la bordure.
		 *   [EN] Optional border gradient.
		 * </summary>
		 **/
		public Degrade? Degrade { get; }

		/**
		 * <summary>
		 *   [FR] Épaisseur de la bordure par côté.
		 *   [EN] Per-side border thickness.
		 * </summary>
		 **/
		public Epaisseur Epaisseur { get; }

		/**
		 * <summary>
		 *   [FR] Rayon des coins de la bordure.
		 *   [EN] Border corner radius.
		 * </summary>
		 **/
		public Rayon Rayon { get; }

		/**
		 * <summary>
		 *   [FR] Indique si la bordure utilise un dégradé.
		 *   [EN] Indicates whether the border uses a gradient.
		 * </summary>
		 **/
		public bool UtiliseDegrade => Degrade is not null;

		/**
		 * <summary>
		 *   [FR] Crée une bordure à couleur unie.
		 *   [EN] Creates a solid-color border.
		 * </summary>
		 **/
		public Bordure(Couleur Couleur, int Epaisseur = 1) : this(Couleur, new Epaisseur(Epaisseur), new Rayon(0)) { }

		/**
		 * <summary>
		 *   [FR] Crée une bordure à couleur unie avec une épaisseur et un rayon avancés.
		 *   [EN] Creates a solid-color border with advanced thickness and radius.
		 * </summary>
		 **/
		public Bordure(Couleur Couleur, Epaisseur Epaisseur, Rayon Rayon) {

			this.Couleur = Couleur;
			this.Epaisseur = Epaisseur;
			this.Rayon = Rayon;
		}

		/**
		 * <summary>
		 *   [FR] Crée une bordure en dégradé.
		 *   [EN] Creates a gradient border.
		 * </summary>
		 **/
		public Bordure(Degrade Degrade, int Epaisseur = 1) : this(Degrade, new Epaisseur(Epaisseur), new Rayon(0)) { }

		/**
		 * <summary>
		 *   [FR] Crée une bordure en dégradé avec une épaisseur et un rayon avancés.
		 *   [EN] Creates a gradient border with advanced thickness and radius.
		 * </summary>
		 **/
		public Bordure(Degrade Degrade, Epaisseur Epaisseur, Rayon Rayon) {

			this.Degrade = Degrade ?? throw new GsArgumentNulException(nameof(Degrade));
			this.Epaisseur = Epaisseur;
			this.Rayon = Rayon;
		}

		/**
		 * <summary>
		 *   [FR] Résout la couleur de la bordure pour un pixel donné.
		 *   [EN] Resolves the border color for a given pixel.
		 * </summary>
		 **/
		public Couleur ObtenirCouleur(int X, int Y, Rectangle Zone) {

			return Degrade is null ? Couleur : Degrade.ObtenirCouleur(X, Y, Zone);
		}
	}
}
