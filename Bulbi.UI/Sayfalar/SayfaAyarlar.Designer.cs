namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaAyarlar.cs dosyasında yazılıdır.
partial class SayfaAyarlar
{
    /// <summary>Zamanlayıcı gibi görünmeyen bileşenlerin listesi.</summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>Ekran kapanınca kullandığı kaynakları bırakır.</summary>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>Ekrandaki kontrolleri oluşturur ve yerleştirir.</summary>
    private void InitializeComponent()
    {
        akisSekme = new FlowLayoutPanel();
        btnGenel = new Kontroller.ModernButon();
        btnGorunum = new Kontroller.ModernButon();
        btnYonetim = new Kontroller.ModernButon();
        btnGuvenlik = new Kontroller.ModernButon();
        btnHakkinda = new Kontroller.ModernButon();
        lblYetki = new Kontroller.BilgiKutusu();
        kartGenel = new Kontroller.Kart();
        tabloGenel = new TableLayoutPanel();
        txtKurum = new Kontroller.ModernMetinKutusu();
        txtKurumTelefon = new Kontroller.ModernMetinKutusu();
        txtAdres = new Kontroller.ModernMetinKutusu();
        txtGorevli = new Kontroller.ModernMetinKutusu();
        lblLogo = new Kontroller.Etiket();
        kutuLogo = new Kontroller.FotografKutusu();
        btnLogoKaldir = new Kontroller.ModernButon();
        btnGenelKaydet = new Kontroller.ModernButon();
        kartGorunum = new Kontroller.Kart();
        akisGorunum = new FlowLayoutPanel();
        lblTema = new Kontroller.Etiket();
        akisTema = new FlowLayoutPanel();
        secAcik = new Kontroller.SecimKarti();
        secKoyu = new Kontroller.SecimKarti();
        secSistem = new Kontroller.SecimKarti();
        lblVurgu = new Kontroller.Etiket();
        secVurgu = new Kontroller.RenkSecici();
        lblDiger = new Kontroller.Etiket();
        anahtarAnimasyon = new Kontroller.AnahtarDugme();
        anahtarKart = new Kontroller.AnahtarDugme();
        kartYonetim = new Kontroller.Kart();
        pnlSure = new Kontroller.RenkliPanel();
        tabloSure = new TableLayoutPanel();
        btnSureKaydet = new Kontroller.ModernButon();
        txtIlkUyari = new Kontroller.ModernMetinKutusu();
        txtIkinciUyari = new Kontroller.ModernMetinKutusu();
        txtSaklama = new Kontroller.ModernMetinKutusu();
        tabloYonetim = new TableLayoutPanel();
        btnKategoriEkle = new Kontroller.ModernButon();
        btnKonumEkle = new Kontroller.ModernButon();
        btnDolapEkle = new Kontroller.ModernButon();
        tabloKategori = new Kontroller.ModernTablo();
        tabloKonum = new Kontroller.ModernTablo();
        tabloDolap = new Kontroller.ModernTablo();
        kartGuvenlik = new Kontroller.Kart();
        tabloGuvenlik = new TableLayoutPanel();
        lblSifre = new Kontroller.Etiket();
        lblKilit = new Kontroller.Etiket();
        txtEskiSifre = new Kontroller.ModernMetinKutusu();
        txtYeniSifre = new Kontroller.ModernMetinKutusu();
        txtYeniSifreTekrar = new Kontroller.ModernMetinKutusu();
        btnSifreDegistir = new Kontroller.ModernButon();
        lstKilitSuresi = new Kontroller.ModernAcilirListe();
        anahtarMaske = new Kontroller.AnahtarDugme();
        btnGuvenlikKaydet = new Kontroller.ModernButon();
        btnKilitle = new Kontroller.ModernButon();
        kartHakkinda = new Kontroller.Kart();
        kutuBulbi = new Kontroller.LogoKutusu();
        pnlHakkindaBosluk = new Kontroller.RenkliPanel();
        lblUygulama = new Kontroller.Etiket();
        lblTanim = new Kontroller.Etiket();
        lstHakkinda = new Kontroller.BilgiListesi();
        akisSekme.SuspendLayout();
        kartGenel.SuspendLayout();
        tabloGenel.SuspendLayout();
        kartGorunum.SuspendLayout();
        akisGorunum.SuspendLayout();
        akisTema.SuspendLayout();
        kartYonetim.SuspendLayout();
        pnlSure.SuspendLayout();
        tabloSure.SuspendLayout();
        tabloYonetim.SuspendLayout();
        kartGuvenlik.SuspendLayout();
        tabloGuvenlik.SuspendLayout();
        kartHakkinda.SuspendLayout();
        SuspendLayout();
        //
        // akisSekme
        //
        akisSekme.Controls.Add(btnGenel);
        akisSekme.Controls.Add(btnGorunum);
        akisSekme.Controls.Add(btnYonetim);
        akisSekme.Controls.Add(btnGuvenlik);
        akisSekme.Controls.Add(btnHakkinda);
        akisSekme.Dock = DockStyle.Top;
        akisSekme.Height = 54;
        akisSekme.WrapContents = false;
        akisSekme.Name = "akisSekme";
        akisSekme.TabIndex = 0;
        //
        // btnGenel
        //
        btnGenel.Text = "Genel";
        btnGenel.Ikon = Tema.Ikon.Kurum;
        btnGenel.Stil = Kontroller.ButonStili.Ikincil;
        btnGenel.Secili = true;
        btnGenel.Size = new Size(108, 42);
        btnGenel.Margin = new Padding(0, 0, 6, 0);
        btnGenel.Click += Sekme_Click;
        btnGenel.Name = "btnGenel";
        btnGenel.TabIndex = 1;
        //
        // btnGorunum
        //
        btnGorunum.Text = "Görünüm";
        btnGorunum.Ikon = Tema.Ikon.Palet;
        btnGorunum.Stil = Kontroller.ButonStili.Ikincil;
        btnGorunum.Size = new Size(130, 42);
        btnGorunum.Margin = new Padding(0, 0, 6, 0);
        btnGorunum.Click += Sekme_Click;
        btnGorunum.Name = "btnGorunum";
        btnGorunum.TabIndex = 2;
        //
        // btnYonetim
        //
        btnYonetim.Text = "Yönetim";
        btnYonetim.Ikon = Tema.Ikon.Ayarlar;
        btnYonetim.Stil = Kontroller.ButonStili.Ikincil;
        btnYonetim.Size = new Size(122, 42);
        btnYonetim.Margin = new Padding(0, 0, 6, 0);
        btnYonetim.Click += Sekme_Click;
        btnYonetim.Name = "btnYonetim";
        btnYonetim.TabIndex = 3;
        //
        // btnGuvenlik
        //
        btnGuvenlik.Text = "Güvenlik";
        btnGuvenlik.Ikon = Tema.Ikon.Kalkan;
        btnGuvenlik.Stil = Kontroller.ButonStili.Ikincil;
        btnGuvenlik.Size = new Size(126, 42);
        btnGuvenlik.Margin = new Padding(0, 0, 6, 0);
        btnGuvenlik.Click += Sekme_Click;
        btnGuvenlik.Name = "btnGuvenlik";
        btnGuvenlik.TabIndex = 4;
        //
        // btnHakkinda
        //
        btnHakkinda.Text = "Hakkında";
        btnHakkinda.Ikon = Tema.Ikon.Bilgi;
        btnHakkinda.Stil = Kontroller.ButonStili.Ikincil;
        btnHakkinda.Size = new Size(130, 42);
        btnHakkinda.Margin = new Padding(0, 0, 0, 0);
        btnHakkinda.Click += Sekme_Click;
        btnHakkinda.Name = "btnHakkinda";
        btnHakkinda.TabIndex = 5;
        //
        // lblYetki
        //
        lblYetki.Dock = DockStyle.Top;
        lblYetki.Height = 40;
        lblYetki.Visible = false;
        lblYetki.Text = "Bu bölümdeki bilgileri yalnızca Yönetici hesabı değiştirebilir.";
        lblYetki.Name = "lblYetki";
        lblYetki.TabIndex = 6;
        //
        // kartGenel
        //
        kartGenel.Controls.Add(tabloGenel);
        kartGenel.Dock = DockStyle.Fill;
        kartGenel.AutoScroll = true;
        kartGenel.Name = "kartGenel";
        kartGenel.TabIndex = 7;
        //
        // tabloGenel
        //
        tabloGenel.Controls.Add(txtKurum, 0, 0);
        tabloGenel.Controls.Add(txtKurumTelefon, 1, 0);
        tabloGenel.Controls.Add(txtAdres, 0, 1);
        tabloGenel.Controls.Add(txtGorevli, 1, 1);
        tabloGenel.Controls.Add(lblLogo, 0, 2);
        tabloGenel.SetColumnSpan(lblLogo, 2);
        tabloGenel.Controls.Add(kutuLogo, 0, 3);
        tabloGenel.Controls.Add(btnLogoKaldir, 1, 3);
        tabloGenel.Controls.Add(btnGenelKaydet, 0, 4);
        tabloGenel.Dock = DockStyle.Top;
        tabloGenel.AutoSize = true;
        tabloGenel.ColumnCount = 2;
        tabloGenel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloGenel.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloGenel.RowCount = 5;
        tabloGenel.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloGenel.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloGenel.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));
        tabloGenel.RowStyles.Add(new RowStyle(SizeType.Absolute, 176F));
        tabloGenel.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));
        tabloGenel.Name = "tabloGenel";
        tabloGenel.TabIndex = 8;
        //
        // txtKurum
        //
        txtKurum.Dock = DockStyle.Fill;
        txtKurum.Baslik = "Kurum adı";
        txtKurum.Zorunlu = true;
        txtKurum.Ikon = Tema.Ikon.Kurum;
        txtKurum.EnFazlaKarakter = 200;
        txtKurum.Name = "txtKurum";
        txtKurum.TabIndex = 9;
        //
        // txtKurumTelefon
        //
        txtKurumTelefon.Dock = DockStyle.Fill;
        txtKurumTelefon.Baslik = "Telefon";
        txtKurumTelefon.Ikon = Tema.Ikon.Telefon;
        txtKurumTelefon.EnFazlaKarakter = 50;
        txtKurumTelefon.Name = "txtKurumTelefon";
        txtKurumTelefon.TabIndex = 10;
        //
        // txtAdres
        //
        txtAdres.Dock = DockStyle.Fill;
        txtAdres.Baslik = "Adres";
        txtAdres.Ikon = Tema.Ikon.Konum;
        txtAdres.EnFazlaKarakter = 200;
        txtAdres.Name = "txtAdres";
        txtAdres.TabIndex = 11;
        //
        // txtGorevli
        //
        txtGorevli.Dock = DockStyle.Fill;
        txtGorevli.Baslik = "Yetkili görevli adı";
        txtGorevli.Zorunlu = true;
        txtGorevli.Ikon = Tema.Ikon.Kisi;
        txtGorevli.EnFazlaKarakter = 200;
        txtGorevli.Name = "txtGorevli";
        txtGorevli.TabIndex = 12;
        //
        // lblLogo
        //
        lblLogo.Stil = Kontroller.EtiketStili.Kalin;
        lblLogo.Text = "Kurum logosu (PDF belgelerinde görünür)";
        lblLogo.Name = "lblLogo";
        lblLogo.TabIndex = 13;
        //
        // kutuLogo
        //
        kutuLogo.Dock = DockStyle.Fill;
        kutuLogo.Margin = new Padding(0, 0, 16, 8);
        kutuLogo.BosMetin = "Logo seçmek için tıklayın";
        kutuLogo.Name = "kutuLogo";
        kutuLogo.TabIndex = 14;
        //
        // btnLogoKaldir
        //
        btnLogoKaldir.Text = "Logoyu Kaldır";
        btnLogoKaldir.Ikon = Tema.Ikon.Cop;
        btnLogoKaldir.Stil = Kontroller.ButonStili.Saydam;
        btnLogoKaldir.Size = new Size(154, 40);
        btnLogoKaldir.Click += btnLogoKaldir_Click;
        btnLogoKaldir.Name = "btnLogoKaldir";
        btnLogoKaldir.TabIndex = 15;
        //
        // btnGenelKaydet
        //
        btnGenelKaydet.Text = "Kaydet";
        btnGenelKaydet.Ikon = Tema.Ikon.Kaydet;
        btnGenelKaydet.Size = new Size(130, 42);
        btnGenelKaydet.Margin = new Padding(0, 8, 0, 0);
        btnGenelKaydet.Click += btnGenelKaydet_Click;
        btnGenelKaydet.Name = "btnGenelKaydet";
        btnGenelKaydet.TabIndex = 16;
        //
        // kartGorunum
        //
        kartGorunum.Controls.Add(akisGorunum);
        kartGorunum.Dock = DockStyle.Fill;
        kartGorunum.AutoScroll = true;
        kartGorunum.Visible = false;
        kartGorunum.Name = "kartGorunum";
        kartGorunum.TabIndex = 17;
        //
        // akisGorunum
        //
        akisGorunum.Controls.Add(lblTema);
        akisGorunum.Controls.Add(akisTema);
        akisGorunum.Controls.Add(lblVurgu);
        akisGorunum.Controls.Add(secVurgu);
        akisGorunum.Controls.Add(lblDiger);
        akisGorunum.Controls.Add(anahtarAnimasyon);
        akisGorunum.Controls.Add(anahtarKart);
        akisGorunum.Dock = DockStyle.Top;
        akisGorunum.AutoSize = true;
        akisGorunum.FlowDirection = FlowDirection.TopDown;
        akisGorunum.WrapContents = false;
        akisGorunum.Name = "akisGorunum";
        akisGorunum.TabIndex = 18;
        //
        // lblTema
        //
        lblTema.Stil = Kontroller.EtiketStili.AltBaslik;
        lblTema.Text = "Tema";
        lblTema.Margin = new Padding(0, 0, 0, 10);
        lblTema.Name = "lblTema";
        lblTema.TabIndex = 19;
        //
        // akisTema
        //
        akisTema.Controls.Add(secAcik);
        akisTema.Controls.Add(secKoyu);
        akisTema.Controls.Add(secSistem);
        akisTema.AutoSize = true;
        akisTema.WrapContents = false;
        akisTema.Margin = new Padding(0, 0, 0, 22);
        akisTema.Name = "akisTema";
        akisTema.TabIndex = 20;
        //
        // secAcik
        //
        secAcik.Text = "Açık";
        secAcik.Aciklama = "Aydınlık görünüm";
        secAcik.Ikon = Tema.Ikon.Gunes;
        secAcik.Size = new Size(228, 74);
        secAcik.Margin = new Padding(0, 0, 12, 0);
        secAcik.Click += Tema_Click;
        secAcik.Name = "secAcik";
        secAcik.TabIndex = 21;
        //
        // secKoyu
        //
        secKoyu.Text = "Koyu";
        secKoyu.Aciklama = "Gözü yormaz";
        secKoyu.Ikon = Tema.Ikon.Ay;
        secKoyu.Size = new Size(228, 74);
        secKoyu.Margin = new Padding(0, 0, 12, 0);
        secKoyu.Click += Tema_Click;
        secKoyu.Name = "secKoyu";
        secKoyu.TabIndex = 22;
        //
        // secSistem
        //
        secSistem.Text = "Sistem";
        secSistem.Aciklama = "Windows'a uyar";
        secSistem.Ikon = Tema.Ikon.Bilgisayar;
        secSistem.Size = new Size(228, 74);
        secSistem.Margin = new Padding(0, 0, 0, 0);
        secSistem.Click += Tema_Click;
        secSistem.Name = "secSistem";
        secSistem.TabIndex = 23;
        //
        // lblVurgu
        //
        lblVurgu.Stil = Kontroller.EtiketStili.AltBaslik;
        lblVurgu.Text = "Vurgu rengi";
        lblVurgu.Margin = new Padding(0, 0, 0, 8);
        lblVurgu.Name = "lblVurgu";
        lblVurgu.TabIndex = 24;
        //
        // secVurgu
        //
        secVurgu.Margin = new Padding(0, 0, 0, 20);
        secVurgu.RenkSecildi += secVurgu_RenkSecildi;
        secVurgu.Name = "secVurgu";
        secVurgu.TabIndex = 25;
        //
        // lblDiger
        //
        lblDiger.Stil = Kontroller.EtiketStili.AltBaslik;
        lblDiger.Text = "Diğer";
        lblDiger.Margin = new Padding(0, 0, 0, 8);
        lblDiger.Name = "lblDiger";
        lblDiger.TabIndex = 26;
        //
        // anahtarAnimasyon
        //
        anahtarAnimasyon.Text = "Animasyonları göster";
        anahtarAnimasyon.Size = new Size(420, 34);
        anahtarAnimasyon.Click += Tercih_Click;
        anahtarAnimasyon.Name = "anahtarAnimasyon";
        anahtarAnimasyon.TabIndex = 27;
        //
        // anahtarKart
        //
        anahtarKart.Text = "Eşyalar sayfası kart görünümüyle açılsın";
        anahtarKart.Size = new Size(420, 34);
        anahtarKart.Click += Tercih_Click;
        anahtarKart.Name = "anahtarKart";
        anahtarKart.TabIndex = 28;
        //
        // kartYonetim
        //
        kartYonetim.Controls.Add(tabloYonetim);
        kartYonetim.Controls.Add(pnlSure);
        kartYonetim.Dock = DockStyle.Fill;
        kartYonetim.Visible = false;
        kartYonetim.Name = "kartYonetim";
        kartYonetim.TabIndex = 29;
        //
        // pnlSure
        //
        pnlSure.Controls.Add(tabloSure);
        pnlSure.Dock = DockStyle.Bottom;
        pnlSure.Height = 96;
        pnlSure.Padding = new Padding(0, 8, 0, 0);
        pnlSure.Name = "pnlSure";
        pnlSure.TabIndex = 30;
        //
        // tabloSure
        //
        tabloSure.Controls.Add(btnSureKaydet, 3, 0);
        tabloSure.Controls.Add(txtIlkUyari, 0, 0);
        tabloSure.Controls.Add(txtIkinciUyari, 1, 0);
        tabloSure.Controls.Add(txtSaklama, 2, 0);
        tabloSure.Dock = DockStyle.Fill;
        tabloSure.ColumnCount = 4;
        tabloSure.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tabloSure.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tabloSure.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        tabloSure.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
        tabloSure.RowCount = 1;
        tabloSure.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloSure.Name = "tabloSure";
        tabloSure.TabIndex = 31;
        //
        // btnSureKaydet
        //
        btnSureKaydet.Size = new Size(122, 42);
        btnSureKaydet.Text = "Kaydet";
        btnSureKaydet.Ikon = Tema.Ikon.Kaydet;
        btnSureKaydet.Margin = new Padding(0, 23, 0, 0);
        btnSureKaydet.Click += btnSureKaydet_Click;
        btnSureKaydet.Name = "btnSureKaydet";
        btnSureKaydet.TabIndex = 32;
        //
        // txtIlkUyari
        //
        txtIlkUyari.Dock = DockStyle.Fill;
        txtIlkUyari.Baslik = "İlk uyarı (gün)";
        txtIlkUyari.EnFazlaKarakter = 4;
        txtIlkUyari.Name = "txtIlkUyari";
        txtIlkUyari.TabIndex = 33;
        //
        // txtIkinciUyari
        //
        txtIkinciUyari.Dock = DockStyle.Fill;
        txtIkinciUyari.Baslik = "İkinci uyarı (gün)";
        txtIkinciUyari.EnFazlaKarakter = 4;
        txtIkinciUyari.Name = "txtIkinciUyari";
        txtIkinciUyari.TabIndex = 34;
        //
        // txtSaklama
        //
        txtSaklama.Dock = DockStyle.Fill;
        txtSaklama.Baslik = "Saklama süresi (gün)";
        txtSaklama.EnFazlaKarakter = 4;
        txtSaklama.Name = "txtSaklama";
        txtSaklama.TabIndex = 35;
        //
        // tabloYonetim
        //
        tabloYonetim.Controls.Add(btnKategoriEkle, 0, 0);
        tabloYonetim.Controls.Add(btnKonumEkle, 1, 0);
        tabloYonetim.Controls.Add(btnDolapEkle, 2, 0);
        tabloYonetim.Controls.Add(tabloKategori, 0, 1);
        tabloYonetim.Controls.Add(tabloKonum, 1, 1);
        tabloYonetim.Controls.Add(tabloDolap, 2, 1);
        tabloYonetim.Dock = DockStyle.Fill;
        tabloYonetim.ColumnCount = 3;
        tabloYonetim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tabloYonetim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        tabloYonetim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
        tabloYonetim.RowCount = 2;
        tabloYonetim.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tabloYonetim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloYonetim.Name = "tabloYonetim";
        tabloYonetim.TabIndex = 36;
        //
        // btnKategoriEkle
        //
        btnKategoriEkle.Text = "Kategori Ekle";
        btnKategoriEkle.Ikon = Tema.Ikon.Arti;
        btnKategoriEkle.Stil = Kontroller.ButonStili.Ikincil;
        btnKategoriEkle.Size = new Size(154, 38);
        btnKategoriEkle.Click += btnKategoriEkle_Click;
        btnKategoriEkle.Name = "btnKategoriEkle";
        btnKategoriEkle.TabIndex = 37;
        //
        // btnKonumEkle
        //
        btnKonumEkle.Text = "Konum Ekle";
        btnKonumEkle.Ikon = Tema.Ikon.Arti;
        btnKonumEkle.Stil = Kontroller.ButonStili.Ikincil;
        btnKonumEkle.Size = new Size(142, 38);
        btnKonumEkle.Click += btnKonumEkle_Click;
        btnKonumEkle.Name = "btnKonumEkle";
        btnKonumEkle.TabIndex = 38;
        //
        // btnDolapEkle
        //
        btnDolapEkle.Text = "Dolap Ekle";
        btnDolapEkle.Ikon = Tema.Ikon.Arti;
        btnDolapEkle.Stil = Kontroller.ButonStili.Ikincil;
        btnDolapEkle.Size = new Size(134, 38);
        btnDolapEkle.Click += btnDolapEkle_Click;
        btnDolapEkle.Name = "btnDolapEkle";
        btnDolapEkle.TabIndex = 39;
        //
        // tabloKategori
        //
        tabloKategori.Dock = DockStyle.Fill;
        tabloKategori.Margin = new Padding(0, 0, 14, 0);
        tabloKategori.Name = "tabloKategori";
        tabloKategori.TabIndex = 40;
        //
        // tabloKonum
        //
        tabloKonum.Dock = DockStyle.Fill;
        tabloKonum.Margin = new Padding(0, 0, 14, 0);
        tabloKonum.Name = "tabloKonum";
        tabloKonum.TabIndex = 41;
        //
        // tabloDolap
        //
        tabloDolap.Dock = DockStyle.Fill;
        tabloDolap.Margin = new Padding(0, 0, 0, 0);
        tabloDolap.Name = "tabloDolap";
        tabloDolap.TabIndex = 42;
        //
        // kartGuvenlik
        //
        kartGuvenlik.Controls.Add(tabloGuvenlik);
        kartGuvenlik.Dock = DockStyle.Fill;
        kartGuvenlik.AutoScroll = true;
        kartGuvenlik.Visible = false;
        kartGuvenlik.Name = "kartGuvenlik";
        kartGuvenlik.TabIndex = 43;
        //
        // tabloGuvenlik
        //
        tabloGuvenlik.Controls.Add(lblSifre, 0, 0);
        tabloGuvenlik.Controls.Add(lblKilit, 1, 0);
        tabloGuvenlik.Controls.Add(txtEskiSifre, 0, 1);
        tabloGuvenlik.Controls.Add(txtYeniSifre, 0, 2);
        tabloGuvenlik.Controls.Add(txtYeniSifreTekrar, 0, 3);
        tabloGuvenlik.Controls.Add(btnSifreDegistir, 0, 4);
        tabloGuvenlik.Controls.Add(lstKilitSuresi, 1, 1);
        tabloGuvenlik.Controls.Add(anahtarMaske, 1, 2);
        tabloGuvenlik.Controls.Add(btnGuvenlikKaydet, 1, 3);
        tabloGuvenlik.Controls.Add(btnKilitle, 1, 4);
        tabloGuvenlik.Dock = DockStyle.Top;
        tabloGuvenlik.AutoSize = true;
        tabloGuvenlik.ColumnCount = 2;
        tabloGuvenlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloGuvenlik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloGuvenlik.RowCount = 5;
        tabloGuvenlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        tabloGuvenlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloGuvenlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloGuvenlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloGuvenlik.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
        tabloGuvenlik.Name = "tabloGuvenlik";
        tabloGuvenlik.TabIndex = 44;
        //
        // lblSifre
        //
        lblSifre.Stil = Kontroller.EtiketStili.AltBaslik;
        lblSifre.Text = "Şifre değiştir";
        lblSifre.Name = "lblSifre";
        lblSifre.TabIndex = 45;
        //
        // lblKilit
        //
        lblKilit.Stil = Kontroller.EtiketStili.AltBaslik;
        lblKilit.Text = "Kilit ve gizlilik";
        lblKilit.Name = "lblKilit";
        lblKilit.TabIndex = 46;
        //
        // txtEskiSifre
        //
        txtEskiSifre.Dock = DockStyle.Fill;
        txtEskiSifre.Baslik = "Şu anki şifre";
        txtEskiSifre.Sifre = true;
        txtEskiSifre.EnFazlaKarakter = 100;
        txtEskiSifre.Name = "txtEskiSifre";
        txtEskiSifre.TabIndex = 47;
        //
        // txtYeniSifre
        //
        txtYeniSifre.Dock = DockStyle.Fill;
        txtYeniSifre.Baslik = "Yeni şifre";
        txtYeniSifre.Sifre = true;
        txtYeniSifre.EnFazlaKarakter = 100;
        txtYeniSifre.Name = "txtYeniSifre";
        txtYeniSifre.TabIndex = 48;
        //
        // txtYeniSifreTekrar
        //
        txtYeniSifreTekrar.Dock = DockStyle.Fill;
        txtYeniSifreTekrar.Baslik = "Yeni şifre (tekrar)";
        txtYeniSifreTekrar.Sifre = true;
        txtYeniSifreTekrar.EnFazlaKarakter = 100;
        txtYeniSifreTekrar.Name = "txtYeniSifreTekrar";
        txtYeniSifreTekrar.TabIndex = 49;
        //
        // btnSifreDegistir
        //
        btnSifreDegistir.Text = "Şifreyi Değiştir";
        btnSifreDegistir.Ikon = Tema.Ikon.Kilit;
        btnSifreDegistir.Size = new Size(172, 42);
        btnSifreDegistir.Click += btnSifreDegistir_Click;
        btnSifreDegistir.Name = "btnSifreDegistir";
        btnSifreDegistir.TabIndex = 50;
        //
        // lstKilitSuresi
        //
        lstKilitSuresi.Dock = DockStyle.Fill;
        lstKilitSuresi.Baslik = "Hareketsizlikte otomatik kilit";
        lstKilitSuresi.Name = "lstKilitSuresi";
        lstKilitSuresi.TabIndex = 51;
        //
        // anahtarMaske
        //
        anahtarMaske.Anchor = AnchorStyles.Left;
        anahtarMaske.Text = "Kimlik ve telefonu maskele";
        anahtarMaske.Size = new Size(360, 34);
        anahtarMaske.Name = "anahtarMaske";
        anahtarMaske.TabIndex = 52;
        //
        // btnGuvenlikKaydet
        //
        btnGuvenlikKaydet.Anchor = AnchorStyles.Left;
        btnGuvenlikKaydet.Text = "Kaydet";
        btnGuvenlikKaydet.Ikon = Tema.Ikon.Kaydet;
        btnGuvenlikKaydet.Stil = Kontroller.ButonStili.Ikincil;
        btnGuvenlikKaydet.Size = new Size(122, 42);
        btnGuvenlikKaydet.Click += btnGuvenlikKaydet_Click;
        btnGuvenlikKaydet.Name = "btnGuvenlikKaydet";
        btnGuvenlikKaydet.TabIndex = 53;
        //
        // btnKilitle
        //
        btnKilitle.Text = "Oturumu Şimdi Kilitle";
        btnKilitle.Ikon = Tema.Ikon.Kilit;
        btnKilitle.Stil = Kontroller.ButonStili.Ikincil;
        btnKilitle.Size = new Size(214, 42);
        btnKilitle.Click += btnKilitle_Click;
        btnKilitle.Name = "btnKilitle";
        btnKilitle.TabIndex = 54;
        //
        // kartHakkinda
        //
        kartHakkinda.Controls.Add(lstHakkinda);
        kartHakkinda.Controls.Add(lblTanim);
        kartHakkinda.Controls.Add(lblUygulama);
        kartHakkinda.Controls.Add(pnlHakkindaBosluk);
        kartHakkinda.Controls.Add(kutuBulbi);
        kartHakkinda.Dock = DockStyle.Fill;
        kartHakkinda.AutoScroll = true;
        kartHakkinda.Visible = false;
        kartHakkinda.Padding = new Padding(28, 24, 28, 20);
        kartHakkinda.Name = "kartHakkinda";
        kartHakkinda.TabIndex = 55;
        //
        // kutuBulbi
        //
        kutuBulbi.Dock = DockStyle.Top;
        kutuBulbi.Height = 150;
        kutuBulbi.Name = "kutuBulbi";
        kutuBulbi.TabIndex = 56;
        //
        // pnlHakkindaBosluk
        //
        pnlHakkindaBosluk.Dock = DockStyle.Top;
        pnlHakkindaBosluk.Height = 16;
        pnlHakkindaBosluk.Name = "pnlHakkindaBosluk";
        pnlHakkindaBosluk.TabIndex = 57;
        //
        // lblUygulama
        //
        lblUygulama.Dock = DockStyle.Top;
        lblUygulama.AutoSize = false;
        lblUygulama.Height = 34;
        lblUygulama.Stil = Kontroller.EtiketStili.AltBaslik;
        lblUygulama.Text = "BULBİ - Kayıp Eşya Yönetim Sistemi";
        lblUygulama.Name = "lblUygulama";
        lblUygulama.TabIndex = 58;
        //
        // lblTanim
        //
        lblTanim.Dock = DockStyle.Top;
        lblTanim.AutoSize = false;
        lblTanim.Height = 70;
        lblTanim.Text = "Üniversite yerleşkesindeki danışma ve güvenlik biriminin bulunan eşyaları kaydetmesi, sahipleriyle eşleştirmesi ve güvenle teslim etmesi için hazırlanmış bir masaüstü programıdır.";
        lblTanim.Name = "lblTanim";
        lblTanim.TabIndex = 59;
        //
        // lstHakkinda
        //
        lstHakkinda.Dock = DockStyle.Top;
        lstHakkinda.Sutun = 2;
        lstHakkinda.Name = "lstHakkinda";
        lstHakkinda.TabIndex = 60;
        //
        // SayfaAyarlar — beş sekmeli ayarlar
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(kartHakkinda);
        Controls.Add(kartGuvenlik);
        Controls.Add(kartYonetim);
        Controls.Add(kartGorunum);
        Controls.Add(kartGenel);
        Controls.Add(lblYetki);
        Controls.Add(akisSekme);
        Name = "SayfaAyarlar";
        kartHakkinda.ResumeLayout(false);
        kartHakkinda.PerformLayout();
        tabloGuvenlik.ResumeLayout(false);
        tabloGuvenlik.PerformLayout();
        kartGuvenlik.ResumeLayout(false);
        kartGuvenlik.PerformLayout();
        tabloYonetim.ResumeLayout(false);
        tabloYonetim.PerformLayout();
        tabloSure.ResumeLayout(false);
        tabloSure.PerformLayout();
        pnlSure.ResumeLayout(false);
        pnlSure.PerformLayout();
        kartYonetim.ResumeLayout(false);
        kartYonetim.PerformLayout();
        akisTema.ResumeLayout(false);
        akisTema.PerformLayout();
        akisGorunum.ResumeLayout(false);
        akisGorunum.PerformLayout();
        kartGorunum.ResumeLayout(false);
        kartGorunum.PerformLayout();
        tabloGenel.ResumeLayout(false);
        tabloGenel.PerformLayout();
        kartGenel.ResumeLayout(false);
        kartGenel.PerformLayout();
        akisSekme.ResumeLayout(false);
        akisSekme.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private FlowLayoutPanel akisSekme;
    private Kontroller.ModernButon btnGenel;
    private Kontroller.ModernButon btnGorunum;
    private Kontroller.ModernButon btnYonetim;
    private Kontroller.ModernButon btnGuvenlik;
    private Kontroller.ModernButon btnHakkinda;
    private Kontroller.BilgiKutusu lblYetki;
    private Kontroller.Kart kartGenel;
    private TableLayoutPanel tabloGenel;
    private Kontroller.ModernMetinKutusu txtKurum;
    private Kontroller.ModernMetinKutusu txtKurumTelefon;
    private Kontroller.ModernMetinKutusu txtAdres;
    private Kontroller.ModernMetinKutusu txtGorevli;
    private Kontroller.Etiket lblLogo;
    private Kontroller.FotografKutusu kutuLogo;
    private Kontroller.ModernButon btnLogoKaldir;
    private Kontroller.ModernButon btnGenelKaydet;
    private Kontroller.Kart kartGorunum;
    private FlowLayoutPanel akisGorunum;
    private Kontroller.Etiket lblTema;
    private FlowLayoutPanel akisTema;
    private Kontroller.SecimKarti secAcik;
    private Kontroller.SecimKarti secKoyu;
    private Kontroller.SecimKarti secSistem;
    private Kontroller.Etiket lblVurgu;
    private Kontroller.RenkSecici secVurgu;
    private Kontroller.Etiket lblDiger;
    private Kontroller.AnahtarDugme anahtarAnimasyon;
    private Kontroller.AnahtarDugme anahtarKart;
    private Kontroller.Kart kartYonetim;
    private Kontroller.RenkliPanel pnlSure;
    private TableLayoutPanel tabloSure;
    private Kontroller.ModernButon btnSureKaydet;
    private Kontroller.ModernMetinKutusu txtIlkUyari;
    private Kontroller.ModernMetinKutusu txtIkinciUyari;
    private Kontroller.ModernMetinKutusu txtSaklama;
    private TableLayoutPanel tabloYonetim;
    private Kontroller.ModernButon btnKategoriEkle;
    private Kontroller.ModernButon btnKonumEkle;
    private Kontroller.ModernButon btnDolapEkle;
    private Kontroller.ModernTablo tabloKategori;
    private Kontroller.ModernTablo tabloKonum;
    private Kontroller.ModernTablo tabloDolap;
    private Kontroller.Kart kartGuvenlik;
    private TableLayoutPanel tabloGuvenlik;
    private Kontroller.Etiket lblSifre;
    private Kontroller.Etiket lblKilit;
    private Kontroller.ModernMetinKutusu txtEskiSifre;
    private Kontroller.ModernMetinKutusu txtYeniSifre;
    private Kontroller.ModernMetinKutusu txtYeniSifreTekrar;
    private Kontroller.ModernButon btnSifreDegistir;
    private Kontroller.ModernAcilirListe lstKilitSuresi;
    private Kontroller.AnahtarDugme anahtarMaske;
    private Kontroller.ModernButon btnGuvenlikKaydet;
    private Kontroller.ModernButon btnKilitle;
    private Kontroller.Kart kartHakkinda;
    private Kontroller.LogoKutusu kutuBulbi;
    private Kontroller.RenkliPanel pnlHakkindaBosluk;
    private Kontroller.Etiket lblUygulama;
    private Kontroller.Etiket lblTanim;
    private Kontroller.BilgiListesi lstHakkinda;
}
