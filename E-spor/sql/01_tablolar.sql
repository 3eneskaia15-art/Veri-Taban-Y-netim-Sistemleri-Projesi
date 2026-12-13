-- =====================================================================
-- E-SPOR TURNUVA VERITABANI (PostgreSQL)
-- Tablolar, FK bagimliliklarina gore dogru sirayla olusturulur.
-- Not: Tanimlayicilarda Turkce karakter (i, s, g...) kullanilmadi.
-- =====================================================================

-- ---------------------------------------------------------------
-- 1) KALITIM: Kisi (ust tip)
-- ---------------------------------------------------------------
CREATE TABLE Kisi (
    KisiID      SERIAL PRIMARY KEY,
    Ad          VARCHAR(50) NOT NULL,
    Soyad       VARCHAR(50) NOT NULL,
    DogumTarihi DATE        NOT NULL CHECK (DogumTarihi <= CURRENT_DATE),
    Memleket    VARCHAR(50) NOT NULL,
    KisiTuru    VARCHAR(20) NOT NULL
        CHECK (KisiTuru IN ('Oyuncu', 'Koc', 'Hakem', 'Spiker', 'Izleyici')),
    UNIQUE (KisiID, KisiTuru)   -- alt tiplerin bilesik FK'si icin gerekli
);

-- ---------------------------------------------------------------
-- 2) BAGIMSIZ VARLIKLAR
-- ---------------------------------------------------------------
CREATE TABLE Takim (
    TakimNo       SERIAL PRIMARY KEY,
    TakimAdi      VARCHAR(50) NOT NULL UNIQUE,
    KurulusTarihi DATE        NOT NULL CHECK (KurulusTarihi <= CURRENT_DATE)
);

CREATE TABLE Oyun (
    OyunID            SERIAL PRIMARY KEY,
    Ad                VARCHAR(50)  NOT NULL,
    CikisTarihi       DATE         NOT NULL,
    Tur               VARCHAR(50)  NOT NULL,
    GelistiriciSirket VARCHAR(100)
);

CREATE TABLE Mekan (
    MekanID      SERIAL PRIMARY KEY,
    Ad           VARCHAR(50) NOT NULL,
    Sehir        VARCHAR(50) NOT NULL,
    EkranSayisi  INT NOT NULL CHECK (EkranSayisi  >= 0),
    KoltukSayisi INT NOT NULL CHECK (KoltukSayisi >= 0)
);

CREATE TABLE Sponsor (
    SponsorID SERIAL PRIMARY KEY,
    FirmaAdi  VARCHAR(100)  NOT NULL UNIQUE,
    Sektor    VARCHAR(50),
    Butce     NUMERIC(14,2) CHECK (Butce >= 0)
);

CREATE TABLE Platform (
    PlatformID   SERIAL PRIMARY KEY,
    PlatformAdi  VARCHAR(50) NOT NULL UNIQUE,
    Url          TEXT
);

-- ---------------------------------------------------------------
-- 3) TURNUVA
-- ---------------------------------------------------------------
CREATE TABLE Turnuva (
    TurnuvaID       SERIAL PRIMARY KEY,
    Ad              VARCHAR(100) NOT NULL,
    TurnuvaCapi     VARCHAR(20)  NOT NULL
        CHECK (TurnuvaCapi IN ('Uluslararasi', 'SehirlerArasi', 'UniCup', 'DostlukMaci')),
    BaslangicTarihi DATE NOT NULL,
    BitisTarihi     DATE NOT NULL,
    OdulHavuzu      NUMERIC(14,2) CHECK (OdulHavuzu >= 0),
    OyunID          INT NOT NULL REFERENCES Oyun(OyunID),    -- oyun silinince turnuva silinmesin
    MekanID         INT NOT NULL REFERENCES Mekan(MekanID),
    CHECK (BitisTarihi >= BaslangicTarihi)
);

