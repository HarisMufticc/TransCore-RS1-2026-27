# TransCore — Domain Foundation

## Grana

refactor/transcore-domain-foundation

## Obuhvat

Domenski entiteti, enumeracije, EF konfiguracije, relacije i DbSet registracije. Implementacija ove faze je završena 2026-12-02. Prethodne cleanup izmjene i početna ClientEntity datoteka sačuvane su i nadograđene. Nisu implementirane poslovne operacije, migracije, seed ili nova autorizacija.

## Status implementacije

- [x] A: pet enumeracija i povezani transportni model, dopuna MarketUserEntity
- [x] B: CMR dokumenti i finansije
- [x] C: postavke i obavijesti
- [x] D: sve EF konfiguracije
- [x] E: IAppDbContext i DatabaseContext
- [x] F: SQL Server model bez konekcije, backend build, postojeći testovi, diff i dokumentacija

| Entitet | Domain klasa | Navigacije | EF konfiguracija | DbSet | Provjera |
|---|---|---|---|---|---|
| ClientEntity | završeno | završeno | ClientConfiguration | Clients | build + EF model |
| DriverEntity | završeno | završeno | DriverConfiguration | Drivers | build + EF model |
| VehicleEntity | završeno | završeno | VehicleConfiguration | Vehicles | build + EF model |
| TransportOrderEntity | završeno | završeno | TransportOrderConfiguration | TransportOrders | build + EF model |
| TransportStatusHistoryEntity | završeno | završeno | TransportStatusHistoryConfiguration | TransportStatusHistories | build + EF model |
| TransportAssignmentHistoryEntity | završeno | završeno | TransportAssignmentHistoryConfiguration | TransportAssignmentHistories | build + EF model |
| CmrDocumentEntity | završeno | završeno | CmrDocumentConfiguration | CmrDocuments | build + EF model |
| ExpenseCategoryEntity | završeno | završeno | ExpenseCategoryConfiguration | ExpenseCategories | build + EF model |
| TransportExpenseEntity | završeno | završeno | TransportExpenseConfiguration | TransportExpenses | build + EF model |
| CompanySettingsEntity | završeno | nema relacija | CompanySettingsConfiguration | CompanySettings | build + EF model |
| UserSettingsEntity | završeno | završeno | UserSettingsConfiguration | UserSettings | build + EF model |
| NotificationEntity | završeno | završeno | NotificationConfiguration | Notifications | build + EF model |
| MarketUserEntity | dopunjeno | završeno | UserEntityConfiguration dopunjena | Users zadržan | build + EF model + postojeći auth testovi |

Provjera EF modela potvrđuje mapiranje, a ne implementaciju budućih poslovnih pravila. Svih 17 entiteta i DbSetova obuhvaćeno je provjerom; 5 zadržanih entiteta su Users, RefreshTokens, PasswordResetTokens, Currencies i ExchangeRates.

## Završene datoteke

Putanje su relativne korijenu repozitorija.

- Market.Backend/Market.Domain/Enums/UserRole.cs
- Market.Backend/Market.Domain/Enums/TransportOrderStatus.cs
- Market.Backend/Market.Domain/Enums/CmrReviewStatus.cs
- Market.Backend/Market.Domain/Enums/NotificationType.cs
- Market.Backend/Market.Domain/Enums/ThemeType.cs
- Market.Backend/Market.Domain/Entities/Transport/ClientEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Transport/ClientConfiguration.cs
- Market.Backend/Market.Domain/Entities/Transport/DriverEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Transport/DriverConfiguration.cs
- Market.Backend/Market.Domain/Entities/Transport/VehicleEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Transport/VehicleConfiguration.cs
- Market.Backend/Market.Domain/Entities/Transport/TransportOrderEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Transport/TransportOrderConfiguration.cs
- Market.Backend/Market.Domain/Entities/Transport/TransportStatusHistoryEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Transport/TransportStatusHistoryConfiguration.cs
- Market.Backend/Market.Domain/Entities/Transport/TransportAssignmentHistoryEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Transport/TransportAssignmentHistoryConfiguration.cs
- Market.Backend/Market.Domain/Entities/Documents/CmrDocumentEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Documents/CmrDocumentConfiguration.cs
- Market.Backend/Market.Domain/Entities/Finance/ExpenseCategoryEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Finance/ExpenseCategoryConfiguration.cs
- Market.Backend/Market.Domain/Entities/Finance/TransportExpenseEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Finance/TransportExpenseConfiguration.cs
- Market.Backend/Market.Domain/Entities/Settings/CompanySettingsEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Settings/CompanySettingsConfiguration.cs
- Market.Backend/Market.Domain/Entities/Settings/UserSettingsEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Settings/UserSettingsConfiguration.cs
- Market.Backend/Market.Domain/Entities/Notifications/NotificationEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Notifications/NotificationConfiguration.cs
- Market.Backend/Market.Domain/Entities/Identity/MarketUserEntity.cs
- Market.Backend/Market.Infrastructure/Database/Configurations/Identity/UserEntityConfiguration.cs
- Market.Backend/Market.Application/Abstractions/IAppDbContext.cs
- Market.Backend/Market.Infrastructure/Database/DatabaseContext.cs
- dokumenti/Domain_foundation_progress.md
- dokumenti/TransCore_Domain_Model.md

