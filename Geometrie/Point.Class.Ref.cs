#nullable enable
using System;

namespace GalacticShrine.Geometrie {

	/**
	 * <summary>
	 *   [FR] Représente un point 2D en coordonnées entières.
	 *   [EN] Represents a 2D point using integer coordinates.
	 * </summary>
	 **/
	public readonly struct Point : IEquatable<Point> {

		/**
		 * <summary>
		 *   [FR] Coordonnée X du point.
		 *   [EN] X coordinate of the point.
		 * </summary>
		 **/
		public int X { get; }

		/**
		 * <summary>
		 *   [FR] Coordonnée Y du point.
		 *   [EN] Y coordinate of the point.
		 * </summary>
		 **/
		public int Y { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau point avec les coordonnées spécifiées.
		 *   [EN] Creates a new point with the specified coordinates.
		 * </summary>
		 **/
		public Point(int X, int Y) {

			this.X = X;
			this.Y = Y;
		}

		/**
		 * <summary>
		 *   [FR] Détermine si deux points sont égaux.
		 *   [EN] Determines whether two points are equal.
		 * </summary>
		 **/
		public bool Equals(Point Autres) => X == Autres.X && Y == Autres.Y;

		/**
		 * <summary>
		 *   [FR] Détermine si un objet est égal à ce point.
		 *   [EN] Determines whether an object is equal to this point.
		 * </summary>
		 **/
		public override bool Equals(object? Obj) => Obj is Point Point && Equals(Point);

		/**
		 * <summary>
		 *   [FR] Retourne le code de hachage pour ce point.
		 *   [EN] Returns the hash code for this point.
		 * </summary>
		 **/
		public override int GetHashCode() => HashCode.Combine(X, Y);

		/**
		 * <summary>
		 *   [FR] Retourne une représentation en chaîne de caractères du point.
		 *   [EN] Returns a string representation of the point.
		 * </summary>
		 **/
		public override string ToString() => $"{X};{Y}";

		/**
		 * <summary>
		 *   [FR] Opérateur d'égalité pour comparer deux points.
		 *   [EN] Equality operator to compare two points.
		 * </summary>
		 **/
		public static bool operator ==(Point Gauche, Point Droite) => Gauche.Equals(Droite);

		/**
		 * <summary>
		 *   [FR] Opérateur de différence pour comparer deux points.
		 *   [EN] Inequality operator to compare two points.
		 * </summary>
		 **/
		public static bool operator !=(Point Gauche, Point Droite) => !Gauche.Equals(Droite);
	}
}
