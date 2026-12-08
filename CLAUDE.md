# Envelo – appli de budget par enveloppes

## Contexte
Appli mobile perso pour gérer son argent par enveloppes (essence, charges fixes, abonnements, courses, loisirs, épargne, vacances…), sans aucun lien avec la banque. Usage réel visé : iPhone d'abord, Android plus tard.

Je suis développeur junior : je connais les bases de C#, PHP/Symfony et Laravel, et je découvre Flutter. Ce projet me sert aussi à progresser pour des postes de développeur C#.

## Comment m'aider (important)
- Je code moi-même. Ton rôle : **relire mon code et me faire des retours**, pas écrire les fonctionnalités à ma place, sauf si je te le demande explicitement.
- Avance **étape par étape**, sans trop d'informations à la fois.
- Explique le **pourquoi** de chaque remarque, en français, simplement.
- Classe tes retours : d'abord ce qui est faux ou dangereux, ensuite les bonnes pratiques, enfin le style.
- Quand tu proposes une correction, montre seulement le morceau concerné, pas tout le fichier.
- Ne lance pas de commit, de push ou de migration sans me demander.
- À chaque grosse étape validée (une ligne de la roadmap cochée), mets à jour le document d'apprentissage [Apprendre le C# avec Envelo](https://claude.ai/artifact/QeKTcSTPwCjLvHQaLpyXfV) : phrases simples, compréhensibles par quelqu'un qui ne connaît rien au développement (l'idée avec une image du quotidien, comment on l'a fait, ce qu'il faut retenir), nouveaux pièges, glossaire et checklist.

## Stack
- Appli mobile : Flutter (Dart), Material + thème perso (police Inter, `platform: TargetPlatform.iOS` pour un rendu identique partout). Pas de bibliothèque UI externe pour l'instant.
- API : C# ASP.NET Core en **contrôleurs**, Entity Framework Core, PostgreSQL (Npgsql).
- Auth : comptes utilisateurs avec JWT.
- Je travaille sur un PC Windows la journée et sur un Mac le soir (build iOS) ; synchro par Git/GitHub.

## Architecture de l'API
**Depuis l'étape 10 : Clean Architecture légère en 4 projets** (sans MediatR ni CQRS ; détail à l'étape 10 de la roadmap) : `kodekback.Domain` (Entities, Calculs, Exceptions) ← `kodekback.Application` (Dtos, Services, `IAppDbContext`, `AddApplication()`) ← `kodekback.Infrastructure` (AppDbContext, Configurations, Migrations, TokenService, `AddInfrastructure()`) ← `kodekback` (Controllers, Middleware, Extensions, Program.cs). `kodekback.Tests` ne référence que Domain. Commandes EF : `--project kodekback.Infrastructure --startup-project kodekback`.

Version 1 historique (un seul projet), gardée pour mémoire :

```
BudgetApi/
├── Controllers/   Auth, Comptes, Enveloppes, Budget, Depenses, Echeances, Revenus
├── Services/      Auth, Token, Compte, Enveloppe, Budget, Depense, Echeance, Revenu
├── Dtos/          un sous-dossier par fonctionnalité
├── Entities/      10 entités + Enums/ (TypeCompte, TypeEnveloppe, ModeTheme)
├── Data/          AppDbContext, Configurations/ (une par entité), Migrations/
├── Extensions/    ClaimsPrincipalExtensions (GetUtilisateurId)
├── Middleware/    ErreurMiddleware
└── Program.cs
```

Règles :
- Le contrôleur ne calcule rien ; le service ne connaît pas HTTP.
- On ne renvoie jamais une entité, toujours un DTO.
- Un contrôleur / service par fonctionnalité, pas par table.
- Chaque requête filtre sur l'utilisateur connecté.

