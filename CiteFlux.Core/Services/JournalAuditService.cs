using CiteFlux.Core.Events;

namespace CiteFlux.Core.Services;

/// <summary>
/// Service d'audit chronologique écrivant les événements dans un fichier journal et conservant l'historique en mémoire.
/// </summary>
public class JournalAuditService : INotificationService
{
    private readonly string _cheminFichierLog;
    private readonly List<string> _entreesEnMemoire = new();
    private readonly object _verrou = new();

    public IReadOnlyList<string> EntreesJournal => _entreesEnMemoire.AsReadOnly();

    public JournalAuditService(string cheminFichierLog = "journal_operations.log")
    {
        _cheminFichierLog = cheminFichierLog;
    }

    private void EnregistrerLigne(string niveau, string message)
    {
        string timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        string ligne = $"[{timestamp}] [{niveau}] {message}";

        lock (_verrou)
        {
            _entreesEnMemoire.Add(ligne);
            try
            {
                File.AppendAllLines(_cheminFichierLog, new[] { ligne });
            }
            catch
            {
                // Évite de bloquer l'application si le fichier log est temporairement verrouillé
            }
        }
    }

    public void OnTrajetTermine(object? sender, TrajetTermineEventArgs e)
    {
        EnregistrerLigne("INFO", $"TRAJET_TERMINE | TrajetId={e.Trajet.Id} | Usager={e.Usager.Id} | Vehicule={e.Vehicule.Id} | Duree={e.Trajet.DureeMinutes:F0}min | Distance={e.Trajet.DistanceKm:F1}km | Cout={e.Trajet.CoutTotal:F2}$");
    }

    public void OnAutonomieFaible(object? sender, AutonomieFaibleEventArgs e)
    {
        EnregistrerLigne("WARN", $"ALERTE_AUTONOMIE | VehiculeId={e.Vehicule.Id} | Batterie={e.NiveauBatteriePourcent:F1}% | Autonomie={e.AutonomieKm:F1}km | StationId={e.Station.Id}");
    }

    public void OnTentativeStationPleine(object? sender, StationPleineEventArgs e)
    {
        EnregistrerLigne("WARN", $"REFUS_DEPOT_SATURATION | StationId={e.Station.Id} ({e.Station.NombreVehiculesPresents}/{e.Station.CapaciteMax}) | UsagerId={e.Usager.Id} | VehiculeId={e.Vehicule.Id}");
    }
}
