using System.Text.Json.Serialization;

namespace CiteFlux.Core.Models;

/// <summary>
/// Classe abstraite représentant la base de tous les véhicules du réseau CitéFlux.
/// Démontre l'abstraction, l'encapsulation, l'héritage, le polymorphisme et la surcharge d'opérateurs.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(Velo), typeDiscriminator: "velo")]
[JsonDerivedType(typeof(Trottinette), typeDiscriminator: "trottinette")]
[JsonDerivedType(typeof(VoitureCampus), typeDiscriminator: "voiture")]
public abstract class Vehicule : IIdentifiable, IComparable<Vehicule>
{
    private string _id = string.Empty;
    private string _modele = string.Empty;
    private decimal _tarifMinute;
    private decimal _tarifKm;

    public string Id
    {
        get => _id;
        init => _id = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("L'identifiant du véhicule ne peut pas être vide.") 
            : value;
    }

    public string Modele
    {
        get => _modele;
        set => _modele = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Le modèle ne peut pas être vide.") 
            : value;
    }

    public abstract TypeVehicule Type { get; }

    public EtatVehicule Etat { get; set; } = EtatVehicule.Disponible;

    public string? StationActuelleId { get; set; }

    public decimal TarifMinute
    {
        get => _tarifMinute;
        set => _tarifMinute = value >= 0 
            ? value 
            : throw new ArgumentException("Le tarif par minute doit être positif.");
    }

    public decimal TarifKm
    {
        get => _tarifKm;
        set => _tarifKm = value >= 0 
            ? value 
            : throw new ArgumentException("Le tarif par kilomètre doit être positif.");
    }

    public virtual int NombrePlaces => 1;

    public double KilometrageTotal { get; set; }

    public DateTime DateMiseEnService { get; init; } = DateTime.Now;

    public abstract bool EstElectrique { get; }

    public abstract double AutonomieKm { get; }

    public abstract double NiveauBatteriePourcent { get; protected set; }

    /// <summary>
    /// Seuil sous lequel une alerte de batterie faible est déclenchée lors du dépôt.
    /// </summary>
    public virtual double SeuilBatterieCritique => 20.0;

    public bool EstDisponible => Etat == EtatVehicule.Disponible;

    public bool EstEnService => Etat == EtatVehicule.EnService;

    public bool EstEnMaintenance => Etat == EtatVehicule.EnMaintenance;

    protected Vehicule() { }

    protected Vehicule(string id, string modele, decimal tarifMinute, decimal tarifKm, string? stationId = null)
    {
        Id = id;
        Modele = modele;
        TarifMinute = tarifMinute;
        TarifKm = tarifKm;
        StationActuelleId = stationId;
        Etat = stationId != null ? EtatVehicule.Disponible : EtatVehicule.EnService;
    }

    /// <summary>
    /// Vérifie si ce véhicule respecte les contraintes spécifiques d'une station pour y être déposé.
    /// Méthode polymorphe personnalisable par sous-classe.
    /// </summary>
    public virtual bool PeutEtreDeposeDans(Station station)
    {
        return !station.EstPleine;
    }

    /// <summary>
    /// Met à jour la consommation d'énergie et le kilométrage à la suite d'un trajet.
    /// </summary>
    public abstract void ConsommerEnergie(double distanceKm);

    /// <summary>
    /// Recharge le véhicule (si électrique).
    /// </summary>
    public abstract void Recharger(double pourcent = 100);

    #region Surcharges d'opérateurs (Exigence du cours)

    /// <summary>
    /// Compare deux véhicules selon leur autonomie restante (critère métier).
    /// </summary>
    public static bool operator >(Vehicule? a, Vehicule? b)
    {
        if (a is null) return false;
        if (b is null) return true;
        return a.AutonomieKm > b.AutonomieKm;
    }

    public static bool operator <(Vehicule? a, Vehicule? b)
    {
        if (b is null) return false;
        if (a is null) return true;
        return a.AutonomieKm < b.AutonomieKm;
    }

    public static bool operator >=(Vehicule? a, Vehicule? b) => !(a < b);

    public static bool operator <=(Vehicule? a, Vehicule? b) => !(a > b);

    public static bool operator ==(Vehicule? a, Vehicule? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return string.Equals(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(Vehicule? a, Vehicule? b) => !(a == b);

    public override bool Equals(object? obj)
    {
        if (obj is Vehicule autre)
            return string.Equals(Id, autre.Id, StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Id);

    #endregion

    #region IComparable (Tri par autonomie décroissante)

    /// <summary>
    /// Tri métier : du véhicule ayant la plus grande autonomie vers la plus faible.
    /// </summary>
    public int CompareTo(Vehicule? other)
    {
        if (other is null) return -1;
        // Décroissant : plus grande autonomie en premier
        return other.AutonomieKm.CompareTo(this.AutonomieKm);
    }

    #endregion

    public override string ToString()
    {
        string statutElectrique = EstElectrique ? $"{NiveauBatteriePourcent:F0}% ({AutonomieKm:F1} km)" : "Mécanique (Illimité)";
        return $"[{Type}] ID:{Id} - {Modele} | État:{Etat} | Énergie:{statutElectrique} | Station:{StationActuelleId ?? "En route"}";
    }
}
