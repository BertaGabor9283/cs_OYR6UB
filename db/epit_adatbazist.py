"""A db/futonaplo.db SQLite fájl (újra)építése a séma és a seed scriptből.

Futtatás a repo gyökeréből:  python3 db/epit_adatbazist.py
(Windowson: py db\\epit_adatbazist.py). Csak a Python beépített sqlite3 moduljára épít.
Figyelem: a meglévő futonaplo.db fájlt felülírja, vagyis visszaállítja az eredeti adatokat.
"""
import sqlite3
import subprocess
import sys
from pathlib import Path

mappa = Path(__file__).resolve().parent
cel = mappa / "futonaplo.db"

seed = subprocess.run([sys.executable, str(mappa / "seed_generator.py")],
                      capture_output=True, text=True, encoding="utf-8", check=True).stdout
(mappa / "futonaplo_seed.sql").write_text(seed, encoding="utf-8", newline="\n")

if cel.exists():
    cel.unlink()
kapcsolat = sqlite3.connect(cel)
kapcsolat.executescript((mappa / "futonaplo_schema.sql").read_text(encoding="utf-8"))
kapcsolat.executescript(seed)
for tabla in ("Futo", "Cipo", "Edzes"):
    print(tabla, kapcsolat.execute(f"SELECT COUNT(*) FROM {tabla}").fetchone()[0])
kapcsolat.close()
