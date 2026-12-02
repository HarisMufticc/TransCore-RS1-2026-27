# TransCore — domenski i relacioni model

## Obuhvat i stanje

Model je implementiran na grani `refactor/transcore-domain-foundation` nakon čišćenja startera. Sadrži 17 mapiranih entiteta: 12 novih poslovnih entiteta i 5 zadržanih identity/finance entiteta. Postojeći prazni ClientEntity dopunjen je na istoj lokaciji. Ovo je osnova funkcionalnosti, ne završetak pojedinačnih GitHub Issues.

Domain opisuje podatke i navigacije, bez zavisnosti od Infrastructure/API slojeva. Infrastructure određuje relacijsko mapiranje. IAppDbContext iz Application sloja i DatabaseContext iz Infrastructure sloja izlažu istih 17 DbSetova. Nisu dodani CQRS handleri, DTO-i, kontroleri, frontend ili seed podaci.

## Zajednička svojstva i registracija

Svi entiteti nasljeđuju neizmijenjeni BaseEntity:

| Svojstvo | C# tip | Namjena |
|---|---|---|
| Id | int | PK; SQL identity osim CompanySettings |
| IsDeleted | bool | Globalni soft-delete filter |
| CreatedAtUtc | DateTime | SaveChanges postavlja UTC vrijeme nastanka |
| ModifiedAtUtc | DateTime? | Vrijeme izmjene ili soft deletea |

SaveChanges/SaveChangesAsync zadržavaju auditiranje i pretvaranje Deleted stanja u Modified uz IsDeleted=true. Postojeći UTC konverter pokriva i nove DateTime vrijednosti. DateOnly se mapira u SQL date, bez vremenske zone. Konfiguracije se registruju jednom kroz ApplyConfigurationsFromAssembly, zatim se svim BaseEntity tipovima dodaje globalni filter. Postojeći Currency/ExchangeRate statički model seed ostaje nepromijenjen; nije primijenjen na SQL bazu.

Obavezni stringovi inicijalizirani su na string.Empty, obavezne navigacije na null!, opcionalne navigacije ostaju nullable. Nove poslovne kolekcije su IReadOnlyCollection sa private set i početnom List kolekcijom. To omogućava EF relationship fixup bez javne zamjene kolekcije.

## Registar entiteta

| Entitet | Tabela / DbSet | Svrha |
|---|---|---|
| ClientEntity | Clients | Poslovna evidencija klijenata transportne firme. |
| CmrDocumentEntity | CmrDocuments | Jedna verzija CMR datoteke i odluka o njenom pregledu. |
| CompanySettingsEntity | CompanySettings | Podaci jedne transportne firme; najviše jedan zapis. |
| CurrencyEntity | Currencies | Zadržana evidencija valuta za postojeći konverter. |
| DriverEntity | Drivers | Vozački profil odvojen od autentifikacijskog računa. |
| ExchangeRateEntity | ExchangeRates | Zadržana historija kurseva prema osnovnoj valuti. |
| ExpenseCategoryEntity | ExpenseCategories | Kategorija troška s mogućnošću deaktivacije. |
| NotificationEntity | Notifications | Interna obavijest vezana za primaoca i konkretan poslovni događaj. |
| PasswordResetTokenEntity | PasswordResetTokens | Zadržani jednokratni hash tokena za oporavak lozinke. |
| RefreshTokenEntity | RefreshTokens | Zadržani hash refresh tokena i evidencija opoziva. |
| TransportAssignmentHistoryEntity | TransportAssignmentHistories | Historija potvrđenih kombinacija vozača i vozila. |
| TransportExpenseEntity | TransportExpenses | Trošak naloga u BAM, kategorija, datum i autor unosa. |
| TransportOrderEntity | TransportOrders | Transportni nalog, lokacije, termini, trenutna dodjela i cijena u BAM. |
| TransportStatusHistoryEntity | TransportStatusHistories | Historija promjena statusa, autora, vremena i napomene. |
| MarketUserEntity | Users | Postojeći korisnički identitet, dopunjen nullable poslovnom ulogom i navigacijama. |
| UserSettingsEntity | UserSettings | Lična tema prikaza, bez uticaja na poslovna prava. |
| VehicleEntity | Vehicles | Vozilo, registarska oznaka i datum isteka registracije. |

## Atributi i ograničenja

U nastavku su stvarna svojstva i SQL tipovi iz provjerenog EF modela. Naslijeđena svojstva navedena su iznad. Znak ? i kolona Nullable označavaju opcionalnost. Sve maksimalne dužine novih stringova koriste Constraints odgovarajućeg entiteta.

### ClientEntity

Poslovna evidencija klijenata transportne firme.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Address | string? | nvarchar(200) | da | max 200 |
| City | string? | nvarchar(100) | da | max 100 |
| ContactPerson | string? | nvarchar(100) | da | max 100 |
| Country | string? | nvarchar(100) | da | max 100 |
| Email | string? | nvarchar(200) | da | max 200 |
| Name | string | nvarchar(150) | ne | max 150 |
| PhoneNumber | string? | nvarchar(30) | da | max 30 |
| TaxNumber | string? | nvarchar(30) | da | max 30 |

Constraints: `NameMaxLength = 150`, `TaxNumberMaxLength = 30`, `ContactPersonMaxLength = 100`, `EmailMaxLength = 200`, `PhoneNumberMaxLength = 30`, `AddressMaxLength = 200`, `CityMaxLength = 100`, `CountryMaxLength = 100`.

Datoteke: `Market.Backend/Market.Domain/Entities/Transport/ClientEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Transport/ClientConfiguration.cs`.

Navigacije: `TransportOrders: IReadOnlyCollection<TransportOrderEntity>`.

### CmrDocumentEntity

