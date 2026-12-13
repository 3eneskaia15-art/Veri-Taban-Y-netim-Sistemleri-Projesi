using Npgsql;
using NpgsqlTypes;
using System.Data;

namespace E_spor
{
    public partial class Form1 : Form
    {
       
        private string baglantiCumlesi = string.Empty;

        public Form1()
        {
            InitializeComponent();
        }

        public Form1(string baglantiCumlesi) : this()
        {
            this.baglantiCumlesi = baglantiCumlesi;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cmbTablo.Items.AddRange(new object[]
            {
                "kisi",
                "takim",
                "oyun",
                "mekan",
                "sponsor",
                "platform",
                "turnuva",
                "koc",
                "oyuncu",
                "hakem",
                "spiker",
                "izleyici",
                "bilet",
                "asama",
                "mac",
                "macTakim",
                "takimTurnuva",
                "takimSponsor",
                "turnuvaPlatform",
                "oyuncuIstatistik"
            });

            TumPanelleriGizle();

            try
            {
                RaporSecimleriniDoldur();
                cmbTablo.SelectedIndex = 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Veritabani tablolari yuklenemedi. Secili veritabaninda SQL betiklerinin (01_tablolar.sql, 02_fonksiyon_trigger.sql, 03_ornek_veriler.sql) calistirildigindan emin olun.\n\nDetay: " + ex.Message,
                    "Veritabani Hatasi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void TumPanelleriGizle()
        {
            Panel[] paneller =
            {
                pnlKisi, pnlKoc, pnlOyuncu, pnlHakem, pnlSpiker, pnlIzleyici,
                pnlTakim, pnlOyun, pnlMekan, pnlSponsor, pnlPlatform, pnlTurnuva,
                pnlBilet, pnlAsama, pnlMac, pnlMacTakim, pnlTakimTurnuva,
                pnlTakimSponsor, pnlTurnuvaPlatform, pnlOyuncuIstatistik
            };
            foreach (Panel pnl in paneller)
                pnl.Visible = false;
        }

        // =================================================================
        // VERITABANI YARDIMCI METOTLARI
        // =================================================================
        private DataTable SorguCalistirDataTable(string sql, params NpgsqlParameter[] parametreler)
        {
            using var conn = new NpgsqlConnection(baglantiCumlesi);
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parametreler.Length > 0)
                cmd.Parameters.AddRange(parametreler);
            using var da = new NpgsqlDataAdapter(cmd);
            var dt = new DataTable();
            da.Fill(dt);
            return dt;
        }

        private void KomutCalistir(string sql, params NpgsqlParameter[] parametreler)
        {
            using var conn = new NpgsqlConnection(baglantiCumlesi);
            conn.Open();
            using var cmd = new NpgsqlCommand(sql, conn);
            if (parametreler.Length > 0)
                cmd.Parameters.AddRange(parametreler);
            cmd.ExecuteNonQuery();
        }

        private static object ParamOrNull(object? deger) => deger ?? DBNull.Value;

        private static object TextOrNull(TextBox txt) =>
            string.IsNullOrWhiteSpace(txt.Text) ? DBNull.Value : txt.Text.Trim();

        private static object ParseNullableInt(TextBox txt) =>
            string.IsNullOrWhiteSpace(txt.Text) ? DBNull.Value : int.Parse(txt.Text.Trim());

        private static object ParseNullableDecimal(TextBox txt) =>
            string.IsNullOrWhiteSpace(txt.Text) ? DBNull.Value : decimal.Parse(txt.Text.Trim());

        private static void ComboSec(ComboBox cmb, object? value)
        {
            if (value == null || value == DBNull.Value)
            {
                if (cmb.Items.Count > 0) cmb.SelectedIndex = 0;
                return;
            }
            cmb.SelectedValue = value;
        }

        private void DoldurComboBox(ComboBox cmb, string sql, string displayMember, string valueMember, bool bosSecenekEkle = false, params NpgsqlParameter[] parametreler)
        {
            DataTable dt = SorguCalistirDataTable(sql, parametreler);

            DataColumn displayKolon = KolonBul(dt, displayMember);
            DataColumn valueKolon = KolonBul(dt, valueMember);

            if (bosSecenekEkle)
            {
                DataRow bosSatir = dt.NewRow();
                bosSatir[valueKolon] = DBNull.Value;
                bosSatir[displayKolon] = "(Yok)";
                dt.Rows.InsertAt(bosSatir, 0);
            }

            cmb.DataSource = null;
            cmb.DisplayMember = displayKolon.ColumnName;
            cmb.ValueMember = valueKolon.ColumnName;
            cmb.DataSource = dt;
        }

        private static DataColumn KolonBul(DataTable dt, string ad)
        {
            foreach (DataColumn c in dt.Columns)
                if (string.Equals(c.ColumnName, ad, StringComparison.OrdinalIgnoreCase))
                    return c;

            throw new ArgumentException($"'{ad}' kolonu sorguda yok. Mevcut kolonlar: " +
                string.Join(", ", dt.Columns.Cast<DataColumn>().Select(x => x.ColumnName)));
        }
        private void RaporSecimleriniDoldur()
        {
            DoldurComboBox(cmbRaporTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID");
            DoldurComboBox(cmbRaporOyuncu,
                "SELECT o.KisiID, k.Ad || ' ' || k.Soyad AS AdSoyad FROM Oyuncu o JOIN Kisi k ON k.KisiID = o.KisiID ORDER BY o.KisiID",
                "AdSoyad", "KisiID");
        }

        // =================================================================
        // LISTELEME VE ARAMA
        // =================================================================
        private string AktifSelectSorgusu(string tablo)
        {
            return tablo switch
            {
                "kisi" => "SELECT KisiID, Ad, Soyad, DogumTarihi, Memleket, KisiTuru FROM Kisi ORDER BY KisiID",
                "takim" => "SELECT TakimNo, TakimAdi, KurulusTarihi FROM Takim ORDER BY TakimNo",
                "oyun" => "SELECT OyunID, Ad, CikisTarihi, Tur, GelistiriciSirket FROM Oyun ORDER BY OyunID",
                "mekan" => "SELECT MekanID, Ad, Sehir, EkranSayisi, KoltukSayisi FROM Mekan ORDER BY MekanID",
                "sponsor" => "SELECT SponsorID, FirmaAdi, Sektor, Butce FROM Sponsor ORDER BY SponsorID",
                "platform" => "SELECT PlatformID, PlatformAdi, Url FROM Platform ORDER BY PlatformID",
                "turnuva" =>
                    "SELECT t.TurnuvaID, t.Ad, t.TurnuvaCapi, t.BaslangicTarihi, t.BitisTarihi, t.OdulHavuzu, " +
                    "t.OyunID, o.Ad AS OyunAdi, t.MekanID, m.Ad AS MekanAdi " +
                    "FROM Turnuva t " +
                    "JOIN Oyun o ON o.OyunID = t.OyunID " +
                    "JOIN Mekan m ON m.MekanID = t.MekanID " +
                    "ORDER BY t.TurnuvaID",
                "koc" =>
                    "SELECT k.KisiID, k.Ad, k.Soyad, k.DogumTarihi, k.Memleket, c.TakimNo, t.TakimAdi, c.LisansNo " +
                    "FROM Koc c " +
                    "JOIN Kisi k ON k.KisiID = c.KisiID " +
                    "LEFT JOIN Takim t ON t.TakimNo = c.TakimNo " +
                    "ORDER BY k.KisiID",
                "oyuncu" =>
                    "SELECT k.KisiID, k.Ad, k.Soyad, k.DogumTarihi, k.Memleket, o.TakimNo, t.TakimAdi, " +
                    "o.KocID, kc.Ad || ' ' || kc.Soyad AS KocAdi, o.Rol, o.KontratBitis " +
                    "FROM Oyuncu o " +
                    "JOIN Kisi k ON k.KisiID = o.KisiID " +
                    "LEFT JOIN Takim t ON t.TakimNo = o.TakimNo " +
                    "LEFT JOIN Kisi kc ON kc.KisiID = o.KocID " +
                    "ORDER BY k.KisiID",
                "hakem" =>
                    "SELECT k.KisiID, k.Ad, k.Soyad, k.DogumTarihi, k.Memleket, h.OyunID, o.Ad AS OyunAdi, h.YetkiSeviyesi " +
                    "FROM Hakem h " +
                    "JOIN Kisi k ON k.KisiID = h.KisiID " +
                    "LEFT JOIN Oyun o ON o.OyunID = h.OyunID " +
                    "ORDER BY k.KisiID",
                "spiker" =>
                    "SELECT k.KisiID, k.Ad, k.Soyad, k.DogumTarihi, k.Memleket, s.TurnuvaID, t.Ad AS TurnuvaAdi, s.YayinDili, s.SpikerTipi " +
                    "FROM Spiker s " +
                    "JOIN Kisi k ON k.KisiID = s.KisiID " +
                    "LEFT JOIN Turnuva t ON t.TurnuvaID = s.TurnuvaID " +
                    "ORDER BY k.KisiID",
                "izleyici" =>
                    "SELECT k.KisiID, k.Ad, k.Soyad, k.DogumTarihi, k.Memleket, i.TuttuguTakimNo, t.TakimAdi AS TuttuguTakim " +
                    "FROM Izleyici i " +
                    "JOIN Kisi k ON k.KisiID = i.KisiID " +
                    "LEFT JOIN Takim t ON t.TakimNo = i.TuttuguTakimNo " +
                    "ORDER BY k.KisiID",
                "bilet" =>
                    "SELECT b.BiletID, b.IzleyiciID, k.Ad || ' ' || k.Soyad AS Izleyici, " +
                    "b.TurnuvaID, t.Ad AS TurnuvaAdi, b.BiletCesidi, b.KoltukNo, b.Fiyat, b.SatisTarihi " +
                    "FROM Bilet b " +
                    "JOIN Kisi k ON k.KisiID = b.IzleyiciID " +
                    "JOIN Turnuva t ON t.TurnuvaID = b.TurnuvaID " +
                    "ORDER BY b.BiletID",
                "asama" =>
                    "SELECT a.TurnuvaID, t.Ad AS TurnuvaAdi, a.AsamaNo, a.Ad AS AsamaAdi " +
                    "FROM Asama a " +
                    "JOIN Turnuva t ON t.TurnuvaID = a.TurnuvaID " +
                    "ORDER BY a.TurnuvaID, a.AsamaNo",
                "mac" =>
                    "SELECT m.MacID, m.TurnuvaID, t.Ad AS TurnuvaAdi, m.AsamaNo, a.Ad AS AsamaAdi, m.MacTarihi, m.MacSuresi " +
                    "FROM Mac m " +
                    "JOIN Turnuva t ON t.TurnuvaID = m.TurnuvaID " +
                    "JOIN Asama a ON a.TurnuvaID = m.TurnuvaID AND a.AsamaNo = m.AsamaNo " +
                    "ORDER BY m.MacID",
                "macTakim" =>
                    "SELECT mt.MacID, m.MacTarihi, mt.TakimNo, t.TakimAdi, mt.Skor, mt.Sonuc " +
                    "FROM MacTakim mt " +
                    "JOIN Mac m ON m.MacID = mt.MacID " +
                    "JOIN Takim t ON t.TakimNo = mt.TakimNo " +
                    "ORDER BY mt.MacID, mt.TakimNo",
                "takimTurnuva" =>
                    "SELECT tt.TakimNo, t.TakimAdi, tt.TurnuvaID, tu.Ad AS TurnuvaAdi, tt.KatilimTarihi, tt.Siralama " +
                    "FROM TakimTurnuva tt " +
                    "JOIN Takim t ON t.TakimNo = tt.TakimNo " +
                    "JOIN Turnuva tu ON tu.TurnuvaID = tt.TurnuvaID " +
                    "ORDER BY tt.TurnuvaID, tt.Siralama NULLS LAST",
                "takimSponsor" =>
                    "SELECT ts.TakimNo, t.TakimAdi, ts.SponsorID, s.FirmaAdi, ts.SozlesmeBaslangic, ts.SozlesmeBitis, ts.Tutar " +
                    "FROM TakimSponsor ts " +
                    "JOIN Takim t ON t.TakimNo = ts.TakimNo " +
                    "JOIN Sponsor s ON s.SponsorID = ts.SponsorID " +
                    "ORDER BY ts.TakimNo, ts.SponsorID",
                "turnuvaPlatform" =>
                    "SELECT tp.TurnuvaID, t.Ad AS TurnuvaAdi, tp.PlatformID, p.PlatformAdi, tp.IzleyiciSayisi, tp.YayinDili " +
                    "FROM TurnuvaPlatform tp " +
                    "JOIN Turnuva t ON t.TurnuvaID = tp.TurnuvaID " +
                    "JOIN Platform p ON p.PlatformID = tp.PlatformID " +
                    "ORDER BY tp.TurnuvaID, tp.PlatformID",
                "oyuncuIstatistik" =>
                    "SELECT oi.OyuncuIstID, oi.MacID, m.MacTarihi, oi.KisiID, k.Ad || ' ' || k.Soyad AS OyuncuAdi, " +
                    "oi.Skor, oi.Kill, oi.Death, oi.Assist " +
                    "FROM OyuncuIstatistik oi " +
                    "JOIN Mac m ON m.MacID = oi.MacID " +
                    "JOIN Kisi k ON k.KisiID = oi.KisiID " +
                    "ORDER BY oi.OyuncuIstID",
                _ => throw new InvalidOperationException("Gecersiz tablo secimi.")
            };
        }

        private void Listele(string aramaMetni = "")
        {
            if (cmbTablo.SelectedIndex < 0) return;

            try
            {
                string temelSorgu = AktifSelectSorgusu(cmbTablo.Text);
                DataTable dt;

                if (string.IsNullOrWhiteSpace(aramaMetni))
                {
                    dt = SorguCalistirDataTable(temelSorgu);
                }
                else
                {
                    string aramaSorgusu = $"SELECT * FROM ({temelSorgu}) AS q WHERE CAST(q AS TEXT) ILIKE @ara";
                    dt = SorguCalistirDataTable(aramaSorgusu, new NpgsqlParameter("@ara", $"%{aramaMetni.Trim()}%"));
                }

                dataGridView1.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Listeleme hatasi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnListele_Click(object sender, EventArgs e)
        {
            txtAra.Clear();
            Listele();
        }

        private void btnAra_Click(object sender, EventArgs e)
        {
            Listele(txtAra.Text);
        }

        // =================================================================
        // TABLO SECIMI VE COMBOBOX DOLDURMA
        // =================================================================
        private void cmbTablo_SelectedIndexChanged(object sender, EventArgs e)
        {
            TumPanelleriGizle();
            try
            {
                switch (cmbTablo.Text)
                {
                    case "takim": pnlTakim.Visible = true; break;
                    case "oyun": pnlOyun.Visible = true; break;
                    case "mekan": pnlMekan.Visible = true; break;
                    case "sponsor": pnlSponsor.Visible = true; break;
                    case "platform": pnlPlatform.Visible = true; break;
                    case "turnuva":
                        pnlTurnuva.Visible = true;
                        if (cmbTurnuvaCapi.SelectedIndex < 0) cmbTurnuvaCapi.SelectedIndex = 0;
                        DoldurComboBox(cmbTurnuvaOyun, "SELECT OyunID, Ad FROM Oyun ORDER BY OyunID", "Ad", "OyunID");
                        DoldurComboBox(cmbTurnuvaMekan, "SELECT MekanID, Ad FROM Mekan ORDER BY MekanID", "Ad", "MekanID");
                        break;
                    case "koc":
                        pnlKisi.Visible = true;
                        pnlKoc.Visible = true;
                        DoldurComboBox(cmbKocTakim, "SELECT TakimNo, TakimAdi FROM Takim ORDER BY TakimNo", "TakimAdi", "TakimNo", true);
                        break;
                    case "oyuncu":
                        pnlKisi.Visible = true;
                        pnlOyuncu.Visible = true;
                        DoldurComboBox(cmbOyuncuTakim, "SELECT TakimNo, TakimAdi FROM Takim ORDER BY TakimNo", "TakimAdi", "TakimNo", true);
                        DoldurComboBox(cmbOyuncuKoc,
                            "SELECT c.KisiID, k.Ad || ' ' || k.Soyad || ' (' || COALESCE(t.TakimAdi, 'Takimsiz') || ')' AS KocBilgi " +
                            "FROM Koc c JOIN Kisi k ON k.KisiID = c.KisiID LEFT JOIN Takim t ON t.TakimNo = c.TakimNo ORDER BY c.KisiID",
                            "KocBilgi", "KisiID", true);
                        break;
                    case "hakem":
                        pnlKisi.Visible = true;
                        pnlHakem.Visible = true;
                        DoldurComboBox(cmbHakemOyun, "SELECT OyunID, Ad FROM Oyun ORDER BY OyunID", "Ad", "OyunID", true);
                        break;
                    case "spiker":
                        pnlKisi.Visible = true;
                        pnlSpiker.Visible = true;
                        DoldurComboBox(cmbSpikerTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID", true);
                        break;
                    case "izleyici":
                        pnlKisi.Visible = true;
                        pnlIzleyici.Visible = true;
                        DoldurComboBox(cmbIzleyiciTakim, "SELECT TakimNo, TakimAdi FROM Takim ORDER BY TakimNo", "TakimAdi", "TakimNo", true);
                        break;
                    case "bilet":
                        pnlBilet.Visible = true;
                        if (cmbBiletCesidi.SelectedIndex < 0) cmbBiletCesidi.SelectedIndex = 0;
                        DoldurComboBox(cmbBiletIzleyici,
                            "SELECT i.KisiID, k.Ad || ' ' || k.Soyad AS AdSoyad FROM Izleyici i JOIN Kisi k ON k.KisiID = i.KisiID ORDER BY i.KisiID",
                            "AdSoyad", "KisiID");
                        DoldurComboBox(cmbBiletTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID");
                        break;
                    case "asama":
                        pnlAsama.Visible = true;
                        DoldurComboBox(cmbAsamaTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID");
                        break;
                    case "mac":
                        pnlMac.Visible = true;
                        DoldurComboBox(cmbMacTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID");
                        MacAsamalariniDoldur();
                        break;
                    case "macTakim":
                        pnlMacTakim.Visible = true;
                        DoldurComboBox(cmbMacTakimMac,
                            "SELECT m.MacID, m.MacID || ' - ' || t.Ad || ' (' || m.MacTarihi::text || ')' AS MacBilgi " +
                            "FROM Mac m JOIN Turnuva t ON t.TurnuvaID = m.TurnuvaID ORDER BY m.MacID",
                            "MacBilgi", "MacID");
                        DoldurComboBox(cmbMacTakimTakim, "SELECT TakimNo, TakimAdi FROM Takim ORDER BY TakimNo", "TakimAdi", "TakimNo");
                        break;
                    case "takimTurnuva":
                        pnlTakimTurnuva.Visible = true;
                        DoldurComboBox(cmbTTTakim, "SELECT TakimNo, TakimAdi FROM Takim ORDER BY TakimNo", "TakimAdi", "TakimNo");
                        DoldurComboBox(cmbTTTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID");
                        break;
                    case "takimSponsor":
                        pnlTakimSponsor.Visible = true;
                        DoldurComboBox(cmbTSTakim, "SELECT TakimNo, TakimAdi FROM Takim ORDER BY TakimNo", "TakimAdi", "TakimNo");
                        DoldurComboBox(cmbTSSponsor, "SELECT SponsorID, FirmaAdi FROM Sponsor ORDER BY SponsorID", "FirmaAdi", "SponsorID");
                        break;
                    case "turnuvaPlatform":
                        pnlTurnuvaPlatform.Visible = true;
                        DoldurComboBox(cmbTPTurnuva, "SELECT TurnuvaID, Ad FROM Turnuva ORDER BY TurnuvaID", "Ad", "TurnuvaID");
                        DoldurComboBox(cmbTPPlatform, "SELECT PlatformID, PlatformAdi FROM Platform ORDER BY PlatformID", "PlatformAdi", "PlatformID");
                        break;
                    case "oyuncuIstatistik":
                        pnlOyuncuIstatistik.Visible = true;
                        DoldurComboBox(cmbIstatistikMac,
                            "SELECT m.MacID, m.MacID || ' - ' || t.Ad || ' (' || m.MacTarihi::text || ')' AS MacBilgi " +
                            "FROM Mac m JOIN Turnuva t ON t.TurnuvaID = m.TurnuvaID ORDER BY m.MacID",
                            "MacBilgi", "MacID");
                        DoldurComboBox(cmbIstatistikOyuncu,
                            "SELECT o.KisiID, k.Ad || ' ' || k.Soyad AS AdSoyad FROM Oyuncu o JOIN Kisi k ON k.KisiID = o.KisiID ORDER BY o.KisiID",
                            "AdSoyad", "KisiID");
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("ComboBox doldurma hatasi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            Listele();
        }

        private void cmbMacTurnuva_SelectedIndexChanged(object sender, EventArgs e)
        {
            MacAsamalariniDoldur();
        }

        private void MacAsamalariniDoldur()
        {
            if (cmbMacTurnuva.SelectedValue == null || cmbMacTurnuva.SelectedValue == DBNull.Value || cmbMacTurnuva.SelectedValue is DataRowView)
                return;
            DoldurComboBox(cmbMacAsama,
                "SELECT AsamaNo, AsamaNo || ' - ' || Ad AS AsamaBilgi FROM Asama WHERE TurnuvaID = @t ORDER BY AsamaNo",
                "AsamaBilgi", "AsamaNo", false,
                new NpgsqlParameter("@t", Convert.ToInt32(cmbMacTurnuva.SelectedValue)));
        }

        // =================================================================
        // EKLEME
        // =================================================================
        private void btnEkle_Click(object sender, EventArgs e)
        {
            try
            {
                switch (cmbTablo.Text)
                {
                    case "kisi":
                        MessageBox.Show("Kisi ust tablosuna dogrudan ekleme yerine alt tip secin (oyuncu, koc, hakem, spiker, izleyici).");
                        return;

                    case "takim":
                        KomutCalistir("INSERT INTO Takim (TakimAdi, KurulusTarihi) VALUES (@ad, @tarih)",
                            new NpgsqlParameter("@ad", txtTakimAdi.Text.Trim()),
                            new NpgsqlParameter("@tarih", dtpTakimKurulusu.Value.Date));
                        break;

                    case "oyun":
                        KomutCalistir("INSERT INTO Oyun (Ad, CikisTarihi, Tur, GelistiriciSirket) VALUES (@ad, @cikis, @tur, @sirket)",
                            new NpgsqlParameter("@ad", txtOyunAdi.Text.Trim()),
                            new NpgsqlParameter("@cikis", dtpOyunCikisTarihi.Value.Date),
                            new NpgsqlParameter("@tur", txtOyunTuru.Text.Trim()),
                            new NpgsqlParameter("@sirket", TextOrNull(txtOyunGelistiriciSirket)));
                        break;

                    case "mekan":
                        KomutCalistir("INSERT INTO Mekan (Ad, Sehir, EkranSayisi, KoltukSayisi) VALUES (@ad, @sehir, @ekran, @koltuk)",
                            new NpgsqlParameter("@ad", txtMekanAdi.Text.Trim()),
                            new NpgsqlParameter("@sehir", txtMekanSehir.Text.Trim()),
                            new NpgsqlParameter("@ekran", int.Parse(txtEkranSayisi.Text.Trim())),
                            new NpgsqlParameter("@koltuk", int.Parse(txtKoltukSayisi.Text.Trim())));
                        break;

                    case "sponsor":
                        KomutCalistir("INSERT INTO Sponsor (FirmaAdi, Sektor, Butce) VALUES (@firma, @sektor, @butce)",
                            new NpgsqlParameter("@firma", txtFirmaAdi.Text.Trim()),
                            new NpgsqlParameter("@sektor", TextOrNull(txtSektor)),
                            new NpgsqlParameter("@butce", ParseNullableDecimal(txtButce)));
                        break;

                    case "platform":
                        KomutCalistir("INSERT INTO Platform (PlatformAdi, Url) VALUES (@ad, @url)",
                            new NpgsqlParameter("@ad", txtPlatformAdi.Text.Trim()),
                            new NpgsqlParameter("@url", TextOrNull(txtPlatformUrl)));
                        break;

                    case "turnuva":
                        KomutCalistir(
                            "INSERT INTO Turnuva (Ad, TurnuvaCapi, BaslangicTarihi, BitisTarihi, OdulHavuzu, OyunID, MekanID) " +
                            "VALUES (@ad, @cap, @bas, @bit, @odul, @oyun, @mekan)",
                            new NpgsqlParameter("@ad", txtTurnuvaAdi.Text.Trim()),
                            new NpgsqlParameter("@cap", cmbTurnuvaCapi.Text),
                            new NpgsqlParameter("@bas", dtpTurnuvaBaslangic.Value.Date),
                            new NpgsqlParameter("@bit", dtpTurnuvaBitis.Value.Date),
                            new NpgsqlParameter("@odul", ParseNullableDecimal(txtOdulHavuzu)),
                            new NpgsqlParameter("@oyun", cmbTurnuvaOyun.SelectedValue),
                            new NpgsqlParameter("@mekan", cmbTurnuvaMekan.SelectedValue));
                        RaporSecimleriniDoldur();
                        break;

                    case "koc":
                    case "oyuncu":
                    case "hakem":
                    case "spiker":
                    case "izleyici":
                        AltTipEkle(cmbTablo.Text);
                        if (cmbTablo.Text == "oyuncu") RaporSecimleriniDoldur();
                        Listele();
                        return;

                    case "bilet":
                        BiletSatProseduruIleEkle();
                        Listele();
                        return;

                    case "asama":
                        KomutCalistir("INSERT INTO Asama (TurnuvaID, AsamaNo, Ad) VALUES (@t, @no, @ad)",
                            new NpgsqlParameter("@t", cmbAsamaTurnuva.SelectedValue),
                            new NpgsqlParameter("@no", int.Parse(txtAsamaNo.Text.Trim())),
                            new NpgsqlParameter("@ad", txtAsamaAdi.Text.Trim()));
                        break;

                    case "mac":
                        KomutCalistir("INSERT INTO Mac (TurnuvaID, AsamaNo, MacTarihi, MacSuresi) VALUES (@t, @a, @tarih, @sure)",
                            new NpgsqlParameter("@t", cmbMacTurnuva.SelectedValue),
                            new NpgsqlParameter("@a", cmbMacAsama.SelectedValue),
                            new NpgsqlParameter("@tarih", dtpMacTarihi.Value.Date),
                            new NpgsqlParameter("@sure", ParseNullableInt(txtMacSuresi)));
                        break;

                    case "macTakim":
                        KomutCalistir("INSERT INTO MacTakim (MacID, TakimNo, Skor) VALUES (@m, @t, @skor)",
                            new NpgsqlParameter("@m", cmbMacTakimMac.SelectedValue),
                            new NpgsqlParameter("@t", cmbMacTakimTakim.SelectedValue),
                            new NpgsqlParameter("@skor", ParseNullableInt(txtMacSkor)));
                        break;

                    case "takimTurnuva":
                        KomutCalistir("INSERT INTO TakimTurnuva (TakimNo, TurnuvaID, KatilimTarihi, Siralama) VALUES (@t, @tu, @katilim, @sira)",
                            new NpgsqlParameter("@t", cmbTTTakim.SelectedValue),
                            new NpgsqlParameter("@tu", cmbTTTurnuva.SelectedValue),
                            new NpgsqlParameter("@katilim", dtpTTKatilim.Checked ? dtpTTKatilim.Value.Date : DBNull.Value),
                            new NpgsqlParameter("@sira", ParseNullableInt(txtTTSiralama)));
                        break;

                    case "takimSponsor":
                        KomutCalistir(
                            "INSERT INTO TakimSponsor (TakimNo, SponsorID, SozlesmeBaslangic, SozlesmeBitis, Tutar) " +
                            "VALUES (@t, @s, @bas, @bit, @tutar)",
                            new NpgsqlParameter("@t", cmbTSTakim.SelectedValue),
                            new NpgsqlParameter("@s", cmbTSSponsor.SelectedValue),
                            new NpgsqlParameter("@bas", dtpTSBaslangic.Value.Date),
                            new NpgsqlParameter("@bit", dtpTSBitis.Checked ? dtpTSBitis.Value.Date : DBNull.Value),
                            new NpgsqlParameter("@tutar", ParseNullableDecimal(txtTSTutar)));
                        break;

                    case "turnuvaPlatform":
                        KomutCalistir(
                            "INSERT INTO TurnuvaPlatform (TurnuvaID, PlatformID, IzleyiciSayisi, YayinDili) " +
                            "VALUES (@t, @p, @izl, @dil)",
                            new NpgsqlParameter("@t", cmbTPTurnuva.SelectedValue),
                            new NpgsqlParameter("@p", cmbTPPlatform.SelectedValue),
                            new NpgsqlParameter("@izl", ParseNullableInt(txtTPIzleyiciSayisi)),
                            new NpgsqlParameter("@dil", TextOrNull(txtTPYayinDili)));
                        break;

                    case "oyuncuIstatistik":
                        KomutCalistir(
                            "INSERT INTO OyuncuIstatistik (MacID, KisiID, Skor, Kill, Death, Assist) " +
                            "VALUES (@m, @k, @skor, @kill, @death, @assist)",
                            new NpgsqlParameter("@m", cmbIstatistikMac.SelectedValue),
                            new NpgsqlParameter("@k", cmbIstatistikOyuncu.SelectedValue),
                            new NpgsqlParameter("@skor", int.Parse(txtSkor.Text.Trim())),
                            new NpgsqlParameter("@kill", int.Parse(txtKill.Text.Trim())),
                            new NpgsqlParameter("@death", int.Parse(txtDeath.Text.Trim())),
                            new NpgsqlParameter("@assist", int.Parse(txtAssist.Text.Trim())));
                        break;
                }

                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ekleme hatasi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void BiletSatProseduruIleEkle()
        {
            using var conn = new NpgsqlConnection(baglantiCumlesi);
            conn.Open();
            using var cmd = new NpgsqlCommand("CALL sp_bilet_sat(@p_izleyici, @p_turnuva, @p_cesit, @p_koltuk, @p_fiyat, @p_bilet_id)", conn);
            cmd.Parameters.AddWithValue("@p_izleyici", Convert.ToInt32(cmbBiletIzleyici.SelectedValue));
            cmd.Parameters.AddWithValue("@p_turnuva", Convert.ToInt32(cmbBiletTurnuva.SelectedValue));
            cmd.Parameters.AddWithValue("@p_cesit", cmbBiletCesidi.Text);
            cmd.Parameters.AddWithValue("@p_koltuk", int.Parse(txtKoltukNo.Text.Trim()));
            cmd.Parameters.AddWithValue("@p_fiyat", decimal.Parse(txtFiyat.Text.Trim()));

            var pOut = new NpgsqlParameter("@p_bilet_id", NpgsqlDbType.Integer)
            {
                Direction = ParameterDirection.InputOutput,
                Value = DBNull.Value
            };
            cmd.Parameters.Add(pOut);
            cmd.ExecuteNonQuery();

            MessageBox.Show($"sp_bilet_sat ile bilet satisi basarili! Olusan BiletID: {pOut.Value}", "Basarili",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void AltTipEkle(string altTip)
        {
            string kisiTuru = altTip switch
            {
                "koc" => "Koc",
                "oyuncu" => "Oyuncu",
                "hakem" => "Hakem",
                "spiker" => "Spiker",
                "izleyici" => "Izleyici",
                _ => throw new InvalidOperationException("Bilinmeyen alt tip")
            };

            using var conn = new NpgsqlConnection(baglantiCumlesi);
            conn.Open();
            using var tr = conn.BeginTransaction();
            try
            {
                using var k1 = new NpgsqlCommand(
                    "INSERT INTO Kisi (Ad, Soyad, DogumTarihi, Memleket, KisiTuru) " +
                    "VALUES (@ad, @soyad, @dt, @mem, @tur) RETURNING KisiID", conn, tr);
                k1.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                k1.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                k1.Parameters.AddWithValue("@dt", dtpDogumTarihi.Value.Date);
                k1.Parameters.AddWithValue("@mem", txtMemleket.Text.Trim());
                k1.Parameters.AddWithValue("@tur", kisiTuru);
                int yeniId = Convert.ToInt32(k1.ExecuteScalar());

                using var k2 = new NpgsqlCommand { Connection = conn, Transaction = tr };
                switch (altTip)
                {
                    case "koc":
                        k2.CommandText = "INSERT INTO Koc (KisiID, TakimNo, LisansNo) VALUES (@id, @t, @lisans)";
                        k2.Parameters.AddWithValue("@id", yeniId);
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbKocTakim.SelectedValue));
                        k2.Parameters.AddWithValue("@lisans", TextOrNull(txtLisansNo));
                        break;

                    case "oyuncu":
                        k2.CommandText = "INSERT INTO Oyuncu (KisiID, TakimNo, KocID, Rol, KontratBitis) VALUES (@id, @t, @koc, @rol, @kontrat)";
                        k2.Parameters.AddWithValue("@id", yeniId);
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbOyuncuTakim.SelectedValue));
                        k2.Parameters.AddWithValue("@koc", ParamOrNull(cmbOyuncuKoc.SelectedValue));
                        k2.Parameters.AddWithValue("@rol", TextOrNull(txtOyuncuRol));
                        k2.Parameters.AddWithValue("@kontrat", dtpOyuncuKontratBitis.Checked ? dtpOyuncuKontratBitis.Value.Date : DBNull.Value);
                        break;

                    case "hakem":
                        k2.CommandText = "INSERT INTO Hakem (KisiID, OyunID, YetkiSeviyesi) VALUES (@id, @oyun, @yetki)";
                        k2.Parameters.AddWithValue("@id", yeniId);
                        k2.Parameters.AddWithValue("@oyun", ParamOrNull(cmbHakemOyun.SelectedValue));
                        k2.Parameters.AddWithValue("@yetki", (short)nudYetkiSeviyesi.Value);
                        break;

                    case "spiker":
                        k2.CommandText = "INSERT INTO Spiker (KisiID, TurnuvaID, YayinDili, SpikerTipi) VALUES (@id, @t, @dil, @tip)";
                        k2.Parameters.AddWithValue("@id", yeniId);
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbSpikerTurnuva.SelectedValue));
                        k2.Parameters.AddWithValue("@dil", TextOrNull(txtSpikerYayinDili));
                        k2.Parameters.AddWithValue("@tip", TextOrNull(txtSpikerTipi));
                        break;

                    case "izleyici":
                        k2.CommandText = "INSERT INTO Izleyici (KisiID, TuttuguTakimNo) VALUES (@id, @t)";
                        k2.Parameters.AddWithValue("@id", yeniId);
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbIzleyiciTakim.SelectedValue));
                        break;
                }
                k2.ExecuteNonQuery();
                tr.Commit();
            }
            catch
            {
                tr.Rollback();
                throw;
            }
        }

        // =================================================================
        // GUNCELLEME (UPDATE)
        // =================================================================
        private void btnGuncelle_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            DataGridViewRow satir = dataGridView1.CurrentRow;

            try
            {
                switch (cmbTablo.Text)
                {
                    case "kisi":
                        MessageBox.Show("Kisiyi guncellemek icin ilgili alt tipi (oyuncu, koc, hakem, spiker, izleyici) secin.");
                        return;

                    case "takim":
                        KomutCalistir("UPDATE Takim SET TakimAdi=@ad, KurulusTarihi=@tarih WHERE TakimNo=@id",
                            new NpgsqlParameter("@ad", txtTakimAdi.Text.Trim()),
                            new NpgsqlParameter("@tarih", dtpTakimKurulusu.Value.Date),
                            new NpgsqlParameter("@id", satir.Cells["TakimNo"].Value));
                        break;

                    case "oyun":
                        KomutCalistir("UPDATE Oyun SET Ad=@ad, CikisTarihi=@cikis, Tur=@tur, GelistiriciSirket=@sirket WHERE OyunID=@id",
                            new NpgsqlParameter("@ad", txtOyunAdi.Text.Trim()),
                            new NpgsqlParameter("@cikis", dtpOyunCikisTarihi.Value.Date),
                            new NpgsqlParameter("@tur", txtOyunTuru.Text.Trim()),
                            new NpgsqlParameter("@sirket", TextOrNull(txtOyunGelistiriciSirket)),
                            new NpgsqlParameter("@id", satir.Cells["OyunID"].Value));
                        break;

                    case "mekan":
                        KomutCalistir("UPDATE Mekan SET Ad=@ad, Sehir=@sehir, EkranSayisi=@ekran, KoltukSayisi=@koltuk WHERE MekanID=@id",
                            new NpgsqlParameter("@ad", txtMekanAdi.Text.Trim()),
                            new NpgsqlParameter("@sehir", txtMekanSehir.Text.Trim()),
                            new NpgsqlParameter("@ekran", int.Parse(txtEkranSayisi.Text.Trim())),
                            new NpgsqlParameter("@koltuk", int.Parse(txtKoltukSayisi.Text.Trim())),
                            new NpgsqlParameter("@id", satir.Cells["MekanID"].Value));
                        break;

                    case "sponsor":
                        KomutCalistir("UPDATE Sponsor SET FirmaAdi=@firma, Sektor=@sektor, Butce=@butce WHERE SponsorID=@id",
                            new NpgsqlParameter("@firma", txtFirmaAdi.Text.Trim()),
                            new NpgsqlParameter("@sektor", TextOrNull(txtSektor)),
                            new NpgsqlParameter("@butce", ParseNullableDecimal(txtButce)),
                            new NpgsqlParameter("@id", satir.Cells["SponsorID"].Value));
                        break;

                    case "platform":
                        KomutCalistir("UPDATE Platform SET PlatformAdi=@ad, Url=@url WHERE PlatformID=@id",
                            new NpgsqlParameter("@ad", txtPlatformAdi.Text.Trim()),
                            new NpgsqlParameter("@url", TextOrNull(txtPlatformUrl)),
                            new NpgsqlParameter("@id", satir.Cells["PlatformID"].Value));
                        break;

                    case "turnuva":
                        KomutCalistir(
                            "UPDATE Turnuva SET Ad=@ad, TurnuvaCapi=@cap, BaslangicTarihi=@bas, BitisTarihi=@bit, " +
                            "OdulHavuzu=@odul, OyunID=@oyun, MekanID=@mekan WHERE TurnuvaID=@id",
                            new NpgsqlParameter("@ad", txtTurnuvaAdi.Text.Trim()),
                            new NpgsqlParameter("@cap", cmbTurnuvaCapi.Text),
                            new NpgsqlParameter("@bas", dtpTurnuvaBaslangic.Value.Date),
                            new NpgsqlParameter("@bit", dtpTurnuvaBitis.Value.Date),
                            new NpgsqlParameter("@odul", ParseNullableDecimal(txtOdulHavuzu)),
                            new NpgsqlParameter("@oyun", cmbTurnuvaOyun.SelectedValue),
                            new NpgsqlParameter("@mekan", cmbTurnuvaMekan.SelectedValue),
                            new NpgsqlParameter("@id", satir.Cells["TurnuvaID"].Value));
                        RaporSecimleriniDoldur();
                        break;

                    case "koc":
                    case "oyuncu":
                    case "hakem":
                    case "spiker":
                    case "izleyici":
                        AltTipGuncelle(cmbTablo.Text, satir.Cells["KisiID"].Value!);
                        if (cmbTablo.Text == "oyuncu") RaporSecimleriniDoldur();
                        Listele();
                        return;

                    case "bilet":
                        KomutCalistir(
                            "UPDATE Bilet SET IzleyiciID=@izl, TurnuvaID=@tur, BiletCesidi=@cesit, KoltukNo=@koltuk, Fiyat=@fiyat WHERE BiletID=@id",
                            new NpgsqlParameter("@izl", cmbBiletIzleyici.SelectedValue),
                            new NpgsqlParameter("@tur", cmbBiletTurnuva.SelectedValue),
                            new NpgsqlParameter("@cesit", cmbBiletCesidi.Text),
                            new NpgsqlParameter("@koltuk", int.Parse(txtKoltukNo.Text.Trim())),
                            new NpgsqlParameter("@fiyat", decimal.Parse(txtFiyat.Text.Trim())),
                            new NpgsqlParameter("@id", satir.Cells["BiletID"].Value));
                        break;

                    case "asama":
                        KomutCalistir("UPDATE Asama SET Ad=@ad WHERE TurnuvaID=@t AND AsamaNo=@no",
                            new NpgsqlParameter("@ad", txtAsamaAdi.Text.Trim()),
                            new NpgsqlParameter("@t", satir.Cells["TurnuvaID"].Value),
                            new NpgsqlParameter("@no", satir.Cells["AsamaNo"].Value));
                        break;

                    case "mac":
                        KomutCalistir("UPDATE Mac SET TurnuvaID=@t, AsamaNo=@a, MacTarihi=@tarih, MacSuresi=@sure WHERE MacID=@id",
                            new NpgsqlParameter("@t", cmbMacTurnuva.SelectedValue),
                            new NpgsqlParameter("@a", cmbMacAsama.SelectedValue),
                            new NpgsqlParameter("@tarih", dtpMacTarihi.Value.Date),
                            new NpgsqlParameter("@sure", ParseNullableInt(txtMacSuresi)),
                            new NpgsqlParameter("@id", satir.Cells["MacID"].Value));
                        break;

                    case "macTakim":
                        KomutCalistir("UPDATE MacTakim SET Skor=@skor WHERE MacID=@m AND TakimNo=@t",
                            new NpgsqlParameter("@skor", ParseNullableInt(txtMacSkor)),
                            new NpgsqlParameter("@m", satir.Cells["MacID"].Value),
                            new NpgsqlParameter("@t", satir.Cells["TakimNo"].Value));
                        break;

                    case "takimTurnuva":
                        KomutCalistir("UPDATE TakimTurnuva SET KatilimTarihi=@katilim, Siralama=@sira WHERE TakimNo=@t AND TurnuvaID=@tu",
                            new NpgsqlParameter("@katilim", dtpTTKatilim.Checked ? dtpTTKatilim.Value.Date : DBNull.Value),
                            new NpgsqlParameter("@sira", ParseNullableInt(txtTTSiralama)),
                            new NpgsqlParameter("@t", satir.Cells["TakimNo"].Value),
                            new NpgsqlParameter("@tu", satir.Cells["TurnuvaID"].Value));
                        break;

                    case "takimSponsor":
                        KomutCalistir(
                            "UPDATE TakimSponsor SET SozlesmeBaslangic=@bas, SozlesmeBitis=@bit, Tutar=@tutar WHERE TakimNo=@t AND SponsorID=@s",
                            new NpgsqlParameter("@bas", dtpTSBaslangic.Value.Date),
                            new NpgsqlParameter("@bit", dtpTSBitis.Checked ? dtpTSBitis.Value.Date : DBNull.Value),
                            new NpgsqlParameter("@tutar", ParseNullableDecimal(txtTSTutar)),
                            new NpgsqlParameter("@t", satir.Cells["TakimNo"].Value),
                            new NpgsqlParameter("@s", satir.Cells["SponsorID"].Value));
                        break;

                    case "turnuvaPlatform":
                        KomutCalistir("UPDATE TurnuvaPlatform SET IzleyiciSayisi=@izl, YayinDili=@dil WHERE TurnuvaID=@t AND PlatformID=@p",
                            new NpgsqlParameter("@izl", ParseNullableInt(txtTPIzleyiciSayisi)),
                            new NpgsqlParameter("@dil", TextOrNull(txtTPYayinDili)),
                            new NpgsqlParameter("@t", satir.Cells["TurnuvaID"].Value),
                            new NpgsqlParameter("@p", satir.Cells["PlatformID"].Value));
                        break;

                    case "oyuncuIstatistik":
                        KomutCalistir(
                            "UPDATE OyuncuIstatistik SET MacID=@m, KisiID=@k, Skor=@skor, Kill=@kill, Death=@death, Assist=@assist WHERE OyuncuIstID=@id",
                            new NpgsqlParameter("@m", cmbIstatistikMac.SelectedValue),
                            new NpgsqlParameter("@k", cmbIstatistikOyuncu.SelectedValue),
                            new NpgsqlParameter("@skor", int.Parse(txtSkor.Text.Trim())),
                            new NpgsqlParameter("@kill", int.Parse(txtKill.Text.Trim())),
                            new NpgsqlParameter("@death", int.Parse(txtDeath.Text.Trim())),
                            new NpgsqlParameter("@assist", int.Parse(txtAssist.Text.Trim())),
                            new NpgsqlParameter("@id", satir.Cells["OyuncuIstID"].Value));
                        break;
                }

                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Guncelleme hatasi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void AltTipGuncelle(string altTip, object kisiId)
        {
            using var conn = new NpgsqlConnection(baglantiCumlesi);
            conn.Open();
            using var tr = conn.BeginTransaction();
            try
            {
                using var k1 = new NpgsqlCommand(
                    "UPDATE Kisi SET Ad=@ad, Soyad=@soyad, DogumTarihi=@dt, Memleket=@mem WHERE KisiID=@id", conn, tr);
                k1.Parameters.AddWithValue("@ad", txtAd.Text.Trim());
                k1.Parameters.AddWithValue("@soyad", txtSoyad.Text.Trim());
                k1.Parameters.AddWithValue("@dt", dtpDogumTarihi.Value.Date);
                k1.Parameters.AddWithValue("@mem", txtMemleket.Text.Trim());
                k1.Parameters.AddWithValue("@id", kisiId);
                k1.ExecuteNonQuery();

                using var k2 = new NpgsqlCommand { Connection = conn, Transaction = tr };
                k2.Parameters.AddWithValue("@id", kisiId);
                switch (altTip)
                {
                    case "koc":
                        k2.CommandText = "UPDATE Koc SET TakimNo=@t, LisansNo=@lisans WHERE KisiID=@id";
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbKocTakim.SelectedValue));
                        k2.Parameters.AddWithValue("@lisans", TextOrNull(txtLisansNo));
                        break;

                    case "oyuncu":
                        k2.CommandText = "UPDATE Oyuncu SET TakimNo=@t, KocID=@koc, Rol=@rol, KontratBitis=@kontrat WHERE KisiID=@id";
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbOyuncuTakim.SelectedValue));
                        k2.Parameters.AddWithValue("@koc", ParamOrNull(cmbOyuncuKoc.SelectedValue));
                        k2.Parameters.AddWithValue("@rol", TextOrNull(txtOyuncuRol));
                        k2.Parameters.AddWithValue("@kontrat", dtpOyuncuKontratBitis.Checked ? dtpOyuncuKontratBitis.Value.Date : DBNull.Value);
                        break;

                    case "hakem":
                        k2.CommandText = "UPDATE Hakem SET OyunID=@oyun, YetkiSeviyesi=@yetki WHERE KisiID=@id";
                        k2.Parameters.AddWithValue("@oyun", ParamOrNull(cmbHakemOyun.SelectedValue));
                        k2.Parameters.AddWithValue("@yetki", (short)nudYetkiSeviyesi.Value);
                        break;

                    case "spiker":
                        k2.CommandText = "UPDATE Spiker SET TurnuvaID=@t, YayinDili=@dil, SpikerTipi=@tip WHERE KisiID=@id";
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbSpikerTurnuva.SelectedValue));
                        k2.Parameters.AddWithValue("@dil", TextOrNull(txtSpikerYayinDili));
                        k2.Parameters.AddWithValue("@tip", TextOrNull(txtSpikerTipi));
                        break;

                    case "izleyici":
                        k2.CommandText = "UPDATE Izleyici SET TuttuguTakimNo=@t WHERE KisiID=@id";
                        k2.Parameters.AddWithValue("@t", ParamOrNull(cmbIzleyiciTakim.SelectedValue));
                        break;
                }
                k2.ExecuteNonQuery();
                tr.Commit();
            }
            catch
            {
                tr.Rollback();
                throw;
            }
        }

        // =================================================================
        // SILME
        // =================================================================
        private void btnSil_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null) return;
            if (MessageBox.Show("Secili kayit silinsin mi?", "Silme Onayi", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                return;

            DataGridViewRow satir = dataGridView1.CurrentRow;
            try
            {
                switch (cmbTablo.Text)
                {
                    case "kisi":
                    case "koc":
                    case "oyuncu":
                    case "hakem":
                    case "spiker":
                    case "izleyici":
                        KomutCalistir("DELETE FROM Kisi WHERE KisiID=@id",
                            new NpgsqlParameter("@id", satir.Cells["KisiID"].Value));
                        if (cmbTablo.Text == "oyuncu") RaporSecimleriniDoldur();
                        break;

                    case "takim":
                        KomutCalistir("DELETE FROM Takim WHERE TakimNo=@id", new NpgsqlParameter("@id", satir.Cells["TakimNo"].Value));
                        break;
                    case "oyun":
                        KomutCalistir("DELETE FROM Oyun WHERE OyunID=@id", new NpgsqlParameter("@id", satir.Cells["OyunID"].Value));
                        break;
                    case "mekan":
                        KomutCalistir("DELETE FROM Mekan WHERE MekanID=@id", new NpgsqlParameter("@id", satir.Cells["MekanID"].Value));
                        break;
                    case "sponsor":
                        KomutCalistir("DELETE FROM Sponsor WHERE SponsorID=@id", new NpgsqlParameter("@id", satir.Cells["SponsorID"].Value));
                        break;
                    case "platform":
                        KomutCalistir("DELETE FROM Platform WHERE PlatformID=@id", new NpgsqlParameter("@id", satir.Cells["PlatformID"].Value));
                        break;
                    case "turnuva":
                        KomutCalistir("DELETE FROM Turnuva WHERE TurnuvaID=@id", new NpgsqlParameter("@id", satir.Cells["TurnuvaID"].Value));
                        RaporSecimleriniDoldur();
                        break;
                    case "bilet":
                        KomutCalistir("DELETE FROM Bilet WHERE BiletID=@id", new NpgsqlParameter("@id", satir.Cells["BiletID"].Value));
                        break;
                    case "mac":
                        KomutCalistir("DELETE FROM Mac WHERE MacID=@id", new NpgsqlParameter("@id", satir.Cells["MacID"].Value));
                        break;
                    case "oyuncuIstatistik":
                        KomutCalistir("DELETE FROM OyuncuIstatistik WHERE OyuncuIstID=@id", new NpgsqlParameter("@id", satir.Cells["OyuncuIstID"].Value));
                        break;

                    case "asama":
                        KomutCalistir("DELETE FROM Asama WHERE TurnuvaID=@t AND AsamaNo=@no",
                            new NpgsqlParameter("@t", satir.Cells["TurnuvaID"].Value),
                            new NpgsqlParameter("@no", satir.Cells["AsamaNo"].Value));
                        break;
                    case "macTakim":
                        KomutCalistir("DELETE FROM MacTakim WHERE MacID=@m AND TakimNo=@t",
                            new NpgsqlParameter("@m", satir.Cells["MacID"].Value),
                            new NpgsqlParameter("@t", satir.Cells["TakimNo"].Value));
                        break;
                    case "takimTurnuva":
                        KomutCalistir("DELETE FROM TakimTurnuva WHERE TakimNo=@t AND TurnuvaID=@tu",
                            new NpgsqlParameter("@t", satir.Cells["TakimNo"].Value),
                            new NpgsqlParameter("@tu", satir.Cells["TurnuvaID"].Value));
                        break;
                    case "takimSponsor":
                        KomutCalistir("DELETE FROM TakimSponsor WHERE TakimNo=@t AND SponsorID=@s",
                            new NpgsqlParameter("@t", satir.Cells["TakimNo"].Value),
                            new NpgsqlParameter("@s", satir.Cells["SponsorID"].Value));
                        break;
                    case "turnuvaPlatform":
                        KomutCalistir("DELETE FROM TurnuvaPlatform WHERE TurnuvaID=@t AND PlatformID=@p",
                            new NpgsqlParameter("@t", satir.Cells["TurnuvaID"].Value),
                            new NpgsqlParameter("@p", satir.Cells["PlatformID"].Value));
                        break;
                }

                Listele();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Silme hatasi: " + ex.Message, "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // =================================================================
        // SATIR SECIMI
        // =================================================================
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            DataGridViewRow satir = dataGridView1.Rows[e.RowIndex];
            if (!satir.DataGridView!.Columns.Contains(BeklenenIlkKolon(cmbTablo.Text))) return;

            try
            {
                switch (cmbTablo.Text)
                {
                    case "takim":
                        txtTakimAdi.Text = satir.Cells["TakimAdi"].Value?.ToString() ?? "";
                        dtpTakimKurulusu.Value = Convert.ToDateTime(satir.Cells["KurulusTarihi"].Value);
                        break;

                    case "oyun":
                        txtOyunAdi.Text = satir.Cells["Ad"].Value?.ToString() ?? "";
                        dtpOyunCikisTarihi.Value = Convert.ToDateTime(satir.Cells["CikisTarihi"].Value);
                        txtOyunTuru.Text = satir.Cells["Tur"].Value?.ToString() ?? "";
                        txtOyunGelistiriciSirket.Text = satir.Cells["GelistiriciSirket"].Value?.ToString() ?? "";
                        break;

                    case "mekan":
                        txtMekanAdi.Text = satir.Cells["Ad"].Value?.ToString() ?? "";
                        txtMekanSehir.Text = satir.Cells["Sehir"].Value?.ToString() ?? "";
                        txtEkranSayisi.Text = satir.Cells["EkranSayisi"].Value?.ToString() ?? "";
                        txtKoltukSayisi.Text = satir.Cells["KoltukSayisi"].Value?.ToString() ?? "";
                        break;

                    case "sponsor":
                        txtFirmaAdi.Text = satir.Cells["FirmaAdi"].Value?.ToString() ?? "";
                        txtSektor.Text = satir.Cells["Sektor"].Value?.ToString() ?? "";
                        txtButce.Text = satir.Cells["Butce"].Value?.ToString() ?? "";
                        break;

                    case "platform":
                        txtPlatformAdi.Text = satir.Cells["PlatformAdi"].Value?.ToString() ?? "";
                        txtPlatformUrl.Text = satir.Cells["Url"].Value?.ToString() ?? "";
                        break;

                    case "turnuva":
                        txtTurnuvaAdi.Text = satir.Cells["Ad"].Value?.ToString() ?? "";
                        cmbTurnuvaCapi.Text = satir.Cells["TurnuvaCapi"].Value?.ToString() ?? "";
                        dtpTurnuvaBaslangic.Value = Convert.ToDateTime(satir.Cells["BaslangicTarihi"].Value);
                        dtpTurnuvaBitis.Value = Convert.ToDateTime(satir.Cells["BitisTarihi"].Value);
                        txtOdulHavuzu.Text = satir.Cells["OdulHavuzu"].Value?.ToString() ?? "";
                        ComboSec(cmbTurnuvaOyun, satir.Cells["OyunID"].Value);
                        ComboSec(cmbTurnuvaMekan, satir.Cells["MekanID"].Value);
                        break;

                    case "koc":
                    case "oyuncu":
                    case "hakem":
                    case "spiker":
                    case "izleyici":
                        txtAd.Text = satir.Cells["Ad"].Value?.ToString() ?? "";
                        txtSoyad.Text = satir.Cells["Soyad"].Value?.ToString() ?? "";
                        dtpDogumTarihi.Value = Convert.ToDateTime(satir.Cells["DogumTarihi"].Value);
                        txtMemleket.Text = satir.Cells["Memleket"].Value?.ToString() ?? "";
                        if (cmbTablo.Text == "koc")
                        {
                            ComboSec(cmbKocTakim, satir.Cells["TakimNo"].Value);
                            txtLisansNo.Text = satir.Cells["LisansNo"].Value?.ToString() ?? "";
                        }
                        else if (cmbTablo.Text == "oyuncu")
                        {
                            ComboSec(cmbOyuncuTakim, satir.Cells["TakimNo"].Value);
                            ComboSec(cmbOyuncuKoc, satir.Cells["KocID"].Value);
                            txtOyuncuRol.Text = satir.Cells["Rol"].Value?.ToString() ?? "";
                            if (satir.Cells["KontratBitis"].Value == DBNull.Value)
                                dtpOyuncuKontratBitis.Checked = false;
                            else
                            {
                                dtpOyuncuKontratBitis.Checked = true;
                                dtpOyuncuKontratBitis.Value = Convert.ToDateTime(satir.Cells["KontratBitis"].Value);
                            }
                        }
                        else if (cmbTablo.Text == "hakem")
                        {
                            ComboSec(cmbHakemOyun, satir.Cells["OyunID"].Value);
                            nudYetkiSeviyesi.Value = satir.Cells["YetkiSeviyesi"].Value == DBNull.Value
                                ? 1 : Convert.ToDecimal(satir.Cells["YetkiSeviyesi"].Value);
                        }
                        else if (cmbTablo.Text == "spiker")
                        {
                            ComboSec(cmbSpikerTurnuva, satir.Cells["TurnuvaID"].Value);
                            txtSpikerYayinDili.Text = satir.Cells["YayinDili"].Value?.ToString() ?? "";
                            txtSpikerTipi.Text = satir.Cells["SpikerTipi"].Value?.ToString() ?? "";
                        }
                        else if (cmbTablo.Text == "izleyici")
                        {
                            ComboSec(cmbIzleyiciTakim, satir.Cells["TuttuguTakimNo"].Value);
                        }
                        break;

                    case "bilet":
                        ComboSec(cmbBiletIzleyici, satir.Cells["IzleyiciID"].Value);
                        ComboSec(cmbBiletTurnuva, satir.Cells["TurnuvaID"].Value);
                        cmbBiletCesidi.Text = satir.Cells["BiletCesidi"].Value?.ToString() ?? "";
                        txtKoltukNo.Text = satir.Cells["KoltukNo"].Value?.ToString() ?? "";
                        txtFiyat.Text = satir.Cells["Fiyat"].Value?.ToString() ?? "";
                        break;

                    case "asama":
                        ComboSec(cmbAsamaTurnuva, satir.Cells["TurnuvaID"].Value);
                        txtAsamaNo.Text = satir.Cells["AsamaNo"].Value?.ToString() ?? "";
                        txtAsamaAdi.Text = satir.Cells["AsamaAdi"].Value?.ToString() ?? "";
                        break;

                    case "mac":
                        ComboSec(cmbMacTurnuva, satir.Cells["TurnuvaID"].Value);
                        MacAsamalariniDoldur();
                        ComboSec(cmbMacAsama, satir.Cells["AsamaNo"].Value);
                        dtpMacTarihi.Value = Convert.ToDateTime(satir.Cells["MacTarihi"].Value);
                        txtMacSuresi.Text = satir.Cells["MacSuresi"].Value?.ToString() ?? "";
                        break;

                    case "macTakim":
                        ComboSec(cmbMacTakimMac, satir.Cells["MacID"].Value);
                        ComboSec(cmbMacTakimTakim, satir.Cells["TakimNo"].Value);
                        txtMacSkor.Text = satir.Cells["Skor"].Value?.ToString() ?? "";
                        txtSonuc.Text = satir.Cells["Sonuc"].Value?.ToString() ?? "";
                        break;

                    case "takimTurnuva":
                        ComboSec(cmbTTTakim, satir.Cells["TakimNo"].Value);
                        ComboSec(cmbTTTurnuva, satir.Cells["TurnuvaID"].Value);
                        if (satir.Cells["KatilimTarihi"].Value == DBNull.Value)
                            dtpTTKatilim.Checked = false;
                        else
                        {
                            dtpTTKatilim.Checked = true;
                            dtpTTKatilim.Value = Convert.ToDateTime(satir.Cells["KatilimTarihi"].Value);
                        }
                        txtTTSiralama.Text = satir.Cells["Siralama"].Value?.ToString() ?? "";
                        break;

                    case "takimSponsor":
                        ComboSec(cmbTSTakim, satir.Cells["TakimNo"].Value);
                        ComboSec(cmbTSSponsor, satir.Cells["SponsorID"].Value);
                        dtpTSBaslangic.Value = Convert.ToDateTime(satir.Cells["SozlesmeBaslangic"].Value);
                        if (satir.Cells["SozlesmeBitis"].Value == DBNull.Value)
                            dtpTSBitis.Checked = false;
                        else
                        {
                            dtpTSBitis.Checked = true;
                            dtpTSBitis.Value = Convert.ToDateTime(satir.Cells["SozlesmeBitis"].Value);
                        }
                        txtTSTutar.Text = satir.Cells["Tutar"].Value?.ToString() ?? "";
                        break;

                    case "turnuvaPlatform":
                        ComboSec(cmbTPTurnuva, satir.Cells["TurnuvaID"].Value);
                        ComboSec(cmbTPPlatform, satir.Cells["PlatformID"].Value);
                        txtTPIzleyiciSayisi.Text = satir.Cells["IzleyiciSayisi"].Value?.ToString() ?? "";
                        txtTPYayinDili.Text = satir.Cells["YayinDili"].Value?.ToString() ?? "";
                        break;

                    case "oyuncuIstatistik":
                        ComboSec(cmbIstatistikMac, satir.Cells["MacID"].Value);
                        ComboSec(cmbIstatistikOyuncu, satir.Cells["KisiID"].Value);
                        txtSkor.Text = satir.Cells["Skor"].Value?.ToString() ?? "";
                        txtKill.Text = satir.Cells["Kill"].Value?.ToString() ?? "";
                        txtDeath.Text = satir.Cells["Death"].Value?.ToString() ?? "";
                        txtAssist.Text = satir.Cells["Assist"].Value?.ToString() ?? "";
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Satir secim hatasi: " + ex.Message);
            }
        }

        private static string BeklenenIlkKolon(string tablo) => tablo switch
        {
            "takim" => "TakimNo",
            "oyun" => "OyunID",
            "mekan" => "MekanID",
            "sponsor" => "SponsorID",
            "platform" => "PlatformID",
            "turnuva" => "TurnuvaID",
            "bilet" => "BiletID",
            "asama" => "AsamaNo",
            "mac" => "MacID",
            "macTakim" => "MacID",
            "takimTurnuva" => "TakimNo",
            "takimSponsor" => "TakimNo",
            "turnuvaPlatform" => "TurnuvaID",
            "oyuncuIstatistik" => "OyuncuIstID",
            _ => "KisiID"
        };

        // =================================================================
        // FONKSIYON CAGRILARI
        // =================================================================
        private void btnPuanDurumu_Click(object sender, EventArgs e)
        {
            if (cmbRaporTurnuva.SelectedValue == null) return;
            try
            {
                int turnuvaId = Convert.ToInt32(cmbRaporTurnuva.SelectedValue);
                DataTable dt = SorguCalistirDataTable(
                    "SELECT * FROM fn_takim_puan_durumu(@id)",
                    new NpgsqlParameter("@id", turnuvaId));
                dataGridView1.DataSource = dt;
                lblRaporSonuc.Text = $"{cmbRaporTurnuva.Text} puan durumu listelendi.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Puan durumu hatasi: " + ex.Message);
            }
        }

        private void btnBiletGeliri_Click(object sender, EventArgs e)
        {
            if (cmbRaporTurnuva.SelectedValue == null) return;
            try
            {
                int turnuvaId = Convert.ToInt32(cmbRaporTurnuva.SelectedValue);
                using var conn = new NpgsqlConnection(baglantiCumlesi);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT fn_turnuva_bilet_geliri(@id)", conn);
                cmd.Parameters.AddWithValue("@id", turnuvaId);
                decimal gelir = Convert.ToDecimal(cmd.ExecuteScalar() ?? 0m);
                lblRaporSonuc.Text = $"{cmbRaporTurnuva.Text}\nToplam Bilet Geliri: {gelir:N2} TL";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Bilet geliri hatasi: " + ex.Message);
            }
        }

        private void btnOyuncuKD_Click(object sender, EventArgs e)
        {
            if (cmbRaporOyuncu.SelectedValue == null) return;
            try
            {
                int kisiId = Convert.ToInt32(cmbRaporOyuncu.SelectedValue);
                using var conn = new NpgsqlConnection(baglantiCumlesi);
                conn.Open();
                using var cmd = new NpgsqlCommand("SELECT fn_oyuncu_kd(@id)", conn);
                cmd.Parameters.AddWithValue("@id", kisiId);
                object? sonuc = cmd.ExecuteScalar();
                lblRaporSonuc.Text = $"{cmbRaporOyuncu.Text}\nToplam K/D Orani: {sonuc}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("K/D hesaplama hatasi: " + ex.Message);
            }
        }
    }
}
