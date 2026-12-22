#nullable enable
using System;

namespace GalacticShrine.Geometrie {

	/**
	 * <summary>
	 *   [FR] Représente un rayon de coin arrondi.
	 *   [EN] Represents a corner radius.
	 * </summary>
	 **/
	public readonly struct Rayon : IEquatable<Rayon> {

		/**
		 * <summary>
		 *   [FR] Rayon du coin supérieur gauche.
		 *   [EN] Radius of the top-left corner.
		 * </summary>
		 **/
		public int HautGauche { get; }

		/**
		 * <summary>
		 *   [FR] Rayon du coin supérieur droit.
		 *   [EN] Radius of the top-right corner.
		 * </summary>
		 **/
		public int HautDroite { get; }

		/**
		 * <summary>
		 *   [FR] Rayon du coin inférieur droit.
		 *   [EN] Radius of the bottom-right corner.
		 * </summary>
		 **/
		public int BasDroite { get; }

		/**
		 * <summary>
		 *   [FR] Rayon du coin inférieur gauche.
		 *   [EN] Radius of the bottom-left corner.
		 * </summary>
		 **/
		public int BasGauche { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau rayon avec la même valeur pour tous les coins.
		 *   [EN] Creates a new radius with the same value for all corners.
		 * </summary>
		 **/
		public Rayon(int Valeur) : this(Valeur, Valeur, Valeur, Valeur) { }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau rayon avec des valeurs spécifiques pour chaque coin.
		 *   [EN] Creates a new radius with specific values for each corner.
		 * </summary>
		 **/
		public Rayon(int HautGauche, int HautDroite, int BasDroite, int BasGauche) {

			this.HautGauche = Math.Max(0, HautGauche);
			this.HautDroite = Math.Max(0, HautDroite);
			this.BasDroite = Math.Max(0, BasDroite);
			this.BasGauche = Math.Max(0, BasGauche);
		}

		/**
		 * <summary>
		 *   [FR] Détermine si deux rayons sont égaux.
		 *   [EN] Determines whether two radii are equal.
		 * </summary>
		 **/
		public bool Equals(Rayon Autres) => HautGauche == Autres.HautGauche && HautDroite == Autres.HautDroite && BasDroite == Autres.BasDroite && BasGauche == Autres.BasGauche;

		/**
		 * <summary>
		 *   [FR] Détermine si un objet est égal à ce rayon.
		 *   [EN] Determines whether an object is equal to this radius.
		 * </summary>
		 **/
		public override bool Equals(object? Obj) => Obj is Rayon Rayon && Equals(Rayon);

		/**
		 * <summary>
		 *   [FR] Retourne le code de hachage pour ce rayon.
		 *   [EN] Returns the hash code for this radius.
		 * </summary>
		 **/
		public override int GetHashCode() => HashCode.Combine(HautGauche, HautDroite, BasDroite, BasGauche);
	}
}
