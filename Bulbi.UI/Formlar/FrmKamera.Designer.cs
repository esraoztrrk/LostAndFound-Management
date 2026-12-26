namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmKamera.cs dosyasında yazılıdır.
partial class FrmKamera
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
        akisSag = new FlowLayoutPanel();
        btnVazgec = new Kontroller.ModernButon();
        btnCek = new Kontroller.ModernButon();
        lblDurum = new Kontroller.Etiket();
        resim = new PictureBox();
        pnlAlt.SuspendLayout();
        akisSag.SuspendLayout();
        SuspendLayout();
        //
        // pnlAlt
        //
        pnlAlt.Controls.Add(akisSag);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Height = 68;
        pnlAlt.UstCizgi = true;
        pnlAlt.Padding = new Padding(20, 12, 20, 12);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.TabIndex = 0;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnVazgec);
        akisSag.Controls.Add(btnCek);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 1;
        //
        // btnVazgec
        //
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Stil = Kontroller.ButonStili.Ikincil;
        btnVazgec.Size = new Size(104, 42);
        btnVazgec.Click += btnVazgec_Click;
        btnVazgec.Name = "btnVazgec";
        btnVazgec.TabIndex = 2;
        //
        // btnCek
        //
        btnCek.Text = "Fotoğraf Çek";
        btnCek.Ikon = Tema.Ikon.Kamera;
        btnCek.Enabled = false;
        btnCek.Size = new Size(160, 42);
        btnCek.Margin = new Padding(0, 0, 0, 0);
        btnCek.Click += btnCek_Click;
        btnCek.Name = "btnCek";
        btnCek.TabIndex = 3;
        //
        // lblDurum
        //
        lblDurum.Dock = DockStyle.Top;
        lblDurum.AutoSize = false;
        lblDurum.Height = 44;
        lblDurum.Stil = Kontroller.EtiketStili.Yardimci;
        lblDurum.Padding = new Padding(20, 0, 20, 0);
        lblDurum.TextAlign = ContentAlignment.MiddleLeft;
        lblDurum.Text = "Kamera aranıyor...";
        lblDurum.Name = "lblDurum";
        lblDurum.TabIndex = 4;
        //
        // resim
        //
        resim.Dock = DockStyle.Fill;
        resim.SizeMode = PictureBoxSizeMode.Zoom;
        resim.Name = "resim";
        resim.TabIndex = 5;
        //
        // FrmKamera — fotoğraf çekme
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(680, 560);
        Text = "Kameradan Fotoğraf";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Controls.Add(resim);
        Controls.Add(lblDurum);
        Controls.Add(pnlAlt);
        Name = "FrmKamera";
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlAlt;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnVazgec;
    private Kontroller.ModernButon btnCek;
    private Kontroller.Etiket lblDurum;
    private PictureBox resim;
}
