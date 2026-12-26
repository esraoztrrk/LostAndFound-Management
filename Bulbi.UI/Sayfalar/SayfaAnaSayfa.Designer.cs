namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaAnaSayfa.cs dosyasında yazılıdır.
partial class SayfaAnaSayfa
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
        pnlKaydir = new Kontroller.RenkliPanel();
        tabloSayfa = new TableLayoutPanel();
        pnlKarsilama = new Kontroller.KarsilamaPaneli();
        tabloKartlar = new TableLayoutPanel();
        krtToplam = new Kontroller.IstatistikKarti();
        krtBekleyen = new Kontroller.IstatistikKarti();
        krtTeslimEdilen = new Kontroller.IstatistikKarti();
        krtDegerli = new Kontroller.IstatistikKarti();
        tabloIslem = new TableLayoutPanel();
        krtEkle = new Kontroller.IslemKarti();
        krtKayip = new Kontroller.IslemKarti();
        krtTeslim = new Kontroller.IslemKarti();
        tabloOranlar = new TableLayoutPanel();
        kartDurum = new Kontroller.Kart();
        lblDurum = new Kontroller.Etiket();
        grfDurum = new Kontroller.YatayCubuklar();
        kartBasari = new Kontroller.Kart();
        grfBasari = new Kontroller.IlerlemeHalkasi();
        tabloListe1 = new TableLayoutPanel();
        kartSonEklenen = new Kontroller.Kart();
        lblSonEklenen = new Kontroller.Etiket();
        lstSonEklenen = new Kontroller.KayitListesi();
        kartEslesme = new Kontroller.Kart();
        lblEslesme = new Kontroller.Etiket();
        lstEslesme = new Kontroller.KayitListesi();
        tabloListe2 = new TableLayoutPanel();
        kartSonTeslim = new Kontroller.Kart();
        lblSonTeslim = new Kontroller.Etiket();
        lstSonTeslim = new Kontroller.KayitListesi();
        kartUzun = new Kontroller.Kart();
        lblUzun = new Kontroller.Etiket();
        lstUzun = new Kontroller.KayitListesi();
        pnlKaydir.SuspendLayout();
        tabloSayfa.SuspendLayout();
        tabloKartlar.SuspendLayout();
        tabloIslem.SuspendLayout();
        tabloOranlar.SuspendLayout();
        kartDurum.SuspendLayout();
        kartBasari.SuspendLayout();
        tabloListe1.SuspendLayout();
        kartSonEklenen.SuspendLayout();
        kartEslesme.SuspendLayout();
        tabloListe2.SuspendLayout();
        kartSonTeslim.SuspendLayout();
        kartUzun.SuspendLayout();
        SuspendLayout();
        //
        // pnlKaydir
        //
        pnlKaydir.Controls.Add(tabloSayfa);
        pnlKaydir.Dock = DockStyle.Fill;
        pnlKaydir.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlKaydir.AutoScroll = true;
        pnlKaydir.Name = "pnlKaydir";
        pnlKaydir.TabIndex = 0;
        //
        // tabloSayfa
        //
        tabloSayfa.Controls.Add(pnlKarsilama, 0, 0);
        tabloSayfa.Controls.Add(tabloKartlar, 0, 1);
        tabloSayfa.Controls.Add(tabloIslem, 0, 2);
        tabloSayfa.Controls.Add(tabloOranlar, 0, 3);
        tabloSayfa.Controls.Add(tabloListe1, 0, 4);
        tabloSayfa.Controls.Add(tabloListe2, 0, 5);
        tabloSayfa.Dock = DockStyle.Top;
        tabloSayfa.AutoSize = true;
        tabloSayfa.ColumnCount = 1;
        tabloSayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabloSayfa.RowCount = 6;
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 156F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 128F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 118F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 172F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 360F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 360F));
        tabloSayfa.Name = "tabloSayfa";
        tabloSayfa.TabIndex = 1;
        //
        // pnlKarsilama
        //
        pnlKarsilama.Dock = DockStyle.Fill;
        pnlKarsilama.Margin = new Padding(0, 0, 16, 16);
        pnlKarsilama.Name = "pnlKarsilama";
        pnlKarsilama.TabIndex = 2;
        //
        // tabloKartlar
        //
        tabloKartlar.Controls.Add(krtToplam, 0, 0);
        tabloKartlar.Controls.Add(krtBekleyen, 1, 0);
        tabloKartlar.Controls.Add(krtTeslimEdilen, 2, 0);
        tabloKartlar.Controls.Add(krtDegerli, 3, 0);
        tabloKartlar.Dock = DockStyle.Fill;
        tabloKartlar.ColumnCount = 4;
        tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tabloKartlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        tabloKartlar.RowCount = 1;
        tabloKartlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloKartlar.Margin = new Padding(0, 0, 0, 0);
        tabloKartlar.Name = "tabloKartlar";
        tabloKartlar.TabIndex = 3;
        //
        // krtToplam
        //
        krtToplam.Dock = DockStyle.Fill;
        krtToplam.Margin = new Padding(0, 0, 16, 14);
        krtToplam.Click += krtToplam_Click;
        krtToplam.Name = "krtToplam";
        krtToplam.TabIndex = 4;
        //
        // krtBekleyen
        //
        krtBekleyen.Dock = DockStyle.Fill;
        krtBekleyen.Margin = new Padding(0, 0, 16, 14);
        krtBekleyen.Click += krtBekleyen_Click;
        krtBekleyen.Name = "krtBekleyen";
        krtBekleyen.TabIndex = 5;
        //
        // krtTeslimEdilen
        //
        krtTeslimEdilen.Dock = DockStyle.Fill;
        krtTeslimEdilen.Margin = new Padding(0, 0, 16, 14);
        krtTeslimEdilen.Click += krtTeslimEdilen_Click;
        krtTeslimEdilen.Name = "krtTeslimEdilen";
        krtTeslimEdilen.TabIndex = 6;
        //
        // krtDegerli
        //
        krtDegerli.Dock = DockStyle.Fill;
        krtDegerli.Margin = new Padding(0, 0, 16, 14);
        krtDegerli.Click += krtDegerli_Click;
        krtDegerli.Name = "krtDegerli";
        krtDegerli.TabIndex = 7;
        //
        // tabloIslem
        //
        tabloIslem.Controls.Add(krtEkle, 0, 0);
        tabloIslem.Controls.Add(krtKayip, 1, 0);
        tabloIslem.Controls.Add(krtTeslim, 2, 0);
        tabloIslem.Dock = DockStyle.Fill;
        tabloIslem.ColumnCount = 3;
        tabloIslem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tabloIslem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tabloIslem.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        tabloIslem.RowCount = 1;
        tabloIslem.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloIslem.Margin = new Padding(0, 0, 0, 0);
        tabloIslem.Name = "tabloIslem";
        tabloIslem.TabIndex = 8;
        //
        // krtEkle
        //
        krtEkle.Dock = DockStyle.Fill;
        krtEkle.Margin = new Padding(0, 0, 16, 16);
        krtEkle.Text = "Eşya Ekle";
        krtEkle.Aciklama = "Bulunan eşyayı kaydet";
        krtEkle.Ikon = Tema.Ikon.Arti;
        krtEkle.Click += krtEkle_Click;
        krtEkle.Name = "krtEkle";
        krtEkle.TabIndex = 9;
        //
        // krtKayip
        //
        krtKayip.Dock = DockStyle.Fill;
        krtKayip.Margin = new Padding(0, 0, 16, 16);
        krtKayip.Text = "Kayıp Bildir";
        krtKayip.Aciklama = "Eşyasını arayan için";
        krtKayip.Ikon = Tema.Ikon.Kayiplar;
        krtKayip.Click += krtKayip_Click;
        krtKayip.Name = "krtKayip";
        krtKayip.TabIndex = 10;
        //
        // krtTeslim
        //
        krtTeslim.Dock = DockStyle.Fill;
        krtTeslim.Margin = new Padding(0, 0, 16, 16);
        krtTeslim.Text = "Teslim Et";
        krtTeslim.Aciklama = "Eşyayı sahibine ver";
        krtTeslim.Ikon = Tema.Ikon.Teslim;
        krtTeslim.Click += krtTeslim_Click;
        krtTeslim.Name = "krtTeslim";
        krtTeslim.TabIndex = 11;
        //
        // tabloOranlar
        //
        tabloOranlar.Controls.Add(kartDurum, 0, 0);
        tabloOranlar.Controls.Add(kartBasari, 1, 0);
        tabloOranlar.Dock = DockStyle.Fill;
        tabloOranlar.ColumnCount = 2;
        tabloOranlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloOranlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloOranlar.RowCount = 1;
        tabloOranlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloOranlar.Margin = new Padding(0, 0, 0, 0);
        tabloOranlar.Name = "tabloOranlar";
        tabloOranlar.TabIndex = 12;
        //
        // kartDurum
        //
        kartDurum.Controls.Add(grfDurum);
        kartDurum.Controls.Add(lblDurum);
        kartDurum.Dock = DockStyle.Fill;
        kartDurum.Name = "kartDurum";
        kartDurum.TabIndex = 13;
        //
        // lblDurum
        //
        lblDurum.Dock = DockStyle.Top;
        lblDurum.Height = 34;
        lblDurum.AutoSize = false;
        lblDurum.Stil = Kontroller.EtiketStili.AltBaslik;
        lblDurum.Text = "Teslim edilen ve bekleyen";
        lblDurum.Name = "lblDurum";
        lblDurum.TabIndex = 14;
        //
        // grfDurum
        //
        grfDurum.Dock = DockStyle.Fill;
        grfDurum.Name = "grfDurum";
        grfDurum.TabIndex = 15;
        //
        // kartBasari
        //
        kartBasari.Controls.Add(grfBasari);
        kartBasari.Dock = DockStyle.Fill;
        kartBasari.Name = "kartBasari";
        kartBasari.TabIndex = 16;
        //
        // grfBasari
        //
        grfBasari.Dock = DockStyle.Fill;
        grfBasari.Name = "grfBasari";
        grfBasari.TabIndex = 17;
        //
        // tabloListe1
        //
        tabloListe1.Controls.Add(kartSonEklenen, 0, 0);
        tabloListe1.Controls.Add(kartEslesme, 1, 0);
        tabloListe1.Dock = DockStyle.Fill;
        tabloListe1.ColumnCount = 2;
        tabloListe1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloListe1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloListe1.RowCount = 1;
        tabloListe1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloListe1.Margin = new Padding(0, 0, 0, 0);
        tabloListe1.Name = "tabloListe1";
        tabloListe1.TabIndex = 18;
        //
        // kartSonEklenen
        //
        kartSonEklenen.Controls.Add(lstSonEklenen);
        kartSonEklenen.Controls.Add(lblSonEklenen);
        kartSonEklenen.Dock = DockStyle.Fill;
        kartSonEklenen.Name = "kartSonEklenen";
        kartSonEklenen.TabIndex = 19;
        //
        // lblSonEklenen
        //
        lblSonEklenen.Dock = DockStyle.Top;
        lblSonEklenen.Height = 38;
        lblSonEklenen.AutoSize = false;
        lblSonEklenen.Stil = Kontroller.EtiketStili.AltBaslik;
        lblSonEklenen.Text = "Son eklenen eşyalar";
        lblSonEklenen.Name = "lblSonEklenen";
        lblSonEklenen.TabIndex = 20;
        //
        // lstSonEklenen
        //
        lstSonEklenen.Dock = DockStyle.Top;
        lstSonEklenen.SatirTiklandi += EsyaSatiri_Tiklandi;
        lstSonEklenen.Name = "lstSonEklenen";
        lstSonEklenen.TabIndex = 21;
        //
        // kartEslesme
        //
        kartEslesme.Controls.Add(lstEslesme);
        kartEslesme.Controls.Add(lblEslesme);
        kartEslesme.Dock = DockStyle.Fill;
        kartEslesme.Name = "kartEslesme";
        kartEslesme.TabIndex = 22;
        //
        // lblEslesme
        //
        lblEslesme.Dock = DockStyle.Top;
        lblEslesme.Height = 38;
        lblEslesme.AutoSize = false;
        lblEslesme.Stil = Kontroller.EtiketStili.AltBaslik;
        lblEslesme.Text = "Olası eşleşmeler";
        lblEslesme.Name = "lblEslesme";
        lblEslesme.TabIndex = 23;
        //
        // lstEslesme
        //
        lstEslesme.Dock = DockStyle.Top;
        lstEslesme.SatirTiklandi += lstEslesme_SatirTiklandi;
        lstEslesme.Name = "lstEslesme";
        lstEslesme.TabIndex = 24;
        //
        // tabloListe2
        //
        tabloListe2.Controls.Add(kartSonTeslim, 0, 0);
        tabloListe2.Controls.Add(kartUzun, 1, 0);
        tabloListe2.Dock = DockStyle.Fill;
        tabloListe2.ColumnCount = 2;
        tabloListe2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloListe2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloListe2.RowCount = 1;
        tabloListe2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloListe2.Margin = new Padding(0, 0, 0, 0);
        tabloListe2.Name = "tabloListe2";
        tabloListe2.TabIndex = 25;
        //
        // kartSonTeslim
        //
        kartSonTeslim.Controls.Add(lstSonTeslim);
        kartSonTeslim.Controls.Add(lblSonTeslim);
        kartSonTeslim.Dock = DockStyle.Fill;
        kartSonTeslim.Name = "kartSonTeslim";
        kartSonTeslim.TabIndex = 26;
        //
        // lblSonTeslim
        //
        lblSonTeslim.Dock = DockStyle.Top;
        lblSonTeslim.Height = 38;
        lblSonTeslim.AutoSize = false;
        lblSonTeslim.Stil = Kontroller.EtiketStili.AltBaslik;
        lblSonTeslim.Text = "Son teslim edilenler";
        lblSonTeslim.Name = "lblSonTeslim";
        lblSonTeslim.TabIndex = 27;
        //
        // lstSonTeslim
        //
        lstSonTeslim.Dock = DockStyle.Top;
        lstSonTeslim.SatirTiklandi += EsyaSatiri_Tiklandi;
        lstSonTeslim.Name = "lstSonTeslim";
        lstSonTeslim.TabIndex = 28;
        //
        // kartUzun
        //
        kartUzun.Controls.Add(lstUzun);
        kartUzun.Controls.Add(lblUzun);
        kartUzun.Dock = DockStyle.Fill;
        kartUzun.Name = "kartUzun";
        kartUzun.TabIndex = 29;
        //
        // lblUzun
        //
        lblUzun.Dock = DockStyle.Top;
        lblUzun.Height = 38;
        lblUzun.AutoSize = false;
        lblUzun.Stil = Kontroller.EtiketStili.AltBaslik;
        lblUzun.Text = "Uzun süredir bekleyenler";
        lblUzun.Name = "lblUzun";
        lblUzun.TabIndex = 30;
        //
        // lstUzun
        //
        lstUzun.Dock = DockStyle.Top;
        lstUzun.SatirTiklandi += EsyaSatiri_Tiklandi;
        lstUzun.Name = "lstUzun";
        lstUzun.TabIndex = 31;
        //
        // SayfaAnaSayfa — karşılama, sayı kartları, hızlı işlemler ve özet listeler
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 8, 0);
        Controls.Add(pnlKaydir);
        Name = "SayfaAnaSayfa";
        kartUzun.ResumeLayout(false);
        kartUzun.PerformLayout();
        kartSonTeslim.ResumeLayout(false);
        kartSonTeslim.PerformLayout();
        tabloListe2.ResumeLayout(false);
        tabloListe2.PerformLayout();
        kartEslesme.ResumeLayout(false);
        kartEslesme.PerformLayout();
        kartSonEklenen.ResumeLayout(false);
        kartSonEklenen.PerformLayout();
        tabloListe1.ResumeLayout(false);
        tabloListe1.PerformLayout();
        kartBasari.ResumeLayout(false);
        kartBasari.PerformLayout();
        kartDurum.ResumeLayout(false);
        kartDurum.PerformLayout();
        tabloOranlar.ResumeLayout(false);
        tabloOranlar.PerformLayout();
        tabloIslem.ResumeLayout(false);
        tabloIslem.PerformLayout();
        tabloKartlar.ResumeLayout(false);
        tabloKartlar.PerformLayout();
        tabloSayfa.ResumeLayout(false);
        tabloSayfa.PerformLayout();
        pnlKaydir.ResumeLayout(false);
        pnlKaydir.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlKaydir;
    private TableLayoutPanel tabloSayfa;
    private Kontroller.KarsilamaPaneli pnlKarsilama;
    private TableLayoutPanel tabloKartlar;
    private Kontroller.IstatistikKarti krtToplam;
    private Kontroller.IstatistikKarti krtBekleyen;
    private Kontroller.IstatistikKarti krtTeslimEdilen;
    private Kontroller.IstatistikKarti krtDegerli;
    private TableLayoutPanel tabloIslem;
    private Kontroller.IslemKarti krtEkle;
    private Kontroller.IslemKarti krtKayip;
    private Kontroller.IslemKarti krtTeslim;
    private TableLayoutPanel tabloOranlar;
    private Kontroller.Kart kartDurum;
    private Kontroller.Etiket lblDurum;
    private Kontroller.YatayCubuklar grfDurum;
    private Kontroller.Kart kartBasari;
    private Kontroller.IlerlemeHalkasi grfBasari;
    private TableLayoutPanel tabloListe1;
    private Kontroller.Kart kartSonEklenen;
    private Kontroller.Etiket lblSonEklenen;
    private Kontroller.KayitListesi lstSonEklenen;
    private Kontroller.Kart kartEslesme;
    private Kontroller.Etiket lblEslesme;
    private Kontroller.KayitListesi lstEslesme;
    private TableLayoutPanel tabloListe2;
    private Kontroller.Kart kartSonTeslim;
    private Kontroller.Etiket lblSonTeslim;
    private Kontroller.KayitListesi lstSonTeslim;
    private Kontroller.Kart kartUzun;
    private Kontroller.Etiket lblUzun;
    private Kontroller.KayitListesi lstUzun;
}
