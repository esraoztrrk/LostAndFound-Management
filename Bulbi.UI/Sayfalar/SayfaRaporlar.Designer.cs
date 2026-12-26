namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaRaporlar.cs dosyasında yazılıdır.
partial class SayfaRaporlar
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
        pnlArac = new Kontroller.RenkliPanel();
        akisSag = new FlowLayoutPanel();
        btnExcel = new Kontroller.ModernButon();
        btnPdf = new Kontroller.ModernButon();
        akisDonem = new FlowLayoutPanel();
        btnGun = new Kontroller.ModernButon();
        btnHafta = new Kontroller.ModernButon();
        btnAy = new Kontroller.ModernButon();
        btnYil = new Kontroller.ModernButon();
        secBaslangic = new Kontroller.ModernTarihSecici();
        secBitis = new Kontroller.ModernTarihSecici();
        pnlKaydir = new Kontroller.RenkliPanel();
        tabloSayfa = new TableLayoutPanel();
        lblDonem = new Kontroller.Etiket();
        tabloKartlar = new TableLayoutPanel();
        krtBulunan = new Kontroller.IstatistikKarti();
        krtTeslim = new Kontroller.IstatistikKarti();
        krtBekleyen = new Kontroller.IstatistikKarti();
        krtDegerli = new Kontroller.IstatistikKarti();
        tabloGrafik = new TableLayoutPanel();
        kartHareket = new Kontroller.Kart();
        pnlHareketUst = new Kontroller.RenkliPanel();
        btnCizgi = new Kontroller.ModernButon();
        btnSutun = new Kontroller.ModernButon();
        lblHareket = new Kontroller.Etiket();
        grfHareket = new Kontroller.HareketGrafigi();
        kartKategori = new Kontroller.Kart();
        lblKategori = new Kontroller.Etiket();
        grfKategori = new Kontroller.HalkaGrafik();
        tabloOranlar = new TableLayoutPanel();
        kartBasari = new Kontroller.Kart();
        grfBasari = new Kontroller.IlerlemeHalkasi();
        kartDegerli = new Kontroller.Kart();
        grfDegerli = new Kontroller.IlerlemeHalkasi();
        kartDepo = new Kontroller.Kart();
        grfDepo = new Kontroller.IlerlemeHalkasi();
        tabloDagilim = new TableLayoutPanel();
        kartEnCok = new Kontroller.Kart();
        lblEnCok = new Kontroller.Etiket();
        grfEnCok = new Kontroller.YatayCubuklar();
        kartKonum = new Kontroller.Kart();
        lblKonum = new Kontroller.Etiket();
        grfKonum = new Kontroller.YatayCubuklar();
        kartUzun = new Kontroller.Kart();
        lblUzun = new Kontroller.Etiket();
        lstUzun = new Kontroller.KayitListesi();
        pnlArac.SuspendLayout();
        akisSag.SuspendLayout();
        akisDonem.SuspendLayout();
        pnlKaydir.SuspendLayout();
        tabloSayfa.SuspendLayout();
        tabloKartlar.SuspendLayout();
        tabloGrafik.SuspendLayout();
        kartHareket.SuspendLayout();
        pnlHareketUst.SuspendLayout();
        kartKategori.SuspendLayout();
        tabloOranlar.SuspendLayout();
        kartBasari.SuspendLayout();
        kartDegerli.SuspendLayout();
        kartDepo.SuspendLayout();
        tabloDagilim.SuspendLayout();
        kartEnCok.SuspendLayout();
        kartKonum.SuspendLayout();
        kartUzun.SuspendLayout();
        SuspendLayout();
        //
        // pnlArac
        //
        pnlArac.Controls.Add(akisDonem);
        pnlArac.Controls.Add(akisSag);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Height = 54;
        pnlArac.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlArac.Name = "pnlArac";
        pnlArac.TabIndex = 0;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnExcel);
        akisSag.Controls.Add(btnPdf);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 1;
        //
        // btnExcel
        //
        btnExcel.Text = "Excel";
        btnExcel.Ikon = Tema.Ikon.Excel;
        btnExcel.Stil = Kontroller.ButonStili.Ikincil;
        btnExcel.Size = new Size(98, 42);
        btnExcel.Margin = new Padding(0, 0, 6, 0);
        btnExcel.Click += btnExcel_Click;
        btnExcel.Name = "btnExcel";
        btnExcel.TabIndex = 2;
        //
        // btnPdf
        //
        btnPdf.Text = "PDF";
        btnPdf.Ikon = Tema.Ikon.Pdf;
        btnPdf.Size = new Size(92, 42);
        btnPdf.Margin = new Padding(0, 0, 16, 0);
        btnPdf.Click += btnPdf_Click;
        btnPdf.Name = "btnPdf";
        btnPdf.TabIndex = 3;
        //
        // akisDonem
        //
        akisDonem.Controls.Add(btnGun);
        akisDonem.Controls.Add(btnHafta);
        akisDonem.Controls.Add(btnAy);
        akisDonem.Controls.Add(btnYil);
        akisDonem.Controls.Add(secBaslangic);
        akisDonem.Controls.Add(secBitis);
        akisDonem.Dock = DockStyle.Fill;
        akisDonem.WrapContents = false;
        akisDonem.Name = "akisDonem";
        akisDonem.TabIndex = 4;
        //
        // btnGun
        //
        btnGun.Text = "Gün";
        btnGun.Stil = Kontroller.ButonStili.Ikincil;
        btnGun.Size = new Size(66, 42);
        btnGun.Margin = new Padding(0, 0, 4, 0);
        btnGun.Click += Donem_Click;
        btnGun.Name = "btnGun";
        btnGun.TabIndex = 5;
        //
        // btnHafta
        //
        btnHafta.Text = "Hafta";
        btnHafta.Stil = Kontroller.ButonStili.Ikincil;
        btnHafta.Size = new Size(76, 42);
        btnHafta.Margin = new Padding(0, 0, 4, 0);
        btnHafta.Click += Donem_Click;
        btnHafta.Name = "btnHafta";
        btnHafta.TabIndex = 6;
        //
        // btnAy
        //
        btnAy.Text = "Ay";
        btnAy.Stil = Kontroller.ButonStili.Ikincil;
        btnAy.Size = new Size(56, 42);
        btnAy.Margin = new Padding(0, 0, 4, 0);
        btnAy.Click += Donem_Click;
        btnAy.Name = "btnAy";
        btnAy.TabIndex = 7;
        //
        // btnYil
        //
        btnYil.Text = "Yıl";
        btnYil.Stil = Kontroller.ButonStili.Ikincil;
        btnYil.Size = new Size(56, 42);
        btnYil.Margin = new Padding(0, 0, 12, 0);
        btnYil.Click += Donem_Click;
        btnYil.Name = "btnYil";
        btnYil.TabIndex = 8;
        //
        // secBaslangic
        //
        secBaslangic.Size = new Size(146, 42);
        secBaslangic.Margin = new Padding(0, 0, 6, 0);
        secBaslangic.DegerDegisti += Tarih_Degisti;
        secBaslangic.Name = "secBaslangic";
        secBaslangic.TabIndex = 9;
        //
        // secBitis
        //
        secBitis.Size = new Size(146, 42);
        secBitis.Margin = new Padding(0, 0, 0, 0);
        secBitis.DegerDegisti += Tarih_Degisti;
        secBitis.Name = "secBitis";
        secBitis.TabIndex = 10;
        //
        // pnlKaydir
        //
        pnlKaydir.Controls.Add(tabloSayfa);
        pnlKaydir.Dock = DockStyle.Fill;
        pnlKaydir.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlKaydir.AutoScroll = true;
        pnlKaydir.Name = "pnlKaydir";
        pnlKaydir.TabIndex = 11;
        //
        // tabloSayfa
        //
        tabloSayfa.Controls.Add(lblDonem, 0, 0);
        tabloSayfa.Controls.Add(tabloKartlar, 0, 1);
        tabloSayfa.Controls.Add(tabloGrafik, 0, 2);
        tabloSayfa.Controls.Add(tabloOranlar, 0, 3);
        tabloSayfa.Controls.Add(tabloDagilim, 0, 4);
        tabloSayfa.Controls.Add(kartUzun, 0, 5);
        tabloSayfa.Dock = DockStyle.Top;
        tabloSayfa.AutoSize = true;
        tabloSayfa.ColumnCount = 1;
        tabloSayfa.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabloSayfa.RowCount = 6;
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 130F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 310F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 190F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 320F));
        tabloSayfa.RowStyles.Add(new RowStyle(SizeType.Absolute, 390F));
        tabloSayfa.Name = "tabloSayfa";
        tabloSayfa.TabIndex = 12;
        //
        // lblDonem
        //
        lblDonem.Stil = Kontroller.EtiketStili.Yardimci;
        lblDonem.Margin = new Padding(2, 2, 0, 0);
        lblDonem.Name = "lblDonem";
        lblDonem.TabIndex = 13;
        //
        // tabloKartlar
        //
        tabloKartlar.Controls.Add(krtBulunan, 0, 0);
        tabloKartlar.Controls.Add(krtTeslim, 1, 0);
        tabloKartlar.Controls.Add(krtBekleyen, 2, 0);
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
        tabloKartlar.TabIndex = 14;
        //
        // krtBulunan
        //
        krtBulunan.Dock = DockStyle.Fill;
        krtBulunan.Margin = new Padding(0, 0, 16, 14);
        krtBulunan.Click += krtBulunan_Click;
        krtBulunan.Name = "krtBulunan";
        krtBulunan.TabIndex = 15;
        //
        // krtTeslim
        //
        krtTeslim.Dock = DockStyle.Fill;
        krtTeslim.Margin = new Padding(0, 0, 16, 14);
        krtTeslim.Click += krtTeslim_Click;
        krtTeslim.Name = "krtTeslim";
        krtTeslim.TabIndex = 16;
        //
        // krtBekleyen
        //
        krtBekleyen.Dock = DockStyle.Fill;
        krtBekleyen.Margin = new Padding(0, 0, 16, 14);
        krtBekleyen.Click += krtBekleyen_Click;
        krtBekleyen.Name = "krtBekleyen";
        krtBekleyen.TabIndex = 17;
        //
        // krtDegerli
        //
        krtDegerli.Dock = DockStyle.Fill;
        krtDegerli.Margin = new Padding(0, 0, 16, 14);
        krtDegerli.Click += krtDegerli_Click;
        krtDegerli.Name = "krtDegerli";
        krtDegerli.TabIndex = 18;
        //
        // tabloGrafik
        //
        tabloGrafik.Controls.Add(kartHareket, 0, 0);
        tabloGrafik.Controls.Add(kartKategori, 1, 0);
        tabloGrafik.Dock = DockStyle.Fill;
        tabloGrafik.ColumnCount = 2;
        tabloGrafik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
        tabloGrafik.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
        tabloGrafik.RowCount = 1;
        tabloGrafik.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloGrafik.Margin = new Padding(0, 0, 0, 0);
        tabloGrafik.Name = "tabloGrafik";
        tabloGrafik.TabIndex = 19;
        //
        // kartHareket
        //
        kartHareket.Controls.Add(grfHareket);
        kartHareket.Controls.Add(pnlHareketUst);
        kartHareket.Dock = DockStyle.Fill;
        kartHareket.Name = "kartHareket";
        kartHareket.TabIndex = 20;
        //
        // pnlHareketUst
        //
        pnlHareketUst.Controls.Add(lblHareket);
        pnlHareketUst.Controls.Add(btnSutun);
        pnlHareketUst.Controls.Add(btnCizgi);
        pnlHareketUst.Dock = DockStyle.Top;
        pnlHareketUst.Height = 42;
        pnlHareketUst.Name = "pnlHareketUst";
        pnlHareketUst.TabIndex = 21;
        //
        // btnCizgi
        //
        btnCizgi.Dock = DockStyle.Right;
        btnCizgi.Width = 78;
        btnCizgi.Text = "Çizgi";
        btnCizgi.Stil = Kontroller.ButonStili.Saydam;
        btnCizgi.Click += btnCizgi_Click;
        btnCizgi.Name = "btnCizgi";
        btnCizgi.TabIndex = 22;
        //
        // btnSutun
        //
        btnSutun.Dock = DockStyle.Right;
        btnSutun.Width = 84;
        btnSutun.Text = "Sütun";
        btnSutun.Stil = Kontroller.ButonStili.Saydam;
        btnSutun.Secili = true;
        btnSutun.Click += btnSutun_Click;
        btnSutun.Name = "btnSutun";
        btnSutun.TabIndex = 23;
        //
        // lblHareket
        //
        lblHareket.Dock = DockStyle.Fill;
        lblHareket.AutoSize = false;
        lblHareket.Stil = Kontroller.EtiketStili.AltBaslik;
        lblHareket.Text = "Eşya hareketleri";
        lblHareket.TextAlign = ContentAlignment.MiddleLeft;
        lblHareket.Name = "lblHareket";
        lblHareket.TabIndex = 24;
        //
        // grfHareket
        //
        grfHareket.Dock = DockStyle.Fill;
        grfHareket.Name = "grfHareket";
        grfHareket.TabIndex = 25;
        //
        // kartKategori
        //
        kartKategori.Controls.Add(grfKategori);
        kartKategori.Controls.Add(lblKategori);
        kartKategori.Dock = DockStyle.Fill;
        kartKategori.Name = "kartKategori";
        kartKategori.TabIndex = 26;
        //
        // lblKategori
        //
        lblKategori.Dock = DockStyle.Top;
        lblKategori.AutoSize = false;
        lblKategori.Height = 42;
        lblKategori.Stil = Kontroller.EtiketStili.AltBaslik;
        lblKategori.Text = "Kategoriye göre dağılım";
        lblKategori.TextAlign = ContentAlignment.MiddleLeft;
        lblKategori.Name = "lblKategori";
        lblKategori.TabIndex = 27;
        //
        // grfKategori
        //
        grfKategori.Dock = DockStyle.Fill;
        grfKategori.Name = "grfKategori";
        grfKategori.TabIndex = 28;
        //
        // tabloOranlar
        //
        tabloOranlar.Controls.Add(kartBasari, 0, 0);
        tabloOranlar.Controls.Add(kartDegerli, 1, 0);
        tabloOranlar.Controls.Add(kartDepo, 2, 0);
        tabloOranlar.Dock = DockStyle.Fill;
        tabloOranlar.ColumnCount = 3;
        tabloOranlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        tabloOranlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tabloOranlar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33F));
        tabloOranlar.RowCount = 1;
        tabloOranlar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloOranlar.Margin = new Padding(0, 0, 0, 0);
        tabloOranlar.Name = "tabloOranlar";
        tabloOranlar.TabIndex = 29;
        //
        // kartBasari
        //
        kartBasari.Controls.Add(grfBasari);
        kartBasari.Dock = DockStyle.Fill;
        kartBasari.Name = "kartBasari";
        kartBasari.TabIndex = 30;
        //
        // grfBasari
        //
        grfBasari.Dock = DockStyle.Fill;
        grfBasari.Name = "grfBasari";
        grfBasari.TabIndex = 31;
        //
        // kartDegerli
        //
        kartDegerli.Controls.Add(grfDegerli);
        kartDegerli.Dock = DockStyle.Fill;
        kartDegerli.Name = "kartDegerli";
        kartDegerli.TabIndex = 32;
        //
        // grfDegerli
        //
        grfDegerli.Dock = DockStyle.Fill;
        grfDegerli.Name = "grfDegerli";
        grfDegerli.TabIndex = 33;
        //
        // kartDepo
        //
        kartDepo.Controls.Add(grfDepo);
        kartDepo.Dock = DockStyle.Fill;
        kartDepo.Name = "kartDepo";
        kartDepo.TabIndex = 34;
        //
        // grfDepo
        //
        grfDepo.Dock = DockStyle.Fill;
        grfDepo.Name = "grfDepo";
        grfDepo.TabIndex = 35;
        //
        // tabloDagilim
        //
        tabloDagilim.Controls.Add(kartEnCok, 0, 0);
        tabloDagilim.Controls.Add(kartKonum, 1, 0);
        tabloDagilim.Dock = DockStyle.Fill;
        tabloDagilim.ColumnCount = 2;
        tabloDagilim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloDagilim.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloDagilim.RowCount = 1;
        tabloDagilim.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloDagilim.Margin = new Padding(0, 0, 0, 0);
        tabloDagilim.Name = "tabloDagilim";
        tabloDagilim.TabIndex = 36;
        //
        // kartEnCok
        //
        kartEnCok.Controls.Add(grfEnCok);
        kartEnCok.Controls.Add(lblEnCok);
        kartEnCok.Dock = DockStyle.Fill;
        kartEnCok.Name = "kartEnCok";
        kartEnCok.TabIndex = 37;
        //
        // lblEnCok
        //
        lblEnCok.Dock = DockStyle.Top;
        lblEnCok.AutoSize = false;
        lblEnCok.Height = 36;
        lblEnCok.Stil = Kontroller.EtiketStili.AltBaslik;
        lblEnCok.Text = "En çok bulunan kategoriler";
        lblEnCok.Name = "lblEnCok";
        lblEnCok.TabIndex = 38;
        //
        // grfEnCok
        //
        grfEnCok.Dock = DockStyle.Fill;
        grfEnCok.Name = "grfEnCok";
        grfEnCok.TabIndex = 39;
        //
        // kartKonum
        //
        kartKonum.Controls.Add(grfKonum);
        kartKonum.Controls.Add(lblKonum);
        kartKonum.Dock = DockStyle.Fill;
        kartKonum.Name = "kartKonum";
        kartKonum.TabIndex = 40;
        //
        // lblKonum
        //
        lblKonum.Dock = DockStyle.Top;
        lblKonum.AutoSize = false;
        lblKonum.Height = 36;
        lblKonum.Stil = Kontroller.EtiketStili.AltBaslik;
        lblKonum.Text = "En yoğun konumlar";
        lblKonum.Name = "lblKonum";
        lblKonum.TabIndex = 41;
        //
        // grfKonum
        //
        grfKonum.Dock = DockStyle.Fill;
        grfKonum.Name = "grfKonum";
        grfKonum.TabIndex = 42;
        //
        // kartUzun
        //
        kartUzun.Controls.Add(lstUzun);
        kartUzun.Controls.Add(lblUzun);
        kartUzun.Dock = DockStyle.Fill;
        kartUzun.Name = "kartUzun";
        kartUzun.TabIndex = 43;
        //
        // lblUzun
        //
        lblUzun.Dock = DockStyle.Top;
        lblUzun.AutoSize = false;
        lblUzun.Height = 36;
        lblUzun.Stil = Kontroller.EtiketStili.AltBaslik;
        lblUzun.Text = "Uzun süredir teslim edilmeyenler";
        lblUzun.Name = "lblUzun";
        lblUzun.TabIndex = 44;
        //
        // lstUzun
        //
        lstUzun.Dock = DockStyle.Top;
        lstUzun.SatirTiklandi += lstUzun_SatirTiklandi;
        lstUzun.Name = "lstUzun";
        lstUzun.TabIndex = 45;
        //
        // SayfaRaporlar — bütün istatistikler burada
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 1300);
        Padding = new Padding(24, 20, 8, 0);
        Controls.Add(pnlKaydir);
        Controls.Add(pnlArac);
        Name = "SayfaRaporlar";
        kartUzun.ResumeLayout(false);
        kartUzun.PerformLayout();
        kartKonum.ResumeLayout(false);
        kartKonum.PerformLayout();
        kartEnCok.ResumeLayout(false);
        kartEnCok.PerformLayout();
        tabloDagilim.ResumeLayout(false);
        tabloDagilim.PerformLayout();
        kartDepo.ResumeLayout(false);
        kartDepo.PerformLayout();
        kartDegerli.ResumeLayout(false);
        kartDegerli.PerformLayout();
        kartBasari.ResumeLayout(false);
        kartBasari.PerformLayout();
        tabloOranlar.ResumeLayout(false);
        tabloOranlar.PerformLayout();
        kartKategori.ResumeLayout(false);
        kartKategori.PerformLayout();
        pnlHareketUst.ResumeLayout(false);
        pnlHareketUst.PerformLayout();
        kartHareket.ResumeLayout(false);
        kartHareket.PerformLayout();
        tabloGrafik.ResumeLayout(false);
        tabloGrafik.PerformLayout();
        tabloKartlar.ResumeLayout(false);
        tabloKartlar.PerformLayout();
        tabloSayfa.ResumeLayout(false);
        tabloSayfa.PerformLayout();
        pnlKaydir.ResumeLayout(false);
        pnlKaydir.PerformLayout();
        akisDonem.ResumeLayout(false);
        akisDonem.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlArac;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnExcel;
    private Kontroller.ModernButon btnPdf;
    private FlowLayoutPanel akisDonem;
    private Kontroller.ModernButon btnGun;
    private Kontroller.ModernButon btnHafta;
    private Kontroller.ModernButon btnAy;
    private Kontroller.ModernButon btnYil;
    private Kontroller.ModernTarihSecici secBaslangic;
    private Kontroller.ModernTarihSecici secBitis;
    private Kontroller.RenkliPanel pnlKaydir;
    private TableLayoutPanel tabloSayfa;
    private Kontroller.Etiket lblDonem;
    private TableLayoutPanel tabloKartlar;
    private Kontroller.IstatistikKarti krtBulunan;
    private Kontroller.IstatistikKarti krtTeslim;
    private Kontroller.IstatistikKarti krtBekleyen;
    private Kontroller.IstatistikKarti krtDegerli;
    private TableLayoutPanel tabloGrafik;
    private Kontroller.Kart kartHareket;
    private Kontroller.RenkliPanel pnlHareketUst;
    private Kontroller.ModernButon btnCizgi;
    private Kontroller.ModernButon btnSutun;
    private Kontroller.Etiket lblHareket;
    private Kontroller.HareketGrafigi grfHareket;
    private Kontroller.Kart kartKategori;
    private Kontroller.Etiket lblKategori;
    private Kontroller.HalkaGrafik grfKategori;
    private TableLayoutPanel tabloOranlar;
    private Kontroller.Kart kartBasari;
    private Kontroller.IlerlemeHalkasi grfBasari;
    private Kontroller.Kart kartDegerli;
    private Kontroller.IlerlemeHalkasi grfDegerli;
    private Kontroller.Kart kartDepo;
    private Kontroller.IlerlemeHalkasi grfDepo;
    private TableLayoutPanel tabloDagilim;
    private Kontroller.Kart kartEnCok;
    private Kontroller.Etiket lblEnCok;
    private Kontroller.YatayCubuklar grfEnCok;
    private Kontroller.Kart kartKonum;
    private Kontroller.Etiket lblKonum;
    private Kontroller.YatayCubuklar grfKonum;
    private Kontroller.Kart kartUzun;
    private Kontroller.Etiket lblUzun;
    private Kontroller.KayitListesi lstUzun;
}
