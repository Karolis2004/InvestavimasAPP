# Investavimas

Laboratorinių darbų projektas. Tai paprasta investavimo platforma: įmonės renka pinigus etapais (Seed, Series A ir pan.), o vartotojai į tuos etapus investuoja.

Backend – ASP.NET Core (.NET 10) su EF Core ir SQLite. Prisijungimas veikia per JWT. Frontend parašytas su paprastu HTML, CSS ir JavaScript, be jokio framework'o.

**Veikianti versija:** https://investavimas-karolis.azurewebsites.net (Azure App Service, nemokamas planas, todėl pirmas atidarymas po pertraukos gali užtrukti).

## Kaip paleisti

Reikės [.NET 10 SDK](https://dotnet.microsoft.com/download).

```powershell
git clone https://github.com/Karolis2004/InvestavimasAPP.git
cd InvestavimasAPP
dotnet run
```

Tada naršyklėje atsidaryk http://localhost:5062/.

Kiti adresai:
- http://localhost:5062/scalar – API dokumentacija, kurioje metodus galima išbandyti;
- http://localhost:5062/openapi/v1.json – OpenAPI specifikacija (jos kopija yra faile [openapi.json](openapi.json)).

Pirmą kartą paleidus susikuria duomenų bazė `investavimas.db` su keliomis pavyzdinėmis įmonėmis ir admin paskyra `admin` / `Admin123!`. Jei nori pradėti iš naujo, ištrink `investavimas.db` ir paleisk programą dar kartą.

## Duomenys

```
Company (įmonė)
  └── FundingRound (finansavimo etapas)
        └── Investment (investicija) → User (kas investavo)
```

Ištrynus įmonę, kartu dingsta ir jos etapai bei investicijos.

| Objektas | Laukai |
|---|---|
| Company | id, name, description, industry, foundedYear, createdAt |
| FundingRound | id, companyId, name, targetAmount, deadline, createdAt |
| Investment | id, fundingRoundId, investorName, amount, comment, investedAt, userId |
| User | id, userName, role, createdAt (slaptažodis saugomas tik kaip hash) |

## API

Iš viso 15 metodų, po 5 kiekvienam objektui. Skaityti (GET) gali visi, o kitiems veiksmams reikia prisijungti.

| # | Metodas | URL | Kas gali |
|---|---|---|---|
| 1 | GET | `/api/companies` | visi |
| 2 | GET | `/api/companies/{companyId}` | visi |
| 3 | POST | `/api/companies` | Admin |
| 4 | PUT | `/api/companies/{companyId}` | Admin |
| 5 | DELETE | `/api/companies/{companyId}` | Admin |
| 6 | GET | `/api/companies/{companyId}/rounds` | visi |
| 7 | GET | `/api/companies/{companyId}/rounds/{roundId}` | visi |
| 8 | POST | `/api/companies/{companyId}/rounds` | Admin |
| 9 | PUT | `/api/companies/{companyId}/rounds/{roundId}` | Admin |
| 10 | DELETE | `/api/companies/{companyId}/rounds/{roundId}` | Admin |
| 11 | GET | `/api/companies/{companyId}/rounds/{roundId}/investments` | visi |
| 12 | GET | `/api/companies/{companyId}/rounds/{roundId}/investments/{investmentId}` | visi |
| 13 | POST | `/api/companies/{companyId}/rounds/{roundId}/investments` | Investor, Admin |
| 14 | PUT | `/api/companies/{companyId}/rounds/{roundId}/investments/{investmentId}` | savininkas, Admin |
| 15 | DELETE | `/api/companies/{companyId}/rounds/{roundId}/investments/{investmentId}` | savininkas, Admin |

Atsakymų kodai:
- **200** – viskas gerai;
- **201** – sukurta, `Location` antraštėje yra naujo objekto adresas;
- **204** – ištrinta;
- **400** – sugadintas JSON arba netinkamas tipas;
- **401** – nėra žetono, jis pasibaigęs arba suklastotas;
- **403** – rolė neleidžia arba investicija priklauso kitam vartotojui;
- **404** – objektas nerastas arba priklauso kitam tėviniam objektui (pvz. `/companies/1/rounds/3`, kai etapas 3 yra įmonės 2);
- **409** – registruojantis vardas jau užimtas;
- **422** – JSON tvarkingas, bet duomenys netinka (per trumpas pavadinimas, neigiama suma ir pan.).

Klaidos grąžinamos [Problem Details](https://www.rfc-editor.org/rfc/rfc9457) formatu.

## Prisijungimas (JWT)

| Metodas | URL | Ką daro |
|---|---|---|
| POST | `/api/auth/register` | Sukuria vartotoją su Investor role ir grąžina žetoną |
| POST | `/api/auth/login` | Prisijungia ir grąžina žetoną |
| GET | `/api/auth/me` | Grąžina, kas dabar prisijungęs |

Gautą žetoną reikia siųsti kiekvienoje užklausoje:

```http
Authorization: Bearer eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...
```

Žetonas galioja valandą, jame įrašyta vartotojo rolė (`Admin` arba `Investor`). Jis pasirašytas slaptu raktu, todėl pakeitus rolę ranka parašas nebesutaps ir serveris grąžins 401.

Rolės:
- **Admin** gali viską;
- **Investor** gali investuoti ir keisti ar trinti tik savo investicijas;
- **neprisijungęs vartotojas** gali tik žiūrėti.

Registruojantis visada gaunama Investor rolė. Admin paskyra susikuria pati pagal `SeedAdmin` nustatymus.

Raktas ir admin slaptažodis yra [appsettings.Development.json](appsettings.Development.json), bet jie skirti tik paleidimui savo kompiuteryje. Serveryje juos reikia nustatyti aplinkos kintamaisiais: `Jwt__Key`, `SeedAdmin__UserName`, `SeedAdmin__Password`.

Scalar'e: per `POST /api/auth/login` prisijunk, nukopijuok `accessToken` ir įklijuok jį į **Authentication → Bearer** lauką.

## Svetainė

Visa svetainė yra aplanke [wwwroot/](wwwroot/), ją atiduoda tas pats serveris kaip ir API. Todėl CORS konfigūruoti nereikia, o į serverį keliamas vienas projektas.

Langai:
- `#/` – pradžia: įmonių sąrašas su paieška ir filtru;
- `#/companies/{id}` – įmonė ir jos finansavimo etapai;
- `#/companies/{id}/rounds/{id}` – etapas, investicijų lentelė, mygtukas „Investuoti“;
- `#/portfolio` – mano investicijos;
- `#/login`, `#/register` – prisijungimas ir registracija.

Mygtukai rodomi pagal rolę: admin mato kūrimo, redagavimo ir trynimo mygtukus, investuotojas – tik „Investuoti“ ir savo investicijų redagavimą. Tikrąsias teises vis tiek tikrina API.

Wireframe'ai, spalvos ir šriftai aprašyti [docs/wireframes.md](docs/wireframes.md).

Ką padariau pagal 3 lab. reikalavimus:
- išdėstymas prisitaiko prie ekrano, lūžio taškai 768 px ir 1024 px; telefone investicijų lentelė virsta kortelėmis;
- paveikslėliams nustatyta `max-width: 100%`;
- header, turinys ir footer turi skirtingus nuorodų, mygtukų ir antraščių stilius;
- formose naudojami text, password, number, range, date, search, select, textarea, checkbox ir datalist laukai;
- animacijos: kortelių atsiradimas, progreso juostos, hamburger → X, modalinis langas, pranešimai, klaidos „sudrebėjimas“;
- telefone meniu slepiasi po hamburger mygtuku;
- ikonos – vienas SVG failas [wwwroot/img/icons.svg](wwwroot/img/icons.svg);
- šriftai iš Google Fonts: Space Grotesk ir Inter;
- modaliniai langai: „Kaip tai veikia“, investicijos detalės, formos, trynimo patvirtinimas;
- pasiekiamumas: kiekvienas laukas turi `label`, matomas fokusas, nuoroda „Pereiti prie turinio“, o jei sistemoje animacijos išjungtos, jos neveikia ir svetainėje.

## Testavimas su Postman

1. Paleisk API (`dotnet run`).
2. Postman'e spausk **Import** ir pasirink [postman/Investavimas.postman_collection.json](postman/Investavimas.postman_collection.json).
3. Ant kolekcijos spausk **Run collection** → **Run**.

Kolekcijoje yra 35 užklausos:
- prisijungimas ir registracija;
- visi 15 CRUD metodų;
- klaidų atvejai (401, 403, 404, 400, 422, 409), įskaitant bandymą keisti svetimą investiciją ir suklastotą žetoną.

Žetonai ir sukurtų objektų Id perduodami per kintamuosius, todėl kolekciją galima leisti kelis kartus iš eilės.

Tą patį galima paleisti ir iš terminalo: `npx newman run postman/Investavimas.postman_collection.json`.

## Diegimas į Azure

Svetainė ir API veikia Azure App Service (Linux, F1 planas, regionas Austria East). Duomenų bazė laikoma `/home/investavimas.db`, nes aplankas `/home` išlieka ir po perkrovimų.

Slapti nustatymai įrašyti ne į kodą, o į App Service nustatymus: `Jwt__Key`, `SeedAdmin__UserName`, `SeedAdmin__Password` ir `ConnectionStrings__Default`.

Kaip įkelti naują versiją:

```powershell
dotnet publish -c Release -o publish
tar -a -c -f app.zip -C publish .
az webapp deploy --name investavimas-karolis --resource-group investavimas-rg --src-path app.zip --type zip
```

Archyvą reikia kurti su `tar`, o ne su `Compress-Archive`. Windows PowerShell kelius zip faile rašo su `\`, o Linux serveris jų neperskaito.

## Failai

```
Auth/          JWT nustatymai ir žetonų kūrimas
Controllers/   API metodai
Models/        duomenų bazės lentelės ir rolės
Dtos/          ką API priima ir grąžina, validacijos taisyklės
Data/          AppDbContext ir pradiniai duomenys
wwwroot/       svetainė (index.html, css/, js/, img/)
docs/          wireframe'ai
postman/       Postman testai
Program.cs     programos nustatymai
openapi.json   OpenAPI specifikacija
```

OpenAPI aprašymai generuojami iš atributų valdikliuose (`[EndpointSummary]`, `[ProducesResponseType]`, `[Description]`). Pakeitus API, `openapi.json` galima atnaujinti, kai programa veikia:

```powershell
Invoke-WebRequest http://localhost:5062/openapi/v1.json -OutFile openapi.json
```
