#nullable enable
using System;
using GalacticShrine.Apparence.Templates;
using GalacticShrine.Exceptions;

namespace GalacticShrine.Configuration {

	/**
	 * <summary>
	 *   [FR] Classe centrale du système Apparence, sans dépendance UI ni format de fichier.
	 *   [EN] Central Apparence system class, without UI or file-format dependency.
	 * </summary>
	 **/
	public sealed class MoteurApparence : IDisposable {

		/**
		 * <summary>
		 *   [FR] Indique si l'objet a été disposé.
		 *   [EN] Indicates whether the object has been disposed.
		 * </summary>
		 **/
		private bool _EstDispose;

		/**
		 * <summary>
		 *   [FR] Options de configuration de l'apparence.
		 *   [EN] Appearance configuration options.
		 * </summary>
		 **/
		public OptionsApparence Options { get; private set; }

		/**
		 * <summary>
		 *   [FR] Template d'apparence actuel.
		 *   [EN] Current appearance template.
		 * </summary>
		 **/
		public TemplateApparence TemplateActuel { get; private set; }

		/**
		 * <summary>
		 *   [FR] Événement déclenché lorsque l'apparence est modifiée.
		 *   [EN] Event triggered when the appearance is modified.
		 * </summary>
		 **/
		public event EventHandler? ApparenceModifiee;

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance de MoteurApparence avec les options par défaut.
		 *   [EN] Creates a new instance of MoteurApparence with default options.
		 * </summary>
		 **/
		public MoteurApparence() : this(new OptionsApparence()) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance de MoteurApparence avec les options spécifiées.
		 *   [EN] Creates a new instance of MoteurApparence with the specified options.
		 * </summary>
		 **/
		public MoteurApparence(OptionsApparence Options) {

			this.Options = Options ?? throw new GsArgumentNulException(nameof(Options));
			TemplateActuel = MoteurTemplateApparence.CreerDepuisOptions(this.Options);
		}

		/**
		 * <summary>
		 *   [FR] Configure le moteur d'apparence avec les options spécifiées.
		 *   [EN] Configures the appearance engine with the specified options.
		 * </summary>
		 **/
		public void Configurer(OptionsApparence Options) {

			this.Options = Options ?? throw new GsArgumentNulException(nameof(Options));
			TemplateActuel = MoteurTemplateApparence.CreerDepuisOptions(this.Options);
			NotifierApparenceModifiee();
		}

		/**
		 * <summary>
		 *   [FR] Charge un template d'apparence spécifique.
		 *   [EN] Loads a specific appearance template.
		 * </summary>
		 **/
		public void ChargerTemplate(TemplateApparence Template) {

			TemplateActuel = Template ?? throw new GsArgumentNulException(nameof(Template));
			NotifierApparenceModifiee();
		}

		/**
		 * <summary>
		 *   [FR] Change le thème actuel.
		 *   [EN] Changes the current theme.
		 * </summary>
		 **/
		public void ChangerTheme(string NomDuTheme) {

			Options.NomDuTheme = string.IsNullOrWhiteSpace(NomDuTheme) ? "Sombre" : NomDuTheme.Trim();
			TemplateActuel.Nom = Options.NomDuTheme;
			NotifierApparenceModifiee();
		}

		/**
		 * <summary>
		 *   [FR] Actualise l'apparence en notifiant les abonnés.
		 *   [EN] Refreshes the appearance by notifying subscribers.
		 * </summary>
		 **/
		public void Actualiser() => NotifierApparenceModifiee();

		/**
		 * <summary>
		 *   [FR] Notifie les abonnés que l'apparence a été modifiée.
		 *   [EN] Notifies subscribers that the appearance has been modified.
		 * </summary>
		 **/
		private void NotifierApparenceModifiee() => ApparenceModifiee?.Invoke(this, EventArgs.Empty);

		/**
		 * <summary>
		 *   [FR] Libère les ressources utilisées par le moteur d'apparence.
		 *   [EN] Releases the resources used by the appearance engine.
		 * </summary>
		 **/
		public void Dispose() {

			if(_EstDispose) {

				return;
			}

			_EstDispose = true;
		}
	}
}
