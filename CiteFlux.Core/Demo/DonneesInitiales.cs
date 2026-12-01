using CiteFlux.Core.Data;
using CiteFlux.Core.Models;

namespace CiteFlux.Core.Demo;

/// <summary>
/// Jeu de données initiales configuré pour le campus du Collège La Cité à Ottawa (Pavillons A, B, C, H).
/// </summary>
public static class DonneesInitiales
{
    public static void ChargerDonnees(IDataStore store)
    {
        store.Reinitialiser();

        // 1. Stations réparties sur les pavillons du campus de La Cité (Pavillons A à J)
        var stA = new Station("ST-A", "Pavillon A - Administration & Accueil", "801 Promenade de l'Aviation, Ottawa", capaciteMax: 6, accepteVoitures: true);
        var stC = new Station("ST-C", "Pavillon C - Technologies & Informatique", "Carrefour Numérique & Labos", capaciteMax: 6, accepteVoitures: false); // Vélos & trottinettes uniquement
        var stE = new Station("ST-E", "Pavillon E - Sciences de la Santé", "Promenade de l'Aviation (Aile Est)", capaciteMax: 4, accepteVoitures: true);
        var stH = new Station("ST-H", "Pavillon H - Centre des Métiers Minto", "Avenue des Métiers (Grand Transit)", capaciteMax: 8, accepteVoitures: true);
        var stJ = new Station("ST-J", "Pavillon J - Résidences Étudiantes", "Promenade de l'Aviation (Résidences)", capaciteMax: 2, accepteVoitures: true); // Capacité 2 pour simuler la saturation

        store.Stations.Add(stA);
        store.Stations.Add(stC);
        store.Stations.Add(stE);
        store.Stations.Add(stH);
        store.Stations.Add(stJ);

        // 2. Véhicules partagés du campus (Vélos, Trottinettes, Voitures de campus)
        // Vélos
        var v1 = new Velo("VEL-01", "Vélo Urbain Campus La Cité", tarifMinute: 0.15m, tarifKm: 0.20m, estElectrique: false, stationId: "ST-A");
        var v2 = new Velo("VEL-02", "Vélo Électrique Giant Campus", tarifMinute: 0.25m, tarifKm: 0.30m, estElectrique: true, stationId: "ST-A");
        
        // Trottinettes électriques
        var t1 = new Trottinette("TRT-01", "Trottinette Segway Ninebot Max", tarifMinute: 0.30m, tarifKm: 0.25m, niveauBatterie: 95.0, stationId: "ST-J");
        var t2 = new Trottinette("TRT-02", "Trottinette Xiaomi Pro 4", tarifMinute: 0.28m, tarifKm: 0.22m, niveauBatterie: 22.0, stationId: "ST-J"); // Prête pour le test de batterie critique (< 20%)

        // Voitures électriques de liaison campus
        var c1 = new VoitureCampus("VOI-01", "Citroën Ami Éco-Campus", tarifMinute: 0.50m, tarifKm: 0.40m, places: 2, immatriculation: "CITE-001", niveauBatterie: 85.0, stationId: "ST-A");
        var c2 = new VoitureCampus("VOI-02", "Navette Électrique 4 Places", tarifMinute: 0.75m, tarifKm: 0.55m, places: 4, immatriculation: "CITE-002", niveauBatterie: 100.0, stationId: "ST-H");

        store.Vehicules.Add(v1);
        store.Vehicules.Add(v2);
        store.Vehicules.Add(t1);
        store.Vehicules.Add(t2);
        store.Vehicules.Add(c1);
        store.Vehicules.Add(c2);

        // Positionnement initial dans les stations
        stA.AccueillirVehicule(v1.Id);
        stA.AccueillirVehicule(v2.Id);
        stA.AccueillirVehicule(c1.Id);

        // ST-J (Pavillon J - Résidences) est saturée à 2/2 places pour tester le refus de dépôt
        stJ.AccueillirVehicule(t1.Id);
        stJ.AccueillirVehicule(t2.Id);

        stH.AccueillirVehicule(c2.Id);

        // 3. Comptes Usagers de l'équipe et compte de test
        var u1 = new UsagerAbonne("USG-01", "Souagui", "Adem", "2754622@collegelacite.ca", "ABO-2754622", TypeAbonnement.Etudiant, soldeInitial: 25.00m);
        var u2 = new UsagerAbonne("USG-02", "Hallil", "Halim", "2757539@collegelacite.ca", "ABO-2757539", TypeAbonnement.Etudiant, soldeInitial: 20.00m);
        var u3 = new UsagerAbonne("USG-03", "Oussellam", "Kenza", "2753367@collegelacite.ca", "ABO-2753367", TypeAbonnement.Etudiant, soldeInitial: 20.00m);
        var u4 = new UsagerOccasionnel("USG-04", "Tremblay", "Jean", "jean.tremblay@gmail.com", soldeInitial: 2.00m); // Solde insuffisant (<5.00$) pour tester le refus

        store.Usagers.Add(u1);
        store.Usagers.Add(u2);
        store.Usagers.Add(u3);
        store.Usagers.Add(u4);

        if (store.EstPersistant)
        {
            store.Sauvegarder();
        }
    }
}
