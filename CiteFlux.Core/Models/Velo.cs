namespace CiteFlux.Core.Models;

/// <summary>
/// Représente un vélo en libre-service (mécanique ou à assistance électrique).
/// </summary>
public class Velo : Vehicule
{
    private double _niveauBatterie = 100.0;
    private const double AutonomieMaxVeloElectriqueKm = 60.0;

    public override TypeVehicule Type => TypeVehicule.Velo;

    public bool EstAssisteElectriquement { get; set; }

    public override bool EstElectrique => EstAssisteElectriquement;

    public int NombreVitesses { get; set; } = 7;

    public bool PossedePanier { get; set; } = true;

    public override double NiveauBatteriePourcent
    {
        get => EstAssisteElectriquement ? _niveauBatterie : 100.0;
        protected set => _niveauBatterie = Math.Clamp(value, 0.0, 100.0);
    }

    public override double AutonomieKm
    {
        get
        {
            if (!EstAssisteElectriquement) return 999.0; // Illimitée pour vélo mécanique
            return (NiveauBatteriePourcent / 100.0) * AutonomieMaxVeloElectriqueKm;
        }
    }

    public Velo() : base() { }

    public Velo(string id, string modele, decimal tarifMinute, decimal tarifKm, bool estElectrique = false, string? stationId = null)
        : base(id, modele, tarifMinute, tarifKm, stationId)
    {
        EstAssisteElectriquement = estElectrique;
        _niveauBatterie = estElectrique ? 100.0 : 100.0;
    }

    public override void ConsommerEnergie(double distanceKm)
    {
        if (distanceKm < 0) throw new ArgumentOutOfRangeException(nameof(distanceKm), "La distance ne peut être négative.");
        KilometrageTotal += distanceKm;

        if (EstAssisteElectriquement)
        {
            // Consommation : environ 100% pour 60 km => ~1.67% par km
            double pourcentConsomme = (distanceKm / AutonomieMaxVeloElectriqueKm) * 100.0;
            NiveauBatteriePourcent = Math.Max(0.0, NiveauBatteriePourcent - pourcentConsomme);
        }
    }

    public override void Recharger(double pourcent = 100)
    {
        if (EstAssisteElectriquement)
        {
            NiveauBatteriePourcent = Math.Min(100.0, NiveauBatteriePourcent + pourcent);
        }
    }

    public override string ToString()
    {
        string typeVelo = EstAssisteElectriquement ? "Électrique" : "Mécanique";
        return base.ToString() + $" | Type:{typeVelo} | Vitesses:{NombreVitesses} | Panier:{(PossedePanier ? "Oui" : "Non")}";
    }
}
