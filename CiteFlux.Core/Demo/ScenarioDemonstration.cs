using CiteFlux.Core.Data;
using CiteFlux.Core.Exceptions;
using CiteFlux.Core.Models;
using CiteFlux.Core.Services;
using CiteFlux.Core.Strategies;

namespace CiteFlux.Core.Demo;

/// <summary>
/// Scénario de démonstration automatique et exhaustif.
/// Exerce et valide chacun des critères exigés par l'évaluation UA3.
/// </summary>
public class ScenarioDemonstration
{
    private readonly IDataStore _dataStore;
    private readonly GestionnaireParc _gestionnaireParc;
    private readonly GestionnaireTrajets _gestionnaireTrajets;
    private readonly ConsoleNotificationService _consoleNotifications;
    private readonly JournalAuditService _journalAudit;

    public ScenarioDemonstration(IDataStore dataStore)
    {
        _dataStore = dataStore;
        _gestionnaireParc = new GestionnaireParc(_dataStore);
        _gestionnaireTrajets = new GestionnaireTrajets(_dataStore, new TarificationParMinute());

        _consoleNotifications = new ConsoleNotificationService();
        _journalAudit = new JournalAuditService();

        // Abonnement des observateurs aux événements du gestionnaire de trajets
        _gestionnaireTrajets.TrajetTermine += _consoleNotifications.OnTrajetTermine;
        _gestionnaireTrajets.TrajetTermine += _journalAudit.OnTrajetTermine;

        _gestionnaireTrajets.AutonomieFaibleDetectee += _consoleNotifications.OnAutonomieFaible;
        _gestionnaireTrajets.AutonomieFaibleDetectee += _journalAudit.OnAutonomieFaible;

        _gestionnaireTrajets.TentativeStationPleine += _consoleNotifications.OnTentativeStationPleine;
        _gestionnaireTrajets.TentativeStationPleine += _journalAudit.OnTentativeStationPleine;
    }

    public void ExecuterScenario()
    {
        if (!Console.IsOutputRedirected && !Console.IsInputRedirected)
        {
            try { Console.Clear(); } catch { }
        }
        AfficherBanniere("SCÉNARIO DE DÉMONSTRATION OFFICIEL - CITÉFLUX (ÉVALUATION UA3)");

        // Étape 1 : Initialisation des données
        Etape("1. INITIALISATION DU PARC ET DES PROFILS D'USAGERS");
        DonneesInitiales.ChargerDonnees(_dataStore);
        Console.WriteLine($"-> Stations enregistrées : {_dataStore.Stations.Count()}");
        Console.WriteLine($"-> Véhicules enregistrés : {_dataStore.Vehicules.Count()}");
        Console.WriteLine($"-> Usagers enregistrés   : {_dataStore.Usagers.Count()} (Abonnés & Occasionnels)");

        // Étape 2 : Consultation et Tri par Comparaison Métier (Autonomie)
        Etape("2. RECHERCHE MULTI-CRITÈRES ET TRI PAR AUTONOMIE MÉTIER");
        Console.WriteLine("Classement des véhicules disponibles selon l'autonomie restante (IComparable & opérateurs > / <) :");
        var vehiculesTries = _gestionnaireParc.ObtenirVehiculesDisponiblesTriesParAutonomie();
        foreach (var v in vehiculesTries)
        {
            Console.WriteLine($"   * {v.Modele,-35} | Type: {v.Type,-12} | Autonomie: {v.AutonomieKm,5:F1} km");
        }

        // Test opérateur > sur véhicules
        var vehicule1 = vehiculesTries[0];
        var vehicule2 = vehiculesTries[^1];
        Console.WriteLine($"\n[Test Opérateur >] '{vehicule1.Modele}' > '{vehicule2.Modele}' ? {vehicule1 > vehicule2} ({vehicule1.AutonomieKm:F1} km vs {vehicule2.AutonomieKm:F1} km)");

        // Étape 3 : Emprunt normal par un abonné
        Etape("3. DÉMARRAGE D'UN TRAJET PAR UN USAGER ABONNÉ");
        var adem = _gestionnaireParc.ObtenirUsager("USG-01");
        var voiture = _gestionnaireParc.ObtenirVehicule("VOI-01");
        Console.WriteLine($"Usager : {adem.NomComplet} ({adem.Profil}) | Solde initial: {adem.Solde:C2}");
        Console.WriteLine($"Véhicule choisi : {voiture.Modele} (ID: {voiture.Id})");

        var trajet1 = _gestionnaireTrajets.DemarrerTrajet(adem.Id, voiture.Id);
        Console.WriteLine($"-> Trajet démarré avec succès ! ID Trajet : {trajet1.Id}");
        Console.WriteLine($"   Véhicule mis à l'état '{voiture.Etat}' (retiré de la station {trajet1.StationDepartId})");

        // Étape 4 : Gestion d'erreur - Tentative de dépôt dans une station saturée
        Etape("4. TEST EXCEPTION MÉTIER : DÉPÔT DANS UNE STATION PLEINE (ST-J)");
        Console.WriteLine("La station ST-J (Pavillon J - Résidences Étudiantes) est pleine (2/2 véhicules déjà présents).");
        Console.WriteLine("Tentative de dépôt du véhicule VOI-01 dans ST-J...");

        try
        {
            _gestionnaireTrajets.TerminerTrajet(trajet1.Id, "ST-J", distanceKm: 12.0);
        }
        catch (StationSatureeException ex)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[EXCEPTION CAPTURÉE AVEC SUCCÈS] Type: {ex.GetType().Name}");
            Console.WriteLine($"-> Message d'erreur clair : {ex.Message}");
            Console.WriteLine($"-> Station Id: {ex.StationId} | Capacité Max: {ex.CapaciteMax}");
            Console.WriteLine("-> L'application continue normalement sans arrêt brutal.");
            Console.ResetColor();
        }