## Modèle de données
Tables : Utilisateur, Compte, Enveloppe, BudgetMensuel, Allocation, Depense, Echeance, Revenu, Virement (entre comptes), Transfert (entre enveloppes).
- Relations : Utilisateur 1-n Compte / BudgetMensuel ; Compte 1-n Enveloppe / Revenu ; BudgetMensuel 1-n Allocation n-1 Enveloppe ; Enveloppe 1-n Depense / Echeance ; Virement et Transfert ont chacun deux FK (source, destination).
- Le reste d'une enveloppe est **calculé**, jamais stocké.
- Le solde d'un compte est **calculé** aussi : `SoldeInitial` + revenus + virements entrants − virements sortants − dépenses des enveloppes du compte.
- Revenu = argent qui entre sur un compte (salaire, prime, remboursement…).
- `BudgetMensuel.RevenuPrevu` = ce qu'on compte gagner dans le mois, saisi pour préparer le budget ; à ne pas confondre avec le revenu réel (somme des Revenu du mois), qui est calculé.
- Une Enveloppe n'a pas d'`UtilisateurId` : son propriétaire est celui de son Compte (filtrer via `e.Compte.UtilisateurId`, vérifier à la création que le compte appartient à l'utilisateur).
- Montants en `decimal` (`numeric(18,2)` par convention EF), dates en UTC. Enums stockés en texte.
- Règles protégées par des contraintes CHECK en base : montants > 0 (Allocation ≥ 0), Mois 1-12, JourDuMois 1-31, source ≠ destination pour Virement et Transfert.
- Enveloppe a un `TypeEnveloppe` : `Mensuelle` (repart de zéro chaque mois) ou `Cumulative` (le solde s'accumule, ex. Vacances).
- Le reste d'une enveloppe en fin de mois peut être déplacé vers une autre via un Transfert.
- Échéance = jour du mois ; quand le prélèvement passe, on crée une Depense.

## Conventions de code
- Noms en **français** (entités, propriétés, méthodes métier), cohérents avec le modèle de données.
- `required` pour les propriétés obligatoires sans valeur par défaut logique ; pas de `required` + valeur par défaut.
- Enums plutôt que `string` pour les valeurs fixes.
- Index unique sur `Utilisateur.Email` (dans la configuration EF).

## Où on en est
Le projet API s'appelle `kodekback` (et non `BudgetApi`). PostgreSQL tourne via Laragon sur Windows ; chaîne de connexion dans les User Secrets.

Sur le Mac : il faudra un PostgreSQL local et refaire les User Secrets (ils ne sont pas dans Git).

### Roadmap
**Fait**
- [x] 10 entités + enums, configurations EF (relations doubles, index uniques, contraintes CHECK), AppDbContext
- [x] Migration `InitialMigration` appliquée
- [x] `.gitignore`, bin/obj retirés du suivi, chaîne de connexion dans les User Secrets
- [x] Migration vide `InitalCreate` supprimée
- [x] Migrations `LimiteNomCompte` et `LimiteNomEtIconeEnveloppe` (Nom / Icone limités à 50 en base)
- [x] Migration `LienDepenseEcheance` (`Depense.EcheanceId` facultatif en `SetNull`, `Echeance.Nom` limité à 50)

**À nettoyer**
- [ ] `appsettings.Development.json` : retirer la chaîne de connexion factice `"..."` (les User Secrets suffisent)
- [ ] Fixer les versions des packages EF (`10.*` → version précise)

**API**
1. [x] Auth : DTOs inscription / connexion (avec validation), PasswordHasher, email en minuscules, TokenService (JWT, clé `Jwt:Cle` dans les User Secrets, `JwtOptions`), AuthService, AuthController (`inscription`, `connexion`, `moi`)
2. [x] Socle : `AddJwtBearer` (`MapInboundClaims = false`), `[Authorize]`, `GetUtilisateurId` (claim `sub`), ErreurMiddleware (409, 401, 500 + log)
   - [ ] Plus tard : exception métier pour le 404, 409 sur `DbUpdateException` (index unique en cas de requêtes simultanées)
3. [x] CRUD Comptes (premier CRUD complet, sert de modèle pour les autres) : CompteService (`TrouverCompteAsync`, `CalculerSoldeAsync`, `VersDto`), ComptesController (`[Authorize]` sur la classe, 201 `CreatedAtAction`, 204, `{id:int}`), `CompteIntrouvableException` → 404 (y compris pour le compte d'un autre utilisateur)
4. [x] CRUD Enveloppes : EnveloppeService (`TrouverEnveloppeAsync` filtré via `e.Compte.UtilisateurId`, `VerifierCompteAsync` avec `AnyAsync` sur `dto.CompteId` en création **et** en modification, `VersDto`), liste triée par `Ordre`, `EnveloppeIntrouvableException` → 404 dans le middleware. Testé de bout en bout (36/36, isolation entre utilisateurs comprise)
5. [x] Budget mensuel + allocations
   - [x] DTOs dans `Dtos/Budgets/` : `BudgetCreationDto` (Mois 1-12, Annee 2026-2200, RevenuPrevu ≥ 0, tous `required`), `BudgetModificationDto` (RevenuPrevu), `AllocationRequeteDto` (Montant ≥ 0), `BudgetReponseDto` (Id, Annee, Mois, RevenuPrevu, `TotalAlloue`, `ResteAAllouer`, liste d'`AllocationReponseDto`), `AllocationReponseDto` (EnveloppeId, NomEnveloppe, CouleurEnveloppe, IconeEnveloppe, Montant)
   - [x] BudgetService (`ObtenirParMoisAsync`, `CreerAsync`, `ModifierAsync`, `DefinirAllocationAsync`, `TrouverBudgetAsync` avec `Include`/`ThenInclude`, `TrouverEnveloppeAsync`, `VersDto` synchrone), `BudgetIntrouvableException` → 404, `BudgetDejaExistantException` → 409
   - [x] BudgetsController (`[Authorize]`, 201 `CreatedAtAction` vers `ObtenirParMois` avec `annee`/`mois`, `PUT` pour modifier). Testé de bout en bout (32/32, isolation entre utilisateurs comprise)
   - [ ] Plus tard : route `DELETE` d'un budget (budgets de test de janvier et juin 2099 restent en base)
   - Décisions prises :
     - un seul `BudgetService` / `BudgetsController` pour budgets **et** allocations (fonctionnalité, pas table)
     - budget trouvé par mois : `GET /api/budgets/{annee}/{mois}` (filtré sur l'utilisateur)
     - création d'un mois = **pré-remplissage** d'une allocation par enveloppe non archivée, avec son `BudgetDefaut`
     - allocation en « créer ou modifier » : `PUT /api/budgets/{budgetId}/allocations/{enveloppeId}` ; vérifier que le budget **et** l'enveloppe appartiennent à l'utilisateur
     - budget déjà existant pour ce mois → exception métier → 409 (vérifier avant d'enregistrer, sinon l'index unique donne une 500)
     - modification d'un budget = seulement `RevenuPrevu` (DTO séparé à faire)
     - `TotalAlloue` = somme des allocations ; `ResteAAllouer` = RevenuPrevu − TotalAlloue (peut être négatif) ; calculés, jamais stockés ; aucune dépense dans le budget (c'est l'étape 9)
     - allocations triées selon l'`Ordre` des enveloppes ; charger avec `Include()`
6. [x] Dépenses et revenus
   - [x] Revenus : `RevenuRequeteDto` (Libelle 2-50, Montant ≥ 0,01 comme le CHECK > 0, Date, CompteId), RevenuService (`ListerAsync(annee, mois)` triée par date décroissante, `TrouverRevenuAsync` via `r.Compte.UtilisateurId`, `VerifierCompteAsync` en création **et** modification, `DateTime.SpecifyKind(..., Utc)`), RevenusController (`api/revenus/{annee}/{mois}`, `{id:int}`), `RevenuIntrouvableException` → 404. Testé de bout en bout (39/39)
   - [x] Dépenses : `DepenseRequeteDto` (Montant ≥ 0,01, Date, `string? Note` max 100, EnveloppeId), DepenseService (filtre via `d.Enveloppe.Compte.UtilisateurId`, `VerifierEnveloppeAsync` en création **et** modification, `Note = dto.Note ?? string.Empty`), DepensesController, `DepenseIntrouvableException` → 404. Testé de bout en bout (41/41, solde du compte qui baisse compris)
   - Décisions : un mois sans salaire = aucune ligne de revenu (pas de revenu à 0) ; liste par mois `GET /api/{revenus|depenses}/{annee}/{mois}`
7. [x] Échéances (création des Depense quand le prélèvement passe)
   - [x] DTOs dans `Dtos/Echeances/` : `EcheanceRequeteDto` (Nom 2-50, Montant ≥ 0,01, JourDuMois 1-31, `Active` required, EnveloppeId), `EcheanceReponseDto`, `PrelevementRequeteDto` (Date)
   - [x] `Depense.EcheanceId` (`int?`, FK en `SetNull` : supprimer une échéance garde les dépenses déjà prélevées) + `Echeance.Nom` limité à 50 → migration `LienDepenseEcheance` appliquée
   - [x] EcheanceService (`ListerAsync` triée par `JourDuMois`, `TrouverEcheanceAsync` via `e.Enveloppe.Compte.UtilisateurId`, `VerifierEnveloppeAsync` en création **et** modification, `PreleverAsync` : propriétaire d'abord, date en UTC, `VerifierPasDejaPreleveeAsync` sur les dépenses du même mois avec cet `EcheanceId`, dépense créée avec `EcheanceId`), `EcheanceIntrouvableException` → 404, `EcheanceDejaPreleveeException` → 409
   - [x] EcheancesController (`POST /api/echeances/{id}/prelevement` → 201 `CreatedAtAction` vers `DepensesController.Obtenir`). Testé de bout en bout (54/54, isolation et doublon compris)
   - [ ] Plus tard : décider si on refuse de prélever une échéance désactivée (`Active = false`)
8. [x] Virements et transferts
   - [x] DTOs `Dtos/Virements/` et `Dtos/Transferts/` (Montant ≥ 0,01, Date, source, destination) ; `IValidatableObject` refuse source = destination → 400 avant le CHECK en base
   - [x] VirementService / TransfertService : deux vérifications de propriétaire (source **et** destination) en création et modification, filtre sur la source, `SpecifyKind` UTC, liste par mois ; `VirementIntrouvableException` / `TransfertIntrouvableException` → 404
   - [x] Transfert seulement entre enveloppes du **même compte** (`TrouverEnveloppeAsync` x2, comparaison des `CompteId`) → `TransfertEntreComptesException` → 400. Entre deux comptes : un virement, puis un transfert sur chaque compte
   - [x] `SupprimerAsync` d'un compte : 409 (`CompteNonSupprimableException`) s'il a des virements (source **ou** destination) ou des transferts sur ses enveloppes
   - [x] `SupprimerAsync` d'une enveloppe : 409 (`EnveloppeNonSupprimableException`) si elle a des transferts ; `ArchiverAsync` / `DesarchiverAsync` (`PUT /api/enveloppes/{id}/archivage|desarchivage`), `GET /api/enveloppes?archivees=true` (archivées cachées par défaut)
   - [x] VirementsController / TransfertsController. Testé de bout en bout (69/69 : virements, transferts, suppressions protégées, archivage)
   - [ ] Plus tard : `Archive` sur Compte pour les comptes fermés avec historique (filtré dans `ListerAsync`)
   - [ ] Plus tard : décider si on refuse dépenses / échéances / transferts sur une enveloppe archivée
   - [ ] Plus tard : supprimer une enveloppe sans transfert efface en cascade ses dépenses / échéances / allocations (proposer l'archivage côté appli)
9. [x] Calculs : reste des enveloppes (Mensuelle / Cumulative), solde des comptes + tests unitaires
   - [x] Dossier `Calculs/` : calculateurs **purs** (`static`, sans base ni `async`) : `CalculReste.Calculer(type, mouvements, annee, mois)` (`switch` sur `TypeEnveloppe`, comparaison année puis mois) avec le record `MouvementMensuel(Annee, Mois, Alloue, TransfertsEntrants, TransfertsSortants, Depenses)` ; `CalculSolde.Calculer(...)` appelé avec des arguments nommés
   - [x] Projet `kodekback.Tests` (xUnit, référence `kodekback`) + solution `Kodek.slnx` ; `CalculResteTests` (10) et `CalculSoldeTests` (9) → `dotnet test Kodek.slnx` : 19/19
   - [x] Branchement dans BudgetService : `AllocationReponseDto` gagne `Depense` (dépenses du mois) et `Reste` ; `ChargerMouvementsAsync` = 3 requêtes `AsNoTracking` pour toutes les enveloppes (allocations, dépenses, transferts via `TryGetValue`), jamais une par enveloppe ; `VersDtoAsync` appelé **après** `SaveChangesAsync` dans les 4 méthodes. Testé de bout en bout (17/17 : changement d'année, transfert vers une enveloppe hors budget, isolation)
   - [ ] Plus tard : mois calculé en UTC (une dépense du 1er janvier à 00h30 heure française compte pour décembre)
   - [ ] Plus tard : `ListerAsync` des comptes fait 4 requêtes par compte (N+1) ; historique Cumulative entièrement rechargé (grouper par mois en SQL si lent)
   - [ ] Plus tard : budgets de test vides de décembre 2097 et janvier 2098 restent en base (pas de route `DELETE`)
10. [x] Refactoring Clean Architecture légère
   - Décision : **4 projets** (une couche Application en plus, car les services utilisent EF et renvoient des DTOs), toujours sans MediatR ni CQRS
     - `kodekback.Domain` : Entities (+ Enums), Calculs, Exceptions ; ne dépend de rien
     - `kodekback.Application` : Dtos, interfaces `I…Service`, services, `IAppDbContext` (les `DbSet`) ; dépend de Domain
     - `kodekback.Infrastructure` : AppDbContext (implémente `IAppDbContext`), Configurations, Migrations, TokenService, JwtOptions ; dépend d'Application
     - `kodekback` (API) : Controllers, Middleware, Extensions, Program.cs ; assemble tout
     - `kodekback.Tests` ne référence plus que Domain
   - [x] Domain : `git mv` de Entities, Calculs, Exceptions ; namespaces `kodekback.Domain.*` ; `kodekback.Tests` ne référence plus que Domain. Build, 19/19, modèle EF inchangé, scripts de bout en bout 181/181
   - [x] Infrastructure (partie données) : `Data/` (AppDbContext, Configurations), `Migrations/`, `Options/JwtOptions` ; namespaces `kodekback.Infrastructure.*` ; paquet Npgsql déplacé dans Infrastructure (Design reste dans l'API). Commandes EF : `dotnet ef … --project kodekback.Infrastructure --startup-project kodekback`. Modèle inchangé, 4 migrations reconnues, 181/181
   - [x] Application : `Dtos/` et `Services/` (interfaces + services) déplacés, namespaces `kodekback.Application.*` ; `Abstractions/IAppDbContext` (10 `DbSet` + `SaveChangesAsync`) implémenté par `AppDbContext` ; les services reçoivent `IAppDbContext` ; `Program.cs` : `AddScoped<IAppDbContext>(sp => sp.GetRequiredService<AppDbContext>())` (même instance par requête). Paquets : EF Core + `Microsoft.Extensions.Identity.Core` 10.0.15 (PasswordHasher) dans Application
   - [x] `TokenService` dans `kodekback.Infrastructure.Services` (paquet `Microsoft.IdentityModel.JsonWebTokens` 8.0.1) ; `ITokenService` reste dans Application. Build, 19/19, modèle inchangé, 181/181
   - [x] API : Controllers, Middleware, Extensions, Program.cs restent dans `kodekback` ; `DependencyInjection.cs` dans Application (`AddApplication()` : services + PasswordHasher) et Infrastructure (`AddInfrastructure(configuration)` : DbContext, `IAppDbContext`, JwtOptions, TokenService) ; Program.cs ne garde que l'auth JWT, les contrôleurs et le pipeline. Build, 19/19, modèle inchangé, 181/181
   - [ ] Plus tard : budgets de test vides créés pendant l'étape 10 (déc. 2095 / janv. 2096, déc. 2093 / janv. 2094, déc. 2091 / janv. 2092, déc. 2089 / janv. 2090)
   - Ordre : Domain → Infrastructure → Application → API ; après chaque morceau : build, `dotnet test`, scripts de bout en bout, `dotnet ef migrations has-pending-model-changes`

**Appli**
11. [ ] Flutter : thème, connexion, écrans enveloppes / budget / dépenses
