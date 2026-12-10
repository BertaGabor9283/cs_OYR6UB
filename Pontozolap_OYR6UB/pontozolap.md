# Pontozólap

**Név:** Berta Gábor

**Neptun:** OYR6UB

**Repository:** [github.com/BertaGabor9283/cs_OYR6UB](https://github.com/BertaGabor9283/cs_OYR6UB)

## Projekt rövid leírása:

A FutóNapló egy futónapló webalkalmazás. A háttér ASP.NET Core 8 Web API Entity Framework Core-ral és SQLite adatbázissal. A `wwwroot/index.html` betöltésekor a futók, az edzések, a cipők és a versenyidő-előrejelzés az API-ból töltődik be. Az edzések kereshetők, rendezhetők és címkére szűrhetők, újat lehet felvenni, módosítani és törölni, a futó pedig átnevezhető. Az előrejelzés kártya a legjobb futásból Riegel-képlettel becsli az 5 km, 10 km, félmaraton és maraton időt. A fejlécben a futó városának leírása és képe (Wikipédia), valamint az aktuális hőmérséklete (Open-Meteo) jelenik meg. Az adatbázis fájl: `C:\ZH\ZH_hozott_anyag\db\futonaplo.db`, indítás: `dotnet run`.

## Hozott anyagok:

A hozott anyag: a `futonaplo.db` adatbázis fájl a séma- és adatgeneráló szkriptekkel, az `index.html`, a `style.css` és a `hozott.js`.

**Az adatbázis fájl helye:** a GitHub repóban a `db/futonaplo.db` ([github.com/BertaGabor9283/cs_OYR6UB/blob/master/db/futonaplo.db](https://github.com/BertaGabor9283/cs_OYR6UB/blob/master/db/futonaplo.db)), mellette a `db/FORRAS.md`, `db/seed_generator.py`, `db/epit_adatbazist.py`, `db/futonaplo_schema.sql` és `db/futonaplo_seed.sql`. Futtatáskor az alkalmazás a `C:\ZH\ZH_hozott_anyag\db\futonaplo.db` útvonalat nyitja meg, ide kell másolni a repóban lévő fájlt.

### Saját Adatbázis

- 3x1p: táblánként 1 pont: `Futo`, `Cipo`, `Edzes` tábla (modellek: `Models/Futo.cs`, `Cipo.cs`, `Edze.cs`, `FutonaploContext`)
- 1p: legalább 2 constraint: egyedi e-mail (`UQ_Futo_Email`); CHECK constraintek: `CK_Futo_Email`, `CK_Futo_SzuletesiEv` (1920–2020), `CK_Futo_MaxPulzus` (120–230), `CK_Cipo_MaxKm` (100–2000), `CK_Edzes_Datum`, `CK_Edzes_Tavolsag` (0–300 km), `CK_Edzes_Idotartam`, `CK_Edzes_Pulzus` (40–230); alapérték: `Cipo.MaxKm` = 700; külső kulcsok: `FK_Cipo_Futo`, `FK_Edzes_Futo` (ON DELETE CASCADE), `FK_Edzes_Cipo`
- 0p (2p-ból): saját Azure SQL szerver: az adatbázis SQLite fájl (`UseSqlite`), nem Azure SQL
- 1p: az adatok forrásának és készítési módjának megjelölése: az adatok generáltak: a `db/seed_generator.py` Python szkript állítja elő őket (`futonaplo_seed.sql`), az `epit_adatbazist.py` ebből építi fel a `futonaplo.db` fájlt (6 futó, 12 cipő, 441 edzés). A leírás a `db/FORRAS.md` fájlban van.

**Részösszeg:** 5p / 7p (**Eddig:** 5p)

![A három tábla az adatbázisban](01_adatbazis_tablak.png)

A `Futo`, `Cipo` és `Edzes` tábla a DB Browser for SQLite Database Structure füljén.

![Futo tábla CREATE TABLE szövege](02_futo_tabla.png)

A `Futo` tábla: egyedi e-mail és három CHECK constraint.

![Cipo tábla CREATE TABLE szövege](03_cipo_tabla.png)

A `Cipo` tábla: alapérték, külső kulcs és CHECK constraint.

![Edzes tábla CREATE TABLE szövege](04_edzes_tabla.png)

Az `Edzes` tábla: két külső kulcs és négy CHECK constraint.

![A seed_generator.py fájl eleje](05_seed_generator.png)

Az adatok generálása: a `db/seed_generator.py` szkript rögzített random seeddel, szintetikus adatokkal.

![A FORRAS.md fájl tartalma](06_forras_md.png)

Az adatbázis forrása és készítésének módja a `db/FORRAS.md` fájlban: kézzel írt séma, a `seed_generator.py` által generált szintetikus adatok, majd az `epit_adatbazist.py` építi fel a `futonaplo.db` fájlt.

### Weboldal

- 1p: értelmezhető felépítés: `wwwroot/index.html`: fejléc, navigáció, kártyák (futó, előrejelzés, napló, város), űrlap
- 1p: dinamikus tartalom az adatbázisból: a futók, edzések, cipők és az előrejelzés az `api/futok` és `api/edzesek` végpontokból töltődik be
- 1p: legalább 20 sor értelmes CSS: `wwwroot/style.css`, 104 sor
- 1p: JavaScript az adatbetöltésen túl is: keresés, rendezés, címkeszűrés, szerkesztés, törlés, átnevezés (`hozott.js`)

**Részösszeg:** 4p (**Eddig:** 9p)

![A főoldal kiválasztott futóval](07_fooldal.png)

A főoldal: futóválasztó, edzéstábla, címkék, cipők, előrejelzés és űrlap.

![A style.css fájl](08_style_css.png)

A `wwwroot/style.css` fájl a Visual Studióban.

![Network fül az api hívásokkal](09_network_ful.png)

A Network fül: az `api/futok`, `api/futok/1`, `api/edzesek?futoId=1` és `api/edzesek/cimkek?futoId=1` hívások az adatbázisból töltődnek be.

### Egyéb, extra

- 2p: reguláris kifejezés a validáláson túl: `EdzesController.Cimkek`: a `#(\w+)` minta a megjegyzésekből kinyeri a címkéket, ezekből lesz a címkestatisztika (`api/edzesek/cimkek`) és a szűrő
- 1p: Scaffold-DbContext használata: `Models/FutonaploContext.cs` és a modellosztályok scaffoldoltak (az `OnConfiguring` figyelmeztetése is ebből ered)

**Részösszeg:** 3p (**Eddig:** 12p)

![Az EdzesController Cimkek metódusa](10_regex_cimkek.png)

Az `EdzesController.Cimkek` metódus a `#(\w+)` reguláris kifejezéssel.

![A #laza címke szűrése a felületen](11_laza_cimke_szures.png)

A címkék a felületen: a `#laza` szűrő aktív, a táblázat csak a címkével ellátott edzéseket mutatja.

![A FutonaploContext.cs a #warning sorral](12_futonaplocontext_scaffold.png)

A scaffoldolt `FutonaploContext.cs`: az `OnConfiguring` figyelmeztetése és a `UseSqlite` kapcsolati string.

### Bonyolultabb algoritmus

Az algoritmus a Riegel-képlet: ismert futásból becsli a versenyidőt más távokra.

```latex
T_2 = T_1 \cdot \left(\frac{D_2}{D_1}\right)^{1{,}06}
```

- 1p: önállóan értelmezhető egység: `Algoritmus/FutasKalkulator.cs`, `RiegelIdo(ismertKm, ismertMp, celKm)` statikus metódus
- 1p: értelmes szerep, nem helyettesíthető beépített megoldással, nem túlbonyolított: az előrejelzés kártya számolja vele az 5 km, 10 km, félmaraton és maraton időt
- 1p: az adatbázis adataira épül: `FutoController.Elorejelzes`: a futó legjobb (legalább 3 km-es) edzését választja ki az `Edzes` táblából
- 1p: 8. osztályon túli matematikai képlet: törtkitevős hatvány (1,06), `Math.Pow`

**Részösszeg:** 4p (**Eddig:** 16p)

![A FutasKalkulator.cs fájl](13_futaskalkulator.png)

A `FutasKalkulator.RiegelIdo` metódus a Riegel-képlettel.

![Az előrejelzés kártya a felületen](07_fooldal.png)

Az előrejelzés kártya a bal oldalon: a legjobb futás alapján számított 5 km, 10 km, félmaraton és maraton idők.

### ASP .NET

- 2p: a `Program.cs` megosztja a `wwwroot` statikus tartalmát: `app.UseDefaultFiles()` és `app.UseStaticFiles()`, így az `index.html` az alapértelmezett oldal

**Részösszeg:** 2p (**Eddig:** 18p)

![A Program.cs fájl](14_program_cs.png)

A `Program.cs` 21. és 22. sora: `UseDefaultFiles()` és `UseStaticFiles()`.

### API végpontok

- 3p: teljes tábla lekérdezése: `GET api/futok` (`FutoController.Get()`), a `Futo` tábla minden sora
- 2x2p: egy rekord lekérdezése: `GET api/futok/{id}` (`FutoController.Get(int id)`, a futó adataival, cipőivel és az előrejelzéssel); `GET api/edzesek/{id}` (`EdzesController.Get`)
- 3p: rekord törlése: `DELETE api/edzesek/{id}` (`EdzesController.Delete`)
- 5p: új rekord létrehozása HttpPost-tal: `POST api/edzesek` (`EdzesController.Post`)
- 2x3p: rekord módosítása HttpPost-tal: `POST api/edzesek/{id}/modosit` (`EdzesController.Modosit`); `POST api/futok/{id}/nev` (`FutoController.Atnevez`)
- 2x5p: külső API használata JS-ben: Wikipedia REST API, a város leírása és képe; Open-Meteo API, a város aktuális hőmérséklete (`wwwroot/vizsga.js`, `varosBetoltes`)

**Részösszeg:** 31p (**Eddig:** 49p)

![GET api/futok a Swaggerben](15_get_futok.png)

`GET api/futok`: a teljes `Futo` tábla, 200-as válasszal.

![GET api/futok/{id} a Swaggerben](16_get_futok_id.png)

`GET api/futok/{id}` az 1-es azonosítóval: a futó adatai, cipői és edzésszáma.

![GET api/edzesek/{id} a Swaggerben](17_get_edzesek_id.png)

`GET api/edzesek/{id}` az 1-es azonosítóval: egy edzés a címkéivel.

![POST api/edzesek a Swaggerben](18_post_edzesek.png)

`POST api/edzesek`: az új teszt edzés kérése és a 200-as válasz a 442-es azonosítóval.

![POST api/futok/{id}/nev a Swaggerben](19_post_futok_nev.png)

`POST api/futok/1/nev`: az átnevezés kérése és a 200-as válasz.

![POST api/edzesek/{id}/modosit a Swaggerben](20_post_edzesek_modosit.png)

`POST api/edzesek/442/modosit`: a teszt edzés módosítása, a 200-as válaszban a frissített adatokkal.

![DELETE api/edzesek/{id} a Swaggerben](21_delete_edzesek.png)

`DELETE api/edzesek/442`: a teszt edzés törlése, 200-as válasszal.

![GET api/edzesek/442 törlés után](22_get_edzesek_torles_utan_404.png)

A törlés után a `GET api/edzesek/442` 404-es hibát ad: „Nincs #442 azonosítóval edzés”.

![Külső API hívások a Network fülön](09_network_ful.png)

A külső API hívások a Network fülön: a `Budapest` a Wikipedia hívása (`vizsga.js:5`), a `forecast` az Open-Meteo hívása (`vizsga.js:16`).

### JavaScript

- 2x5p: DOM feltöltése JavaScripttel: az edzéstábla soronként (dátum, táv, idő, tempó, pulzus, megjegyzés, törlés gomb) és a címkék a `createElement` hívásokkal (`hozott.js`, `tablaRajzolas`, `cimkekBetoltese`); a város kártya: kép, leírás és hőmérséklet a külső API válaszából (`vizsga.js`), a futóválasztó és a cipők listája is az API adataiból épül

**Részösszeg:** 10p (**Eddig:** 59p)

![A futó városa kártya](23_varos_kartya_budapest.png)

A „A futó városa” kártya: a Wikipédia képe és leírása, alatta az Open-Meteo aktuális hőmérséklete.

![A futó városa kártya Pécs esetén](24_varos_kartya_pecs.png)

A kártya egy másik futónál (Pécs): a város leírása, képe és az aktuális hőmérséklet.

![varosBetoltes függvény a vizsga.js fájlban](25_varosbetoltes_vizsga_js.png)

A `varosBetoltes` függvény a `vizsga.js` fájlban: két `fetch` hívás (Wikipédia, Open-Meteo), a DOM elemek `createElement`-tel készülnek.

![tablaRajzolas függvény a hozott.js fájlban](26_tablarajzolas_hozott_js.png)

A `tablaRajzolas` függvény a `hozott.js` fájlban: szűrés, rendezés, majd a táblázat sorainak és a törlés gombnak az összeállítása `createElement`-tel.

## Összessen: 59p / 61p

A hiányzó 2 pont a saját Azure SQL szerver (az adatbázis SQLite fájl).
