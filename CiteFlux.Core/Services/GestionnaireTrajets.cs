using CiteFlux.Core.Data;
using CiteFlux.Core.Events;
using CiteFlux.Core.Exceptions;
using CiteFlux.Core.Models;
using CiteFlux.Core.Strategies;

namespace CiteFlux.Core.Services;

/// <summary>
/// Service métier orchestrant les emprunts, les dépôts, la facturation et les alertes.
/// Déclenche les événements vers les observateurs découplés (console, journal).
/// </summary>
public class GestionnaireTrajets
{
    private readonly IDataStore _dataStore;
    private ITarificationStrategy _tarificationStrategy;

    public ITarificationStrategy StrategieTarificationActuelle => _tarificationStrategy;

    #region Délégués et Événements (Exigence du cours)

    public event EventHandler<TrajetTermineEventArgs>? TrajetTermine;
    public event EventHandler<AutonomieFaibleEventArgs>? AutonomieFaibleDetectee;
    public event EventHandler<StationPleineEventArgs>? TentativeStationPleine;

    #endregion

    public GestionnaireTrajets(IDataStore dataStore, ITarificationStrategy tarificationStrategy)
    {
        _dataStore = dataStore ?? throw new ArgumentNullException(nameof(dataStore));
        _tarificationStrategy = tarificationStrategy ?? throw new ArgumentNullException(nameof(tarificationStrategy));
    }

    /// <summary>
    /// Permet de remplacer la stratégie de tarification à chaud (Open/Closed Principle).
    /// </summary>
    public void ChangerStrategieTarif(ITarificationStrategy nouvelleStrategie)
    {
        _tarificationStrategy = nouvelleStrategie ?? throw new ArgumentNullException(nameof(nouvelleStrategie));
    }

    /// <summary>
    /// Démarre un emprunt de véhicule par un usager.
    /// Valide la disponibilité, l'éligibilité et le solde de l'usager.
    /// </summary>
    public Trajet DemarrerTrajet(string usagerId, string vehiculeId, DateTime? dateDepart = null)
    {
        var usager = _dataStore.Usagers.GetById(usagerId)
            ?? throw new EntiteNonTrouveeException(nameof(Usager), usagerId);

        var vehicule = _dataStore.Vehicules.GetById(vehiculeId)
            ?? throw new EntiteNonTrouveeException(nameof(Vehicule), vehiculeId);

        if (!vehicule.EstDisponible)
        {
            throw new VehiculeIndisponibleException(
                $"Le véhicule '{vehicule.Modele}' (ID: {vehicule.Id}) n'est pas disponible (État actuel: {vehicule.Etat}).",
                vehicule.Id);
        }

        // Estimation minimale (15 minutes de course)
        decimal estimationCout = vehicule.TarifMinute * 15m;
        if (!usager.PeutDemarrerTrajet(estimationCout, out string motifRefus))
        {
            throw new SoldeInsuffisantException(
                $"Emprunt refusé pour {usager.NomComplet}. {motifRefus}",
                usager.Id,
                usager.Solde,
                estimationCout);
        }

        string stationDepartId = vehicule.StationActuelleId ?? "Station-Inconnue";

        // Si le véhicule était rattaché à une station, le retirer
        if (!string.IsNullOrWhiteSpace(vehicule.StationActuelleId))
        {
            var stationDepart = _dataStore.Stations.GetById(vehicule.StationActuelleId);
            if (stationDepart != null)
            {
                _ = stationDepart - vehicule.Id; // Surcharge d'opérateur -
                _dataStore.Stations.Update(stationDepart);
            }
        }

        // Mettre à jour l'état du véhicule
        vehicule.Etat = EtatVehicule.EnService;
        vehicule.StationActuelleId = null;
        _dataStore.Vehicules.Update(vehicule);

        // Créer l'entité Trajet
        string trajetId = $"TRJ-{Guid.NewGuid().ToString("N")[..8].ToUpperInvariant()}";
        var trajet = new Trajet(trajetId, usager.Id, vehicule.Id, stationDepartId, dateDepart ?? DateTime.Now);
        _dataStore.Trajets.Add(trajet);

        // Associer au profil de l'usager
        usager.AjouterTrajetAbonnement(trajet.Id);
        _dataStore.Usagers.Update(usager);

        if (_dataStore.EstPersistant)
        {
            _dataStore.Sauvegarder();
        }

        return trajet;
    }

