# Puls

## Funksjonalitet

- **Pasientoversikt**: tabell med alle pasienter, med navn, alder, og tilstander.
- **Søk**: filtrer pasientlisten basert på navn eller ID
- **Legg til pasient**: navn, fødselsdato og tilstander. Tilstandene velges fra en liste med søk
- **Endre tilstander**: legg til eller fjern tilstander fra en pasient. Navn og fødselsdato kan ikke endres.
- **Slett pasient**: med bekreftelsesdialog
- **Innlogging**: logg inn og ut via Puls.Identity. Hele APIet krever innlogging.
- **Tilbakemeldinger**: korte meldinger når noe lykkes eller feiler, f.eks "Kunne ikke slette pasienten"

Det er *ikke* mulig å legge til *nye* tilstander i applikasjonen.

## Hva applikasjonen består av

### Frontend (`frontend/`)

- **Angular 22** med **Angular Material**: pasientliste, søk, dialoger for å legge til og endre pasienter, slette pasienter, og innlogging/utlogging.

### Backend (`backend/src/`)

- **Puls.AppHost**: Aspire-orkestrering som starter alle delene
- **Puls.ServiceDefaults**: felles oppsett for alle .NET-prosjektene (health checks, telemetri og service discovery)
- **Puls.Bff**: Backend for Frontend, og inngangsdøra for nettleseren. Håndterer innlogging (Duende.BFF), holder på tokens i en cookie-sesjon, og sender `/api`-kall videre til Api-et med YARP.
- **Puls.Identity**: Duende IdentityServer med ASP.NET Identity. Brukerene lagres i SQLite.
- **Puls.Api**: REST-API for pasienter og tilstander. Krever gyldig access token fra Puls.Identity
- **Puls.Data**: EF Core med entiteter, migrasjoner og seed-data. Bruker SQL Server

### Tester (`backend/tests/`)

- **Puls.Data.Tests**: enhetstester for Puls.Data
- **Puls.IntegrationTests**: integrasjonstester som starter hele løsningen med Aspire

### Slik henger det sammen

Nettleseren snakker bare med **Puls.Bff** (`https://localhost:5003`), som sender forespørslene videre:

- `/bff/*`: innlogging og utlogging, mot Puls.Identity
- `/api/*`: til Puls.Api, med brukerens access token. Api-et leser og lagrer data i SQL Server via Puls.Data (EF Core)
- Alt annet: til Angular (`ng serve`)

## Kjøring lokalt

### Forutsetninger

Installer følgende før du starter:

- **.NET SDK 10**
- **Node.js** (LTS-versjon)
- **En container-runtime**, for eksempel Docker. Den må kjøre når du starter applikasjonen.
- **Aspire CLI**:

  ```
  dotnet tool install --global Aspire.Cli --version 17.0.0
  ```

- **Utviklingssertifikat for https** (svar "Ja"/godta hvis du blir spurt):

  ```
  dotnet dev-certs https --trust
  ```

### Før førstegangskjøring
Lag brukerdatabasen for innlogging (brukerne `alice` og `bob`):

```
cd backend/src/Puls.Identity
dotnet run /seed
```

### Starte applikasjonen
```
cd backend
aspire run
```

Åpne **https://localhost:5003** og logg inn som `alice` / `Pass123$`

## Feilsøking
- **Portene 5001, 5003 og 4200** må være ledige
