#nullable enable
using System;
using GalacticShrine.Configuration;
using GalacticShrine.Exceptions;

namespace GalacticShrine.Apparence.Templates {

	/**
	 * <summary>
	 *   [FR] Service de création et de résolution des templates d'apparence purs.
	 *   [EN] Service used to create and resolve pure appearance templates.
	 * </summary>
	 **/
	public sealed class MoteurTemplateApparence {

		/**
		 * <summary>
		 *   [FR] Template d'apparence actuel.
		 *   [EN] Current appearance template.
		 * </summary>
		 **/
		public TemplateApparence TemplateActuel { get; private set; }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance de MoteurTemplateApparence avec un template par défaut.
		 *   [EN] Creates a new instance of MoteurTemplateApparence with a default template.
		 * </summary>
		 **/
		public MoteurTemplateApparence() : this(new TemplateApparence()) { }

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle instance de MoteurTemplateApparence avec le template spécifié.
		 *   [EN] Creates a new instance of MoteurTemplateApparence with the specified template.
		 * </summary>
		 **/
		public MoteurTemplateApparence(TemplateApparence Template) => TemplateActuel = Template ?? throw new GsArgumentNulException(nameof(Template));

		/**
		 * <summary>
		 *   [FR] Charge un nouveau template d'apparence.
		 *   [EN] Loads a new appearance template.
		 * </summary>
		 **/
		public void Charger(TemplateApparence Template) => TemplateActuel = Template ?? throw new GsArgumentNulException(nameof(Template));

		/**
		 * <summary>
		 *   [FR] Crée un template d'apparence à partir des options d'apparence.
		 *   [EN] Creates an appearance template from the appearance options.
		 * </summary>
		 **/
		public static TemplateApparence CreerDepuisOptions(OptionsApparence Options) {

			if(Options is null) {

				throw new GsArgumentNulException(nameof(Options));
			}

			TemplateApparence Template = new() {

				Nom = Options.NomDuTheme
			};

			Template.DefinirCouleur("BarreTitre.Titre", Options.CouleurTitreBarreTitre);
			Template.DefinirCouleur("BarreTitre.OmbreTitre", Options.CouleurOmbreTitreBarreTitre);

			return Template;
		}
	}
}