-- ---------------------------------------------------------------
-- 4) ALT TIPLER (PK = FK: KisiID hem birincil anahtar hem yabanci anahtar)
-- ---------------------------------------------------------------
CREATE TABLE Koc (
    KisiID   INT PRIMARY KEY,
    KisiTuru VARCHAR(20) NOT NULL DEFAULT 'Koc' CHECK (KisiTuru = 'Koc'),
    TakimNo  INT REFERENCES Takim(TakimNo) ON DELETE SET NULL,
    LisansNo VARCHAR(30) UNIQUE,
    FOREIGN KEY (KisiID, KisiTuru) REFERENCES Kisi(KisiID, KisiTuru) ON DELETE CASCADE
);

CREATE TABLE Oyuncu (
    KisiID       INT PRIMARY KEY,
    KisiTuru     VARCHAR(20) NOT NULL DEFAULT 'Oyuncu' CHECK (KisiTuru = 'Oyuncu'),
    TakimNo      INT REFERENCES Takim(TakimNo) ON DELETE SET NULL,
    KocID        INT REFERENCES Koc(KisiID)    ON DELETE SET NULL,
    Rol          VARCHAR(50),
    KontratBitis DATE,
    FOREIGN KEY (KisiID, KisiTuru) REFERENCES Kisi(KisiID, KisiTuru) ON DELETE CASCADE
);

CREATE TABLE Hakem (
    KisiID         INT PRIMARY KEY,
    KisiTuru       VARCHAR(20) NOT NULL DEFAULT 'Hakem' CHECK (KisiTuru = 'Hakem'),
    OyunID         INT REFERENCES Oyun(OyunID) ON DELETE SET NULL,
    YetkiSeviyesi  SMALLINT CHECK (YetkiSeviyesi BETWEEN 1 AND 5),
    FOREIGN KEY (KisiID, KisiTuru) REFERENCES Kisi(KisiID, KisiTuru) ON DELETE CASCADE
);

CREATE TABLE Spiker (
    KisiID      INT PRIMARY KEY,
    KisiTuru    VARCHAR(20) NOT NULL DEFAULT 'Spiker' CHECK (KisiTuru = 'Spiker'),
    TurnuvaID   INT REFERENCES Turnuva(TurnuvaID) ON DELETE SET NULL,
    YayinDili   VARCHAR(30),
    SpikerTipi  VARCHAR(30),
    FOREIGN KEY (KisiID, KisiTuru) REFERENCES Kisi(KisiID, KisiTuru) ON DELETE CASCADE
);

CREATE TABLE Izleyici (
    KisiID          INT PRIMARY KEY,
    KisiTuru        VARCHAR(20) NOT NULL DEFAULT 'Izleyici' CHECK (KisiTuru = 'Izleyici'),
    TuttuguTakimNo  INT REFERENCES Takim(TakimNo) ON DELETE SET NULL,
    FOREIGN KEY (KisiID, KisiTuru) REFERENCES Kisi(KisiID, KisiTuru) ON DELETE CASCADE
);

-- ---------------------------------------------------------------
-- 5) BILET
-- ---------------------------------------------------------------
CREATE TABLE Bilet (
    BiletID     SERIAL PRIMARY KEY,
    IzleyiciID  INT NOT NULL REFERENCES Izleyici(KisiID) ON DELETE CASCADE,
    TurnuvaID   INT NOT NULL REFERENCES Turnuva(TurnuvaID) ON DELETE CASCADE,
    BiletCesidi VARCHAR(20) NOT NULL
        CHECK (BiletCesidi IN ('VIP', 'Premium', 'Economy', 'Loca')),
    KoltukNo    INT NOT NULL CHECK (KoltukNo > 0),
    Fiyat       NUMERIC(8,2) NOT NULL CHECK (Fiyat >= 0),
    SatisTarihi DATE NOT NULL DEFAULT CURRENT_DATE,
    UNIQUE (TurnuvaID, KoltukNo)   -- ayni koltuk ayni turnuvada iki kez satilmaz
);

