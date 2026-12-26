namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmAnaSayfa.cs dosyasında yazılıdır.
partial class FrmAnaSayfa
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
        components = new System.ComponentModel.Container();
        zamanlayici = new System.Windows.Forms.Timer(components);
        pnlMenu = new Kontroller.RenkliPanel();
        pnlMarka = new Kontroller.MarkaPaneli();
        pnlKisi = new Kontroller.MarkaPaneli();
        menuCikis = new Kontroller.MenuDugmesi();
        akisMenu = new FlowLayoutPanel();
        menuAnaSayfa = new Kontroller.MenuDugmesi();
        menuEsyalar = new Kontroller.MenuDugmesi();
        menuKayiplar = new Kontroller.MenuDugmesi();
        menuEslesmeler = new Kontroller.MenuDugmesi();
        menuDepo = new Kontroller.MenuDugmesi();
        menuTeslimler = new Kontroller.MenuDugmesi();
        menuRaporlar = new Kontroller.MenuDugmesi();
        menuGecmis = new Kontroller.MenuDugmesi();
        menuAyarlar = new Kontroller.MenuDugmesi();
        pnlUst = new Kontroller.RenkliPanel();
        tabloUst = new TableLayoutPanel();
        lblBaslik = new Kontroller.Etiket();
        txtArama = new Kontroller.ModernMetinKutusu();
        akisUst = new FlowLayoutPanel();
        btnTema = new Kontroller.ModernButon();
        btnKilit = new Kontroller.ModernButon();
        btnBildirim = new Kontroller.ModernButon();
        pnlDurum = new Kontroller.RenkliPanel();
        lblSaat = new Kontroller.Etiket();
        lblDurum = new Kontroller.Etiket();
        pnlIcerik = new Kontroller.RenkliPanel();
        pnlMenu.SuspendLayout();
        akisMenu.SuspendLayout();
        pnlUst.SuspendLayout();
        tabloUst.SuspendLayout();
        akisUst.SuspendLayout();
        pnlDurum.SuspendLayout();
        SuspendLayout();
        //
        // zamanlayici
        //
        zamanlayici.Interval = 30000;
        zamanlayici.Enabled = true;
        zamanlayici.Tick += zamanlayici_Tick;
        //
        // pnlMenu — sol menü
        //
        pnlMenu.Controls.Add(akisMenu);
        pnlMenu.Controls.Add(menuCikis);
        pnlMenu.Controls.Add(pnlKisi);
        pnlMenu.Controls.Add(pnlMarka);
        pnlMenu.Dock = DockStyle.Left;
        pnlMenu.Width = 230;
        pnlMenu.Zemin = Kontroller.PanelZemini.Menu;
        pnlMenu.Padding = new Padding(12, 0, 12, 10);
        pnlMenu.Name = "pnlMenu";
        pnlMenu.TabIndex = 1;
        //
        // pnlMarka
        //
        pnlMarka.Dock = DockStyle.Top;
        pnlMarka.Height = 92;
        pnlMarka.Name = "pnlMarka";
        pnlMarka.TabIndex = 2;
        //
        // pnlKisi
        //
        pnlKisi.Dock = DockStyle.Bottom;
        pnlKisi.Height = 50;
        pnlKisi.Ikon = Tema.Ikon.Kisi;
        pnlKisi.Name = "pnlKisi";
        pnlKisi.TabIndex = 3;
        //
        // menuCikis
        //
        menuCikis.Dock = DockStyle.Bottom;
        menuCikis.Height = 40;
        menuCikis.Text = "Çıkış Yap";
        menuCikis.Ikon = Tema.Ikon.Cikis;
        menuCikis.AutoCheck = false;
        menuCikis.Click += menuCikis_Click;
        menuCikis.Name = "menuCikis";
        menuCikis.TabIndex = 4;
        //
        // akisMenu
        //
        akisMenu.Controls.Add(menuAnaSayfa);
        akisMenu.Controls.Add(menuEsyalar);
        akisMenu.Controls.Add(menuKayiplar);
        akisMenu.Controls.Add(menuEslesmeler);
        akisMenu.Controls.Add(menuDepo);
        akisMenu.Controls.Add(menuTeslimler);
        akisMenu.Controls.Add(menuRaporlar);
        akisMenu.Controls.Add(menuGecmis);
        akisMenu.Controls.Add(menuAyarlar);
        akisMenu.Dock = DockStyle.Fill;
        akisMenu.FlowDirection = FlowDirection.TopDown;
        akisMenu.WrapContents = false;
        akisMenu.Name = "akisMenu";
        akisMenu.TabIndex = 5;
        //
        // menuAnaSayfa
        //
        menuAnaSayfa.Text = "Ana Sayfa";
        menuAnaSayfa.Ikon = Tema.Ikon.AnaSayfa;
        menuAnaSayfa.Size = new Size(206, 40);
        menuAnaSayfa.Click += Menu_Click;
        menuAnaSayfa.Name = "menuAnaSayfa";
        menuAnaSayfa.TabIndex = 6;
        //
        // menuEsyalar
        //
        menuEsyalar.Text = "Eşyalar";
        menuEsyalar.Ikon = Tema.Ikon.Esyalar;
        menuEsyalar.Size = new Size(206, 40);
        menuEsyalar.Click += Menu_Click;
        menuEsyalar.Name = "menuEsyalar";
        menuEsyalar.TabIndex = 7;
        //
        // menuKayiplar
        //
        menuKayiplar.Text = "Kayıplar";
        menuKayiplar.Ikon = Tema.Ikon.Kayiplar;
        menuKayiplar.Size = new Size(206, 40);
        menuKayiplar.Click += Menu_Click;
        menuKayiplar.Name = "menuKayiplar";
        menuKayiplar.TabIndex = 8;
        //
        // menuEslesmeler
        //
        menuEslesmeler.Text = "Eşleşmeler";
        menuEslesmeler.Ikon = Tema.Ikon.Eslesme;
        menuEslesmeler.Size = new Size(206, 40);
        menuEslesmeler.Click += Menu_Click;
        menuEslesmeler.Name = "menuEslesmeler";
        menuEslesmeler.TabIndex = 9;
        //
        // menuDepo
        //
        menuDepo.Text = "Depo";
        menuDepo.Ikon = Tema.Ikon.Depo;
        menuDepo.Size = new Size(206, 40);
        menuDepo.Click += Menu_Click;
        menuDepo.Name = "menuDepo";
        menuDepo.TabIndex = 10;
        //
        // menuTeslimler
        //
        menuTeslimler.Text = "Teslimler";
        menuTeslimler.Ikon = Tema.Ikon.Teslim;
        menuTeslimler.Size = new Size(206, 40);
        menuTeslimler.Click += Menu_Click;
        menuTeslimler.Name = "menuTeslimler";
        menuTeslimler.TabIndex = 11;
        //
        // menuRaporlar
        //
        menuRaporlar.Text = "Raporlar";
        menuRaporlar.Ikon = Tema.Ikon.Rapor;
        menuRaporlar.Size = new Size(206, 40);
        menuRaporlar.Click += Menu_Click;
        menuRaporlar.Name = "menuRaporlar";
        menuRaporlar.TabIndex = 12;
        //
        // menuGecmis
        //
        menuGecmis.Text = "Geçmiş";
        menuGecmis.Ikon = Tema.Ikon.Gecmis;
        menuGecmis.Size = new Size(206, 40);
        menuGecmis.Click += Menu_Click;
        menuGecmis.Name = "menuGecmis";
        menuGecmis.TabIndex = 13;
        //
        // menuAyarlar
        //
        menuAyarlar.Text = "Ayarlar";
        menuAyarlar.Ikon = Tema.Ikon.Ayarlar;
        menuAyarlar.Size = new Size(206, 40);
        menuAyarlar.Click += Menu_Click;
        menuAyarlar.Name = "menuAyarlar";
        menuAyarlar.TabIndex = 14;
        //
        // pnlUst — başlık, arama, tema ve bildirim düğmeleri
        //
        pnlUst.Controls.Add(tabloUst);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 70;
        pnlUst.AltCizgi = true;
        pnlUst.Name = "pnlUst";
        pnlUst.TabIndex = 15;
        //
        // tabloUst
        //
        tabloUst.Controls.Add(lblBaslik, 0, 0);
        tabloUst.Controls.Add(txtArama, 1, 0);
        tabloUst.Controls.Add(akisUst, 2, 0);
        tabloUst.Dock = DockStyle.Fill;
        tabloUst.ColumnCount = 3;
        tabloUst.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabloUst.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 320F));
        tabloUst.ColumnStyles.Add(new ColumnStyle());
        tabloUst.RowCount = 1;
        tabloUst.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloUst.Padding = new Padding(24, 0, 16, 1);
        tabloUst.Name = "tabloUst";
        tabloUst.TabIndex = 16;
        //
        // lblBaslik
        //
        lblBaslik.Anchor = AnchorStyles.Left;
        lblBaslik.Stil = Kontroller.EtiketStili.SayfaBasligi;
        lblBaslik.Text = "Ana Sayfa";
        lblBaslik.Name = "lblBaslik";
        lblBaslik.TabIndex = 17;
        //
        // txtArama
        //
        txtArama.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        txtArama.Height = 42;
        txtArama.YerTutucu = "Eşya, kayıt no, konum ara...";
        txtArama.Ikon = Tema.Ikon.Ara;
        txtArama.Margin = new Padding(0, 0, 10, 0);
        txtArama.Name = "txtArama";
        txtArama.TabIndex = 18;
        //
        // akisUst
        //
        akisUst.Controls.Add(btnTema);
        akisUst.Controls.Add(btnKilit);
        akisUst.Controls.Add(btnBildirim);
        akisUst.Anchor = AnchorStyles.None;
        akisUst.AutoSize = true;
        akisUst.WrapContents = false;
        akisUst.Margin = new Padding(0, 0, 0, 0);
        akisUst.Name = "akisUst";
        akisUst.TabIndex = 19;
        //
        // btnTema
        //
        btnTema.Size = new Size(42, 42);
        btnTema.Stil = Kontroller.ButonStili.Saydam;
        btnTema.Ikon = Tema.Ikon.Ay;
        btnTema.Margin = new Padding(0, 0, 4, 0);
        btnTema.Click += btnTema_Click;
        btnTema.Name = "btnTema";
        btnTema.TabIndex = 20;
        //
        // btnKilit
        //
        btnKilit.Size = new Size(42, 42);
        btnKilit.Stil = Kontroller.ButonStili.Saydam;
        btnKilit.Ikon = Tema.Ikon.Kilit;
        btnKilit.Margin = new Padding(0, 0, 4, 0);
        btnKilit.Click += btnKilit_Click;
        btnKilit.Name = "btnKilit";
        btnKilit.TabIndex = 21;
        //
        // btnBildirim
        //
        btnBildirim.Size = new Size(42, 42);
        btnBildirim.Stil = Kontroller.ButonStili.Saydam;
        btnBildirim.Ikon = Tema.Ikon.Zil;
        btnBildirim.Margin = new Padding(0, 0, 0, 0);
        btnBildirim.Click += btnBildirim_Click;
        btnBildirim.Name = "btnBildirim";
        btnBildirim.TabIndex = 22;
        //
        // pnlDurum — en alttaki durum çubuğu
        //
        pnlDurum.Controls.Add(lblDurum);
        pnlDurum.Controls.Add(lblSaat);
        pnlDurum.Dock = DockStyle.Bottom;
        pnlDurum.Height = 30;
        pnlDurum.UstCizgi = true;
        pnlDurum.Padding = new Padding(24, 0, 16, 0);
        pnlDurum.Name = "pnlDurum";
        pnlDurum.TabIndex = 23;
        //
        // lblSaat
        //
        lblSaat.Dock = DockStyle.Right;
        lblSaat.Stil = Kontroller.EtiketStili.Yardimci;
        lblSaat.AutoSize = false;
        lblSaat.Width = 190;
        lblSaat.TextAlign = ContentAlignment.MiddleRight;
        lblSaat.Name = "lblSaat";
        lblSaat.TabIndex = 24;
        //
        // lblDurum
        //
        lblDurum.Dock = DockStyle.Fill;
        lblDurum.Stil = Kontroller.EtiketStili.Yardimci;
        lblDurum.AutoSize = false;
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Name = "lblDurum";
        lblDurum.TabIndex = 25;
        //
        // pnlIcerik — seçilen sayfa buraya konur
        //
        pnlIcerik.Dock = DockStyle.Fill;
        pnlIcerik.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlIcerik.Name = "pnlIcerik";
        pnlIcerik.TabIndex = 26;
        //
        // FrmAnaSayfa — sol menü + üst çubuk + sayfa alanı
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1300, 760);
        MinimumSize = new Size(1100, 680);
        Text = "BULBİ - Kayıp Eşya Yönetim Sistemi";
        MaximizeBox = true;
        MinimizeBox = true;
        ShowInTaskbar = true;
        StartPosition = FormStartPosition.CenterScreen;
        Controls.Add(pnlIcerik);
        Controls.Add(pnlDurum);
        Controls.Add(pnlUst);
        Controls.Add(pnlMenu);
        Name = "FrmAnaSayfa";
        pnlDurum.ResumeLayout(false);
        pnlDurum.PerformLayout();
        akisUst.ResumeLayout(false);
        akisUst.PerformLayout();
        tabloUst.ResumeLayout(false);
        tabloUst.PerformLayout();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        akisMenu.ResumeLayout(false);
        akisMenu.PerformLayout();
        pnlMenu.ResumeLayout(false);
        pnlMenu.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Timer zamanlayici;
    private Kontroller.RenkliPanel pnlMenu;
    private Kontroller.MarkaPaneli pnlMarka;
    private Kontroller.MarkaPaneli pnlKisi;
    private Kontroller.MenuDugmesi menuCikis;
    private FlowLayoutPanel akisMenu;
    private Kontroller.MenuDugmesi menuAnaSayfa;
    private Kontroller.MenuDugmesi menuEsyalar;
    private Kontroller.MenuDugmesi menuKayiplar;
    private Kontroller.MenuDugmesi menuEslesmeler;
    private Kontroller.MenuDugmesi menuDepo;
    private Kontroller.MenuDugmesi menuTeslimler;
    private Kontroller.MenuDugmesi menuRaporlar;
    private Kontroller.MenuDugmesi menuGecmis;
    private Kontroller.MenuDugmesi menuAyarlar;
    private Kontroller.RenkliPanel pnlUst;
    private TableLayoutPanel tabloUst;
    private Kontroller.Etiket lblBaslik;
    private Kontroller.ModernMetinKutusu txtArama;
    private FlowLayoutPanel akisUst;
    private Kontroller.ModernButon btnTema;
    private Kontroller.ModernButon btnKilit;
    private Kontroller.ModernButon btnBildirim;
    private Kontroller.RenkliPanel pnlDurum;
    private Kontroller.Etiket lblSaat;
    private Kontroller.Etiket lblDurum;
    private Kontroller.RenkliPanel pnlIcerik;
}
