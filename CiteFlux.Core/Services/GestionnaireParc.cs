using CiteFlux.Core.Data;
using CiteFlux.Core.Exceptions;
using CiteFlux.Core.Models;

namespace CiteFlux.Core.Services;

/// <summary>
/// Service de gestion du parc de véhicules, des stations et du répertoire des usagers.
/// Mobilise LINQ, les expressions lambda, la généricité et les surcharges d'opérateurs du domaine.
/// </summary>
public class GestionnaireParc
{
    private readonly IDataStore _dataStore;

    public IDataStore DataStore => _dataStore;

    public GestionnaireParc(IDataStore dataStore)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
    }

    #region Gestion des Usagers

    public void EnregistrerUsager(Usager usager)
    {
        ArgumentNullException.ThrowIfNull(usager);
        _dataStore.Usagers.Add(usager);
    }

    public Usager ObtenirUsager(string id)
    {
        return _dataStore.Usagers.GetById(id) 
            ?? throw new EntiteNonTrouveeException(nameof(Usager), id);
    }

    public IEnumerable<Usager> ObtenirTousLesUsagers() => _dataStore.Usagers.GetAll();

    public void CrediterUsager(string usagerId, decimal montant)
    {
        var usager = ObtenirUsager(usagerId);
        // Utilisation de la surcharge de l'opérateur + sur Usager
        _ = usager + montant;
        _dataStore.Usagers.Update(usager);
    }

    #endregion

    #region Gestion des Stations

    public void EnregistrerStation(Station station)
    {
        ArgumentNullException.ThrowIfNull(station);
        _dataStore.Stations.Add(station);
    }

    public Station ObtenirStation(string id)
    {
        return _dataStore.Stations.GetById(id) 
            ?? throw new EntiteNonTrouveeException(nameof(Station), id);
    }

    public IEnumerable<Station> ObtenirToutesLesStations() => _dataStore.Stations.GetAll();

    #endregion

    #region Gestion des Véhicules

    public void EnregistrerVehicule(Vehicule vehicule)
    {
        ArgumentNullException.ThrowIfNull(vehicule);
        _dataStore.Vehicules.Add(vehicule);

        // Si le véhicule est assigné à une station dès le départ, l'y enregistrer
        if (!string.IsNullOrWhiteSpace(vehicule.StationActuelleId))
        {
            var station = _dataStore.Stations.GetById(vehicule.StationActuelleId);
            if (station != null && !station.ContientVehicule(vehicule.Id))
            {
                // Utilisation de la surcharge de l'opérateur + sur Station
                _ = station + vehicule.Id;
                _dataStore.Stations.Update(station);
            }
        }
    }

    public Vehicule ObtenirVehicule(string id)
    {
        return _dataStore.Vehicules.GetById(id) 
            ?? throw new EntiteNonTrouveeException(nameof(Vehicule), id);
    }

    public IEnumerable<Vehicule> ObtenirTousLesVehicules() => _dataStore.Vehicules.GetAll();

    public void RechargerVehicule(string vehiculeId, double pourcent = 100)
    {
        var vehicule = ObtenirVehicule(vehiculeId);
        vehicule.Recharger(pourcent);
        _dataStore.Vehicules.Update(vehicule);
    }

    #endregion

    #region Recherches Multi-Critères (LINQ & Expressions Lambda)

    /// <summary>
    /// Recherche multi-critères sur les véhicules avec prédicat dynamique LINQ.
    /// </summary>
    public IEnumerable<Vehicule> RechercherVehicules(
        TypeVehicule? type = null,
        string? stationId = null,
        double? autonomieMin = null,
        EtatVehicule? etat = null)
    {
        return _dataStore.Vehicules.Find(v =>
            (!type.HasValue || v.Type == type.Value) &&
            (string.IsNullOrWhiteSpace(stationId) || string.Equals(v.StationActuelleId, stationId, StringComparison.OrdinalIgnoreCase)) &&
            (!autonomieMin.HasValue || v.AutonomieKm >= autonomieMin.Value) &&
            (!etat.HasValue || v.Etat == etat.Value)
        );
    }

    /// <summary>
    /// Recherche des stations selon disponibilité et contrainte véhicule.
    /// </summary>
    public IEnumerable<Station> RechercherStations(
        bool? uniquementAvecPlacesLibres = null,
        bool? accepteVoitures = null)
    {
        return _dataStore.Stations.Find(s =>
            (!uniquementAvecPlacesLibres.HasValue || (uniquementAvecPlacesLibres.Value ? !s.EstPleine : true)) &&
            (!accepteVoitures.HasValue || s.AccepteVoitures == accepteVoitures.Value)
        );
    }

    /// <summary>
    /// Recherche avancée dans l'historique des trajets avec filtres par usager, véhicule ou dates.
    /// </summary>
    public IEnumerable<Trajet> RechercherTrajets(
        string? usagerId = null,
        string? vehiculeId = null,
        DateTime? dateDebut = null,
        DateTime? dateFin = null)
    {
        return _dataStore.Trajets.Find(t =>
            (string.IsNullOrWhiteSpace(usagerId) || string.Equals(t.UsagerId, usagerId, StringComparison.OrdinalIgnoreCase)) &&
            (string.IsNullOrWhiteSpace(vehiculeId) || string.Equals(t.VehiculeId, vehiculeId, StringComparison.OrdinalIgnoreCase)) &&
            (!dateDebut.HasValue || t.DateHeureDepart >= dateDebut.Value) &&
            (!dateFin.HasValue || t.DateHeureDepart <= dateFin.Value)
        );
    }

    /// <summary>
    /// Tri métier : retourne les véhicules disponibles classés par autonomie restante décroissante.
    /// Exploite l'interface IComparable&lt;Vehicule&gt; et la surcharge des opérateurs &gt; et &lt;.
    /// </summary>
    public List<Vehicule> ObtenirVehiculesDisponiblesTriesParAutonomie(string? stationId = null, TypeVehicule? type = null)
    {
        var liste = RechercherVehicules(type: type, stationId: stationId, etat: EtatVehicule.Disponible).ToList();
        liste.Sort(); // Utilise IComparable<Vehicule> (du plus autonome au moins autonome)
        return liste;
    }

    /// <summary>
    /// Calcule le relevé complet des trajets d'un usager en exploitant la surcharge d'opérateur + sur Trajet et SommaireTrajets.
    /// </summary>
    public SommaireTrajets CalculerReleveUsager(string usagerId)
    {
        var trajets = RechercherTrajets(usagerId: usagerId).Where(t => t.EstTermine).ToList();

        if (trajets.Count == 0)
        {
            return new SommaireTrajets(0, 0, 0, 0);
        }

        // Démonstration de l'agrégation avec la surcharge d'opérateur +
        SommaireTrajets sommaire = new SommaireTrajets(0, 0, 0, 0);
        foreach (var t in trajets)
        {
            sommaire += t; // SommaireTrajets operator +(SommaireTrajets, Trajet)
        }

        return sommaire;
    }

    #endregion
}
