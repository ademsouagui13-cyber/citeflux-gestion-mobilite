using CiteFlux.Core.Exceptions;

namespace CiteFlux.Core.Models;

/// <summary>
/// Usager ponctuel sans abonnement récurrent.
/// Tarification standard sans réduction, solde strictement positif exigé.
/// </summary>
public class UsagerOccasionnel : Usager
{
    public const decimal SoldeMinimumRequis = 5.00m;

    public override string Profil => "Occasionnel";

    public UsagerOccasionnel() : base() { }

    public UsagerOccasionnel(string id, string nom, string prenom, string courriel, decimal soldeInitial = 10.0m)
        : base(id, nom, prenom, courriel, soldeInitial)
    {
    }

    public override bool PeutDemarrerTrajet(decimal estimationCout, out string motifRefus)
    {
        if (Solde < SoldeMinimumRequis)
        {
            motifRefus = $"Solde insuffisant ({Solde:C2}). Un dépôt de sécurité minimum de {SoldeMinimumRequis:C2} est requis pour les usagers occasionnels.";
            return false;
        }

        if (Solde < estimationCout)
        {
            motifRefus = $"Solde insuffisant ({Solde:C2}) pour couvrir l'estimation minimale du trajet ({estimationCout:C2}).";
            return false;
        }

        motifRefus = string.Empty;
        return true;
    }

    public override decimal AppliquerAvantagesProfil(decimal montantBrut, double dureeMinutes)
    {
        // Pas de réduction pour les usagers occasionnels
        return montantBrut;
    }

    public override void DebiterSolde(decimal montant)
    {
        if (Solde < montant)
        {
            throw new SoldeInsuffisantException(
                $"Solde insuffisant pour l'usager occasionnel {NomComplet}. Solde actuel: {Solde:C2}, Montant exigé: {montant:C2}.",
                Id,
                Solde,
                montant);
        }

        base.DebiterSolde(montant);
    }
}
