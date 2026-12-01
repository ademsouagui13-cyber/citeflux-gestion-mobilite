using CiteFlux.Core.Events;

namespace CiteFlux.Core.Services;

/// <summary>
/// Service d'affichage interactif des notifications et alertes en console.
/// </summary>
public class ConsoleNotificationService : INotificationService
{
    public void OnTrajetTermine(object? sender, TrajetTermineEventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n[NOTIFICATION CONSOLE] >> Trajet #{e.Trajet.Id} terminé avec succès.");
        Console.WriteLine($"   Usager    : {e.Usager.NomComplet} ({e.Usager.Profil})");
        Console.WriteLine($"   Véhicule  : {e.Vehicule.Modele} (ID: {e.Vehicule.Id})");
        Console.WriteLine($"   Arrivée   : Station {e.StationArrivee.Nom} ({e.StationArrivee.Id})");
        Console.WriteLine($"   Durée     : {e.Trajet.DureeMinutes:F0} min | Distance : {e.Trajet.DistanceKm:F1} km");
        Console.WriteLine($"   Facturé   : {e.Trajet.CoutTotal:C2} (Règle: {e.Trajet.NomStrategieTarif}) | Solde restant: {e.Usager.Solde:C2}");
        Console.ResetColor();
    }

    public void OnAutonomieFaible(object? sender, AutonomieFaibleEventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n[ALERTE AUTONOMIE CRITIQUE] >> Véhicule {e.Vehicule.Modele} (ID: {e.Vehicule.Id})");
        Console.WriteLine($"   Batterie restante : {e.NiveauBatteriePourcent:F1}% (Seuil critique : {e.SeuilCritique:F0}%)");
        Console.WriteLine($"   Autonomie restante: {e.AutonomieKm:F1} km");
        Console.WriteLine($"   Localisation      : Station {e.Station.Nom} ({e.Station.Id})");
        Console.WriteLine($"   Action requise    : Rechargement prioritaire par l'équipe logistique.");
        Console.ResetColor();
    }

    public void OnTentativeStationPleine(object? sender, StationPleineEventArgs e)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n[ALERTE SATURATION] >> Tentative de dépôt impossible dans la station '{e.Station.Nom}' ({e.Station.Id}).");
        Console.WriteLine($"   Capacité atteinte : {e.Station.NombreVehiculesPresents}/{e.Station.CapaciteMax} places.");
        Console.WriteLine($"   Usager concerné   : {e.Usager.NomComplet} (Véhicule: {e.Vehicule.Id})");
        Console.WriteLine($"   Instruction usager: Veuillez vous diriger vers une station voisine avec des places disponibles.");
        Console.ResetColor();
    }
}
