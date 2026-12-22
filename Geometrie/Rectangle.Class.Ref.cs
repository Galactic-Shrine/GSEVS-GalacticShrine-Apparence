#nullable enable
using System;

namespace GalacticShrine.Geometrie {

	/**
	 * <summary>
	 *   [FR] Représente un rectangle en coordonnées entières.
	 *   [EN] Represents a rectangle using integer coordinates.
	 * </summary>
	 **/
	public readonly struct Rectangle : IEquatable<Rectangle> {

		/**
		 * <summary>
		 *   [FR] Coordonnée X du coin supérieur gauche du rectangle.
		 *   [EN] X coordinate of the top-left corner of the rectangle.
		 * </summary>
		 **/
		public int X { get; }

		/**
		 * <summary>
		 *   [FR] Coordonnée Y du coin supérieur gauche du rectangle.
		 *   [EN] Y coordinate of the top-left corner of the rectangle.
		 * </summary>
		 **/
		public int Y { get; }

		/**
		 * <summary>
		 *   [FR] Largeur du rectangle.
		 *   [EN] Width of the rectangle.
		 * </summary>
		 **/
		public int Largeur { get; }

		/**
		 * <summary>
		 *   [FR] Hauteur du rectangle.
		 *   [EN] Height of the rectangle.
		 * </summary>
		 **/
		public int Hauteur { get; }

		/**
		 * <summary>
		 *   [FR] Coordonnée X du coin gauche du rectangle.
		 *   [EN] X coordinate of the left edge of the rectangle.
		 * </summary>
		 **/
		public int Gauche => X;

		/**
		 * <summary>
		 *   [FR] Coordonnée Y du coin supérieur du rectangle.
		 *   [EN] Y coordinate of the top edge of the rectangle.
		 * </summary>
		 **/
		public int Haut => Y;

		/**
		 * <summary>
		 *   [FR] Coordonnée X du coin droit du rectangle.
		 *   [EN] X coordinate of the right edge of the rectangle.
		 * </summary>
		 **/
		public int Droite => X + Largeur;

		/**
		 * <summary>
		 *   [FR] Coordonnée Y du coin inférieur du rectangle.
		 *   [EN] Y coordinate of the bottom edge of the rectangle.
		 * </summary>
		 **/
		public int Bas => Y + Hauteur;

		/**
		 * <summary>
		 *   [FR] Indique si le rectangle est vide (largeur ou hauteur <= 0).
		 *   [EN] Indicates whether the rectangle is empty (width or height <= 0).
		 * </summary>
		 **/
		public bool EstVide => Largeur <= 0 || Hauteur <= 0;

		/**
		 * <summary>
		 *   [FR] Crée un nouveau rectangle avec les coordonnées et dimensions spécifiées.
		 *   [EN] Creates a new rectangle with the specified coordinates and dimensions.
		 * </summary>
		 **/
		public Rectangle(int X, int Y, int Largeur, int Hauteur) {

			this.X = X;
			this.Y = Y;
			this.Largeur = Largeur;
			this.Hauteur = Hauteur;
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si un point (X, Y) est contenu dans le rectangle.
		 *   [EN] Checks if a point (X, Y) is contained within the rectangle.
		 * </summary>
		 **/
		public bool Contient(int X, int Y) => X >= Gauche && X < Droite && Y >= Haut && Y < Bas;

		/**
		 * <summary>
		 *   [FR] Vérifie si un point est contenu dans le rectangle.
		 *   [EN] Checks if a point is contained within the rectangle.
		 * </summary>
		 **/
		public Rectangle Decaler(int X, int Y) => new(this.X + X, this.Y + Y, Largeur, Hauteur);

		/**
		 * <summary>
		 *   [FR] Calcule l'intersection entre ce rectangle et un autre.
		 *   [EN] Computes the intersection between this rectangle and another.
		 * </summary>
		 **/
		public Rectangle Intersecter(Rectangle Autre) {

			int NouveauGauche = Math.Max(Gauche, Autre.Gauche);
			int NouveauHaut = Math.Max(Haut, Autre.Haut);
			int NouveauDroite = Math.Min(Droite, Autre.Droite);
			int NouveauBas = Math.Min(Bas, Autre.Bas);

			return new Rectangle(NouveauGauche, NouveauHaut, Math.Max(0, NouveauDroite - NouveauGauche), Math.Max(0, NouveauBas - NouveauHaut));
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si ce rectangle est égal à un autre.
		 *   [EN] Checks if this rectangle is equal to another.
		 * </summary>
		 **/
		public bool Equals(Rectangle Autres) => X == Autres.X && Y == Autres.Y && Largeur == Autres.Largeur && Hauteur == Autres.Hauteur;

		/**
		 * <summary>
		 *   [FR] Vérifie si ce rectangle est égal à un autre objet.
		 *   [EN] Checks if this rectangle is equal to another object.
		 * </summary>
		 **/
		public override bool Equals(object? Obj) => Obj is Rectangle Rectangle && Equals(Rectangle);

		/**
		 * <summary>
		 *   [FR] Calcule le code de hachage pour ce rectangle.
		 *   [EN] Computes the hash code for this rectangle.
		 * </summary>
		 **/
		public override int GetHashCode() => HashCode.Combine(X, Y, Largeur, Hauteur);

		/**
		 * <summary>
		 *   [FR] Retourne une représentation textuelle du rectangle.
		 *   [EN] Returns a textual representation of the rectangle.
		 * </summary>
		 **/
		public override string ToString() => $"{X};{Y};{Largeur};{Hauteur}";

		/**
		 * <summary>
		 *   [FR] Opérateur d'égalité pour comparer deux rectangles.
		 *   [EN] Equality operator to compare two rectangles.
		 * </summary>
		 **/
		public static bool operator ==(Rectangle Gauche, Rectangle Droite) => Gauche.Equals(Droite);

		/**
		 * <summary>
		 *   [FR] Opérateur de différence pour comparer deux rectangles.
		 *   [EN] Inequality operator to compare two rectangles.
		 * </summary>
		 **/
		public static bool operator !=(Rectangle Gauche, Rectangle Droite) => !Gauche.Equals(Droite);
	}
}
