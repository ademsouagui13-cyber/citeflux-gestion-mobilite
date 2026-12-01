using CiteFlux.Core.Exceptions;

namespace CiteFlux.Core.Models;

/// <summary>
/// Usager titulaire d'un abonnement actif (Mensuel, Annuel ou Étudiant).
/// Bénéficie d'avantages tarifaires (minutes gratuites, remises en pourcentage) et d'une marge de découvert.
/// </summary>
public class UsagerAbonne : Usager
{
    public const decimal DecouvertAutorise = -25.00m;
    public const double MinutesGratuitesParTrajet = 15.0;

    public TypeAbonnement Formule { get; set; } = TypeAbonnement.Etudiant;

    public string NumeroAbonne { get; set; } = string.Empty;

    public DateTime DateExpirationAbonnement { get; set; } = DateTime.Now.AddYears(1);

    public override string Profil => $"Abonné ({Formule})";

    public double TauxReduction
    {
        get => Formule switch
        {
            TypeAbonnement.Mensuel => 0.20,   // 20% de rabais
            TypeAbonnement.Annuel => 0.30,    // 30% de rabais
            TypeAbonnement.Etudiant => 0.25,  // 25% de rabais
            _ => 0.0
        };
    }

    public UsagerAbonne() : base() { }

    public UsagerAbonne(
        string id, 
        string nom, 
        string prenom, 
        string courriel, 
        string numeroAbonne, 
        TypeAbonnement formule = TypeAbonnement.Etudiant, 
        decimal soldeInitial = 20.0m)
        : base(id, nom, prenom, courriel, soldeInitial)
    {
        NumeroAbonne = numeroAbonne;
        Formule = formule;
    }

    public override bool PeutDemarrerTrajet(decimal estimationCout, out string motifRefus)
    {
        // Un abonné est autorisé à démarrer tant que son solde ne dépasse pas le découvert permis
        if (Solde < DecouvertAutorise)
        {
            motifRefus = $"Plafond de découvert atteint ({Solde:C2}). La limite autorisée est de {DecouvertAutorise:C2}. Veuillez régulariser votre solde.";
            return false;
        }

        motifRefus = string.Empty;
        return true;
    }

    public override decimal AppliquerAvantagesProfil(decimal montantBrut, double dureeMinutes)
    {
        // Les abonnés bénéficient des 15 premières minutes gratuites : si le trajet est très court, 0$
        if (dureeMinutes <= MinutesGratuitesParTrajet)
        {
            return 0.0m;
        }

        // Réduction en pourcentage sur le montant restant
        decimal rabais = montantBrut * (decimal)TauxReduction;
        decimal net = montantBrut - rabais;
        return Math.Max(0.0m, Math.Round(net, 2));
    }

    public override void DebiterSolde(decimal montant)
    {
        if (Solde - montant < DecouvertAutorise)
        {
            throw new SoldeInsuffisantException(
                $"Débit impossible : dépassement de la limite de découvert autorisé de {DecouvertAutorise:C2} pour l'abonné {NomComplet}.",
                Id,
                Solde,
                montant);
        }

        base.DebiterSolde(montant);
    }

    public override string ToString()
    {
        return base.ToString() + $" | No Abo: {NumeroAbonne} | Remise: {TauxReduction * 100:F0}%";
    }
}
