-- FutoNaplo adatbázis séma (SQLite)
-- Futás-edzésnapló: futók, futócipők, edzések.
-- Az idegen kulcsokat az SQLite csak PRAGMA foreign_keys = ON mellett ellenőrzi (az EF Core bekapcsolja).

PRAGMA foreign_keys = ON;

DROP TABLE IF EXISTS Edzes;
DROP TABLE IF EXISTS Cipo;
DROP TABLE IF EXISTS Futo;

CREATE TABLE Futo (
    FutoSk       INTEGER NOT NULL CONSTRAINT PK_Futo PRIMARY KEY AUTOINCREMENT,
    Nev          TEXT    NOT NULL,
    Email        TEXT    NOT NULL,
    SzuletesiEv  INTEGER NOT NULL,
    MaxPulzus    INTEGER NOT NULL,
    Varos        TEXT    NOT NULL,
    CONSTRAINT UQ_Futo_Email UNIQUE (Email),
    CONSTRAINT CK_Futo_Email CHECK (Email LIKE '%_@_%._%'),
    CONSTRAINT CK_Futo_SzuletesiEv CHECK (SzuletesiEv BETWEEN 1920 AND 2020),
    CONSTRAINT CK_Futo_MaxPulzus CHECK (MaxPulzus BETWEEN 120 AND 230)
);

CREATE TABLE Cipo (
    CipoSk   INTEGER NOT NULL CONSTRAINT PK_Cipo PRIMARY KEY AUTOINCREMENT,
    FutoFk   INTEGER NOT NULL,
    Marka    TEXT    NOT NULL,
    Modell   TEXT    NOT NULL,
    MaxKm    INTEGER NOT NULL DEFAULT 700,
    CONSTRAINT FK_Cipo_Futo FOREIGN KEY (FutoFk) REFERENCES Futo(FutoSk) ON DELETE CASCADE,
    CONSTRAINT CK_Cipo_MaxKm CHECK (MaxKm BETWEEN 100 AND 2000)
);

CREATE TABLE Edzes (
    EdzesSk      INTEGER NOT NULL CONSTRAINT PK_Edzes PRIMARY KEY AUTOINCREMENT,
    FutoFk       INTEGER NOT NULL,
    CipoFk       INTEGER NULL,
    Datum        TEXT    NOT NULL,   -- ISO dátum: yyyy-MM-dd
    TavolsagKm   REAL    NOT NULL,
    IdotartamMp  INTEGER NOT NULL,
    AtlagPulzus  INTEGER NULL,
    Megjegyzes   TEXT    NULL,
    CONSTRAINT FK_Edzes_Futo FOREIGN KEY (FutoFk) REFERENCES Futo(FutoSk) ON DELETE CASCADE,
    CONSTRAINT FK_Edzes_Cipo FOREIGN KEY (CipoFk) REFERENCES Cipo(CipoSk),
    CONSTRAINT CK_Edzes_Datum CHECK (Datum GLOB '[0-9][0-9][0-9][0-9]-[0-9][0-9]-[0-9][0-9]'),
    CONSTRAINT CK_Edzes_Tavolsag CHECK (TavolsagKm > 0 AND TavolsagKm <= 300),
    CONSTRAINT CK_Edzes_Idotartam CHECK (IdotartamMp > 0),
    CONSTRAINT CK_Edzes_Pulzus CHECK (AtlagPulzus IS NULL OR AtlagPulzus BETWEEN 40 AND 230)
);
