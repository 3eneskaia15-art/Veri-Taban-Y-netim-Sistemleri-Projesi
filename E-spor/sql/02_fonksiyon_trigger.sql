-- =====================================================================
-- E-SPOR TURNUVA VERITABANI: FONKSIYON / SAKLI YORDAM VE TRIGGER'LAR
-- Bu dosya tablolar olusturulduktan SONRA calistirilmalidir.
-- =====================================================================

-- =====================================================================
-- BOLUM 1: FONKSIYONLAR / SAKLI YORDAMLAR (uygulamadan cagrilacak)
-- =====================================================================

-- ---------------------------------------------------------------
-- F1) sp_bilet_sat : Bilet satisi yapar, olusan BiletID'yi dondurur.
-- Cagri: CALL sp_bilet_sat(1, 1, 'VIP', 10, 500, NULL);
-- ---------------------------------------------------------------
CREATE OR REPLACE PROCEDURE sp_bilet_sat(
    p_izleyici INT,
    p_turnuva  INT,
    p_cesit    VARCHAR,
    p_koltuk   INT,
    p_fiyat    NUMERIC,
    INOUT p_bilet_id INT DEFAULT NULL
)
LANGUAGE plpgsql
AS $$
BEGIN
    INSERT INTO Bilet (IzleyiciID, TurnuvaID, BiletCesidi, KoltukNo, Fiyat)
    VALUES (p_izleyici, p_turnuva, p_cesit, p_koltuk, p_fiyat)
    RETURNING BiletID INTO p_bilet_id;
EXCEPTION
    WHEN unique_violation THEN
        RAISE EXCEPTION 'Koltuk % bu turnuva icin zaten satilmis.', p_koltuk;
END;
$$;

-- ---------------------------------------------------------------
-- F2) fn_takim_puan_durumu : Turnuvadaki takimlarin puan tablosu.
-- Galibiyet = 3 puan, Beraberlik = 1 puan, Maglubiyet = 0 puan.
-- Cagri: SELECT * FROM fn_takim_puan_durumu(1);
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_takim_puan_durumu(p_turnuva_id INT)
RETURNS TABLE (
    takim_no   INT,
    takim_adi  VARCHAR,
    oynanan    BIGINT,
    galibiyet  BIGINT,
    maglubiyet BIGINT,
    beraberlik BIGINT,
    puan       BIGINT
)
LANGUAGE sql
AS $$
    SELECT t.TakimNo,
           t.TakimAdi,
           COUNT(mt.MacID),
           COUNT(*) FILTER (WHERE mt.Sonuc = 'Galibiyet'),
           COUNT(*) FILTER (WHERE mt.Sonuc = 'Maglubiyet'),
           COUNT(*) FILTER (WHERE mt.Sonuc = 'Beraberlik'),
           3 * COUNT(*) FILTER (WHERE mt.Sonuc = 'Galibiyet')
             + COUNT(*) FILTER (WHERE mt.Sonuc = 'Beraberlik')
    FROM TakimTurnuva tt
    JOIN Takim t          ON t.TakimNo = tt.TakimNo
    LEFT JOIN Mac m       ON m.TurnuvaID = tt.TurnuvaID
    LEFT JOIN MacTakim mt ON mt.MacID = m.MacID AND mt.TakimNo = tt.TakimNo
    WHERE tt.TurnuvaID = p_turnuva_id
    GROUP BY t.TakimNo, t.TakimAdi
    ORDER BY 7 DESC, 4 DESC, t.TakimAdi;
$$;

-- ---------------------------------------------------------------
-- F3) fn_oyuncu_kd : Oyuncunun toplam Kill / Death orani.
-- Cagri: SELECT fn_oyuncu_kd(5);
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_oyuncu_kd(p_kisi_id INT)
RETURNS NUMERIC AS $$
DECLARE
    v_kill  INT;
    v_death INT;
BEGIN
    SELECT COALESCE(SUM(Kill), 0), COALESCE(SUM(Death), 0)
    INTO v_kill, v_death
    FROM OyuncuIstatistik
    WHERE KisiID = p_kisi_id;

    IF v_death = 0 THEN
        RETURN v_kill;
    END IF;
    RETURN ROUND(v_kill::NUMERIC / v_death, 2);
END;
$$ LANGUAGE plpgsql;

-- ---------------------------------------------------------------
-- F4) fn_turnuva_bilet_geliri : Turnuvanin toplam bilet geliri.
-- Cagri: SELECT fn_turnuva_bilet_geliri(1);
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION fn_turnuva_bilet_geliri(p_turnuva_id INT)
RETURNS NUMERIC AS $$
    SELECT COALESCE(SUM(Fiyat), 0) FROM Bilet WHERE TurnuvaID = p_turnuva_id;
$$ LANGUAGE sql;


-- =====================================================================
-- BOLUM 2: TRIGGER'LAR (otomatik calisir)
-- =====================================================================

-- ---------------------------------------------------------------
-- T1) trg_bilet_kapasite : Satilan bilet sayisi mekan kapasitesini
-- asamaz ve koltuk no kapasiteden buyuk olamaz.
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION trg_fn_bilet_kapasite()
RETURNS TRIGGER AS $$
DECLARE
    v_kapasite INT;
    v_satilan  INT;
