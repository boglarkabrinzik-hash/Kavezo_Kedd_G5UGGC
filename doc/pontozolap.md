# Pontozólap

**Név:** Brinzik Boglárka
**Neptun:** G5UGGC

**Repó:** https://github.com/boglarkabrinzik-hash/Kavezo_Kedd_G5UGGC

## Projekt rövid leírása:

Specialty kávénapló webalkalmazás, egy felhasználónak. Az index.html betöltésekor a backend az
adatbázisból adja vissza a kávékat (eredet, feldolgozás, pörkölés, ár, SCA pontszám, ízjegyek), ezek
JS-sel generált kártyákon jelennek meg, és név, ízjegy vagy eredet szerint szűrhetők. A „Főzési napló”
menüpontban új főzés vehető fel, a főzések megerősítés után törölhetők, és az „Elemzés” gomb egy
algoritmussal kiértékeli a főzést (kioldási arány, frissesség, javaslat). Az oldal mutatja az aktuális
euró- és dollárárfolyamot, az „Eredet és időjárás” menüpont pedig a kávék származási régióinak aktuális
időjárását, JS-sel generált kártyákon.

Az alkalmazás ASP.NET Web API (.NET 8) + statikus weboldal a `wwwroot` mappában, az adatbázis LocalDB-n fut.
Minden képernyőkép a futó alkalmazásról készült (`http://localhost:5016`).

## Hozott anyagok:

##### Saját Adatbázis

```mermaid
erDiagram
    Origins ||--o{ Coffees : "OriginId"
    Roasters ||--o{ Coffees : "RoasterId"
    Coffees ||--o{ Brews : "CoffeeId (ON DELETE CASCADE)"

    Origins {
        int Id PK
        nvarchar Country
        nvarchar Region
        int AltitudeM "CHECK 0-3000"
        decimal Latitude "CHECK -90..90"
        decimal Longitude "CHECK -180..180"
    }
    Roasters {
        int Id PK
        nvarchar Name "UNIQUE"
        nvarchar City
        nvarchar Website
    }
    Coffees {
        int Id PK
        nvarchar Name
        int OriginId FK
        int RoasterId FK
        nvarchar Process
        nvarchar RoastLevel "CHECK light/medium/dark"
        date RoastDate
        int PriceHuf250g "CHECK > 0"
        decimal ScaScore "CHECK 0-100"
        nvarchar TastingNotes
    }
    Brews {
        int Id PK
        int CoffeeId FK
        nvarchar Method
        decimal DoseG "CHECK > 0"
        decimal WaterG "CHECK > DoseG"
        int BrewTimeSec
        decimal Tds
        tinyint Rating "CHECK 1-10"
        datetime2 BrewedAt "DEFAULT SYSDATETIME()"
    }
```

| Megoldás | Pont |
|---|---|
| 3x1p – 3 táblát használ az alkalmazás: Coffees, Brews, Origins (a Roasters tábla nem jelenik meg az oldalon, ezért arra nem kérek pontot) | 3p |
| 1p – megszorítások az adatbázisban (min. 2): 9 CHECK (pl. `CK_Coffees_Score`, `CK_Brews_Water`, `CK_Brews_Rating`), 1 UNIQUE (`UQ_Roasters_Name`), FK `ON DELETE CASCADE`-del (`FK_Brews_Coffees`) | 1p |
| 1p – forrásmegjelölés: az adatokat kézzel állítottam össze; a kávék, árak, pontszámok és főzések kitalált mintaadatok, a származási régiók nevei, tengerszint feletti magasságai és koordinátái valós földrajzi adatok. Az adatbázist a `db/kavezo.sql` script hozza létre a mintaadatokkal együtt. | 1p |
| ~~2p – saját Azure SQL szerveren~~ – nem teljesült, az adatbázis LocalDB-n fut | 0p |

**Részösszeg: 5p**

##### Weboldal

![weboldal](kepek/weboldal.png)

| Megoldás | Pont |
|---|---|
| 1p – értelmezhető struktúra: fejléc navigációs linkekkel, 3 szekció (Kávék, Főzési napló, Eredet és időjárás) | 1p |
| 1p – dinamikus tartalom az adatbázisból: kávékártyák, kávéválasztó lista, főzési napló | 1p |
| 1p – min. 20 sor érdemi CSS (`wwwroot/style.css`) | 1p |
| 1p – a JS az adatbetöltésen kívül mást is csinál (`wwwroot/hozott.js`): szűrés logikája, új főzés ellenőrzése mentés előtt, törlés megerősítéssel, főzés elemzése felugró ablakban. A `hozott.js` nem tölt fel DOM-ot. | 1p |
| ~~1p – JS használata API által szolgáltatott adatok betöltésére (hozott anyag)~~ – nem kérem, mert a `hozott.js`-re legfeljebb 1p adható | 0p |

Szűrés a „Kávék” menüpontban („jázmin” ízjegyre):

![szures](kepek/szures.png)

**Részösszeg: 4p**
**Eddig: 9p**

### Egyéb, extra

| Megoldás | Pont |
|---|---|
| 2p – Regex nem validálásra: az ízjegyek feldarabolása `Regex.Split(kave.TastingNotes, ",\\s*")`-pal (`Controllers/CoffeesController.cs`, `Search` metódus, `GET api/coffees/search/{izjegy}`) | 2p |
| 2x1p – Scaffold-DbContext használata (`Models/KavezoDbContext.cs` és a modellosztályok) | 2p |

