using CiteFlux.Core.Models;

namespace CiteFlux.Core.Strategies;

/// <summary>
/// Règle de facturation proportionnelle à la distance parcourue (en kilomètres), avec prise en charge fixe.
/// </summary>
public class TarificationParKilometre : ITarificationStrategy
{
    private readonly decimal _priseEnCharge;

    public string Nom => "Tarif au kilomètre";
    public string Description => "Facture des frais de prise en charge fixes (1.50$) plus le prix par km du véhicule.";

    public TarificationParKilometre(decimal priseEnCharge = 1.50m)
    {
        _priseEnCharge = priseEnCharge;
    }

    public decimal CalculerMontant(Trajet trajet, Usager usager, Vehicule vehicule)
    {
        decimal brut = _priseEnCharge + ((decimal)trajet.DistanceKm * vehicule.TarifKm);
        decimal net = usager.AppliquerAvantagesProfil(brut, trajet.DureeMinutes);
        return Math.Max(0.0m, Math.Round(net, 2));
    }
}
