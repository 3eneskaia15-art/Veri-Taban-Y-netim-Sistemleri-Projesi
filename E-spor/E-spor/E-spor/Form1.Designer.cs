namespace E_spor
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            dataGridView1 = new DataGridView();
            lblTablo = new Label();
            cmbTablo = new ComboBox();
            lblAra = new Label();
            txtAra = new TextBox();
            btnAra = new Button();
            btnListele = new Button();

            btnEkle = new Button();
            btnGuncelle = new Button();
            btnSil = new Button();

            gbFonksiyonlar = new GroupBox();
            lblRaporTurnuva = new Label();
            cmbRaporTurnuva = new ComboBox();
            btnPuanDurumu = new Button();
            btnBiletGeliri = new Button();
            lblRaporOyuncu = new Label();
            cmbRaporOyuncu = new ComboBox();
            btnOyuncuKD = new Button();
            lblRaporSonuc = new Label();
            lblSpNot = new Label();

            pnlKisi = new Panel();
            lblAd = new Label();
            txtAd = new TextBox();
            lblSoyad = new Label();
            txtSoyad = new TextBox();
            lblDogum = new Label();
            dtpDogumTarihi = new DateTimePicker();
            lblMemleket = new Label();
            txtMemleket = new TextBox();

            pnlTakim = new Panel();
            lblTakimAdi = new Label();
            txtTakimAdi = new TextBox();
            lblKurulusTarihi = new Label();
            dtpTakimKurulusu = new DateTimePicker();

            pnlOyun = new Panel();
            lblOyunAdi = new Label();
            txtOyunAdi = new TextBox();
            lblOyunCikis = new Label();
            dtpOyunCikisTarihi = new DateTimePicker();
            lblOyunTuru = new Label();
            txtOyunTuru = new TextBox();
            lblGelistiriciSirket = new Label();
            txtOyunGelistiriciSirket = new TextBox();

            pnlMekan = new Panel();
            lblMekanAdi = new Label();
            txtMekanAdi = new TextBox();
            lblMekanSehir = new Label();
            txtMekanSehir = new TextBox();
            lblEkranSayisi = new Label();
            txtEkranSayisi = new TextBox();
            lblKoltukSayisi = new Label();
            txtKoltukSayisi = new TextBox();

            pnlSponsor = new Panel();
            lblFirmaAdi = new Label();
            txtFirmaAdi = new TextBox();
            lblSektor = new Label();
            txtSektor = new TextBox();
            lblButce = new Label();
            txtButce = new TextBox();

            pnlPlatform = new Panel();
            lblPlatformAdi = new Label();
            txtPlatformAdi = new TextBox();
            lblPlatformUrl = new Label();
            txtPlatformUrl = new TextBox();

            pnlTurnuva = new Panel();
            lblTurnuvaAdi = new Label();
            txtTurnuvaAdi = new TextBox();
            lblTurnuvaCapi = new Label();
            cmbTurnuvaCapi = new ComboBox();
            lblTurnuvaBaslangic = new Label();
            dtpTurnuvaBaslangic = new DateTimePicker();
            lblTurnuvaBitis = new Label();
            dtpTurnuvaBitis = new DateTimePicker();
            lblOdulHavuzu = new Label();
            txtOdulHavuzu = new TextBox();
            lblTurnuvaOyun = new Label();
            cmbTurnuvaOyun = new ComboBox();
            lblTurnuvaMekani = new Label();
            cmbTurnuvaMekan = new ComboBox();

            pnlKoc = new Panel();
            lblKocTakim = new Label();
            cmbKocTakim = new ComboBox();
            lblLisansNo = new Label();
            txtLisansNo = new TextBox();

            pnlOyuncu = new Panel();
            lblOyuncuTakim = new Label();
            cmbOyuncuTakim = new ComboBox();
            lblOyuncuKoc = new Label();
            cmbOyuncuKoc = new ComboBox();
            lblOyuncuRol = new Label();
            txtOyuncuRol = new TextBox();
            lblOyuncuKontrat = new Label();
            dtpOyuncuKontratBitis = new DateTimePicker();

            pnlHakem = new Panel();
            lblHakemOyun = new Label();
            cmbHakemOyun = new ComboBox();
            lblYetkiSeviyesi = new Label();
            nudYetkiSeviyesi = new NumericUpDown();

            pnlSpiker = new Panel();
            lblSpikerTurnuva = new Label();
            cmbSpikerTurnuva = new ComboBox();
            lblSpikerYayinDili = new Label();
            txtSpikerYayinDili = new TextBox();
            lblSpikerTipi = new Label();
            txtSpikerTipi = new TextBox();

            pnlIzleyici = new Panel();
            lblIzleyiciTakim = new Label();
            cmbIzleyiciTakim = new ComboBox();

            pnlBilet = new Panel();
            lblBiletIzleyici = new Label();
            cmbBiletIzleyici = new ComboBox();
            lblBiletTurnuva = new Label();
            cmbBiletTurnuva = new ComboBox();
            lblBiletCesidi = new Label();
            cmbBiletCesidi = new ComboBox();
            lblKoltukNo = new Label();
            txtKoltukNo = new TextBox();
            lblFiyat = new Label();
            txtFiyat = new TextBox();

            pnlAsama = new Panel();
            lblAsamaTurnuva = new Label();
            cmbAsamaTurnuva = new ComboBox();
            lblAsamaNo = new Label();
            txtAsamaNo = new TextBox();
            lblAsamaAdi = new Label();
            txtAsamaAdi = new TextBox();

            pnlMac = new Panel();
            lblMacTurnuva = new Label();
            cmbMacTurnuva = new ComboBox();
            lblMacAsama = new Label();
            cmbMacAsama = new ComboBox();
            lblMacTarihi = new Label();
            dtpMacTarihi = new DateTimePicker();
            lblMacSuresi = new Label();
            txtMacSuresi = new TextBox();

            pnlMacTakim = new Panel();
            lblMacTakimMac = new Label();
            cmbMacTakimMac = new ComboBox();
            lblMacTakimTakim = new Label();
            cmbMacTakimTakim = new ComboBox();
            lblMacSkor = new Label();
            txtMacSkor = new TextBox();
            lblSonuc = new Label();
            txtSonuc = new TextBox();

            pnlTakimTurnuva = new Panel();
            lblTTTakim = new Label();
            cmbTTTakim = new ComboBox();
            lblTTTurnuva = new Label();
            cmbTTTurnuva = new ComboBox();
            lblTTKatilim = new Label();
            dtpTTKatilim = new DateTimePicker();
            lblTTSiralama = new Label();
            txtTTSiralama = new TextBox();

            pnlTakimSponsor = new Panel();
            lblTSTakim = new Label();
            cmbTSTakim = new ComboBox();
            lblTSSponsor = new Label();
            cmbTSSponsor = new ComboBox();
            lblTSBaslangic = new Label();
            dtpTSBaslangic = new DateTimePicker();
            lblTSBitis = new Label();
            dtpTSBitis = new DateTimePicker();
            lblTSTutar = new Label();
            txtTSTutar = new TextBox();

            pnlTurnuvaPlatform = new Panel();
            lblTPTurnuva = new Label();
            cmbTPTurnuva = new ComboBox();
            lblTPPlatform = new Label();
            cmbTPPlatform = new ComboBox();
            lblTPIzleyiciSayisi = new Label();
            txtTPIzleyiciSayisi = new TextBox();
            lblTPYayinDili = new Label();
            txtTPYayinDili = new TextBox();

            pnlOyuncuIstatistik = new Panel();
            lblIstatistikMac = new Label();
            cmbIstatistikMac = new ComboBox();
            lblIstatistikOyuncu = new Label();
            cmbIstatistikOyuncu = new ComboBox();
            lblSkor = new Label();
            txtSkor = new TextBox();
            lblKill = new Label();
            txtKill = new TextBox();
            lblDeath = new Label();
            txtDeath = new TextBox();
            lblAssist = new Label();
            txtAssist = new TextBox();

            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudYetkiSeviyesi).BeginInit();
            gbFonksiyonlar.SuspendLayout();
            pnlKisi.SuspendLayout();
            pnlTakim.SuspendLayout();
            pnlOyun.SuspendLayout();
            pnlMekan.SuspendLayout();
            pnlSponsor.SuspendLayout();
            pnlPlatform.SuspendLayout();
            pnlTurnuva.SuspendLayout();
            pnlKoc.SuspendLayout();
            pnlOyuncu.SuspendLayout();
            pnlHakem.SuspendLayout();
            pnlSpiker.SuspendLayout();
            pnlIzleyici.SuspendLayout();
            pnlBilet.SuspendLayout();
            pnlAsama.SuspendLayout();
            pnlMac.SuspendLayout();
            pnlMacTakim.SuspendLayout();
            pnlTakimTurnuva.SuspendLayout();
            pnlTakimSponsor.SuspendLayout();
            pnlTurnuvaPlatform.SuspendLayout();
            pnlOyuncuIstatistik.SuspendLayout();
            SuspendLayout();

            // dataGridView1
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.DisplayedCells;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(12, 12);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 45;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1056, 245);
            dataGridView1.TabIndex = 0;
            dataGridView1.CellClick += dataGridView1_CellClick;

            // Top Filter / Table Bar (y = 268)
            lblTablo.AutoSize = true;
            lblTablo.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblTablo.Location = new Point(12, 272);
            lblTablo.Name = "lblTablo";
            lblTablo.Text = "Tablo:";

            cmbTablo.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbTablo.Font = new Font("Segoe UI", 10F);
            cmbTablo.FormattingEnabled = true;
            cmbTablo.Location = new Point(72, 268);
            cmbTablo.Name = "cmbTablo";
            cmbTablo.Size = new Size(195, 28);
            cmbTablo.TabIndex = 1;
            cmbTablo.SelectedIndexChanged += cmbTablo_SelectedIndexChanged;

            lblAra.AutoSize = true;
            lblAra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblAra.Location = new Point(285, 272);
            lblAra.Name = "lblAra";
            lblAra.Text = "Ara:";

            txtAra.Font = new Font("Segoe UI", 10F);
            txtAra.Location = new Point(328, 268);
            txtAra.Name = "txtAra";
            txtAra.PlaceholderText = "Ad, takim, sehir, ID vb. ara...";
            txtAra.Size = new Size(270, 29);
            txtAra.TabIndex = 2;

            btnAra.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnAra.Location = new Point(608, 267);
            btnAra.Name = "btnAra";
            btnAra.Size = new Size(100, 32);
            btnAra.TabIndex = 3;
            btnAra.Text = "Ara";
            btnAra.UseVisualStyleBackColor = true;
            btnAra.Click += btnAra_Click;

            btnListele.Font = new Font("Segoe UI", 10F);
            btnListele.Location = new Point(718, 267);
            btnListele.Name = "btnListele";
            btnListele.Size = new Size(140, 32);
            btnListele.TabIndex = 4;
            btnListele.Text = "Tumunu Listele";
            btnListele.UseVisualStyleBackColor = true;
            btnListele.Click += btnListele_Click;

            // CRUD Buttons (left side)
            btnEkle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnEkle.Location = new Point(12, 315);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(115, 48);
            btnEkle.TabIndex = 5;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;

            btnGuncelle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGuncelle.Location = new Point(135, 315);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(115, 48);
            btnGuncelle.TabIndex = 6;
            btnGuncelle.Text = "Guncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;

            btnSil.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnSil.Location = new Point(258, 315);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(115, 48);
            btnSil.TabIndex = 7;
            btnSil.Text = "Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;

            // Stored Procedure / Function GroupBox (left-bottom)
            gbFonksiyonlar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            gbFonksiyonlar.Location = new Point(12, 378);
            gbFonksiyonlar.Name = "gbFonksiyonlar";
            gbFonksiyonlar.Size = new Size(361, 340);
            gbFonksiyonlar.TabIndex = 8;
            gbFonksiyonlar.TabStop = false;
            gbFonksiyonlar.Text = "Sakli Yordam ve Fonksiyonlar";

            lblRaporTurnuva.AutoSize = true;
            lblRaporTurnuva.Font = new Font("Segoe UI", 9.5F);
            lblRaporTurnuva.Location = new Point(12, 28);
            lblRaporTurnuva.Text = "Turnuva:";

            cmbRaporTurnuva.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaporTurnuva.Font = new Font("Segoe UI", 9.5F);
            cmbRaporTurnuva.Location = new Point(92, 25);
            cmbRaporTurnuva.Size = new Size(255, 29);

            btnPuanDurumu.Font = new Font("Segoe UI", 9.5F);
            btnPuanDurumu.Location = new Point(12, 62);
            btnPuanDurumu.Size = new Size(165, 38);
            btnPuanDurumu.Text = "Puan Durumu (fn)";
            btnPuanDurumu.UseVisualStyleBackColor = true;
            btnPuanDurumu.Click += btnPuanDurumu_Click;

            btnBiletGeliri.Font = new Font("Segoe UI", 9.5F);
            btnBiletGeliri.Location = new Point(182, 62);
            btnBiletGeliri.Size = new Size(165, 38);
            btnBiletGeliri.Text = "Bilet Geliri (fn)";
            btnBiletGeliri.UseVisualStyleBackColor = true;
            btnBiletGeliri.Click += btnBiletGeliri_Click;

            lblRaporOyuncu.AutoSize = true;
            lblRaporOyuncu.Font = new Font("Segoe UI", 9.5F);
            lblRaporOyuncu.Location = new Point(12, 118);
            lblRaporOyuncu.Text = "Oyuncu:";

            cmbRaporOyuncu.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbRaporOyuncu.Font = new Font("Segoe UI", 9.5F);
            cmbRaporOyuncu.Location = new Point(92, 115);
            cmbRaporOyuncu.Size = new Size(255, 29);

            btnOyuncuKD.Font = new Font("Segoe UI", 9.5F);
            btnOyuncuKD.Location = new Point(12, 152);
            btnOyuncuKD.Size = new Size(335, 38);
            btnOyuncuKD.Text = "Oyuncu K/D Orani Hesapla (fn_oyuncu_kd)";
            btnOyuncuKD.UseVisualStyleBackColor = true;
            btnOyuncuKD.Click += btnOyuncuKD_Click;

            lblRaporSonuc.AutoSize = false;
            lblRaporSonuc.BorderStyle = BorderStyle.FixedSingle;
            lblRaporSonuc.BackColor = Color.WhiteSmoke;
            lblRaporSonuc.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblRaporSonuc.Location = new Point(12, 202);
            lblRaporSonuc.Size = new Size(335, 65);
            lblRaporSonuc.Text = "Sonuc burada gosterilir.";
            lblRaporSonuc.TextAlign = ContentAlignment.MiddleLeft;

            lblSpNot.AutoSize = false;
            lblSpNot.Font = new Font("Segoe UI", 8.5F, FontStyle.Italic);
            lblSpNot.Location = new Point(12, 275);
            lblSpNot.Size = new Size(335, 50);
            lblSpNot.Text = "Not: 'bilet' tablosunda Ekle islemi sp_bilet_sat() sakli yordamini cagirir.";

            gbFonksiyonlar.Controls.Add(lblRaporTurnuva);
            gbFonksiyonlar.Controls.Add(cmbRaporTurnuva);
            gbFonksiyonlar.Controls.Add(btnPuanDurumu);
            gbFonksiyonlar.Controls.Add(btnBiletGeliri);
            gbFonksiyonlar.Controls.Add(lblRaporOyuncu);
            gbFonksiyonlar.Controls.Add(cmbRaporOyuncu);
            gbFonksiyonlar.Controls.Add(btnOyuncuKD);
            gbFonksiyonlar.Controls.Add(lblRaporSonuc);
            gbFonksiyonlar.Controls.Add(lblSpNot);

            // =================================================================
            // RIGHT AREA PANELS (x = 390, y = 315)
            // pnlKisi sits at (390, 315, 325x220); subtype panels sit at (725, 315, 343x350)
            // Independent / relation panels sit at (390, 315, 678x390)
            // =================================================================

            // pnlKisi
            pnlKisi.BorderStyle = BorderStyle.FixedSingle;
            pnlKisi.Location = new Point(390, 315);
            pnlKisi.Name = "pnlKisi";
            pnlKisi.Size = new Size(325, 220);
            lblAd.AutoSize = true; lblAd.Font = new Font("Segoe UI", 10F); lblAd.Location = new Point(12, 18); lblAd.Text = "Ad:";
            txtAd.Font = new Font("Segoe UI", 10F); txtAd.Location = new Point(125, 15); txtAd.Size = new Size(180, 29);
            lblSoyad.AutoSize = true; lblSoyad.Font = new Font("Segoe UI", 10F); lblSoyad.Location = new Point(12, 62); lblSoyad.Text = "Soyad:";
            txtSoyad.Font = new Font("Segoe UI", 10F); txtSoyad.Location = new Point(125, 59); txtSoyad.Size = new Size(180, 29);
            lblDogum.AutoSize = true; lblDogum.Font = new Font("Segoe UI", 10F); lblDogum.Location = new Point(12, 108); lblDogum.Text = "Dogum Tarihi:";
            dtpDogumTarihi.Format = DateTimePickerFormat.Short; dtpDogumTarihi.Location = new Point(125, 105); dtpDogumTarihi.Size = new Size(180, 27);
            lblMemleket.AutoSize = true; lblMemleket.Font = new Font("Segoe UI", 10F); lblMemleket.Location = new Point(12, 152); lblMemleket.Text = "Memleket:";
            txtMemleket.Font = new Font("Segoe UI", 10F); txtMemleket.Location = new Point(125, 149); txtMemleket.Size = new Size(180, 29);
            pnlKisi.Controls.AddRange(new Control[] { lblAd, txtAd, lblSoyad, txtSoyad, lblDogum, dtpDogumTarihi, lblMemleket, txtMemleket });

            // pnlKoc
            pnlKoc.BorderStyle = BorderStyle.FixedSingle;
            pnlKoc.Location = new Point(725, 315);
            pnlKoc.Name = "pnlKoc";
            pnlKoc.Size = new Size(343, 220);
            lblKocTakim.AutoSize = true; lblKocTakim.Font = new Font("Segoe UI", 10F); lblKocTakim.Location = new Point(12, 18); lblKocTakim.Text = "Takim:";
            cmbKocTakim.DropDownStyle = ComboBoxStyle.DropDownList; cmbKocTakim.Location = new Point(120, 15); cmbKocTakim.Size = new Size(205, 28);
            lblLisansNo.AutoSize = true; lblLisansNo.Font = new Font("Segoe UI", 10F); lblLisansNo.Location = new Point(12, 65); lblLisansNo.Text = "Lisans No:";
            txtLisansNo.Font = new Font("Segoe UI", 10F); txtLisansNo.Location = new Point(120, 62); txtLisansNo.Size = new Size(205, 29);
            pnlKoc.Controls.AddRange(new Control[] { lblKocTakim, cmbKocTakim, lblLisansNo, txtLisansNo });

            // pnlOyuncu
            pnlOyuncu.BorderStyle = BorderStyle.FixedSingle;
            pnlOyuncu.Location = new Point(725, 315);
            pnlOyuncu.Name = "pnlOyuncu";
            pnlOyuncu.Size = new Size(343, 220);
            lblOyuncuTakim.AutoSize = true; lblOyuncuTakim.Font = new Font("Segoe UI", 10F); lblOyuncuTakim.Location = new Point(12, 18); lblOyuncuTakim.Text = "Takim:";
            cmbOyuncuTakim.DropDownStyle = ComboBoxStyle.DropDownList; cmbOyuncuTakim.Location = new Point(125, 15); cmbOyuncuTakim.Size = new Size(200, 28);
            lblOyuncuKoc.AutoSize = true; lblOyuncuKoc.Font = new Font("Segoe UI", 10F); lblOyuncuKoc.Location = new Point(12, 62); lblOyuncuKoc.Text = "Koc:";
            cmbOyuncuKoc.DropDownStyle = ComboBoxStyle.DropDownList; cmbOyuncuKoc.Location = new Point(125, 59); cmbOyuncuKoc.Size = new Size(200, 28);
            lblOyuncuRol.AutoSize = true; lblOyuncuRol.Font = new Font("Segoe UI", 10F); lblOyuncuRol.Location = new Point(12, 108); lblOyuncuRol.Text = "Rol:";
            txtOyuncuRol.Font = new Font("Segoe UI", 10F); txtOyuncuRol.Location = new Point(125, 105); txtOyuncuRol.Size = new Size(200, 29);
            lblOyuncuKontrat.AutoSize = true; lblOyuncuKontrat.Font = new Font("Segoe UI", 10F); lblOyuncuKontrat.Location = new Point(12, 152); lblOyuncuKontrat.Text = "Kontrat Bitis:";
            dtpOyuncuKontratBitis.Format = DateTimePickerFormat.Short; dtpOyuncuKontratBitis.ShowCheckBox = true; dtpOyuncuKontratBitis.Location = new Point(125, 149); dtpOyuncuKontratBitis.Size = new Size(200, 27);
            pnlOyuncu.Controls.AddRange(new Control[] { lblOyuncuTakim, cmbOyuncuTakim, lblOyuncuKoc, cmbOyuncuKoc, lblOyuncuRol, txtOyuncuRol, lblOyuncuKontrat, dtpOyuncuKontratBitis });

            // pnlHakem
            pnlHakem.BorderStyle = BorderStyle.FixedSingle;
            pnlHakem.Location = new Point(725, 315);
            pnlHakem.Name = "pnlHakem";
            pnlHakem.Size = new Size(343, 220);
            lblHakemOyun.AutoSize = true; lblHakemOyun.Font = new Font("Segoe UI", 10F); lblHakemOyun.Location = new Point(12, 18); lblHakemOyun.Text = "Oyun:";
            cmbHakemOyun.DropDownStyle = ComboBoxStyle.DropDownList; cmbHakemOyun.Location = new Point(135, 15); cmbHakemOyun.Size = new Size(190, 28);
            lblYetkiSeviyesi.AutoSize = true; lblYetkiSeviyesi.Font = new Font("Segoe UI", 10F); lblYetkiSeviyesi.Location = new Point(12, 65); lblYetkiSeviyesi.Text = "Yetki (1-5):";
            nudYetkiSeviyesi.Minimum = 1; nudYetkiSeviyesi.Maximum = 5; nudYetkiSeviyesi.Value = 3; nudYetkiSeviyesi.Location = new Point(135, 62); nudYetkiSeviyesi.Size = new Size(100, 27);
            pnlHakem.Controls.AddRange(new Control[] { lblHakemOyun, cmbHakemOyun, lblYetkiSeviyesi, nudYetkiSeviyesi });

            // pnlSpiker
            pnlSpiker.BorderStyle = BorderStyle.FixedSingle;
            pnlSpiker.Location = new Point(725, 315);
            pnlSpiker.Name = "pnlSpiker";
            pnlSpiker.Size = new Size(343, 220);
            lblSpikerTurnuva.AutoSize = true; lblSpikerTurnuva.Font = new Font("Segoe UI", 10F); lblSpikerTurnuva.Location = new Point(12, 18); lblSpikerTurnuva.Text = "Turnuva:";
            cmbSpikerTurnuva.DropDownStyle = ComboBoxStyle.DropDownList; cmbSpikerTurnuva.Location = new Point(125, 15); cmbSpikerTurnuva.Size = new Size(200, 28);
            lblSpikerYayinDili.AutoSize = true; lblSpikerYayinDili.Font = new Font("Segoe UI", 10F); lblSpikerYayinDili.Location = new Point(12, 65); lblSpikerYayinDili.Text = "Yayin Dili:";
            txtSpikerYayinDili.Font = new Font("Segoe UI", 10F); txtSpikerYayinDili.Location = new Point(125, 62); txtSpikerYayinDili.Size = new Size(200, 29);
            lblSpikerTipi.AutoSize = true; lblSpikerTipi.Font = new Font("Segoe UI", 10F); lblSpikerTipi.Location = new Point(12, 112); lblSpikerTipi.Text = "Spiker Tipi:";
            txtSpikerTipi.Font = new Font("Segoe UI", 10F); txtSpikerTipi.Location = new Point(125, 109); txtSpikerTipi.Size = new Size(200, 29);
            pnlSpiker.Controls.AddRange(new Control[] { lblSpikerTurnuva, cmbSpikerTurnuva, lblSpikerYayinDili, txtSpikerYayinDili, lblSpikerTipi, txtSpikerTipi });

            // pnlIzleyici
            pnlIzleyici.BorderStyle = BorderStyle.FixedSingle;
            pnlIzleyici.Location = new Point(725, 315);
            pnlIzleyici.Name = "pnlIzleyici";
            pnlIzleyici.Size = new Size(343, 220);
            lblIzleyiciTakim.AutoSize = true; lblIzleyiciTakim.Font = new Font("Segoe UI", 10F); lblIzleyiciTakim.Location = new Point(12, 18); lblIzleyiciTakim.Text = "Tuttugu Takim:";
            cmbIzleyiciTakim.DropDownStyle = ComboBoxStyle.DropDownList; cmbIzleyiciTakim.Location = new Point(140, 15); cmbIzleyiciTakim.Size = new Size(185, 28);
            pnlIzleyici.Controls.AddRange(new Control[] { lblIzleyiciTakim, cmbIzleyiciTakim });

            // pnlTakim
            pnlTakim.BorderStyle = BorderStyle.FixedSingle;
            pnlTakim.Location = new Point(390, 315);
            pnlTakim.Size = new Size(678, 350);
            lblTakimAdi.AutoSize = true; lblTakimAdi.Font = new Font("Segoe UI", 10F); lblTakimAdi.Location = new Point(20, 24); lblTakimAdi.Text = "Takim Adi:";
            txtTakimAdi.Font = new Font("Segoe UI", 10F); txtTakimAdi.Location = new Point(170, 21); txtTakimAdi.Size = new Size(250, 29);
            lblKurulusTarihi.AutoSize = true; lblKurulusTarihi.Font = new Font("Segoe UI", 10F); lblKurulusTarihi.Location = new Point(20, 74); lblKurulusTarihi.Text = "Kurulus Tarihi:";
            dtpTakimKurulusu.Format = DateTimePickerFormat.Short; dtpTakimKurulusu.Location = new Point(170, 71); dtpTakimKurulusu.Size = new Size(250, 27);
            pnlTakim.Controls.AddRange(new Control[] { lblTakimAdi, txtTakimAdi, lblKurulusTarihi, dtpTakimKurulusu });

            // pnlOyun
            pnlOyun.BorderStyle = BorderStyle.FixedSingle;
            pnlOyun.Location = new Point(390, 315);
            pnlOyun.Size = new Size(678, 350);
            lblOyunAdi.AutoSize = true; lblOyunAdi.Font = new Font("Segoe UI", 10F); lblOyunAdi.Location = new Point(20, 24); lblOyunAdi.Text = "Oyun Adi:";
            txtOyunAdi.Font = new Font("Segoe UI", 10F); txtOyunAdi.Location = new Point(175, 21); txtOyunAdi.Size = new Size(250, 29);
            lblOyunCikis.AutoSize = true; lblOyunCikis.Font = new Font("Segoe UI", 10F); lblOyunCikis.Location = new Point(20, 72); lblOyunCikis.Text = "Cikis Tarihi:";
            dtpOyunCikisTarihi.Format = DateTimePickerFormat.Short; dtpOyunCikisTarihi.Location = new Point(175, 69); dtpOyunCikisTarihi.Size = new Size(250, 27);
            lblOyunTuru.AutoSize = true; lblOyunTuru.Font = new Font("Segoe UI", 10F); lblOyunTuru.Location = new Point(20, 120); lblOyunTuru.Text = "Tur:";
            txtOyunTuru.Font = new Font("Segoe UI", 10F); txtOyunTuru.Location = new Point(175, 117); txtOyunTuru.Size = new Size(250, 29);
            lblGelistiriciSirket.AutoSize = true; lblGelistiriciSirket.Font = new Font("Segoe UI", 10F); lblGelistiriciSirket.Location = new Point(20, 168); lblGelistiriciSirket.Text = "Gelistirici Sirket:";
            txtOyunGelistiriciSirket.Font = new Font("Segoe UI", 10F); txtOyunGelistiriciSirket.Location = new Point(175, 165); txtOyunGelistiriciSirket.Size = new Size(250, 29);
            pnlOyun.Controls.AddRange(new Control[] { lblOyunAdi, txtOyunAdi, lblOyunCikis, dtpOyunCikisTarihi, lblOyunTuru, txtOyunTuru, lblGelistiriciSirket, txtOyunGelistiriciSirket });

            // pnlMekan
            pnlMekan.BorderStyle = BorderStyle.FixedSingle;
            pnlMekan.Location = new Point(390, 315);
            pnlMekan.Size = new Size(678, 350);
            lblMekanAdi.AutoSize = true; lblMekanAdi.Font = new Font("Segoe UI", 10F); lblMekanAdi.Location = new Point(20, 24); lblMekanAdi.Text = "Mekan Adi:";
            txtMekanAdi.Font = new Font("Segoe UI", 10F); txtMekanAdi.Location = new Point(175, 21); txtMekanAdi.Size = new Size(260, 29);
            lblMekanSehir.AutoSize = true; lblMekanSehir.Font = new Font("Segoe UI", 10F); lblMekanSehir.Location = new Point(20, 72); lblMekanSehir.Text = "Sehir:";
            txtMekanSehir.Font = new Font("Segoe UI", 10F); txtMekanSehir.Location = new Point(175, 69); txtMekanSehir.Size = new Size(260, 29);
            lblEkranSayisi.AutoSize = true; lblEkranSayisi.Font = new Font("Segoe UI", 10F); lblEkranSayisi.Location = new Point(20, 120); lblEkranSayisi.Text = "Ekran Sayisi:";
            txtEkranSayisi.Font = new Font("Segoe UI", 10F); txtEkranSayisi.Location = new Point(175, 117); txtEkranSayisi.Size = new Size(260, 29);
            lblKoltukSayisi.AutoSize = true; lblKoltukSayisi.Font = new Font("Segoe UI", 10F); lblKoltukSayisi.Location = new Point(20, 168); lblKoltukSayisi.Text = "Koltuk Sayisi:";
            txtKoltukSayisi.Font = new Font("Segoe UI", 10F); txtKoltukSayisi.Location = new Point(175, 165); txtKoltukSayisi.Size = new Size(260, 29);
            pnlMekan.Controls.AddRange(new Control[] { lblMekanAdi, txtMekanAdi, lblMekanSehir, txtMekanSehir, lblEkranSayisi, txtEkranSayisi, lblKoltukSayisi, txtKoltukSayisi });

            // pnlSponsor
            pnlSponsor.BorderStyle = BorderStyle.FixedSingle;
            pnlSponsor.Location = new Point(390, 315);
            pnlSponsor.Size = new Size(678, 350);
            lblFirmaAdi.AutoSize = true; lblFirmaAdi.Font = new Font("Segoe UI", 10F); lblFirmaAdi.Location = new Point(20, 24); lblFirmaAdi.Text = "Firma Adi:";
            txtFirmaAdi.Font = new Font("Segoe UI", 10F); txtFirmaAdi.Location = new Point(160, 21); txtFirmaAdi.Size = new Size(250, 29);
            lblSektor.AutoSize = true; lblSektor.Font = new Font("Segoe UI", 10F); lblSektor.Location = new Point(20, 72); lblSektor.Text = "Sektor:";
            txtSektor.Font = new Font("Segoe UI", 10F); txtSektor.Location = new Point(160, 69); txtSektor.Size = new Size(250, 29);
            lblButce.AutoSize = true; lblButce.Font = new Font("Segoe UI", 10F); lblButce.Location = new Point(20, 120); lblButce.Text = "Butce:";
            txtButce.Font = new Font("Segoe UI", 10F); txtButce.Location = new Point(160, 117); txtButce.Size = new Size(250, 29);
            pnlSponsor.Controls.AddRange(new Control[] { lblFirmaAdi, txtFirmaAdi, lblSektor, txtSektor, lblButce, txtButce });

            // pnlPlatform
            pnlPlatform.BorderStyle = BorderStyle.FixedSingle;
            pnlPlatform.Location = new Point(390, 315);
            pnlPlatform.Size = new Size(678, 350);
            lblPlatformAdi.AutoSize = true; lblPlatformAdi.Font = new Font("Segoe UI", 10F); lblPlatformAdi.Location = new Point(20, 24); lblPlatformAdi.Text = "Platform Adi:";
            txtPlatformAdi.Font = new Font("Segoe UI", 10F); txtPlatformAdi.Location = new Point(160, 21); txtPlatformAdi.Size = new Size(280, 29);
            lblPlatformUrl.AutoSize = true; lblPlatformUrl.Font = new Font("Segoe UI", 10F); lblPlatformUrl.Location = new Point(20, 72); lblPlatformUrl.Text = "URL:";
            txtPlatformUrl.Font = new Font("Segoe UI", 10F); txtPlatformUrl.Location = new Point(160, 69); txtPlatformUrl.Size = new Size(280, 29);
            pnlPlatform.Controls.AddRange(new Control[] { lblPlatformAdi, txtPlatformAdi, lblPlatformUrl, txtPlatformUrl });

            // pnlTurnuva
            pnlTurnuva.BorderStyle = BorderStyle.FixedSingle;
            pnlTurnuva.Location = new Point(390, 315);
            pnlTurnuva.Size = new Size(678, 350);
            lblTurnuvaAdi.AutoSize = true; lblTurnuvaAdi.Font = new Font("Segoe UI", 10F); lblTurnuvaAdi.Location = new Point(20, 18); lblTurnuvaAdi.Text = "Turnuva Adi:";
            txtTurnuvaAdi.Font = new Font("Segoe UI", 10F); txtTurnuvaAdi.Location = new Point(175, 15); txtTurnuvaAdi.Size = new Size(270, 29);
            lblTurnuvaCapi.AutoSize = true; lblTurnuvaCapi.Font = new Font("Segoe UI", 10F); lblTurnuvaCapi.Location = new Point(20, 60); lblTurnuvaCapi.Text = "Turnuva Capi:";
            cmbTurnuvaCapi.DropDownStyle = ComboBoxStyle.DropDownList; cmbTurnuvaCapi.Location = new Point(175, 57); cmbTurnuvaCapi.Size = new Size(270, 28);
            cmbTurnuvaCapi.Items.AddRange(new object[] { "Uluslararasi", "SehirlerArasi", "UniCup", "DostlukMaci" });
            lblTurnuvaBaslangic.AutoSize = true; lblTurnuvaBaslangic.Font = new Font("Segoe UI", 10F); lblTurnuvaBaslangic.Location = new Point(20, 102); lblTurnuvaBaslangic.Text = "Baslangic Tarihi:";
            dtpTurnuvaBaslangic.Format = DateTimePickerFormat.Short; dtpTurnuvaBaslangic.Location = new Point(175, 99); dtpTurnuvaBaslangic.Size = new Size(270, 27);
            lblTurnuvaBitis.AutoSize = true; lblTurnuvaBitis.Font = new Font("Segoe UI", 10F); lblTurnuvaBitis.Location = new Point(20, 144); lblTurnuvaBitis.Text = "Bitis Tarihi:";
            dtpTurnuvaBitis.Format = DateTimePickerFormat.Short; dtpTurnuvaBitis.Location = new Point(175, 141); dtpTurnuvaBitis.Size = new Size(270, 27);
            lblOdulHavuzu.AutoSize = true; lblOdulHavuzu.Font = new Font("Segoe UI", 10F); lblOdulHavuzu.Location = new Point(20, 186); lblOdulHavuzu.Text = "Odul Havuzu:";
            txtOdulHavuzu.Font = new Font("Segoe UI", 10F); txtOdulHavuzu.Location = new Point(175, 183); txtOdulHavuzu.Size = new Size(270, 29);
            lblTurnuvaOyun.AutoSize = true; lblTurnuvaOyun.Font = new Font("Segoe UI", 10F); lblTurnuvaOyun.Location = new Point(20, 228); lblTurnuvaOyun.Text = "Oyun:";
            cmbTurnuvaOyun.DropDownStyle = ComboBoxStyle.DropDownList; cmbTurnuvaOyun.Location = new Point(175, 225); cmbTurnuvaOyun.Size = new Size(270, 28);
            lblTurnuvaMekani.AutoSize = true; lblTurnuvaMekani.Font = new Font("Segoe UI", 10F); lblTurnuvaMekani.Location = new Point(20, 270); lblTurnuvaMekani.Text = "Mekan:";
            cmbTurnuvaMekan.DropDownStyle = ComboBoxStyle.DropDownList; cmbTurnuvaMekan.Location = new Point(175, 267); cmbTurnuvaMekan.Size = new Size(270, 28);
            pnlTurnuva.Controls.AddRange(new Control[] { lblTurnuvaAdi, txtTurnuvaAdi, lblTurnuvaCapi, cmbTurnuvaCapi, lblTurnuvaBaslangic, dtpTurnuvaBaslangic, lblTurnuvaBitis, dtpTurnuvaBitis, lblOdulHavuzu, txtOdulHavuzu, lblTurnuvaOyun, cmbTurnuvaOyun, lblTurnuvaMekani, cmbTurnuvaMekan });

            // pnlBilet
            pnlBilet.BorderStyle = BorderStyle.FixedSingle;
            pnlBilet.Location = new Point(390, 315);
            pnlBilet.Size = new Size(678, 350);
            lblBiletIzleyici.AutoSize = true; lblBiletIzleyici.Font = new Font("Segoe UI", 10F); lblBiletIzleyici.Location = new Point(20, 20); lblBiletIzleyici.Text = "Izleyici:";
            cmbBiletIzleyici.DropDownStyle = ComboBoxStyle.DropDownList; cmbBiletIzleyici.Location = new Point(175, 17); cmbBiletIzleyici.Size = new Size(260, 28);
            lblBiletTurnuva.AutoSize = true; lblBiletTurnuva.Font = new Font("Segoe UI", 10F); lblBiletTurnuva.Location = new Point(20, 66); lblBiletTurnuva.Text = "Turnuva:";
            cmbBiletTurnuva.DropDownStyle = ComboBoxStyle.DropDownList; cmbBiletTurnuva.Location = new Point(175, 63); cmbBiletTurnuva.Size = new Size(260, 28);
            lblBiletCesidi.AutoSize = true; lblBiletCesidi.Font = new Font("Segoe UI", 10F); lblBiletCesidi.Location = new Point(20, 112); lblBiletCesidi.Text = "Bilet Cesidi:";
            cmbBiletCesidi.DropDownStyle = ComboBoxStyle.DropDownList; cmbBiletCesidi.Location = new Point(175, 109); cmbBiletCesidi.Size = new Size(260, 28);
            cmbBiletCesidi.Items.AddRange(new object[] { "VIP", "Premium", "Economy", "Loca" });
            lblKoltukNo.AutoSize = true; lblKoltukNo.Font = new Font("Segoe UI", 10F); lblKoltukNo.Location = new Point(20, 158); lblKoltukNo.Text = "Koltuk No:";
            txtKoltukNo.Font = new Font("Segoe UI", 10F); txtKoltukNo.Location = new Point(175, 155); txtKoltukNo.Size = new Size(260, 29);
            lblFiyat.AutoSize = true; lblFiyat.Font = new Font("Segoe UI", 10F); lblFiyat.Location = new Point(20, 204); lblFiyat.Text = "Fiyat:";
            txtFiyat.Font = new Font("Segoe UI", 10F); txtFiyat.Location = new Point(175, 201); txtFiyat.Size = new Size(260, 29);
            pnlBilet.Controls.AddRange(new Control[] { lblBiletIzleyici, cmbBiletIzleyici, lblBiletTurnuva, cmbBiletTurnuva, lblBiletCesidi, cmbBiletCesidi, lblKoltukNo, txtKoltukNo, lblFiyat, txtFiyat });

            // pnlAsama
            pnlAsama.BorderStyle = BorderStyle.FixedSingle;
            pnlAsama.Location = new Point(390, 315);
            pnlAsama.Size = new Size(678, 350);
            lblAsamaTurnuva.AutoSize = true; lblAsamaTurnuva.Font = new Font("Segoe UI", 10F); lblAsamaTurnuva.Location = new Point(20, 24); lblAsamaTurnuva.Text = "Turnuva:";
            cmbAsamaTurnuva.DropDownStyle = ComboBoxStyle.DropDownList; cmbAsamaTurnuva.Location = new Point(170, 21); cmbAsamaTurnuva.Size = new Size(260, 28);
            lblAsamaNo.AutoSize = true; lblAsamaNo.Font = new Font("Segoe UI", 10F); lblAsamaNo.Location = new Point(20, 72); lblAsamaNo.Text = "Asama No:";
            txtAsamaNo.Font = new Font("Segoe UI", 10F); txtAsamaNo.Location = new Point(170, 69); txtAsamaNo.Size = new Size(260, 29);
            lblAsamaAdi.AutoSize = true; lblAsamaAdi.Font = new Font("Segoe UI", 10F); lblAsamaAdi.Location = new Point(20, 120); lblAsamaAdi.Text = "Asama Adi:";
            txtAsamaAdi.Font = new Font("Segoe UI", 10F); txtAsamaAdi.Location = new Point(170, 117); txtAsamaAdi.Size = new Size(260, 29);
            pnlAsama.Controls.AddRange(new Control[] { lblAsamaTurnuva, cmbAsamaTurnuva, lblAsamaNo, txtAsamaNo, lblAsamaAdi, txtAsamaAdi });

            // pnlMac
            pnlMac.BorderStyle = BorderStyle.FixedSingle;
            pnlMac.Location = new Point(390, 315);
            pnlMac.Size = new Size(678, 350);
            lblMacTurnuva.AutoSize = true; lblMacTurnuva.Font = new Font("Segoe UI", 10F); lblMacTurnuva.Location = new Point(20, 24); lblMacTurnuva.Text = "Turnuva:";
            cmbMacTurnuva.DropDownStyle = ComboBoxStyle.DropDownList; cmbMacTurnuva.Location = new Point(175, 21); cmbMacTurnuva.Size = new Size(260, 28);
            cmbMacTurnuva.SelectedIndexChanged += cmbMacTurnuva_SelectedIndexChanged;
            lblMacAsama.AutoSize = true; lblMacAsama.Font = new Font("Segoe UI", 10F); lblMacAsama.Location = new Point(20, 72); lblMacAsama.Text = "Asama:";
            cmbMacAsama.DropDownStyle = ComboBoxStyle.DropDownList; cmbMacAsama.Location = new Point(175, 69); cmbMacAsama.Size = new Size(260, 28);
            lblMacTarihi.AutoSize = true; lblMacTarihi.Font = new Font("Segoe UI", 10F); lblMacTarihi.Location = new Point(20, 120); lblMacTarihi.Text = "Mac Tarihi:";
            dtpMacTarihi.Format = DateTimePickerFormat.Short; dtpMacTarihi.Location = new Point(175, 117); dtpMacTarihi.Size = new Size(260, 27);
            lblMacSuresi.AutoSize = true; lblMacSuresi.Font = new Font("Segoe UI", 10F); lblMacSuresi.Location = new Point(20, 168); lblMacSuresi.Text = "Mac Suresi (dk):";
            txtMacSuresi.Font = new Font("Segoe UI", 10F); txtMacSuresi.Location = new Point(175, 165); txtMacSuresi.Size = new Size(260, 29);
            pnlMac.Controls.AddRange(new Control[] { lblMacTurnuva, cmbMacTurnuva, lblMacAsama, cmbMacAsama, lblMacTarihi, dtpMacTarihi, lblMacSuresi, txtMacSuresi });

            // pnlMacTakim
            pnlMacTakim.BorderStyle = BorderStyle.FixedSingle;
            pnlMacTakim.Location = new Point(390, 315);
            pnlMacTakim.Size = new Size(678, 350);
            lblMacTakimMac.AutoSize = true; lblMacTakimMac.Font = new Font("Segoe UI", 10F); lblMacTakimMac.Location = new Point(20, 24); lblMacTakimMac.Text = "Mac:";
            cmbMacTakimMac.DropDownStyle = ComboBoxStyle.DropDownList; cmbMacTakimMac.Location = new Point(175, 21); cmbMacTakimMac.Size = new Size(260, 28);
            lblMacTakimTakim.AutoSize = true; lblMacTakimTakim.Font = new Font("Segoe UI", 10F); lblMacTakimTakim.Location = new Point(20, 72); lblMacTakimTakim.Text = "Takim:";
            cmbMacTakimTakim.DropDownStyle = ComboBoxStyle.DropDownList; cmbMacTakimTakim.Location = new Point(175, 69); cmbMacTakimTakim.Size = new Size(260, 28);
            lblMacSkor.AutoSize = true; lblMacSkor.Font = new Font("Segoe UI", 10F); lblMacSkor.Location = new Point(20, 120); lblMacSkor.Text = "Skor:";
            txtMacSkor.Font = new Font("Segoe UI", 10F); txtMacSkor.Location = new Point(175, 117); txtMacSkor.Size = new Size(260, 29);
            lblSonuc.AutoSize = true; lblSonuc.Font = new Font("Segoe UI", 10F); lblSonuc.Location = new Point(20, 168); lblSonuc.Text = "Sonuc (Oto):";
            txtSonuc.Font = new Font("Segoe UI", 10F); txtSonuc.Location = new Point(175, 165); txtSonuc.Size = new Size(260, 29); txtSonuc.ReadOnly = true; txtSonuc.PlaceholderText = "Trigger otomatik doldurur";
            pnlMacTakim.Controls.AddRange(new Control[] { lblMacTakimMac, cmbMacTakimMac, lblMacTakimTakim, cmbMacTakimTakim, lblMacSkor, txtMacSkor, lblSonuc, txtSonuc });

            // pnlTakimTurnuva
            pnlTakimTurnuva.BorderStyle = BorderStyle.FixedSingle;
            pnlTakimTurnuva.Location = new Point(390, 315);
            pnlTakimTurnuva.Size = new Size(678, 350);
            lblTTTakim.AutoSize = true; lblTTTakim.Font = new Font("Segoe UI", 10F); lblTTTakim.Location = new Point(20, 24); lblTTTakim.Text = "Takim:";
            cmbTTTakim.DropDownStyle = ComboBoxStyle.DropDownList; cmbTTTakim.Location = new Point(175, 21); cmbTTTakim.Size = new Size(260, 28);
            lblTTTurnuva.AutoSize = true; lblTTTurnuva.Font = new Font("Segoe UI", 10F); lblTTTurnuva.Location = new Point(20, 72); lblTTTurnuva.Text = "Turnuva:";
            cmbTTTurnuva.DropDownStyle = ComboBoxStyle.DropDownList; cmbTTTurnuva.Location = new Point(175, 69); cmbTTTurnuva.Size = new Size(260, 28);
            lblTTKatilim.AutoSize = true; lblTTKatilim.Font = new Font("Segoe UI", 10F); lblTTKatilim.Location = new Point(20, 120); lblTTKatilim.Text = "Katilim Tarihi:";
            dtpTTKatilim.Format = DateTimePickerFormat.Short; dtpTTKatilim.ShowCheckBox = true; dtpTTKatilim.Location = new Point(175, 117); dtpTTKatilim.Size = new Size(260, 27);
            lblTTSiralama.AutoSize = true; lblTTSiralama.Font = new Font("Segoe UI", 10F); lblTTSiralama.Location = new Point(20, 168); lblTTSiralama.Text = "Siralama:";
            txtTTSiralama.Font = new Font("Segoe UI", 10F); txtTTSiralama.Location = new Point(175, 165); txtTTSiralama.Size = new Size(260, 29);
            pnlTakimTurnuva.Controls.AddRange(new Control[] { lblTTTakim, cmbTTTakim, lblTTTurnuva, cmbTTTurnuva, lblTTKatilim, dtpTTKatilim, lblTTSiralama, txtTTSiralama });

            // pnlTakimSponsor
            pnlTakimSponsor.BorderStyle = BorderStyle.FixedSingle;
            pnlTakimSponsor.Location = new Point(390, 315);
            pnlTakimSponsor.Size = new Size(678, 350);
            lblTSTakim.AutoSize = true; lblTSTakim.Font = new Font("Segoe UI", 10F); lblTSTakim.Location = new Point(20, 20); lblTSTakim.Text = "Takim:";
            cmbTSTakim.DropDownStyle = ComboBoxStyle.DropDownList; cmbTSTakim.Location = new Point(185, 17); cmbTSTakim.Size = new Size(260, 28);
            lblTSSponsor.AutoSize = true; lblTSSponsor.Font = new Font("Segoe UI", 10F); lblTSSponsor.Location = new Point(20, 66); lblTSSponsor.Text = "Sponsor:";
            cmbTSSponsor.DropDownStyle = ComboBoxStyle.DropDownList; cmbTSSponsor.Location = new Point(185, 63); cmbTSSponsor.Size = new Size(260, 28);
            lblTSBaslangic.AutoSize = true; lblTSBaslangic.Font = new Font("Segoe UI", 10F); lblTSBaslangic.Location = new Point(20, 112); lblTSBaslangic.Text = "Sozlesme Baslangic:";
            dtpTSBaslangic.Format = DateTimePickerFormat.Short; dtpTSBaslangic.Location = new Point(185, 109); dtpTSBaslangic.Size = new Size(260, 27);
            lblTSBitis.AutoSize = true; lblTSBitis.Font = new Font("Segoe UI", 10F); lblTSBitis.Location = new Point(20, 158); lblTSBitis.Text = "Sozlesme Bitis:";
            dtpTSBitis.Format = DateTimePickerFormat.Short; dtpTSBitis.ShowCheckBox = true; dtpTSBitis.Location = new Point(185, 155); dtpTSBitis.Size = new Size(260, 27);
            lblTSTutar.AutoSize = true; lblTSTutar.Font = new Font("Segoe UI", 10F); lblTSTutar.Location = new Point(20, 204); lblTSTutar.Text = "Tutar:";
            txtTSTutar.Font = new Font("Segoe UI", 10F); txtTSTutar.Location = new Point(185, 201); txtTSTutar.Size = new Size(260, 29);
            pnlTakimSponsor.Controls.AddRange(new Control[] { lblTSTakim, cmbTSTakim, lblTSSponsor, cmbTSSponsor, lblTSBaslangic, dtpTSBaslangic, lblTSBitis, dtpTSBitis, lblTSTutar, txtTSTutar });

            // pnlTurnuvaPlatform
            pnlTurnuvaPlatform.BorderStyle = BorderStyle.FixedSingle;
            pnlTurnuvaPlatform.Location = new Point(390, 315);
            pnlTurnuvaPlatform.Size = new Size(678, 350);
            lblTPTurnuva.AutoSize = true; lblTPTurnuva.Font = new Font("Segoe UI", 10F); lblTPTurnuva.Location = new Point(20, 24); lblTPTurnuva.Text = "Turnuva:";
            cmbTPTurnuva.DropDownStyle = ComboBoxStyle.DropDownList; cmbTPTurnuva.Location = new Point(175, 21); cmbTPTurnuva.Size = new Size(260, 28);
            lblTPPlatform.AutoSize = true; lblTPPlatform.Font = new Font("Segoe UI", 10F); lblTPPlatform.Location = new Point(20, 72); lblTPPlatform.Text = "Platform:";
            cmbTPPlatform.DropDownStyle = ComboBoxStyle.DropDownList; cmbTPPlatform.Location = new Point(175, 69); cmbTPPlatform.Size = new Size(260, 28);
            lblTPIzleyiciSayisi.AutoSize = true; lblTPIzleyiciSayisi.Font = new Font("Segoe UI", 10F); lblTPIzleyiciSayisi.Location = new Point(20, 120); lblTPIzleyiciSayisi.Text = "Izleyici Sayisi:";
            txtTPIzleyiciSayisi.Font = new Font("Segoe UI", 10F); txtTPIzleyiciSayisi.Location = new Point(175, 117); txtTPIzleyiciSayisi.Size = new Size(260, 29);
            lblTPYayinDili.AutoSize = true; lblTPYayinDili.Font = new Font("Segoe UI", 10F); lblTPYayinDili.Location = new Point(20, 168); lblTPYayinDili.Text = "Yayin Dili:";
            txtTPYayinDili.Font = new Font("Segoe UI", 10F); txtTPYayinDili.Location = new Point(175, 165); txtTPYayinDili.Size = new Size(260, 29);
            pnlTurnuvaPlatform.Controls.AddRange(new Control[] { lblTPTurnuva, cmbTPTurnuva, lblTPPlatform, cmbTPPlatform, lblTPIzleyiciSayisi, txtTPIzleyiciSayisi, lblTPYayinDili, txtTPYayinDili });

            // pnlOyuncuIstatistik
            pnlOyuncuIstatistik.BorderStyle = BorderStyle.FixedSingle;
            pnlOyuncuIstatistik.Location = new Point(390, 315);
            pnlOyuncuIstatistik.Size = new Size(678, 350);
            lblIstatistikMac.AutoSize = true; lblIstatistikMac.Font = new Font("Segoe UI", 10F); lblIstatistikMac.Location = new Point(20, 18); lblIstatistikMac.Text = "Mac:";
            cmbIstatistikMac.DropDownStyle = ComboBoxStyle.DropDownList; cmbIstatistikMac.Location = new Point(170, 15); cmbIstatistikMac.Size = new Size(260, 28);
            lblIstatistikOyuncu.AutoSize = true; lblIstatistikOyuncu.Font = new Font("Segoe UI", 10F); lblIstatistikOyuncu.Location = new Point(20, 60); lblIstatistikOyuncu.Text = "Oyuncu:";
            cmbIstatistikOyuncu.DropDownStyle = ComboBoxStyle.DropDownList; cmbIstatistikOyuncu.Location = new Point(170, 57); cmbIstatistikOyuncu.Size = new Size(260, 28);
            lblSkor.AutoSize = true; lblSkor.Font = new Font("Segoe UI", 10F); lblSkor.Location = new Point(20, 102); lblSkor.Text = "Skor:";
            txtSkor.Font = new Font("Segoe UI", 10F); txtSkor.Location = new Point(170, 99); txtSkor.Size = new Size(260, 29);
            lblKill.AutoSize = true; lblKill.Font = new Font("Segoe UI", 10F); lblKill.Location = new Point(20, 144); lblKill.Text = "Kill:";
            txtKill.Font = new Font("Segoe UI", 10F); txtKill.Location = new Point(170, 141); txtKill.Size = new Size(260, 29);
            lblDeath.AutoSize = true; lblDeath.Font = new Font("Segoe UI", 10F); lblDeath.Location = new Point(20, 186); lblDeath.Text = "Death:";
            txtDeath.Font = new Font("Segoe UI", 10F); txtDeath.Location = new Point(170, 183); txtDeath.Size = new Size(260, 29);
            lblAssist.AutoSize = true; lblAssist.Font = new Font("Segoe UI", 10F); lblAssist.Location = new Point(20, 228); lblAssist.Text = "Assist:";
            txtAssist.Font = new Font("Segoe UI", 10F); txtAssist.Location = new Point(170, 225); txtAssist.Size = new Size(260, 29);
            pnlOyuncuIstatistik.Controls.AddRange(new Control[] { lblIstatistikMac, cmbIstatistikMac, lblIstatistikOyuncu, cmbIstatistikOyuncu, lblSkor, txtSkor, lblKill, txtKill, lblDeath, txtDeath, lblAssist, txtAssist });

            // Form1
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(1080, 735);
            Controls.Add(dataGridView1);
            Controls.Add(lblTablo);
            Controls.Add(cmbTablo);
            Controls.Add(lblAra);
            Controls.Add(txtAra);
            Controls.Add(btnAra);
            Controls.Add(btnListele);
            Controls.Add(btnEkle);
            Controls.Add(btnGuncelle);
            Controls.Add(btnSil);
            Controls.Add(gbFonksiyonlar);
            Controls.Add(pnlKisi);
            Controls.Add(pnlKoc);
            Controls.Add(pnlOyuncu);
            Controls.Add(pnlHakem);
            Controls.Add(pnlSpiker);
            Controls.Add(pnlIzleyici);
            Controls.Add(pnlTakim);
            Controls.Add(pnlOyun);
            Controls.Add(pnlMekan);
            Controls.Add(pnlSponsor);
            Controls.Add(pnlPlatform);
            Controls.Add(pnlTurnuva);
            Controls.Add(pnlBilet);
            Controls.Add(pnlAsama);
            Controls.Add(pnlMac);
            Controls.Add(pnlMacTakim);
            Controls.Add(pnlTakimTurnuva);
            Controls.Add(pnlTakimSponsor);
            Controls.Add(pnlTurnuvaPlatform);
            Controls.Add(pnlOyuncuIstatistik);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "E-Spor Turnuva Yonetim Sistemi";
            Load += Form1_Load;

            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudYetkiSeviyesi).EndInit();
            gbFonksiyonlar.ResumeLayout(false); gbFonksiyonlar.PerformLayout();
            pnlKisi.ResumeLayout(false); pnlKisi.PerformLayout();
            pnlTakim.ResumeLayout(false); pnlTakim.PerformLayout();
            pnlOyun.ResumeLayout(false); pnlOyun.PerformLayout();
            pnlMekan.ResumeLayout(false); pnlMekan.PerformLayout();
            pnlSponsor.ResumeLayout(false); pnlSponsor.PerformLayout();
            pnlPlatform.ResumeLayout(false); pnlPlatform.PerformLayout();
            pnlTurnuva.ResumeLayout(false); pnlTurnuva.PerformLayout();
            pnlKoc.ResumeLayout(false); pnlKoc.PerformLayout();
            pnlOyuncu.ResumeLayout(false); pnlOyuncu.PerformLayout();
            pnlHakem.ResumeLayout(false); pnlHakem.PerformLayout();
            pnlSpiker.ResumeLayout(false); pnlSpiker.PerformLayout();
            pnlIzleyici.ResumeLayout(false); pnlIzleyici.PerformLayout();
            pnlBilet.ResumeLayout(false); pnlBilet.PerformLayout();
            pnlAsama.ResumeLayout(false); pnlAsama.PerformLayout();
            pnlMac.ResumeLayout(false); pnlMac.PerformLayout();
            pnlMacTakim.ResumeLayout(false); pnlMacTakim.PerformLayout();
            pnlTakimTurnuva.ResumeLayout(false); pnlTakimTurnuva.PerformLayout();
            pnlTakimSponsor.ResumeLayout(false); pnlTakimSponsor.PerformLayout();
            pnlTurnuvaPlatform.ResumeLayout(false); pnlTurnuvaPlatform.PerformLayout();
            pnlOyuncuIstatistik.ResumeLayout(false); pnlOyuncuIstatistik.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dataGridView1;
        private Label lblTablo;
        private ComboBox cmbTablo;
        private Label lblAra;
        private TextBox txtAra;
        private Button btnAra;
        private Button btnListele;
        private Button btnEkle;
        private Button btnGuncelle;
        private Button btnSil;

        private GroupBox gbFonksiyonlar;
        private Label lblRaporTurnuva;
        private ComboBox cmbRaporTurnuva;
        private Button btnPuanDurumu;
        private Button btnBiletGeliri;
        private Label lblRaporOyuncu;
        private ComboBox cmbRaporOyuncu;
        private Button btnOyuncuKD;
        private Label lblRaporSonuc;
        private Label lblSpNot;

        private Panel pnlKisi;
        private Label lblAd;
        private TextBox txtAd;
        private Label lblSoyad;
        private TextBox txtSoyad;
        private Label lblDogum;
        private DateTimePicker dtpDogumTarihi;
        private Label lblMemleket;
        private TextBox txtMemleket;

        private Panel pnlTakim;
        private Label lblTakimAdi;
        private TextBox txtTakimAdi;
        private Label lblKurulusTarihi;
        private DateTimePicker dtpTakimKurulusu;

        private Panel pnlOyun;
        private Label lblOyunAdi;
        private TextBox txtOyunAdi;
        private Label lblOyunCikis;
        private DateTimePicker dtpOyunCikisTarihi;
        private Label lblOyunTuru;
        private TextBox txtOyunTuru;
        private Label lblGelistiriciSirket;
        private TextBox txtOyunGelistiriciSirket;

        private Panel pnlMekan;
        private Label lblMekanAdi;
        private TextBox txtMekanAdi;
        private Label lblMekanSehir;
        private TextBox txtMekanSehir;
        private Label lblEkranSayisi;
        private TextBox txtEkranSayisi;
        private Label lblKoltukSayisi;
        private TextBox txtKoltukSayisi;

        private Panel pnlSponsor;
        private Label lblFirmaAdi;
        private TextBox txtFirmaAdi;
        private Label lblSektor;
        private TextBox txtSektor;
        private Label lblButce;
        private TextBox txtButce;

        private Panel pnlPlatform;
        private Label lblPlatformAdi;
        private TextBox txtPlatformAdi;
        private Label lblPlatformUrl;
        private TextBox txtPlatformUrl;

        private Panel pnlTurnuva;
        private Label lblTurnuvaAdi;
        private TextBox txtTurnuvaAdi;
        private Label lblTurnuvaCapi;
        private ComboBox cmbTurnuvaCapi;
        private Label lblTurnuvaBaslangic;
        private DateTimePicker dtpTurnuvaBaslangic;
        private Label lblTurnuvaBitis;
        private DateTimePicker dtpTurnuvaBitis;
        private Label lblOdulHavuzu;
        private TextBox txtOdulHavuzu;
        private Label lblTurnuvaOyun;
        private ComboBox cmbTurnuvaOyun;
        private Label lblTurnuvaMekani;
        private ComboBox cmbTurnuvaMekan;

        private Panel pnlKoc;
        private Label lblKocTakim;
        private ComboBox cmbKocTakim;
        private Label lblLisansNo;
        private TextBox txtLisansNo;

        private Panel pnlOyuncu;
        private Label lblOyuncuTakim;
        private ComboBox cmbOyuncuTakim;
        private Label lblOyuncuKoc;
        private ComboBox cmbOyuncuKoc;
        private Label lblOyuncuRol;
        private TextBox txtOyuncuRol;
        private Label lblOyuncuKontrat;
        private DateTimePicker dtpOyuncuKontratBitis;

        private Panel pnlHakem;
        private Label lblHakemOyun;
        private ComboBox cmbHakemOyun;
        private Label lblYetkiSeviyesi;
        private NumericUpDown nudYetkiSeviyesi;

        private Panel pnlSpiker;
        private Label lblSpikerTurnuva;
        private ComboBox cmbSpikerTurnuva;
        private Label lblSpikerYayinDili;
        private TextBox txtSpikerYayinDili;
        private Label lblSpikerTipi;
        private TextBox txtSpikerTipi;

        private Panel pnlIzleyici;
        private Label lblIzleyiciTakim;
        private ComboBox cmbIzleyiciTakim;

        private Panel pnlBilet;
        private Label lblBiletIzleyici;
        private ComboBox cmbBiletIzleyici;
        private Label lblBiletTurnuva;
        private ComboBox cmbBiletTurnuva;
        private Label lblBiletCesidi;
        private ComboBox cmbBiletCesidi;
        private Label lblKoltukNo;
        private TextBox txtKoltukNo;
        private Label lblFiyat;
        private TextBox txtFiyat;

        private Panel pnlAsama;
        private Label lblAsamaTurnuva;
        private ComboBox cmbAsamaTurnuva;
        private Label lblAsamaNo;
        private TextBox txtAsamaNo;
        private Label lblAsamaAdi;
        private TextBox txtAsamaAdi;

        private Panel pnlMac;
        private Label lblMacTurnuva;
        private ComboBox cmbMacTurnuva;
        private Label lblMacAsama;
        private ComboBox cmbMacAsama;
        private Label lblMacTarihi;
        private DateTimePicker dtpMacTarihi;
        private Label lblMacSuresi;
        private TextBox txtMacSuresi;

        private Panel pnlMacTakim;
        private Label lblMacTakimMac;
        private ComboBox cmbMacTakimMac;
        private Label lblMacTakimTakim;
        private ComboBox cmbMacTakimTakim;
        private Label lblMacSkor;
        private TextBox txtMacSkor;
        private Label lblSonuc;
        private TextBox txtSonuc;

        private Panel pnlTakimTurnuva;
        private Label lblTTTakim;
        private ComboBox cmbTTTakim;
        private Label lblTTTurnuva;
        private ComboBox cmbTTTurnuva;
        private Label lblTTKatilim;
        private DateTimePicker dtpTTKatilim;
        private Label lblTTSiralama;
        private TextBox txtTTSiralama;

        private Panel pnlTakimSponsor;
        private Label lblTSTakim;
        private ComboBox cmbTSTakim;
        private Label lblTSSponsor;
        private ComboBox cmbTSSponsor;
        private Label lblTSBaslangic;
        private DateTimePicker dtpTSBaslangic;
        private Label lblTSBitis;
        private DateTimePicker dtpTSBitis;
        private Label lblTSTutar;
        private TextBox txtTSTutar;

        private Panel pnlTurnuvaPlatform;
        private Label lblTPTurnuva;
        private ComboBox cmbTPTurnuva;
        private Label lblTPPlatform;
        private ComboBox cmbTPPlatform;
        private Label lblTPIzleyiciSayisi;
        private TextBox txtTPIzleyiciSayisi;
        private Label lblTPYayinDili;
        private TextBox txtTPYayinDili;

        private Panel pnlOyuncuIstatistik;
        private Label lblIstatistikMac;
        private ComboBox cmbIstatistikMac;
        private Label lblIstatistikOyuncu;
        private ComboBox cmbIstatistikOyuncu;
        private Label lblSkor;
        private TextBox txtSkor;
        private Label lblKill;
        private TextBox txtKill;
        private Label lblDeath;
        private TextBox txtDeath;
        private Label lblAssist;
        private TextBox txtAssist;
    }
}
