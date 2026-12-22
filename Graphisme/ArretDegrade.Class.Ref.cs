#nullable enable
using System;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Représente un arrêt de couleur dans un dégradé.
	 *   [EN] Represents a color stop in a gradient.
	 * </summary>
	 **/
	public readonly struct ArretDegrade : IEquatable<ArretDegrade> {

		/**
		 * <summary>
		 *   [FR] Position normalisée de l'arrêt, entre 0 et 1.
		 *   [EN] Normalized stop position, between 0 and 1.
		 * </summary>
		 **/
		public double Position { get; }

		/**
		 * <summary>
		 *   [FR] Couleur associée à l'arrêt.
		 *   [EN] Color associated with the stop.
		 * </summary>
		 **/
		public Couleur Couleur { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouvel arrêt de dégradé.
		 *   [EN] Creates a new gradient stop.
		 * </summary>
		 **/
		public ArretDegrade(double Position, Couleur Couleur) {

			this.Position = Math.Max(0d, Math.Min(1d, Position));
			this.Couleur = Couleur;
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si deux arrêts sont égaux.
		 *   [EN] Checks if two stops are equal.
		 * </summary>
		 **/
		public bool Equals(ArretDegrade Autre) => Position.Equals(Autre.Position) && Couleur.Equals(Autre.Couleur);

		/**
		 * <summary>
		 *   [FR] Vérifie si un objet est égal à cet arrêt.
		 *   [EN] Checks if an object is equal to this stop.
		 * </summary>
		 **/
		public override bool Equals(object? Obj) => Obj is ArretDegrade Arret && Equals(Arret);

		/**
		 * <summary>
		 *   [FR] Retourne le code de hachage de l'arrêt.
		 *   [EN] Returns the hash code of the stop.
		 * </summary>
		 **/
		public override int GetHashCode() => HashCode.Combine(Position, Couleur);
	}
}
