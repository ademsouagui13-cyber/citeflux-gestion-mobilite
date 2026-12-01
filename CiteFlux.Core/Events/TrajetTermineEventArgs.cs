using CiteFlux.Core.Models;

namespace CiteFlux.Core.Events;

/// <summary>
/// Données de l'événement déclenché lors de la finalisation avec succès d'un trajet.
/// </summary>
public class TrajetTermineEventArgs : EventArgs
{
    public Trajet Trajet { get; }
    public Usager Usager { get; }
    public Vehicule Vehicule { get; }
    public Station StationArrivee { get; }
    public DateTime DateHeure { get; }

    public TrajetTermineEventArgs(Trajet trajet, Usager usager, Vehicule vehicule, Station stationArrivee)
    {
        Trajet = trajet;
        Usager = usager;
        Vehicule = vehicule;
        StationArrivee = stationArrivee;
        DateHeure = DateTime.Now;
    }
}