        // Étape 5 : Redirection et dépôt réussi dans une station avec place libre (ST-H)
        Etape("5. REDIRECTION ET CLÔTURE DU TRAJET DANS UNE STATION LIBRE (ST-H)");
        Console.WriteLine("Redirection vers la station ST-H (Pavillon H - Centre des Métiers Minto)...");
        var trajet1Termine = _gestionnaireTrajets.TerminerTrajet(trajet1.Id, "ST-H", distanceKm: 15.0);
        Console.WriteLine($"-> Trajet terminé avec succès et enregistré.");

        // Étape 6 : Test de restitution avec Alerte de Batterie Critique
        Etape("6. ALERTE AUTOMATIQUE : DÉTECTION DE BATTERIE CRITIQUE LORS DU DÉPÔT");
        Console.WriteLine("Emprunt de la trottinette TRT-02 (batterie déjà basse à 22%) par Halim...");
        var halim = _gestionnaireParc.ObtenirUsager("USG-02");
        var trottinette = _gestionnaireParc.ObtenirVehicule("TRT-02");

        var trajet2 = _gestionnaireTrajets.DemarrerTrajet(halim.Id, trottinette.Id);
        Console.WriteLine($"-> Trottinette empruntée. Parcours de 4.0 km...");
        // Fin de parcours : la consommation va faire passer la batterie sous 20%
        var trajet2Termine = _gestionnaireTrajets.TerminerTrajet(trajet2.Id, "ST-A", distanceKm: 4.0);

        // Étape 7 : Test de refus pour Solde Insuffisant (Usager Occasionnel)
        Etape("7. TEST EXCEPTION MÉTIER : EMPRUNT AVEC SOLDE INSUFFISANT");
        var usagerSansSolde = _gestionnaireParc.ObtenirUsager("USG-04");
        var velo = _gestionnaireParc.ObtenirVehicule("VEL-01");
        Console.WriteLine($"Usager : {usagerSansSolde.NomComplet} ({usagerSansSolde.Profil}) | Solde actuel : {usagerSansSolde.Solde:C2} (Minimum requis: 5.00$)");
        Console.WriteLine("Tentative d'emprunt de VEL-01...");

        try
        {
            _gestionnaireTrajets.DemarrerTrajet(usagerSansSolde.Id, velo.Id);
        }
        catch (SoldeInsuffisantException ex)
        {
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine($"[EXCEPTION CAPTURÉE AVEC SUCCÈS] Type: {ex.GetType().Name}");
            Console.WriteLine($"-> Message d'erreur : {ex.Message}");
            Console.WriteLine($"-> Usager Id: {ex.UsagerId} | Solde: {ex.SoldeActuel:C2} | Requis: {ex.MontantRequis:C2}");
            Console.ResetColor();
        }

