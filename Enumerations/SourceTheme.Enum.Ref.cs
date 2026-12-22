#nullable enable

namespace GalacticShrine.Enumerations.Apparence {

	/**
	 * <summary>
	 *   [FR] Source depuis laquelle un thème a été chargé.
	 *   [EN] Source from which a theme has been loaded.
	 * </summary>
	 **/
	public enum SourceTheme {

		/**
		 * <summary>
		 *   [FR] Le thème a été chargé depuis le fichier de GSP.
		 *   [EN] The theme has been loaded from the GSP file.
		 * </summary>
		 **/
		GsP = 0,

		/**
		 * <summary>
		 *   [FR] Le thème a été chargé depuis un dossier.
		 *   [EN] The theme has been loaded from a folder.
		 * </summary>
		 **/
		Dossier = 1,

		/**
		 * <summary>
		 *   [FR] Le thème a été chargé depuis un fichier de secours.
		 *   [EN] The theme has been loaded from a backup file.
		 * </summary>
		 **/
		Secours = 2
	}
}
