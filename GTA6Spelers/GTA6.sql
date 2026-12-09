-- ============================================================
--  Examen programmeren 6ADA - december 2026
--  Databank: gta6
--  Voer dit volledige script uit in MySQL Workbench
--  (bliksemschicht-knop "Execute"). Het script maakt de databank
--  opnieuw aan en vult ze met testgegevens van 5 spelers.
-- ============================================================

DROP DATABASE IF EXISTS gta6;
CREATE DATABASE gta6;
USE gta6;

-- ------------------------------------------------------------
--  Tabel speler
-- ------------------------------------------------------------
CREATE TABLE speler (
  idSpeler   INT NOT NULL AUTO_INCREMENT,
  Gamertag   VARCHAR(45) NOT NULL,
  Voornaam   VARCHAR(45) NOT NULL,
  Achternaam VARCHAR(45) NOT NULL,
  PRIMARY KEY (idSpeler)
) ENGINE = InnoDB;

-- ------------------------------------------------------------
--  Tabel missie: elke rij is een missie die een speler
--  succesvol volbracht heeft.
--  Speeltijd = aantal minuten dat de speler nodig had.
--  Beloning  = verdiend bedrag in dollar (geheel getal).
-- ------------------------------------------------------------
CREATE TABLE missie (
  idMissie        INT NOT NULL AUTO_INCREMENT,
  Missienaam      VARCHAR(60) NOT NULL,
  Speeltijd       INT NOT NULL,
  Beloning        INT NOT NULL,
  speler_idSpeler INT NOT NULL,
  PRIMARY KEY (idMissie),
  INDEX fk_missie_speler_idx (speler_idSpeler),
  CONSTRAINT fk_missie_speler
    FOREIGN KEY (speler_idSpeler)
    REFERENCES speler (idSpeler)
    ON DELETE CASCADE
    ON UPDATE CASCADE
) ENGINE = InnoDB;

-- ------------------------------------------------------------
--  Testgegevens
-- ------------------------------------------------------------
INSERT INTO speler (Gamertag, Voornaam, Achternaam) VALUES
  ('ViceCityVibes', 'Lander', 'Peeters'),
  ('LeonidaLuna',   'Amber',  'Janssens'),
  ('FloridaFlash',  'Senne',  'Maes'),
  ('PalmBeachPro',  'Noor',   'Willems'),
  ('SwampKing',     'Wout',   'Claes');

INSERT INTO missie (Missienaam, Speeltijd, Beloning, speler_idSpeler) VALUES
  -- speler 1: ViceCityVibes
  ('Prologue',      24,  500, 1),
  ('Gone Fishing',  18, 2500, 1),
  ('Gear Up',       15, 1500, 1),
  ('Pipework',      21, 4000, 1),
  ('Island Dreams', 27, 3500, 1),
  ('Feng Shui',     19, 5000, 1),
  ('Coming Home',   23, 2000, 1),
  ('Down to Earth', 32, 6500, 1),
  ('Clear Skies',   26, 7500, 1),
  ('Swamped',       28, 8000, 1),
  -- speler 2: LeonidaLuna
  ('Prologue',      26,  500, 2),
  ('Gone Fishing',  20, 2500, 2),
  ('Gear Up',       14, 1500, 2),
  ('Pipework',      25, 4000, 2),
  ('Island Dreams', 22, 3500, 2),
  ('Feng Shui',     17, 5000, 2),
  -- speler 3: FloridaFlash
  ('Prologue',      29,  500, 3),
  ('Gone Fishing',  22, 2500, 3),
  ('Gear Up',       17, 1500, 3),
  ('Pipework',      26, 4000, 3),
  ('Island Dreams', 19, 3500, 3),
  -- speler 4: PalmBeachPro
  ('Prologue',      21,  500, 4),
  ('Gone Fishing',  16, 2500, 4),
  ('Gear Up',       13, 1500, 4),
  ('Pipework',      18, 4000, 4),
  -- speler 5: SwampKing
  ('Prologue',      33,  500, 5),
  ('Gone Fishing',  25, 2500, 5);