Jedna verzija CMR datoteke i odluka o njenom pregledu.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| ContentType | string | nvarchar(100) | ne | max 100 |
| FileSizeBytes | long | bigint | ne | — |
| OriginalFileName | string | nvarchar(255) | ne | max 255 |
| RejectionReason | string? | nvarchar(1000) | da | max 1000 |
| ReviewStatus | CmrReviewStatus | int | ne | SQL default PendingReview |
| ReviewedAtUtc | DateTime? | datetime2 | da | — |
| ReviewedByUserId | int? | int | da | FK → Users.Id |
| StorageKey | string | nvarchar(500) | ne | max 500 |
| TransportOrderId | int | int | ne | FK → TransportOrders.Id |
| UploadedAtUtc | DateTime | datetime2 | ne | — |
| UploadedByUserId | int | int | ne | FK → Users.Id |
| VersionNumber | int | int | ne | — |

Constraints: `OriginalFileNameMaxLength = 255`, `StorageKeyMaxLength = 500`, `ContentTypeMaxLength = 100`, `RejectionReasonMaxLength = 1000`, `MaxFileSizeBytes = 10 * 1024 * 1024`, `MinimumVersionNumber = 1`.

Datoteke: `Market.Backend/Market.Domain/Entities/Documents/CmrDocumentEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Documents/CmrDocumentConfiguration.cs`.

Navigacije: `TransportOrder: TransportOrderEntity`, `UploadedByUser: MarketUserEntity`, `ReviewedByUser: MarketUserEntity?`, `Notifications: IReadOnlyCollection<NotificationEntity>`.

### CompanySettingsEntity

Podaci jedne transportne firme; najviše jedan zapis.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Address | string | nvarchar(200) | ne | max 200 |
| Email | string | nvarchar(200) | ne | max 200 |
| Name | string | nvarchar(150) | ne | max 150 |
| PhoneNumber | string | nvarchar(30) | ne | max 30 |

Constraints: `NameMaxLength = 150`, `AddressMaxLength = 200`, `PhoneNumberMaxLength = 30`, `EmailMaxLength = 200`, `SingletonId = 1`.

Datoteke: `Market.Backend/Market.Domain/Entities/Settings/CompanySettingsEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Settings/CompanySettingsConfiguration.cs`.

### CurrencyEntity

Zadržana evidencija valuta za postojeći konverter.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Code | string | nchar(3) | ne | max 3 |
| DecimalPlaces | int | int | ne | — |
| IsBase | bool | bit | ne | — |
| IsEnabled | bool | bit | ne | — |
| Name | string | nvarchar(50) | ne | max 50 |
| Symbol | string | nvarchar(10) | ne | max 10 |

### DriverEntity

Vozački profil odvojen od autentifikacijskog računa.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| DrivingLicenseNumber | string? | nvarchar(50) | da | max 50 |
| FirstName | string | nvarchar(100) | ne | max 100 |
| IsEnabled | bool | bit | ne | CLR default true |
| LastName | string | nvarchar(100) | ne | max 100 |
| PhoneNumber | string? | nvarchar(30) | da | max 30 |
| UserId | int? | int | da | FK → Users.Id |

Constraints: `FirstNameMaxLength = 100`, `LastNameMaxLength = 100`, `PhoneNumberMaxLength = 30`, `DrivingLicenseNumberMaxLength = 50`.

Datoteke: `Market.Backend/Market.Domain/Entities/Transport/DriverEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Transport/DriverConfiguration.cs`.

Navigacije: `User: MarketUserEntity?`, `TransportOrders: IReadOnlyCollection<TransportOrderEntity>`, `AssignmentHistories: IReadOnlyCollection<TransportAssignmentHistoryEntity>`.

### ExchangeRateEntity

Zadržana historija kurseva prema osnovnoj valuti.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| CurrencyId | int | int | ne | FK → Currencies.Id |
| RateToBase | decimal | decimal(18,6) | ne | — |
| Source | string | nvarchar(50) | ne | max 50 |
| ValidFromUtc | DateTime | datetime2 | ne | — |

### ExpenseCategoryEntity

Kategorija troška s mogućnošću deaktivacije.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Description | string? | nvarchar(250) | da | max 250 |
| IsEnabled | bool | bit | ne | CLR default true |
| Name | string | nvarchar(100) | ne | max 100 |

Constraints: `NameMaxLength = 100`, `DescriptionMaxLength = 250`.

Datoteke: `Market.Backend/Market.Domain/Entities/Finance/ExpenseCategoryEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Finance/ExpenseCategoryConfiguration.cs`.

Navigacije: `Expenses: IReadOnlyCollection<TransportExpenseEntity>`.

### NotificationEntity

Interna obavijest vezana za primaoca i konkretan poslovni događaj.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| CmrDocumentId | int? | int | da | FK → CmrDocuments.Id |
| DeduplicationKey | string | nvarchar(160) | ne | max 160 |
| Message | string | nvarchar(1500) | ne | max 1500 |
| ReadAtUtc | DateTime? | datetime2 | da | — |
| RecipientUserId | int | int | ne | FK → Users.Id |
| RegistrationExpiryDate | DateOnly? | date | da | — |
| Title | string | nvarchar(150) | ne | max 150 |
| Type | NotificationType | int | ne | — |
| VehicleId | int? | int | da | FK → Vehicles.Id |

Constraints: `TitleMaxLength = 150`, `MessageMaxLength = 1500`, `DeduplicationKeyMaxLength = 160`, `RegistrationWarningDays = 30`.

Datoteke: `Market.Backend/Market.Domain/Entities/Notifications/NotificationEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Notifications/NotificationConfiguration.cs`.

Navigacije: `RecipientUser: MarketUserEntity`, `CmrDocument: CmrDocumentEntity?`, `Vehicle: VehicleEntity?`.

### PasswordResetTokenEntity

Zadržani jednokratni hash tokena za oporavak lozinke.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| ExpiresAtUtc | DateTime | datetime2 | ne | — |
| TokenHash | string | nvarchar(64) | ne | max 64 |
| UsedAtUtc | DateTime? | datetime2 | da | — |
| UserId | int | int | ne | FK → Users.Id |

