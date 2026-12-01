namespace CiteFlux.Core.Models;

/// <summary>
/// Contrat pour toute entité du domaine possédant un identifiant unique.
/// Principe SOLID : Interface Segregation Principle (ISP).
/// </summary>
public interface IIdentifiable
{
    string Id { get; }
}