-- ---------------------------------------------------------------
-- 6) ASAMA (zayif varlik) VE MAC
-- ---------------------------------------------------------------
CREATE TABLE Asama (
    TurnuvaID INT NOT NULL REFERENCES Turnuva(TurnuvaID) ON DELETE CASCADE,
    AsamaNo   INT NOT NULL,                       -- SERIAL degil: turnuva icinde 1,2,3...
    Ad        VARCHAR(50) NOT NULL,               -- Grup, Ceyrek Final, Yari Final, Final
    PRIMARY KEY (TurnuvaID, AsamaNo)              -- bilesik PK: TurnuvaID hem PK hem FK
);

CREATE TABLE Mac (
    MacID     SERIAL PRIMARY KEY,
    TurnuvaID INT NOT NULL,
    AsamaNo   INT NOT NULL,
    MacTarihi DATE NOT NULL,
    MacSuresi INT CHECK (MacSuresi > 0),          -- dakika cinsinden
    FOREIGN KEY (TurnuvaID, AsamaNo)              -- tek bilesik FK
        REFERENCES Asama(TurnuvaID, AsamaNo) ON DELETE CASCADE
);

-- ---------------------------------------------------------------
-- 7) ARA TABLOLAR (bilesik PK; PK/FK alanlari)
-- ---------------------------------------------------------------
CREATE TABLE MacTakim (
    MacID   INT NOT NULL REFERENCES Mac(MacID)     ON DELETE CASCADE,
    TakimNo INT NOT NULL REFERENCES Takim(TakimNo) ON DELETE CASCADE,
    Skor    INT CHECK (Skor >= 0),
    Sonuc   VARCHAR(12) CHECK (Sonuc IN ('Galibiyet', 'Maglubiyet', 'Beraberlik')),
    PRIMARY KEY (MacID, TakimNo)
);

CREATE TABLE TakimTurnuva (
    TakimNo       INT NOT NULL REFERENCES Takim(TakimNo)       ON DELETE CASCADE,
    TurnuvaID     INT NOT NULL REFERENCES Turnuva(TurnuvaID)   ON DELETE CASCADE,
    KatilimTarihi DATE,
    Siralama      INT CHECK (Siralama > 0),
    PRIMARY KEY (TakimNo, TurnuvaID)
);

CREATE TABLE TakimSponsor (
    TakimNo           INT NOT NULL REFERENCES Takim(TakimNo)     ON DELETE CASCADE,
    SponsorID         INT NOT NULL REFERENCES Sponsor(SponsorID) ON DELETE CASCADE,
    SozlesmeBaslangic DATE NOT NULL,
    SozlesmeBitis     DATE,
    Tutar             NUMERIC(14,2) CHECK (Tutar >= 0),
    PRIMARY KEY (TakimNo, SponsorID),
    CHECK (SozlesmeBitis IS NULL OR SozlesmeBitis >= SozlesmeBaslangic)
);

CREATE TABLE TurnuvaPlatform (
    TurnuvaID      INT NOT NULL REFERENCES Turnuva(TurnuvaID)   ON DELETE CASCADE,
    PlatformID     INT NOT NULL REFERENCES Platform(PlatformID) ON DELETE CASCADE,
    IzleyiciSayisi INT CHECK (IzleyiciSayisi >= 0),
    YayinDili      VARCHAR(30),
    PRIMARY KEY (TurnuvaID, PlatformID)
);

-- ---------------------------------------------------------------
-- 8) OYUNCU ISTATISTIK
-- ---------------------------------------------------------------
CREATE TABLE OyuncuIstatistik (
    OyuncuIstID SERIAL PRIMARY KEY,
    MacID       INT NOT NULL REFERENCES Mac(MacID)       ON DELETE CASCADE,
    KisiID      INT NOT NULL REFERENCES Oyuncu(KisiID)   ON DELETE CASCADE,
    Skor        INT NOT NULL DEFAULT 0,
    Kill        INT NOT NULL DEFAULT 0 CHECK (Kill   >= 0),
    Death       INT NOT NULL DEFAULT 0 CHECK (Death  >= 0),
    Assist      INT NOT NULL DEFAULT 0 CHECK (Assist >= 0),
    UNIQUE (MacID, KisiID)        -- bir oyuncunun bir maca tek istatistik satiri
);
