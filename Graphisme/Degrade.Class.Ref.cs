#nullable enable
using System;
using System.Collections.Generic;
using System.Linq;
using GalacticShrine.Geometrie;
using GalacticShrine.Enumerations.Graphisme;
using GalacticShrine.Exceptions;
using GalacticShrine.Structure;

namespace GalacticShrine.Apparence.Graphisme {

	/**
	 * <summary>
	 *   [FR] Représente un dégradé de couleurs utilisable par la toile interne.
	 *   [EN] Represents a color gradient usable by the internal canvas.
	 * </summary>
	 **/
	public sealed class Degrade {

		/**
		 * <summary>
		 *   [FR] Type du dégradé.
		 *   [EN] Gradient type.
		 * </summary>
		 **/
		public TypeDegrade Type { get; }

		/**
		 * <summary>
		 *   [FR] Orientation du dégradé linéaire.
		 *   [EN] Linear gradient orientation.
		 * </summary>
		 **/
		public OrientationDegrade Orientation { get; }

		/**
		 * <summary>
		 *   [FR] Arrêts du dégradé, triés par position.
		 *   [EN] Gradient stops, sorted by position.
		 * </summary>
		 **/
		public IReadOnlyList<ArretDegrade> Arrets { get; }

		/**
		 * <summary>
		 *   [FR] Crée un nouveau dégradé.
		 *   [EN] Creates a new gradient.
		 * </summary>
		 **/
		public Degrade(TypeDegrade Type, OrientationDegrade Orientation, IEnumerable<ArretDegrade> Arrets) {

			if(Arrets is null) {

				throw new GsArgumentNulException(nameof(Arrets));
			}

			List<ArretDegrade> Liste = Arrets.OrderBy(Arret => Arret.Position).ToList();

			if(Liste.Count < 2) {

				throw new GsArgumentException("Un dégradé doit contenir au moins deux arrêts.", nameof(Arrets));
			}

			this.Type = Type;
			this.Orientation = Orientation;
			this.Arrets = Liste;
		}

		/**
		 * <summary>
		 *   [FR] Crée un dégradé linéaire simple entre deux couleurs.
		 *   [EN] Creates a simple linear gradient between two colors.
		 * </summary>
		 **/
		public static Degrade Lineaire(Couleur Debut, Couleur Fin, OrientationDegrade Orientation = OrientationDegrade.Horizontal) {

			return new Degrade(TypeDegrade.Lineaire, Orientation, new[] {

				new ArretDegrade(0d, Debut),
				new ArretDegrade(1d, Fin)
			});
		}

		/**
		 * <summary>
		 *   [FR] Crée un dégradé radial simple entre deux couleurs.
		 *   [EN] Creates a simple radial gradient between two colors.
		 * </summary>
		 **/
		public static Degrade Radial(Couleur Centre, Couleur Exterieur) {

			return new Degrade(TypeDegrade.Radial, OrientationDegrade.Horizontal, new[] {

				new ArretDegrade(0d, Centre),
				new ArretDegrade(1d, Exterieur)
			});
		}

		/**
		 * <summary>
		 *   [FR] Résout la couleur du dégradé pour un pixel donné.
		 *   [EN] Resolves the gradient color for a given pixel.
		 * </summary>
		 **/
		public Couleur ObtenirCouleur(int X, int Y, Rectangle Zone) {

			double Position = CalculerPosition(X, Y, Zone);
			return Interpoler(Position);
		}

		private double CalculerPosition(int X, int Y, Rectangle Zone) {

			if(Zone.EstVide) {

				return 0d;
			}

			if(Type == TypeDegrade.Radial) {

				double CentreX = Zone.Gauche + (Zone.Largeur - 1) / 2d;
				double CentreY = Zone.Haut + (Zone.Hauteur - 1) / 2d;
				double DeltaX = X - CentreX;
				double DeltaY = Y - CentreY;
				double Distance = Math.Sqrt((DeltaX * DeltaX) + (DeltaY * DeltaY));
				double RayonMaximum = Math.Sqrt(Math.Pow(Math.Max(CentreX - Zone.Gauche, Zone.Droite - 1 - CentreX), 2d) + Math.Pow(Math.Max(CentreY - Zone.Haut, Zone.Bas - 1 - CentreY), 2d));
				return RayonMaximum <= 0d ? 0d : Math.Max(0d, Math.Min(1d, Distance / RayonMaximum));
			}

			return Orientation switch {

				OrientationDegrade.Horizontal => (X - Zone.Gauche) / (double)Math.Max(1, Zone.Largeur - 1),
				OrientationDegrade.Vertical => (Y - Zone.Haut) / (double)Math.Max(1, Zone.Hauteur - 1),
				OrientationDegrade.DiagonaleDescendante => ((X - Zone.Gauche) + (Y - Zone.Haut)) / (double)Math.Max(1, Zone.Largeur + Zone.Hauteur - 2),
				OrientationDegrade.DiagonaleMontante => ((X - Zone.Gauche) + (Zone.Bas - 1 - Y)) / (double)Math.Max(1, Zone.Largeur + Zone.Hauteur - 2),
				_ => 0d
			};
		}

		private Couleur Interpoler(double Position) {

			double PositionBornee = Math.Max(0d, Math.Min(1d, Position));

			if(PositionBornee <= Arrets[0].Position) {

				return Arrets[0].Couleur;
			}

			for(int Index = 1; Index < Arrets.Count; Index++) {

				ArretDegrade Debut = Arrets[Index - 1];
				ArretDegrade Fin = Arrets[Index];

				if(PositionBornee <= Fin.Position) {

					double Plage = Math.Max(0.000001d, Fin.Position - Debut.Position);
					double Facteur = (PositionBornee - Debut.Position) / Plage;
					return InterpolerCouleur(Debut.Couleur, Fin.Couleur, Facteur);
				}
			}

			return Arrets[^1].Couleur;
		}

		private static Couleur InterpolerCouleur(Couleur Debut, Couleur Fin, double Facteur) {

			double T = Math.Max(0d, Math.Min(1d, Facteur));
			return new Couleur(
				InterpolerCanal(Debut.R, Fin.R, T),
				InterpolerCanal(Debut.G, Fin.G, T),
				InterpolerCanal(Debut.B, Fin.B, T),
				InterpolerCanal(Debut.A, Fin.A, T)
			);
		}

		private static byte InterpolerCanal(byte Debut, byte Fin, double Facteur) {

			return (byte)Math.Round(Debut + ((Fin - Debut) * Facteur), MidpointRounding.AwayFromZero);
		}
	}
}
