namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaEsyalar.cs dosyasında yazılıdır.
partial class SayfaEsyalar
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
        aramaZamani = new System.Windows.Forms.Timer(components);
        pnlArac = new Kontroller.RenkliPanel();
        akisSag = new FlowLayoutPanel();
        btnFiltre = new Kontroller.ModernButon();
        btnTablo = new Kontroller.ModernButon();
        btnKart = new Kontroller.ModernButon();
        btnExcel = new Kontroller.ModernButon();
        btnYeni = new Kontroller.ModernButon();
        txtArama = new Kontroller.ModernMetinKutusu();
        kartFiltre = new Kontroller.Kart();
        tabloFiltre = new TableLayoutPanel();
        lstKategori = new Kontroller.ModernAcilirListe();
        lstTur = new Kontroller.ModernAcilirListe();
        lstDurum = new Kontroller.ModernAcilirListe();
        lstRenk = new Kontroller.ModernAcilirListe();
        lstMarka = new Kontroller.ModernAcilirListe();
        lstKonum = new Kontroller.ModernAcilirListe();
        lstBolme = new Kontroller.ModernAcilirListe();
        secBaslangic = new Kontroller.ModernTarihSecici();
        secBitis = new Kontroller.ModernTarihSecici();
        btnTemizle = new Kontroller.ModernButon();
        lblSayi = new Kontroller.Etiket();
        kartTablo = new Kontroller.Kart();
        tablo = new Kontroller.ModernTablo();
        kartlar = new Kontroller.KartGorunumu();
        bos = new Kontroller.BosDurum();
        pnlArac.SuspendLayout();
        akisSag.SuspendLayout();
        kartFiltre.SuspendLayout();
        tabloFiltre.SuspendLayout();
        kartTablo.SuspendLayout();
        SuspendLayout();
        //
        // aramaZamani
        //
        aramaZamani.Interval = 220;
        aramaZamani.Tick += aramaZamani_Tick;
        //
        // pnlArac
        //
        pnlArac.Controls.Add(txtArama);
        pnlArac.Controls.Add(akisSag);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Height = 54;
        pnlArac.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlArac.Name = "pnlArac";
        pnlArac.TabIndex = 1;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnFiltre);
        akisSag.Controls.Add(btnTablo);
        akisSag.Controls.Add(btnKart);
        akisSag.Controls.Add(btnExcel);
        akisSag.Controls.Add(btnYeni);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 2;
        //
        // btnFiltre
        //
        btnFiltre.Text = "Filtreler";
        btnFiltre.Ikon = Tema.Ikon.Filtre;
        btnFiltre.Stil = Kontroller.ButonStili.Ikincil;
        btnFiltre.Size = new Size(122, 42);
        btnFiltre.Margin = new Padding(10, 0, 6, 0);
        btnFiltre.Click += btnFiltre_Click;
        btnFiltre.Name = "btnFiltre";
        btnFiltre.TabIndex = 3;
        //
        // btnTablo
        //
        btnTablo.Ikon = Tema.Ikon.Liste;
        btnTablo.Stil = Kontroller.ButonStili.Ikincil;
        btnTablo.Size = new Size(42, 42);
        btnTablo.Margin = new Padding(0, 0, 4, 0);
        btnTablo.Click += btnTablo_Click;
        btnTablo.Name = "btnTablo";
        btnTablo.TabIndex = 4;
        //
        // btnKart
        //
        btnKart.Ikon = Tema.Ikon.Izgara;
        btnKart.Stil = Kontroller.ButonStili.Ikincil;
        btnKart.Size = new Size(42, 42);
        btnKart.Margin = new Padding(0, 0, 6, 0);
        btnKart.Click += btnKart_Click;
        btnKart.Name = "btnKart";
        btnKart.TabIndex = 5;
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
        btnExcel.TabIndex = 6;
        //
        // btnYeni
        //
        btnYeni.Text = "Yeni Eşya";
        btnYeni.Ikon = Tema.Ikon.Arti;
        btnYeni.Size = new Size(132, 42);
        btnYeni.Margin = new Padding(0, 0, 0, 0);
        btnYeni.Click += btnYeni_Click;
        btnYeni.Name = "btnYeni";
        btnYeni.TabIndex = 7;
        //
        // txtArama
        //
        txtArama.Dock = DockStyle.Top;
        txtArama.Height = 42;
        txtArama.Ikon = Tema.Ikon.Ara;
        txtArama.YerTutucu = "Ad, kayıt no, marka veya konum yazın...";
        txtArama.TextChanged += txtArama_TextChanged;
        txtArama.Name = "txtArama";
        txtArama.TabIndex = 8;
        //
        // kartFiltre
        //
        kartFiltre.Controls.Add(tabloFiltre);
        kartFiltre.Dock = DockStyle.Top;
        kartFiltre.Height = 196;
        kartFiltre.Padding = new Padding(18, 14, 4, 6);
        kartFiltre.Visible = false;
        kartFiltre.Name = "kartFiltre";
        kartFiltre.TabIndex = 9;
        //
        // tabloFiltre
        //
        tabloFiltre.Controls.Add(lstKategori, 0, 0);
        tabloFiltre.Controls.Add(lstTur, 1, 0);
        tabloFiltre.Controls.Add(lstDurum, 2, 0);
        tabloFiltre.Controls.Add(lstRenk, 3, 0);
        tabloFiltre.Controls.Add(lstMarka, 4, 0);
        tabloFiltre.Controls.Add(lstKonum, 0, 1);
        tabloFiltre.Controls.Add(lstBolme, 1, 1);
        tabloFiltre.Controls.Add(secBaslangic, 2, 1);
        tabloFiltre.Controls.Add(secBitis, 3, 1);
        tabloFiltre.Controls.Add(btnTemizle, 4, 1);
        tabloFiltre.Dock = DockStyle.Fill;
        tabloFiltre.ColumnCount = 5;
        tabloFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tabloFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tabloFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tabloFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tabloFiltre.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
        tabloFiltre.RowCount = 2;
        tabloFiltre.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabloFiltre.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabloFiltre.Name = "tabloFiltre";
        tabloFiltre.TabIndex = 10;
        //
        // lstKategori
        //
        lstKategori.Dock = DockStyle.Fill;
        lstKategori.Baslik = "Kategori";
        lstKategori.YerTutucu = "Tümü";
        lstKategori.SecimDegisti += Filtre_Degisti;
        lstKategori.Name = "lstKategori";
        lstKategori.TabIndex = 11;
        //
        // lstTur
        //
        lstTur.Dock = DockStyle.Fill;
        lstTur.Baslik = "Tür";
        lstTur.YerTutucu = "Tümü";
        lstTur.SecimDegisti += Filtre_Degisti;
        lstTur.Name = "lstTur";
        lstTur.TabIndex = 12;
        //
        // lstDurum
        //
        lstDurum.Dock = DockStyle.Fill;
        lstDurum.Baslik = "Durum";
        lstDurum.YerTutucu = "Tümü";
        lstDurum.SecimDegisti += Filtre_Degisti;
        lstDurum.Name = "lstDurum";
        lstDurum.TabIndex = 13;
        //
        // lstRenk
        //
        lstRenk.Dock = DockStyle.Fill;
        lstRenk.Baslik = "Renk";
        lstRenk.YerTutucu = "Tümü";
        lstRenk.SecimDegisti += Filtre_Degisti;
        lstRenk.Name = "lstRenk";
        lstRenk.TabIndex = 14;
        //
        // lstMarka
        //
        lstMarka.Dock = DockStyle.Fill;
        lstMarka.Baslik = "Marka";
        lstMarka.YerTutucu = "Tümü";
        lstMarka.SecimDegisti += Filtre_Degisti;
        lstMarka.Name = "lstMarka";
        lstMarka.TabIndex = 15;
        //
        // lstKonum
        //
        lstKonum.Dock = DockStyle.Fill;
        lstKonum.Baslik = "Konum";
        lstKonum.YerTutucu = "Tümü";
        lstKonum.SecimDegisti += Filtre_Degisti;
        lstKonum.Name = "lstKonum";
        lstKonum.TabIndex = 16;
        //
        // lstBolme
        //
        lstBolme.Dock = DockStyle.Fill;
        lstBolme.Baslik = "Depo bölmesi";
        lstBolme.YerTutucu = "Tümü";
        lstBolme.SecimDegisti += Filtre_Degisti;
        lstBolme.Name = "lstBolme";
        lstBolme.TabIndex = 17;
        //
        // secBaslangic
        //
        secBaslangic.Dock = DockStyle.Fill;
        secBaslangic.Baslik = "Başlangıç";
        secBaslangic.YerTutucu = "Tarih";
        secBaslangic.BosOlabilir = true;
        secBaslangic.DegerDegisti += Filtre_Degisti;
        secBaslangic.Name = "secBaslangic";
        secBaslangic.TabIndex = 18;
        //
        // secBitis
        //
        secBitis.Dock = DockStyle.Fill;
        secBitis.Baslik = "Bitiş";
        secBitis.YerTutucu = "Tarih";
        secBitis.BosOlabilir = true;
        secBitis.DegerDegisti += Filtre_Degisti;
        secBitis.Name = "secBitis";
        secBitis.TabIndex = 19;
        //
        // btnTemizle
        //
        btnTemizle.Anchor = AnchorStyles.Left | AnchorStyles.Top | AnchorStyles.Right;
        btnTemizle.Height = 42;
        btnTemizle.Margin = new Padding(0, 23, 16, 0);
        btnTemizle.Text = "Temizle";
        btnTemizle.Ikon = Tema.Ikon.FiltreTemizle;
        btnTemizle.Stil = Kontroller.ButonStili.Saydam;
        btnTemizle.Click += btnTemizle_Click;
        btnTemizle.Name = "btnTemizle";
        btnTemizle.TabIndex = 20;
        //
        // lblSayi
        //
        lblSayi.Dock = DockStyle.Top;
        lblSayi.AutoSize = false;
        lblSayi.Height = 26;
        lblSayi.Stil = Kontroller.EtiketStili.Yardimci;
        lblSayi.Padding = new Padding(2, 0, 0, 0);
        lblSayi.Name = "lblSayi";
        lblSayi.TabIndex = 21;
        //
        // kartTablo
        //
        kartTablo.Controls.Add(tablo);
        kartTablo.Dock = DockStyle.Fill;
        kartTablo.Padding = new Padding(6, 8, 10, 12);
        kartTablo.Name = "kartTablo";
        kartTablo.TabIndex = 22;
        //
        // tablo
        //
        tablo.Dock = DockStyle.Fill;
        tablo.SatirAcildi += tablo_SatirAcildi;
        tablo.Name = "tablo";
        tablo.TabIndex = 23;
        //
        // kartlar
        //
        kartlar.Dock = DockStyle.Fill;
        kartlar.Visible = false;
        kartlar.DetayIstendi += kartlar_DetayIstendi;
        kartlar.TeslimIstendi += kartlar_TeslimIstendi;
        kartlar.Name = "kartlar";
        kartlar.TabIndex = 24;
        //
        // bos
        //
        bos.Dock = DockStyle.Fill;
        bos.Visible = false;
        bos.Name = "bos";
        bos.TabIndex = 25;
        //
        // SayfaEsyalar — eşya listesi, filtreler, tablo ve kart görünümü
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(bos);
        Controls.Add(kartlar);
        Controls.Add(kartTablo);
        Controls.Add(lblSayi);
        Controls.Add(kartFiltre);
        Controls.Add(pnlArac);
        Name = "SayfaEsyalar";
        kartTablo.ResumeLayout(false);
        kartTablo.PerformLayout();
        tabloFiltre.ResumeLayout(false);
        tabloFiltre.PerformLayout();
        kartFiltre.ResumeLayout(false);
        kartFiltre.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private System.Windows.Forms.Timer aramaZamani;
    private Kontroller.RenkliPanel pnlArac;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnFiltre;
    private Kontroller.ModernButon btnTablo;
    private Kontroller.ModernButon btnKart;
    private Kontroller.ModernButon btnExcel;
    private Kontroller.ModernButon btnYeni;
    private Kontroller.ModernMetinKutusu txtArama;
    private Kontroller.Kart kartFiltre;
    private TableLayoutPanel tabloFiltre;
    private Kontroller.ModernAcilirListe lstKategori;
    private Kontroller.ModernAcilirListe lstTur;
    private Kontroller.ModernAcilirListe lstDurum;
    private Kontroller.ModernAcilirListe lstRenk;
    private Kontroller.ModernAcilirListe lstMarka;
    private Kontroller.ModernAcilirListe lstKonum;
    private Kontroller.ModernAcilirListe lstBolme;
    private Kontroller.ModernTarihSecici secBaslangic;
    private Kontroller.ModernTarihSecici secBitis;
    private Kontroller.ModernButon btnTemizle;
    private Kontroller.Etiket lblSayi;
    private Kontroller.Kart kartTablo;
    private Kontroller.ModernTablo tablo;
    private Kontroller.KartGorunumu kartlar;
    private Kontroller.BosDurum bos;
}
