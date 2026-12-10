# FutóNapló

Futónapló webalkalmazás (ZH projekt). Hallgató: Berta Gábor, Neptun: OYR6UB.

A háttér ASP.NET Core 8 Web API Entity Framework Core-ral és SQLite adatbázissal. A `wwwroot/index.html` az API-ból tölti be a futókat, az edzéseket, a cipőket és a versenyidő-előrejelzést. A futó városának leírása és képe a Wikipédiából, az aktuális hőmérséklet az Open-Meteóból érkezik.

## Az adatbázis

Az adatbázis egy SQLite fájl: [`db/futonaplo.db`](db/futonaplo.db) (táblák: `Futo`, `Cipo`, `Edzes`; 6 futó, 12 cipő, 441 edzés).

**Fontos:** a `FutonaploContext.OnConfiguring` fix elérési utat használ:

```
C:\ZH\ZH_hozott_anyag\db\futonaplo.db
```

Futtatás előtt a `db/futonaplo.db` fájlt ide kell másolni (a mappát létre kell hozni), vagy a kapcsolati sztringet kell átírni a `Models/FutonaploContext.cs` fájlban.

Az adatok forrása és készítési módja: [`db/FORRAS.md`](db/FORRAS.md). Az adatok generáltak:

- `db/futonaplo_schema.sql`: a kézzel írt séma, constraintekkel (egyedi e-mail, CHECK, DEFAULT, külső kulcsok)
- `db/seed_generator.py`: a szintetikus adatokat generálja rögzített random seeddel
- `db/futonaplo_seed.sql`: a generált adatok
- `db/epit_adatbazist.py`: a sémából és az adatokból felépíti a `db/futonaplo.db` fájlt

Az adatbázis nem Azure SQL, hanem helyi SQLite fájl.

## Indítás

```
dotnet run
```

Az alkalmazás főoldala a `wwwroot/index.html`, az API dokumentációja fejlesztői módban a `/swagger` címen érhető el.

## API végpontok

| Végpont | Leírás |
| --- | --- |
| `GET api/futok` | az összes futó |
| `GET api/futok/{id}` | egy futó adatai, cipői és a versenyidő-előrejelzés |
| `POST api/futok/{id}/nev` | a futó átnevezése |
| `GET api/edzesek?futoId=` | egy futó edzései |
| `GET api/edzesek/{id}` | egy edzés a címkéivel |
| `GET api/edzesek/cimkek?futoId=` | címkestatisztika |
| `POST api/edzesek` | új edzés |
| `POST api/edzesek/{id}/modosit` | edzés módosítása |
| `DELETE api/edzesek/{id}` | edzés törlése |

## Algoritmus

Az `Algoritmus/FutasKalkulator.cs` a Riegel-képlettel becsli a versenyidőt egy ismert futásból:

```
T2 = T1 * (D2 / D1) ^ 1,06
```

Az előrejelzés a futó legjobb (legalább 3 km-es) edzéséből számol 5 km, 10 km, félmaraton és maraton távra.

## Címkék

Az edzések megjegyzéseiben a `#(\w+)` reguláris kifejezés kinyeri a hashtageket (`EdzesController.Cimkek`). Ezekből lesz a címkestatisztika és a szűrő a felületen.
