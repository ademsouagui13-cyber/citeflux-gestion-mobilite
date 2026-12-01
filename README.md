# CitéFlux - Plateforme de Gestion de Mobilité Campus

**Collège La Cité • Programmation Orientée Objet en C# (IFM30739) • Groupe 10**  
**Évaluation UA3 - Automne 2026**  
**Date de présentation :** 14 décembre  
**Enseignant :** Prof. Sedric Ouambo Silatchom (`souamb@lacitec.on.ca`)  
**Équipe de développement :**  
- **Adem Souagui** — N° d'étudiant : `2754622` • Courriel : `2754622@collegelacite.ca`  
- **Halim Hallil** — N° d'étudiant : `2757539` • Courriel : `2757539@collegelacite.ca`  
- **Kenza Oussellam** — N° d'étudiante : `2753367` • Courriel : `2753367@collegelacite.ca`  

---

## 1. Présentation du Projet

**CitéFlux** est une application console professionnelle en **C# (.NET 9)** conçue pour gérer un réseau de véhicules partagés (vélos mécaniques et à assistance électrique, trottinettes électriques, voitures de campus) et de stations réparties sur les pavillons du campus du Collège La Cité (de **A à J**, dont le Pavillon A - Accueil, le Pavillon C - Technologies, le Pavillon E - Santé, le Pavillon H - Métiers Minto et le Pavillon J - Résidences Étudiantes).

Le système modélise avec rigueur :
- Les **stations d'accueil** à capacité limitée avec détection de saturation ;
- Les **véhicules hétérogènes** avec suivi de batterie/autonomie, vitesse, places et contraintes d'accueil ;
- Les **profils d'usagers** (abonnés mensuels/annuels/étudiants avec gratuité et réductions vs occasionnels avec seuil de sécurité) ;
- La **tarification interchangeable** via le patron de conception **Strategy** (à la minute, au kilomètre, mixte, forfait campus) ;
- Le **système d'alertes et de notifications multi-destinataires** via les **délégués et événements C#** (affichage console et journal d'audit fichier) ;
- La **gestion robuste des erreurs** avec des **exceptions métier personnalisées** ;
- La **persistance polymorphe** en mémoire et sur disque au format **JSON** via un référentiel générique (`IRepository<T>`) ;
- Les **recherches multi-critères** exploitant **LINQ** et les **expressions lambda** ;
- La **surcharge d'opérateurs** (`+`, `-`, `>`, `<`, `==`, `!=`) pour l'accueil en station, la comparaison d'autonomie et le calcul d'un relevé consolidé de trajets.

---

## 2. Structure de la Solution