Regex-es keresés kipróbálva Swaggerben („csokoládé”):

![regex](kepek/swagger-regex.png)

**Részösszeg: 4p**
**Eddig: 13p**

##### Bonyolultabb algoritmus használata értelmes feladatra

| Megoldás | Pont |
|---|---|
| 1p – önálló egység, máshol is használható: `Services/BrewsAnalyzer.cs`, `BrewAnalyzer` osztály statikus metódusai, csak számokat kapnak | 1p |
| 1p – érdemi szerep, nem cserélhető beépített megoldásra: a főzés kiértékelése és javaslat (`GET api/brews/{id}/analysis`, a főzési napló „Elemzés” gombja) | 1p |
| 1p – adatbázis adataira épül: Brews (dózis, víz, TDS, dátum) + Coffees.RoastDate | 1p |
| 1p – 8. osztályon túli matematika: Gauss-görbe (exponenciális függvény) a frissességre | 1p |

Forrás: SCA Brewing Control Chart – https://sca.coffee/research/protocols-best-practices

```csharp
public class BrewAnalyzer
{
    // Kioldási arány:  EY% = (víz - 2 * dózis) * TDS% / dózis
    public static double ExtractionYield(double dozis, double viz, double tds)
    {
        double ital = viz - 2 * dozis;
        return ital * tds / dozis;
    }

    // Frissesség:  F = 100 * e^( -(napok - 14)^2 / 200 )
    public static double Freshness(int napok)
    {
        double elteres = napok - 14;
        return 100 * Math.Exp(-(elteres * elteres) / 200);
    }
}
```

Az „Elemzés” gomb felugró ablaka a weboldalon ezt írja ki az 1-es főzésre:
„Kioldási arány: 20.2% (ideális: 18–22%) / Frissesség: 49% / Jól extrahált – így tovább!”.
Ugyanez az eredmény Swaggerben:

![elemzes](kepek/swagger-elemzes.png)

**Részösszeg: 4p**
**Eddig: 17p**

### ASP .NET

| Megoldás | Pont |
|---|---|
| 2p – a `Program.cs` be van állítva a `wwwroot` mappa statikus tartalmának kiszolgálására (`app.UseDefaultFiles();`, `app.UseStaticFiles();`) – a `http://localhost:5016/` cím az `index.html`-t adja (lásd a Weboldal képét) | 2p |

**Részösszeg: 2p**
**Eddig: 19p**

##### API végpontok

![swagger](kepek/swagger.png)

| Megoldás | Pont |
|---|---|
| 3p – teljes SQL tábla API végponton: `GET api/coffees` | 3p |
| 2x2p – egy rekord API végponton: `GET api/coffees/{id}`, `GET api/origins/{id}` | 4p |
| 3p – egy rekord törlése: `DELETE api/brews/{id}` (napló „Törlés” gombja) | 3p |
| 5p – új rekord HttpPost-tal: `POST api/brews` (napló „Új főzés” űrlap, „Mentés”) | 5p |
| 2x3p – rekord módosítása HttpPost-tal: `POST api/coffees/{id}/price/{ar}` (kávé ára), `POST api/coffees/{id}/score/{pont}` (SCA pontszám) | 6p |
| 2x5p – külső API JS-ből (`wwwroot/vizsga.js`): Frankfurter (EUR/USD árfolyam a „Kávék” szekció tetején), Open-Meteo (aktuális időjárás a származási régiókban) | 10p |

`GET api/coffees` – teljes tábla:

![coffees](kepek/swagger-coffees.png)

`GET api/coffees/{id}` (id = 7):

![coffee-id](kepek/swagger-coffee-id.png)

`GET api/origins/{id}` (id = 3):

![origin-id](kepek/swagger-origin-id.png)

`POST api/brews` – új főzés mentése a weboldalról, a mentett sor a napló tetején (2026-12-12, Huila Pink Bourbon, Chemex):

![uj-fozes](kepek/uj-fozes.png)

`DELETE api/brews/{id}` – ugyanez a sor a „Törlés” gomb és a megerősítés után eltűnt:

![torles](kepek/torles.png)

`POST api/coffees/{id}/price/{ar}` – az 1-es kávé ára 6200 Ft lett:

![price](kepek/swagger-price.png)

`POST api/coffees/{id}/score/{pont}` – az 1-es kávé SCA pontszáma 88.5 lett:

![score](kepek/swagger-score.png)

Külső API 1 – Frankfurter, árfolyam:

![arfolyam](kepek/arfolyam.png)

Külső API 2 – Open-Meteo, időjárás a régiókban:

![idojaras](kepek/idojaras.png)

**Részösszeg: 31p**
**Eddig: 50p**

##### Javascript

| Megoldás | Pont |
|---|---|
| 2x5p – DOM feltöltés JS-sel a saját API adataiból (`wwwroot/vizsga.js`): 1. kávékártyák (`/api/coffees` + `/api/origins`), szűréssel; 2. főzési napló táblázat (`/api/brews`) Elemzés/Törlés gombokkal. Ez külön kód a külső API-s résztől. | 10p |

1. Kávékártyák:

![kavekartyak](kepek/kavekartyak.png)

2. Főzési napló táblázat: lásd az `uj-fozes.png` képet fent.

**Részösszeg: 10p**

## Összesen: 60p (max. 50p számít)
