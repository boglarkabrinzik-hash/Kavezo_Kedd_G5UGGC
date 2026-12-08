IF DB_ID('KavezoDb') IS NULL
    CREATE DATABASE KavezoDb;
GO
USE KavezoDb;
GO

DROP TABLE IF EXISTS Brews;
DROP TABLE IF EXISTS Coffees;
DROP TABLE IF EXISTS Roasters;
DROP TABLE IF EXISTS Origins;
GO

CREATE TABLE Origins (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    Country    NVARCHAR(60)  NOT NULL,
    Region     NVARCHAR(80)  NOT NULL,
    AltitudeM  INT           NOT NULL,
    Latitude   DECIMAL(8,5)  NOT NULL,
    Longitude  DECIMAL(8,5)  NOT NULL,
    CONSTRAINT CK_Origins_Altitude CHECK (AltitudeM BETWEEN 0 AND 3000),
    CONSTRAINT CK_Origins_Lat      CHECK (Latitude  BETWEEN -90  AND 90),
    CONSTRAINT CK_Origins_Lon      CHECK (Longitude BETWEEN -180 AND 180)
);

CREATE TABLE Roasters (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Name     NVARCHAR(80) NOT NULL,
    City     NVARCHAR(60) NOT NULL,
    Website  NVARCHAR(200) NULL,
    CONSTRAINT UQ_Roasters_Name UNIQUE (Name)
);

CREATE TABLE Coffees (
    Id            INT IDENTITY(1,1) PRIMARY KEY,
    Name          NVARCHAR(100) NOT NULL,
    OriginId      INT NOT NULL,
    RoasterId     INT NOT NULL,
    Process       NVARCHAR(30)  NOT NULL,
    RoastLevel    NVARCHAR(20)  NOT NULL,
    RoastDate     DATE          NOT NULL,
    PriceHuf250g  INT           NOT NULL,
    ScaScore      DECIMAL(4,1)  NOT NULL,
    TastingNotes  NVARCHAR(200) NULL,
    CONSTRAINT FK_Coffees_Origins  FOREIGN KEY (OriginId)  REFERENCES Origins(Id),
    CONSTRAINT FK_Coffees_Roasters FOREIGN KEY (RoasterId) REFERENCES Roasters(Id),
    CONSTRAINT CK_Coffees_Score    CHECK (ScaScore BETWEEN 0 AND 100),
    CONSTRAINT CK_Coffees_Price    CHECK (PriceHuf250g > 0),
    CONSTRAINT CK_Coffees_Roast    CHECK (RoastLevel IN ('light','medium','dark'))
);

CREATE TABLE Brews (
    Id          INT IDENTITY(1,1) PRIMARY KEY,
    CoffeeId    INT NOT NULL,
    Method      NVARCHAR(30) NOT NULL,
    DoseG       DECIMAL(5,1) NOT NULL,
    WaterG      DECIMAL(6,1) NOT NULL,
    BrewTimeSec INT          NOT NULL,
    Tds         DECIMAL(4,2) NULL,
    Rating      TINYINT      NOT NULL,
    BrewedAt    DATETIME2    NOT NULL CONSTRAINT DF_Brews_BrewedAt DEFAULT SYSDATETIME(),
    CONSTRAINT FK_Brews_Coffees FOREIGN KEY (CoffeeId) REFERENCES Coffees(Id) ON DELETE CASCADE,
    CONSTRAINT CK_Brews_Dose   CHECK (DoseG > 0),
    CONSTRAINT CK_Brews_Water  CHECK (WaterG > DoseG),
    CONSTRAINT CK_Brews_Rating CHECK (Rating BETWEEN 1 AND 10)
);
GO

INSERT INTO Origins (Country, Region, AltitudeM, Latitude, Longitude) VALUES
(N'Etiópia',   N'Yirgacheffe',      2000,   6.16250,  38.20560),
(N'Etiópia',   N'Guji',             2100,   5.75000,  39.00000),
(N'Kenya',     N'Nyeri',            1800,  -0.42010,  36.94760),
(N'Kolumbia',  N'Huila',            1700,   2.53590, -75.52770),
(N'Brazília',  N'Cerrado Mineiro',  1100, -18.94000, -46.99000),
(N'Guatemala', N'Antigua',          1500,  14.55720, -90.73330),
(N'Panama',    N'Boquete',          1650,   8.78040, -82.44120);

INSERT INTO Roasters (Name, City, Website) VALUES
(N'Kontakt Coffee Roasters', N'Budapest', N'https://kontaktcoffee.com'),
(N'Casino Mocca',            N'Szeged',   NULL),
(N'Dorado Roastery',         N'Budapest', NULL),
(N'Tim Wendelboe',           N'Oslo',     N'https://timwendelboe.no');

INSERT INTO Coffees (Name, OriginId, RoasterId, Process, RoastLevel, RoastDate, PriceHuf250g, ScaScore, TastingNotes) VALUES
(N'Yirgacheffe Konga',   1, 1, N'washed',    'light',  DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), 5900, 87.5, N'jázmin, bergamott, citrom'),
(N'Guji Hambela',        2, 3, N'natural',   'light',  DATEADD(DAY, -18, CAST(GETDATE() AS DATE)), 6400, 88.0, N'áfonya, eper, kakaó'),
(N'Nyeri Gatomboya AA',  3, 4, N'washed',    'light',  DATEADD(DAY, -25, CAST(GETDATE() AS DATE)), 8900, 89.0, N'feketeribizli, paradicsom, grapefruit'),
(N'Huila Pink Bourbon',  4, 1, N'honey',     'medium', DATEADD(DAY,  -6, CAST(GETDATE() AS DATE)), 7200, 87.0, N'rózsa, őszibarack, nádcukor'),
(N'Cerrado Santos',      5, 2, N'natural',   'medium', DATEADD(DAY, -40, CAST(GETDATE() AS DATE)), 3900, 83.5, N'mogyoró, tejcsokoládé, karamell'),
(N'Antigua La Reunion',  6, 2, N'washed',    'dark',   DATEADD(DAY, -15, CAST(GETDATE() AS DATE)), 4500, 84.0, N'étcsokoládé, fűszeres, dió'),
(N'Boquete Geisha',      7, 4, N'anaerobic', 'light',  DATEADD(DAY,  -9, CAST(GETDATE() AS DATE)), 18900, 91.5, N'jázmin, mangó, mézes tea');

INSERT INTO Brews (CoffeeId, Method, DoseG, WaterG, BrewTimeSec, Tds, Rating, BrewedAt) VALUES
(1, N'V60',       15.0, 250.0, 180, 1.38, 9, DATEADD(DAY, -8, SYSDATETIME())),
(1, N'AeroPress', 17.0, 220.0, 120, 1.55, 7, DATEADD(DAY, -7, SYSDATETIME())),
(2, N'V60',       15.0, 250.0, 195, 1.32, 8, DATEADD(DAY, -6, SYSDATETIME())),
(3, N'Chemex',    30.0, 500.0, 270, 1.21, 8, DATEADD(DAY, -5, SYSDATETIME())),
(4, N'V60',       16.0, 260.0, 170, 1.41, 9, DATEADD(DAY, -4, SYSDATETIME())),
(5, N'Espresso',  18.0,  40.0,  28, 9.50, 6, DATEADD(DAY, -3, SYSDATETIME())),
(6, N'French Press', 20.0, 320.0, 240, 1.18, 6, DATEADD(DAY, -2, SYSDATETIME())),
(7, N'V60',       14.0, 230.0, 165, 1.30, 10, DATEADD(DAY, -1, SYSDATETIME()));
GO
