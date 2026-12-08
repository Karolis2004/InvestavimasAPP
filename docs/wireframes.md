# Naudotojo sąsajos projektas (wireframe'ai)

Sąsaja yra vieno puslapio aplikacija (SPA). Visi langai turi tą pačią struktūrą: **Header** (navigacija), **Content** (keičiamas turinys) ir **Footer**. Išdėstymas remiasi 12 stulpelių tinkleliu (max plotis 1200 px) ir 8 px tarpų skale (8 / 16 / 24 / 32 / 48 / 64 px).

Lūžio taškai:

| Plotis | Išdėstymas |
|---|---|
| < 768 px (mobilus) | 1 stulpelis, hamburger meniu, lentelė virsta kortelėmis |
| ≥ 768 px (planšetė) | horizontalus meniu, 2 kortelių stulpeliai, 4 statistikos blokai eilėje |
| ≥ 1024 px (kompiuteris) | 3 kortelių stulpeliai |

---

## 1. Pagrindinis langas – įmonių sąrašas (`#/`)

### Kompiuteris (≥ 768 px)

```
+----------------------------------------------------------------------------------+
| [■] Investavimas              Įmonės   Apie   Prisijungti   ( Registruotis )    |  HEADER
+----------------------------------------------------------------------------------+
|                                                                                  |
|  ( Investavimo platforma )                         +---------------------------+ |
|  INVESTUOKITE Į AUGANČIAS                          |                           | |
|  ĮMONES                                            |     [ iliustracija:       | |
|  Peržiūrėkite finansavimo etapus...                |       grafikas, monetos ] | |
|                                                    |                           | |
|  [ Peržiūrėti įmones ]  [ Kaip tai veikia? ]       +---------------------------+ |
|                                                                                  |
|  +----------------+ +----------------+ +----------------+ +----------------+     |
|  | (i) 3          | | (i) 4          | | (i) 294 500 €  | | (i) 6          |     |  STATISTIKA
|  |     Įmonės     | |  Aktyvūs etapai| |     Surinkta   | |   Investicijos |     |
|  +----------------+ +----------------+ +----------------+ +----------------+     |
|                                                                                  |
|  Įmonės                                                   [ + Nauja įmonė ]*     |
|  [ (Q) Ieškoti pagal pavadinimą...                ] [ Visos sritys       v ]     |
|                                                                                  |
|  +--------------------+  +--------------------+  +--------------------+          |
|  | [GU] GreenTech UAB |  | [FU] FinApp UAB    |  | [MU] MedLab UAB    |          |
|  |      (Energetika)  |  |      (Finansai)    |  |      (Sveikata)    |          |  KORTELĖS
|  | Aprašymas...       |  | Aprašymas...       |  | Aprašymas...       |          |
|  | 117 000 €    39 %  |  | 7 500 €       9 %  |  | 170 000 €    34 %  |          |
|  | [=======-------]   |  | [==-----------]    |  | [======-------]    |          |
|  | 2 etap. | 2020  >  |  | 1 etap. | 2022  >  |  | 1 etap. | 2019  >  |          |
|  +--------------------+  +--------------------+  +--------------------+          |
|                                                                                  |
+----------------------------------------------------------------------------------+
| [■] Investavimas              NARŠYMAS            PROJEKTAS                      |  FOOTER
| Platforma, jungianti...       > Įmonės            <> Šaltinio kodas              |
|                               > Mano investicijos  ✓ REST API ir JWT             |
|                               > Kaip tai veikia    ⌖ Lietuva                     |
|----------------------------------------------------------------------------------|
| © 2026 Investavimas                                                      [ ↑ ]   |
+----------------------------------------------------------------------------------+
  * matoma tik administratoriui
```

### Mobilus (< 768 px)

