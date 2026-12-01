namespace CiteFlux.Core.Models;

/// <summary>
/// Représente une trottinette électrique partagée.
/// </summary>
public class Trottinette : Vehicule
{
    private double _niveauBatterie = 100.0;
    private const double AutonomieMaxTrottinetteKm = 35.0;

    public override TypeVehicule Type => TypeVehicule.Trottinette;

    public override bool EstElectrique => true;

    public double VitesseMaxKmH { get; set; } = 25.0;

    public bool ModeEcoActif { get; set; } = false;

    public override double NiveauBatteriePourcent
    {
        get => _niveauBatterie;
        protected set => _niveauBatterie = Math.Clamp(value, 0.0, 100.0);
    }

    public override double AutonomieKm => (NiveauBatteriePourcent / 100.0) * (ModeEcoActif ? AutonomieMaxTrottinetteKm * 1.2 : AutonomieMaxTrottinetteKm);

    public Trottinette() : base() { }

    public Trottinette(string id, string modele, decimal tarifMinute, decimal tarifKm, double niveauBatterie = 100.0, string? stationId = null)
        : base(id, modele, tarifMinute, tarifKm, stationId)
    {
        _niveauBatterie = Math.Clamp(niveauBatterie, 0.0, 100.0);
    }

    public override void ConsommerEnergie(double distanceKm)
    {
        if (distanceKm < 0) throw new ArgumentOutOfRangeException(nameof(distanceKm), "La distance ne peut être négative.");
        KilometrageTotal += distanceKm;

        double maxKm = ModeEcoActif ? AutonomieMaxTrottinetteKm * 1.2 : AutonomieMaxTrottinetteKm;
        double pourcentConsomme = (distanceKm / maxKm) * 100.0;
        NiveauBatteriePourcent = Math.Max(0.0, NiveauBatteriePourcent - pourcentConsomme);
    }

    public override void Recharger(double pourcent = 100)
    {
        NiveauBatteriePourcent = Math.Min(100.0, NiveauBatteriePourcent + pourcent);
    }

    public override string ToString()
    {
        return base.ToString() + $" | VitesseMax:{VitesseMaxKmH}km/h | ModeEco:{(ModeEcoActif ? "Oui" : "Non")}";
    }
}
