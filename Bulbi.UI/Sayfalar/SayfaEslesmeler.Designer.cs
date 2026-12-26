namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaEslesmeler.cs dosyasında yazılıdır.
partial class SayfaEslesmeler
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
        kartListe = new Kontroller.Kart();
        lblListe = new Kontroller.Etiket();
        pnlListe = new Kontroller.RenkliPanel();
        lstEslesme = new Kontroller.KayitListesi();
        pnlAra = new Kontroller.RenkliPanel();
        kartDetay = new Kontroller.Kart();
        pnlAlt = new Kontroller.RenkliPanel();
        akisDugme = new FlowLayoutPanel();
        btnTeslim = new Kontroller.ModernButon();
        btnDetay = new Kontroller.ModernButon();
        btnReddet = new Kontroller.ModernButon();
        not = new Kontroller.BilgiKutusu();
        pnlKaydir = new Kontroller.RenkliPanel();
        pnlPuan = new Kontroller.RenkliPanel();
        lblPuan = new Kontroller.Etiket();
        pnlCubuk = new Kontroller.RenkliPanel();
        lblSeviye = new Kontroller.Etiket();
        cubuk = new Kontroller.IlerlemeCubugu();
        tabloFoto = new TableLayoutPanel();
        fotoKayip = new Kontroller.FotografKutusu();
        fotoEsya = new Kontroller.FotografKutusu();
        lblKayip = new Kontroller.Etiket();
        lblEsya = new Kontroller.Etiket();
        tabloOlcut = new Kontroller.OlcutTablosu();
        bos = new Kontroller.BosDurum();
        kartListe.SuspendLayout();
        pnlListe.SuspendLayout();
        kartDetay.SuspendLayout();
        pnlAlt.SuspendLayout();
        akisDugme.SuspendLayout();
        pnlKaydir.SuspendLayout();
        pnlPuan.SuspendLayout();
        pnlCubuk.SuspendLayout();
        tabloFoto.SuspendLayout();
        SuspendLayout();
        //
        // kartListe
        //
        kartListe.Controls.Add(pnlListe);
        kartListe.Controls.Add(lblListe);
        kartListe.Dock = DockStyle.Left;
        kartListe.Width = 330;
        kartListe.Padding = new Padding(14, 14, 14, 14);
        kartListe.Name = "kartListe";
        kartListe.TabIndex = 0;
        //
        // lblListe
        //
        lblListe.Dock = DockStyle.Top;
        lblListe.AutoSize = false;
        lblListe.Height = 34;
        lblListe.Stil = Kontroller.EtiketStili.AltBaslik;
        lblListe.Text = "Olası eşleşmeler";
        lblListe.Padding = new Padding(4, 0, 0, 0);
        lblListe.Name = "lblListe";
        lblListe.TabIndex = 1;
        //
        // pnlListe
        //
        pnlListe.Controls.Add(lstEslesme);
        pnlListe.Dock = DockStyle.Fill;
        pnlListe.AutoScroll = true;
        pnlListe.Name = "pnlListe";
        pnlListe.TabIndex = 2;
        //
        // lstEslesme
        //
        lstEslesme.Dock = DockStyle.Top;
        lstEslesme.SatirBoyu = 62;
        lstEslesme.SatirTiklandi += lstEslesme_SatirTiklandi;
        lstEslesme.Name = "lstEslesme";
        lstEslesme.TabIndex = 3;
        //
        // pnlAra
        //
        pnlAra.Dock = DockStyle.Left;
        pnlAra.Width = 16;
        pnlAra.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlAra.Name = "pnlAra";
        pnlAra.TabIndex = 4;
        //
        // kartDetay
        //
        kartDetay.Controls.Add(bos);
        kartDetay.Controls.Add(pnlKaydir);
        kartDetay.Controls.Add(pnlAlt);
        kartDetay.Dock = DockStyle.Fill;
        kartDetay.Name = "kartDetay";
        kartDetay.TabIndex = 5;
        //
        // pnlAlt
        //
        pnlAlt.Controls.Add(not);
        pnlAlt.Controls.Add(akisDugme);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Height = 108;
        pnlAlt.Padding = new Padding(0, 8, 0, 0);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.TabIndex = 6;
        //
        // akisDugme
        //
        akisDugme.Controls.Add(btnTeslim);
        akisDugme.Controls.Add(btnDetay);
        akisDugme.Controls.Add(btnReddet);
        akisDugme.Dock = DockStyle.Bottom;
        akisDugme.Height = 44;
        akisDugme.WrapContents = false;
        akisDugme.Name = "akisDugme";
        akisDugme.TabIndex = 7;
        //
        // btnTeslim
        //
        btnTeslim.Text = "Teslim İşlemine Geç";
        btnTeslim.Ikon = Tema.Ikon.Teslim;
        btnTeslim.Size = new Size(196, 42);
        btnTeslim.Click += btnTeslim_Click;
        btnTeslim.Name = "btnTeslim";
        btnTeslim.TabIndex = 8;
        //
        // btnDetay
        //
        btnDetay.Text = "Detayları İncele";
        btnDetay.Ikon = Tema.Ikon.Goz;
        btnDetay.Stil = Kontroller.ButonStili.Ikincil;
        btnDetay.Size = new Size(166, 42);
        btnDetay.Click += btnDetay_Click;
        btnDetay.Name = "btnDetay";
        btnDetay.TabIndex = 9;
        //
        // btnReddet
        //
        btnReddet.Text = "Reddet";
        btnReddet.Ikon = Tema.Ikon.Kapat;
        btnReddet.Stil = Kontroller.ButonStili.Saydam;
        btnReddet.Size = new Size(108, 42);
        btnReddet.Margin = new Padding(0, 0, 0, 0);
        btnReddet.Click += btnReddet_Click;
        btnReddet.Name = "btnReddet";
        btnReddet.TabIndex = 10;
        //
        // not
        //
        not.Dock = DockStyle.Top;
        not.Height = 46;
        not.Uyari = true;
        not.Text = "Benzerlik puanı sahiplik kanıtı değildir. Teslimden önce kişiden eşyayı tarif etmesini isteyin.";
        not.Name = "not";
        not.TabIndex = 11;
        //
        // pnlKaydir
        //
        pnlKaydir.Controls.Add(tabloOlcut);
        pnlKaydir.Controls.Add(tabloFoto);
        pnlKaydir.Controls.Add(pnlPuan);
        pnlKaydir.Dock = DockStyle.Fill;
        pnlKaydir.AutoScroll = true;
        pnlKaydir.Padding = new Padding(0, 0, 6, 0);
        pnlKaydir.Name = "pnlKaydir";
        pnlKaydir.TabIndex = 12;
        //
        // pnlPuan
        //
        pnlPuan.Controls.Add(pnlCubuk);
        pnlPuan.Controls.Add(lblPuan);
        pnlPuan.Dock = DockStyle.Top;
        pnlPuan.Height = 58;
        pnlPuan.Name = "pnlPuan";
        pnlPuan.TabIndex = 13;
        //
        // lblPuan
        //
        lblPuan.Dock = DockStyle.Left;
        lblPuan.AutoSize = false;
        lblPuan.Width = 96;
        lblPuan.Stil = Kontroller.EtiketStili.SayfaBasligi;
        lblPuan.TextAlign = ContentAlignment.MiddleLeft;
        lblPuan.Name = "lblPuan";
        lblPuan.TabIndex = 14;
        //
        // pnlCubuk
        //
        pnlCubuk.Controls.Add(cubuk);
        pnlCubuk.Controls.Add(lblSeviye);
        pnlCubuk.Dock = DockStyle.Fill;
        pnlCubuk.Padding = new Padding(0, 8, 0, 0);
        pnlCubuk.Name = "pnlCubuk";
        pnlCubuk.TabIndex = 15;
        //
        // lblSeviye
        //
        lblSeviye.Dock = DockStyle.Top;
        lblSeviye.AutoSize = false;
        lblSeviye.Height = 24;
        lblSeviye.Stil = Kontroller.EtiketStili.Kalin;
        lblSeviye.Name = "lblSeviye";
        lblSeviye.TabIndex = 16;
        //
        // cubuk
        //
        cubuk.Dock = DockStyle.Top;
        cubuk.Height = 12;
        cubuk.Name = "cubuk";
        cubuk.TabIndex = 17;
        //
        // tabloFoto
        //
        tabloFoto.Controls.Add(fotoKayip, 0, 0);
        tabloFoto.Controls.Add(fotoEsya, 1, 0);
        tabloFoto.Controls.Add(lblKayip, 0, 1);
        tabloFoto.Controls.Add(lblEsya, 1, 1);
        tabloFoto.Dock = DockStyle.Top;
        tabloFoto.Height = 196;
        tabloFoto.ColumnCount = 2;
        tabloFoto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloFoto.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloFoto.RowCount = 2;
        tabloFoto.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tabloFoto.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        tabloFoto.Name = "tabloFoto";
        tabloFoto.TabIndex = 18;
        //
        // fotoKayip
        //
        fotoKayip.Dock = DockStyle.Fill;
        fotoKayip.SaltOkunur = true;
        fotoKayip.Margin = new Padding(0, 0, 8, 4);
        fotoKayip.Name = "fotoKayip";
        fotoKayip.TabIndex = 19;
        //
        // fotoEsya
        //
        fotoEsya.Dock = DockStyle.Fill;
        fotoEsya.SaltOkunur = true;
        fotoEsya.Margin = new Padding(8, 0, 0, 4);
        fotoEsya.Name = "fotoEsya";
        fotoEsya.TabIndex = 20;
        //
        // lblKayip
        //
        lblKayip.Dock = DockStyle.Fill;
        lblKayip.AutoSize = false;
        lblKayip.Stil = Kontroller.EtiketStili.Yardimci;
        lblKayip.Name = "lblKayip";
        lblKayip.TabIndex = 21;
        //
        // lblEsya
        //
        lblEsya.Dock = DockStyle.Fill;
        lblEsya.AutoSize = false;
        lblEsya.Stil = Kontroller.EtiketStili.Yardimci;
        lblEsya.Padding = new Padding(8, 0, 0, 0);
        lblEsya.Name = "lblEsya";
        lblEsya.TabIndex = 22;
        //
        // tabloOlcut
        //
        tabloOlcut.Dock = DockStyle.Top;
        tabloOlcut.Name = "tabloOlcut";
        tabloOlcut.TabIndex = 23;
        //
        // bos
        //
        bos.Dock = DockStyle.Fill;
        bos.Visible = false;
        bos.Name = "bos";
        bos.TabIndex = 24;
        //
        // SayfaEslesmeler — kayıp bildirimi ile bulunan eşyanın karşılaştırılması
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(kartDetay);
        Controls.Add(pnlAra);
        Controls.Add(kartListe);
        Name = "SayfaEslesmeler";
        tabloFoto.ResumeLayout(false);
        tabloFoto.PerformLayout();
        pnlCubuk.ResumeLayout(false);
        pnlCubuk.PerformLayout();
        pnlPuan.ResumeLayout(false);
        pnlPuan.PerformLayout();
        pnlKaydir.ResumeLayout(false);
        pnlKaydir.PerformLayout();
        akisDugme.ResumeLayout(false);
        akisDugme.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        kartDetay.ResumeLayout(false);
        kartDetay.PerformLayout();
        pnlListe.ResumeLayout(false);
        pnlListe.PerformLayout();
        kartListe.ResumeLayout(false);
        kartListe.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.Kart kartListe;
    private Kontroller.Etiket lblListe;
    private Kontroller.RenkliPanel pnlListe;
    private Kontroller.KayitListesi lstEslesme;
    private Kontroller.RenkliPanel pnlAra;
    private Kontroller.Kart kartDetay;
    private Kontroller.RenkliPanel pnlAlt;
    private FlowLayoutPanel akisDugme;
    private Kontroller.ModernButon btnTeslim;
    private Kontroller.ModernButon btnDetay;
    private Kontroller.ModernButon btnReddet;
    private Kontroller.BilgiKutusu not;
    private Kontroller.RenkliPanel pnlKaydir;
    private Kontroller.RenkliPanel pnlPuan;
    private Kontroller.Etiket lblPuan;
    private Kontroller.RenkliPanel pnlCubuk;
    private Kontroller.Etiket lblSeviye;
    private Kontroller.IlerlemeCubugu cubuk;
    private TableLayoutPanel tabloFoto;
    private Kontroller.FotografKutusu fotoKayip;
    private Kontroller.FotografKutusu fotoEsya;
    private Kontroller.Etiket lblKayip;
    private Kontroller.Etiket lblEsya;
    private Kontroller.OlcutTablosu tabloOlcut;
    private Kontroller.BosDurum bos;
}