### RefreshTokenEntity

Zadržani hash refresh tokena i evidencija opoziva.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| ExpiresAtUtc | DateTime | datetime2 | ne | — |
| Fingerprint | string? | nvarchar(200) | da | max 200 |
| IsRevoked | bool | bit | ne | SQL default False |
| RevokedAtUtc | DateTime? | datetime2 | da | — |
| TokenHash | string | nvarchar(450) | ne | — |
| UserId | int | int | ne | FK → Users.Id |

### TransportAssignmentHistoryEntity

Historija potvrđenih kombinacija vozača i vozila.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| AssignedAtUtc | DateTime | datetime2 | ne | — |
| AssignedByUserId | int | int | ne | FK → Users.Id |
| DriverId | int | int | ne | FK → Drivers.Id |
| Note | string? | nvarchar(500) | da | max 500 |
| TransportOrderId | int | int | ne | FK → TransportOrders.Id |
| VehicleId | int | int | ne | FK → Vehicles.Id |

Constraints: `NoteMaxLength = 500`.

Datoteke: `Market.Backend/Market.Domain/Entities/Transport/TransportAssignmentHistoryEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Transport/TransportAssignmentHistoryConfiguration.cs`.

Navigacije: `TransportOrder: TransportOrderEntity`, `Driver: DriverEntity`, `Vehicle: VehicleEntity`, `AssignedByUser: MarketUserEntity`.

### TransportExpenseEntity

Trošak naloga u BAM, kategorija, datum i autor unosa.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Amount | decimal | decimal(18,2) | ne | — |
| Description | string | nvarchar(500) | ne | max 500 |
| ExpenseCategoryId | int | int | ne | FK → ExpenseCategories.Id |
| ExpenseDate | DateOnly | date | ne | — |
| RecordedByUserId | int | int | ne | FK → Users.Id |
| TransportOrderId | int | int | ne | FK → TransportOrders.Id |

Constraints: `DescriptionMaxLength = 500`, `AmountPrecision = 18`, `AmountScale = 2`.

Datoteke: `Market.Backend/Market.Domain/Entities/Finance/TransportExpenseEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Finance/TransportExpenseConfiguration.cs`.

Navigacije: `TransportOrder: TransportOrderEntity`, `ExpenseCategory: ExpenseCategoryEntity`, `RecordedByUser: MarketUserEntity`.

### TransportOrderEntity

Transportni nalog, lokacije, termini, trenutna dodjela i cijena u BAM.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| ActualEndAtUtc | DateTime? | datetime2 | da | — |
| ActualStartAtUtc | DateTime? | datetime2 | da | — |
| AgreedPrice | decimal | decimal(18,2) | ne | — |
| CargoDescription | string | nvarchar(500) | ne | max 500 |
| ClientId | int | int | ne | FK → Clients.Id |
| CreatedByUserId | int | int | ne | FK → Users.Id |
| DriverId | int? | int | da | FK → Drivers.Id |
| EndingMileageKm | int? | int | da | — |
| LoadingAddress | string | nvarchar(250) | ne | max 250 |
| LoadingLatitude | decimal? | decimal(9,6) | da | — |
| LoadingLongitude | decimal? | decimal(9,6) | da | — |
| Notes | string? | nvarchar(500) | da | max 500 |
| PlannedEndAtUtc | DateTime | datetime2 | ne | — |
| PlannedStartAtUtc | DateTime | datetime2 | ne | — |
| RouteDistanceKm | decimal? | decimal(10,2) | da | — |
| Status | TransportOrderStatus | int | ne | SQL default Draft |
| UnloadingAddress | string | nvarchar(250) | ne | max 250 |
| UnloadingLatitude | decimal? | decimal(9,6) | da | — |
| UnloadingLongitude | decimal? | decimal(9,6) | da | — |
| VehicleId | int? | int | da | FK → Vehicles.Id |

Constraints: `CargoDescriptionMaxLength = 500`, `LoadingAddressMaxLength = 250`, `UnloadingAddressMaxLength = 250`, `NotesMaxLength = 500`, `CoordinatePrecision = 9`, `CoordinateScale = 6`, `DistancePrecision = 10`, `DistanceScale = 2`, `MoneyPrecision = 18`, `MoneyScale = 2`.

Datoteke: `Market.Backend/Market.Domain/Entities/Transport/TransportOrderEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Transport/TransportOrderConfiguration.cs`.

Navigacije: `Client: ClientEntity`, `Driver: DriverEntity?`, `Vehicle: VehicleEntity?`, `CreatedByUser: MarketUserEntity`, `StatusHistories: IReadOnlyCollection<TransportStatusHistoryEntity>`, `AssignmentHistories: IReadOnlyCollection<TransportAssignmentHistoryEntity>`, `CmrDocuments: IReadOnlyCollection<CmrDocumentEntity>`, `Expenses: IReadOnlyCollection<TransportExpenseEntity>`.

### TransportStatusHistoryEntity

Historija promjena statusa, autora, vremena i napomene.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| ChangedAtUtc | DateTime | datetime2 | ne | — |
| ChangedByUserId | int | int | ne | FK → Users.Id |
| NewStatus | TransportOrderStatus | int | ne | — |
| Note | string? | nvarchar(500) | da | max 500 |
| PreviousStatus | TransportOrderStatus? | int | da | — |
| TransportOrderId | int | int | ne | FK → TransportOrders.Id |

Constraints: `NoteMaxLength = 500`.

Datoteke: `Market.Backend/Market.Domain/Entities/Transport/TransportStatusHistoryEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Transport/TransportStatusHistoryConfiguration.cs`.

Navigacije: `TransportOrder: TransportOrderEntity`, `ChangedByUser: MarketUserEntity`.

### MarketUserEntity

