# Pontozólap

**Név:** Berta Gábor

**Neptun:** OYR6UB

**Repository:** [github.com/BertaGabor9283/cs_OYR6UB](https://github.com/BertaGabor9283/cs_OYR6UB)

## Projekt rövid leírása:

A FutóNapló egy futónapló webalkalmazás. A háttér ASP.NET Core 8 Web API Entity Framework Core-ral és SQLite adatbázissal. A `wwwroot/index.html` betöltésekor a futók, az edzések, a cipők és a versenyidő-előrejelzés az API-ból töltődik be. Az edzések kereshetők, rendezhetők és címkére szűrhetők, újat lehet felvenni, módosítani és törölni, a futó pedig átnevezhető. Az előrejelzés kártya a legjobb futásból Riegel-képlettel becsli az 5 km, 10 km, félmaraton és maraton időt. A fejlécben a futó városának leírása és képe (Wikipédia), valamint az aktuális hőmérséklete (Open-Meteo) jelenik meg. Indítás: `dotnet run`.

## Hozott anyagok:

A hozott anyag: a `futonaplo.db` adatbázis fájl a séma- és adatgeneráló szkriptekkel, az `index.html`, a `style.css` és a `hozott.js`.

**Az adatbázis fájl helye:** a GitHub repóban a `db/futonaplo.db` ([github.com/BertaGabor9283/cs_OYR6UB/blob/master/db/futonaplo.db](https://github.com/BertaGabor9283/cs_OYR6UB/blob/master/db/futonaplo.db)), mellette a `db/FORRAS.md`, `db/seed_generator.py`, `db/epit_adatbazist.py`, `db/futonaplo_schema.sql` és `db/futonaplo_seed.sql`. Futtatáskor az alkalmazás a `C:\ZH\ZH_hozott_anyag\db\futonaplo.db` útvonalat nyitja meg, ide kell másolni a repóban lévő fájlt.

### Saját Adatbázis

```mermaid
erDiagram
    Futo ||--o{ Cipo : has
    Futo ||--o{ Edzes : runs
    Cipo |o--o{ Edzes : used_in
    Futo {
        int FutoSk PK
        text Nev
        text Email UK
        int SzuletesiEv
        int MaxPulzus
        text Varos
    }
    Cipo {
        int CipoSk PK
        int FutoFk FK
        text Marka
        text Modell
        int MaxKm
    }
    Edzes {
        int EdzesSk PK
        int FutoFk FK
        int CipoFk FK
        text Datum
        real TavolsagKm
        int IdotartamMp
        int AtlagPulzus
        text Megjegyzes
    }
```

- 3x1p: táblánként 1 pont: `Futo`, `Cipo`, `Edzes` tábla (modellek: `Models/Futo.cs`, `Cipo.cs`, `Edze.cs`, `FutonaploContext`)
- 1p: legalább 2 constraint: egyedi e-mail (`UQ_Futo_Email`); CHECK constraintek: `CK_Futo_Email`, `CK_Futo_SzuletesiEv` (1920–2020), `CK_Futo_MaxPulzus` (120–230), `CK_Cipo_MaxKm` (100–2000), `CK_Edzes_Datum`, `CK_Edzes_Tavolsag` (0–300 km), `CK_Edzes_Idotartam`, `CK_Edzes_Pulzus` (40–230); alapérték: `Cipo.MaxKm` = 700; külső kulcsok: `FK_Cipo_Futo`, `FK_Edzes_Futo` (ON DELETE CASCADE), `FK_Edzes_Cipo`
- 1p: az adatok forrásának és készítési módjának megjelölése: az adatok generáltak: a `db/seed_generator.py` Python szkript állítja elő őket (`futonaplo_seed.sql`), az `epit_adatbazist.py` ebből építi fel a `futonaplo.db` fájlt (6 futó, 12 cipő, 441 edzés). A leírás a `db/FORRAS.md` fájlban van.

**Részösszeg:** 5p

### Weboldal

- 1p: értelmezhető felépítés: `wwwroot/index.html`: fejléc, navigáció, kártyák (futó, előrejelzés, napló, város), űrlap

![A főoldal kiválasztott futóval](07_fooldal.png)

- 1p: dinamikus tartalom az adatbázisból: a futók, edzések, cipők és az előrejelzés az `api/futok` és `api/edzesek` végpontokból töltődik be (a Network fülön az `api/futok`, `api/futok/1`, `api/edzesek?futoId=1` és `api/edzesek/cimkek?futoId=1` hívások)

![Network fül az api hívásokkal](09_network_ful.png)

- 1p: legalább 20 sor értelmes CSS: `wwwroot/style.css`, 104 sor

![A style.css fájl](08_style_css.png)

- 1p: JavaScript az adatbetöltésen túl is: keresés, rendezés, címkeszűrés, szerkesztés, törlés, átnevezés (`hozott.js`); a képen a `#laza` címkeszűrő aktív

![A #laza címke szűrése a felületen](11_laza_cimke_szures.png)

**Részösszeg:** 4p (**Eddig:** 9p)

### Egyéb, extra

- 2p: reguláris kifejezés a validáláson túl: `EdzesController.Cimkek`: a `#(\w+)` minta a megjegyzésekből kinyeri a címkéket, ezekből lesz a címkestatisztika (`api/edzesek/cimkek`) és a szűrő

![Az EdzesController Cimkek metódusa](10_regex_cimkek.png)

- 1p: Scaffold-DbContext használata: `Models/FutonaploContext.cs` és a modellosztályok scaffoldoltak (az `OnConfiguring` figyelmeztetése is ebből ered)

![A FutonaploContext.cs a #warning sorral](12_futonaplocontext_scaffold.png)

**Részösszeg:** 3p (**Eddig:** 12p)

### Bonyolultabb algoritmus

Az algoritmus a Riegel-képlet: ismert futásból becsli a versenyidőt más távokra.

```latex
T_2 = T_1 \cdot \left(\frac{D_2}{D_1}\right)^{1{,}06}
```

- 1p: önállóan értelmezhető egység: `Algoritmus/FutasKalkulator.cs`, `RiegelIdo(ismertKm, ismertMp, celKm)` statikus metódus

![A FutasKalkulator.cs fájl](13_futaskalkulator.png)

- 1p: értelmes szerep, nem helyettesíthető beépített megoldással, nem túlbonyolított: az előrejelzés kártya számolja vele az 5 km, 10 km, félmaraton és maraton időt (a főoldal bal oldalán)

![Az előrejelzés kártya a felületen](07_fooldal.png)

- 1p: az adatbázis adataira épül: `FutoController.Elorejelzes`: a futó legjobb (legalább 3 km-es) edzését választja ki az `Edzes` táblából
- 1p: 8. osztályon túli matematikai képlet: törtkitevős hatvány (1,06), `Math.Pow` (a `FutasKalkulator.RiegelIdo` metódusban, lásd a fenti kódot)

**Részösszeg:** 4p (**Eddig:** 16p)

### ASP .NET

- 2p: a `Program.cs` megosztja a `wwwroot` statikus tartalmát: `app.UseDefaultFiles()` és `app.UseStaticFiles()` (21. és 22. sor), így az `index.html` az alapértelmezett oldal

![A Program.cs fájl](14_program_cs.png)

**Részösszeg:** 2p (**Eddig:** 18p)

### API végpontok

- 3p: teljes tábla lekérdezése: `GET api/futok` (`FutoController.Get()`), a `Futo` tábla minden sora

![GET api/futok a Swaggerben](15_get_futok.png)

- 2x2p: egy rekord lekérdezése: `GET api/futok/{id}` (`FutoController.Get(int id)`, a futó adataival, cipőivel és az előrejelzéssel)

![GET api/futok/{id} a Swaggerben](16_get_futok_id.png)

- (2x2p második): `GET api/edzesek/{id}` (`EdzesController.Get`)

![GET api/edzesek/{id} a Swaggerben](17_get_edzesek_id.png)

- 3p: rekord törlése: `DELETE api/edzesek/{id}` (`EdzesController.Delete`); a törlés után a `GET api/edzesek/442` 404-et ad

![DELETE api/edzesek/{id} a Swaggerben](21_delete_edzesek.png)

![GET api/edzesek/442 törlés után](22_get_edzesek_torles_utan_404.png)

- 5p: új rekord létrehozása HttpPost-tal: `POST api/edzesek` (`EdzesController.Post`), a válaszban a 442-es azonosítóval

![POST api/edzesek a Swaggerben](18_post_edzesek.png)

- 2x3p: rekord módosítása HttpPost-tal: `POST api/edzesek/{id}/modosit` (`EdzesController.Modosit`)

![POST api/edzesek/{id}/modosit a Swaggerben](20_post_edzesek_modosit.png)

- (2x3p második): `POST api/futok/{id}/nev` (`FutoController.Atnevez`)

![POST api/futok/{id}/nev a Swaggerben](19_post_futok_nev.png)

- 2x5p: külső API használata JS-ben: Wikipedia REST API, a város leírása és képe; Open-Meteo API, a város aktuális hőmérséklete (`wwwroot/vizsga.js`, `varosBetoltes`); a Network fülön a `Budapest` (`vizsga.js:5`) és a `forecast` (`vizsga.js:16`) hívás

![Külső API hívások a Network fülön](09_network_ful.png)

**Részösszeg:** 31p (**Eddig:** 49p)

### JavaScript

- 5p: DOM feltöltése JavaScripttel a vizsgán írt `vizsga.js` fájlban: a `varosBetoltes` függvény `createElement`-tel létrehozza a város képét, a leírást és a hőmérsékletet, és beteszi a kártyába (a Wikipédia és az Open-Meteo válaszából)

![A futó városa kártya](23_varos_kartya_budapest.png)

![A futó városa kártya Pécs esetén](24_varos_kartya_pecs.png)

![varosBetoltes függvény a vizsga.js fájlban](25_varosbetoltes_vizsga_js.png)

A második 5 pontot nem igénylem: az edzéstábla feltöltése (`tablaRajzolas`) a hozott `hozott.js` fájlban van, ezért nem számít bele.

**Részösszeg:** 5p (**Eddig:** 54p)

## Összessen: 54p

Nem igényelt pontok: a saját Azure SQL szerver (az adatbázis SQLite fájl) és a második JavaScript DOM-feltöltés (a `hozott.js` hozott anyag).
