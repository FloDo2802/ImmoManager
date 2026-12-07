-- ImmoManager SQLite Datenbankschema
-- Hinweis: Foreign Keys müssen pro Verbindung via `PRAGMA foreign_keys = ON;` aktiviert werden.

PRAGMA foreign_keys = ON;

CREATE TABLE IF NOT EXISTS immobilien (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    bezeichnung TEXT NOT NULL DEFAULT '',
    adresse TEXT NOT NULL,
    flurnummer TEXT NOT NULL
);

CREATE INDEX IF NOT EXISTS idx_immobilien_flurnummer ON immobilien (flurnummer);

CREATE TABLE IF NOT EXISTS mieter (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    vorname TEXT NOT NULL,
    nachname TEXT NOT NULL,
    alter_jahre INTEGER NOT NULL,
    telefonnummer TEXT NOT NULL,
    grundmiete TEXT NOT NULL DEFAULT '0',
    nebenkosten TEXT NOT NULL DEFAULT '0',
    bezahlte_kaution TEXT NOT NULL DEFAULT '0',
    einzugsdatum TEXT NOT NULL DEFAULT '',
    auszugsdatum TEXT NULL
);

CREATE INDEX IF NOT EXISTS idx_mieter_name ON mieter (nachname, vorname);

CREATE TABLE IF NOT EXISTS wohnungen (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    immobilie_id INTEGER NOT NULL,
    bezeichnung TEXT NOT NULL DEFAULT '',
    wohnflaeche TEXT NOT NULL DEFAULT '0',
    anzahl_raeume INTEGER NOT NULL DEFAULT 0,
    CONSTRAINT fk_wohnungen_immobilien
        FOREIGN KEY (immobilie_id) REFERENCES immobilien (id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_wohnungen_immobilie_id ON wohnungen (immobilie_id);

CREATE TABLE IF NOT EXISTS wohnung_mieter (
    wohnung_id INTEGER NOT NULL,
    mieter_id INTEGER NOT NULL,
    PRIMARY KEY (wohnung_id, mieter_id),
    CONSTRAINT fk_wohnung_mieter_wohnungen
        FOREIGN KEY (wohnung_id) REFERENCES wohnungen (id)
        ON DELETE CASCADE,
    CONSTRAINT fk_wohnung_mieter_mieter
        FOREIGN KEY (mieter_id) REFERENCES mieter (id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_wohnung_mieter_mieter_id ON wohnung_mieter (mieter_id);

CREATE TABLE IF NOT EXISTS raeume (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    wohnung_id INTEGER NOT NULL,
    bezeichnung TEXT NOT NULL,
    quadratmeter TEXT NOT NULL DEFAULT '0',
    CONSTRAINT fk_raeume_wohnungen
        FOREIGN KEY (wohnung_id) REFERENCES wohnungen (id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_raeume_wohnung_id ON raeume (wohnung_id);

CREATE TABLE IF NOT EXISTS immobilie_dokumente (
    id INTEGER PRIMARY KEY AUTOINCREMENT,
    immobilie_id INTEGER NOT NULL,
    typ INTEGER NOT NULL,
    bezeichnung TEXT NOT NULL,
    dateiname TEXT NOT NULL,
    dateiendung TEXT NOT NULL,
    dateiinhalt BLOB NOT NULL,
    betrag_ohne_mwst TEXT NULL,
    betrag_inkl_mwst TEXT NOT NULL DEFAULT '0',
    hinzugefuegt_am TEXT NOT NULL,
    CONSTRAINT fk_immobilie_dokumente_immobilien
        FOREIGN KEY (immobilie_id) REFERENCES immobilien (id)
        ON DELETE CASCADE
);

CREATE INDEX IF NOT EXISTS idx_immobilie_dokumente_immobilie_id ON immobilie_dokumente (immobilie_id);
