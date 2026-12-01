namespace CiteFlux.Core.Exceptions;

/// <summary>
/// Exception racine pour toutes les erreurs métier du système CitéFlux.
/// </summary>
public class CiteFluxException : Exception
{
    public CiteFluxException(string message) : base(message) { }

    public CiteFluxException(string message, Exception innerException) : base(message, innerException) { }
}

public class VehiculeIndisponibleException : CiteFluxException
{
    public string VehiculeId { get; }

    public VehiculeIndisponibleException(string message, string vehiculeId) 
        : base(message)
    {
        VehiculeId = vehiculeId;
    }
}

public class StationSatureeException : CiteFluxException
{
    public string StationId { get; }
    public int CapaciteMax { get; }

    public StationSatureeException(string message, string stationId, int capaciteMax) 
        : base(message)
    {
        StationId = stationId;
        CapaciteMax = capaciteMax;
    }
}

public class SoldeInsuffisantException : CiteFluxException
{
    public string UsagerId { get; }
    public decimal SoldeActuel { get; }
    public decimal MontantRequis { get; }

    public SoldeInsuffisantException(string message, string usagerId, decimal soldeActuel, decimal montantRequis) 
        : base(message)
    {
        UsagerId = usagerId;
        SoldeActuel = soldeActuel;
        MontantRequis = montantRequis;
    }
}

public class TrajetIncoherentException : CiteFluxException
{
    public string? TrajetId { get; }

    public TrajetIncoherentException(string message, string? trajetId = null) 
        : base(message)
    {
        TrajetId = trajetId;
    }
}

public class EntiteNonTrouveeException : CiteFluxException
{
    public string TypeEntite { get; }
    public string EntiteId { get; }

    public EntiteNonTrouveeException(string typeEntite, string entiteId) 
        : base($"L'entité '{typeEntite}' avec l'identifiant '{entiteId}' est introuvable.")
    {
        TypeEntite = typeEntite;
        EntiteId = entiteId;
    }
}