```
+------------------------------+        +------------------------------+
| [■] Investavimas       [≡]   |        | [■] Investavimas       [X]   |
+------------------------------+        +------------------------------+
| ( Investavimo platforma )    |        | [▣] Įmonės                   |
| INVESTUOKITE Į               |        | [i] Apie                     |
| AUGANČIAS ĮMONES             |        | [→] Prisijungti              |
| Peržiūrėkite...              |        | (      Registruotis       )  |
| [ Peržiūrėti įmones ]        |        +------------------------------+
| [ Kaip tai veikia? ]         |        |  (meniu atsidaro animuotai   |
| +--------------------------+ |        |   virš turinio)              |
| |     [ iliustracija ]     | |        |                              |
| +--------------------------+ |
| +-----------+ +-----------+  |
| | 3 Įmonės  | | 4 Etapai  |  |
| +-----------+ +-----------+  |
| +-----------+ +-----------+  |
| | 294 500 € | | 6 Invest. |  |
| +-----------+ +-----------+  |
| Įmonės                       |
| [ (Q) Ieškoti...           ] |
| [ Visos sritys           v ] |
| +--------------------------+ |
| | [GU] GreenTech UAB       | |
| | ...                      | |
| | [=======-------]         | |
| +--------------------------+ |
| +--------------------------+ |
| | [FU] FinApp UAB  ...     | |
| +--------------------------+ |
+------------------------------+
| FOOTER (1 stulpelis)         |
+------------------------------+
```

---

## 2. Įmonės langas (`#/companies/{id}`)

```
+----------------------------------------------------------------------------------+
| HEADER                                                                           |
+----------------------------------------------------------------------------------+
| Įmonės / GreenTech UAB                                                           |
| +------------------------------------------------------------------------------+ |
| | [GU]  GreenTech UAB                           [ ✎ Redaguoti ] [ 🗑 Ištrinti ]* | |
| |       (Energetika)  📅 Įkurta 2020 m.  ≋ 2 etap.                             | |
| | Saulės elektrinės                                                            | |
| | 117 000 € surinkta                                       39 % iš 300 000 €   | |
| | [===========-----------------------------]                                   | |
| +------------------------------------------------------------------------------+ |
|                                                                                  |
| Finansavimo etapai                                          [ + Naujas etapas ]* |
| +-------------------------+  +-------------------------+                         |
| | Seed           (Aktyvus)|  | Series A       (Aktyvus)|                         |
| | 17 000 €        34 %    |  | 100 000 €       40 %    |                         |
| | [=====--------]         |  | [======-------]         |                         |
| | 👥 2 invest. ⏱ Liko 23 d.|  | 👥 2 invest. ⏱ Liko 200 d|                         |
| +-------------------------+  +-------------------------+                         |
+----------------------------------------------------------------------------------+
| FOOTER                                                                           |
+----------------------------------------------------------------------------------+
```

---

## 3. Finansavimo etapo langas (`#/companies/{id}/rounds/{id}`)

### Kompiuteris

```
+----------------------------------------------------------------------------------+
| Įmonės / GreenTech UAB / Seed                                                    |
| +------------------------------------------------------------------------------+ |
| | GREENTECH UAB                                    [ Investuoti ] [✎]* [🗑]*    | |
| | Seed (Aktyvus)                                                               | |
| | 17 000 € surinkta                                         34 % iš 50 000 €   | |
| | [=============---------------------------]                                   | |
| | +-----------+ +--------------+ +--------------+ +------------------+         | |
| | | Tikslas   | | Liko surinkti| | Investicijos | | Terminas         |         | |
| | | 50 000 €  | | 33 000 €     | | 2            | | 2026-12-31       |         | |
| | +-----------+ +--------------+ +--------------+ | Liko 23 d.       |         | |
| |                                                 +------------------+         | |
| +------------------------------------------------------------------------------+ |
| Investicijos                                                                     |
| +------------------------------------------------------------------------------+ |
| | INVESTUOTOJAS          SUMA      DATA         KOMENTARAS          VEIKSMAI   | |
| |------------------------------------------------------------------------------| |
| | [JJ] Jonas (Jūsų)    5 000 €   2026-01-01   Pirmoji investicija  [👁][✎][🗑] | |
| | [OO] Ona Onaitė     12 000 €   2026-01-01   —                    [👁]        | |
| +------------------------------------------------------------------------------+ |
+----------------------------------------------------------------------------------+
```

### Mobilus – lentelė virsta kortelėmis

```
+------------------------------+
| [JJ] Jonas (Jūsų)    5 000 € |
| 2026-01-01                   |
| Pirmoji investicija          |
|                 [👁] [✎] [🗑] |
+------------------------------+
| [OO] Ona Onaitė     12 000 € |
| 2026-01-01                   |
|                         [👁]  |
+------------------------------+
```