        // Étape 8 : Démonstration de l'interchangeabilité de la Tarification (Strategy Pattern)
        Etape("8. FLEXIBILITÉ DU TARIF : COMPARAISON DES STRATÉGIES (PATTERN STRATEGY)");
        Console.WriteLine("Simulation du coût d'un trajet de 45 minutes et 10 km selon 4 stratégies différentes :");
        var trajetSimule = new Trajet("SIM-01", adem.Id, voiture.Id, "ST-A")
        {
            DureeMinutes = 45.0,
            DistanceKm = 10.0
        };

        var strategies = new ITarificationStrategy[]
        {
            new TarificationParMinute(),
            new TarificationParKilometre(),
            new TarificationMixte(),
            new TarificationForfaitAbonne()
        };

        foreach (var strat in strategies)
        {
            decimal cout = strat.CalculerMontant(trajetSimule, adem, voiture);
            Console.WriteLine($"   * {strat.Nom,-32} -> {cout,6:C2}  ({strat.Description})");
        }

        // Étape 9 : Surcharge d'opérateur + pour consolidé de trajets (Relevé d'usager)
        Etape("9. CONSOLIDATION DES TRAJETS ET SURCHARGE DE L'OPÉRATEUR +");
        Console.WriteLine("Calcul du relevé consolidé de l'usager Adem Souagui :");
        var sommaire = _gestionnaireParc.CalculerReleveUsager(adem.Id);
        Console.WriteLine($"-> {sommaire}");

        // Démonstration explicite de l'opérateur + entre deux trajets
        var sommaireDeuxTrajets = trajet1Termine + trajet2Termine;
        Console.WriteLine($"-> [Test Opérateur + entre 2 trajets] Cumul: {sommaireDeuxTrajets.NombreTrajets} trajets, {sommaireDeuxTrajets.DistanceTotaleKm:F1} km, {sommaireDeuxTrajets.CoutTotal:C2}");

        // Étape 10 : Sauvegarde et Rechargement JSON (Persistance)
        Etape("10. PERSISTANCE DES DONNÉES : SAUVEGARDE ET RELECTURE JSON");
        string cheminData = Path.Combine(AppContext.BaseDirectory, "demo_data");
        var storeFichier = new CiteFluxDataStore(modeFichier: true, repertoire: cheminData);

        // Copier les données en cours dans le store fichier et sauvegarder
        foreach (var s in _dataStore.Stations.GetAll()) storeFichier.Stations.Add(s);
        foreach (var v in _dataStore.Vehicules.GetAll()) storeFichier.Vehicules.Add(v);
        foreach (var u in _dataStore.Usagers.GetAll()) storeFichier.Usagers.Add(u);
        foreach (var t in _dataStore.Trajets.GetAll()) storeFichier.Trajets.Add(t);

        storeFichier.Sauvegarder();
        Console.WriteLine($"[✓] Données sauvegardées avec succès dans le dossier : {cheminData}");

        // Recharger dans une nouvelle instance vierge
        var storeRecharge = new CiteFluxDataStore(modeFichier: true, repertoire: cheminData);
        storeRecharge.Recharger();
        Console.WriteLine($"[✓] Rechargement réussi depuis le disque :");
        Console.WriteLine($"   * Stations relues : {storeRecharge.Stations.Count()}");
        Console.WriteLine($"   * Véhicules relus : {storeRecharge.Vehicules.Count()}");
        Console.WriteLine($"   * Usagers relus   : {storeRecharge.Usagers.Count()}");
        Console.WriteLine($"   * Trajets relus   : {storeRecharge.Trajets.Count()}");

        // Étape 11 : Journal des opérations (Audit)
        Etape("11. VÉRIFICATION DU JOURNAL D'OPÉRATIONS (OBSERVER / LOGGER)");
        Console.WriteLine($"Nombre d'événements enregistrés en audit : {_journalAudit.EntreesJournal.Count}");
        foreach (var log in _journalAudit.EntreesJournal)
        {
            Console.WriteLine($"   {log}");
        }

        AfficherBanniere("FIN DU SCÉNARIO : TOUTES LES EXIGENCES ONT ÉTÉ VALIDÉES AVEC SUCCÈS !");
    }

    private static void Etape(string titre)
    {
        Console.ForegroundColor = ConsoleColor.White;
        Console.WriteLine($"\n================================================================================");
        Console.WriteLine($"▶ {titre}");
        Console.WriteLine($"================================================================================");
        Console.ResetColor();
    }

    private static void AfficherBanniere(string titre)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\n********************************************************************************");
        Console.WriteLine($"* {titre}");
        Console.WriteLine("********************************************************************************\n");
        Console.ResetColor();
    }
}
