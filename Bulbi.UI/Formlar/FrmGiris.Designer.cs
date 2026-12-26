namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmGiris.cs dosyasında yazılıdır.
partial class FrmGiris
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
        pnlLogo = new Kontroller.LogoPaneli();
        tabloSag = new TableLayoutPanel();
        btnTema = new Kontroller.ModernButon();
        akisForm = new FlowLayoutPanel();
        lblHosGeldiniz = new Kontroller.Etiket();
        lblAciklama = new Kontroller.Etiket();
        txtKullanici = new Kontroller.ModernMetinKutusu();
        txtSifre = new Kontroller.ModernMetinKutusu();
        btnGiris = new Kontroller.ModernButon();
        btnBaskaHesap = new Kontroller.ModernButon();
        lblSurum = new Kontroller.Etiket();
        tabloSag.SuspendLayout();
        akisForm.SuspendLayout();
        SuspendLayout();
        //
        // pnlLogo
        //
        pnlLogo.Dock = DockStyle.Left;
        pnlLogo.Width = 450;
        pnlLogo.Name = "pnlLogo";
        pnlLogo.TabIndex = 0;
        //
        // tabloSag
        //
        tabloSag.Controls.Add(btnTema, 2, 0);
        tabloSag.Controls.Add(akisForm, 1, 2);
        tabloSag.Controls.Add(lblSurum, 0, 4);
        tabloSag.SetColumnSpan(lblSurum, 3);
        tabloSag.Dock = DockStyle.Fill;
        tabloSag.ColumnCount = 3;
        tabloSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloSag.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 350F));
        tabloSag.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tabloSag.RowCount = 5;
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 60F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabloSag.RowStyles.Add(new RowStyle());
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tabloSag.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F));
        tabloSag.Name = "tabloSag";
        tabloSag.TabIndex = 1;
        //
        // btnTema
        //
        btnTema.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnTema.Size = new Size(42, 42);
        btnTema.Margin = new Padding(0, 12, 14, 0);
        btnTema.Stil = Kontroller.ButonStili.Saydam;
        btnTema.Ikon = Tema.Ikon.Ay;
        btnTema.Click += btnTema_Click;
        btnTema.Name = "btnTema";
        btnTema.TabIndex = 2;
        //
        // akisForm
        //
        akisForm.Controls.Add(lblHosGeldiniz);
        akisForm.Controls.Add(lblAciklama);
        akisForm.Controls.Add(txtKullanici);
        akisForm.Controls.Add(txtSifre);
        akisForm.Controls.Add(btnGiris);
        akisForm.Controls.Add(btnBaskaHesap);
        akisForm.FlowDirection = FlowDirection.TopDown;
        akisForm.AutoSize = true;
        akisForm.WrapContents = false;
        akisForm.Margin = new Padding(0, 0, 0, 0);
        akisForm.Name = "akisForm";
        akisForm.TabIndex = 3;
        //
        // lblHosGeldiniz
        //
        lblHosGeldiniz.Text = "Hoş Geldiniz";
        lblHosGeldiniz.Stil = Kontroller.EtiketStili.SayfaBasligi;
        lblHosGeldiniz.Margin = new Padding(-5, 0, 0, 0);
        lblHosGeldiniz.Name = "lblHosGeldiniz";
        lblHosGeldiniz.TabIndex = 4;
        //
        // lblAciklama
        //
        lblAciklama.Text = "Devam etmek için giriş yapın.";
        lblAciklama.Stil = Kontroller.EtiketStili.Yardimci;
        lblAciklama.Margin = new Padding(-1, 2, 0, 22);
        lblAciklama.Name = "lblAciklama";
        lblAciklama.TabIndex = 5;
        //
        // txtKullanici
        //
        txtKullanici.Baslik = "Kullanıcı adı";
        txtKullanici.YerTutucu = "Kullanıcı adınız";
        txtKullanici.Ikon = Tema.Ikon.Kisi;
        txtKullanici.EnFazlaKarakter = 50;
        txtKullanici.Size = new Size(350, 88);
        txtKullanici.Margin = new Padding(0, 0, 0, 2);
        txtKullanici.Name = "txtKullanici";
        txtKullanici.TabIndex = 6;
        //
        // txtSifre
        //
        txtSifre.Baslik = "Şifre";
        txtSifre.YerTutucu = "Şifreniz";
        txtSifre.Ikon = Tema.Ikon.Kilit;
        txtSifre.Sifre = true;
        txtSifre.EnFazlaKarakter = 100;
        txtSifre.Size = new Size(350, 88);
        txtSifre.Margin = new Padding(0, 0, 0, 6);
        txtSifre.Name = "txtSifre";
        txtSifre.TabIndex = 7;
        //
        // btnGiris
        //
        btnGiris.Text = "Giriş Yap";
        btnGiris.Ikon = Tema.Ikon.OkSag;
        btnGiris.Size = new Size(350, 46);
        btnGiris.Margin = new Padding(0, 0, 0, 8);
        btnGiris.Click += btnGiris_Click;
        btnGiris.Name = "btnGiris";
        btnGiris.TabIndex = 8;
        //
        // btnBaskaHesap
        //
        btnBaskaHesap.Text = "Başka hesapla giriş yap";
        btnBaskaHesap.Stil = Kontroller.ButonStili.Saydam;
        btnBaskaHesap.Visible = false;
        btnBaskaHesap.Size = new Size(350, 40);
        btnBaskaHesap.Margin = new Padding(0, 0, 0, 0);
        btnBaskaHesap.Click += btnBaskaHesap_Click;
        btnBaskaHesap.Name = "btnBaskaHesap";
        btnBaskaHesap.TabIndex = 9;
        //
        // lblSurum
        //
        lblSurum.Anchor = AnchorStyles.None;
        lblSurum.Stil = Kontroller.EtiketStili.Yardimci;
        lblSurum.Text = "Sürüm 1.0.0";
        lblSurum.Name = "lblSurum";
        lblSurum.TabIndex = 10;
        //
        // FrmGiris — solda logo, sağda giriş alanları
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(960, 620);
        Text = "BULBİ - Giriş";
        FormBorderStyle = FormBorderStyle.FixedSingle;
        StartPosition = FormStartPosition.CenterScreen;
        ShowInTaskbar = true;
        AcceptButton = btnGiris;
        Controls.Add(tabloSag);
        Controls.Add(pnlLogo);
        Name = "FrmGiris";
        akisForm.ResumeLayout(false);
        akisForm.PerformLayout();
        tabloSag.ResumeLayout(false);
        tabloSag.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.LogoPaneli pnlLogo;
    private TableLayoutPanel tabloSag;
    private Kontroller.ModernButon btnTema;
    private FlowLayoutPanel akisForm;
    private Kontroller.Etiket lblHosGeldiniz;
    private Kontroller.Etiket lblAciklama;
    private Kontroller.ModernMetinKutusu txtKullanici;
    private Kontroller.ModernMetinKutusu txtSifre;
    private Kontroller.ModernButon btnGiris;
    private Kontroller.ModernButon btnBaskaHesap;
    private Kontroller.Etiket lblSurum;
}
