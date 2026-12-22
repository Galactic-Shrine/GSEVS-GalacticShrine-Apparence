#nullable enable

using GalacticShrine;

namespace GalacticShrine.Interface.Rendu {

	/**
	 * <summary>
	 *   [FR] Contrat d'un moteur de rendu Apparence.
	 *   [EN] Contract of an Apparence rendering engine.
	 * </summary>
	 **/
	public interface RenduApparenceInterface<in TContexte> {

		/**
		 * <summary>
		 *   [FR] Dessine le rendu Apparence dans le contexte spécifié.
		 *   [EN] Draws the Apparence rendering in the specified context.
		 * </summary>
		 **/
		void Dessiner(TContexte Contexte);
	}
}
