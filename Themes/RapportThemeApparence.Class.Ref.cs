#nullable enable
using System;
using System.Collections.Generic;
using GalacticShrine.Enumerations.Apparence;

namespace GalacticShrine.Apparence.Themes {

	/**
	 * <summary>
	 *   [FR] Rapport d'analyse d'un thème d'apparence.
	 *   [EN] Analysis report for an appearance theme.
	 * </summary>
	 **/
	public sealed class RapportThemeApparence {

		/**
		 * <summary>
		 *   [FR] Nom du thème d'apparence analysé.
		 *   [EN] Name of the analyzed appearance theme.
		 * </summary>
		 **/
		public string NomDuTheme { get; }

		/**
		 * <summary>
		 *   [FR] Source du thème d'apparence analysé.
		 *   [EN] Source of the analyzed appearance theme.
		 * </summary>
		 **/
		public SourceTheme Source { get; }

		/**
		 * <summary>
		 *   [FR] Indique si le thème d'apparence est valide (aucune erreur).
		 *   [EN] Indicates whether the appearance theme is valid (no errors).
		 * </summary>
		 **/
		public bool EstValide => Erreurs.Count == 0;

		/**
		 * <summary>
		 *   [FR] Liste des erreurs rencontrées lors de l'analyse du thème.
		 *   [EN] List of errors encountered during the theme analysis.
		 * </summary>
		 **/
		public List<string> Erreurs { get; }

		/**
		 * <summary>
		 *   [FR] Liste des avertissements rencontrés lors de l'analyse du thème.
		 *   [EN] List of warnings encountered during the theme analysis.
		 * </summary>
		 **/
		public List<string> Avertissements { get; }

		/**
		 * <summary>
		 *   [FR] Dictionnaire des métriques du thème d'apparence.
		 *   [EN] Dictionary of metrics for the appearance theme.
		 * </summary>
		 **/
		public Dictionary<string, string> Metriques { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau rapport d'analyse pour un thème d'apparence.
		 *   [EN] Creates a new analysis report for an appearance theme.
		 * </summary>
		 **/
		public RapportThemeApparence(string NomDuTheme, SourceTheme Source) {

			this.NomDuTheme = NomDuTheme;
			this.Source = Source;
			Erreurs = [];
			Avertissements = [];
			Metriques = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		}

		/**
		 * <summary>
		 *   [FR] Ajoute une erreur au rapport d'analyse.
		 *   [EN] Adds an error to the analysis report.
		 * </summary>
		 **/
		public void AjouterErreur(string Message) => Erreurs.Add(Message);

		/**
		 * <summary>
		 *   [FR] Ajoute un avertissement au rapport d'analyse.
		 *   [EN] Adds a warning to the analysis report.
		 * </summary>
		 **/
		public void AjouterAvertissement(string Message) => Avertissements.Add(Message);

		/**
		 * <summary>
		 *   [FR] Ajoute une métrique au rapport d'analyse.
		 *   [EN] Adds a metric to the analysis report.
		 * </summary>
		 **/
		public void AjouterMetrique(string Nom, string Valeur) => Metriques[Nom] = Valeur;
	}
}
