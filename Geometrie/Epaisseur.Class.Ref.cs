#nullable enable
using System;

namespace GalacticShrine.Geometrie {

	/**
	 * <summary>
	 *   [FR] Représente une épaisseur sur quatre côtés.
	 *   [EN] Represents a four-sided thickness.
	 * </summary>
	 **/
	public readonly struct Epaisseur : IEquatable<Epaisseur> {

		/**
		 * <summary>
		 *   [FR] Épaisseur du côté gauche.
		 *   [EN] Thickness of the left side.
		 * </summary>
		 **/
		public int Gauche { get; }

		/**
		 * <summary>
		 *   [FR] Épaisseur du côté haut.
		 *   [EN] Thickness of the top side.
		 * </summary>
		 **/
		public int Haut { get; }

		/**
		 * <summary>
		 *   [FR] Épaisseur du côté droit.
		 *   [EN] Thickness of the right side.
		 * </summary>
		 **/
		public int Droite { get; }

		/**
		 * <summary>
		 *   [FR] Épaisseur du côté bas.
		 *   [EN] Thickness of the bottom side.
		 * </summary>
		 **/
		public int Bas { get; }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance d'Epaisseur avec la même valeur pour tous les côtés.
		 *   [EN] Creates a new instance of Epaisseur with the same value for all sides.
		 * </summary>
		 **/
		public Epaisseur(int Valeur) : this(Valeur, Valeur, Valeur, Valeur) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance d'Epaisseur avec des valeurs spécifiques pour chaque côté.
		 *   [EN] Creates a new instance of Epaisseur with specific values for each side.
		 * </summary>
		 **/
		public Epaisseur(int Gauche, int Haut, int Droite, int Bas) {

			this.Gauche = Math.Max(0, Gauche);
			this.Haut = Math.Max(0, Haut);
			this.Droite = Math.Max(0, Droite);
			this.Bas = Math.Max(0, Bas);
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si deux instances d'Epaisseur sont égales.
		 *   [EN] Checks if two instances of Epaisseur are equal.
		 * </summary>
		 **/
		public bool Equals(Epaisseur Other) => Gauche == Other.Gauche && Haut == Other.Haut && Droite == Other.Droite && Bas == Other.Bas;

		/**
		 * <summary>
		 *   [FR] Vérifie si l'objet spécifié est égal à l'instance actuelle.
		 *   [EN] Checks if the specified object is equal to the current instance.
		 * </summary>
		 **/
		public override bool Equals(object? Obj) => Obj is Epaisseur Epaisseur && Equals(Epaisseur);

		/**
		 * <summary>
		 *   [FR] Obtient le code de hachage pour l'instance actuelle.
		 *   [EN] Gets the hash code for the current instance.
		 * </summary>
		 **/
		public override int GetHashCode() => HashCode.Combine(Gauche, Haut, Droite, Bas);
	}
}