Postojeći korisnički identitet, dopunjen nullable poslovnom ulogom i navigacijama.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Address | string? | nvarchar(200) | da | max 200 |
| City | string? | nvarchar(100) | da | max 100 |
| Email | string | nvarchar(200) | ne | max 200 |
| Firstname | string | nvarchar(100) | ne | max 100 |
| IsAdmin | bool | bit | ne | SQL default False |
| IsEmployee | bool | bit | ne | — |
| IsEnabled | bool | bit | ne | — |
| IsManager | bool | bit | ne | SQL default False |
| Lastname | string | nvarchar(100) | ne | max 100 |
| PasswordHash | string | nvarchar(max) | ne | — |
| Role | UserRole? | int | da | — |
| TokenVersion | int | int | ne | SQL default 0 |

Dodani su Role: UserRole?, DriverProfile: DriverEntity?, Settings: UserSettingsEntity? i Notifications: IReadOnlyCollection<NotificationEntity>. RefreshTokens kolekcija i ostala postojeća svojstva ostaju sačuvani. Konfiguracija ostaje UserEntityConfiguration na postojećoj lokaciji.

### UserSettingsEntity

Lična tema prikaza, bez uticaja na poslovna prava.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Theme | ThemeType | int | ne | SQL default Light |
| UserId | int | int | ne | FK → Users.Id |

Datoteke: `Market.Backend/Market.Domain/Entities/Settings/UserSettingsEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Settings/UserSettingsConfiguration.cs`.

Navigacije: `User: MarketUserEntity`.

### VehicleEntity

Vozilo, registarska oznaka i datum isteka registracije.

| Svojstvo | C# tip | SQL tip | Nullable | Ograničenje / veza |
|---|---|---|---|---|
| Brand | string | nvarchar(50) | ne | max 50 |
| IsEnabled | bool | bit | ne | CLR default true |
| Model | string | nvarchar(50) | ne | max 50 |
| RegistrationExpiryDate | DateOnly | date | ne | — |
| RegistrationPlate | string | nvarchar(20) | ne | max 20 |

Constraints: `RegistrationPlateMaxLength = 20`, `BrandMaxLength = 50`, `ModelMaxLength = 50`.

Datoteke: `Market.Backend/Market.Domain/Entities/Transport/VehicleEntity.cs` i `Market.Backend/Market.Infrastructure/Database/Configurations/Transport/VehicleConfiguration.cs`.

Navigacije: `TransportOrders: IReadOnlyCollection<TransportOrderEntity>`, `AssignmentHistories: IReadOnlyCollection<TransportAssignmentHistoryEntity>`, `Notifications: IReadOnlyCollection<NotificationEntity>`.

## Relacije i DeleteBehavior

PK svake tabele je Id. Obaveznost u tabeli odnosi se na dependent FK: roditelj ne mora imati nijedan dječiji zapis. Sve 21 nove poslovne veze koriste Restrict. Zadržane tehničke veze navedene su s njihovim stvarnim DeleteBehavior vrijednostima.

| Roditelj | Dependent | FK | Broj djece po roditelju | Obavezan FK | DeleteBehavior |
|---|---|---|---|---|---|
| Users | CmrDocuments | ReviewedByUserId | 0..N | ne | Restrict |
| TransportOrders | CmrDocuments | TransportOrderId | 0..N | da | Restrict |
| Users | CmrDocuments | UploadedByUserId | 0..N | da | Restrict |
| Users | Drivers | UserId | 0..1 | ne | Restrict |
| Currencies | ExchangeRates | CurrencyId | 0..N | da | Restrict |
| CmrDocuments | Notifications | CmrDocumentId | 0..N | ne | Restrict |
| Users | Notifications | RecipientUserId | 0..N | da | Restrict |
| Vehicles | Notifications | VehicleId | 0..N | ne | Restrict |
| Users | PasswordResetTokens | UserId | 0..N | da | Cascade |
| Users | RefreshTokens | UserId | 0..N | da | Cascade |
| Users | TransportAssignmentHistories | AssignedByUserId | 0..N | da | Restrict |
| Drivers | TransportAssignmentHistories | DriverId | 0..N | da | Restrict |
| TransportOrders | TransportAssignmentHistories | TransportOrderId | 0..N | da | Restrict |
| Vehicles | TransportAssignmentHistories | VehicleId | 0..N | da | Restrict |
| ExpenseCategories | TransportExpenses | ExpenseCategoryId | 0..N | da | Restrict |
| Users | TransportExpenses | RecordedByUserId | 0..N | da | Restrict |
| TransportOrders | TransportExpenses | TransportOrderId | 0..N | da | Restrict |
| Clients | TransportOrders | ClientId | 0..N | da | Restrict |
| Users | TransportOrders | CreatedByUserId | 0..N | da | Restrict |
| Drivers | TransportOrders | DriverId | 0..N | ne | Restrict |
| Vehicles | TransportOrders | VehicleId | 0..N | ne | Restrict |
| Users | TransportStatusHistories | ChangedByUserId | 0..N | da | Restrict |
| TransportOrders | TransportStatusHistories | TransportOrderId | 0..N | da | Restrict |
| Users | UserSettings | UserId | 0..1 | da | Restrict |

## Indeksi

Ovo je kompletan skup indeksa iz SQL Server EF modela, uključujući konvencijske FK indekse. Složeni indeksi s FK prefiksom zamjenjuju nepotrebne pojedinačne indekse. PK indeksi nisu ponovljeni.