BEGIN
    SELECT m.KoltukSayisi INTO v_kapasite
    FROM Turnuva t
    JOIN Mekan m ON m.MekanID = t.MekanID
    WHERE t.TurnuvaID = NEW.TurnuvaID;

    SELECT COUNT(*) INTO v_satilan
    FROM Bilet
    WHERE TurnuvaID = NEW.TurnuvaID;

    IF v_satilan >= v_kapasite THEN
        RAISE EXCEPTION 'Mekan kapasitesi doldu (kapasite: %).', v_kapasite;
    END IF;

    IF NEW.KoltukNo > v_kapasite THEN
        RAISE EXCEPTION 'Gecersiz koltuk no: % (mekanda % koltuk var).',
                        NEW.KoltukNo, v_kapasite;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_bilet_kapasite
BEFORE INSERT ON Bilet
FOR EACH ROW EXECUTE FUNCTION trg_fn_bilet_kapasite();

-- ---------------------------------------------------------------
-- T2) trg_mac_tarih_kontrol : Mac tarihi turnuvanin baslangic ve
-- bitis tarihleri arasinda olmak zorundadir.
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION trg_fn_mac_tarih_kontrol()
RETURNS TRIGGER AS $$
DECLARE
    v_bas DATE;
    v_bit DATE;
BEGIN
    SELECT BaslangicTarihi, BitisTarihi INTO v_bas, v_bit
    FROM Turnuva
    WHERE TurnuvaID = NEW.TurnuvaID;

    IF NEW.MacTarihi < v_bas OR NEW.MacTarihi > v_bit THEN
        RAISE EXCEPTION 'Mac tarihi (%) turnuva tarihleri (% - %) disinda olamaz.',
                        NEW.MacTarihi, v_bas, v_bit;
    END IF;

    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_mac_tarih_kontrol
BEFORE INSERT OR UPDATE ON Mac
FOR EACH ROW EXECUTE FUNCTION trg_fn_mac_tarih_kontrol();

-- ---------------------------------------------------------------
-- T3) trg_mactakim_sonuc : Bir macin iki takiminin da skoru girilince
-- Sonuc alanlari (Galibiyet / Maglubiyet / Beraberlik) otomatik dolar.
-- (Sonuc guncellemesi sadece Sonuc kolonunu degistirdigi icin,
--  "UPDATE OF Skor" sayesinde trigger tekrar tetiklenmez.)
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION trg_fn_mactakim_sonuc()
RETURNS TRIGGER AS $$
DECLARE
    v_adet INT;
BEGIN
    SELECT COUNT(*) INTO v_adet
    FROM MacTakim
    WHERE MacID = NEW.MacID AND Skor IS NOT NULL;

    IF v_adet = 2 THEN
        UPDATE MacTakim a
        SET Sonuc = CASE
                        WHEN a.Skor > b.Skor THEN 'Galibiyet'
                        WHEN a.Skor < b.Skor THEN 'Maglubiyet'
                        ELSE 'Beraberlik'
                    END
        FROM MacTakim b
        WHERE a.MacID = NEW.MacID
          AND b.MacID = a.MacID
          AND b.TakimNo <> a.TakimNo;
    END IF;

    RETURN NULL;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_mactakim_sonuc
AFTER INSERT OR UPDATE OF Skor ON MacTakim
FOR EACH ROW EXECUTE FUNCTION trg_fn_mactakim_sonuc();

-- ---------------------------------------------------------------
-- T4) trg_oyuncu_koc_takim : Oyuncunun takimi ile kocunun takimi
-- ayni olmak zorundadir.
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION trg_fn_oyuncu_koc_takim()
RETURNS TRIGGER AS $$
DECLARE
    v_koc_takim INT;
BEGIN
    IF NEW.KocID IS NOT NULL THEN
        SELECT TakimNo INTO v_koc_takim FROM Koc WHERE KisiID = NEW.KocID;
        IF v_koc_takim IS DISTINCT FROM NEW.TakimNo THEN
            RAISE EXCEPTION 'Oyuncunun takimi ile kocunun takimi ayni olmali.';
        END IF;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_oyuncu_koc_takim
BEFORE INSERT OR UPDATE ON Oyuncu
FOR EACH ROW EXECUTE FUNCTION trg_fn_oyuncu_koc_takim();

-- ---------------------------------------------------------------
-- T5 (EKSTRA) trg_mactakim_takim_siniri : Bir macta en fazla 2 takim.
-- ---------------------------------------------------------------
CREATE OR REPLACE FUNCTION trg_fn_mactakim_takim_siniri()
RETURNS TRIGGER AS $$
DECLARE
    v_adet INT;
BEGIN
    SELECT COUNT(*) INTO v_adet FROM MacTakim WHERE MacID = NEW.MacID;
    IF v_adet >= 2 THEN
        RAISE EXCEPTION 'Bir macta en fazla 2 takim bulunabilir (MacID: %).', NEW.MacID;
    END IF;
    RETURN NEW;
END;
$$ LANGUAGE plpgsql;

CREATE TRIGGER trg_mactakim_takim_siniri
BEFORE INSERT ON MacTakim
FOR EACH ROW EXECUTE FUNCTION trg_fn_mactakim_takim_siniri();
