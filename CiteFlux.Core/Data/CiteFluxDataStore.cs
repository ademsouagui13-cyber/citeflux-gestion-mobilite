using CiteFlux.Core.Models;

namespace CiteFlux.Core.Data;

/// <summary>
/// Gestionnaire centralisé des données de CitéFlux.
/// Supporte le mode mémoire pure ainsi que le mode persistant JSON sans changer le code applicatif.
/// </summary>
public class CiteFluxDataStore : IDataStore
{
    private readonly bool _modeFichier;
    private readonly string _repertoireDonnees;

    public IRepository<Station> Stations { get; }
    public IRepository<Vehicule> Vehicules { get; }
    public IRepository<Usager> Usagers { get; }
    public IRepository<Trajet> Trajets { get; }

    public bool EstPersistant => _modeFichier;

    public CiteFluxDataStore(bool modeFichier = false, string repertoire = "data")
    {
        _modeFichier = modeFichier;
        _repertoireDonnees = repertoire;

        if (_modeFichier)
        {
            if (!Directory.Exists(_repertoireDonnees))
            {
                Directory.CreateDirectory(_repertoireDonnees);
            }

            Stations = new JsonFileRepository<Station>(Path.Combine(_repertoireDonnees, "stations.json"));
            Vehicules = new JsonFileRepository<Vehicule>(Path.Combine(_repertoireDonnees, "vehicules.json"));
            Usagers = new JsonFileRepository<Usager>(Path.Combine(_repertoireDonnees, "usagers.json"));
            Trajets = new JsonFileRepository<Trajet>(Path.Combine(_repertoireDonnees, "trajets.json"));
        }
        else
        {
            Stations = new InMemoryRepository<Station>();
            Vehicules = new InMemoryRepository<Vehicule>();
            Usagers = new InMemoryRepository<Usager>();
            Trajets = new InMemoryRepository<Trajet>();
        }
    }

    public void Sauvegarder()
    {
        if (Stations is JsonFileRepository<Station> repoStations) repoStations.Sauvegarder();
        if (Vehicules is JsonFileRepository<Vehicule> repoVehicules) repoVehicules.Sauvegarder();
        if (Usagers is JsonFileRepository<Usager> repoUsagers) repoUsagers.Sauvegarder();
        if (Trajets is JsonFileRepository<Trajet> repoTrajets) repoTrajets.Sauvegarder();
    }

    public void Recharger()
    {
        if (Stations is JsonFileRepository<Station> repoStations) repoStations.Charger();
        if (Vehicules is JsonFileRepository<Vehicule> repoVehicules) repoVehicules.Charger();
        if (Usagers is JsonFileRepository<Usager> repoUsagers) repoUsagers.Charger();
        if (Trajets is JsonFileRepository<Trajet> repoTrajets) repoTrajets.Charger();
    }

    public void Reinitialiser()
    {
        Stations.Clear();
        Vehicules.Clear();
        Usagers.Clear();
        Trajets.Clear();
    }
}