| Tabela | Kolone redom | Unique | Filter |
|---|---|---|---|
| CmrDocuments | ReviewStatus | ne | bez filtera |
| CmrDocuments | ReviewedByUserId | ne | bez filtera |
| CmrDocuments | UploadedByUserId | ne | bez filtera |
| CmrDocuments | TransportOrderId + VersionNumber | da | bez filtera |
| Currencies | Code | da | `[IsDeleted] = 0` |
| Currencies | IsBase | da | `[IsBase] = 1 AND [IsDeleted] = 0` |
| Drivers | UserId | da | `[UserId] IS NOT NULL` |
| ExchangeRates | CurrencyId + ValidFromUtc | da | `[IsDeleted] = 0` |
| ExpenseCategories | Name | da | `[IsDeleted] = 0` |
| Notifications | CmrDocumentId | ne | bez filtera |
| Notifications | VehicleId | ne | bez filtera |
| Notifications | RecipientUserId + DeduplicationKey | da | bez filtera |
| Notifications | RecipientUserId + ReadAtUtc + CreatedAtUtc | ne | bez filtera |
| PasswordResetTokens | TokenHash | da | bez filtera |
| PasswordResetTokens | UserId | ne | bez filtera |
| RefreshTokens | UserId + TokenHash | da | bez filtera |
| TransportAssignmentHistories | AssignedByUserId | ne | bez filtera |
| TransportAssignmentHistories | DriverId | ne | bez filtera |
| TransportAssignmentHistories | VehicleId | ne | bez filtera |
| TransportAssignmentHistories | TransportOrderId + AssignedAtUtc | ne | bez filtera |
| TransportExpenses | RecordedByUserId | ne | bez filtera |
| TransportExpenses | ExpenseCategoryId + ExpenseDate | ne | bez filtera |
| TransportExpenses | TransportOrderId + ExpenseDate | ne | bez filtera |
| TransportOrders | CreatedByUserId | ne | bez filtera |
| TransportOrders | ClientId + PlannedStartAtUtc | ne | bez filtera |
| TransportOrders | Status + PlannedStartAtUtc | ne | bez filtera |
| TransportOrders | DriverId + PlannedStartAtUtc + PlannedEndAtUtc | ne | bez filtera |
| TransportOrders | VehicleId + PlannedStartAtUtc + PlannedEndAtUtc | ne | bez filtera |
| TransportStatusHistories | ChangedByUserId | ne | bez filtera |
| TransportStatusHistories | TransportOrderId + ChangedAtUtc | ne | bez filtera |
| Users | Email | da | `[IsDeleted] = 0` |
| UserSettings | UserId | da | bez filtera |
| Vehicles | RegistrationExpiryDate | ne | bez filtera |
| Vehicles | RegistrationPlate | da | `[IsDeleted] = 0` |

## Enumeracije

Sve nove enumeracije mapiraju se kao SQL int; nullable Role i PreviousStatus ostaju nullable. Nisu kreirane zasebne enum tabele.

| Enum | Vrijednosti |
|---|---|
| UserRole | Owner = 1, Dispatcher = 2, Driver = 3 |
| TransportOrderStatus | Draft = 0, Planned = 1, Assigned = 2, InProgress = 3, Completed = 4, Closed = 5, Cancelled = 6 |
| CmrReviewStatus | PendingReview = 0, Accepted = 1, Rejected = 2 |
| NotificationType | CmrSubmitted = 1, CmrRejected = 2, VehicleRegistrationExpiring = 3 |
| ThemeType | Light = 0, Dark = 1 |

## SQL check constraints

Konfigurisano je 26 check ograničenja kroz ToTable(..., table => table.HasCheckConstraint(...)). SQL je generisan i pregledan bez izvršavanja. Ona ne zamjenjuju buduću FluentValidation i autorizaciju.

### CmrDocuments

- `CK_CmrDocuments_FileSize`: `[FileSizeBytes] > 0 AND [FileSizeBytes] <= 10485760`

- `CK_CmrDocuments_ReviewDetails`: `([ReviewStatus] = 0 AND [ReviewedByUserId] IS NULL AND [ReviewedAtUtc] IS NULL AND [RejectionReason] IS NULL) OR ([ReviewStatus] = 1 AND [ReviewedByUserId] IS NOT NULL AND [ReviewedAtUtc] IS NOT NULL AND [RejectionReason] IS NULL) OR ([ReviewStatus] = 2 AND [ReviewedByUserId] IS NOT NULL AND [ReviewedAtUtc] IS NOT NULL AND [RejectionReason] IS NOT NULL)`

- `CK_CmrDocuments_ReviewStatus`: `[ReviewStatus] IN (0, 1, 2)`

- `CK_CmrDocuments_VersionNumber`: `[VersionNumber] >= 1`

### CompanySettings

- `CK_CompanySettings_Singleton`: `[Id] = 1`

### Notifications

- `CK_Notifications_EventReference`: `([Type] IN (1, 2) AND [CmrDocumentId] IS NOT NULL AND [VehicleId] IS NULL AND [RegistrationExpiryDate] IS NULL) OR ([Type] = 3 AND [CmrDocumentId] IS NULL AND [VehicleId] IS NOT NULL AND [RegistrationExpiryDate] IS NOT NULL)`

- `CK_Notifications_Type`: `[Type] IN (1, 2, 3)`

### TransportExpenses

- `CK_TransportExpenses_Amount`: `[Amount] >= 0`

### TransportOrders

- `CK_TransportOrders_ActualInterval`: `[ActualEndAtUtc] IS NULL OR ([ActualStartAtUtc] IS NOT NULL AND [ActualEndAtUtc] >= [ActualStartAtUtc])`

- `CK_TransportOrders_AgreedPrice`: `[AgreedPrice] >= 0`

- `CK_TransportOrders_EndingMileage`: `[EndingMileageKm] IS NULL OR [EndingMileageKm] >= 0`

- `CK_TransportOrders_LoadingCoordinates`: `([LoadingLatitude] IS NULL AND [LoadingLongitude] IS NULL) OR ([LoadingLatitude] IS NOT NULL AND [LoadingLongitude] IS NOT NULL)`

- `CK_TransportOrders_LoadingLatitude`: `[LoadingLatitude] IS NULL OR [LoadingLatitude] BETWEEN -90 AND 90`

- `CK_TransportOrders_LoadingLongitude`: `[LoadingLongitude] IS NULL OR [LoadingLongitude] BETWEEN -180 AND 180`

