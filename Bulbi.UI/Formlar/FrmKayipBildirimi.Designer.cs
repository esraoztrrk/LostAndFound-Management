namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmKayipBildirimi.cs dosyasında yazılıdır.
partial class FrmKayipBildirimi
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
        lblBildirimNo = new Kontroller.Etiket();
        lblBaslik = new Kontroller.Etiket();
        pnlAlt = new Kontroller.RenkliPanel();
        akisSol = new FlowLayoutPanel();
        btnIptal = new Kontroller.ModernButon();
        btnBildirimiKapat = new Kontroller.ModernButon();
        akisSag = new FlowLayoutPanel();
        btnKaydet = new Kontroller.ModernButon();
        pnlKaydir = new Kontroller.RenkliPanel();
        tabloGovde = new TableLayoutPanel();
        tabloSol = new TableLayoutPanel();
        txtBildiren = new Kontroller.ModernMetinKutusu();
        txtTelefon = new Kontroller.ModernMetinKutusu();
        txtEposta = new Kontroller.ModernMetinKutusu();
        txtEsyaAdi = new Kontroller.ModernMetinKutusu();
        lstKategori = new Kontroller.ModernAcilirListe();
        lstRenk = new Kontroller.ModernAcilirListe();
        txtMarka = new Kontroller.ModernMetinKutusu();
        txtModel = new Kontroller.ModernMetinKutusu();
        lstKonum = new Kontroller.ModernAcilirListe();
        secTarih = new Kontroller.ModernTarihSecici();
        bilgi = new Kontroller.BilgiKutusu();
        tabloSag = new TableLayoutPanel();
        lblFoto = new Kontroller.Etiket();
        kutuFoto = new Kontroller.FotografKutusu();
        akisFoto = new FlowLayoutPanel();
        btnFotoSec = new Kontroller.ModernButon();
        btnFotoKaldir = new Kontroller.ModernButon();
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
        pnlUst.Controls.Add(lblBildirimNo);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 64;
        pnlUst.AltCizgi = true;
        pnlUst.Padding = new Padding(24, 0, 24, 0);
        pnlUst.Name = "pnlUst";
        pnlUst.TabIndex = 0;
        //
        // lblBildirimNo
        //
        lblBildirimNo.Dock = DockStyle.Right;
        lblBildirimNo.AutoSize = false;
        lblBildirimNo.Width = 250;
        lblBildirimNo.Stil = Kontroller.EtiketStili.Vurgu;
        lblBildirimNo.TextAlign = ContentAlignment.MiddleRight;
        lblBildirimNo.Name = "lblBildirimNo";
        lblBildirimNo.TabIndex = 1;
        //
        // lblBaslik
        //
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.AutoSize = false;
        lblBaslik.Stil = Kontroller.EtiketStili.AltBaslik;
        lblBaslik.Text = "Yeni kayıp bildirimi";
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
        akisSol.Controls.Add(btnBildirimiKapat);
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
        // btnBildirimiKapat
        //
        btnBildirimiKapat.Text = "Bildirimi Kapat";
        btnBildirimiKapat.Ikon = Tema.Ikon.OnayDaire;
        btnBildirimiKapat.Stil = Kontroller.ButonStili.Saydam;
        btnBildirimiKapat.Size = new Size(170, 42);
        btnBildirimiKapat.Visible = false;
        btnBildirimiKapat.Click += btnBildirimiKapat_Click;
        btnBildirimiKapat.Name = "btnBildirimiKapat";
        btnBildirimiKapat.TabIndex = 6;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnKaydet);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 7;
        //
        // btnKaydet
        //
        btnKaydet.Text = "Kaydet";
        btnKaydet.Ikon = Tema.Ikon.Kaydet;
        btnKaydet.Size = new Size(130, 42);
        btnKaydet.Margin = new Padding(0, 0, 0, 0);
        btnKaydet.Click += btnKaydet_Click;
        btnKaydet.Name = "btnKaydet";
        btnKaydet.TabIndex = 8;
        //
        // pnlKaydir
        //
        pnlKaydir.Controls.Add(tabloGovde);
        pnlKaydir.Dock = DockStyle.Fill;
        pnlKaydir.AutoScroll = true;
        pnlKaydir.Padding = new Padding(24, 18, 8, 0);
        pnlKaydir.Name = "pnlKaydir";
        pnlKaydir.TabIndex = 9;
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
        tabloGovde.TabIndex = 10;
        //
        // tabloSol
        //
        tabloSol.Controls.Add(txtBildiren, 0, 0);
        tabloSol.Controls.Add(txtTelefon, 1, 0);
        tabloSol.Controls.Add(txtEposta, 0, 1);
        tabloSol.Controls.Add(txtEsyaAdi, 1, 1);
        tabloSol.Controls.Add(lstKategori, 0, 2);
        tabloSol.Controls.Add(lstRenk, 1, 2);
        tabloSol.Controls.Add(txtMarka, 0, 3);
        tabloSol.Controls.Add(txtModel, 1, 3);
        tabloSol.Controls.Add(lstKonum, 0, 4);
        tabloSol.Controls.Add(secTarih, 1, 4);
        tabloSol.Controls.Add(bilgi, 0, 5);
        tabloSol.SetColumnSpan(bilgi, 2);
        tabloSol.Dock = DockStyle.Top;
        tabloSol.AutoSize = true;
        tabloSol.ColumnCount = 2;
        tabloSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloSol.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloSol.RowCount = 6;
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
        tabloSol.Margin = new Padding(0, 0, 0, 0);
        tabloSol.Name = "tabloSol";
        tabloSol.TabIndex = 11;
        //
        // txtBildiren
        //
        txtBildiren.Dock = DockStyle.Fill;
        txtBildiren.Baslik = "Bildiren kişinin adı soyadı";
        txtBildiren.Zorunlu = true;
        txtBildiren.Ikon = Tema.Ikon.Kisi;
        txtBildiren.EnFazlaKarakter = 200;
        txtBildiren.Name = "txtBildiren";
        txtBildiren.TabIndex = 12;
        //
        // txtTelefon
        //
        txtTelefon.Dock = DockStyle.Fill;
        txtTelefon.Baslik = "Telefon";
        txtTelefon.Ikon = Tema.Ikon.Telefon;
        txtTelefon.EnFazlaKarakter = 50;
        txtTelefon.Name = "txtTelefon";
        txtTelefon.TabIndex = 13;
        //
        // txtEposta
        //
        txtEposta.Dock = DockStyle.Fill;
        txtEposta.Baslik = "E-posta";
        txtEposta.Ikon = Tema.Ikon.Eposta;
        txtEposta.EnFazlaKarakter = 200;
        txtEposta.Name = "txtEposta";
        txtEposta.TabIndex = 14;
        //
        // txtEsyaAdi
        //
        txtEsyaAdi.Dock = DockStyle.Fill;
        txtEsyaAdi.Baslik = "Kaybolan eşya";
        txtEsyaAdi.Zorunlu = true;
        txtEsyaAdi.YerTutucu = "Örnek: JBL kulaklık";
        txtEsyaAdi.EnFazlaKarakter = 200;
        txtEsyaAdi.Name = "txtEsyaAdi";
        txtEsyaAdi.TabIndex = 15;
        //
        // lstKategori
        //
        lstKategori.Dock = DockStyle.Fill;
        lstKategori.Baslik = "Kategori";
        lstKategori.Name = "lstKategori";
        lstKategori.TabIndex = 16;
        //
        // lstRenk
        //
        lstRenk.Dock = DockStyle.Fill;
        lstRenk.Baslik = "Renk";
        lstRenk.Name = "lstRenk";
        lstRenk.TabIndex = 17;
        //
        // txtMarka
        //
        txtMarka.Dock = DockStyle.Fill;
        txtMarka.Baslik = "Marka";
        txtMarka.EnFazlaKarakter = 200;
        txtMarka.Name = "txtMarka";
        txtMarka.TabIndex = 18;
        //
        // txtModel
        //
        txtModel.Dock = DockStyle.Fill;
        txtModel.Baslik = "Model";
        txtModel.EnFazlaKarakter = 200;
        txtModel.Name = "txtModel";
        txtModel.TabIndex = 19;
        //
        // lstKonum
        //
        lstKonum.Dock = DockStyle.Fill;
        lstKonum.Baslik = "Kaybolduğu yer";
        lstKonum.Name = "lstKonum";
        lstKonum.TabIndex = 20;
        //
        // secTarih
        //
        secTarih.Dock = DockStyle.Fill;
        secTarih.Baslik = "Kaybolduğu tarih";
        secTarih.Zorunlu = true;
        secTarih.Name = "secTarih";
        secTarih.TabIndex = 21;
        //
        // bilgi
        //
        bilgi.Dock = DockStyle.Fill;
        bilgi.Margin = new Padding(0, 6, 16, 20);
        bilgi.Text = "Kaydedince bekleyen eşyalarla otomatik karşılaştırılır. Benzer eşya varsa Eşleşmeler sayfasında görünür.";
        bilgi.Name = "bilgi";
        bilgi.TabIndex = 22;
        //
        // tabloSag
        //
        tabloSag.Controls.Add(lblFoto, 0, 0);
        tabloSag.Controls.Add(kutuFoto, 0, 1);
        tabloSag.Controls.Add(akisFoto, 0, 2);
        tabloSag.Controls.Add(txtOzellik, 0, 3);
        tabloSag.Controls.Add(txtAciklama, 0, 4);
        tabloSag.Dock = DockStyle.Top;
        tabloSag.AutoSize = true;
        tabloSag.ColumnCount = 1;
        tabloSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tabloSag.RowCount = 5;
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 186F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 136F));
        tabloSag.Margin = new Padding(0, 0, 0, 0);
        tabloSag.Name = "tabloSag";
        tabloSag.TabIndex = 23;
        //
        // lblFoto
        //
        lblFoto.Stil = Kontroller.EtiketStili.Kalin;
        lblFoto.Text = "Fotoğraf";
        lblFoto.Name = "lblFoto";
        lblFoto.TabIndex = 24;
        //
        // kutuFoto
        //
        kutuFoto.Dock = DockStyle.Fill;
        kutuFoto.Margin = new Padding(0, 0, 16, 8);
        kutuFoto.Name = "kutuFoto";
        kutuFoto.TabIndex = 25;
        //
        // akisFoto
        //
        akisFoto.Controls.Add(btnFotoSec);
        akisFoto.Controls.Add(btnFotoKaldir);
        akisFoto.Dock = DockStyle.Fill;
        akisFoto.WrapContents = false;
        akisFoto.Margin = new Padding(0, 0, 0, 0);
        akisFoto.Name = "akisFoto";
        akisFoto.TabIndex = 26;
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
        btnFotoSec.TabIndex = 27;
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
        btnFotoKaldir.TabIndex = 28;
        //
        // txtOzellik
        //
        txtOzellik.Dock = DockStyle.Fill;
        txtOzellik.Baslik = "Ayırt edici özellikler";
        txtOzellik.CokSatirli = true;
        txtOzellik.EnFazlaKarakter = 2000;
        txtOzellik.Name = "txtOzellik";
        txtOzellik.TabIndex = 29;
        //
        // txtAciklama
        //
        txtAciklama.Dock = DockStyle.Fill;
        txtAciklama.Baslik = "Açıklama";
        txtAciklama.CokSatirli = true;
        txtAciklama.EnFazlaKarakter = 2000;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.TabIndex = 30;
        //
        // FrmKayipBildirimi — eşyasını kaybeden kişinin bildirimi
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(940, 690);
        MinimumSize = new Size(800, 540);
        Text = "Kayıp Bildirimi";
        FormBorderStyle = FormBorderStyle.Sizable;
        Controls.Add(pnlKaydir);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Name = "FrmKayipBildirimi";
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
    private Kontroller.Etiket lblBildirimNo;
    private Kontroller.Etiket lblBaslik;
    private Kontroller.RenkliPanel pnlAlt;
    private FlowLayoutPanel akisSol;
    private Kontroller.ModernButon btnIptal;
    private Kontroller.ModernButon btnBildirimiKapat;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnKaydet;
    private Kontroller.RenkliPanel pnlKaydir;
    private TableLayoutPanel tabloGovde;
    private TableLayoutPanel tabloSol;
    private Kontroller.ModernMetinKutusu txtBildiren;
    private Kontroller.ModernMetinKutusu txtTelefon;
    private Kontroller.ModernMetinKutusu txtEposta;
    private Kontroller.ModernMetinKutusu txtEsyaAdi;
    private Kontroller.ModernAcilirListe lstKategori;
    private Kontroller.ModernAcilirListe lstRenk;
    private Kontroller.ModernMetinKutusu txtMarka;
    private Kontroller.ModernMetinKutusu txtModel;
    private Kontroller.ModernAcilirListe lstKonum;
    private Kontroller.ModernTarihSecici secTarih;
    private Kontroller.BilgiKutusu bilgi;
    private TableLayoutPanel tabloSag;
    private Kontroller.Etiket lblFoto;
    private Kontroller.FotografKutusu kutuFoto;
    private FlowLayoutPanel akisFoto;
    private Kontroller.ModernButon btnFotoSec;
    private Kontroller.ModernButon btnFotoKaldir;
    private Kontroller.ModernMetinKutusu txtOzellik;
    private Kontroller.ModernMetinKutusu txtAciklama;
}
