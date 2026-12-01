using CiteFlux.Core.Models;

namespace CiteFlux.Core.Data;

/// <summary>
/// Contrat d'agrégation des dépôts de données pour l'ensemble du système CitéFlux.
/// Applique le patron Façade / Unit-of-Work pour découpler les services des détails de stockage.
/// </summary>
public interface IDataStore
{
    IRepository<Station> Stations { get; }
    IRepository<Vehicule> Vehicules { get; }
    IRepository<Usager> Usagers { get; }
    IRepository<Trajet> Trajets { get; }

    bool EstPersistant { get; }

    void Sauvegarder();
    void Recharger();
    void Reinitialiser();
}