- `CK_TransportOrders_PlannedInterval`: `[PlannedEndAtUtc] > [PlannedStartAtUtc]`

- `CK_TransportOrders_RouteCoordinates`: `[RouteDistanceKm] IS NULL OR ([LoadingLatitude] IS NOT NULL AND [LoadingLongitude] IS NOT NULL AND [UnloadingLatitude] IS NOT NULL AND [UnloadingLongitude] IS NOT NULL)`

- `CK_TransportOrders_RouteDistance`: `[RouteDistanceKm] IS NULL OR [RouteDistanceKm] >= 0`

- `CK_TransportOrders_Status`: `[Status] IN (0, 1, 2, 3, 4, 5, 6)`

- `CK_TransportOrders_UnloadingCoordinates`: `([UnloadingLatitude] IS NULL AND [UnloadingLongitude] IS NULL) OR ([UnloadingLatitude] IS NOT NULL AND [UnloadingLongitude] IS NOT NULL)`

- `CK_TransportOrders_UnloadingLatitude`: `[UnloadingLatitude] IS NULL OR [UnloadingLatitude] BETWEEN -90 AND 90`

- `CK_TransportOrders_UnloadingLongitude`: `[UnloadingLongitude] IS NULL OR [UnloadingLongitude] BETWEEN -180 AND 180`

### TransportStatusHistories

- `CK_TransportStatusHistories_NewStatus`: `[NewStatus] IN (0, 1, 2, 3, 4, 5, 6)`

- `CK_TransportStatusHistories_PreviousStatus`: `[PreviousStatus] IS NULL OR [PreviousStatus] IN (0, 1, 2, 3, 4, 5, 6)`

- `CK_TransportStatusHistories_StatusChange`: `[PreviousStatus] IS NULL OR [PreviousStatus] <> [NewStatus]`

### Users

- `CK_Users_Role`: `[Role] IS NULL OR [Role] IN (1, 2, 3)`

### UserSettings

- `CK_UserSettings_Theme`: `[Theme] IN (0, 1)`

## Bitne odluke i granice odgovornosti

- Driver.UserId je opcionalan, ali jedinstven kada nije null. Profil se može evidentirati prije računa; odgovarajuća Driver uloga i aktivnost računa provjeravat će se u #2/#19. Ime u profilu je izvor za transportne evidencije; nema automatske dvosmjerne sinhronizacije.
- TransportOrder.DriverId i VehicleId su opcionalni do dodjele. Statusi Assigned, InProgress, Completed i Closed moraju kasnije zahtijevati oba resursa kroz handler. Takvi prelazi i provjere drugih evidencija nisu implementirani u modelu.
- StatusHistories čuvaju autora i vrijeme zatvaranja/otkazivanja bez dupliciranja tih podataka na nalogu. AssignmentHistories čuvaju prethodne kombinacije; trenutna dodjela ostaje na nalogu. Otkazivanje nije soft delete i ne uklanja historijske reference.
- CmrDocuments sadrži jedan zapis po verziji. Jedinstvenost TransportOrderId + VersionNumber važi i za soft-deleted zapise. Pregled je odvojen od statusa naloga. Provjera nepraznog obrazloženja odbijanja, stvarnog formata fajla, autorizovanog preuzimanja i bezbjednog StorageKey pripada kasnijim validatorima/handlerima.
- Cijene i troškovi su decimal(18,2) u BAM. Profit i zbir troškova se izračunavaju. Nema redundantnih finansijskih kolona niti FK prema Currency u transportnim nalozima; postojeći konverter ostaje zasebna funkcionalnost.
- DeduplicationKey + RecipientUserId je jedinstven bez IsDeleted filtera. Obavijest čuva konkretan CmrDocumentId ili VehicleId i historijski datum isteka registracije. ReadAtUtc određuje pročitanost; nema IsRead ni redundantnog TransportOrderId.
- CompanySettings.Id koristi ValueGeneratedNever i CHECK Id=1. Time se dozvoljava najviše jedan zapis, ali se njegovo postojanje ne garantuje. CLR Id nema automatsku vrijednost 1: budući seed/handler mora koristiti Constraints.SingletonId. Postavke firme nemaju FK veze niti služe za multitenancy.
- IsEnabled=true kod novih evidencija postavljen je u CLR modelu, prema starteru, bez novog SQL defaulta. Time eksplicitno false ostaje upisivo. Enum defaulti su Draft, PendingReview i Light; poslovni UserRole nema default.
- Role je privremeno nullable. IsAdmin, IsManager i IsEmployee i dalje određuju postojeću autorizaciju. JWT, javna registracija i profil DTO-i nisu prošireni Role poljem, niti je kreiran Owner. Konačno usklađivanje je predmet #19.

## Soft delete, historijski podaci i konkurentnost

Restrict sprečava fizičko brisanje roditelja s referencama; ne sprečava IsDeleted=true. Globalni filter je sačuvan na svim entitetima. Required navigacija i INNER JOIN mogu sakriti historijske rezultate ako je roditelj soft-deleted, čak i kada dječiji zapis nije obrisan. Budući historijski upiti i provjere brisanja moraju namjerno koristiti IgnoreQueryFilters gdje je opravdano, uz zasebnu provjeru prava, vlasništva i poslovnog opsega. To nije dozvola za zaobilaženje autorizacije.

Dodatna InMemory provjera pokazala je da Remove nad roditeljem s učitanim obaveznim dependent zapisom i Restrict vezom EF može odbiti odmah, prije SaveChanges soft-delete konverzije. Prvi pokušaj te dijagnostičke provjere očekivao je soft delete povezanog klijenta i zato je odbijen. Model nije mijenjan: provjera je razdvojena na očekivano odbijanje uklanjanja povezanog klijenta i uspješan soft delete nepovezanog klijenta. Handleri moraju prvo provjeriti poslovne reference, ne oslanjati se na to koji su entiteti trenutno učitani u ChangeTracker.

