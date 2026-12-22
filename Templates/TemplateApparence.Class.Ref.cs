#nullable enable
using System;
using System.Collections.Generic;
using GalacticShrine.Apparence.Couleurs;
using GalacticShrine.Exceptions;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Templates {

	/**
	 * <summary>
	 *   [FR] Représente un template d'apparence indépendant des technologies d'affichage.
	 *   [EN] Represents an appearance template independent from display technologies.
	 * </summary>
	 **/
	public sealed class TemplateApparence {

		/**
		 * <summary>
		 *   [FR] Nom du template d'apparence.
		 *   [EN] Name of the appearance template.
		 * </summary>
		 **/
		public string Nom { get; set; } = string.Empty;

		/**
		 * <summary>
		 *   [FR] Version du template d'apparence.
		 *   [EN] Version of the appearance template.
		 * </summary>
		 **/
		public string Version { get; set; } = "1.0.0";

		/**
		 * <summary>
		 *   [FR] Dictionnaire des couleurs définies dans le template d'apparence.
		 *   [EN] Dictionary of colors defined in the appearance template.
		 * </summary>
		 **/
		public Dictionary<string, Couleur> Couleurs { get; } = new(StringComparer.OrdinalIgnoreCase);

		/**
		 * <summary>
		 *   [FR] Dictionnaire des images définies dans le template d'apparence.
		 *   [EN] Dictionary of images defined in the appearance template.
		 * </summary>
		 **/
		public Dictionary<string, string> Images { get; } = new(StringComparer.OrdinalIgnoreCase);

		/**
		 * <summary>
		 *   [FR] Définit une couleur dans le template d'apparence.
		 *   [EN] Defines a color in the appearance template.
		 * </summary>
		 **/
		public void DefinirCouleur(string Nom, Couleur Couleur) {

			if(string.IsNullOrWhiteSpace(Nom)) {

				throw new GsArgumentException("Le nom de la couleur ne peut pas être vide.", nameof(Nom));
			}

			Couleurs[Nom.Trim()] = Couleur;
		}

		/**
		 * <summary>
		 *   [FR] Essaye d'obtenir une couleur du template d'apparence.
		 *   [EN] Tries to get a color from the appearance template.
		 * </summary>
		 **/
		public bool EssayerObtenirCouleur(string Nom, out Couleur Couleur) {

			Couleur = default;

			if(string.IsNullOrWhiteSpace(Nom)) {

				return false;
			}

			return Couleurs.TryGetValue(Nom.Trim(), out Couleur);
		}

		/**
		 * <summary>
		 *   [FR] Obtient une couleur du template d'apparence.
		 *   [EN] Gets a color from the appearance template.
		 * </summary>
		 **/
		public Couleur ObtenirCouleur(string Nom) {

			if(EssayerObtenirCouleur(Nom, out Couleur Couleur)) {

				return Couleur;
			}

			throw new GsCleIntrouvableException($"Couleur de template introuvable : {Nom}");
		}

		/**
		 * <summary>
		 *   [FR] Obtient une couleur du template d'apparence ou retourne une valeur par défaut si la couleur n'existe pas.
		 *   [EN] Gets a color from the appearance template or returns a default value if the color does not exist.
		 * </summary>
		 **/
		public Couleur ObtenirCouleurOuDefaut(string Nom, Couleur Defaut) => EssayerObtenirCouleur(Nom, out Couleur Couleur) ? Couleur : Defaut;

		/**
		 * <summary>
		 *   [FR] Crée une palette à partir du template d'apparence.
		 *   [EN] Creates a palette from the appearance template.
		 * </summary>
		 **/
		public Palette CreerPalette() {

			Palette Palette = new();

			foreach(KeyValuePair<string, Couleur> Entree in Couleurs) {

				Palette.Definir(Entree.Key, Entree.Value);
			}

			return Palette;
		}

		/**
		 * <summary>
		 *   [FR] Définit une image dans le template d'apparence.
		 *   [EN] Defines an image in the appearance template.
		 * </summary>
		 **/
		public void DefinirImage(string Nom, string Chemin) {

			if(string.IsNullOrWhiteSpace(Nom)) {

				throw new GsArgumentException("Le nom de l'image ne peut pas être vide.", nameof(Nom));
			}

			if(string.IsNullOrWhiteSpace(Chemin)) {

				throw new GsArgumentException("Le chemin de l'image ne peut pas être vide.", nameof(Chemin));
			}

			Images[Nom.Trim()] = Chemin.Trim();
		}

		/**
		 * <summary>
		 *   [FR] Essaye d'obtenir le chemin d'une image du template d'apparence.
		 *   [EN] Tries to get the path of an image from the appearance template.
		 * </summary>
		 **/
		public bool EssayerObtenirImage(string Nom, out string Chemin) {

			Chemin = string.Empty;

			if(string.IsNullOrWhiteSpace(Nom)) {

				return false;
			}

			bool Trouve = Images.TryGetValue(Nom.Trim(), out string? Valeur);
			Chemin = Valeur ?? string.Empty;
			return Trouve;
		}
	}
}
