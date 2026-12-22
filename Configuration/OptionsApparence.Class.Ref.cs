#nullable enable
using System.ComponentModel;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Enumeration;
using GalacticShrine.Structure;

namespace GalacticShrine.Configuration {

	/**
	 * <summary>
	 *   [FR] Options générales du moteur d'apparence, indépendantes de toute interface graphique.
	 *   [EN] General appearance engine options, independent from any graphical user interface.
	 * </summary>
	 **/
	public sealed class OptionsApparence {

		/**
		 * <summary>
		 *   [FR] Nom logique du thème à charger par un adaptateur.
		 *   [EN] Logical theme name to load through an adapter.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Thème")]
		[DisplayName("Nom du thème")]
		[Description("[FR] Nom logique du thème à charger par un adaptateur. [EN] Logical theme name to load through an adapter.")]
		[DefaultValue("Sombre")]
		public string NomDuTheme { get; set; } = "Sombre";

		/**
		 * <summary>
		 *   [FR] Nom logique du template à charger par un adaptateur.
		 *   [EN] Logical template name to load through an adapter.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Fenêtre")]
		[DisplayName("Afficher la barre de titre")]
		[Description("[FR] Affiche ou non la barre de titre. [EN] Shows or hides the title bar.")]
		[DefaultValue(true)]
		public bool AfficherBarreTitre { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Utilise des coins arrondis pour les fenêtres.
		 *   [EN] Uses rounded corners for windows.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Fenêtre")]
		[DisplayName("Coins arrondis")]
		[Description("[FR] Utilise des coins arrondis pour les fenêtres. [EN] Uses rounded corners for windows.")]
		[DefaultValue(true)]
		public bool CoinsArrondis { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Seuil alpha pour l'affichage des coins arrondis.
		 *   [EN] Alpha threshold for displaying rounded corners.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Fenêtre")]
		[DisplayName("Seuil alpha des coins arrondis")]
		[Description("[FR] Seuil alpha pour l'affichage des coins arrondis. [EN] Alpha threshold for displaying rounded corners.")]
		[DefaultValue(96)]
		public int SeuilAlphaCoinsArrondis { get; set; } = 96;

		/**
		 * <summary>
		 *   [FR] Utilise le grip sombre pour les fenêtres.
		 *   [EN] Uses the dark grip for windows.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Fenêtre")]
		[DisplayName("Utiliser le grip sombre")]
		[Description("[FR] Utilise le grip sombre pour les fenêtres. [EN] Uses the dark grip for windows.")]
		[DefaultValue(false)]
		public bool UtiliserGripSombre { get; set; }

		/**
		 * <summary>
		 *   [FR] Marge gauche du grip de redimensionnement.
		 *   [EN] Left margin of the resize grip.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Fenêtre")]
		[DisplayName("Marge droite du grip de redimensionnement")]
		[Description("[FR] Marge droite du grip de redimensionnement. [EN] Right margin of the resize grip.")]
		[DefaultValue(6)]
		public int MargeDroiteGripRedimensionnement { get; set; } = 6;

		/**
		 * <summary>
		 *   [FR] Marge droite du grip de redimensionnement.
		 *   [EN] Right margin of the resize grip.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Fenêtre")]
		[DisplayName("Marge bas du grip de redimensionnement")]
		[Description("[FR] Marge bas du grip de redimensionnement. [EN] Bottom margin of the resize grip.")]
		[DefaultValue(6)]
		public int MargeBasGripRedimensionnement { get; set; } = 6;

		/**
		 * <summary>
		 *   [FR] Type de barre de titre.
		 *   [EN] Type of title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Type de barre de titre")]
		[Description("[FR] Type de barre de titre. [EN] Type of title bar.")]
		[DefaultValue(1)]
		public int TypeBarreTitre { get; set; } = 1;

		/**
		 * <summary>
		 *   [FR] Affiche ou non le titre dans la barre de titre.
		 *   [EN] Shows or hides the title in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Afficher le titre")]
		[Description("[FR] Affiche ou non le titre. [EN] Shows or hides the title.")]
		[DefaultValue(true)]
		public bool AfficherTitreBarreTitre { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Affiche ou non l'icône dans la barre de titre.
		 *   [EN] Shows or hides the icon in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Afficher l'icône")]
		[Description("[FR] Affiche ou non l'icône. [EN] Shows or hides the icon.")]
		[DefaultValue(true)]
		public bool AfficherIconeBarreTitre { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Position de l'icône dans la barre de titre.
		 *   [EN] Position of the icon in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Position de l'icône")]
		[Description("[FR] Position de l'icône dans la barre de titre. [EN] Position of the icon in the title bar.")]
		[DefaultValue(Cote.Gauche)]
		public Cote PositionIconeBarreTitre { get; set; } = Cote.Gauche;

		/**
		 * <summary>
		 *   [FR] Alignement du titre dans la barre de titre.
		 *   [EN] Alignment of the title in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Alignement du titre")]
		[Description("[FR] Alignement du titre dans la barre de titre. [EN] Alignment of the title in the title bar.")]
		[DefaultValue(Alignement.Centre)]
		public Alignement AlignementTitreBarreTitre { get; set; } = Alignement.Centre;

		/**
		 * <summary>
		 *   [FR] Marge gauche de l'icône dans la barre de titre.
		 *   [EN] Left margin of the icon in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Marge gauche de l'icône")]
		[Description("[FR] Marge gauche de l'icône dans la barre de titre. [EN] Left margin of the icon in the title bar.")]
		[DefaultValue(9)]
		public int MargeGaucheIconeTitre { get; set; } = 9;

		/**
		 * <summary>
		 *   [FR] Marge droite de l'icône dans la barre de titre.
		 *   [EN] Right margin of the icon in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Marge droite de l'icône")]
		[Description("[FR] Marge droite de l'icône dans la barre de titre. [EN] Right margin of the icon in the title bar.")]
		[DefaultValue(9)]
		public int MargeDroiteIconeTitre { get; set; } = 9;

		/**
		 * <summary>
		 *   [FR] Marge gauche du titre dans la barre de titre.
		 *   [EN] Left margin of the title in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Marge gauche du titre")]
		[Description("[FR] Marge gauche du titre dans la barre de titre. [EN] Left margin of the title in the title bar.")]
		[DefaultValue(8)]
		public int MargeGaucheTitreBarreTitre { get; set; } = 8;

		/**
		 * <summary>
		 *   [FR] Marge droite du titre dans la barre de titre.
		 *   [EN] Right margin of the title in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Marge droite du titre")]
		[Description("[FR] Marge droite du titre dans la barre de titre. [EN] Right margin of the title in the title bar.")]
		[DefaultValue(8)]
		public int MargeDroiteTitreBarreTitre { get; set; } = 8;

		/**
		 * <summary>
		 *   [FR] Taille de l'icône dans la barre de titre.
		 *   [EN] Size of the icon in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Taille de l'icône")]
		[Description("[FR] Taille de l'icône dans la barre de titre. [EN] Size of the icon in the title bar.")]
		[DefaultValue(16)]
		public int TailleIconeTitre { get; set; } = 16;

		/**
		 * <summary>
		 *   [FR] Décalage vertical du titre dans la barre de titre.
		 *   [EN] Vertical offset of the title in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Décalage vertical du titre")]
		[Description("[FR] Décalage vertical du titre dans la barre de titre. [EN] Vertical offset of the title in the title bar.")]
		[DefaultValue(0)]
		public int DecalageVerticalTitre { get; set; }

		/**
		 * <summary>
		 *   [FR] Affiche ou non l'ombre du titre dans la barre de titre.
		 *   [EN] Shows or hides the title shadow in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Afficher l'ombre du titre")]
		[Description("[FR] Affiche ou non l'ombre du titre. [EN] Shows or hides the title shadow.")]
		[DefaultValue(true)]
		public bool AfficherOmbreTitreBarreTitre { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Couleur du titre dans la barre de titre.
		 *   [EN] Color of the title in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Couleur du titre")]
		[Description("[FR] Couleur du titre dans la barre de titre. [EN] Color of the title in the title bar.")]
		public Couleur CouleurTitreBarreTitre { get; set; } = new(255, 255, 255);

		/**
		 * <summary>
		 *   [FR] Couleur de l'ombre du titre dans la barre de titre.
		 *   [EN] Color of the title shadow in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Barre de titre")]
		[DisplayName("Couleur de l'ombre du titre")]
		[Description("[FR] Couleur de l'ombre du titre dans la barre de titre. [EN] Color of the title shadow in the title bar.")]
		public Couleur CouleurOmbreTitreBarreTitre { get; set; } = new(0, 0, 0, 160);

		/**
		 * <summary>
		 *   [FR] Position des boutons dans la barre de titre.
		 *   [EN] Position of the buttons in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Position des boutons")]
		[Description("[FR] Position des boutons dans la barre de titre. [EN] Position of the buttons in the title bar.")]
		[DefaultValue(Cote.Droite)]
		public Cote PositionBoutonsBarreTitre { get; set; } = Cote.Droite;

		/**
		 * <summary>
		 *   [FR] Marge droite des boutons dans la barre de titre.
		 *   [EN] Right margin of the buttons in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Marge droite des boutons")]
		[Description("[FR] Marge droite des boutons dans la barre de titre. [EN] Right margin of the buttons in the title bar.")]
		[DefaultValue(9)]
		public int MargeDroiteBoutons { get; set; } = 9;

		/**
		 * <summary>
		 *   [FR] Marge gauche des boutons dans la barre de titre.
		 *   [EN] Left margin of the buttons in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Marge gauche des boutons")]
		[Description("[FR] Marge gauche des boutons dans la barre de titre. [EN] Left margin of the buttons in the title bar.")]
		[DefaultValue(9)]
		public int MargeGaucheBoutons { get; set; } = 9;

		/**
		 * <summary>
		 *   [FR] Marge haute des boutons dans la barre de titre.
		 *   [EN] Top margin of the buttons in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Marge haute des boutons")]
		[Description("[FR] Marge haute des boutons dans la barre de titre. [EN] Top margin of the buttons in the title bar.")]
		[DefaultValue(3)]
		public int MargeHautBoutons { get; set; } = 3;

		/**
		 * <summary>
		 *   [FR] Marge basse des boutons dans la barre de titre.
		 *   [EN] Bottom margin of the buttons in the title bar.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Espacement des boutons")]
		[Description("[FR] Espacement des boutons dans la barre de titre. [EN] Spacing of the buttons in the title bar.")]
		[DefaultValue(0)]
		public int EspacementBoutons { get; set; } = 0;

		/**
		 * <summary>
		 *   [FR] Affiche ou non le bouton Fermer.
		 *   [EN] Shows or hides the Close button.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Afficher le bouton Fermer")]
		[Description("[FR] Affiche ou non le bouton Fermer. [EN] Shows or hides the Close button.")]
		[DefaultValue(true)]
		public bool AfficherBoutonFermer { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Affiche ou non le bouton Réduire.
		 *   [EN] Shows or hides the Minimize button.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Afficher le bouton Réduire")]
		[Description("[FR] Affiche ou non le bouton Réduire. [EN] Shows or hides the Minimize button.")]
		[DefaultValue(true)]
		public bool AfficherBoutonReduire { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Affiche ou non le bouton Agrandir/Restaurer.
		 *   [EN] Shows or hides the Maximize/Restore button.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Afficher le bouton Agrandir/Restaurer")]
		[Description("[FR] Affiche ou non le bouton Agrandir/Restaurer. [EN] Shows or hides the Maximize/Restore button.")]
		[DefaultValue(true)]
		public bool AfficherBoutonAgrandirRestaurer { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Active ou non le bouton Fermer.
		 *   [EN] Enables or disables the Close button.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Activer le bouton Fermer")]
		[Description("[FR] Active ou non le bouton Fermer. [EN] Enables or disables the Close button.")]
		[DefaultValue(true)]
		public bool ActiverBoutonFermer { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Active ou non le bouton Réduire.
		 *   [EN] Enables or disables the Minimize button.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Activer le bouton Réduire")]
		[Description("[FR] Active ou non le bouton Réduire. [EN] Enables or disables the Minimize button.")]
		[DefaultValue(true)]
		public bool ActiverBoutonReduire { get; set; } = true;

		/**
		 * <summary>
		 *   [FR] Active ou non le bouton Agrandir/Restaurer.
		 *   [EN] Enables or disables the Maximize/Restore button.
		 * </summary>
		 **/
		[Category("Galactic-Shrine - Boutons")]
		[DisplayName("Activer le bouton Agrandir/Restaurer")]
		[Description("[FR] Active ou non le bouton Agrandir/Restaurer. [EN] Enables or disables the Maximize/Restore button.")]
		[DefaultValue(true)]
		public bool ActiverBoutonAgrandirRestaurer { get; set; } = true;
	}
}