Provjere vremenskog preklapanja koriste existing.PlannedStartAtUtc < requestedEnd && requestedStart < existing.PlannedEndAtUtc, izostavljaju Cancelled i vlastiti Id kod izmjene. Dodirni intervali nisu konflikt. Indeksi pomažu pretrazi, ali ne zaključavaju konkurentne dodjele različitih naloga. Potrebna je naknadna transakcijska zaštita.

Promjena statusa ili resursa i upis historije moraju biti atomski. Ponovljena identična dodjela ili zatvaranje ne stvaraju novu historiju. CMR verzionisanje mora obraditi konkurentne upise i dozvoliti novu verziju samo nakon odbijanja; zatvaranje traži Completed i prihvaćenu posljednju važeću verziju.

Registracija vozila mora važiti do kraja datuma završetka transporta u Europe/Sarajevo, ne prema proizvoljnom UTC datumu. Scheduler, slanje obavijesti, PDF/QR, routing i provjera aktivnosti resursa još nisu implementirani. Audit korisnički ID-evi u budućim handlerima potiču od autentifikovanog korisnika.

## ER dijagram implementiranog modela

Dijagram prikazuje svih 17 tabela i sve FK veze. Isprekidana linija predstavlja neidentificirajuću vezu: FK nije dio PK. Opcionalnost lijevog kraja odgovara nullable FK; svi roditelji mogu imati nula povezanih zapisa. U blokovima su prikazani PK/FK i ključna poslovna polja; kompletan registar atributa je iznad.

```mermaid
erDiagram
    Clients {
        int Id PK
        string Name
    }
    CmrDocuments {
        int Id PK
        CmrReviewStatus ReviewStatus
        int ReviewedByUserId FK "nullable"
        int TransportOrderId FK
        int UploadedByUserId FK
        int VersionNumber
    }
    CompanySettings {
        int Id PK
        string Name
    }
    Currencies {
        int Id PK
        string Code
        string Name
    }
    Drivers {
        int Id PK
        int UserId FK "nullable"
    }
    ExchangeRates {
        int Id PK
        int CurrencyId FK
        decimal RateToBase
        DateTime ValidFromUtc
    }
    ExpenseCategories {
        int Id PK
        string Name
    }
    Notifications {
        int Id PK
        int CmrDocumentId FK "nullable"
        string DeduplicationKey
        DateTime ReadAtUtc "nullable"
        int RecipientUserId FK
        DateOnly RegistrationExpiryDate "nullable"
        NotificationType Type
        int VehicleId FK "nullable"
    }
    PasswordResetTokens {
        int Id PK
        string TokenHash
        int UserId FK
    }
    RefreshTokens {
        int Id PK
        string TokenHash
        int UserId FK
    }
    TransportAssignmentHistories {
        int Id PK
        int AssignedByUserId FK
        int DriverId FK
        int TransportOrderId FK
        int VehicleId FK
    }
    TransportExpenses {
        int Id PK
        decimal Amount
        int ExpenseCategoryId FK
        int RecordedByUserId FK
        int TransportOrderId FK
    }
    TransportOrders {
        int Id PK
        decimal AgreedPrice
        int ClientId FK
        int CreatedByUserId FK
        int DriverId FK "nullable"
        TransportOrderStatus Status
        int VehicleId FK "nullable"
    }
    TransportStatusHistories {
        int Id PK
        int ChangedByUserId FK
        TransportOrderStatus NewStatus
        TransportOrderStatus PreviousStatus "nullable"
        int TransportOrderId FK
    }
    Users {
        int Id PK
        UserRole Role "nullable"
    }
    UserSettings {
        int Id PK
        ThemeType Theme
        int UserId FK
    }
    Vehicles {
        int Id PK
        DateOnly RegistrationExpiryDate
    }
    Users |o..o{ CmrDocuments : "ReviewedByUserId"
    TransportOrders ||..o{ CmrDocuments : "TransportOrderId"
    Users ||..o{ CmrDocuments : "UploadedByUserId"
    Users |o..o| Drivers : "UserId"
    Currencies ||..o{ ExchangeRates : "CurrencyId"
    CmrDocuments |o..o{ Notifications : "CmrDocumentId"
    Users ||..o{ Notifications : "RecipientUserId"
    Vehicles |o..o{ Notifications : "VehicleId"
    Users ||..o{ PasswordResetTokens : "UserId"
    Users ||..o{ RefreshTokens : "UserId"
    Users ||..o{ TransportAssignmentHistories : "AssignedByUserId"
    Drivers ||..o{ TransportAssignmentHistories : "DriverId"
    TransportOrders ||..o{ TransportAssignmentHistories : "TransportOrderId"
    Vehicles ||..o{ TransportAssignmentHistories : "VehicleId"
    ExpenseCategories ||..o{ TransportExpenses : "ExpenseCategoryId"
    Users ||..o{ TransportExpenses : "RecordedByUserId"
    TransportOrders ||..o{ TransportExpenses : "TransportOrderId"
    Clients ||..o{ TransportOrders : "ClientId"
    Users ||..o{ TransportOrders : "CreatedByUserId"
    Drivers |o..o{ TransportOrders : "DriverId"
    Vehicles |o..o{ TransportOrders : "VehicleId"
    Users ||..o{ TransportStatusHistories : "ChangedByUserId"
    TransportOrders ||..o{ TransportStatusHistories : "TransportOrderId"
    Users ||..o| UserSettings : "UserId"
```

## Odstupanja od ranijeg ER modela v1.1

Postojeći dokument dokumenti/model/TransCore_ER_Dijagram.png ostao je sačuvan i pregledan. Nova specifikacija mijenja sljedeće:

