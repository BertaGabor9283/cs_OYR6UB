# Az adatbázis forrása

A FutoNaplo adatbázis saját tervezésű, futóedzések naplózására.

**Táblák**

- `Futo`: a futók (név, e-mail, születési év, maximális pulzus, város).
- `Cipo`: a futók cipői, a javasolt maximális futásteljesítménnyel (km).
- `Edzes`: az edzések (dátum, táv, időtartam, átlagpulzus, megjegyzés hashtagekkel). Idegen kulcs a `Futo`-ra és a `Cipo`-ra.

**Constraint-ek**: elsődleges kulcsok, idegen kulcsok, `UNIQUE` az e-mailre, `CHECK` az e-mail formára, a születési évre, a pulzusra, a távra és az időtartamra, `DEFAULT` a cipő max km-ére. Az adatbázis SQLite (`db/futonaplo.db`).

**Hogyan készült**

1. A sémát kézzel írtam: `db/futonaplo_schema.sql`.
2. Az adatok szintetikusak. A `db/seed_generator.py` Python script generálja rögzített random seeddel.
   - A futók és e-mailjeik kitaláltak.
   - Az edzések futónként egy alaptempóból és edzéstípusonként egy szorzóból számolódnak (laza, hosszú, tempó, intervall, regeneráló, verseny), kis véletlen zajjal.
   - A pulzus a max pulzus edzéstípusonkénti hányada.
   - A cipőmárkák valós termékek, de a hozzárendelés véletlen.
3. A kimenetet (`db/futonaplo_seed.sql`) SQLite adatbázisba töltöttem (`python3 db/epit_adatbazist.py`), amely a kész `db/futonaplo.db` fájlt adja.
