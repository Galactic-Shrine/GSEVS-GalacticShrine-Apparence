#nullable enable
using System;

namespace GalacticShrine.Geometrie {

	/**
	 * <summary>
	 *   [FR] Représente une taille en pixels.
	 *   [EN] Represents a size in pixels.
	 * </summary>
	 **/
	public readonly struct Taille : IEquatable<Taille> {

		/**
		 * <summary>
		 *   [FR] Largeur de la taille.
		 *   [EN] Width of the size.
		 * </summary>
		 **/
		public int Largeur { get; }

		/**
		 * <summary>
		 *   [FR] Hauteur de la taille.
		 *   [EN] Height of the size.
		 * </summary>
		 **/
		public int Hauteur { get; }

		/**
		 * <summary>
		 *   [FR] Indique si la taille est vide (largeur ou hauteur <= 0).
		 *   [EN] Indicates whether the size is empty (width or height <= 0).
		 * </summary>
		 **/
		public bool EstVide => Largeur <= 0 || Hauteur <= 0;

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle taille avec la largeur et la hauteur spécifiées.
		 *   [EN] Creates a new size with the specified width and height.
		 * </summary>
		 **/
		public Taille(int Largeur, int Hauteur) {

			this.Largeur = Largeur;
			this.Hauteur = Hauteur;
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si deux tailles sont égales.
		 *   [EN] Checks if two sizes are equal.
		 * </summary>
		 **/
		public bool Equals(Taille Autre) => Largeur == Autre.Largeur && Hauteur == Autre.Hauteur;

		/**
		 * <summary>
		 *   [FR] Vérifie si un objet est égal à cette taille.
		 *   [EN] Checks if an object is equal to this size.
		 * </summary>
		 **/
		public override bool Equals(object? Obj) => Obj is Taille Taille && Equals(Taille);

		/**
		 * <summary>
		 *   [FR] Retourne le code de hachage pour cette taille.
		 *   [EN] Returns the hash code for this size.
		 * </summary>
		 **/
		public override int GetHashCode() => HashCode.Combine(Largeur, Hauteur);
		
		/**
		 * <summary>
		 *   [FR] Retourne une représentation textuelle de la taille.
		 *   [EN] Returns a textual representation of the size.
		 * </summary>
		 **/
		public override string ToString() => $"{Largeur}x{Hauteur}";
		
		/**
		 * <summary>
		 *   [FR] Opérateur d'égalité pour comparer deux tailles.
		 *   [EN] Equality operator to compare two sizes.
		 * </summary>
		 **/
		public static bool operator ==(Taille Gauche, Taille Droite) => Gauche.Equals(Droite);

		/**
		 * <summary>
		 *   [FR] Opérateur de différence pour comparer deux tailles.
		 *   [EN] Inequality operator to compare two sizes.
		 * </summary>
		 **/
		public static bool operator !=(Taille Gauche, Taille Droite) => !Gauche.Equals(Droite);
	}
}
