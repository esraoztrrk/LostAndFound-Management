namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaTeslimler.cs dosyasında yazılıdır.
partial class SayfaTeslimler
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
        secBaslangic = new Kontroller.ModernTarihSecici();
        secBitis = new Kontroller.ModernTarihSecici();
        btnExcel = new Kontroller.ModernButon();
        btnYazdir = new Kontroller.ModernButon();
        txtArama = new Kontroller.ModernMetinKutusu();
        lblSayi = new Kontroller.Etiket();
        kartTablo = new Kontroller.Kart();
        tablo = new Kontroller.ModernTablo();
        bos = new Kontroller.BosDurum();
        pnlArac.SuspendLayout();
        akisSag.SuspendLayout();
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
        akisSag.Controls.Add(secBaslangic);
        akisSag.Controls.Add(secBitis);
        akisSag.Controls.Add(btnExcel);
        akisSag.Controls.Add(btnYazdir);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 2;
        //
        // secBaslangic
        //
        secBaslangic.Size = new Size(158, 42);
        secBaslangic.YerTutucu = "Başlangıç";
        secBaslangic.BosOlabilir = true;
        secBaslangic.Margin = new Padding(10, 0, 6, 0);
        secBaslangic.DegerDegisti += Tarih_Degisti;
        secBaslangic.Name = "secBaslangic";
        secBaslangic.TabIndex = 3;
        //
        // secBitis
        //
        secBitis.Size = new Size(158, 42);
        secBitis.YerTutucu = "Bitiş";
        secBitis.BosOlabilir = true;
        secBitis.Margin = new Padding(0, 0, 10, 0);
        secBitis.DegerDegisti += Tarih_Degisti;
        secBitis.Name = "secBitis";
        secBitis.TabIndex = 4;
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
        btnExcel.TabIndex = 5;
        //
        // btnYazdir
        //
        btnYazdir.Text = "Yazdır";
        btnYazdir.Ikon = Tema.Ikon.Yazici;
        btnYazdir.Stil = Kontroller.ButonStili.Ikincil;
        btnYazdir.Size = new Size(108, 42);
        btnYazdir.Margin = new Padding(0, 0, 0, 0);
        btnYazdir.Click += btnYazdir_Click;
        btnYazdir.Name = "btnYazdir";
        btnYazdir.TabIndex = 6;
        //
        // txtArama
        //
        txtArama.Dock = DockStyle.Top;
        txtArama.Height = 42;
        txtArama.Ikon = Tema.Ikon.Ara;
        txtArama.YerTutucu = "Eşya, kayıt no veya kişi...";
        txtArama.TextChanged += txtArama_TextChanged;
        txtArama.Name = "txtArama";
        txtArama.TabIndex = 7;
        //
        // lblSayi
        //
        lblSayi.Dock = DockStyle.Top;
        lblSayi.AutoSize = false;
        lblSayi.Height = 26;
        lblSayi.Stil = Kontroller.EtiketStili.Yardimci;
        lblSayi.Padding = new Padding(2, 0, 0, 0);
        lblSayi.Name = "lblSayi";
        lblSayi.TabIndex = 8;
        //
        // kartTablo
        //
        kartTablo.Controls.Add(tablo);
        kartTablo.Dock = DockStyle.Fill;
        kartTablo.Padding = new Padding(6, 8, 10, 12);
        kartTablo.Name = "kartTablo";
        kartTablo.TabIndex = 9;
        //
        // tablo
        //
        tablo.Dock = DockStyle.Fill;
        tablo.SatirAcildi += tablo_SatirAcildi;
        tablo.Name = "tablo";
        tablo.TabIndex = 10;
        //
        // bos
        //
        bos.Dock = DockStyle.Fill;
        bos.Visible = false;
        bos.Name = "bos";
        bos.TabIndex = 11;
        //
        // SayfaTeslimler — teslim geçmişi
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(bos);
        Controls.Add(kartTablo);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Name = "SayfaTeslimler";
        kartTablo.ResumeLayout(false);
        kartTablo.PerformLayout();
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
    private Kontroller.ModernTarihSecici secBaslangic;
    private Kontroller.ModernTarihSecici secBitis;
    private Kontroller.ModernButon btnExcel;
    private Kontroller.ModernButon btnYazdir;
    private Kontroller.ModernMetinKutusu txtArama;
    private Kontroller.Etiket lblSayi;
    private Kontroller.Kart kartTablo;
    private Kontroller.ModernTablo tablo;
    private Kontroller.BosDurum bos;
}
