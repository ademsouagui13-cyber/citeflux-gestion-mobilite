using CiteFlux.Core.Models;

namespace CiteFlux.Core.Strategies;

/// <summary>
/// Règle de facturation de type forfait campus :
/// Offre une gratuité étendue aux abonnés et applique un tarif préférentiel au-delà.
/// </summary>
public class TarificationForfaitAbonne : ITarificationStrategy
{
    public string Nom => "Forfait Campus Privilège";
    public string Description => "30 minutes gratuites pour tout abonné, puis 0.15$/min. Tarif forfaitaire plein pour occasionnels.";

    public decimal CalculerMontant(Trajet trajet, Usager usager, Vehicule vehicule)
    {
        if (usager is UsagerAbonne)
        {
            // Gratuit si trajet de 30 minutes ou moins
            if (trajet.DureeMinutes <= 30.0)
            {
                return 0.0m;
            }

            // Minutes supplémentaires à tarif réduit
            double minutesSupplementaires = trajet.DureeMinutes - 30.0;
            decimal supplement = (decimal)minutesSupplementaires * 0.15m;
            return Math.Round(supplement, 2);
        }

        // Pour les usagers occasionnels sans forfait : forfait d'accès de 3.50$ + tarif normal
        decimal coutOccasionnel = 3.50m + ((decimal)trajet.DureeMinutes * vehicule.TarifMinute);
        return Math.Round(coutOccasionnel, 2);
    }
}
