-- =====================================================================
-- E-SPOR TURNUVA VERITABANI: ORNEK VERILER
-- CALISTIRMA SIRASI: 1) 01_tablolar.sql  2) 02_fonksiyon_trigger.sql  3) bu dosya
-- (Trigger'lar aktifken calistirilir; MacTakim.Sonuc otomatik dolar.)
-- Kisi ID araliklari: Koc 1-4, Oyuncu 5-24, Hakem 25-27, Spiker 28-30,
--                     Izleyici 31-40
-- =====================================================================

-- ---------------- Kisi (ust tip) ----------------
INSERT INTO Kisi (KisiID, Ad, Soyad, DogumTarihi, Memleket, KisiTuru) VALUES
-- Koclar
(1,  'Murat',   'Yildiz',   '1980-04-12', 'Sakarya',   'Koc'),
(2,  'Selin',   'Aydin',    '1985-09-23', 'Istanbul',  'Koc'),
(3,  'Emre',    'Kaya',     '1983-01-30', 'Izmir',     'Koc'),
(4,  'Burak',   'Demir',    '1987-06-15', 'Trabzon',   'Koc'),
-- Oyuncular
(5,  'Ahmet',   'Celik',    '2002-03-14', 'Sakarya',   'Oyuncu'),
(6,  'Mehmet',  'Ozturk',   '2001-07-21', 'Bursa',     'Oyuncu'),
(7,  'Can',     'Arslan',   '2003-11-02', 'Ankara',    'Oyuncu'),
(8,  'Efe',     'Dogan',    '2000-05-18', 'Sakarya',   'Oyuncu'),
(9,  'Kaan',    'Polat',    '2002-12-09', 'Kocaeli',   'Oyuncu'),
(10, 'Berk',    'Sahin',    '2001-02-27', 'Istanbul',  'Oyuncu'),
(11, 'Onur',    'Koc',      '2003-08-30', 'Istanbul',  'Oyuncu'),
(12, 'Yusuf',   'Aksoy',    '2000-10-11', 'Edirne',    'Oyuncu'),
(13, 'Deniz',   'Eren',     '2002-04-05', 'Tekirdag',  'Oyuncu'),
(14, 'Arda',    'Gunes',    '2001-09-17', 'Istanbul',  'Oyuncu'),
(15, 'Cem',     'Tas',      '2002-01-22', 'Izmir',     'Oyuncu'),
(16, 'Baris',   'Kurt',     '2003-06-08', 'Manisa',    'Oyuncu'),
(17, 'Ozan',    'Yalcin',   '2000-12-25', 'Aydin',     'Oyuncu'),
(18, 'Tolga',   'Acar',     '2001-03-03', 'Izmir',     'Oyuncu'),
(19, 'Kerem',   'Bulut',    '2002-07-19', 'Mugla',     'Oyuncu'),
(20, 'Hakan',   'Cakir',    '2001-11-14', 'Trabzon',   'Oyuncu'),
(21, 'Serkan',  'Ozdemir',  '2000-02-09', 'Samsun',    'Oyuncu'),
(22, 'Furkan',  'Kilic',    '2003-05-27', 'Rize',      'Oyuncu'),
(23, 'Enes',    'Korkmaz',  '2002-08-16', 'Ordu',      'Oyuncu'),
(24, 'Mert',    'Aslan',    '2001-10-01', 'Trabzon',   'Oyuncu'),
-- Hakemler
(25, 'Ali',     'Vural',    '1978-03-10', 'Ankara',    'Hakem'),
(26, 'Zeynep',  'Tekin',    '1990-07-07', 'Istanbul',  'Hakem'),
(27, 'Hasan',   'Karaca',   '1982-11-19', 'Bursa',     'Hakem'),
-- Spikerler
(28, 'Cansu',   'Erdem',    '1992-05-05', 'Istanbul',  'Spiker'),
(29, 'Tuna',    'Basar',    '1989-09-09', 'Izmir',     'Spiker'),
(30, 'Gizem',   'Uysal',    '1994-01-16', 'Sakarya',   'Spiker'),
-- Izleyiciler
(31, 'Elif',    'Sezer',    '1999-02-14', 'Sakarya',   'Izleyici'),
(32, 'Ayse',    'Gul',      '2000-06-30', 'Istanbul',  'Izleyici'),
(33, 'Fatma',   'Ince',     '1998-10-21', 'Izmir',     'Izleyici'),
(34, 'Oguz',    'Yilmaz',   '2001-01-09', 'Trabzon',   'Izleyici'),
(35, 'Zehra',   'Boz',      '1997-04-25', 'Kocaeli',   'Izleyici'),
(36, 'Ibrahim', 'Tunc',     '1995-08-12', 'Bursa',     'Izleyici'),
(37, 'Merve',   'Cakmak',   '2002-11-03', 'Ankara',    'Izleyici'),
(38, 'Ugur',    'Sen',      '1996-12-28', 'Sakarya',   'Izleyici'),
(39, 'Buse',    'Yavuz',    '2003-03-17', 'Istanbul',  'Izleyici'),
(40, 'Kemal',   'Bayram',   '1994-07-06', 'Samsun',    'Izleyici');

-- ---------------- Bagimsiz varliklar ----------------
INSERT INTO Takim (TakimNo, TakimAdi, KurulusTarihi) VALUES
(1, 'Anadolu Kartallari',   '2018-03-15'),
(2, 'Marmara Kaplanlari',   '2019-06-01'),
(3, 'Ege Firtinasi',        '2017-09-20'),
(4, 'Karadeniz Akinlari',   '2020-01-10');

INSERT INTO Oyun (OyunID, Ad, CikisTarihi, Tur, GelistiriciSirket) VALUES
(1, 'Valorant',            '2020-06-02', 'FPS',  'Riot Games'),
(2, 'Counter-Strike 2',    '2023-09-27', 'FPS',  'Valve'),
(3, 'League of Legends',   '2009-10-27', 'MOBA', 'Riot Games');

INSERT INTO Mekan (MekanID, Ad, Sehir, EkranSayisi, KoltukSayisi) VALUES
(1, 'Sakarya Universitesi Spor Salonu', 'Sakarya',  4,   300),
(2, 'Istanbul Espor Arena',             'Istanbul', 10,  1000),
(3, 'Ankara Oyun Merkezi',              'Ankara',   6,   500);

INSERT INTO Sponsor (SponsorID, FirmaAdi, Sektor, Butce) VALUES
(1, 'TeknoMarket',  'Teknoloji', 500000.00),
(2, 'EnerjiPlus',   'Icecek',    300000.00),
(3, 'HizliNet',     'Telekom',   450000.00),
(4, 'OyunCadi',     'Perakende', 200000.00);

INSERT INTO Platform (PlatformID, PlatformAdi, Url) VALUES
(1, 'Twitch',  'https://www.twitch.tv'),
(2, 'YouTube', 'https://www.youtube.com'),
(3, 'Kick',    'https://www.kick.com');

-- ---------------- Turnuva ----------------
INSERT INTO Turnuva (TurnuvaID, Ad, TurnuvaCapi, BaslangicTarihi, BitisTarihi, OdulHavuzu, OyunID, MekanID) VALUES
(1, 'Sakarya Universiteler Kupasi',  'UniCup',        '2026-11-10', '2026-11-14',  50000.00, 1, 1),
(2, 'Turkiye Espor Sampiyonasi',     'SehirlerArasi', '2026-12-01', '2026-12-07', 250000.00, 2, 2),
(3, 'Bahar Dostluk Kupasi',          'DostlukMaci',   '2027-03-05', '2027-03-07',  10000.00, 3, 3);

-- ---------------- Alt tipler ----------------
INSERT INTO Koc (KisiID, TakimNo, LisansNo) VALUES
(1, 1, 'LSN-0001'),
(2, 2, 'LSN-0002'),
(3, 3, 'LSN-0003'),
(4, 4, 'LSN-0004');

INSERT INTO Oyuncu (KisiID, TakimNo, KocID, Rol, KontratBitis) VALUES
(5,  1, 1, 'Duelist',    '2027-12-31'),
(6,  1, 1, 'Controller', '2027-12-31'),
(7,  1, 1, 'Sentinel',   '2027-06-30'),
(8,  1, 1, 'Initiator',  '2027-06-30'),
(9,  1, 1, 'Duelist',    '2028-01-01'),
(10, 2, 2, 'Duelist',    '2027-12-31'),
(11, 2, 2, 'Controller', '2027-12-31'),
(12, 2, 2, 'Sentinel',   '2027-06-30'),
(13, 2, 2, 'Initiator',  '2027-06-30'),
(14, 2, 2, 'Duelist',    '2028-01-01'),
(15, 3, 3, 'Duelist',    '2027-12-31'),
(16, 3, 3, 'Controller', '2027-12-31'),
(17, 3, 3, 'Sentinel',   '2027-06-30'),
(18, 3, 3, 'Initiator',  '2027-06-30'),
(19, 3, 3, 'Duelist',    '2028-01-01'),
(20, 4, 4, 'Duelist',    '2027-12-31'),
(21, 4, 4, 'Controller', '2027-12-31'),
(22, 4, 4, 'Sentinel',   '2027-06-30'),
(23, 4, 4, 'Initiator',  '2027-06-30'),
(24, 4, 4, 'Duelist',    '2028-01-01');

INSERT INTO Hakem (KisiID, OyunID, YetkiSeviyesi) VALUES
(25, 1, 5),
(26, 2, 4),
(27, 3, 3);

INSERT INTO Spiker (KisiID, TurnuvaID, YayinDili, SpikerTipi) VALUES
(28, 1, 'Turkce',    'Ana Spiker'),
(29, 2, 'Turkce',    'Analist'),
(30, 1, 'Ingilizce', 'Ana Spiker');

INSERT INTO Izleyici (KisiID, TuttuguTakimNo) VALUES
(31, 1), (32, 2), (33, 3), (34, 4), (35, 1),
(36, 2), (37, 3), (38, 4), (39, 1), (40, NULL);

-- ---------------- Bilet (trigger T1: kapasite kontrolu) ----------------
INSERT INTO Bilet (IzleyiciID, TurnuvaID, BiletCesidi, KoltukNo, Fiyat, SatisTarihi) VALUES
(31, 1, 'VIP',     1,   500.00, '2026-10-20'),
(32, 1, 'VIP',     2,   500.00, '2026-10-21'),
(33, 1, 'Premium', 15,  300.00, '2026-10-22'),
(34, 1, 'Premium', 16,  300.00, '2026-10-22'),
(35, 1, 'Economy', 101, 150.00, '2026-10-25'),
(36, 1, 'Economy', 102, 150.00, '2026-10-25'),
(37, 1, 'Loca',    201, 800.00, '2026-10-30'),
(38, 2, 'VIP',     5,   750.00, '2026-11-10'),
(39, 2, 'Economy', 250, 200.00, '2026-11-12'),
(40, 2, 'Premium', 50,  400.00, '2026-11-15'),
(31, 2, 'Economy', 251, 200.00, '2026-11-15'),
(32, 3, 'Economy', 10,  100.00, '2026-12-05'),
(33, 3, 'Loca',    3,   400.00, '2026-12-06');

-- ---------------- Asama (zayif varlik) ----------------
INSERT INTO Asama (TurnuvaID, AsamaNo, Ad) VALUES
(1, 1, 'Grup'),
(1, 2, 'Final'),
(2, 1, 'Grup'),
(2, 2, 'Final'),
(3, 1, 'Final');

-- ---------------- Mac (trigger T2: tarih kontrolu) ----------------
INSERT INTO Mac (MacID, TurnuvaID, AsamaNo, MacTarihi, MacSuresi) VALUES
(1, 1, 1, '2026-11-10', 42),
(2, 1, 1, '2026-11-11', 38),
(3, 1, 2, '2026-11-14', 55),
(4, 2, 1, '2026-12-02', 47),
(5, 2, 1, '2026-12-03', 60),
(6, 2, 2, '2026-12-07', 50),
(7, 3, 1, '2027-03-06', NULL);   -- henuz oynanmadi

-- ---------------- MacTakim (Sonuc'u trigger T3 otomatik doldurur) ----------------
INSERT INTO MacTakim (MacID, TakimNo, Skor) VALUES
(1, 1, 13), (1, 2, 9),
(2, 3, 13), (2, 4, 7),
(3, 1, 16), (3, 3, 14),
(4, 1, 10), (4, 4, 13),
(5, 2, 15), (5, 3, 15),
(6, 4, 16), (6, 2, 12),
(7, 2, NULL), (7, 4, NULL);

-- ---------------- Ara tablolar ----------------
INSERT INTO TakimTurnuva (TakimNo, TurnuvaID, KatilimTarihi, Siralama) VALUES
(1, 1, '2026-10-01', 1),
(3, 1, '2026-10-02', 2),
(2, 1, '2026-10-03', 3),
(4, 1, '2026-10-04', 4),
(4, 2, '2026-11-01', 1),
(1, 2, '2026-11-02', 2),
(3, 2, '2026-11-03', 3),
(2, 2, '2026-11-04', 4),
(2, 3, '2027-02-01', NULL),
(4, 3, '2027-02-02', NULL);

INSERT INTO TakimSponsor (TakimNo, SponsorID, SozlesmeBaslangic, SozlesmeBitis, Tutar) VALUES
(1, 1, '2026-01-01', '2026-12-31', 100000.00),
(1, 2, '2026-03-01', '2027-02-28',  60000.00),
(2, 1, '2026-01-01', '2026-12-31',  90000.00),
(3, 3, '2026-02-01', '2027-01-31',  80000.00),
(4, 4, '2026-05-01', NULL,          40000.00);

INSERT INTO TurnuvaPlatform (TurnuvaID, PlatformID, IzleyiciSayisi, YayinDili) VALUES
(1, 1, 12000, 'Turkce'),
(1, 2,  8000, 'Turkce'),
(2, 1, 45000, 'Turkce'),
(2, 2, 30000, 'Ingilizce'),
(2, 3, 15000, 'Turkce'),
(3, 1,  5000, 'Turkce');

-- ---------------- OyuncuIstatistik ----------------
INSERT INTO OyuncuIstatistik (MacID, KisiID, Skor, Kill, Death, Assist) VALUES
(1, 5,  2800, 22, 14, 5),
(1, 6,  2100, 17, 15, 8),
(1, 10, 1900, 15, 17, 4),
(1, 11, 1500, 12, 18, 6),
(2, 15, 2600, 21, 13, 7),
(2, 16, 2000, 16, 14, 5),
(2, 20, 1400, 11, 19, 3),
(2, 21, 1200,  9, 18, 6),
(3, 5,  3000, 25, 18, 4),
(3, 6,  2200, 18, 20, 7),
(3, 15, 2500, 22, 19, 5),
(3, 16, 1800, 15, 21, 6),
(4, 5,  2000, 16, 19, 5),
(4, 6,  1700, 14, 18, 9),
(4, 20, 2900, 24, 15, 3),
(4, 21, 2300, 19, 16, 6),
(5, 10, 2700, 23, 20, 6),
(5, 11, 2100, 18, 21, 5),
(5, 15, 2650, 22, 21, 7),
(5, 16, 2050, 17, 22, 8),
(6, 20, 3100, 26, 16, 4),
(6, 21, 2400, 20, 17, 7),
(6, 10, 2000, 16, 22, 5),
(6, 11, 1600, 13, 23, 6);

-- ---------------------------------------------------------------------
-- SERIAL sayaclarini guncelle (ID'leri elle verdigimiz icin gerekli).
-- Aksi halde uygulama yeni kayit eklerken "duplicate key" hatasi alir.
-- ---------------------------------------------------------------------
SELECT setval(pg_get_serial_sequence('kisi', 'kisiid'),                       (SELECT MAX(KisiID) FROM Kisi));
SELECT setval(pg_get_serial_sequence('takim', 'takimno'),                     (SELECT MAX(TakimNo) FROM Takim));
SELECT setval(pg_get_serial_sequence('oyun', 'oyunid'),                       (SELECT MAX(OyunID) FROM Oyun));
SELECT setval(pg_get_serial_sequence('mekan', 'mekanid'),                     (SELECT MAX(MekanID) FROM Mekan));
SELECT setval(pg_get_serial_sequence('sponsor', 'sponsorid'),                 (SELECT MAX(SponsorID) FROM Sponsor));
SELECT setval(pg_get_serial_sequence('platform', 'platformid'),               (SELECT MAX(PlatformID) FROM Platform));
SELECT setval(pg_get_serial_sequence('turnuva', 'turnuvaid'),                 (SELECT MAX(TurnuvaID) FROM Turnuva));
SELECT setval(pg_get_serial_sequence('bilet', 'biletid'),                     (SELECT MAX(BiletID) FROM Bilet));
SELECT setval(pg_get_serial_sequence('mac', 'macid'),                         (SELECT MAX(MacID) FROM Mac));
SELECT setval(pg_get_serial_sequence('oyuncuistatistik', 'oyuncuistid'),      (SELECT MAX(OyuncuIstID) FROM OyuncuIstatistik));
