using CiteFlux.Core.Models;

namespace CiteFlux.Core.Strategies;

/// <summary>
/// Règle de facturation combinant une part horaire et une part kilométrique équilibrée.
/// </summary>
public class TarificationMixte : ITarificationStrategy
{
    public string Nom => "Tarif mixte (Temps & Distance)";
    public string Description => "Facture 1.00$ de départ + 60% du tarif minute + 60% du tarif kilométrique.";

    public decimal CalculerMontant(Trajet trajet, Usager usager, Vehicule vehicule)
    {
        decimal basePrise = 1.00m;
        decimal coutTemps = (decimal)trajet.DureeMinutes * (vehicule.TarifMinute * 0.60m);
        decimal coutDistance = (decimal)trajet.DistanceKm * (vehicule.TarifKm * 0.60m);

        decimal brut = basePrise + coutTemps + coutDistance;
        decimal net = usager.AppliquerAvantagesProfil(brut, trajet.DureeMinutes);
        return Math.Max(0.0m, Math.Round(net, 2));
    }
}
