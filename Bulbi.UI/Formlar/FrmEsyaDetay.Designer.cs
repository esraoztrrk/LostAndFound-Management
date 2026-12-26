namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmEsyaDetay.cs dosyasında yazılıdır.
partial class FrmEsyaDetay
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
        pnlAlt = new Kontroller.RenkliPanel();
        akisSol = new FlowLayoutPanel();
        btnSil = new Kontroller.ModernButon();
        btnPdf = new Kontroller.ModernButon();
        akisSag = new FlowLayoutPanel();
        btnKapat = new Kontroller.ModernButon();
        btnDuzenle = new Kontroller.ModernButon();
        btnTeslim = new Kontroller.ModernButon();
        pnlSol = new Kontroller.RenkliPanel();
        kutuFoto = new Kontroller.FotografKutusu();
        pnlKaydir = new Kontroller.RenkliPanel();
        lblAd = new Kontroller.Etiket();
        lblNo = new Kontroller.Etiket();
        akisRozet = new FlowLayoutPanel();
        rozetDurum = new Kontroller.DurumEtiketi();
        rozetTur = new Kontroller.DurumEtiketi();
        lstBilgi = new Kontroller.BilgiListesi();
        kutuTeslim = new Kontroller.BilgiKutusu();
        lblGecmis = new Kontroller.Etiket();
        lstGecmis = new Kontroller.KayitListesi();
        pnlAlt.SuspendLayout();
        akisSol.SuspendLayout();
        akisSag.SuspendLayout();
        pnlSol.SuspendLayout();
        pnlKaydir.SuspendLayout();
        akisRozet.SuspendLayout();
        SuspendLayout();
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
        pnlAlt.TabIndex = 0;
        //
        // akisSol
        //
        akisSol.Controls.Add(btnSil);
        akisSol.Controls.Add(btnPdf);
        akisSol.Dock = DockStyle.Left;
        akisSol.AutoSize = true;
        akisSol.WrapContents = false;
        akisSol.Name = "akisSol";
        akisSol.TabIndex = 1;
        //
        // btnSil
        //
        btnSil.Text = "Sil";
        btnSil.Ikon = Tema.Ikon.Cop;
        btnSil.Stil = Kontroller.ButonStili.Saydam;
        btnSil.Size = new Size(84, 42);
        btnSil.Click += btnSil_Click;
        btnSil.Name = "btnSil";
        btnSil.TabIndex = 2;
        //
        // btnPdf
        //
        btnPdf.Text = "PDF Oluştur";
        btnPdf.Ikon = Tema.Ikon.Pdf;
        btnPdf.Stil = Kontroller.ButonStili.Saydam;
        btnPdf.Size = new Size(140, 42);
        btnPdf.Click += btnPdf_Click;
        btnPdf.Name = "btnPdf";
        btnPdf.TabIndex = 3;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnKapat);
        akisSag.Controls.Add(btnDuzenle);
        akisSag.Controls.Add(btnTeslim);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 4;
        //
        // btnKapat
        //
        btnKapat.Text = "Kapat";
        btnKapat.Stil = Kontroller.ButonStili.Ikincil;
        btnKapat.Size = new Size(92, 42);
        btnKapat.Click += btnKapat_Click;
        btnKapat.Name = "btnKapat";
        btnKapat.TabIndex = 5;
        //
        // btnDuzenle
        //
        btnDuzenle.Text = "Düzenle";
        btnDuzenle.Ikon = Tema.Ikon.Kalem;
        btnDuzenle.Stil = Kontroller.ButonStili.Ikincil;
        btnDuzenle.Size = new Size(124, 42);
        btnDuzenle.Click += btnDuzenle_Click;
        btnDuzenle.Name = "btnDuzenle";
        btnDuzenle.TabIndex = 6;
        //
        // btnTeslim
        //
        btnTeslim.Text = "Teslim Et";
        btnTeslim.Ikon = Tema.Ikon.Teslim;
        btnTeslim.Size = new Size(140, 42);
        btnTeslim.Margin = new Padding(0, 0, 0, 0);
        btnTeslim.Click += btnTeslim_Click;
        btnTeslim.Name = "btnTeslim";
        btnTeslim.TabIndex = 7;
        //
        // pnlSol
        //
        pnlSol.Controls.Add(kutuFoto);
        pnlSol.Dock = DockStyle.Left;
        pnlSol.Width = 356;
        pnlSol.Padding = new Padding(24, 24, 0, 16);
        pnlSol.Name = "pnlSol";
        pnlSol.TabIndex = 8;
        //
        // kutuFoto
        //
        kutuFoto.Dock = DockStyle.Fill;
        kutuFoto.SaltOkunur = true;
        kutuFoto.Name = "kutuFoto";
        kutuFoto.TabIndex = 9;
        //
        // pnlKaydir
        //
        pnlKaydir.Controls.Add(lstGecmis);
        pnlKaydir.Controls.Add(lblGecmis);
        pnlKaydir.Controls.Add(kutuTeslim);
        pnlKaydir.Controls.Add(lstBilgi);
        pnlKaydir.Controls.Add(akisRozet);
        pnlKaydir.Controls.Add(lblNo);
        pnlKaydir.Controls.Add(lblAd);
        pnlKaydir.Dock = DockStyle.Fill;
        pnlKaydir.AutoScroll = true;
        pnlKaydir.Padding = new Padding(28, 20, 20, 12);
        pnlKaydir.Name = "pnlKaydir";
        pnlKaydir.TabIndex = 10;
        //
        // lblAd
        //
        lblAd.Dock = DockStyle.Top;
        lblAd.AutoSize = false;
        lblAd.Height = 40;
        lblAd.Stil = Kontroller.EtiketStili.SayfaBasligi;
        lblAd.Name = "lblAd";
        lblAd.TabIndex = 11;
        //
        // lblNo
        //
        lblNo.Dock = DockStyle.Top;
        lblNo.AutoSize = false;
        lblNo.Height = 24;
        lblNo.Stil = Kontroller.EtiketStili.Yardimci;
        lblNo.Padding = new Padding(3, 0, 0, 0);
        lblNo.Name = "lblNo";
        lblNo.TabIndex = 12;
        //
        // akisRozet
        //
        akisRozet.Controls.Add(rozetDurum);
        akisRozet.Controls.Add(rozetTur);
        akisRozet.Dock = DockStyle.Top;
        akisRozet.Height = 42;
        akisRozet.Padding = new Padding(2, 6, 0, 0);
        akisRozet.Name = "akisRozet";
        akisRozet.TabIndex = 13;
        //
        // rozetDurum
        //
        rozetDurum.Size = new Size(134, 26);
        rozetDurum.Margin = new Padding(0, 0, 8, 0);
        rozetDurum.Name = "rozetDurum";
        rozetDurum.TabIndex = 14;
        //
        // rozetTur
        //
        rozetTur.Size = new Size(150, 26);
        rozetTur.Margin = new Padding(0, 0, 0, 0);
        rozetTur.Name = "rozetTur";
        rozetTur.TabIndex = 15;
        //
        // lstBilgi
        //
        lstBilgi.Dock = DockStyle.Top;
        lstBilgi.Sutun = 2;
        lstBilgi.Name = "lstBilgi";
        lstBilgi.TabIndex = 16;
        //
        // kutuTeslim
        //
        kutuTeslim.Dock = DockStyle.Top;
        kutuTeslim.Height = 64;
        kutuTeslim.Visible = false;
        kutuTeslim.Name = "kutuTeslim";
        kutuTeslim.TabIndex = 17;
        //
        // lblGecmis
        //
        lblGecmis.Dock = DockStyle.Top;
        lblGecmis.AutoSize = false;
        lblGecmis.Height = 44;
        lblGecmis.Stil = Kontroller.EtiketStili.AltBaslik;
        lblGecmis.Text = "İşlem geçmişi";
        lblGecmis.TextAlign = ContentAlignment.BottomLeft;
        lblGecmis.Name = "lblGecmis";
        lblGecmis.TabIndex = 18;
        //
        // lstGecmis
        //
        lstGecmis.Dock = DockStyle.Top;
        lstGecmis.ZamanCizelgesi = true;
        lstGecmis.Name = "lstGecmis";
        lstGecmis.TabIndex = 19;
        //
        // FrmEsyaDetay — eşyanın bütün bilgileri
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(1000, 700);
        MinimumSize = new Size(860, 560);
        Text = "Eşya Detayı";
        FormBorderStyle = FormBorderStyle.Sizable;
        Controls.Add(pnlKaydir);
        Controls.Add(pnlSol);
        Controls.Add(pnlAlt);
        Name = "FrmEsyaDetay";
        akisRozet.ResumeLayout(false);
        akisRozet.PerformLayout();
        pnlKaydir.ResumeLayout(false);
        pnlKaydir.PerformLayout();
        pnlSol.ResumeLayout(false);
        pnlSol.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        akisSol.ResumeLayout(false);
        akisSol.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlAlt;
    private FlowLayoutPanel akisSol;
    private Kontroller.ModernButon btnSil;
    private Kontroller.ModernButon btnPdf;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnKapat;
    private Kontroller.ModernButon btnDuzenle;
    private Kontroller.ModernButon btnTeslim;
    private Kontroller.RenkliPanel pnlSol;
    private Kontroller.FotografKutusu kutuFoto;
    private Kontroller.RenkliPanel pnlKaydir;
    private Kontroller.Etiket lblAd;
    private Kontroller.Etiket lblNo;
    private FlowLayoutPanel akisRozet;
    private Kontroller.DurumEtiketi rozetDurum;
    private Kontroller.DurumEtiketi rozetTur;
    private Kontroller.BilgiListesi lstBilgi;
    private Kontroller.BilgiKutusu kutuTeslim;
    private Kontroller.Etiket lblGecmis;
    private Kontroller.KayitListesi lstGecmis;
}
