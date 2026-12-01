using CiteFlux.Core.Data;
using CiteFlux.Core.Events;
using CiteFlux.Core.Exceptions;
using CiteFlux.Core.Models;
using CiteFlux.Core.Services;
using CiteFlux.Core.Strategies;
using Xunit;

namespace CiteFlux.Tests;

public class CiteFluxTests
{
    [Fact]
    public void Velo_ConsommerEnergie_BaisseBatterieSeulementSiElectrique()
    {
        // Arrange
        var veloMeca = new Velo("V-01", "Vélo Mécanique", 0.15m, 0.20m, estElectrique: false);
        var veloElec = new Velo("V-02", "Vélo Électrique", 0.25m, 0.30m, estElectrique: true);

        // Act
        veloMeca.ConsommerEnergie(15.0);
        veloElec.ConsommerEnergie(15.0);

        // Assert
        Assert.Equal(100.0, veloMeca.NiveauBatteriePourcent);
        Assert.True(veloElec.NiveauBatteriePourcent < 100.0);
        Assert.Equal(15.0, veloMeca.KilometrageTotal);
        Assert.Equal(15.0, veloElec.KilometrageTotal);
    }

    [Fact]
    public void SurchargeOperateur_ComparaisonAutonomieVehicules_FonctionneCorrectement()
    {
        // Arrange
        var voiture = new VoitureCampus("VOI-01", "Citroën Ami", 0.50m, 0.40m, places: 2, niveauBatterie: 100.0); // 120 km
        var trottinette = new Trottinette("TRT-01", "Ninebot", 0.30m, 0.25m, niveauBatterie: 50.0); // 17.5 km

        // Assert : opérateur > et <
        Assert.True(voiture > trottinette);
        Assert.False(trottinette > voiture);
        Assert.True(trottinette < voiture);
    }

    [Fact]
    public void SurchargeOperateur_AdditionTrajets_ProduitSommaireConsolide()
    {
        // Arrange
        var t1 = new Trajet("T1", "U1", "V1", "S1", DateTime.Now.AddMinutes(-30));
        t1.Cloturer("S2", DateTime.Now, distanceKm: 10.0, coutTotal: 15.50m, "Minute");

        var t2 = new Trajet("T2", "U1", "V1", "S2", DateTime.Now.AddMinutes(-20));
        t2.Cloturer("S1", DateTime.Now, distanceKm: 5.0, coutTotal: 8.50m, "Minute");

        // Act (Surcharge de l'opérateur +)
        SommaireTrajets sommaire = t1 + t2;

        // Assert
        Assert.Equal(2, sommaire.NombreTrajets);
        Assert.Equal(15.0, sommaire.DistanceTotaleKm);
        Assert.Equal(24.00m, sommaire.CoutTotal);
    }

    [Fact]
    public void UsagerOccasionnel_SoldeInsuffisant_DeclencheExceptionMetier()
    {
        // Arrange
        var store = new CiteFluxDataStore(modeFichier: false);
        var parc = new GestionnaireParc(store);
        var trajets = new GestionnaireTrajets(store, new TarificationParMinute());

        var station = new Station("ST-01", "Station Nord", "Campus", capaciteMax: 5);
        var velo = new Velo("V-01", "Vélo Test", 0.20m, 0.20m, stationId: "ST-01");
        var usager = new UsagerOccasionnel("U-01", "Test", "User", "test@user.ca", soldeInitial: 2.00m); // < 5.00$

        parc.EnregistrerStation(station);
        parc.EnregistrerVehicule(velo);
        parc.EnregistrerUsager(usager);

        // Act & Assert
        var ex = Assert.Throws<SoldeInsuffisantException>(() =>
        {
            trajets.DemarrerTrajet(usager.Id, velo.Id);
        });

        Assert.Equal("U-01", ex.UsagerId);
        Assert.Equal(2.00m, ex.SoldeActuel);
    }

