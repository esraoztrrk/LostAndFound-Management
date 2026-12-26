namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmEsyaEkle.cs dosyasında yazılıdır.
partial class FrmEsyaEkle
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
        pnlUst = new Kontroller.RenkliPanel();
        lblKayitNo = new Kontroller.Etiket();
        lblBaslik = new Kontroller.Etiket();
        pnlAlt = new Kontroller.RenkliPanel();
        akisSol = new FlowLayoutPanel();
        btnIptal = new Kontroller.ModernButon();
        btnTemizle = new Kontroller.ModernButon();
        akisSag = new FlowLayoutPanel();
        btnKaydetYeni = new Kontroller.ModernButon();
        btnKaydet = new Kontroller.ModernButon();
        pnlKaydir = new Kontroller.RenkliPanel();
        tabloGovde = new TableLayoutPanel();
        tabloSol = new TableLayoutPanel();
        secStandart = new Kontroller.SecimKarti();
        secDegerli = new Kontroller.SecimKarti();
        txtAd = new Kontroller.ModernMetinKutusu();
        lstKategori = new Kontroller.ModernAcilirListe();
        txtMarka = new Kontroller.ModernMetinKutusu();
        txtModel = new Kontroller.ModernMetinKutusu();
        txtSeriNo = new Kontroller.ModernMetinKutusu();
        lstKonum = new Kontroller.ModernAcilirListe();
        lstFiziksel = new Kontroller.ModernAcilirListe();
        secTarih = new Kontroller.ModernTarihSecici();
        txtSaat = new Kontroller.ModernMetinKutusu();
        txtBulan = new Kontroller.ModernMetinKutusu();
        txtBulanTelefon = new Kontroller.ModernMetinKutusu();
        lstDolap = new Kontroller.ModernAcilirListe();
        lstBolme = new Kontroller.ModernAcilirListe();
        tabloSag = new TableLayoutPanel();
        lblFoto = new Kontroller.Etiket();
        kutuFoto = new Kontroller.FotografKutusu();
        akisFoto = new FlowLayoutPanel();
        btnFotoSec = new Kontroller.ModernButon();
        btnKamera = new Kontroller.ModernButon();
        btnFotoKaldir = new Kontroller.ModernButon();
        oneriRenk = new Kontroller.RenkOnerisi();
        lstRenk = new Kontroller.ModernAcilirListe();
        txtOzellik = new Kontroller.ModernMetinKutusu();
        txtAciklama = new Kontroller.ModernMetinKutusu();
        pnlUst.SuspendLayout();
        pnlAlt.SuspendLayout();
        akisSol.SuspendLayout();
        akisSag.SuspendLayout();
        pnlKaydir.SuspendLayout();
        tabloGovde.SuspendLayout();
        tabloSol.SuspendLayout();
        tabloSag.SuspendLayout();
        akisFoto.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(lblKayitNo);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 64;
        pnlUst.AltCizgi = true;
        pnlUst.Padding = new Padding(24, 0, 24, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.TabIndex = 0;
        //
        // lblKayitNo
        //
        lblKayitNo.Dock = DockStyle.Right;
        lblKayitNo.AutoSize = false;
        lblKayitNo.Width = 250;
        lblKayitNo.Stil = Kontroller.EtiketStili.Vurgu;
        lblKayitNo.TextAlign = ContentAlignment.MiddleRight;
        lblKayitNo.Name = "lblKayitNo";
        lblKayitNo.TabIndex = 1;
        //
        // lblBaslik
        //
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.AutoSize = false;
        lblBaslik.Stil = Kontroller.EtiketStili.AltBaslik;
        lblBaslik.Text = "Yeni eşya kaydı";
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        lblBaslik.Name = "lblBaslik";
        lblBaslik.TabIndex = 2;
        //
        // pnlAlt
        //
        pnlAlt.Controls.Add(akisSag);
        pnlAlt.Controls.Add(akisSol);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Height = 68;
        pnlAlt.UstCizgi = true;
        pnlAlt.Padding = new Padding(24, 12, 24, 12);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.TabIndex = 3;
        //
        // akisSol
        //
        akisSol.Controls.Add(btnIptal);
        akisSol.Controls.Add(btnTemizle);
        akisSol.Dock = DockStyle.Left;
        akisSol.AutoSize = true;
        akisSol.WrapContents = false;
        akisSol.Name = "akisSol";
        akisSol.TabIndex = 4;
        //
        // btnIptal
        //
        btnIptal.Text = "İptal";
        btnIptal.Stil = Kontroller.ButonStili.Ikincil;
        btnIptal.Size = new Size(100, 42);
        btnIptal.Click += btnIptal_Click;
        btnIptal.Name = "btnIptal";
        btnIptal.TabIndex = 5;
        //
        // btnTemizle
        //
        btnTemizle.Text = "Temizle";
        btnTemizle.Ikon = Tema.Ikon.FiltreTemizle;
        btnTemizle.Stil = Kontroller.ButonStili.Saydam;
        btnTemizle.Size = new Size(120, 42);
        btnTemizle.Click += btnTemizle_Click;
        btnTemizle.Name = "btnTemizle";
        btnTemizle.TabIndex = 6;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnKaydetYeni);
        akisSag.Controls.Add(btnKaydet);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 7;
        //
        // btnKaydetYeni
        //
        btnKaydetYeni.Text = "Kaydet ve Yeni Ekle";
        btnKaydetYeni.Stil = Kontroller.ButonStili.Ikincil;
        btnKaydetYeni.Size = new Size(190, 42);
        btnKaydetYeni.Click += btnKaydetYeni_Click;
        btnKaydetYeni.Name = "btnKaydetYeni";
        btnKaydetYeni.TabIndex = 8;
        //
        // btnKaydet
        //
        btnKaydet.Text = "Kaydet";
        btnKaydet.Ikon = Tema.Ikon.Kaydet;
        btnKaydet.Size = new Size(130, 42);
        btnKaydet.Margin = new Padding(0, 0, 0, 0);
        btnKaydet.Click += btnKaydet_Click;
        btnKaydet.Name = "btnKaydet";
        btnKaydet.TabIndex = 9;
        //
        // pnlKaydir
        //
        pnlKaydir.Controls.Add(tabloGovde);
        pnlKaydir.Dock = DockStyle.Fill;
        pnlKaydir.AutoScroll = true;
        pnlKaydir.Padding = new Padding(24, 18, 8, 0);
        pnlKaydir.Name = "pnlKaydir";
        pnlKaydir.TabIndex = 10;
        //
        // tabloGovde
        //
        tabloGovde.Controls.Add(tabloSol, 0, 0);
        tabloGovde.Controls.Add(tabloSag, 1, 0);
        tabloGovde.Dock = DockStyle.Top;
        tabloGovde.AutoSize = true;
        tabloGovde.ColumnCount = 2;
        tabloGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        tabloGovde.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        tabloGovde.RowCount = 1;
        tabloGovde.RowStyles.Add(new RowStyle());
        tabloGovde.Name = "tabloGovde";
        tabloGovde.TabIndex = 11;
        //
        // tabloSol
        //
        tabloSol.Controls.Add(secStandart, 0, 0);
        tabloSol.Controls.Add(secDegerli, 1, 0);
        tabloSol.Controls.Add(txtAd, 0, 1);
        tabloSol.SetColumnSpan(txtAd, 2);
        tabloSol.Controls.Add(lstKategori, 0, 2);
        tabloSol.Controls.Add(txtMarka, 1, 2);
        tabloSol.Controls.Add(txtModel, 0, 3);
        tabloSol.Controls.Add(txtSeriNo, 1, 3);
        tabloSol.Controls.Add(lstKonum, 0, 4);
        tabloSol.Controls.Add(lstFiziksel, 1, 4);
        tabloSol.Controls.Add(secTarih, 0, 5);
        tabloSol.Controls.Add(txtSaat, 1, 5);
        tabloSol.Controls.Add(txtBulan, 0, 6);
        tabloSol.Controls.Add(txtBulanTelefon, 1, 6);
        tabloSol.Controls.Add(lstDolap, 0, 7);
        tabloSol.Controls.Add(lstBolme, 1, 7);
        tabloSol.Dock = DockStyle.Top;
        tabloSol.AutoSize = true;
        tabloSol.ColumnCount = 2;
        tabloSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloSol.RowCount = 8;
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.Margin = new Padding(0, 0, 0, 0);
        tabloSol.Name = "tabloSol";
        tabloSol.TabIndex = 12;
        //
        // secStandart
        //
        secStandart.Dock = DockStyle.Fill;
        secStandart.Text = "STANDART EŞYA";
        secStandart.Aciklama = "Günlük kullanım eşyaları";
        secStandart.Ikon = Tema.Ikon.Etiket;
        secStandart.Checked = true;
        secStandart.Margin = new Padding(0, 0, 16, 12);
        secStandart.Name = "secStandart";
        secStandart.TabIndex = 13;
        //
        // secDegerli
        //
        secDegerli.Dock = DockStyle.Fill;
        secDegerli.Text = "DEĞERLİ EŞYA";
        secDegerli.Aciklama = "Numara ile teslim edilir";
        secDegerli.Ikon = Tema.Ikon.Mucevher;
        secDegerli.Margin = new Padding(0, 0, 16, 12);
        secDegerli.Name = "secDegerli";
        secDegerli.TabIndex = 14;
        //
        // txtAd
        //
        txtAd.Dock = DockStyle.Fill;
        txtAd.Baslik = "Eşya adı";
        txtAd.Zorunlu = true;
        txtAd.YerTutucu = "Örnek: Siyah JBL kulaklık";
        txtAd.EnFazlaKarakter = 200;
        txtAd.Name = "txtAd";
        txtAd.TabIndex = 15;
        //
        // lstKategori
        //
        lstKategori.Dock = DockStyle.Fill;
        lstKategori.Baslik = "Kategori";
        lstKategori.Name = "lstKategori";
        lstKategori.TabIndex = 16;
        //
        // txtMarka
        //
        txtMarka.Dock = DockStyle.Fill;
        txtMarka.Baslik = "Marka";
        txtMarka.EnFazlaKarakter = 200;
        txtMarka.Name = "txtMarka";
        txtMarka.TabIndex = 17;
        //
        // txtModel
        //
        txtModel.Dock = DockStyle.Fill;
        txtModel.Baslik = "Model";
        txtModel.EnFazlaKarakter = 200;
        txtModel.Name = "txtModel";
        txtModel.TabIndex = 18;
        //
        // txtSeriNo
        //
        txtSeriNo.Dock = DockStyle.Fill;
        txtSeriNo.Baslik = "Seri numarası";
        txtSeriNo.EnFazlaKarakter = 200;
        txtSeriNo.Name = "txtSeriNo";
        txtSeriNo.TabIndex = 19;
        //
        // lstKonum
        //
        lstKonum.Dock = DockStyle.Fill;
        lstKonum.Baslik = "Bulunduğu yer";
        lstKonum.Zorunlu = true;
        lstKonum.YerTutucu = "Konum seçin";
        lstKonum.Name = "lstKonum";
        lstKonum.TabIndex = 20;
        //
        // lstFiziksel
        //
        lstFiziksel.Dock = DockStyle.Fill;
        lstFiziksel.Baslik = "Fiziksel durumu";
        lstFiziksel.Name = "lstFiziksel";
        lstFiziksel.TabIndex = 21;
        //
        // secTarih
        //
        secTarih.Dock = DockStyle.Fill;
        secTarih.Baslik = "Bulunduğu tarih";
        secTarih.Zorunlu = true;
        secTarih.Name = "secTarih";
        secTarih.TabIndex = 22;
        //
        // txtSaat
        //
        txtSaat.Dock = DockStyle.Fill;
        txtSaat.Baslik = "Bulunduğu saat";
        txtSaat.YerTutucu = "14:30";
        txtSaat.Ikon = Tema.Ikon.SaatDuvar;
        txtSaat.EnFazlaKarakter = 5;
        txtSaat.Name = "txtSaat";
        txtSaat.TabIndex = 23;
        //
        // txtBulan
        //
        txtBulan.Dock = DockStyle.Fill;
        txtBulan.Baslik = "Bulan kişinin adı";
        txtBulan.Ikon = Tema.Ikon.Kisi;
        txtBulan.EnFazlaKarakter = 200;
        txtBulan.Name = "txtBulan";
        txtBulan.TabIndex = 24;
        //
        // txtBulanTelefon
        //
        txtBulanTelefon.Dock = DockStyle.Fill;
        txtBulanTelefon.Baslik = "Bulan kişinin telefonu";
        txtBulanTelefon.Ikon = Tema.Ikon.Telefon;
        txtBulanTelefon.EnFazlaKarakter = 50;
        txtBulanTelefon.Name = "txtBulanTelefon";
        txtBulanTelefon.TabIndex = 25;
        //
        // lstDolap
        //
        lstDolap.Dock = DockStyle.Fill;
        lstDolap.Baslik = "Depo dolabı";
        lstDolap.SecimDegisti += lstDolap_SecimDegisti;
        lstDolap.Name = "lstDolap";
        lstDolap.TabIndex = 26;
        //
        // lstBolme
        //
        lstBolme.Dock = DockStyle.Fill;
        lstBolme.Baslik = "Bölme";
        lstBolme.YerTutucu = "Bölme seçin";
        lstBolme.Name = "lstBolme";
        lstBolme.TabIndex = 27;
        //
        // tabloSag
        //
        tabloSag.Controls.Add(lblFoto, 0, 0);
        tabloSag.Controls.Add(kutuFoto, 0, 1);
        tabloSag.Controls.Add(akisFoto, 0, 2);
        tabloSag.Controls.Add(oneriRenk, 0, 3);
        tabloSag.Controls.Add(lstRenk, 0, 4);
        tabloSag.Controls.Add(txtOzellik, 0, 5);
        tabloSag.Controls.Add(txtAciklama, 0, 6);
        tabloSag.Dock = DockStyle.Top;
        tabloSag.AutoSize = true;
        tabloSag.ColumnCount = 1;
        tabloSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabloSag.RowCount = 7;
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 196F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
        tabloSag.Margin = new Padding(0, 0, 0, 0);
        tabloSag.Name = "tabloSag";
        tabloSag.TabIndex = 28;
        //
        // lblFoto
        //
        lblFoto.Stil = Kontroller.EtiketStili.Kalin;
        lblFoto.Text = "Fotoğraf";
        lblFoto.Name = "lblFoto";
        lblFoto.TabIndex = 29;
        //
        // kutuFoto
        //
        kutuFoto.Dock = DockStyle.Fill;
        kutuFoto.Margin = new Padding(0, 0, 16, 8);
        kutuFoto.FotografDegisti += kutuFoto_FotografDegisti;
        kutuFoto.Name = "kutuFoto";
        kutuFoto.TabIndex = 30;
        //
        // akisFoto
        //
        akisFoto.Controls.Add(btnFotoSec);
        akisFoto.Controls.Add(btnKamera);
        akisFoto.Controls.Add(btnFotoKaldir);
        akisFoto.Dock = DockStyle.Fill;
        akisFoto.WrapContents = false;
        akisFoto.Margin = new Padding(0, 0, 0, 0);
        akisFoto.Name = "akisFoto";
        akisFoto.TabIndex = 31;
        //
        // btnFotoSec
        //
        btnFotoSec.Text = "Seç";
        btnFotoSec.Ikon = Tema.Ikon.Klasor;
        btnFotoSec.Stil = Kontroller.ButonStili.Ikincil;
        btnFotoSec.Size = new Size(84, 38);
        btnFotoSec.Margin = new Padding(0, 0, 6, 0);
        btnFotoSec.Click += btnFotoSec_Click;
        btnFotoSec.Name = "btnFotoSec";
        btnFotoSec.TabIndex = 32;
        //
        // btnKamera
        //
        btnKamera.Text = "Kamera";
        btnKamera.Ikon = Tema.Ikon.Kamera;
        btnKamera.Stil = Kontroller.ButonStili.Ikincil;
        btnKamera.Size = new Size(106, 38);
        btnKamera.Margin = new Padding(0, 0, 6, 0);
        btnKamera.Click += btnKamera_Click;
        btnKamera.Name = "btnKamera";
        btnKamera.TabIndex = 33;
        //
        // btnFotoKaldir
        //
        btnFotoKaldir.Text = "Kaldır";
        btnFotoKaldir.Ikon = Tema.Ikon.Cop;
        btnFotoKaldir.Stil = Kontroller.ButonStili.Saydam;
        btnFotoKaldir.Size = new Size(96, 38);
        btnFotoKaldir.Margin = new Padding(0, 0, 0, 0);
        btnFotoKaldir.Click += btnFotoKaldir_Click;
        btnFotoKaldir.Name = "btnFotoKaldir";
        btnFotoKaldir.TabIndex = 34;
        //
        // oneriRenk
        //
        oneriRenk.Dock = DockStyle.Fill;
        oneriRenk.Margin = new Padding(0, 0, 16, 8);
        oneriRenk.Kullanildi += oneriRenk_Kullanildi;
        oneriRenk.Name = "oneriRenk";
        oneriRenk.TabIndex = 35;
        //
        // lstRenk
        //
        lstRenk.Dock = DockStyle.Fill;
        lstRenk.Baslik = "Renk";
        lstRenk.Name = "lstRenk";
        lstRenk.TabIndex = 36;
        //
        // txtOzellik
        //
        txtOzellik.Dock = DockStyle.Fill;
        txtOzellik.Baslik = "Ayırt edici özellikler";
        txtOzellik.CokSatirli = true;
        txtOzellik.EnFazlaKarakter = 2000;
        txtOzellik.Name = "txtOzellik";
        txtOzellik.TabIndex = 37;
        //
        // txtAciklama
        //
        txtAciklama.Dock = DockStyle.Fill;
        txtAciklama.Baslik = "Açıklama";
        txtAciklama.CokSatirli = true;
        txtAciklama.EnFazlaKarakter = 2000;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.TabIndex = 38;
        //
        // FrmEsyaEkle — yeni kayıt ve düzenleme
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(980, 728);
        MinimumSize = new Size(820, 560);
        Text = "Eşya Kaydı";
        FormBorderStyle = FormBorderStyle.Sizable;
        Controls.Add(pnlKaydir);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Name = "FrmEsyaEkle";
        akisFoto.ResumeLayout(false);
        akisFoto.PerformLayout();
        tabloSag.ResumeLayout(false);
        tabloSag.PerformLayout();
        tabloSol.ResumeLayout(false);
        tabloSol.PerformLayout();
        tabloGovde.ResumeLayout(false);
        tabloGovde.PerformLayout();
        pnlKaydir.ResumeLayout(false);
        pnlKaydir.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        akisSol.ResumeLayout(false);
        akisSol.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlUst;
    private Kontroller.Etiket lblKayitNo;
    private Kontroller.Etiket lblBaslik;
    private Kontroller.RenkliPanel pnlAlt;
    private FlowLayoutPanel akisSol;
    private Kontroller.ModernButon btnIptal;
    private Kontroller.ModernButon btnTemizle;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnKaydetYeni;
    private Kontroller.ModernButon btnKaydet;
    private Kontroller.RenkliPanel pnlKaydir;
    private TableLayoutPanel tabloGovde;
    private TableLayoutPanel tabloSol;
    private Kontroller.SecimKarti secStandart;
    private Kontroller.SecimKarti secDegerli;
    private Kontroller.ModernMetinKutusu txtAd;
    private Kontroller.ModernAcilirListe lstKategori;
    private Kontroller.ModernMetinKutusu txtMarka;
    private Kontroller.ModernMetinKutusu txtModel;
    private Kontroller.ModernMetinKutusu txtSeriNo;
    private Kontroller.ModernAcilirListe lstKonum;
    private Kontroller.ModernAcilirListe lstFiziksel;
    private Kontroller.ModernTarihSecici secTarih;
    private Kontroller.ModernMetinKutusu txtSaat;
    private Kontroller.ModernMetinKutusu txtBulan;
    private Kontroller.ModernMetinKutusu txtBulanTelefon;
    private Kontroller.ModernAcilirListe lstDolap;
    private Kontroller.ModernAcilirListe lstBolme;
    private TableLayoutPanel tabloSag;
    private Kontroller.Etiket lblFoto;
    private Kontroller.FotografKutusu kutuFoto;
    private FlowLayoutPanel akisFoto;
    private Kontroller.ModernButon btnFotoSec;
    private Kontroller.ModernButon btnKamera;
    private Kontroller.ModernButon btnFotoKaldir;
    private Kontroller.RenkOnerisi oneriRenk;
    private Kontroller.ModernAcilirListe lstRenk;
    private Kontroller.ModernMetinKutusu txtOzellik;
    private Kontroller.ModernMetinKutusu txtAciklama;
}
