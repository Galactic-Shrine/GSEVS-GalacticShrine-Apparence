#nullable enable
using System.Collections.Generic;
using GalacticShrine.Enumerations.Styles;

namespace GalacticShrine.Apparence.Styles {

	/**
	 * <summary>
	 *   [FR] Collection de styles indexée par état visuel.
	 *   [EN] Style collection indexed by visual state.
	 * </summary>
	 **/
	public sealed class CollectionEtatsVisuels {

		private readonly Dictionary<EtatVisuel, StyleEtatVisuel> _Etats = new();

		public StyleEtatVisuel this[EtatVisuel Etat] {
			get => Obtenir(Etat);
			set => _Etats[Etat] = value ?? new StyleEtatVisuel();
		}

		public StyleEtatVisuel Normal => Obtenir(EtatVisuel.Normal);

		public StyleEtatVisuel Obtenir(EtatVisuel Etat) {

			if(!_Etats.TryGetValue(Etat, out StyleEtatVisuel? Style)) {

				Style = new StyleEtatVisuel();
				_Etats[Etat] = Style;
			}

			return Style;
		}
	}
}
