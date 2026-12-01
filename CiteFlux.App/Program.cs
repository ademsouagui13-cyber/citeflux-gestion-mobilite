using CiteFlux.Core.Data;
using CiteFlux.Core.Demo;
using CiteFlux.Core.Events;
using CiteFlux.Core.Exceptions;
using CiteFlux.Core.Models;
using CiteFlux.Core.Services;
using CiteFlux.Core.Strategies;

namespace CiteFlux.App;

internal class Program
{
    private static IDataStore _dataStore = null!;
    private static GestionnaireParc _parc = null!;
    private static GestionnaireTrajets _trajets = null!;
    private static ConsoleNotificationService _consoleNotifier = null!;
    private static JournalAuditService _journalAudit = null!;

    private static void Main(string[] args)
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        InitialiserSysteme();

        // Support d'exécution directe du scénario pour notation automatisée ou démonstration rapide
        if (args.Length > 0 && args.Any(a => a.Equals("--demo", StringComparison.OrdinalIgnoreCase) || a.Equals("-d", StringComparison.OrdinalIgnoreCase)))
        {
            LancerDemoAutomatique();
            return;
        }

        bool continuer = true;
        while (continuer)
        {
            try
            {
                AfficherMenuPrincipal();
                Console.Write("\nVotre choix : ");
                string? saisie = Console.ReadLine()?.Trim();

                if (string.IsNullOrEmpty(saisie) && Console.IsInputRedirected)
                {
                    break;
                }

                switch (saisie)
                {
                    case "1":
                        AfficherEtatReseau();
                        break;
                    case "2":
                        MenuGestionUsagers();
                        break;
                    case "3":
                        MenuGestionParcEtStations();
                        break;
                    case "4":
                        MenuRecherchesMultiCriteres();
                        break;
                    case "5":
                        DemarrerEmprunt();
                        break;
                    case "6":
                        TerminerDepot();
                        break;
                    case "7":
                        AfficherReleveUsager();
                        break;
                    case "8":
                        ChangerStrategieTarifaire();
                        break;
                    case "9":
                        MenuPersistance();
                        break;
                    case "10":
                        LancerDemoAutomatique();
                        break;
                    case "0":
                        continuer = false;
                        AfficherAuRevoir();
                        break;
                    default:
                        AfficherMessageAvertissement("Option invalide. Veuillez saisir un nombre du menu.");
                        break;
                }
            }
            catch (CiteFluxException ex)
            {
                AfficherMessageErreur($"[Erreur Métier CitéFlux] {ex.Message}");
            }
            catch (Exception ex)
            {
                AfficherMessageErreur($"[Erreur Inattendue] {ex.Message}");
            }

            if (continuer && !Console.IsInputRedirected)
            {
                AttendreConfirmation();
            }
        }
    }

    private static void SafeClear()
    {
        if (!Console.IsInputRedirected && !Console.IsOutputRedirected)
        {
            try { Console.Clear(); } catch { }
        }
    }

    private static void AttendreConfirmation()
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.WriteLine("\nAppuyez sur Entrée pour revenir au menu principal...");
        Console.ResetColor();
        Console.ReadLine();
    }

    private static void InitialiserSysteme()
    {
        string cheminData = Path.Combine(AppContext.BaseDirectory, "donnees_citeflux");
        _dataStore = new CiteFluxDataStore(modeFichier: true, repertoire: cheminData);
        _parc = new GestionnaireParc(_dataStore);
        _trajets = new GestionnaireTrajets(_dataStore, new TarificationParMinute());

        _consoleNotifier = new ConsoleNotificationService();
        _journalAudit = new JournalAuditService(Path.Combine(AppContext.BaseDirectory, "journal_citeflux.log"));

        // Liaison des événements aux observateurs
        _trajets.TrajetTermine += _consoleNotifier.OnTrajetTermine;
        _trajets.TrajetTermine += _journalAudit.OnTrajetTermine;

        _trajets.AutonomieFaibleDetectee += _consoleNotifier.OnAutonomieFaible;
        _trajets.AutonomieFaibleDetectee += _journalAudit.OnAutonomieFaible;

        _trajets.TentativeStationPleine += _consoleNotifier.OnTentativeStationPleine;
        _trajets.TentativeStationPleine += _journalAudit.OnTentativeStationPleine;

        // Si le datastore est vide, charger le jeu de données d'exemple
        if (_dataStore.Stations.Count() == 0)
        {
            DonneesInitiales.ChargerDonnees(_dataStore);
        }
    }

    private static void AfficherMenuPrincipal()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine(@"
╔══════════════════════════════════════════════════════════════════════════════╗
║                    CITÉFLUX - GESTION DE MOBILITÉ CAMPUS                     ║
║              Collège La Cité • POO en C# (IFM30739) • Évaluation UA3         ║
╚══════════════════════════════════════════════════════════════════════════════╝");
        Console.ResetColor();

        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($" [Règle tarifaire active : {_trajets.StrategieTarificationActuelle.Nom}]");
        Console.WriteLine($" [Mode de stockage       : {(_dataStore.EstPersistant ? "Persistant (JSON)" : "Mémoire vive")}]");
        Console.ResetColor();

        Console.WriteLine("\n--- MENU PRINCIPAL ---");
        Console.WriteLine(" 1.  Afficher le parc et les stations (Vue synthétique)");
        Console.WriteLine(" 2.  Gestion des usagers (Consulter, Inscrire, Créditer)");
        Console.WriteLine(" 3.  Gestion du parc (Ajouter un véhicule, Ajouter une station, Recharger)");
        Console.WriteLine(" 4.  Recherches multi-critères & Tri par autonomie");
        Console.WriteLine(" 5.  Démarrer un trajet (Emprunt d'un véhicule)");
        Console.WriteLine(" 6.  Terminer un trajet (Dépôt, Facturation, Alertes)");
        Console.WriteLine(" 7.  Relevé de facturation usager (Surcharge d'opérateur +)");
        Console.WriteLine(" 8.  Changer la règle de tarification (Pattern Strategy)");
        Console.WriteLine(" 9.  Sauvegarde et rechargement des données (Persistance JSON / Mémoire)");
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(" 10. LANCER LE SCÉNARIO DE DÉMONSTRATION COMPLET (Auto-validation UA3)");
        Console.ResetColor();
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(" 0.  Quitter l'application");
        Console.ResetColor();
    }

    private static void AfficherEtatReseau()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== ÉTAT GÉNÉRAL DU RÉSEAU CITÉFLUX ===");
        Console.ResetColor();

        Console.WriteLine("\n--- STATIONS D'ACCUEIL ---");
        foreach (var s in _parc.ObtenirToutesLesStations())
        {
            string statut = s.EstPleine ? " [PLEINE - DÉPÔT REFUSÉ]" : $" ({s.PlacesRestantes} places dispo)";
            Console.WriteLine($" • [{s.Id}] {s.Nom,-35} | {s.NombreVehiculesPresents}/{s.CapaciteMax} places{statut}");
        }

        Console.WriteLine("\n--- VÉHICULES DU PARC ---");
        foreach (var v in _parc.ObtenirTousLesVehicules())
        {
            string loc = v.StationActuelleId != null ? $"Station {v.StationActuelleId}" : "En trajet";
            string energie = v.EstElectrique ? $"{v.NiveauBatteriePourcent:F0}% ({v.AutonomieKm:F1} km)" : "Mécanique";
            Console.WriteLine($" • [{v.Id}] {v.Modele,-30} | {v.Type,-12} | État: {v.Etat,-11} | Énergie: {energie,-14} | {loc}");
        }
    }

    private static void MenuGestionUsagers()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== GESTION DES USAGERS ===");
        Console.ResetColor();

        Console.WriteLine("1. Lister tous les usagers");
        Console.WriteLine("2. Inscrire un usager occasionnel");
        Console.WriteLine("3. Inscrire un usager abonné (Mensuel / Annuel / Étudiant)");
        Console.WriteLine("4. Créditer le solde d'un usager");
        Console.Write("\nVotre choix : ");
        string? choix = Console.ReadLine()?.Trim();

        switch (choix)
        {
            case "1":
                Console.WriteLine("\nListe des usagers enregistrés :");
                foreach (var u in _parc.ObtenirTousLesUsagers())
                {
                    Console.WriteLine($" • {u}");
                }
                break;

            case "2":
                Console.Write("Identifiant (ex: USG-05) : ");
                string idOcc = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Nom de famille : ");
                string nomOcc = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Prénom : ");
                string prenomOcc = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Courriel : ");
                string courrielOcc = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Solde initial ($) [défaut: 10.00] : ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal soldeOcc)) soldeOcc = 10.0m;

                var usgOcc = new UsagerOccasionnel(idOcc, nomOcc, prenomOcc, courrielOcc, soldeOcc);
                _parc.EnregistrerUsager(usgOcc);
                AfficherMessageSucces($"Usager occasionnel '{usgOcc.NomComplet}' enregistré avec succès !");
                break;

            case "3":
                Console.Write("Identifiant (ex: USG-06) : ");
                string idAbo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Nom de famille : ");
                string nomAbo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Prénom : ");
                string prenomAbo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Courriel : ");
                string courrielAbo = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Numéro de carte abonné : ");
                string noAbo = Console.ReadLine()?.Trim() ?? $"ABO-{DateTime.Now:yyyyMMdd}";
                Console.Write("Formule (1: Mensuel, 2: Annuel, 3: Étudiant) : ");
                string f = Console.ReadLine()?.Trim() ?? "3";
                TypeAbonnement typeAbo = f switch
                {
                    "1" => TypeAbonnement.Mensuel,
                    "2" => TypeAbonnement.Annuel,
                    _ => TypeAbonnement.Etudiant
                };
                Console.Write("Solde initial ($) [défaut: 20.00] : ");
                if (!decimal.TryParse(Console.ReadLine(), out decimal soldeAbo)) soldeAbo = 20.0m;

                var usgAbo = new UsagerAbonne(idAbo, nomAbo, prenomAbo, courrielAbo, noAbo, typeAbo, soldeAbo);
                _parc.EnregistrerUsager(usgAbo);
                AfficherMessageSucces($"Usager abonné ({typeAbo}) '{usgAbo.NomComplet}' enregistré avec succès !");
                break;

            case "4":
                Console.Write("Identifiant de l'usager à créditer : ");
                string idCredit = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Montant à créditer ($) : ");
                if (decimal.TryParse(Console.ReadLine(), out decimal montantCredit) && montantCredit > 0)
                {
                    _parc.CrediterUsager(idCredit, montantCredit);
                    var uMod = _parc.ObtenirUsager(idCredit);
                    AfficherMessageSucces($"Solde crédité avec succès ! Nouveau solde de {uMod.NomComplet} : {uMod.Solde:C2}");
                }
                else
                {
                    AfficherMessageAvertissement("Montant invalide.");
                }
                break;
        }
    }

    private static void MenuGestionParcEtStations()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== GESTION DU PARC ET DES STATIONS ===");
        Console.ResetColor();

        Console.WriteLine("1. Enregistrer un nouveau véhicule (Vélo / Trottinette / Voiture)");
        Console.WriteLine("2. Enregistrer une nouvelle station");
        Console.WriteLine("3. Recharger un véhicule électrique");
        Console.Write("\nVotre choix : ");
        string? choix = Console.ReadLine()?.Trim();

        switch (choix)
        {
            case "1":
                Console.WriteLine("\nType de véhicule :");
                Console.WriteLine("1. Vélo");
                Console.WriteLine("2. Trottinette");
                Console.WriteLine("3. Voiture de campus");
                Console.Write("Choix : ");
                string? typeV = Console.ReadLine()?.Trim();

                Console.Write("ID Véhicule (ex: VEL-99) : ");
                string id = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Modèle : ");
                string modele = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Station de rattachement (ex: ST-A, ST-B, ST-C, ST-H) : ");
                string stationId = Console.ReadLine()?.Trim() ?? "";

                Vehicule vehicule = typeV switch
                {
                    "1" => new Velo(id, modele, tarifMinute: 0.20m, tarifKm: 0.25m, estElectrique: true, stationId: stationId),
                    "2" => new Trottinette(id, modele, tarifMinute: 0.28m, tarifKm: 0.22m, niveauBatterie: 100.0, stationId: stationId),
                    "3" => new VoitureCampus(id, modele, tarifMinute: 0.50m, tarifKm: 0.40m, places: 2, stationId: stationId),
                    _ => throw new ArgumentException("Type de véhicule non reconnu.")
                };

                _parc.EnregistrerVehicule(vehicule);
                AfficherMessageSucces($"Véhicule '{vehicule.Modele}' enregistré et assigné à {stationId} !");
                break;

            case "2":
                Console.Write("ID Station (ex: ST-05) : ");
                string idSt = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Nom de la station : ");
                string nomSt = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Adresse : ");
                string adrSt = Console.ReadLine()?.Trim() ?? "";
                Console.Write("Capacité maximale : ");
                int.TryParse(Console.ReadLine(), out int capMax);
                if (capMax <= 0) capMax = 5;

                var station = new Station(idSt, nomSt, adrSt, capMax, accepteVoitures: true);
                _parc.EnregistrerStation(station);
                AfficherMessageSucces($"Station '{station.Nom}' créée avec une capacité de {station.CapaciteMax} places !");
                break;

            case "3":
                Console.Write("ID du véhicule à recharger : ");
                string idRecharge = Console.ReadLine()?.Trim() ?? "";
                _parc.RechargerVehicule(idRecharge, pourcent: 100);
                var vRec = _parc.ObtenirVehicule(idRecharge);
                AfficherMessageSucces($"Véhicule {vRec.Modele} rechargé à 100% (Autonomie: {vRec.AutonomieKm:F1} km) !");
                break;
        }
    }

    private static void MenuRecherchesMultiCriteres()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== RECHERCHES MULTI-CRITÈRES & COMPARAISON MÉTIER (LINQ / LAMBDAS) ===");
        Console.ResetColor();

        Console.WriteLine("1. Rechercher des véhicules disponibles par autonomie (Tri métier IComparable & > / <)");
        Console.WriteLine("2. Filtrer les véhicules par type et station");
        Console.WriteLine("3. Filtrer les stations avec places libres uniquement");
        Console.Write("\nVotre choix : ");
        string? choix = Console.ReadLine()?.Trim();

        switch (choix)
        {
            case "1":
                Console.WriteLine("\nClassement des véhicules disponibles selon l'autonomie restante (du plus au moins autonome) :");
                var tries = _parc.ObtenirVehiculesDisponiblesTriesParAutonomie();
                foreach (var v in tries)
                {
                    Console.WriteLine($" • {v.Modele,-30} | {v.Type,-12} | Autonomie: {v.AutonomieKm,5:F1} km | Station: {v.StationActuelleId}");
                }
                break;

            case "2":
                Console.Write("Type (1: Velo, 2: Trottinette, 3: Voiture, [Entrée pour Tous]) : ");
                string? sType = Console.ReadLine()?.Trim();
                TypeVehicule? typeV = sType switch
                {
                    "1" => TypeVehicule.Velo,
                    "2" => TypeVehicule.Trottinette,
                    "3" => TypeVehicule.VoitureCampus,
                    _ => null
                };

                Console.Write("ID Station (ex: ST-A, [Entrée pour Toutes]) : ");
                string? stId = Console.ReadLine()?.Trim();
                if (string.IsNullOrWhiteSpace(stId)) stId = null;

                var resultats = _parc.RechercherVehicules(type: typeV, stationId: stId);
                Console.WriteLine($"\n{resultats.Count()} véhicule(s) trouvé(s) :");
                foreach (var v in resultats)
                {
                    Console.WriteLine($" • {v}");
                }
                break;

            case "3":
                var stationsLibres = _parc.RechercherStations(uniquementAvecPlacesLibres: true);
                Console.WriteLine("\nStations disposant de places libres :");
                foreach (var s in stationsLibres)
                {
                    Console.WriteLine($" • {s.Nom,-35} | {s.PlacesRestantes} place(s) libre(s) sur {s.CapaciteMax}");
                }
                break;
        }
    }

    private static void DemarrerEmprunt()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== DÉMARRER UN TRAJET (EMPRUNT) ===");
        Console.ResetColor();

        Console.Write("Identifiant de l'usager (ex: USG-01) : ");
        string usagerId = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Identifiant du véhicule (ex: VEL-01, TRT-01, VOI-01) : ");
        string vehiculeId = Console.ReadLine()?.Trim() ?? "";

        var trajet = _trajets.DemarrerTrajet(usagerId, vehiculeId);
        AfficherMessageSucces($"Trajet démarré avec succès ! Numéro de trajet : {trajet.Id}");
        Console.WriteLine($"Départ de la station {trajet.StationDepartId} à {trajet.DateHeureDepart:g}.");
    }

    private static void TerminerDepot()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== TERMINER UN TRAJET (DÉPÔT EN STATION) ===");
        Console.ResetColor();

        Console.Write("Numéro de trajet en cours : ");
        string trajetId = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Station d'arrivée (ex: ST-A, ST-B, ST-H) : ");
        string stationId = Console.ReadLine()?.Trim() ?? "";

        Console.Write("Distance estimée parcourue (km) : ");
        if (!double.TryParse(Console.ReadLine(), out double distanceKm) || distanceKm <= 0)
        {
            distanceKm = 5.0;
        }

        Console.Write("Durée du trajet (minutes) [0 pour automatique] : ");
        double.TryParse(Console.ReadLine(), out double minutes);
        DateTime? dateArrivee = minutes > 0 ? DateTime.Now.AddMinutes(minutes) : null;

        var trajetTermine = _trajets.TerminerTrajet(trajetId, stationId, distanceKm, dateArrivee);
        AfficherMessageSucces($"Dépôt validé ! Facturation : {trajetTermine.CoutTotal:C2} pour {trajetTermine.DistanceKm:F1} km ({trajetTermine.DureeMinutes:F0} min).");
    }

    private static void AfficherReleveUsager()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== RELEVÉ DE FACTURATION ET CUMUL DE TRAJETS (OPÉRATEUR +) ===");
        Console.ResetColor();

        Console.Write("Identifiant de l'usager (ex: USG-01) : ");
        string usagerId = Console.ReadLine()?.Trim() ?? "";

        var usager = _parc.ObtenirUsager(usagerId);
        Console.WriteLine($"\nUsager : {usager.NomComplet} ({usager.Profil}) | Solde actuel : {usager.Solde:C2}");

        var trajets = _parc.RechercherTrajets(usagerId: usagerId).ToList();
        Console.WriteLine($"Nombre total de trajets dans l'historique : {trajets.Count}");
        foreach (var t in trajets)
        {
            Console.WriteLine($" • {t}");
        }

        var sommaire = _parc.CalculerReleveUsager(usagerId);
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n--> SYNTHÈSE GLOBALE CUMULÉE (Via opérateur +) :");
        Console.WriteLine($"    {sommaire}");
        Console.ResetColor();
    }

    private static void ChangerStrategieTarifaire()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== SÉLECTION DE LA RÈGLE DE TARIFICATION (PATTERN STRATEGY) ===");
        Console.ResetColor();

        Console.WriteLine($"Règle actuelle : {_trajets.StrategieTarificationActuelle.Nom}");
        Console.WriteLine($"Description    : {_trajets.StrategieTarificationActuelle.Description}\n");

        Console.WriteLine("Choisir une nouvelle stratégie de facturation :");
        Console.WriteLine("1. Tarification à la minute");
        Console.WriteLine("2. Tarification au kilomètre (avec prise en charge)");
        Console.WriteLine("3. Tarification mixte (Temps & Distance)");
        Console.WriteLine("4. Forfait Campus Privilège (Gratuité abonnés 30 min)");
        Console.Write("\nVotre choix : ");
        string? choix = Console.ReadLine()?.Trim();

        ITarificationStrategy nouvelle = choix switch
        {
            "1" => new TarificationParMinute(),
            "2" => new TarificationParKilometre(),
            "3" => new TarificationMixte(),
            "4" => new TarificationForfaitAbonne(),
            _ => throw new ArgumentException("Choix de stratégie non reconnu.")
        };

        _trajets.ChangerStrategieTarif(nouvelle);
        AfficherMessageSucces($"Stratégie mise à jour avec succès : {nouvelle.Nom} !");
    }

    private static void MenuPersistance()
    {
        SafeClear();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("=== PERSISTANCE DES DONNÉES (JSON / MÉMOIRE) ===");
        Console.ResetColor();

        Console.WriteLine("1. Sauvegarder l'état actuel dans les fichiers JSON");
        Console.WriteLine("2. Recharger l'état depuis les fichiers JSON");
        Console.WriteLine("3. Réinitialiser la base avec le jeu d'essai campus");
        Console.Write("\nVotre choix : ");
        string? choix = Console.ReadLine()?.Trim();

        switch (choix)
        {
            case "1":
                _dataStore.Sauvegarder();
                AfficherMessageSucces("Données sauvegardées avec succès dans les fichiers JSON !");
                break;
            case "2":
                _dataStore.Recharger();
                AfficherMessageSucces("Données rechargées avec succès depuis le stockage JSON !");
                break;
            case "3":
                DonneesInitiales.ChargerDonnees(_dataStore);
                AfficherMessageSucces("Jeu d'essai du campus réinitialisé avec succès !");
                break;
        }
    }

    private static void LancerDemoAutomatique()
    {
        var demo = new ScenarioDemonstration(_dataStore);
        demo.ExecuterScenario();
    }

    private static void AfficherAuRevoir()
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("\nMerci d'avoir utilisé CitéFlux. Bonne fin de journée !");
        Console.ResetColor();
    }

    private static void AfficherMessageSucces(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine($"\n[SUCCÈS] {msg}");
        Console.ResetColor();
    }

    private static void AfficherMessageAvertissement(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine($"\n[AVERTISSEMENT] {msg}");
        Console.ResetColor();
    }

    private static void AfficherMessageErreur(string msg)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine($"\n{msg}");
        Console.ResetColor();
    }
}
