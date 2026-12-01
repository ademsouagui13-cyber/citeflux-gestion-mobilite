using System.Text.Json.Serialization;

namespace CiteFlux.Core.Models;

/// <summary>
/// Classe abstraite représentant un usager du réseau CitéFlux.
/// Démontre l'encapsulation, l'héritage, le polymorphisme et la ségrégation des contrats usagers.
/// </summary>
[JsonPolymorphic(TypeDiscriminatorPropertyName = "$type")]
[JsonDerivedType(typeof(UsagerOccasionnel), typeDiscriminator: "occasionnel")]
[JsonDerivedType(typeof(UsagerAbonne), typeDiscriminator: "abonne")]
public abstract class Usager : IIdentifiable
{
    private string _id = string.Empty;
    private string _nom = string.Empty;
    private string _prenom = string.Empty;
    private string _courriel = string.Empty;

    public string Id
    {
        get => _id;
        init => _id = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("L'identifiant de l'usager ne peut pas être vide.") 
            : value;
    }

    public string Nom
    {
        get => _nom;
        set => _nom = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Le nom ne peut pas être vide.") 
            : value;
    }

    public string Prenom
    {
        get => _prenom;
        set => _prenom = string.IsNullOrWhiteSpace(value) 
            ? throw new ArgumentException("Le prénom ne peut pas être vide.") 
            : value;
    }

    public string NomComplet => $"{Prenom} {Nom}";

    public string Courriel
    {
        get => _courriel;
        set => _courriel = (!string.IsNullOrWhiteSpace(value) && value.Contains('@')) 
            ? value 
            : throw new ArgumentException("L'adresse courriel doit être valide.");
    }

    public decimal Solde { get; protected set; }

    public DateTime DateInscription { get; init; } = DateTime.Now;

    public List<string> HistoriqueTrajetIds { get; init; } = new();

    public abstract string Profil { get; }

    protected Usager() { }

    protected Usager(string id, string nom, string prenom, string courriel, decimal soldeInitial = 0.0m)
    {
        Id = id;
        Nom = nom;
        Prenom = prenom;
        Courriel = courriel;
        Solde = soldeInitial;
    }

    /// <summary>
    /// Vérifie si l'usager a le droit et le solde suffisant pour emprunter un véhicule.
    /// Méthode polymorphe qui varie selon le profil (occasionnel vs abonné).
    /// </summary>
    public abstract bool PeutDemarrerTrajet(decimal estimationCout, out string motifRefus);

    /// <summary>
    /// Calcule le montant final net en appliquant d'éventuels avantages tarifaires propres au profil.
    /// </summary>
    public abstract decimal AppliquerAvantagesProfil(decimal montantBrut, double dureeMinutes);

    public virtual void CrediterSolde(decimal montant)
    {
        if (montant <= 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant à créditer doit être strictement positif.");
        Solde += montant;
    }

    public virtual void DebiterSolde(decimal montant)
    {
        if (montant < 0)
            throw new ArgumentOutOfRangeException(nameof(montant), "Le montant à débiter ne peut être négatif.");
        Solde -= montant;
    }

    public void AjouterTrajetAbonnement(string trajetId)
    {
        if (!HistoriqueTrajetIds.Contains(trajetId))
            HistoriqueTrajetIds.Add(trajetId);
    }

    #region Surcharges d'opérateurs

    public static Usager operator +(Usager usager, decimal montant)
    {
        usager.CrediterSolde(montant);
        return usager;
    }

    public static Usager operator -(Usager usager, decimal montant)
    {
        usager.DebiterSolde(montant);
        return usager;
    }

    public static bool operator ==(Usager? a, Usager? b)
    {
        if (ReferenceEquals(a, b)) return true;
        if (a is null || b is null) return false;
        return string.Equals(a.Id, b.Id, StringComparison.OrdinalIgnoreCase);
    }

    public static bool operator !=(Usager? a, Usager? b) => !(a == b);

    public override bool Equals(object? obj)
    {
        if (obj is Usager autre)
            return string.Equals(Id, autre.Id, StringComparison.OrdinalIgnoreCase);
        return false;
    }

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Id);

    #endregion

    public override string ToString()
    {
        return $"[{Profil}] {Id} - {NomComplet} ({Courriel}) | Solde: {Solde:C2} | Trajets: {HistoriqueTrajetIds.Count}";
    }
}
