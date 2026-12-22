/**
 * Copyright © 2017-2026, Galactic-Shrine - All Rights Reserved.
 * Copyright © 2017-2026, Galactic-Shrine - Tous droits réservés.
 * 
 * Mozilla Public License 2.0 / Licence Publique Mozilla 2.0
 **/

using GalacticShrine.Configuration;
using GalacticShrine.Apparence.Templates;

namespace GalacticShrine.Apparence.Tests.Templates;

public sealed class MoteurApparenceTests {

  [Fact(DisplayName = "Moteur Apparence | Changer Theme | Met A Jour Options Et Template")]
  public void MoteurApparence_ChangerTheme_MetAJourOptionsEtTemplate() {
    MoteurApparence moteur = new();
    bool notifie = false;
    moteur.ApparenceModifiee += (_, _) => notifie = true;

    moteur.ChangerTheme("Lumineux");

    Assert.Equal("Lumineux", moteur.Options.NomDuTheme);
    Assert.Equal("Lumineux", moteur.TemplateActuel.Nom);
    Assert.True(notifie);
  }

  [Fact(DisplayName = "Moteur Apparence | Charger Template | Notifie Et Remplace")]
  public void MoteurApparence_ChargerTemplate_NotifieEtRemplace() {
    MoteurApparence moteur = new();
    TemplateApparence template = new() { Nom = "Template" };
    bool notifie = false;
    moteur.ApparenceModifiee += (_, _) => notifie = true;

    moteur.ChargerTemplate(template);

    Assert.Same(template, moteur.TemplateActuel);
    Assert.True(notifie);
  }
}
