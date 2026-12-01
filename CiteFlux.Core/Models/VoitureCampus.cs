namespace CiteFlux.Core.Models;

/// <summary>
/// Représente une petite voiture électrique de campus partagée (ex: Citroën Ami ou navette compacte).
/// </summary>
public class VoitureCampus : Vehicule
{
    private double _niveauBatterie = 100.0;
    private int _nombrePlaces = 2;
    private const double AutonomieMaxVoitureKm = 120.0;

    public override TypeVehicule Type => TypeVehicule.VoitureCampus;

    public override bool EstElectrique => true;

    public override int NombrePlaces => _nombrePlaces;

    public bool PermisRequis { get; set; } = true;

    public string Immatriculation { get; set; } = string.Empty;

    public override double SeuilBatterieCritique => 25.0; // Seuil plus élevé pour la sécurité d'une voiture

    public override double NiveauBatteriePourcent
    {
        get => _niveauBatterie;
        protected set => _niveauBatterie = Math.Clamp(value, 0.0, 100.0);
    }

    public override double AutonomieKm => (NiveauBatteriePourcent / 100.0) * AutonomieMaxVoitureKm;

    public VoitureCampus() : base() { }

    public VoitureCampus(string id, string modele, decimal tarifMinute, decimal tarifKm, int places = 2, string immatriculation = "CAMPUS-01", double niveauBatterie = 100.0, string? stationId = null)
        : base(id, modele, tarifMinute, tarifKm, stationId)
    {
        _nombrePlaces = places;
        Immatriculation = immatriculation;
        _niveauBatterie = Math.Clamp(niveauBatterie, 0.0, 100.0);
    }

    public override bool PeutEtreDeposeDans(Station station)
    {
        // Une voiture nécessite une station adaptée et disposant d'une place libre
        if (station.EstPleine) return false;
        return station.AccepteVoitures;
    }

    public override void ConsommerEnergie(double distanceKm)
    {
        if (distanceKm < 0) throw new ArgumentOutOfRangeException(nameof(distanceKm), "La distance ne peut être négative.");
        KilometrageTotal += distanceKm;

        double pourcentConsomme = (distanceKm / AutonomieMaxVoitureKm) * 100.0;
        NiveauBatteriePourcent = Math.Max(0.0, NiveauBatteriePourcent - pourcentConsomme);
    }

    public override void Recharger(double pourcent = 100)
    {
        NiveauBatteriePourcent = Math.Min(100.0, NiveauBatteriePourcent + pourcent);
    }

    public override string ToString()
    {
        return base.ToString() + $" | Places:{NombrePlaces} | Immat:{Immatriculation} | Permis:{(PermisRequis ? "Requis" : "Non")}";
    }
}
