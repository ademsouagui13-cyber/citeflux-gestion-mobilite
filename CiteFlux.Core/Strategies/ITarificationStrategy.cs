using CiteFlux.Core.Models;

namespace CiteFlux.Core.Strategies;

/// <summary>
/// Contrat pour les règles interchangeables de tarification d'un trajet.
/// Patron de conception Strategy (respecte Open/Closed Principle et Dependency Inversion Principle).
/// </summary>
public interface ITarificationStrategy
{
    string Nom { get; }
    string Description { get; }

    /// <summary>
    /// Calcule le montant final à facturer à l'usager pour un trajet donné.
    /// </summary>
    decimal CalculerMontant(Trajet trajet, Usager usager, Vehicule vehicule);
}
