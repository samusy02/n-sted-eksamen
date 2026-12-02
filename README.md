# Nøsted & AS – webapplikasjon for service og kundebehandling

ASP.NET Core MVC-applikasjon for Nøsted & AS. Ansatte kan registrere kunder, ta imot serviceordrer, fylle ut serviceskjemaer og fullføre ordrer. Applikasjonen og MariaDB-databasen kjører sammen i Docker med Docker Compose.

Prosjektet ble opprinnelig utviklet av gruppe 10 i IS-202 (2023) og er videreutviklet i 2026 som forbedret innlevering (se [Bidragsytere](#bidragsytere) og [Endringer i 2026](#endringer-i-2026)).

---

## Innhold

1. [Kom i gang (for sensor)](#kom-i-gang-for-sensor)
2. [Brukere og roller](#brukere-og-roller)
3. [Funksjonalitet og navigasjon](#funksjonalitet-og-navigasjon)
4. [Arkitektur](#arkitektur)
5. [Sikkerhet](#sikkerhet)
6. [Testing](#testing)
7. [Konfigurasjon](#konfigurasjon)
8. [Utvikling uten Docker](#utvikling-uten-docker)
9. [Arbeidsflyt i GitHub](#arbeidsflyt-i-github)
10. [Endringer i 2026](#endringer-i-2026)
11. [Videre arbeid](#videre-arbeid)
12. [Bidragsytere](#bidragsytere)

---

## Kom i gang (for sensor)

Fungerer likt på **macOS** og **Windows** (og Linux). Det eneste som må være installert er Docker.

### Forutsetninger

- [Docker Desktop](https://www.docker.com/products/docker-desktop/) (startet og kjørende)
- Git (eller last ned repoet som zip fra GitHub)

### Start applikasjonen

Åpne Terminal (macOS) eller PowerShell (Windows):

```bash
git clone https://github.com/samusy02/n-sted-eksamen.git
cd n-sted-eksamen
docker compose up --build
```

Første gang tar det noen minutter (Docker laster ned .NET- og MariaDB-images og bygger appen). Applikasjonen er klar når loggen viser `Now listening on: http://[::]:8080`.

Åpne **http://localhost:8080** og logg inn med:

| E-post | Passord | Rolle |
|---|---|---|
| `admin@nosted.no` | `Admin12345` | Admin |

### Stoppe og nullstille

```bash
docker compose down        # stopper containerne, data i databasen beholdes
docker compose down -v     # stopper og sletter databasen (starter helt på nytt neste gang)
```

### Hvis noe ikke virker

| Problem | Løsning |
|---|---|
| `port is already allocated` for 8080 | Endre `"8080:8080"` til f.eks. `"8081:8080"` i `docker-compose.yml` og åpne http://localhost:8081 |
| `Cannot connect to the Docker daemon` | Start Docker Desktop og vent til den sier «running» |
| Innlogging fungerer ikke etter endring av admin-passord | Admin opprettes bare første gang. Kjør `docker compose down -v` og start på nytt |

### Hva skjer ved oppstart

1. `db` (MariaDB 11) starter. En healthcheck sjekker at databasen er klar.
2. `web` (appen) starter først når databasen er «healthy» (`depends_on: condition: service_healthy`).
3. Appen kjører alle EF Core-migrasjoner (`Database.Migrate()`), slik at tabellene opprettes automatisk i en tom database.
4. Appen oppretter admin-brukeren hvis den ikke finnes (se `Nsted/Program.cs`).

---

## Brukere og roller

Applikasjonen har to roller, lagret i kolonnen `Role` i tabellen `Users`:

| Rolle | Tilgang |
|---|---|
| **Admin** | Alt en ansatt kan, og i tillegg registrere nye brukere (`/Account/Register`) |
| **Ansatt** | Kundebehandling, service, arbeidsdokumenter og lagerbeholdning |

- **Forhåndsdefinert bruker:** `admin@nosted.no` / `Admin12345` (rolle Admin) opprettes automatisk ved første oppstart. E-post og passord kan endres med miljøvariabler (se [Konfigurasjon](#konfigurasjon)).
- **Nye brukere** opprettes av en innlogget admin via brukerikonet → «Registrer ny bruker» (`/Account/Register`) (krever gyldig e-post og passord på minst 8 tegn). Nye brukere får rollen **Ansatt**.
- Det finnes ingen åpen selvregistrering. En ansatt som prøver å åpne registreringssiden, får siden «Ingen tilgang».
- Uinnloggede brukere sendes til innloggingssiden for alle sider unntatt innlogging.

---

## Funksjonalitet og navigasjon

Etter innlogging kommer brukeren til forsiden. Navigasjonsmenyen øverst har fire hovedvalg:

```text
Innlogging (/Account/Login)
   └── Forside – «Administrativ side» (/Home/Homepage)
         ├── Service
         │     ├── Registrering          – registrer ny kunde eller eksisterende kunde + serviceordre
         │     ├── Nytt Serviceskjema    – serviceskjema for ny eller eksisterende kunde
         │     └── Ferdige Ordrer        – liste over fullførte ordrer
         ├── Lagerbeholdning             – ikke ferdig, se Videre arbeid
         ├── Arbeidsdokumenter
         │     ├── Registrering skjema   – liste over registreringer → vis / rediger / slett
         │     └── Service skjema        – liste over serviceskjemaer → vis / rediger / slett / fullfør
         ├── Kundebehandling
         │     ├── Legg til kunde        (/kunder/ny)
         │     └── Liste over kunder     (/kunder) – søk, rediger, slett
         └── Brukerikon (øverst til høyre) – innlogget bruker, «Logg ut» og «Registrer ny bruker» (bare Admin)
```

### Typisk arbeidsflyt

1. **Kunde kommer inn med utstyr:** *Service → Registrering*. Fyll inn kunde og serviceordre (eller velg eksisterende kunde). Ordrenummer genereres med knappen i skjemaet.
2. **Mekaniker utfører service:** *Service → Nytt Serviceskjema*. Registrer reparasjon, brukte deler, arbeidstimer og signaturer.
3. **Oppfølging:** *Arbeidsdokumenter → Registrering skjema / Service skjema*. Se, rediger eller slett.
4. **Ferdig:** trykk **Fullfør** på et serviceskjema. Ordren flyttes til *Service → Ferdige Ordrer*.
5. **Kunderegister:** *Kundebehandling*. Legg til, søk, rediger og slett kunder.

### Skjemaer og validering

Kundeskjemaet (legg til / rediger) og registreringsskjemaet for brukere valideres både i nettleseren (jQuery Validation) og på serveren (`ModelState.IsValid`). Feilmeldingene er på norsk og vises under hvert felt, f.eks. «Fornavn må fylles ut», «Ugyldig e-postadresse», «Telefonnummer må ha 8 siffer» og «Passordet må ha minst 8 tegn».

---

## Arkitektur

### Teknologier

| Del | Teknologi |
|---|---|
| Rammeverk | ASP.NET Core MVC, .NET 10 |
| Database | MariaDB 11 (Docker) |
| ORM | Entity Framework Core 9 med Pomelo MySQL-provider |
| Autentisering | Cookie-autentisering med claims (e-post og rolle) |
| Passord | BCrypt (`BCrypt.Net-Next`) |
| Frontend | Razor views, Bootstrap, egen CSS, jQuery Validation |
| Tester | xUnit |
| Containere | Docker, Docker Compose |
| CI | GitHub Actions |

### Mappestruktur

```text
n-sted-eksamen/
├── docker-compose.yml          # MariaDB + webapp
├── Nsted.sln
├── .github/workflows/dotnet.yml  # CI: restore, build, test, docker build
├── Nsted/                      # Webapplikasjonen
│   ├── Program.cs              # Oppsett: tjenester, middleware, migrering og admin-bruker
│   ├── Dockerfile              # Multi-stage build (.NET SDK → ASP.NET runtime)
│   ├── Controllers/            # Account, Ansatt, Home, Kunde
│   ├── Models/                 # Entiteter (Kunde, Registrering, ServiceSkjema, FullførtOrdre, User) og ViewModels
│   ├── Views/                  # Razor views per kontroller + Shared/_Layout
│   ├── Data/NstedDbContext.cs  # EF Core DbContext
│   ├── Migrations/             # EF Core-migrasjoner (kilden til databaseskjemaet)
│   ├── Services/UserService.cs # Hashing og verifisering av passord
│   └── wwwroot/                # CSS, JavaScript, bilder
└── Nsted.Tests/                # Enhetstester (xUnit)
```

### MVC – ansvarsfordeling

- **Model:** entitetene i `Models/` speiler tabellene i databasen. `KundeViewModel` og `UserRegistrationModel` er skjemamodeller som bare inneholder feltene brukeren skal fylle ut, med valideringsregler (DataAnnotations).
- **View:** Razor-views i `Views/` viser data og skjemaer. Tag helpers (`asp-for`, `asp-action`, `asp-validation-for`) genererer riktige URL-er, feltnavn, feilmeldinger og anti-forgery-token.
- **Controller:** tar imot forespørselen, validerer (`ModelState.IsValid`), leser/skriver via `NstedDbContext` og returnerer et view eller en redirect.

### Flyt for en forespørsel

```mermaid
sequenceDiagram
    participant B as Nettleser
    participant M as Middleware
    participant C as KundeController
    participant DB as MariaDB (EF Core)
    B->>M: POST /kunder/ny (skjema + anti-forgery-token)
    M->>M: Sikkerhetsheadere, routing, autentisering, autorisering
    M->>C: Add(KundeViewModel)
    C->>C: Modellbinding + validering (ModelState.IsValid)
    alt ugyldig
        C-->>B: Samme skjema med feilmeldinger
    else gyldig
        C->>DB: INSERT Kunder (parameterisert)
        C-->>B: Redirect til /kunder (Post-Redirect-Get)
    end
```

Middleware-rekkefølgen i `Program.cs`: sikkerhetsheadere → feilhåndtering (`UseExceptionHandler`/`UseHsts` utenfor Development) → `UseHttpsRedirection` → `UseStaticFiles` → `UseRouting` → `UseAuthentication` → `UseAuthorization` → kontrollerruter.

### Routing og HTTP-metoder

- **Konvensjonell routing** (`{controller=Home}/{action=Homepage}/{id?}`) brukes for `Ansatt`, `Home` og `Account`.
- **Attributt-routing** brukes i `KundeController`: `/kunder`, `/kunder/ny`, `/kunder/{id:int}/rediger`, `/kunder/{id:int}/slett`.
- **GET** brukes til å vise og lese data (lister, skjemaer, søk, ordrenummer-generering). **POST** brukes til alt som endrer data (opprette, redigere, slette, fullføre, logge ut).

### Database

- **Migrasjoner er kilden til skjemaet** (`Nsted/Migrations/`). Ved oppstart kjøres `Database.Migrate()`. Filen `Nsted/Data/SQL/Tables.sql` er fra 2023 og brukes ikke lenger.
- Tabeller: `Kunder`, `Registreringer`, `ServiceSkjemas`, `FullførteOrdrer`, `Users`.
- De fleste spørringer gjøres med LINQ gjennom EF Core. **Kundesøket** (`KundeController.List`) bruker en rå, parameterisert SQL-spørring med `FromSqlInterpolated`. Migrasjonen `LeggTilBrukerrolle` inneholder også en SQL-setning (`migrationBuilder.Sql`).

---

## Sikkerhet

| Trussel / tiltak | Hvordan det er løst | Hvor |
|---|---|---|
| **SQL injection** | EF Core sender alle verdier som SQL-parametre. Kundesøket bruker `FromSqlInterpolated`, der `{verdier}` blir parametre og ikke limes inn i SQL-strengen. Testet: søk på `' OR 1=1 --` gir ingen treff. | `KundeController.List` |
| **XSS** | Razor HTML-koder all utdata (`@Model...`, `@ViewData[...]`) automatisk. Ingen bruk av `Html.Raw` på brukerdata. | Alle views |
| **CSRF** | Globalt filter `AutoValidateAntiforgeryTokenAttribute`: alle POST-forespørsler må ha gyldig anti-forgery-token. Tag helpers legger tokenet inn i skjemaene automatisk. | `Program.cs` |
| **Autentisering** | Cookie-autentisering. Alle kontrollere unntatt innlogging krever innlogget bruker (`[Authorize]`). | `Program.cs`, kontrollerne |
| **Autorisering / roller** | Rollen lagres i databasen og legges som claim ved innlogging. Registrering av brukere krever `[Authorize(Roles = "Admin")]`. Manglende rolle gir siden «Ingen tilgang». | `AccountController` |
| **Passordlagring** | Passord hashes med BCrypt (med salt) og lagres aldri i klartekst. | `UserService` |
| **Passordkrav** | Minst 8 tegn og gyldig e-post ved registrering, validert på klient og server. | `UserRegistrationModel` |
| **Overposting** | Skjemaer bindes til ViewModels med bare tillatte felt. F.eks. settes `Registrert` av serveren og kan ikke sendes inn av brukeren. | `KundeViewModel` |
| **Hemmeligheter** | Ingen passord i `appsettings.json`. Lokalt brukes user secrets, i Docker miljøvariabler. | `appsettings.json`, `docker-compose.yml` |
| **Feilmeldinger** | Utenfor Development vises en generell feilside med forespørsels-ID, uten stack trace eller interne detaljer. | `Views/Shared/Error.cshtml` |
| **Sikkerhetsheadere** | `X-Content-Type-Options: nosniff` og `X-Frame-Options: DENY` (beskytter mot MIME-sniffing og clickjacking). | `Program.cs` |
| **Sårbare pakker** | `MySqlConnector` oppdatert til 2.6.2 (kjent sårbarhet GHSA-473q-m89c-ghf8 i 2.4.0). | `Nsted.csproj` |

> Merk: Standardpassordene i `docker-compose.yml` og for admin-brukeren er ment for lokal kjøring og sensur. I produksjon må de settes med miljøvariabler.

---

## Testing

### Enhetstester (xUnit)

Kjør alle testene fra rotmappen (krever .NET 10 SDK):

```bash
dotnet test
```

**Resultat 02.12.2026: 18 av 18 tester består.** Testene kjøres også automatisk i GitHub Actions på hver pull request.

| Testklasse | Mål | Logikk | Resultat |
|---|---|---|---|
| `ValideringTester` (9 tester) | Sikre at valideringsreglene stopper ugyldig input før det lagres | Lager `KundeViewModel`/`UserRegistrationModel` med gyldige og ugyldige verdier og validerer dem med `Validator.TryValidateObject` (samme regler som MVC bruker). Sjekker at feil oppstår på riktig felt. | Bestått |
| – gyldig kunde | Gyldige data gir ingen feil | | Bestått |
| – tomt fornavn | `[Required]` virker | | Bestått |
| – ugyldig e-post (`abc`, `ola@`) | `[EmailAddress]` virker | `[Theory]` med to verdier | Bestått |
| – telefonnummer med 3 og 9 siffer | `[Range]` krever 8 siffer | `[Theory]` med to verdier | Bestått |
| – passord på 7 tegn | `[StringLength(MinimumLength = 8)]` virker | | Bestått |
| – ulike passord | `[Compare]` virker | | Bestått |
| – gyldig registrering | Gyldige data gir ingen feil | | Bestått |
| `UserServiceTester` (4 tester) | Sikre at passord lagres trygt | Hasher passord med `UserService` og verifiserer riktig/feil passord | Bestått |
| – hash er ikke klartekst | | | Bestått |
| – riktig passord verifiseres | | | Bestått |
| – feil passord avvises | | | Bestått |
| – samme passord gir ulik hash | BCrypt bruker tilfeldig salt | | Bestått |
| `KundeControllerTester` (5 tester) | Sikre at kontrolleren håndterer skjemaer riktig | Kaller `KundeController` direkte med en EF Core InMemory-database (ingen MariaDB nødvendig) | Bestått |
| – ugyldig skjema | Skjemaet vises igjen, ingenting lagres | `ModelState.AddModelError` simulerer feilet validering | Bestått |
| – gyldig skjema | Kunden lagres, `Registrert` settes av serveren, sendes til listen | | Bestått |
| – rediger kunde som ikke finnes | Gir 404 Not Found | | Bestått |
| – rediger kunde | Skjemafelt oppdateres, `Registrert` beholdes (beskyttelse mot overposting) | | Bestått |
| – liste uten søk | Viser alle kunder | Søket med rå SQL testes manuelt (test 5–6), fordi InMemory ikke støtter SQL | Bestått |

### Manuelle funksjons- og sikkerhetstester

Gjennomført i nettleser (Safari, macOS) 01.12.2026, både med `dotnet run` og med `docker compose up`.

| # | Test | Forventet | Resultat |
|---|---|---|---|
| 1 | Legg til kunde med tomt fornavn, e-post `abc`, telefon `123` | Feilmeldinger under feltene, ingenting lagres | Bestått |
| 2 | Legg til gyldig kunde | Kunden vises i listen med registreringstid satt av serveren | Bestått |
| 3 | Rediger kunde (endre adresse) | Endringen lagres, registreringstid uendret | Bestått |
| 4 | Slett kunde | Kunden fjernes (POST med anti-forgery-token) | Bestått |
| 5 | Kundesøk på del av navn | Riktig kunde vises | Bestått |
| 6 | Kundesøk på `' OR 1=1 --` (SQL injection) | Ingen treff | Bestått |
| 7 | Registrer bruker med e-post `abc` og passord `123` | Feilmeldinger for e-post og passord | Bestått |
| 8 | Admin registrerer ny ansatt | Ansatt opprettes, admin forblir innlogget | Bestått |
| 9 | Ansatt åpner `/Account/Register` | Siden «Ingen tilgang» | Bestått |
| 10 | Uinnlogget bruker åpner `/kunder` | Sendes til innloggingssiden | Bestått |
| 11 | `docker compose up --build` med tom database | Tabeller opprettes, admin kan logge inn | Bestått |
| 12 | Appen kjører med databasepassord fra user secrets (ikke `appsettings.json`) | Kundelisten lastes | Bestått |
| 13 | *Service → Registrering*: trykk «Generer Ordrenummer» | Et unikt ordrenummer fylles inn | Bestått (etter rettelse fra POST til GET) |
| 14 | Fyll ut og send inn registrering (i Docker) | Registreringen vises under *Arbeidsdokumenter → Registrering skjema* | Bestått |

### Brukervennlighetstest

Gjennomført 02.12.2026 med én testperson som ikke var involvert i prosjektet. Testpersonen fikk fem oppgaver og løste dem uten hjelp, mens vi observerte og noterte kommentarer.

| # | Oppgave | Resultat |
|---|---|---|
| 1 | Logg inn som admin | Løst uten problemer |
| 2 | Legg til en ny kunde | Løst uten problemer |
| 3 | Finn kunden med søket og endre adressen | Løst uten problemer |
| 4 | Registrer en serviceordre for en ny kunde (med ordrenummer) | Løst uten problemer |
| 5 | Finn registreringen under *Arbeidsdokumenter* | Løst uten problemer |

**Tilbakemeldinger fra testpersonen**
- Positivt: likte designet og syntes siden var oversiktlig.
- Var usikker på om applikasjonen er for ansatte eller for kunder.
- Forsto ikke helt arbeidsprosessen for ansatte (registrering → serviceskjema → fullført ordre).
- Syntes det var rart å måtte fylle inn når servicen er ferdig allerede når serviceordren tas imot.

**Funn og tiltak**

| Funn | Tiltak |
|---|---|
| Kunde opprettet via *Service → Registrering* fikk registreringstid 01/01/0001 (denne veien satte ikke Registrert) | **Rettet:** serveren setter nå Registrert også her |
| Uklart hvem applikasjonen er for | Videre arbeid: tekst på innloggingssiden om at dette er et internt system for ansatte |
| Arbeidsprosessen var uklar | Beskrevet under Typisk arbeidsflyt. Videre arbeid: veiledning i appen |
| «Service ferdig» må fylles ut ved mottak | Videre arbeid: gjøre feltet valgfritt ved registrering |

### Kontinuerlig integrasjon

`.github/workflows/dotnet.yml` kjører på hver push og pull request mot `master`: `dotnet restore` → `dotnet build` → `dotnet test` → `docker build`. Pull requests merges først når sjekken er grønn.

---

## Konfigurasjon

Verdiene i `docker-compose.yml` har standardverdier, men kan overstyres med miljøvariabler eller en `.env`-fil i rotmappen (ikke sjekket inn i Git):

```env
DB_PASSWORD=et-sterkt-passord
ADMIN_EMAIL=admin@firma.no
ADMIN_PASSWORD=EtSterktPassord123
```

| Variabel | Brukes til | Standard |
|---|---|---|
| `DB_PASSWORD` | Root-passord i MariaDB og i appens tilkoblingsstreng | `nosted-db-passord` |
| `ADMIN_EMAIL` | E-post for admin-brukeren som opprettes ved oppstart | `admin@nosted.no` |
| `ADMIN_PASSWORD` | Passord for admin-brukeren | `Admin12345` |

I appen leses tilkoblingsstrengen fra `ConnectionStrings:DefaultConnection` (i Docker: miljøvariabelen `ConnectionStrings__DefaultConnection`) og admin-innloggingen fra `Admin:Email` / `Admin:Password`.

---

## Utvikling uten Docker

For utvikling med `dotnet run` (krever [.NET 10 SDK](https://dotnet.microsoft.com/download)):

```bash
# 1. Start bare databasen i Docker
docker run -d --name nsted-db -e MARIADB_ROOT_PASSWORD=<passord> -e MARIADB_DATABASE=NstedDb -p 3306:3306 mariadb:11

# 2. Lagre tilkoblingsstrengen som user secret (havner ikke i Git)
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "server=127.0.0.1;database=NstedDb;user=root;password=<passord>;" --project Nsted

# 3. Start appen (migrasjoner og admin-bruker opprettes automatisk)
dotnet run --project Nsted
```

Appen kjører da på http://localhost:5160.

### Nyttige EF Core-kommandoer

```bash
dotnet tool install --global dotnet-ef --version "9.0.*"   # én gang
dotnet ef migrations add <Navn> --project Nsted             # ny migrasjon etter modellendring
dotnet ef database update --project Nsted                   # kjør migrasjoner manuelt
```

---

## Arbeidsflyt i GitHub

- Arbeidet er planlagt som **GitHub Issues** med estimat, og fulgt opp på et **Projects-board** (Todo / In Progress / Done). Faktisk tidsbruk er kommentert på hvert issue.
- Hver endring er gjort på en egen branch (`feature/...`, `fix/...`, `chore/...`) med beskrivende commits, og merget via **pull request** med beskrivelse av hva, hvorfor og hvordan det er testet. `Closes #N` kobler PR-en til issuet.
- **GitHub Actions** bygger, tester og bygger Docker-imaget for hver pull request.

---

## Endringer i 2026

Videreutvikling av 2023-versjonen (se pull requests #12–#20 for detaljer):

| PR | Endring |
|---|---|
| #12, #13 | Ryddet repo (byggfiler, død kode, ubrukte pakker), oppgradert fra .NET 7 til .NET 10 og oppdatert GitHub Actions |
| #14 | `Program.cs` ryddet, riktige HTTP-metoder (POST for alt som endrer data), forklarende handlingsnavn, attributt-routing for kunder |
| #15 | Validering med DataAnnotations, `ModelState.IsValid`, feilmeldinger i views, klientvalidering og `KundeViewModel` mot overposting |
| #16 | Sikkerhet: anti-forgery globalt, user secrets, feilside uten stack trace, passordkrav, sikkerhetsheadere, oppdatert sårbar pakke |
| #17 | Docker Compose med MariaDB, automatisk migrering og admin-bruker ved oppstart |
| #18 | Roller (Admin/Ansatt) og «Ingen tilgang»-side |
| #19 | xUnit-testprosjekt og utvidet CI |
| #20 | Kundesøk med parameterisert SQL |
| – | Rettet ordrenummer-generering (GET i stedet for POST) |

---

## Videre arbeid

- **Kart:** vise kunders posisjon på kart (Leaflet/OpenStreetMap) med koordinater lagret i databasen.
- **Tjenestelag:** flytte databaselogikk fra kontrollerne til tjenester med grensesnitt (f.eks. `IKundeService`) registrert med dependency injection, og gjøre databasekallene asynkrone.
- **Dapper:** sammenligne EF Core med Dapper for lesespørringer (rapporter).
- **Validering av alle skjemaer:** registrering og serviceskjema bruker fortsatt entitetene direkte. De bør få egne ViewModels som kundeskjemaet.
- **Unik indeks på ordrenummer** for å hindre duplikater ved samtidige forespørsler.
- **Lagerbeholdning:** venter på API fra Nøsted.
- **Data Protection-nøkler** lagres i containeren. De bør lagres i et volum slik at brukere ikke logges ut når containeren bygges på nytt.
- **Datoformat i Docker:** containeren bruker standard (engelsk) kultur, så datoer vises som `12/02/2026`, og klokkeslett vises i UTC (én time bak norsk tid). Appen bør settes til norsk kultur (`nb-NO`) med `RequestLocalization`.
- **HTTPS i Docker** (sertifikat eller reverse proxy) for produksjon.
- **Brukervennlighetstesting** med reelle brukere fra Nøsted.

---

## Bidragsytere

| Navn | GitHub | Bidrag |
|---|---|---|
| **Samuel August Systad** | `samusy02`, `samuelsystad` | Opprinnelig gruppemedlem (2023) og videreutvikling i 2026 (alle endringer i [Endringer i 2026](#endringer-i-2026)) |

Opprinnelig utviklet av **gruppe 10, IS-202 (2023)**, Universitetet i Agder:

| Navn | GitHub |
|---|---|
| Andreas Wahl Iversen | `Andreaswiv` / `andreaswiv` |
| Daniel Vu | |
| Eskil Skaret | `Eskil Skaret` |
| Lamek Tesfazghi | |
| Samuel August Systad | `samuelsystad` |
| Simen Chan Amundsen | `Chamundsen` |

Bruk av KI i utviklingsprosessen er beskrevet i [docs/ki-bruk.md](docs/ki-bruk.md).
