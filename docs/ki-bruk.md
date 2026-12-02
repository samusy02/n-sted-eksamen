# Bruk av KI i prosjektet

## Logg

### 19.11.2026 – Steg 1: Rydding og oppgradering
- **Hva jeg brukte KI til:** Jeg brukte det til å få en forståelse av hva som måtte gjøres.
- **Hva jeg kontrollerte selv:** Jeg kontrollerte endringene med `git status`, `git diff` og `dotnet build`.
- **Hvor KI tok feil eller måtte korrigeres:** Jeg var nødt til å korrigere KI på at den ikke fikk med seg siste versjon av .NET og pakkene. Pomelo (MySQL-driveren) fantes ikke for EF Core 10, så vi måtte bruke EF Core 9.

### 25.11.2026 – Steg 2: Program.cs, HTTP-verb og routing
- **Hva jeg brukte KI til:** Å finne handlinger som endret data med GET, forstå hvorfor de bør være POST, og lære forskjellen på konvensjonell og attributt-routing.
- **Hva jeg kontrollerte selv:** `git diff` før hver commit, `dotnet build`, testet sletting og redigering i nettleseren, og ventet på grønn CI før merge.
- **Hvor KI tok feil eller måtte korrigeres:** Forslag om å redigere direkte i VS Code ga feil (linjeskift og innrykk forsvant), så vi gikk over til å endre bestemte linjer med `sed` fra terminalen.

### 01.12.2026 – Validering, sikkerhet, Docker, roller, tester, SQL-søk og README
- **Hva jeg brukte KI til:** Å prioritere arbeidet mot vurderingskriteriene, forklaringer av konsepter (overposting, CSRF, SQL injection, roller) og ferdige kommandoer og kode. På grunn av fristen skrev KI mye av koden og utkastet til README denne dagen.
- **Hva jeg kontrollerte selv:** Leste gjennom hver endring med `git diff`, bygget og kjørte `dotnet test` (13 av 13 tester består), testet manuelt i nettleseren (validering, SQL injection med `' OR 1=1 --`, roller og Docker), og leste og rettet README (bl.a. menynavnene).
- **Hvor KI tok feil eller måtte korrigeres:**
  - KI foreslo `--version 9.0.*` uten anførselstegn, noe som feilet i zsh.
  - `dotnet add package` valgte MySqlConnector 3.0.0. Vi vurderte at en ny hovedversjon var en risiko og valgte 2.6.2.
  - En foreslått `curl`-test fungerte ikke.
  - KI antok at kart var et krav. Jeg sjekket med faglærer og fikk vite at det ikke gjelder meg som tar eksamen på nytt.
  - KI fant en gammel feil: knappen for ordrenummer brukte GET, mens kontrolleren krevde POST.

## Refleksjon

### Fordeler
KI gjorde at jeg kom mye raskere fram, forklarte ting underveis, og fant feil jeg ikke hadde sett selv.

### Risiko
At jeg leverer kode jeg ikke forstår fullt ut, at KI foreslår feil (versjoner og kommandoer som ikke passer mitt system), og at KI ikke kjenner kravene mine (kartet).

### Kvalitetssikring
Jeg brukte tester, `git diff` før hver commit, pull requests med automatisk bygg og test (CI), og testet selv i nettleseren. Før muntlig eksamen går jeg gjennom alle PR-ene for å sikre at jeg kan forklare koden.