## Preostale datoteke

Nema nedovršenih klasa, navigacija, konfiguracija ili DbSet registracija iz odobrene specifikacije. Nema placeholder klasa ili neriješenih referenci.

## Otvorene zavisnosti

- Migracije i ModelSnapshot još opisuju stari model; ne smiju se automatski primjenjivati.
- Konačna autorizacija i dodjela poslovnih uloga pripadaju #19; Role ostaje nullable.
- Početni podaci i inicijalizacija vlasnika pripadaju #23.
- Izmjena troškova nakon zatvaranja naloga je otvorena odluka za #13.
- Transakcije, validacija poslovnog toka, provjere historijskih referenci, konkurentna dodjela i upload ostaju budućim handlerima.

## Tehničke odluke

- BaseEntity, audit, UTC konverzije i soft-delete filter ostaju nepromijenjeni.
- ApplyConfigurationsFromAssembly registruje sve nove konfiguracije prije globalnih filtera.
- Svih 21 novih FK veza koristi Restrict. Driver/User i UserSettings/User koriste po jednu unique one-to-one vezu.
- IsEnabled=true je CLR default prema starteru; Role nema privilegovani default.
- CMR verzije i deduplikacija obavijesti ostaju unique i nakon soft deletea.
- CompanySettings koristi fiksni Id=1 uz ValueGeneratedNever, bez automatskog zapisa.
- Cijena/troškovi su u BAM; Currency/ExchangeRate su zadržani bez izmjena.
- SQL Server model provjeren je privremenim ModelProbe programom izvan repozitorija, s interceptorom koji zabranjuje konekcije. Nisu dodani novi poslovni testovi.
- EF Remove nad roditeljem s učitanim required dependent zapisima može odbiti operaciju prije soft-delete konverzije. Dijagnostička provjera prilagođena je da potvrdi očekivano odbijanje za povezani graf i audit/soft delete nepovezanog zapisa; starter/model nisu mijenjani zbog toga.

## Rezultati provjera

| Provjera | Rezultat |
|---|---|
| Domain build nakon grupa A–C | uspješno; 0 upozorenja, 0 grešaka |
| Backend solution build nakon D–E | uspješno; 0 upozorenja, 0 grešaka |
| Postojeći backend testovi | 48 prošlo; 0 palo; 0 preskočeno |
| SQL Server EF model bez konekcije | 17 entiteta i DbSetova; 21 poslovni FK; 26 check constraints; bez shadow svojstava, duplih indeksa i upozorenja modela |
| SQL GenerateCreateScript | uspješno generisan, nije izvršavan |
| Poređenje sa specifikacijskim tabelama | 87 svojstava provjereno: tip, nullability i dužine |
| InMemory tehnička provjera | navigacije, audit, soft delete/filter i Restrict ponašanje potvrđeni |
| git diff --check | uspješno |
| Nove datoteke | bez trailing whitespace i konflikt markera |
| Frontend | nije mijenjan u ovoj fazi; build nije ponavljan |
| SQL Server baza | nije otvarana niti mijenjana; relacijska ograničenja nisu izvršavana na serveru |

## Git stanje

32 izmijenjene, 198 obrisanih i 33 untracked datoteke ukupno, uključujući prethodno čišćenje. Ništa nije staged; nema commita, pusha, PR-a ili mergea. U ovoj fazi nastalo je 30 novih datoteka i dopunjeno 5 postojećih (uključujući prethodno untracked ClientEntity). Preostala dokumentacija, ER slika, grane i dva stash zapisa ostali su sačuvani.

## Sljedeći korak

Pregledati dokument TransCore_Domain_Model.md i odobriti model. Nakon zasebnog odobrenja pripremiti strategiju usklađivanja migracija i postojeće razvojne baze. Trenutno ne pokretati redovni API radi provjere jer DatabaseInitializer poziva MigrateAsync. Nema otvorenih kompilacijskih grešaka i nije potrebno dovršavati entitete prije pregleda.