```
CiteFlux/
│
├── CiteFlux.sln                               # Fichier de solution Visual Studio / .NET CLI
│
├── CiteFlux.Core/                             # Bibliothèque de classes (Cœur métier & domaine)
│   ├── Models/                                # Entités du domaine
│   │   ├── IIdentifiable.cs                   # Contrat générique d'identification
│   │   ├── EtatVehicule.cs                    # Enum (Disponible, EnService, EnMaintenance)
│   │   ├── TypeVehicule.cs                    # Enum (Velo, Trottinette, VoitureCampus)
│   │   ├── TypeAbonnement.cs                  # Enum (Mensuel, Annuel, Etudiant)
│   │   ├── Vehicule.cs                        # Classe abstraite de base (IComparable, >, <, ==)
│   │   ├── Velo.cs                            # Spécialisation vélo (mécanique ou VAE)
│   │   ├── Trottinette.cs                     # Spécialisation trottinette électrique
│   │   ├── VoitureCampus.cs                   # Spécialisation voiturette de campus (2/4 places)
│   │   ├── Station.cs                         # Station avec capacité max et opérateurs +, -
│   │   ├── Usager.cs                          # Classe abstraite de base des usagers
│   │   ├── UsagerOccasionnel.cs               # Usager sans abonnement (contrôle solde strict)
│   │   ├── UsagerAbonne.cs                    # Usager avec abonnement (minutes gratuites, rabais)
│   │   ├── Trajet.cs                          # Entité trajet avec surcharge d'opérateur +
│   │   └── SommaireTrajets.cs                 # Cumul consolidé de trajets (relevé de compte)
│   │
│   ├── Exceptions/                            # Hiérarchie des exceptions métier
│   │   ├── CiteFluxException.cs               # Exception racine
│   │   ├── VehiculeIndisponibleException.cs
│   │   ├── StationSatureeException.cs
│   │   ├── SoldeInsuffisantException.cs
│   │   ├── TrajetIncoherentException.cs
│   │   └── EntiteNonTrouveeException.cs
│   │
│   ├── Strategies/                            # Patron Strategy pour la facturation
│   │   ├── ITarificationStrategy.cs           # Interface de stratégie
│   │   ├── TarificationParMinute.cs           # Facturation proportionnelle au temps
│   │   ├── TarificationParKilometre.cs        # Facturation distance + prise en charge
│   │   ├── TarificationMixte.cs               # Formule combinée temps + distance
│   │   └── TarificationForfaitAbonne.cs       # Forfait privilège campus
│   │
│   ├── Events/                                # Délégués et événements
│   │   ├── TrajetTermineEventArgs.cs
│   │   ├── AutonomieFaibleEventArgs.cs
│   │   └── StationPleineEventArgs.cs
│   │
│   ├── Services/                              # Services applicatifs et observateurs
│   │   ├── INotificationService.cs            # Contrat observateur
│   │   ├── ConsoleNotificationService.cs      # Affichage d'alertes en console
│   │   ├── JournalAuditService.cs             # Journalisation dans journal_operations.log
│   │   ├── GestionnaireParc.cs                # Gestion du parc, recherches LINQ/lambdas
│   │   └── GestionnaireTrajets.cs             # Orchestration des trajets, événements, facturation
│   │
│   ├── Data/                                  # Couche d'accès aux données (SOLID / Repository)
│   │   ├── IRepository.cs                     # Interface générique de référentiel
│   │   ├── InMemoryRepository.cs              # Implémentation en mémoire vive
│   │   ├── JsonFileRepository.cs              # Implémentation avec sérialisation JSON
│   │   ├── IDataStore.cs                      # Façade de stockage
│   │   └── CiteFluxDataStore.cs               # Gestionnaire unifié de persistance
│   │
│   └── Demo/                                  # Données initiales et scénario d'évaluation
│       ├── DonneesInitiales.cs                # Jeu d'essai du campus de La Cité
│       └── ScenarioDemonstration.cs           # Démonstration automatisée pas à pas
│
├── CiteFlux.App/                              # Application console interactive
│   └── Program.cs                             # Menu interactif, navigation et support `--demo`
│
└── CiteFlux.Tests/                            # Projet de tests unitaires xUnit
    └── CiteFluxTests.cs                       # Tests de validation de tous les apprentissages
```

---

## 3. Instructions d'Exécution

### Prérequis
- Runtime **.NET 9.0 SDK** (ou supérieur).

### Commandes Principales

1. **Compiler la solution :**
   ```bash
   dotnet build
   ```

2. **Lancer les tests unitaires :**
   ```bash
   dotnet test
   ```

3. **Lancer l'application console en mode interactif :**
   ```bash
   dotnet run --project CiteFlux.App/CiteFlux.App.csproj
   ```

4. **Lancer directement le scénario de démonstration officiel (sans saisie) :**
   ```bash
   dotnet run --project CiteFlux.App/CiteFlux.App.csproj -- --demo
   ```

---

## 4. Correspondance avec les Exigences du Sujet UA3

| Notion / Exigence du cours | Emplacement dans le code | Rôle dans le domaine CitéFlux |
|---|---|---|
| **Classes et Encapsulation** | `Vehicule`, `Station`, `Usager`, `Trajet` | Validation stricte des données, encapsulation des états internes |
| **Héritage et Polymorphisme** | `Velo`, `Trottinette`, `VoitureCampus` | Comportements spécifiques de consommation d'énergie et contraintes |
| **Contrats usagers distincts** | `UsagerOccasionnel`, `UsagerAbonne` | Contrôle de solde strict vs marge de découvert et gratuité 15 min |
| **Surcharge d'opérateurs** | `Vehicule` (`>`, `<`), `Trajet` (`+`), `Station` (`+`, `-`) | Comparaison d'autonomie métier, cumul de relevés de facturation |
| **Généricité** | `IRepository<T>`, `JsonFileRepository<T>` | Persistance réutilisable pour n'importe quelle entité identifiable |
| **Patron Strategy** | `ITarificationStrategy` et ses 4 implémentations | Remplacement à chaud des règles de facturation sans toucher au cœur |
| **Délégués et Événements** | `GestionnaireTrajets` (`event EventHandler<T>`) | Notification simultanée de la console et du journal d'audit |
| **Exceptions Personnalisées** | `StationSatureeException`, `SoldeInsuffisantException`, etc. | Gestion propre des cas d'erreur sans arrêt brutal |
| **LINQ & Expressions Lambda** | `GestionnaireParc` (`Find`, `Where`, `OrderBy`) | Recherches multi-critères (type, station, autonomie, période) |
| **Persistance JSON & Mémoire** | `CiteFluxDataStore`, `JsonFileRepository` | Possibilité d'exécuter 100% en mémoire ou avec fichiers JSON |