    /// <summary>
    /// Termine un trajet en cours lors du dépôt dans une station.
    /// Vérifie la capacité de la station, calcule la facturation et déclenche les alertes appropriées.
    /// </summary>
    public Trajet TerminerTrajet(string trajetId, string stationArriveeId, double distanceKm, DateTime? dateArrivee = null)
    {
        var trajet = _dataStore.Trajets.GetById(trajetId)
            ?? throw new EntiteNonTrouveeException(nameof(Trajet), trajetId);

        if (trajet.EstTermine)
        {
            throw new TrajetIncoherentException(
                $"Le trajet #{trajet.Id} a déjà été clôturé le {trajet.DateHeureArrivee:g}.",
                trajet.Id);
        }

        var usager = _dataStore.Usagers.GetById(trajet.UsagerId)
            ?? throw new EntiteNonTrouveeException(nameof(Usager), trajet.UsagerId);

        var vehicule = _dataStore.Vehicules.GetById(trajet.VehiculeId)
            ?? throw new EntiteNonTrouveeException(nameof(Vehicule), trajet.VehiculeId);

        var station = _dataStore.Stations.GetById(stationArriveeId)
            ?? throw new EntiteNonTrouveeException(nameof(Station), stationArriveeId);

        DateTime momentArrivee = dateArrivee ?? DateTime.Now;
        if (momentArrivee <= trajet.DateHeureDepart)
        {
            momentArrivee = trajet.DateHeureDepart.AddMinutes(Math.Max(5, distanceKm * 3));
        }

        // 1. Contrôle de capacité et de compatibilité de la station de dépôt
        if (station.EstPleine || !vehicule.PeutEtreDeposeDans(station))
        {
            // Déclenchement de l'événement vers les observateurs
            TentativeStationPleine?.Invoke(this, new StationPleineEventArgs(station, vehicule, usager));

            string raison = station.EstPleine 
                ? $"La station '{station.Nom}' est saturée ({station.NombreVehiculesPresents}/{station.CapaciteMax} places occupées)."
                : $"La station '{station.Nom}' ne peut pas accueillir ce type de véhicule ({vehicule.Type}).";

            throw new StationSatureeException(raison, station.Id, station.CapaciteMax);
        }

        // 2. Calcul du montant avec la stratégie active
        double dureeMinutes = Math.Max(1.0, (momentArrivee - trajet.DateHeureDepart).TotalMinutes);
        trajet.DureeMinutes = dureeMinutes;
        trajet.DistanceKm = distanceKm;

        decimal coutTotal = _tarificationStrategy.CalculerMontant(trajet, usager, vehicule);

        // 3. Débit du solde de l'usager
        usager.DebiterSolde(coutTotal);
        _dataStore.Usagers.Update(usager);

        // 4. Clôture du trajet
        trajet.Cloturer(station.Id, momentArrivee, distanceKm, coutTotal, _tarificationStrategy.Nom);
        _dataStore.Trajets.Update(trajet);

        // 5. Consommation d'énergie et mise à jour du véhicule
        vehicule.ConsommerEnergie(distanceKm);
        vehicule.Etat = EtatVehicule.Disponible;
        vehicule.StationActuelleId = station.Id;
        _dataStore.Vehicules.Update(vehicule);

        // 6. Accueil du véhicule dans la station
        _ = station + vehicule.Id; // Surcharge d'opérateur +
        _dataStore.Stations.Update(station);

        // 7. Détection et alerte de batterie critique
        if (vehicule.EstElectrique && vehicule.NiveauBatteriePourcent <= vehicule.SeuilBatterieCritique)
        {
            AutonomieFaibleDetectee?.Invoke(this, new AutonomieFaibleEventArgs(vehicule, station));
        }

        // 8. Notification de fin de trajet réussie
        TrajetTermine?.Invoke(this, new TrajetTermineEventArgs(trajet, usager, vehicule, station));

        if (_dataStore.EstPersistant)
        {
            _dataStore.Sauvegarder();
        }

        return trajet;
    }
}