---

## 4. Modaliniai langai

```
+--------------------------------------------+    +--------------------------------------+
| (₵) Nauja investicija                 [X]  |    | (₵) Investicijos informacija    [X]  |
|--------------------------------------------|    |--------------------------------------|
| [▣ GreenTech UAB · Seed               ]    |    | +----------------------------------+ |
| Investuotojo vardas                        |    | |            5 000 €               | |
| [ jonas                               ]    |    | |        10.0 % etapo tikslo       | |
| Suma, €                                    |    | +----------------------------------+ |
| [ 5000                                ]    |    | Investuotojas            Jonas       |
| o=========|-------------------------  ]    |    | Įmonė                    GreenTech   |
| (500 €) (1 000 €) (5 000 €) (10 000 €)     |    | Etapas                   Seed        |
| Komentaras                                 |    | Data            2026-01-01 10:00     |
| [                                     ]    |    | Savininkas               Jūs         |
| [                                     ]    |    | Komentaras     Pirmoji investicija   |
| 0/500 simbolių                             |    |                                      |
| [✓] Suprantu, kad investavimas ...         |    |                        [ Uždaryti ]  |
|                  [ Atšaukti ] [ Investuoti ]|   +--------------------------------------+
+--------------------------------------------+
```

Kiti modaliniai langai: **„Kaip veikia Investavimas?“** (iliustracija, 3 žingsniai, rolių aprašas), **įmonės / etapo forma** (tekstas, sąrašas, skaičius, data, tekstinė sritis), **ištrynimo patvirtinimas** (parodo, kiek etapų ir investicijų bus ištrinta kartu).

---

## 5. Prisijungimas ir registracija (`#/login`, `#/register`)

```
+----------------------------------------------------------------------------------+
| HEADER                                                                           |
+----------------------------------------------------------------------------------+
|                     +------------------------------------+                       |
|                     |               [ → ]                |                       |
|                     |           Prisijungimas            |                       |
|                     |  Prisijunkite, kad galėtumėte ...  |                       |
|                     |  Vartotojo vardas                  |                       |
|                     |  [                              ]  |                       |
|                     |  Slaptažodis                       |                       |
|                     |  [ ••••••••                     ]  |                       |
|                     |  [ ] Rodyti slaptažodį             |                       |
|                     |  [          Prisijungti         ]  |                       |
|                     |  Neturite paskyros? Registruokitės |                       |
|                     +------------------------------------+                       |
+----------------------------------------------------------------------------------+
| FOOTER                                                                           |
+----------------------------------------------------------------------------------+
```

Registracijos forma papildomai turi: slaptažodžio pakartojimą ir sutikimo su taisyklėmis žymimąjį langelį.

---

## 6. Mano investicijos (`#/portfolio`, tik prisijungusiems)

```
+----------------------------------------------------------------------------------+
| SVEIKI, JONAS                                                                    |
| Mano investicijos                                                                |
| +------------------------+ +------------------------+ +------------------------+ |
| | Investuota iš viso     | | Investicijos           | | Įmonės                 | |
| | 6 500 €                | | 2                      | | 1                      | |
| +------------------------+ +------------------------+ +------------------------+ |
| +------------------------------------------------------------------------------+ |
| | [GU]  GreenTech UAB                                                 5 000 €  | |
| |       Seed · 2026-01-01                                       10.0 % etapo   | |
| +------------------------------------------------------------------------------+ |
+----------------------------------------------------------------------------------+
```

---

## Spalvų paletė ir šriftai

| Paskirtis | Spalva |
|---|---|
| Header fonas | `#0b1530` → `#14224a` (tamsiai mėlyna) |
| Footer fonas | `#070d1f` (tamsiausia mėlyna) |
| Pagrindinė (mygtukai, nuorodos) | `#0f766e` (žalsvai mėlyna, teal) |
| Akcentas (CTA, pabraukimai, footer antraštės) | `#fbbf24` (gintarinė) |
| Klaidos, trynimas | `#e11d48` (rožinė raudona) |
| Turinio fonas / kortelės | `#f5f7fb` / `#ffffff` |

Šriftai (Google Fonts): **Space Grotesk** – antraštės, **Inter** – tekstas.
