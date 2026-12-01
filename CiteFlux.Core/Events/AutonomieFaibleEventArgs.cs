using CiteFlux.Core.Models;

namespace CiteFlux.Core.Events;

/// <summary>
/// Données de l'événement déclenché lorsqu'un véhicule est restitué avec un niveau de batterie critique.
/// </summary>
public class AutonomieFaibleEventArgs : EventArgs
{
    public Vehicule Vehicule { get; }
    public Station Station { get; }
    public double NiveauBatteriePourcent { get; }
    public double AutonomieKm { get; }
    public double SeuilCritique { get; }
    public DateTime DateHeure { get; }

    public AutonomieFaibleEventArgs(Vehicule vehicule, Station station)
    {
        Vehicule = vehicule;
        Station = station;
        NiveauBatteriePourcent = vehicule.NiveauBatteriePourcent;
        AutonomieKm = vehicule.AutonomieKm;
        SeuilCritique = vehicule.SeuilBatterieCritique;
        DateHeure = DateTime.Now;
    }
}
