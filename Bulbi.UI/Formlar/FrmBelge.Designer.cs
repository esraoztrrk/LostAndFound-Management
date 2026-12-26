namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmBelge.cs dosyasında yazılıdır.
partial class FrmBelge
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
        akisSag = new FlowLayoutPanel();
        btnUzaklas = new Kontroller.ModernButon();
        btnYakinlas = new Kontroller.ModernButon();
        btnYazdir = new Kontroller.ModernButon();
        btnPdf = new Kontroller.ModernButon();
        lblBaslik = new Kontroller.Etiket();
        gorunum = new Kontroller.BelgeGorunumu();
        pnlUst.SuspendLayout();
        akisSag.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(lblBaslik);
        pnlUst.Controls.Add(akisSag);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 64;
        pnlUst.AltCizgi = true;
        pnlUst.Padding = new Padding(20, 11, 20, 11);
        pnlUst.Name = "pnlUst";
        pnlUst.TabIndex = 0;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnUzaklas);
        akisSag.Controls.Add(btnYakinlas);
        akisSag.Controls.Add(btnYazdir);
        akisSag.Controls.Add(btnPdf);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 1;
        //
        // btnUzaklas
        //
        btnUzaklas.Text = "−";
        btnUzaklas.Stil = Kontroller.ButonStili.Ikincil;
        btnUzaklas.Size = new Size(42, 42);
        btnUzaklas.Margin = new Padding(0, 0, 6, 0);
        btnUzaklas.Click += btnUzaklas_Click;
        btnUzaklas.Name = "btnUzaklas";
        btnUzaklas.TabIndex = 2;
        //
        // btnYakinlas
        //
        btnYakinlas.Text = "+";
        btnYakinlas.Stil = Kontroller.ButonStili.Ikincil;
        btnYakinlas.Size = new Size(42, 42);
        btnYakinlas.Click += btnYakinlas_Click;
        btnYakinlas.Name = "btnYakinlas";
        btnYakinlas.TabIndex = 3;
        //
        // btnYazdir
        //
        btnYazdir.Text = "Yazdır";
        btnYazdir.Ikon = Tema.Ikon.Yazici;
        btnYazdir.Stil = Kontroller.ButonStili.Ikincil;
        btnYazdir.Size = new Size(114, 42);
        btnYazdir.Click += btnYazdir_Click;
        btnYazdir.Name = "btnYazdir";
        btnYazdir.TabIndex = 4;
        //
        // btnPdf
        //
        btnPdf.Text = "PDF Kaydet";
        btnPdf.Ikon = Tema.Ikon.Pdf;
        btnPdf.Size = new Size(144, 42);
        btnPdf.Margin = new Padding(0, 0, 0, 0);
        btnPdf.Click += btnPdf_Click;
        btnPdf.Name = "btnPdf";
        btnPdf.TabIndex = 5;
        //
        // lblBaslik
        //
        lblBaslik.Dock = DockStyle.Fill;
        lblBaslik.AutoSize = false;
        lblBaslik.Stil = Kontroller.EtiketStili.AltBaslik;
        lblBaslik.TextAlign = ContentAlignment.MiddleLeft;
        lblBaslik.Name = "lblBaslik";
        lblBaslik.TabIndex = 6;
        //
        // gorunum
        //
        gorunum.Dock = DockStyle.Fill;
        gorunum.Name = "gorunum";
        gorunum.TabIndex = 7;
        //
        // FrmBelge — önizleme, PDF ve yazdırma
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(960, 700);
        MinimumSize = new Size(700, 480);
        Text = "Belge";
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        Controls.Add(gorunum);
        Controls.Add(pnlUst);
        Name = "FrmBelge";
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlUst;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnUzaklas;
    private Kontroller.ModernButon btnYakinlas;
    private Kontroller.ModernButon btnYazdir;
    private Kontroller.ModernButon btnPdf;
    private Kontroller.Etiket lblBaslik;
    private Kontroller.BelgeGorunumu gorunum;
}
