#nullable enable
using System;

using GalacticShrine.Enumerations.Graphisme;
using GalacticShrine.Geometrie;
using GalacticShrine.Structure;
using GalacticShrine.Exceptions;
using GalacticShrine.Images;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Toile de dessin interne, sans WPF, sans WinForms et sans dépendance externe.
	 *   [EN] Internal drawing canvas, without WPF, WinForms or external dependency.
	 * </summary>
	 **/
	public sealed class Toile {

		/**
		 * <summary>
		 *   [FR] Surface de rendu interne du moteur Apparence.
		 *   [EN] Internal rendering surface of the Apparence engine.
		 * </summary>
		 **/
		private readonly Surface _Surface;

		/**
		 * <summary>
		 *   [FR] Surface de rendu interne du moteur Apparence.
		 *   [EN] Internal rendering surface of the Apparence engine.
		 * </summary>
		 **/
		public Surface Surface => _Surface;

		/**
		 * <summary>
		 *   [FR] Image interne de la surface.
		 *   [EN] Internal image of the surface.
		 * </summary>
		 **/
		public Image Image => _Surface.Image;

		/**
		 * <summary>
		 *   [FR] Mode de fusion utilisé pour le dessin.
		 *   [EN] Blending mode used for drawing.
		 * </summary>
		 **/
		public ModeFusion ModeFusion { get; set; } = ModeFusion.SourceSurDestination;

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle toile avec la surface spécifiée.
		 *   [EN] Creates a new canvas with the specified surface.
		 * </summary>
		 **/
		public Toile(Surface Surface) => _Surface = Surface ?? throw new GsArgumentNulException(nameof(Surface));

		/**
		 * <summary>
		 *   [FR] Crée une nouvelle toile avec la largeur et la hauteur spécifiées.
		 *   [EN] Creates a new canvas with the specified width and height.
		 * </summary>
		 **/
		public void Effacer(Couleur Couleur) => Image.Remplir(Couleur);

		/**
		 * <summary>
		 *   [FR] Dessine un pixel à la position spécifiée avec la couleur spécifiée.
		 *   [EN] Draws a pixel at the specified position with the specified color.
		 * </summary>
		 **/
		public void DessinerPixel(int X, int Y, Couleur Couleur) {

			if(X < 0 || Y < 0 || X >= Image.Largeur || Y >= Image.Hauteur) {

				return;
			}

			DefinirPixel(X, Y, Couleur);
		}

		/**
		 * <summary>
		 *   [FR] Dessine un rectangle rempli avec la couleur spécifiée.
		 *   [EN] Draws a filled rectangle with the specified color.
		 * </summary>
		 **/
		public void DessinerRectangle(Rectangle Rectangle, Couleur Couleur) {

			if(Rectangle.EstVide) {

				return;
			}

			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					DefinirPixel(X, Y, Couleur);
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Dessine un rectangle rempli avec le dégradé spécifié.
		 *   [EN] Draws a filled rectangle with the specified gradient.
		 * </summary>
		 **/
		public void DessinerRectangle(Rectangle Rectangle, Degrade Degrade) {

			if(Degrade is null) {

				throw new GsArgumentNulException(nameof(Degrade));
			}

			if(Rectangle.EstVide) {

				return;
			}

			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					DefinirPixel(X, Y, Degrade.ObtenirCouleur(X, Y, Rectangle));
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Dessine la bordure d'un rectangle avec le stylo spécifié.
		 *   [EN] Draws the border of a rectangle with the specified pen.
		 * </summary>
		 **/
		public void DessinerBordure(Rectangle Rectangle, Stylo Stylo) {

			if(Rectangle.EstVide) {

				return;
			}

			int Epaisseur = Math.Min(Stylo.Epaisseur, Math.Min(Rectangle.Largeur, Rectangle.Hauteur));

			DessinerRectangle(new Rectangle(Rectangle.X, Rectangle.Y, Rectangle.Largeur, Epaisseur), Stylo.Couleur);
			DessinerRectangle(new Rectangle(Rectangle.X, Rectangle.Bas - Epaisseur, Rectangle.Largeur, Epaisseur), Stylo.Couleur);
			DessinerRectangle(new Rectangle(Rectangle.X, Rectangle.Y, Epaisseur, Rectangle.Hauteur), Stylo.Couleur);
			DessinerRectangle(new Rectangle(Rectangle.Droite - Epaisseur, Rectangle.Y, Epaisseur, Rectangle.Hauteur), Stylo.Couleur);
		}

		/**
		 * <summary>
		 *   [FR] Dessine une bordure avancée avec épaisseur par côté, coins arrondis et couleur ou dégradé.
		 *   [EN] Draws an advanced border with per-side thickness, rounded corners and color or gradient.
		 * </summary>
		 **/
		public void DessinerBordure(Rectangle Rectangle, Bordure Bordure) {

			if(Bordure is null) {

				throw new GsArgumentNulException(nameof(Bordure));
			}

			if(Rectangle.EstVide) {

				return;
			}

			Epaisseur Epaisseur = Bordure.Epaisseur;

			if(Epaisseur.Gauche <= 0 && Epaisseur.Haut <= 0 && Epaisseur.Droite <= 0 && Epaisseur.Bas <= 0) {

				return;
			}

			Rectangle Interieur = new Rectangle(
				Rectangle.X + Epaisseur.Gauche,
				Rectangle.Y + Epaisseur.Haut,
				Math.Max(0, Rectangle.Largeur - Epaisseur.Gauche - Epaisseur.Droite),
				Math.Max(0, Rectangle.Hauteur - Epaisseur.Haut - Epaisseur.Bas)
			);

			Rayon RayonInterieur = CreerRayonInterieur(Bordure.Rayon, Epaisseur);
			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			int RayonExterieurHautGauche = LimiterRayon(Bordure.Rayon.HautGauche, Rectangle);
			int RayonExterieurHautDroite = LimiterRayon(Bordure.Rayon.HautDroite, Rectangle);
			int RayonExterieurBasDroite = LimiterRayon(Bordure.Rayon.BasDroite, Rectangle);
			int RayonExterieurBasGauche = LimiterRayon(Bordure.Rayon.BasGauche, Rectangle);

			int RayonInterieurHautGauche = LimiterRayon(RayonInterieur.HautGauche, Interieur);
			int RayonInterieurHautDroite = LimiterRayon(RayonInterieur.HautDroite, Interieur);
			int RayonInterieurBasDroite = LimiterRayon(RayonInterieur.BasDroite, Interieur);
			int RayonInterieurBasGauche = LimiterRayon(RayonInterieur.BasGauche, Interieur);

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					bool DansExterieur = EstDansRectangleArrondi(X, Y, Rectangle, RayonExterieurHautGauche, RayonExterieurHautDroite, RayonExterieurBasDroite, RayonExterieurBasGauche);

					if(!DansExterieur) {

						continue;
					}

					bool DansInterieur = !Interieur.EstVide && Interieur.Contient(X, Y) && EstDansRectangleArrondi(X, Y, Interieur, RayonInterieurHautGauche, RayonInterieurHautDroite, RayonInterieurBasDroite, RayonInterieurBasGauche);

					if(!DansInterieur) {

						DefinirPixel(X, Y, Bordure.ObtenirCouleur(X, Y, Rectangle));
					}
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Dessine une image à la position spécifiée.
		 *   [EN] Draws an image at the specified position.
		 * </summary>
		 **/
		public void DessinerImage(Image Source, int DestinationX, int DestinationY) {

			if(Source is null) {

				throw new GsArgumentNulException(nameof(Source));
			}

			DessinerImage(Source, new Rectangle(0, 0, Source.Largeur, Source.Hauteur), new Point(DestinationX, DestinationY));
		}

		/**
		 * <summary>
		 *   [FR] Dessine une image à la position spécifiée avec la zone source spécifiée.
		 *   [EN] Draws an image at the specified position with the specified source area.
		 * </summary>
		 **/
		public void DessinerImage(Image Source, Rectangle SourceRectangle, Point Destination) {

			if(Source is null) {

				throw new GsArgumentNulException(nameof(Source));
			}

			Rectangle ZoneSource = SourceRectangle.Intersecter(new Rectangle(0, 0, Source.Largeur, Source.Hauteur));

			for(int Y = 0; Y < ZoneSource.Hauteur; Y++) {

				int DestinationY = Destination.Y + Y;

				if(DestinationY < 0 || DestinationY >= Image.Hauteur) {

					continue;
				}

				for(int X = 0; X < ZoneSource.Largeur; X++) {

					int DestinationX = Destination.X + X;

					if(DestinationX < 0 || DestinationX >= Image.Largeur) {

						continue;
					}

					Couleur Couleur = Source.LirePixel(ZoneSource.X + X, ZoneSource.Y + Y);
					DefinirPixel(DestinationX, DestinationY, Couleur);
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Dessine un rectangle arrondi avec la couleur spécifiée.
		 *   [EN] Draws a rounded rectangle with the specified color.
		 * </summary>
		 **/
		public void DessinerRectangleArrondi(Rectangle Rectangle, Rayon Rayon, Couleur Couleur) {

			if(Rectangle.EstVide) {

				return;
			}

			int RayonHautGauche = LimiterRayon(Rayon.HautGauche, Rectangle);
			int RayonHautDroite = LimiterRayon(Rayon.HautDroite, Rectangle);
			int RayonBasDroite = LimiterRayon(Rayon.BasDroite, Rectangle);
			int RayonBasGauche = LimiterRayon(Rayon.BasGauche, Rectangle);

			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					if(EstDansRectangleArrondi(X, Y, Rectangle, RayonHautGauche, RayonHautDroite, RayonBasDroite, RayonBasGauche)) {

						DefinirPixel(X, Y, Couleur);
					}
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Dessine un rectangle arrondi avec le dégradé spécifié.
		 *   [EN] Draws a rounded rectangle with the specified gradient.
		 * </summary>
		 **/
		public void DessinerRectangleArrondi(Rectangle Rectangle, Rayon Rayon, Degrade Degrade) {

			if(Degrade is null) {

				throw new GsArgumentNulException(nameof(Degrade));
			}

			if(Rectangle.EstVide) {

				return;
			}

			int RayonHautGauche = LimiterRayon(Rayon.HautGauche, Rectangle);
			int RayonHautDroite = LimiterRayon(Rayon.HautDroite, Rectangle);
			int RayonBasDroite = LimiterRayon(Rayon.BasDroite, Rectangle);
			int RayonBasGauche = LimiterRayon(Rayon.BasGauche, Rectangle);

			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					if(EstDansRectangleArrondi(X, Y, Rectangle, RayonHautGauche, RayonHautDroite, RayonBasDroite, RayonBasGauche)) {

						DefinirPixel(X, Y, Degrade.ObtenirCouleur(X, Y, Rectangle));
					}
				}
			}
		}


		/**
		 * <summary>
		 *   [FR] Dessine une ligne avec l'algorithme de Bresenham.
		 *   [EN] Draws a line using Bresenham's algorithm.
		 * </summary>
		 **/
		public void DessinerLigne(Point Debut, Point Fin, Stylo Stylo) {

			int X0 = Debut.X;
			int Y0 = Debut.Y;
			int X1 = Fin.X;
			int Y1 = Fin.Y;

			int DeltaX = Math.Abs(X1 - X0);
			int DeltaY = -Math.Abs(Y1 - Y0);
			int PasX = X0 < X1 ? 1 : -1;
			int PasY = Y0 < Y1 ? 1 : -1;
			int Erreur = DeltaX + DeltaY;
			int RayonEpaisseur = Math.Max(0, Stylo.Epaisseur / 2);

			while(true) {

				DessinerPointEpais(X0, Y0, RayonEpaisseur, Stylo.Couleur);

				if(X0 == X1 && Y0 == Y1) {

					break;
				}

				int ErreurDouble = 2 * Erreur;

				if(ErreurDouble >= DeltaY) {

					Erreur += DeltaY;
					X0 += PasX;
				}

				if(ErreurDouble <= DeltaX) {

					Erreur += DeltaX;
					Y0 += PasY;
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Dessine le contour d'une ellipse.
		 *   [EN] Draws the outline of an ellipse.
		 * </summary>
		 **/
		public void DessinerEllipse(Rectangle Rectangle, Stylo Stylo) {

			if(Rectangle.EstVide) {

				return;
			}

			int CentreX = Rectangle.X + (Rectangle.Largeur - 1) / 2;
			int CentreY = Rectangle.Y + (Rectangle.Hauteur - 1) / 2;
			double RayonX = Math.Max(0.5, Rectangle.Largeur / 2.0);
			double RayonY = Math.Max(0.5, Rectangle.Hauteur / 2.0);
			double DemiEpaisseur = Math.Max(0.5, Stylo.Epaisseur / 2.0);

			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					double NormaliseX = (X - CentreX) / RayonX;
					double NormaliseY = (Y - CentreY) / RayonY;
					double Distance = (NormaliseX * NormaliseX) + (NormaliseY * NormaliseY);
					double EpaisseurNormalisee = DemiEpaisseur / Math.Max(RayonX, RayonY);

					if(Distance >= 1.0 - EpaisseurNormalisee && Distance <= 1.0 + EpaisseurNormalisee) {

						DefinirPixel(X, Y, Stylo.Couleur);
					}
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Remplit une ellipse avec une couleur unie.
		 *   [EN] Fills an ellipse with a solid color.
		 * </summary>
		 **/
		public void RemplirEllipse(Rectangle Rectangle, Couleur Couleur) {

			if(Rectangle.EstVide) {

				return;
			}

			DessinerEllipseInterne(Rectangle, (X, Y) => Couleur);
		}

		/**
		 * <summary>
		 *   [FR] Remplit une ellipse avec un dégradé.
		 *   [EN] Fills an ellipse with a gradient.
		 * </summary>
		 **/
		public void RemplirEllipse(Rectangle Rectangle, Degrade Degrade) {

			if(Degrade is null) {

				throw new GsArgumentNulException(nameof(Degrade));
			}

			if(Rectangle.EstVide) {

				return;
			}

			DessinerEllipseInterne(Rectangle, (X, Y) => Degrade.ObtenirCouleur(X, Y, Rectangle));
		}

		/**
		 * <summary>
		 *   [FR] Dessine une image redimensionnée par échantillonnage au plus proche.
		 *   [EN] Draws a resized image using nearest-neighbor sampling.
		 * </summary>
		 **/
		public void DessinerImageRedimensionnee(Image Source, Rectangle Destination) {

			if(Source is null) {

				throw new GsArgumentNulException(nameof(Source));
			}

			if(Destination.EstVide) {

				return;
			}

			Rectangle Zone = Destination.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				int SourceY = Math.Clamp((int)Math.Floor(((Y - Destination.Y) / (double)Destination.Hauteur) * Source.Hauteur), 0, Source.Hauteur - 1);

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					int SourceX = Math.Clamp((int)Math.Floor(((X - Destination.X) / (double)Destination.Largeur) * Source.Largeur), 0, Source.Largeur - 1);
					DefinirPixel(X, Y, Source.LirePixel(SourceX, SourceY));
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Définit un pixel à la position spécifiée avec la couleur spécifiée, en tenant compte du mode de fusion.
		 *   [EN] Sets a pixel at the specified position with the specified color, taking into account the blending mode.
		 * </summary>
		 **/
		private void DefinirPixel(int X, int Y, Couleur Couleur) {

			if(ModeFusion == ModeFusion.Remplacer) {

				Image.DefinirPixelSansVerification(X, Y, Couleur);
				return;
			}

			Image.FusionnerPixelSansVerification(X, Y, Couleur);
		}


		/**
		 * <summary>
		 *   [FR] Dessine un point épais centré sur la position donnée.
		 *   [EN] Draws a thick point centered on the given position.
		 * </summary>
		 **/
		private void DessinerPointEpais(int X, int Y, int Rayon, Couleur Couleur) {

			for(int OffsetY = -Rayon; OffsetY <= Rayon; OffsetY++) {

				for(int OffsetX = -Rayon; OffsetX <= Rayon; OffsetX++) {

					DessinerPixel(X + OffsetX, Y + OffsetY, Couleur);
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Remplit une ellipse avec une fonction de couleur.
		 *   [EN] Fills an ellipse with a color function.
		 * </summary>
		 **/
		private void DessinerEllipseInterne(Rectangle Rectangle, Func<int, int, Couleur> FournisseurCouleur) {

			int CentreX = Rectangle.X + (Rectangle.Largeur - 1) / 2;
			int CentreY = Rectangle.Y + (Rectangle.Hauteur - 1) / 2;
			double RayonX = Math.Max(0.5, Rectangle.Largeur / 2.0);
			double RayonY = Math.Max(0.5, Rectangle.Hauteur / 2.0);
			Rectangle Zone = Rectangle.Intersecter(new Rectangle(0, 0, Image.Largeur, Image.Hauteur));

			for(int Y = Zone.Haut; Y < Zone.Bas; Y++) {

				for(int X = Zone.Gauche; X < Zone.Droite; X++) {

					double NormaliseX = (X - CentreX) / RayonX;
					double NormaliseY = (Y - CentreY) / RayonY;

					if((NormaliseX * NormaliseX) + (NormaliseY * NormaliseY) <= 1.0) {

						DefinirPixel(X, Y, FournisseurCouleur(X, Y));
					}
				}
			}
		}

		/**
		 * <summary>
		 *   [FR] Limite le rayon à la moitié de la largeur ou de la hauteur du rectangle, selon le plus petit.
		 *   [EN] Limits the radius to half the width or height of the rectangle, whichever is smaller.
		 * </summary>
		 **/
		private static int LimiterRayon(int Rayon, Rectangle Rectangle) => Math.Max(0, Math.Min(Rayon, Math.Min(Rectangle.Largeur, Rectangle.Hauteur) / 2));

		/**
		 * <summary>
		 *   [FR] Calcule le rayon intérieur d'une bordure avancée.
		 *   [EN] Computes the inner radius of an advanced border.
		 * </summary>
		 **/
		private static Rayon CreerRayonInterieur(Rayon Rayon, Epaisseur Epaisseur) {

			return new Rayon(
				Math.Max(0, Rayon.HautGauche - Math.Max(Epaisseur.Gauche, Epaisseur.Haut)),
				Math.Max(0, Rayon.HautDroite - Math.Max(Epaisseur.Droite, Epaisseur.Haut)),
				Math.Max(0, Rayon.BasDroite - Math.Max(Epaisseur.Droite, Epaisseur.Bas)),
				Math.Max(0, Rayon.BasGauche - Math.Max(Epaisseur.Gauche, Epaisseur.Bas))
			);
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si un point est dans un rectangle arrondi.
		 *   [EN] Checks if a point is in a rounded rectangle.
		 * </summary>
		 **/
		private static bool EstDansRectangleArrondi(int X, int Y, Rectangle Rectangle, int RayonHautGauche, int RayonHautDroite, int RayonBasDroite, int RayonBasGauche) {

			if(RayonHautGauche > 0 && X < Rectangle.Gauche + RayonHautGauche && Y < Rectangle.Haut + RayonHautGauche) {

				return EstDansQuartDeCercle(X, Y, Rectangle.Gauche + RayonHautGauche, Rectangle.Haut + RayonHautGauche, RayonHautGauche);
			}

			if(RayonHautDroite > 0 && X >= Rectangle.Droite - RayonHautDroite && Y < Rectangle.Haut + RayonHautDroite) {

				return EstDansQuartDeCercle(X, Y, Rectangle.Droite - RayonHautDroite - 1, Rectangle.Haut + RayonHautDroite, RayonHautDroite);
			}

			if(RayonBasDroite > 0 && X >= Rectangle.Droite - RayonBasDroite && Y >= Rectangle.Bas - RayonBasDroite) {

				return EstDansQuartDeCercle(X, Y, Rectangle.Droite - RayonBasDroite - 1, Rectangle.Bas - RayonBasDroite - 1, RayonBasDroite);
			}

			if(RayonBasGauche > 0 && X < Rectangle.Gauche + RayonBasGauche && Y >= Rectangle.Bas - RayonBasGauche) {

				return EstDansQuartDeCercle(X, Y, Rectangle.Gauche + RayonBasGauche, Rectangle.Bas - RayonBasGauche - 1, RayonBasGauche);
			}

			return true;
		}

		/**
		 * <summary>
		 *   [FR] Vérifie si un point est dans un quart de cercle.
		 *   [EN] Checks if a point is in a quarter circle.
		 * </summary>
		 **/
		private static bool EstDansQuartDeCercle(int X, int Y, int CentreX, int CentreY, int Rayon) {

			int DeltaX = X - CentreX;
			int DeltaY = Y - CentreY;
			return (DeltaX * DeltaX) + (DeltaY * DeltaY) <= Rayon * Rayon;
		}
	}
}
