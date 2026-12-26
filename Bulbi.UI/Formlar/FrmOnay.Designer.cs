namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmOnay.cs dosyasında yazılıdır.
partial class FrmOnay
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
        ikonKutu = new PictureBox();
        lblBaslik = new Kontroller.Etiket();
        lblMesaj = new Kontroller.Etiket();
        txtGiris = new Kontroller.ModernMetinKutusu();
        btnVazgec = new Kontroller.ModernButon();
        btnOnay = new Kontroller.ModernButon();
        SuspendLayout();
        //
        // ikonKutu
        //
        ikonKutu.Location = new Point(24, 26);
        ikonKutu.Size = new Size(48, 48);
        ikonKutu.Name = "ikonKutu";
        ikonKutu.TabIndex = 0;
        //
        // lblBaslik
        //
        lblBaslik.Location = new Point(88, 22);
        lblBaslik.Stil = Kontroller.EtiketStili.AltBaslik;
        lblBaslik.Name = "lblBaslik";
        lblBaslik.TabIndex = 1;
        //
        // lblMesaj
        //
        lblMesaj.Location = new Point(90, 52);
        lblMesaj.Size = new Size(346, 72);
        lblMesaj.AutoSize = false;
        lblMesaj.Name = "lblMesaj";
        lblMesaj.TabIndex = 2;
        //
        // txtGiris
        //
        txtGiris.Location = new Point(24, 92);
        txtGiris.Size = new Size(412, 42);
        txtGiris.Visible = false;
        txtGiris.Name = "txtGiris";
        txtGiris.TabIndex = 3;
        //
        // btnVazgec
        //
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Stil = Kontroller.ButonStili.Ikincil;
        btnVazgec.Size = new Size(104, 42);
        btnVazgec.Location = new Point(198, 158);
        btnVazgec.DialogResult = DialogResult.Cancel;
        btnVazgec.Name = "btnVazgec";
        btnVazgec.TabIndex = 4;
        //
        // btnOnay
        //
        btnOnay.Text = "Tamam";
        btnOnay.Size = new Size(124, 42);
        btnOnay.Location = new Point(312, 158);
        btnOnay.Click += btnOnay_Click;
        btnOnay.Name = "btnOnay";
        btnOnay.TabIndex = 5;
        //
        // FrmOnay — "Emin misiniz?" penceresi
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(460, 220);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Controls.Add(btnOnay);
        Controls.Add(btnVazgec);
        Controls.Add(txtGiris);
        Controls.Add(lblMesaj);
        Controls.Add(lblBaslik);
        Controls.Add(ikonKutu);
        Name = "FrmOnay";
        ResumeLayout(false);
    }

    #endregion

    private PictureBox ikonKutu;
    private Kontroller.Etiket lblBaslik;
    private Kontroller.Etiket lblMesaj;
    private Kontroller.ModernMetinKutusu txtGiris;
    private Kontroller.ModernButon btnVazgec;
    private Kontroller.ModernButon btnOnay;
}
