namespace CiteFlux.Core.Models;

/// <summary>
/// Représente le cumul consolidé d'un ensemble de trajets (relevé d'usager).
/// Démontre la surcharge d'opérateurs arithmétiques appliquée au domaine métier.
/// </summary>
public record SommaireTrajets
{
    public int NombreTrajets { get; init; }
    public double DistanceTotaleKm { get; init; }
    public double DureeTotaleMinutes { get; init; }
    public decimal CoutTotal { get; init; }

    public SommaireTrajets() { }

    public SommaireTrajets(int nombreTrajets, double distanceKm, double dureeMinutes, decimal coutTotal)
    {
        NombreTrajets = nombreTrajets;
        DistanceTotaleKm = distanceKm;
        DureeTotaleMinutes = dureeMinutes;
        CoutTotal = coutTotal;
    }

    public static SommaireTrajets operator +(SommaireTrajets s, Trajet t)
    {
        return new SommaireTrajets(
            s.NombreTrajets + 1,
            s.DistanceTotaleKm + t.DistanceKm,
            s.DureeTotaleMinutes + t.DureeMinutes,
            s.CoutTotal + t.CoutTotal);
    }

    public static SommaireTrajets operator +(SommaireTrajets a, SommaireTrajets b)
    {
        return new SommaireTrajets(
            a.NombreTrajets + b.NombreTrajets,
            a.DistanceTotaleKm + b.DistanceTotaleKm,
            a.DureeTotaleMinutes + b.DureeTotaleMinutes,
            a.CoutTotal + b.CoutTotal);
    }

    public override string ToString()
    {
        return $"[Relevé Consolidé] Trajets: {NombreTrajets} | Distance: {DistanceTotaleKm:F1} km | Durée: {DureeTotaleMinutes:F1} min | Facturation totale: {CoutTotal:C2}";
    }
}