    [Fact]
    public void StationPleine_DeclencheEvenementEtExceptionMetier()
    {
        // Arrange
        var store = new CiteFluxDataStore(modeFichier: false);
        var parc = new GestionnaireParc(store);
        var trajets = new GestionnaireTrajets(store, new TarificationParMinute());

        bool evenementDeclenche = false;
        trajets.TentativeStationPleine += (s, e) =>
        {
            evenementDeclenche = true;
            Assert.Equal("ST-SAT", e.Station.Id);
        };

        var stationDepart = new Station("ST-DEP", "Station Départ", "Campus", capaciteMax: 5);
        var stationSaturee = new Station("ST-SAT", "Station Saturée", "Campus", capaciteMax: 1);
        var veloExistant = new Velo("V-EXIST", "Vélo 1", 0.20m, 0.20m, stationId: "ST-SAT");
        var veloEmprunte = new Velo("V-EMP", "Vélo 2", 0.20m, 0.20m, stationId: "ST-DEP");
        var usager = new UsagerAbonne("U-ABO", "Abonné", "Paul", "paul@test.ca", "ABO-01", soldeInitial: 50.0m);

        parc.EnregistrerStation(stationDepart);
        parc.EnregistrerStation(stationSaturee);
        parc.EnregistrerVehicule(veloExistant);
        parc.EnregistrerVehicule(veloEmprunte);
        parc.EnregistrerUsager(usager);

        // Emprunt
        var trajet = trajets.DemarrerTrajet(usager.Id, veloEmprunte.Id);

        // Act & Assert : tentative de dépôt dans ST-SAT déjà pleine
        var ex = Assert.Throws<StationSatureeException>(() =>
        {
            trajets.TerminerTrajet(trajet.Id, "ST-SAT", distanceKm: 3.0);
        });

        Assert.True(evenementDeclenche);
        Assert.Equal("ST-SAT", ex.StationId);
    }

    [Fact]
    public void TrajetTermine_AvecBatterieFaible_DeclencheAlerteAutonomie()
    {
        // Arrange
        var store = new CiteFluxDataStore(modeFichier: false);
        var parc = new GestionnaireParc(store);
        var trajets = new GestionnaireTrajets(store, new TarificationParMinute());

        bool alerteBatterieDeclenchee = false;
        trajets.AutonomieFaibleDetectee += (s, e) =>
        {
            alerteBatterieDeclenchee = true;
            Assert.True(e.NiveauBatteriePourcent <= e.SeuilCritique);
        };

        var station = new Station("ST-01", "Station Unique", "Campus", capaciteMax: 10);
        // Trottinette avec batterie à 22% (seuil critique = 20%)
        var trottinette = new Trottinette("TRT-01", "Trottinette", 0.25m, 0.20m, niveauBatterie: 22.0, stationId: "ST-01");
        var usager = new UsagerAbonne("U-01", "Test", "Guy", "guy@test.ca", "ABO-02", soldeInitial: 30.0m);

        parc.EnregistrerStation(station);
        parc.EnregistrerVehicule(trottinette);
        parc.EnregistrerUsager(usager);

        var trajet = trajets.DemarrerTrajet(usager.Id, trottinette.Id);

        // Act : parcours de 5 km, ce qui fait chuter la batterie en dessous de 20%
        trajets.TerminerTrajet(trajet.Id, station.Id, distanceKm: 5.0);

        // Assert
        Assert.True(alerteBatterieDeclenchee);
        Assert.True(trottinette.NiveauBatteriePourcent <= 20.0);
    }

    [Fact]
    public void StrategyPattern_ChangementStrategieTarifaire_ModifieCalculCout()
    {
        // Arrange
        var usager = new UsagerOccasionnel("U-01", "Occas", "Jean", "jean@test.ca", soldeInitial: 50.0m);
        var velo = new Velo("V-01", "Vélo", tarifMinute: 0.20m, tarifKm: 0.50m);
        var trajet = new Trajet("T-01", usager.Id, velo.Id, "ST-01")
        {
            DureeMinutes = 30.0,
            DistanceKm = 10.0
        };

        var stratMinute = new TarificationParMinute();
        var stratKm = new TarificationParKilometre(priseEnCharge: 2.00m);

        // Act
        decimal coutMinute = stratMinute.CalculerMontant(trajet, usager, velo); // 30 min * 0.20 = 6.00$
        decimal coutKm = stratKm.CalculerMontant(trajet, usager, velo);         // 2.00$ + 10 * 0.50$ = 7.00$

        // Assert
        Assert.Equal(6.00m, coutMinute);
        Assert.Equal(7.00m, coutKm);
        Assert.NotEqual(coutMinute, coutKm);
    }

