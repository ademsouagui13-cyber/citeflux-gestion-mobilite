using CiteFlux.Core.Models;

namespace CiteFlux.Core.Strategies;

/// <summary>
/// Règle de facturation proportionnelle au temps d'utilisation (durée en minutes).
/// </summary>
public class TarificationParMinute : ITarificationStrategy
{
    public string Nom => "Tarif à la minute";
    public string Description => "Facture le coût par minute défini par le véhicule avec application des rabais de profil.";

    public decimal CalculerMontant(Trajet trajet, Usager usager, Vehicule vehicule)
    {
        decimal brut = (decimal)trajet.DureeMinutes * vehicule.TarifMinute;
        decimal net = usager.AppliquerAvantagesProfil(brut, trajet.DureeMinutes);
        return Math.Max(0.0m, Math.Round(net, 2));
    }
}
