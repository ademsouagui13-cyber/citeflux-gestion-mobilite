namespace CiteFlux.Core.Models;

/// <summary>
/// Représente un déplacement effectué par un usager avec un véhicule du réseau CitéFlux.
/// </summary>
public class Trajet : IIdentifiable
{
    private string _id = string.Empty;

    public string Id
    {
        get => _id;
        init => _id = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("L'identifiant du trajet ne peut pas être vide.") 
            : value;
    }

    public string UsagerId { get; init; } = string.Empty;

    public string VehiculeId { get; init; } = string.Empty;

    public string StationDepartId { get; init; } = string.Empty;

    public string? StationArriveeId { get; set; }

    public DateTime DateHeureDepart { get; init; } = DateTime.Now;

    public DateTime? DateHeureArrivee { get; set; }

    public double DistanceKm { get; set; }

    public double DureeMinutes { get; set; }

    public decimal CoutTotal { get; set; }

    public string NomStrategieTarif { get; set; } = string.Empty;

    public bool EstTermine => DateHeureArrivee.HasValue;

    public bool EstEnCours => !EstTermine;

    public Trajet() { }

    public Trajet(string id, string usagerId, string vehiculeId, string stationDepartId, DateTime? dateDepart = null)
    {
        Id = id;
        UsagerId = usagerId;
        VehiculeId = vehiculeId;
        StationDepartId = stationDepartId;
        DateHeureDepart = dateDepart ?? DateTime.Now;
    }

    /// <summary>
    /// Clôture le trajet avec les paramètres réels de fin de course.
    /// </summary>
    public void Cloturer(string stationArriveeId, DateTime dateArrivee, double distanceKm, decimal coutTotal, string nomStrategie)
    {
        if (dateArrivee < DateHeureDepart)
            throw new ArgumentException("La date d'arrivée ne peut être antérieure à la date de départ.");

        if (distanceKm < 0)
            throw new ArgumentException("La distance parcourue ne peut être négative.");

        StationArriveeId = stationArriveeId;
        DateHeureArrivee = dateArrivee;
        DistanceKm = distanceKm;
        DureeMinutes = Math.Max(1.0, (dateArrivee - DateHeureDepart).TotalMinutes);
        CoutTotal = coutTotal;
        NomStrategieTarif = nomStrategie;
    }

    #region Surcharges d'opérateurs (Regroupement en relevé)

    /// <summary>
    /// Surcharge de l'opérateur + pour fusionner deux trajets en un sommaire consolidé.
    /// </summary>
    public static SommaireTrajets operator +(Trajet a, Trajet b)
    {
        return new SommaireTrajets(
            2,
            a.DistanceKm + b.DistanceKm,
            a.DureeMinutes + b.DureeMinutes,
            a.CoutTotal + b.CoutTotal);
    }

    public static bool operator ==(Trajet? a, Trajet? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return string.Equals(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(Trajet? a, Trajet? b) => !(a == b);

    public override bool Equals(object? obj)
    {
        if (obj is Trajet autre)
            return string.Equals(Id, autre.Id, StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Id);

    #endregion

    public override string ToString()
    {
        string statut = EstTermine 
            ? $"Terminé à {StationArriveeId} ({DureeMinutes:F0} min, {DistanceKm:F1} km, {CoutTotal:C2})" 
            : $"En cours depuis {StationDepartId} ({DateHeureDepart:g})";
        return $"[Trajet {Id}] Usager:{UsagerId} | Véhicule:{VehiculeId} | {statut}";
    }
}
