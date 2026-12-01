using CiteFlux.Core.Models;

namespace CiteFlux.Core.Events;

/// <summary>
/// Données de l'événement déclenché lorsqu'une tentative de dépôt échoue car la station de destination est saturée.
/// </summary>
public class StationPleineEventArgs : EventArgs
{
    public Station Station { get; }
    public Vehicule Vehicule { get; }
    public Usager Usager { get; }
    public DateTime DateHeure { get; }

    public StationPleineEventArgs(Station station, Vehicule vehicule, Usager usager)
    {
        Station = station;
        Vehicule = vehicule;
        Usager = usager;
        DateHeure = DateTime.Now;
    }
}
