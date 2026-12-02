# Investavimas API

REST API investavimo platformai: įmonės renka finansavimą etapais, o investuotojai į tuos etapus investuoja.

**Technologijos:** .NET 10, ASP.NET Core Web API, Entity Framework Core, SQLite, OpenAPI, Scalar.

## Srities objektai

```
Company (įmonė)
  └── FundingRound (finansavimo etapas, pvz. "Seed", "Series A")
        └── Investment (investicija)
```

Ryšiai yra 1:N. Ištrynus įmonę, kartu ištrinami jos etapai ir investicijos (cascade delete).

| Objektas | Laukai |
|---|---|
| Company | `id`, `name`, `description`, `industry`, `foundedYear`, `createdAt` |
| FundingRound | `id`, `companyId`, `name`, `targetAmount`, `deadline`, `createdAt` |
| Investment | `id`, `fundingRoundId`, `investorName`, `amount`, `comment`, `investedAt` |

## Paleidimas

Reikia tik [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone <repozitorijos-url>
cd Investavimas.Api
dotnet run
```

- API: `http://localhost:5062`
- Interaktyvi dokumentacija (Scalar): `http://localhost:5062/scalar`
- OpenAPI specifikacija: `http://localhost:5062/openapi/v1.json` (kopija – [openapi.json](openapi.json))

Pirmą kartą paleidus automatiškai sukuriama SQLite duomenų bazė `investavimas.db` su pradiniais duomenimis (3 įmonės, 4 etapai, 6 investicijos). Kad DB būtų sukurta iš naujo, ištrinkite `investavimas.db` ir paleiskite programą dar kartą.

## API metodai (15)

| # | Metodas | URL | Aprašymas | Atsakymai |
|---|---|---|---|---|
| 1 | GET | `/api/companies` | Įmonių sąrašas | 200 |
| 2 | GET | `/api/companies/{companyId}` | Viena įmonė | 200, 404 |
| 3 | POST | `/api/companies` | Sukurti įmonę | 201, 400, 422 |
| 4 | PUT | `/api/companies/{companyId}` | Atnaujinti įmonę | 200, 400, 404, 422 |
| 5 | DELETE | `/api/companies/{companyId}` | Ištrinti įmonę | 204, 404 |
| 6 | GET | `/api/companies/{companyId}/rounds` | Įmonės etapų sąrašas | 200, 404 |
| 7 | GET | `/api/companies/{companyId}/rounds/{roundId}` | Vienas etapas | 200, 404 |
| 8 | POST | `/api/companies/{companyId}/rounds` | Sukurti etapą | 201, 400, 404, 422 |
| 9 | PUT | `/api/companies/{companyId}/rounds/{roundId}` | Atnaujinti etapą | 200, 400, 404, 422 |
| 10 | DELETE | `/api/companies/{companyId}/rounds/{roundId}` | Ištrinti etapą | 204, 404 |
| 11 | GET | `/api/companies/{companyId}/rounds/{roundId}/investments` | Etapo investicijų sąrašas | 200, 404 |
| 12 | GET | `/api/companies/{companyId}/rounds/{roundId}/investments/{investmentId}` | Viena investicija | 200, 404 |
| 13 | POST | `/api/companies/{companyId}/rounds/{roundId}/investments` | Sukurti investiciją | 201, 400, 404, 422 |
| 14 | PUT | `/api/companies/{companyId}/rounds/{roundId}/investments/{investmentId}` | Atnaujinti investiciją | 200, 400, 404, 422 |
| 15 | DELETE | `/api/companies/{companyId}/rounds/{roundId}/investments/{investmentId}` | Ištrinti investiciją | 204, 404 |

### Atsakymų kodai

| Kodas | Kada |
|---|---|
| 200 OK | Sėkmingas GET arba PUT, grąžinamas objektas |
| 201 Created | Objektas sukurtas. `Location` antraštėje – naujo objekto URL |
| 204 No Content | Objektas ištrintas, atsakymo turinio nėra |
| 400 Bad Request | Užklausos neįmanoma perskaityti: sugadintas JSON, tuščias body, netinkamas tipas (tekstas vietoj skaičiaus) |
| 404 Not Found | Objektas nerastas arba nepriklauso nurodytam tėviniam objektui (pvz. `/companies/1/rounds/3`, kai etapas 3 priklauso įmonei 2) |
| 422 Unprocessable Entity | JSON perskaitytas, bet duomenys netinka validacijos taisyklėms (per trumpas pavadinimas, neigiama suma ir pan.) |

Visi atsakymai yra JSON (`application/json`). Klaidos grąžinamos [Problem Details](https://www.rfc-editor.org/rfc/rfc9457) formatu.

### Pavyzdys

```http
POST /api/companies
Content-Type: application/json

{ "name": "AgroInvest UAB", "description": "Ūkių technologijos", "industry": "Žemės ūkis", "foundedYear": 2023 }
```

```http
HTTP/1.1 201 Created
Location: http://localhost:5062/api/companies/4

{ "id": 4, "name": "AgroInvest UAB", "description": "Ūkių technologijos", "industry": "Žemės ūkis", "foundedYear": 2023, "createdAt": "2026-11-29T10:00:00Z" }
```

## Demonstracija (Postman)

1. Paleiskite API: `dotnet run`.
2. Postman'e: **Import** → [postman/Investavimas.postman_collection.json](postman/Investavimas.postman_collection.json).
3. Ant kolekcijos **Investavimas API** → **Run collection** → **Run**.

Kolekcija iš eilės sukuria, perskaito, atnaujina ir ištrina įmonę, etapą ir investiciją (visi 15 metodų), o tada patikrina klaidų atvejus: 404, 400 (sugadintas JSON, netinkamas tipas) ir 422 (validacija). Kiekviena užklausa turi testus, kurie tikrina statuso kodą, turinio tipą ir grąžintus duomenis. Kolekciją galima leisti pakartotinai – ji naudoja savo pačios sukurtus objektus.

Tą patį galima paleisti ir komandinėje eilutėje su [Newman](https://www.npmjs.com/package/newman) (reikia Node.js):

```powershell
npx newman run postman/Investavimas.postman_collection.json
```

Rankiniam testavimui galima naudoti ir [Investavimas.Api.http](Investavimas.Api.http) (VS Code „REST Client“ plėtinys) arba Scalar UI.

## Projekto struktūra

```
Controllers/   API metodai (po 5 kiekvienam objektui)
Models/        Duomenų bazės esybės (lentelės)
Dtos/          Užklausų ir atsakymų objektai su validacijos taisyklėmis
Data/          AppDbContext – EF Core konfigūracija, ryšiai ir pradiniai duomenys
postman/       Postman kolekcija su testais
openapi.json   OpenAPI specifikacija
Program.cs     Programos konfigūracija (DB, validacija 400/422, OpenAPI)
```

OpenAPI specifikacija generuojama automatiškai iš kodo (`///` komentarai ir `[ProducesResponseType]` atributai). Pakeitus API, `openapi.json` failą galima atnaujinti, kai programa paleista:

```powershell
Invoke-WebRequest http://localhost:5062/openapi/v1.json -OutFile openapi.json
```
