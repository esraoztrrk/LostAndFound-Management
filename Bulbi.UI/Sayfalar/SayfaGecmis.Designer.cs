namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaGecmis.cs dosyasında yazılıdır.
partial class SayfaGecmis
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
        btnIslemler = new Kontroller.ModernButon();
        btnKutu = new Kontroller.ModernButon();
        txtArama = new Kontroller.ModernMetinKutusu();
        lblSayi = new Kontroller.Etiket();
        kartTablo = new Kontroller.Kart();
        tabloIslem = new Kontroller.ModernTablo();
        tabloKutu = new Kontroller.ModernTablo();
        bos = new Kontroller.BosDurum();
        pnlArac.SuspendLayout();
        akisSag.SuspendLayout();
        kartTablo.SuspendLayout();
        SuspendLayout();
        //
        // pnlArac
        //
        pnlArac.Controls.Add(txtArama);
        pnlArac.Controls.Add(akisSag);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Height = 54;
        pnlArac.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlArac.Name = "pnlArac";
        pnlArac.TabIndex = 0;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnIslemler);
        akisSag.Controls.Add(btnKutu);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 1;
        //
        // btnIslemler
        //
        btnIslemler.Text = "İşlem Geçmişi";
        btnIslemler.Ikon = Tema.Ikon.Gecmis;
        btnIslemler.Stil = Kontroller.ButonStili.Ikincil;
        btnIslemler.Secili = true;
        btnIslemler.Size = new Size(164, 42);
        btnIslemler.Margin = new Padding(10, 0, 4, 0);
        btnIslemler.Click += btnIslemler_Click;
        btnIslemler.Name = "btnIslemler";
        btnIslemler.TabIndex = 2;
        //
        // btnKutu
        //
        btnKutu.Text = "Geri Dönüşüm";
        btnKutu.Ikon = Tema.Ikon.Cop;
        btnKutu.Stil = Kontroller.ButonStili.Ikincil;
        btnKutu.Size = new Size(162, 42);
        btnKutu.Margin = new Padding(0, 0, 0, 0);
        btnKutu.Click += btnKutu_Click;
        btnKutu.Name = "btnKutu";
        btnKutu.TabIndex = 3;
        //
        // txtArama
        //
        txtArama.Dock = DockStyle.Top;
        txtArama.Height = 42;
        txtArama.Ikon = Tema.Ikon.Ara;
        txtArama.YerTutucu = "Geçmişte ara...";
        txtArama.TextChanged += txtArama_TextChanged;
        txtArama.Name = "txtArama";
        txtArama.TabIndex = 4;
        //
        // lblSayi
        //
        lblSayi.Dock = DockStyle.Top;
        lblSayi.AutoSize = false;
        lblSayi.Height = 26;
        lblSayi.Stil = Kontroller.EtiketStili.Yardimci;
        lblSayi.Padding = new Padding(2, 0, 0, 0);
        lblSayi.Name = "lblSayi";
        lblSayi.TabIndex = 5;
        //
        // kartTablo
        //
        kartTablo.Controls.Add(tabloKutu);
        kartTablo.Controls.Add(tabloIslem);
        kartTablo.Dock = DockStyle.Fill;
        kartTablo.Padding = new Padding(6, 8, 10, 12);
        kartTablo.Name = "kartTablo";
        kartTablo.TabIndex = 6;
        //
        // tabloIslem
        //
        tabloIslem.Dock = DockStyle.Fill;
        tabloIslem.SatirAcildi += tabloIslem_SatirAcildi;
        tabloIslem.Name = "tabloIslem";
        tabloIslem.TabIndex = 7;
        //
        // tabloKutu
        //
        tabloKutu.Dock = DockStyle.Fill;
        tabloKutu.Visible = false;
        tabloKutu.Name = "tabloKutu";
        tabloKutu.TabIndex = 8;
        //
        // bos
        //
        bos.Dock = DockStyle.Fill;
        bos.Visible = false;
        bos.Name = "bos";
        bos.TabIndex = 9;
        //
        // SayfaGecmis — işlem geçmişi ve geri dönüşüm kutusu
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(bos);
        Controls.Add(kartTablo);
        Controls.Add(lblSayi);
        Controls.Add(pnlArac);
        Name = "SayfaGecmis";
        kartTablo.ResumeLayout(false);
        kartTablo.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlArac;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnIslemler;
    private Kontroller.ModernButon btnKutu;
    private Kontroller.ModernMetinKutusu txtArama;
    private Kontroller.Etiket lblSayi;
    private Kontroller.Kart kartTablo;
    private Kontroller.ModernTablo tabloIslem;
    private Kontroller.ModernTablo tabloKutu;
    private Kontroller.BosDurum bos;
}