    [Fact]
    public void UsagerAbonne_BeneficieDeMinutesGratuitesEtReduction()
    {
        // Arrange
        var abonne = new UsagerAbonne("U-01", "Abo", "Alice", "alice@test.ca", "ABO-10", TypeAbonnement.Etudiant, soldeInitial: 50.0m);
        var velo = new Velo("V-01", "Vélo", tarifMinute: 0.20m, tarifKm: 0.50m);
        var stratMinute = new TarificationParMinute();

        // Trajet court (12 minutes <= 15 minutes gratuites)
        var trajetCourt = new Trajet("T-01", abonne.Id, velo.Id, "ST-01") { DureeMinutes = 12.0, DistanceKm = 2.0 };
        decimal coutCourt = stratMinute.CalculerMontant(trajetCourt, abonne, velo);

        // Trajet plus long (30 minutes) : 30 min * 0.20 = 6.00$ brut, rabais étudiant 25% => 4.50$ net
        var trajetLong = new Trajet("T-02", abonne.Id, velo.Id, "ST-01") { DureeMinutes = 30.0, DistanceKm = 5.0 };
        decimal coutLong = stratMinute.CalculerMontant(trajetLong, abonne, velo);

        // Assert
        Assert.Equal(0.0m, coutCourt);
        Assert.Equal(4.50m, coutLong);
    }

    [Fact]
    public void Station_OperateursPlusEtMoins_AjoutEtRetraitVehicules()
    {
        // Arrange
        var station = new Station("ST-TEST", "Station Test", "Adresse", capaciteMax: 3);

        // Act (Surcharge d'opérateur + et -)
        _ = station + "V-01";
        _ = station + "V-02";

        // Assert
        Assert.Equal(2, station.NombreVehiculesPresents);
        Assert.Equal(1, station.PlacesRestantes);
        Assert.True(station.ContientVehicule("V-01"));

        _ = station - "V-01";
        Assert.Equal(1, station.NombreVehiculesPresents);
        Assert.False(station.ContientVehicule("V-01"));
    }

    [Fact]
    public void Usager_OperateursPlusEtMoins_CreditEtDebitFonctionnent()
    {
        // Arrange
        var usager = new UsagerOccasionnel("U-OP", "Test", "Bob", "bob@test.ca", soldeInitial: 20.0m);

        // Act (+ crédite, - débite)
        _ = usager + 15.0m;
        Assert.Equal(35.0m, usager.Solde);

        _ = usager - 10.0m;
        Assert.Equal(25.0m, usager.Solde);
    }

    [Fact]
    public void VoitureCampus_PeutEtreDeposeDans_RefuseSiStationNacceptePasVoitures()
    {
        // Arrange
        var stationSansVoiture = new Station("ST-PIETONS", "Zone Piétonne", "Campus", capaciteMax: 5, accepteVoitures: false);
        var stationAvecVoiture = new Station("ST-AUTO", "Parking Auto", "Campus", capaciteMax: 5, accepteVoitures: true);
        var voiture = new VoitureCampus("VOI-TEST", "Citroën Ami", 0.50m, 0.40m);

        // Act & Assert
        Assert.False(voiture.PeutEtreDeposeDans(stationSansVoiture));
        Assert.True(voiture.PeutEtreDeposeDans(stationAvecVoiture));
    }

    [Fact]
    public void GestionnaireTrajets_DoubleCloture_DeclencheTrajetIncoherentException()
    {
        // Arrange
        var store = new CiteFluxDataStore(modeFichier: false);
        var parc = new GestionnaireParc(store);
        var trajets = new GestionnaireTrajets(store, new TarificationParMinute());

        var station = new Station("ST-01", "Station 1", "Campus", capaciteMax: 5);
        var velo = new Velo("V-01", "Vélo", 0.20m, 0.20m, stationId: "ST-01");
        var usager = new UsagerAbonne("U-01", "Test", "Jean", "jean@test.ca", "ABO-99", soldeInitial: 50.0m);

        parc.EnregistrerStation(station);
        parc.EnregistrerVehicule(velo);
        parc.EnregistrerUsager(usager);

        var trajet = trajets.DemarrerTrajet(usager.Id, velo.Id);
        trajets.TerminerTrajet(trajet.Id, station.Id, distanceKm: 2.0);

        // Act & Assert : tenter de clôturer à nouveau un trajet déjà terminé
        var ex = Assert.Throws<TrajetIncoherentException>(() =>
        {
            trajets.TerminerTrajet(trajet.Id, station.Id, distanceKm: 2.0);
        });

        Assert.Equal(trajet.Id, ex.TrajetId);
    }
}