- Umjesto jedne TransportAssignment evidencije s unique TransportOrderId, trenutni DriverId/VehicleId su na nalogu, a historija u TransportAssignmentHistories (1:N).
- TransportDocument + DocumentVersion zamijenjeni su jednim CmrDocumentEntity zapisom po verziji, direktno vezanim za nalog.
- Cargo i RoutePoint nisu posebni entiteti; nalog sadrži CargoDescription, dvije adrese, opcionalne koordinate i udaljenost. Težina tereta i višestruka stajanja nisu dio odobrene specifikacije.
- OrderNumber nije zasebna kolona; buduća oznaka može se formatirati iz Id. ClosedAt/ClosedByUserId čuvaju se kroz historiju statusa. Stvarni termini su ActualStartAtUtc/ActualEndAtUtc, kilometraža EndingMileageKm.
- Theme je u UserSettings, a ne u Users. Role je privremeno nullable uz postojeće Market oznake.
- Notification nema direktni TransportOrderId ni IsRead; koristi CMR/vozilo, ReadAtUtc i deduplikaciju.
- CostCategory/TransportCost nazivima odgovaraju ExpenseCategory/TransportExpense. RegistrationNumber postaje RegistrationPlate, LicenseNumber postaje DrivingLicenseNumber; aktivnost evidencija označava IsEnabled.
- Dijagram sada uključuje zadržane Currency, ExchangeRate i tokene autentifikacije.

## Povezanost s GitHub Issues

| Issue | Domenska osnova |
|---|---|
| #1 | ClientEntity |
| #2 | DriverEntity, MarketUserEntity |
| #3 | VehicleEntity |
| #4 | TransportOrderEntity, ClientEntity, koordinate i udaljenost |
| #5 | Trenutna dodjela i TransportAssignmentHistoryEntity |
| #6 | Planirani intervali i indeksi resursa |
| #7 | RegistrationExpiryDate, PlannedEndAtUtc |
| #8 | TransportOrderStatus i TransportStatusHistoryEntity |
| #9 | Driver veza, stvarni termini i kilometraža |
| #10 | CmrDocumentEntity, verzije i file metadata |
| #11 | CmrReviewStatus, autor pregleda i razlog odbijanja |
| #12 | Status naloga, posljednji CMR i historija statusa |
| #13 | TransportExpenseEntity, ExpenseCategoryEntity |
| #14 | AgreedPrice i Amount; izvedeni finansijski rezultat |
| #15 | PlannedStartAtUtc, ExpenseDate, ClientId |
| #16 | Podaci naloga i CompanySettingsEntity |
| #17 | Nalozi, klijenti, troškovi i kategorije |
| #18 | Statusi, termini, registracija, CMR i obavijesti |
| #19 | MarketUserEntity.Role, UserRole, DriverEntity |
| #20 | CompanySettingsEntity, UserSettingsEntity, ThemeType |
| #21 | NotificationEntity, NotificationType, DeduplicationKey |
| #22 | FK, nullable mapiranje, Constraints i SQL integritet |
| #23 | Kompletan model za budući seed |
| #24 | Osnova budućih testova poslovnih pravila |
| #25 | Cancelled, historija statusa i dodjele |

Nijedan Issue nije zatvoren ili označen završenim ovom implementacijom.

## Provjere i njihova ograničenja

- dotnet build Market.Backend/Market.Backend.sln --no-restore --nologo: uspješno, 0 upozorenja, 0 grešaka.
- dotnet test Market.Backend/Market.Backend.sln --no-build --no-restore --nologo --verbosity quiet: 48 uspješnih, 0 neuspješnih, 0 preskočenih. Testovi nisu mijenjani; integracijski host koristi IntegrationTests/InMemory, a ne TransCoreDev.
- Privremeni ModelProbe izvan repozitorija koristi SQL Server provider i IDesignTimeModel. Interceptor zabranjuje otvaranje konekcije. Provjereno: 17 entiteta, 17 DbSetova, 21 poslovni FK, 26 check constraints, PK, nullable mapiranje, one-to-one, unique/filter indeksi, enum/date tipovi, decimalna preciznost, UTC konverteri, query filteri, singleton i odsustvo shadow svojstava/dupliranih indeksa. GenerateCreateScript je uspješno generisao SQL bez izvršavanja i bez upozorenja modela.
- Dodatna privremena InMemory provjera potvrdila je IReadOnlyCollection relationship fixup, CreatedAtUtc/ModifiedAtUtc audit, soft delete nepovezanog klijenta i vidljivost kroz globalni filter/IgnoreQueryFilters. Potvrđeno je očekivano odbijanje Remove za povezani učitani graf. Nije pokretan DatabaseInitializer.
- Svih 87 svojstava iz tabelarnih zahtjeva upoređeno je s EF metapodacima (tip, nullability i navedene dužine).
- git diff --check i posebna provjera whitespace/konflikt markera u novim datotekama: uspješno.
- Frontend nije mijenjan u ovoj fazi i njegov build nije ponavljan.
- SQL Server nije korišten za izvršenje DDL-a, FK/check ograničenja niti konkurentnih transakcija. InMemory testovi ne dokazuju njihovo ponašanje na SQL Serveru. Aplikacija nije ručno pokretana.

## Migracije i otvorene odluke

Historijske migracije i ModelSnapshot nisu izmijenjeni niti je kreirana nova migracija. Fizička SQL šema nije usklađena s ovim modelom. DatabaseInitializer pri redovnom pokretanju poziva MigrateAsync, pa API ne treba pokretati radi provjere prije posebno odobrenog plana migracija.

Otvorena poslovna odluka: mogućnost izmjene troškova nakon zatvaranja naloga potvrđuje se kroz #13. Nije unaprijed zabranjena SQL ograničenjem. Konačno usklađivanje uloga/autorizacije pripada #19, početni podaci i eksplicitna inicijalizacija vlasnika #23.

Sljedeći korak je korisnikov pregled modela i zasebno odobrenje strategije migracije uz očuvanje podataka. Commit, push, PR, merge i promjene GitHub Issues nisu izvršeni.
