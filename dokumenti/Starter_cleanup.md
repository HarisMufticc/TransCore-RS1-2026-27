# Čišćenje starter projekta — faza 1

Izmjene su pripremljene na grani `refactor/transcore-domain-foundation`, bez novih TransCore poslovnih entiteta.

## Opseg

Uklonjeni su katalog proizvoda, kategorije, promocije, favoriti, prodajne narudžbe i stavke, njihove EF konfiguracije, CQRS operacije, API kontroleri, seed podaci, Angular stranice, servisi, rute i isključivo povezani testovi. Iz zajedničkog dijalog servisa uklonjeni su samo specijalizovani prodajni dijalozi.

Zadržani su Currency i ExchangeRate sa seed podacima, konverterom, kursnom listom i testovima. Zadržani su MarketUserEntity, RefreshTokenEntity, PasswordResetTokenEntity, postojeće korisničke uloge i autentifikacija, kao i zajednička tehnička infrastruktura. Postojeći generički testovi lokalnog file storage servisa izdvojeni su iz uklonjene grupe ProductTests u FileStorageTests, bez dodavanja novih poslovnih testova.

## Migracije i baza

Postojeće migracije i DatabaseContextModelSnapshot nisu mijenjani. Snapshot još opisuje uklonjene prodajne entitete, pa više nije usklađen s trenutnim modelom. SQL Server baza nije mijenjana i njene postojeće tabele i podaci ostaju sačuvani.

DatabaseInitializer pri redovnom pokretanju API-ja poziva MigrateAsync. Redovno pokretanje API-ja i migracije nisu izvršavani u ovoj fazi. Usklađivanje relacijskog modela i migracija zahtijeva zasebno odobren korak; postojeći put pokretanja može prijaviti pending model changes.

## Provjere

- Backend build: uspješan, bez upozorenja i grešaka.
- Angular produkcijski build: uspješan; potrebno je mrežno preuzimanje postojećeg Google fonta.
- Backend testovi: 48 uspješnih, bez neuspješnih ili preskočenih testova. Integracijski testovi koriste IntegrationTests okruženje i EF InMemory; razvojna SQL baza nije korištena.
- Pretraga aktivnog izvornog koda nije pronašla reference na uklonjene prodajne entitete i module.
- Ručno testiranje u pregledniku i provjera relacijske baze nisu izvršeni.

Postojeća dokumentacija i ER model ostaju sačuvani. Opisi prodajnih funkcionalnosti u historijskoj dokumentaciji startera više ne predstavljaju aktivne module ove grane.
