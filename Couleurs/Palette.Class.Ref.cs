#nullable enable
using System;
using System.Collections.Generic;
using GalacticShrine.Exceptions;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Couleurs {

	/**
	 * <summary>
	 *   [FR] Représente une palette de couleurs indépendante de toute technologie d'affichage.
	 *   [EN] Represents a color palette independent from any display technology.
	 * </summary>
	 **/
	public sealed class Palette {

		/**
		 * <summary>
		 *   [FR] Dictionnaire interne des couleurs de la palette.
		 *   [EN] Internal dictionary of the palette colors.
		 * </summary>
		 **/
		private readonly Dictionary<string, Couleur> _Couleurs;

		/**
		 * <summary>
		 *   [FR] Nombre de couleurs dans la palette.
		 *   [EN] Number of colors in the palette.
		 * </summary>
		 **/
		public int Nombre => _Couleurs.Count;

		/**
		 * <summary>
		 *   [FR] Dictionnaire des couleurs de la palette.
		 *   [EN] Dictionary of the palette colors.
		 * </summary>
		 **/
		public IReadOnlyDictionary<string, Couleur> Couleurs => _Couleurs;

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle palette de couleurs vide.
		 *   [EN] Creates a new empty color palette.
		 * </summary>
		 **/
		public Palette() => _Couleurs = new Dictionary<string, Couleur>(StringComparer.OrdinalIgnoreCase);

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle palette de couleurs avec les couleurs spécifiées.
		 *   [EN] Creates a new color palette with the specified colors.
		 * </summary>
		 **/
		public void Definir(string Nom, Couleur Couleur) {

			if(string.IsNullOrWhiteSpace(Nom)) {

				throw new GsArgumentException(nameof(Nom));
			}

			_Couleurs[Nom.Trim()] = Couleur;
		}
		
		/**
		 * <summary>
		 *   [FR] Tente d'obtenir une couleur par son nom.
		 *   [EN] Tries to get a color by its name.
		 * </summary>
		 **/
		public bool EssayerObtenir(string Nom, out Couleur Couleur) {

			Couleur = default;

			if(string.IsNullOrWhiteSpace(Nom)) {

				return false;
			}

			return _Couleurs.TryGetValue(Nom.Trim(), out Couleur);
		}

		/**
		 * <summary>
		 *   [FR] Obtient une couleur par son nom, ou lève une exception si elle n'existe pas.
		 *   [EN] Gets a color by its name, or throws an exception if it does not exist.
		 * </summary>
		 **/
		public Couleur Obtenir(string Nom) {

			if(EssayerObtenir(Nom, out Couleur Couleur)) {

				return Couleur;
			}

			throw new GsCleIntrouvableException($"Couleur introuvable : {Nom}");
		}

		/**
		 * <summary>
		 *   [FR] Obtient une couleur par son nom, ou retourne une valeur par défaut si elle n'existe pas.
		 *   [EN] Gets a color by its name, or returns a default value if it does not exist.
		 * </summary>
		 **/
		public Couleur ObtenirOuDefaut(string Nom, Couleur Defaut) => EssayerObtenir(Nom, out Couleur Couleur) ? Couleur : Defaut;

		/**
		 * <summary>
		 *   [FR] Supprime une couleur de la palette par son nom.
		 *   [EN] Removes a color from the palette by its name.
		 * </summary>
		 **/
		public void Supprimer(string Nom) {

			if(!string.IsNullOrWhiteSpace(Nom)) {

				_Couleurs.Remove(Nom.Trim());
			}
		}

		/**
		 * <summary>
		 *   [FR] Vide la palette de toutes ses couleurs.
		 *   [EN] Clears the palette of all its colors.
		 * </summary>
		 **/
		public void Vider() => _Couleurs.Clear();

		/**
		 * <summary>
		 *   [FR] Fusionne une autre palette dans cette palette.
		 *   [EN] Merges another palette into this palette.
		 * </summary>
		 * <param name="Autre">
		 *   [FR] La palette à fusionner.
		 *   [EN] The palette to merge.
		 * </param>
		 * <param name="Remplacer">
		 *   [FR] Indique si les couleurs existantes doivent être remplacées par celles de l'autre palette.
		 *   [EN] Indicates whether existing colors should be replaced by those from the other palette.
		 * </param>
		 **/
		public void Fusionner(Palette Autre, bool Remplacer = true) {

			if(Autre is null) {

				throw new GsArgumentNulException(nameof(Autre));
			}

			foreach(KeyValuePair<string, Couleur> Entree in Autre.Couleurs) {

				if(Remplacer || !_Couleurs.ContainsKey(Entree.Key)) {

					_Couleurs[Entree.Key] = Entree.Value;
				}
			}
		}
	}
}
