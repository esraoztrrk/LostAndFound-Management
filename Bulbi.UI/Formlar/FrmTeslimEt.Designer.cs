namespace Bulbi.UI.Formlar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı FrmTeslimEt.cs dosyasında yazılıdır.
partial class FrmTeslimEt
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
        kutuFoto = new Kontroller.FotografKutusu();
        pnlBaslik = new Kontroller.RenkliPanel();
        rozetTur = new Kontroller.DurumEtiketi();
        lblNo = new Kontroller.Etiket();
        lblAd = new Kontroller.Etiket();
        pnlAlt = new Kontroller.RenkliPanel();
        akisSag = new FlowLayoutPanel();
        btnVazgec = new Kontroller.ModernButon();
        btnTeslimEt = new Kontroller.ModernButon();
        pnlGovde = new Kontroller.RenkliPanel();
        uyari = new Kontroller.BilgiKutusu();
        bosluk = new Kontroller.RenkliPanel();
        txtAdSoyad = new Kontroller.ModernMetinKutusu();
        txtKimlik = new Kontroller.ModernMetinKutusu();
        txtTelefon = new Kontroller.ModernMetinKutusu();
        txtAciklama = new Kontroller.ModernMetinKutusu();
        lblTarih = new Kontroller.Etiket();
        pnlUst.SuspendLayout();
        pnlBaslik.SuspendLayout();
        pnlAlt.SuspendLayout();
        akisSag.SuspendLayout();
        pnlGovde.SuspendLayout();
        SuspendLayout();
        //
        // pnlUst
        //
        pnlUst.Controls.Add(pnlBaslik);
        pnlUst.Controls.Add(kutuFoto);
        pnlUst.Dock = DockStyle.Top;
        pnlUst.Height = 116;
        pnlUst.AltCizgi = true;
        pnlUst.Padding = new Padding(24, 16, 24, 16);
        pnlUst.Name = "pnlUst";
        pnlUst.TabIndex = 0;
        //
        // kutuFoto
        //
        kutuFoto.Dock = DockStyle.Left;
        kutuFoto.Width = 96;
        kutuFoto.SaltOkunur = true;
        kutuFoto.Name = "kutuFoto";
        kutuFoto.TabIndex = 1;
        //
        // pnlBaslik
        //
        pnlBaslik.Controls.Add(lblAd);
        pnlBaslik.Controls.Add(lblNo);
        pnlBaslik.Controls.Add(rozetTur);
        pnlBaslik.Dock = DockStyle.Fill;
        pnlBaslik.Padding = new Padding(16, 0, 0, 0);
        pnlBaslik.Name = "pnlBaslik";
        pnlBaslik.TabIndex = 2;
        //
        // rozetTur
        //
        rozetTur.Dock = DockStyle.Bottom;
        rozetTur.Height = 26;
        rozetTur.Name = "rozetTur";
        rozetTur.TabIndex = 3;
        //
        // lblNo
        //
        lblNo.Dock = DockStyle.Top;
        lblNo.AutoSize = false;
        lblNo.Height = 22;
        lblNo.Stil = Kontroller.EtiketStili.Yardimci;
        lblNo.Padding = new Padding(1, 0, 0, 0);
        lblNo.Name = "lblNo";
        lblNo.TabIndex = 4;
        //
        // lblAd
        //
        lblAd.Dock = DockStyle.Top;
        lblAd.AutoSize = false;
        lblAd.Height = 28;
        lblAd.Stil = Kontroller.EtiketStili.AltBaslik;
        lblAd.Name = "lblAd";
        lblAd.TabIndex = 5;
        //
        // pnlAlt
        //
        pnlAlt.Controls.Add(akisSag);
        pnlAlt.Dock = DockStyle.Bottom;
        pnlAlt.Height = 68;
        pnlAlt.UstCizgi = true;
        pnlAlt.Padding = new Padding(24, 12, 24, 12);
        pnlAlt.Name = "pnlAlt";
        pnlAlt.TabIndex = 6;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnVazgec);
        akisSag.Controls.Add(btnTeslimEt);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 7;
        //
        // btnVazgec
        //
        btnVazgec.Text = "Vazgeç";
        btnVazgec.Stil = Kontroller.ButonStili.Ikincil;
        btnVazgec.Size = new Size(104, 42);
        btnVazgec.Click += btnVazgec_Click;
        btnVazgec.Name = "btnVazgec";
        btnVazgec.TabIndex = 8;
        //
        // btnTeslimEt
        //
        btnTeslimEt.Text = "Teslim Et";
        btnTeslimEt.Ikon = Tema.Ikon.Teslim;
        btnTeslimEt.Stil = Kontroller.ButonStili.Basari;
        btnTeslimEt.Size = new Size(150, 42);
        btnTeslimEt.Margin = new Padding(0, 0, 0, 0);
        btnTeslimEt.Click += btnTeslimEt_Click;
        btnTeslimEt.Name = "btnTeslimEt";
        btnTeslimEt.TabIndex = 9;
        //
        // pnlGovde
        //
        pnlGovde.Controls.Add(lblTarih);
        pnlGovde.Controls.Add(txtAciklama);
        pnlGovde.Controls.Add(txtTelefon);
        pnlGovde.Controls.Add(txtKimlik);
        pnlGovde.Controls.Add(txtAdSoyad);
        pnlGovde.Controls.Add(bosluk);
        pnlGovde.Controls.Add(uyari);
        pnlGovde.Dock = DockStyle.Fill;
        pnlGovde.AutoScroll = true;
        pnlGovde.Padding = new Padding(24, 16, 24, 0);
        pnlGovde.Name = "pnlGovde";
        pnlGovde.TabIndex = 10;
        //
        // uyari
        //
        uyari.Dock = DockStyle.Top;
        uyari.Height = 60;
        uyari.Uyari = true;
        uyari.Text = "Bu eşya değerli eşya kategorisindedir. Teslim işlemi için kimlik veya öğrenci numarası girilmesi zorunludur.";
        uyari.Name = "uyari";
        uyari.TabIndex = 11;
        //
        // bosluk
        //
        bosluk.Dock = DockStyle.Top;
        bosluk.Height = 10;
        bosluk.Name = "bosluk";
        bosluk.TabIndex = 12;
        //
        // txtAdSoyad
        //
        txtAdSoyad.Dock = DockStyle.Top;
        txtAdSoyad.Height = 82;
        txtAdSoyad.Baslik = "Teslim alan ad soyad";
        txtAdSoyad.Zorunlu = true;
        txtAdSoyad.Ikon = Tema.Ikon.Kisi;
        txtAdSoyad.EnFazlaKarakter = 200;
        txtAdSoyad.Name = "txtAdSoyad";
        txtAdSoyad.TabIndex = 13;
        //
        // txtKimlik
        //
        txtKimlik.Dock = DockStyle.Top;
        txtKimlik.Height = 82;
        txtKimlik.Baslik = "Öğrenci no veya T.C. kimlik no";
        txtKimlik.Zorunlu = true;
        txtKimlik.Ikon = Tema.Ikon.Kimlik;
        txtKimlik.EnFazlaKarakter = 50;
        txtKimlik.Name = "txtKimlik";
        txtKimlik.TabIndex = 14;
        //
        // txtTelefon
        //
        txtTelefon.Dock = DockStyle.Top;
        txtTelefon.Height = 82;
        txtTelefon.Baslik = "Telefon (isteğe bağlı)";
        txtTelefon.Ikon = Tema.Ikon.Telefon;
        txtTelefon.EnFazlaKarakter = 50;
        txtTelefon.Name = "txtTelefon";
        txtTelefon.TabIndex = 15;
        //
        // txtAciklama
        //
        txtAciklama.Dock = DockStyle.Top;
        txtAciklama.Height = 106;
        txtAciklama.Baslik = "Açıklama (isteğe bağlı)";
        txtAciklama.CokSatirli = true;
        txtAciklama.EnFazlaKarakter = 2000;
        txtAciklama.Name = "txtAciklama";
        txtAciklama.TabIndex = 16;
        //
        // lblTarih
        //
        lblTarih.Dock = DockStyle.Top;
        lblTarih.AutoSize = false;
        lblTarih.Height = 24;
        lblTarih.Stil = Kontroller.EtiketStili.Yardimci;
        lblTarih.Name = "lblTarih";
        lblTarih.TabIndex = 17;
        //
        // FrmTeslimEt — zorunlu iş kurallarının görüldüğü ekran
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        ClientSize = new Size(600, 668);
        Text = "Eşya Teslimi";
        FormBorderStyle = FormBorderStyle.FixedDialog;
        Controls.Add(pnlGovde);
        Controls.Add(pnlAlt);
        Controls.Add(pnlUst);
        Name = "FrmTeslimEt";
        pnlGovde.ResumeLayout(false);
        pnlGovde.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlAlt.ResumeLayout(false);
        pnlAlt.PerformLayout();
        pnlBaslik.ResumeLayout(false);
        pnlBaslik.PerformLayout();
        pnlUst.ResumeLayout(false);
        pnlUst.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlUst;
    private Kontroller.FotografKutusu kutuFoto;
    private Kontroller.RenkliPanel pnlBaslik;
    private Kontroller.DurumEtiketi rozetTur;
    private Kontroller.Etiket lblNo;
    private Kontroller.Etiket lblAd;
    private Kontroller.RenkliPanel pnlAlt;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnVazgec;
    private Kontroller.ModernButon btnTeslimEt;
    private Kontroller.RenkliPanel pnlGovde;
    private Kontroller.BilgiKutusu uyari;
    private Kontroller.RenkliPanel bosluk;
    private Kontroller.ModernMetinKutusu txtAdSoyad;
    private Kontroller.ModernMetinKutusu txtKimlik;
    private Kontroller.ModernMetinKutusu txtTelefon;
    private Kontroller.ModernMetinKutusu txtAciklama;
    private Kontroller.Etiket lblTarih;
}
