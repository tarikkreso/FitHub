# FitHub

FitHub je full-stack fitness aplikacija napravljena kroz .NET 8 backend i Angular frontend.

## Struktura projekta

- `FitHub.Backend/` - .NET 8 backend rjesenje
- `FitHub.Backend/FitHub.API/` - ASP.NET Core API i Swagger
- `FitHub.Backend/FitHub.Application/` - CQRS/MediatR komande, upiti, DTO-i i validacije
- `FitHub.Backend/FitHub.Domain/` - domenski entiteti
- `FitHub.Backend/FitHub.Infrastructure/` - EF Core, migracije, seed podaci i infrastrukturni servisi
- `FitHub.Backend/FitHub.Tests/` - xUnit testovi
- `FitHub.Frontend/rs1-frontend-2025-26/` - Angular frontend aplikacija
- `db-backups/` - backup i pomocni database materijali
- `dokumenti/` - projektna dokumentacija

## Preduslovi

Prije pokretanja instalirati:

- .NET SDK 8
- Node.js i npm
- SQL Server ili SQL Server Express/LocalDB
- Git

## Konfiguracija

Backend konfiguracija se nalazi u:

- `FitHub.Backend/FitHub.API/appsettings.json`
- `FitHub.Backend/FitHub.API/appsettings.Development.json`

Prije pokretanja provjeriti connection string i ostale lokalne postavke u `appsettings.Development.json`.
Tajne vrijednosti, kao sto su JWT kljucevi, Stripe kljucevi i produkcijski connection stringovi, treba drzati u environment varijablama ili lokalnim development konfiguracijama, a ne hardkodirati u source code.

Frontend environment konfiguracija se nalazi u:

- `FitHub.Frontend/rs1-frontend-2025-26/src/environments/environment.ts`
- `FitHub.Frontend/rs1-frontend-2025-26/src/environments/environment.staging.ts`
- `FitHub.Frontend/rs1-frontend-2025-26/src/environments/environment.prod.ts`

## Pokretanje backend-a

Iz root foldera projekta:

```powershell
cd FitHub.Backend
dotnet restore FitHub.Backend.sln
dotnet build FitHub.Backend.sln
dotnet run --project FitHub.API/FitHub.API.csproj
```

API se pokrece na:

- `http://localhost:5177`
- `https://localhost:7260`

Swagger je dostupan na:

- `http://localhost:5177/swagger`
- `https://localhost:7260/swagger`

## Pokretanje frontend-a

U novom terminalu, iz root foldera projekta:

```powershell
cd FitHub.Frontend/rs1-frontend-2025-26
npm install
npm start
```

Frontend aplikacija se pokrece na:

- `http://localhost:4200`

## Testiranje i build

Backend testovi:

```powershell
cd FitHub.Backend
dotnet test FitHub.Tests/FitHub.Tests.csproj
```

Backend build:

```powershell
cd FitHub.Backend
dotnet build FitHub.Backend.sln
```

Frontend build:

```powershell
cd FitHub.Frontend/rs1-frontend-2025-26
npm run build
```

Frontend testovi:

```powershell
cd FitHub.Frontend/rs1-frontend-2025-26
npm test
```

## Tipican lokalni workflow

1. Pokrenuti backend iz `FitHub.Backend/`.
2. Provjeriti Swagger na `http://localhost:5177/swagger`.
3. Pokrenuti frontend iz `FitHub.Frontend/rs1-frontend-2025-26/`.
4. Otvoriti aplikaciju na `http://localhost:4200`.
5. Prije commita pokrenuti relevantan build ili test za dio aplikacije koji je mijenjan.

## Napomene za razvoj

- Backend prati Clean Architecture i CQRS/MediatR pristup.
- API kontroleri trebaju ostati tanki i delegirati logiku u Application sloj.
- API ugovori trebaju koristiti DTO objekte, ne domenske entitete direktno.
- Frontend treba pratiti postojece Angular module, routing i lazy-loading pattern-e.
- Kod promjene korisnickog teksta provjeriti i translation fajlove u `public/i18n/`.
- Ne commitovati build output, lokalne IDE fajlove, logove, `node_modules` ili lokalne database backup fajlove koji nisu dio zadatka.
