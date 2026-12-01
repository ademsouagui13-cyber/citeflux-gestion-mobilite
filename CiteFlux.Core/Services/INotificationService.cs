using CiteFlux.Core.Events;

namespace CiteFlux.Core.Services;

/// <summary>
/// Contrat pour les récepteurs d'alertes et de notifications système.
/// Patron Observateur basé sur les événements C#.
/// </summary>
public interface INotificationService
{
    void OnTrajetTermine(object? sender, TrajetTermineEventArgs e);
    void OnAutonomieFaible(object? sender, AutonomieFaibleEventArgs e);
    void OnTentativeStationPleine(object? sender, StationPleineEventArgs e);
}
