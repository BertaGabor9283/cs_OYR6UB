"""Szintetikus seed adatok generálása a FutoNaplo adatbázishoz.

Futtatás:  python3 db/seed_generator.py > db/futonaplo_seed.sql
A random seed rögzített, így minden futtatás ugyanazt a scriptet adja.
Valós személyes adat nincs benne: a nevek, e-mailek és edzések kitaláltak.
"""
import random
from datetime import date, timedelta

random.seed(20261204)

FUTOK = [
    # név, email, születési év, max pulzus, város, alap tempó (mp/km)
    ("Kovács Lili", "lili.kovacs@futonaplo.hu", 1998, 196, "Budapest", 330),
    ("Szabó Bence", "bence.szabo@futonaplo.hu", 1985, 184, "Szeged", 290),
    ("Tóth Anna", "anna.toth@futonaplo.hu", 2003, 201, "Debrecen", 365),
    ("Nagy Márton", "marton.nagy@futonaplo.hu", 1976, 175, "Pécs", 310),
    ("Varga Réka", "reka.varga@futonaplo.hu", 1991, 190, "Győr", 345),
    ("Horváth Dávid", "david.horvath@futonaplo.hu", 2000, 199, "Budapest", 270),
]

CIPOK = [
    ("Asics", "Gel-Nimbus 26"), ("Nike", "Pegasus 41"), ("Adidas", "Adizero SL"),
    ("Hoka", "Clifton 9"), ("Brooks", "Ghost 16"), ("Saucony", "Endorphin Speed 4"),
    ("New Balance", "1080v14"), ("On", "Cloudmonster"),
]

EDZESTIPUSOK = [
    # címke, távolság tartomány km, tempó szorzó, pulzus arány
    ("#laza", (5, 10), 1.12, 0.72),
    ("#hosszu", (14, 24), 1.08, 0.76),
    ("#tempo", (6, 12), 0.95, 0.86),
    ("#intervall", (6, 10), 0.98, 0.88),
    ("#regeneralo", (3, 6), 1.20, 0.66),
    ("#verseny", (5, 21.1), 0.90, 0.92),
]

MEGJEGYZESEK = [
    "Jó érzés volt", "Szeles idő", "Esőben futottam", "Fáradt lábak",
    "Új útvonal a parton", "Reggeli futás", "Esti kör a parkban", "Melegben nehéz volt",
]


def q(s):
    return "'" + s.replace("'", "''") + "'"


def main():
    out = ["-- Generálta: db/seed_generator.py (szintetikus adat, SQLite)", "PRAGMA foreign_keys = ON;", "BEGIN TRANSACTION;", ""]

    for i, (nev, email, ev, maxp, varos, _) in enumerate(FUTOK, start=1):
        out.append(
            f"INSERT INTO Futo (FutoSk, Nev, Email, SzuletesiEv, MaxPulzus, Varos) "
            f"VALUES ({i}, {q(nev)}, {q(email)}, {ev}, {maxp}, {q(varos)});"
        )
    out.append("")

    cipo_futo = {}
    cipo_id = 1
    for futo_id in range(1, len(FUTOK) + 1):
        for marka, modell in random.sample(CIPOK, 2):
            maxkm = random.choice([500, 600, 700, 800])
            out.append(
                f"INSERT INTO Cipo (CipoSk, FutoFk, Marka, Modell, MaxKm) "
                f"VALUES ({cipo_id}, {futo_id}, {q(marka)}, {q(modell)}, {maxkm});"
            )
            cipo_futo.setdefault(futo_id, []).append(cipo_id)
            cipo_id += 1
    out.append("")

    kezdet = date(2026, 6, 1)
    for futo_id, (_, _, _, maxp, _, alaptempo) in enumerate(FUTOK, start=1):
        nap = kezdet
        while nap < date(2026, 12, 1):
            nap += timedelta(days=random.randint(1, 4))
            cimke, (dmin, dmax), szorzo, parany = random.choice(EDZESTIPUSOK)
            tav = round(random.uniform(dmin, dmax), 2)
            tempo = alaptempo * szorzo * random.uniform(0.96, 1.04)
            mp = int(tav * tempo)
            pulzus = int(maxp * parany + random.randint(-4, 4))
            megj = f"{random.choice(MEGJEGYZESEK)} {cimke}"
            if random.random() < 0.3:
                megj += " #" + random.choice(["domb", "palya", "terep", "csapat"])
            cipo = random.choice(cipo_futo[futo_id])
            out.append(
                f"INSERT INTO Edzes (FutoFk, CipoFk, Datum, TavolsagKm, IdotartamMp, AtlagPulzus, Megjegyzes) "
                f"VALUES ({futo_id}, {cipo}, '{nap.isoformat()}', {tav}, {mp}, {pulzus}, {q(megj)});"
            )
    out.append("COMMIT;")
    print("\n".join(out))


if __name__ == "__main__":
    main()
