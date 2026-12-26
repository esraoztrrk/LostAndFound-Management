namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaKayiplar.cs dosyasında yazılıdır.
partial class SayfaKayiplar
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
        btnAcik = new Kontroller.ModernButon();
        btnKapali = new Kontroller.ModernButon();
        btnHepsi = new Kontroller.ModernButon();
        btnYeni = new Kontroller.ModernButon();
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
        akisSag.Controls.Add(btnAcik);
        akisSag.Controls.Add(btnKapali);
        akisSag.Controls.Add(btnHepsi);
        akisSag.Controls.Add(btnYeni);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 2;
        //
        // btnAcik
        //
        btnAcik.Text = "Açık";
        btnAcik.Stil = Kontroller.ButonStili.Ikincil;
        btnAcik.Secili = true;
        btnAcik.Size = new Size(76, 42);
        btnAcik.Margin = new Padding(10, 0, 4, 0);
        btnAcik.Click += Durum_Click;
        btnAcik.Name = "btnAcik";
        btnAcik.TabIndex = 3;
        //
        // btnKapali
        //
        btnKapali.Text = "Kapalı";
        btnKapali.Stil = Kontroller.ButonStili.Ikincil;
        btnKapali.Size = new Size(86, 42);
        btnKapali.Margin = new Padding(0, 0, 4, 0);
        btnKapali.Click += Durum_Click;
        btnKapali.Name = "btnKapali";
        btnKapali.TabIndex = 4;
        //
        // btnHepsi
        //
        btnHepsi.Text = "Hepsi";
        btnHepsi.Stil = Kontroller.ButonStili.Ikincil;
        btnHepsi.Size = new Size(82, 42);
        btnHepsi.Margin = new Padding(0, 0, 10, 0);
        btnHepsi.Click += Durum_Click;
        btnHepsi.Name = "btnHepsi";
        btnHepsi.TabIndex = 5;
        //
        // btnYeni
        //
        btnYeni.Text = "Yeni Bildirim";
        btnYeni.Ikon = Tema.Ikon.Arti;
        btnYeni.Size = new Size(158, 42);
        btnYeni.Margin = new Padding(0, 0, 0, 0);
        btnYeni.Click += btnYeni_Click;
        btnYeni.Name = "btnYeni";
        btnYeni.TabIndex = 6;
        //
        // txtArama
        //
        txtArama.Dock = DockStyle.Top;
        txtArama.Height = 42;
        txtArama.Ikon = Tema.Ikon.Ara;
        txtArama.YerTutucu = "Eşya, kişi veya bildirim no yazın...";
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
        // SayfaKayiplar — kayıp bildirimleri
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(bos);
        Controls.Add(kartTablo);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Name = "SayfaKayiplar";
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
    private Kontroller.ModernButon btnAcik;
    private Kontroller.ModernButon btnKapali;
    private Kontroller.ModernButon btnHepsi;
    private Kontroller.ModernButon btnYeni;
    private Kontroller.ModernMetinKutusu txtArama;
    private Kontroller.Etiket lblSayi;
    private Kontroller.Kart kartTablo;
    private Kontroller.ModernTablo tablo;
    private Kontroller.BosDurum bos;
}
