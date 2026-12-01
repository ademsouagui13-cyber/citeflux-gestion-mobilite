namespace CiteFlux.Core.Models;

/// <summary>
/// Représente une station d'accueil physique de véhicules sur le campus ou le quartier.
/// Encapsule la capacité d'accueil et les règles de saturation.
/// </summary>
public class Station : IIdentifiable
{
    private string _id = string.Empty;
    private string _nom = string.Empty;
    private int _capaciteMax;

    public string Id
    {
        get => _id;
        init => _id = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("L'identifiant de la station ne peut pas être vide.") 
            : value;
    }

    public string Nom
    {
        get => _nom;
        set => _nom = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Le nom de la station ne peut pas être vide.") 
            : value;
    }

    public string Adresse { get; set; } = string.Empty;

    public int CapaciteMax
    {
        get => _capaciteMax;
        set => _capaciteMax = value > 0 
            ? value 
            : throw new ArgumentException("La capacité maximale de la station doit être supérieure à zéro.");
    }

    public bool AccepteVoitures { get; set; } = true;

    /// <summary>
    /// Identifiants des véhicules actuellement parqués dans cette station.
    /// </summary>
    public List<string> VehiculeIds { get; init; } = new();

    public int NombreVehiculesPresents => VehiculeIds.Count;

    public int PlacesRestantes => Math.Max(0, CapaciteMax - NombreVehiculesPresents);

    public bool EstPleine => NombreVehiculesPresents >= CapaciteMax;

    public bool EstVide => NombreVehiculesPresents == 0;

    public double TauxOccupationPourcent => CapaciteMax > 0 
        ? ((double)NombreVehiculesPresents / CapaciteMax) * 100.0 
        : 0.0;

    public Station() { }

    public Station(string id, string nom, string adresse, int capaciteMax, bool accepteVoitures = true)
    {
        Id = id;
        Nom = nom;
        Adresse = adresse;
        CapaciteMax = capaciteMax;
        AccepteVoitures = accepteVoitures;
    }

    public bool ContientVehicule(string vehiculeId) => VehiculeIds.Contains(vehiculeId);

    public void AccueillirVehicule(string vehiculeId)
    {
        if (string.IsNullOrWhiteSpace(vehiculeId))
            throw new ArgumentException("L'identifiant du véhicule est invalide.");

        if (EstPleine)
            throw new InvalidOperationException($"La station '{Nom}' ({Id}) est saturée ({NombreVehiculesPresents}/{CapaciteMax}).");

        if (!VehiculeIds.Contains(vehiculeId))
            VehiculeIds.Add(vehiculeId);
    }

    public bool RetirerVehicule(string vehiculeId)
    {
        return VehiculeIds.Remove(vehiculeId);
    }

    #region Surcharges d'opérateurs

    public static Station operator +(Station station, string vehiculeId)
    {
        station.AccueillirVehicule(vehiculeId);
        return station;
    }

    public static Station operator -(Station station, string vehiculeId)
    {
        station.RetirerVehicule(vehiculeId);
        return station;
    }

    /// <summary>
    /// Compare deux stations selon leurs places disponibles (la plus accueillante).
    /// </summary>
    public static bool operator >(Station a, Station b) => a.PlacesRestantes > b.PlacesRestantes;
    public static bool operator <(Station a, Station b) => a.PlacesRestantes < b.PlacesRestantes;

    public static bool operator ==(Station? a, Station? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return string.Equals(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(Station? a, Station? b) => !(a == b);

    public override bool Equals(object? obj)
    {
        if (obj is Station autre)
            return string.Equals(Id, autre.Id, StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Id);

    #endregion

    public override string ToString()
    {
        string statut = EstPleine ? "[PLEINE]" : $"{PlacesRestantes} place(s) libre(s)";
        string voitures = AccepteVoitures ? "Voitures OK" : "Vélos/Trottinettes seul.";
        return $"[Station] {Id} - {Nom} ({Adresse}) | {NombreVehiculesPresents}/{CapaciteMax} véhicules ({statut}) | {voitures}";
    }
}
