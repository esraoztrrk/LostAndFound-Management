namespace Bulbi.UI.Sayfalar;

// Bu dosyayı Visual Studio'nun tasarım ekranı yönetir: kontrollerin yeri, boyutu ve yazıları buradadır.
// Düğmelere basınca ne olacağı SayfaDepo.cs dosyasında yazılıdır.
partial class SayfaDepo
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
        btnBolmeEkle = new Kontroller.ModernButon();
        btnDolapEkle = new Kontroller.ModernButon();
        akisSol = new FlowLayoutPanel();
        btnHepsi = new Kontroller.ModernButon();
        btnBos = new Kontroller.ModernButon();
        btnDolu = new Kontroller.ModernButon();
        pnlDoluluk = new Kontroller.RenkliPanel();
        lblDoluluk = new Kontroller.Etiket();
        cubuk = new Kontroller.IlerlemeCubugu();
        kartBolme = new Kontroller.Kart();
        pnlTasi = new Kontroller.RenkliPanel();
        lstHedef = new Kontroller.ModernAcilirListe();
        btnTasi = new Kontroller.ModernButon();
        btnDetay = new Kontroller.ModernButon();
        pnlBolme = new Kontroller.RenkliPanel();
        lblKod = new Kontroller.Etiket();
        lblBolmeDurum = new Kontroller.Etiket();
        foto = new Kontroller.FotografKutusu();
        pnlFotoAlt = new Kontroller.RenkliPanel();
        lstBilgi = new Kontroller.BilgiListesi();
        pnlAra = new Kontroller.RenkliPanel();
        depo = new Kontroller.DepoGorunumu();
        pnlArac.SuspendLayout();
        akisSag.SuspendLayout();
        akisSol.SuspendLayout();
        pnlDoluluk.SuspendLayout();
        kartBolme.SuspendLayout();
        pnlTasi.SuspendLayout();
        pnlBolme.SuspendLayout();
        SuspendLayout();
        //
        // pnlArac
        //
        pnlArac.Controls.Add(akisSol);
        pnlArac.Controls.Add(akisSag);
        pnlArac.Dock = DockStyle.Top;
        pnlArac.Height = 54;
        pnlArac.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlArac.Name = "pnlArac";
        pnlArac.TabIndex = 0;
        //
        // akisSag
        //
        akisSag.Controls.Add(btnBolmeEkle);
        akisSag.Controls.Add(btnDolapEkle);
        akisSag.Dock = DockStyle.Right;
        akisSag.AutoSize = true;
        akisSag.WrapContents = false;
        akisSag.Name = "akisSag";
        akisSag.TabIndex = 1;
        //
        // btnBolmeEkle
        //
        btnBolmeEkle.Text = "Bölme Ekle";
        btnBolmeEkle.Ikon = Tema.Ikon.Arti;
        btnBolmeEkle.Stil = Kontroller.ButonStili.Ikincil;
        btnBolmeEkle.Size = new Size(144, 42);
        btnBolmeEkle.Click += btnBolmeEkle_Click;
        btnBolmeEkle.Name = "btnBolmeEkle";
        btnBolmeEkle.TabIndex = 2;
        //
        // btnDolapEkle
        //
        btnDolapEkle.Text = "Dolap Ekle";
        btnDolapEkle.Ikon = Tema.Ikon.Depo;
        btnDolapEkle.Size = new Size(142, 42);
        btnDolapEkle.Margin = new Padding(0, 0, 0, 0);
        btnDolapEkle.Click += btnDolapEkle_Click;
        btnDolapEkle.Name = "btnDolapEkle";
        btnDolapEkle.TabIndex = 3;
        //
        // akisSol
        //
        akisSol.Controls.Add(btnHepsi);
        akisSol.Controls.Add(btnBos);
        akisSol.Controls.Add(btnDolu);
        akisSol.Controls.Add(pnlDoluluk);
        akisSol.Dock = DockStyle.Fill;
        akisSol.WrapContents = false;
        akisSol.Name = "akisSol";
        akisSol.TabIndex = 4;
        //
        // btnHepsi
        //
        btnHepsi.Text = "Tümü";
        btnHepsi.Stil = Kontroller.ButonStili.Ikincil;
        btnHepsi.Secili = true;
        btnHepsi.Size = new Size(78, 42);
        btnHepsi.Margin = new Padding(0, 0, 4, 0);
        btnHepsi.Click += Suzgec_Click;
        btnHepsi.Name = "btnHepsi";
        btnHepsi.TabIndex = 5;
        //
        // btnBos
        //
        btnBos.Text = "Boş";
        btnBos.Ikon = Tema.Ikon.BosKutu;
        btnBos.Stil = Kontroller.ButonStili.Ikincil;
        btnBos.Size = new Size(86, 42);
        btnBos.Margin = new Padding(0, 0, 4, 0);
        btnBos.Click += Suzgec_Click;
        btnBos.Name = "btnBos";
        btnBos.TabIndex = 6;
        //
        // btnDolu
        //
        btnDolu.Text = "Dolu";
        btnDolu.Ikon = Tema.Ikon.Esyalar;
        btnDolu.Stil = Kontroller.ButonStili.Ikincil;
        btnDolu.Size = new Size(90, 42);
        btnDolu.Margin = new Padding(0, 0, 18, 0);
        btnDolu.Click += Suzgec_Click;
        btnDolu.Name = "btnDolu";
        btnDolu.TabIndex = 7;
        //
        // pnlDoluluk
        //
        pnlDoluluk.Controls.Add(cubuk);
        pnlDoluluk.Controls.Add(lblDoluluk);
        pnlDoluluk.Size = new Size(230, 42);
        pnlDoluluk.Margin = new Padding(0, 0, 0, 0);
        pnlDoluluk.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlDoluluk.Name = "pnlDoluluk";
        pnlDoluluk.TabIndex = 8;
        //
        // lblDoluluk
        //
        lblDoluluk.Dock = DockStyle.Top;
        lblDoluluk.AutoSize = false;
        lblDoluluk.Height = 22;
        lblDoluluk.Stil = Kontroller.EtiketStili.Yardimci;
        lblDoluluk.Name = "lblDoluluk";
        lblDoluluk.TabIndex = 9;
        //
        // cubuk
        //
        cubuk.Dock = DockStyle.Top;
        cubuk.Height = 10;
        cubuk.Name = "cubuk";
        cubuk.TabIndex = 10;
        //
        // kartBolme
        //
        kartBolme.Controls.Add(pnlBolme);
        kartBolme.Controls.Add(btnDetay);
        kartBolme.Controls.Add(pnlTasi);
        kartBolme.Dock = DockStyle.Right;
        kartBolme.Width = 316;
        kartBolme.Name = "kartBolme";
        kartBolme.TabIndex = 11;
        //
        // pnlTasi
        //
        pnlTasi.Controls.Add(btnTasi);
        pnlTasi.Controls.Add(lstHedef);
        pnlTasi.Dock = DockStyle.Bottom;
        pnlTasi.Height = 128;
        pnlTasi.Name = "pnlTasi";
        pnlTasi.TabIndex = 12;
        //
        // lstHedef
        //
        lstHedef.Dock = DockStyle.Top;
        lstHedef.Height = 84;
        lstHedef.Name = "lstHedef";
        lstHedef.TabIndex = 13;
        //
        // btnTasi
        //
        btnTasi.Dock = DockStyle.Top;
        btnTasi.Height = 42;
        btnTasi.Ikon = Tema.Ikon.Tasi;
        btnTasi.Click += btnTasi_Click;
        btnTasi.Name = "btnTasi";
        btnTasi.TabIndex = 14;
        //
        // btnDetay
        //
        btnDetay.Dock = DockStyle.Bottom;
        btnDetay.Height = 42;
        btnDetay.Text = "Eşya Detayı";
        btnDetay.Ikon = Tema.Ikon.Goz;
        btnDetay.Stil = Kontroller.ButonStili.Ikincil;
        btnDetay.Click += btnDetay_Click;
        btnDetay.Name = "btnDetay";
        btnDetay.TabIndex = 15;
        //
        // pnlBolme
        //
        pnlBolme.Controls.Add(lstBilgi);
        pnlBolme.Controls.Add(pnlFotoAlt);
        pnlBolme.Controls.Add(foto);
        pnlBolme.Controls.Add(lblBolmeDurum);
        pnlBolme.Controls.Add(lblKod);
        pnlBolme.Dock = DockStyle.Fill;
        pnlBolme.AutoScroll = true;
        pnlBolme.Name = "pnlBolme";
        pnlBolme.TabIndex = 16;
        //
        // lblKod
        //
        lblKod.Dock = DockStyle.Top;
        lblKod.AutoSize = false;
        lblKod.Height = 34;
        lblKod.Stil = Kontroller.EtiketStili.SayfaBasligi;
        lblKod.Name = "lblKod";
        lblKod.TabIndex = 17;
        //
        // lblBolmeDurum
        //
        lblBolmeDurum.Dock = DockStyle.Top;
        lblBolmeDurum.AutoSize = false;
        lblBolmeDurum.Height = 26;
        lblBolmeDurum.Stil = Kontroller.EtiketStili.Yardimci;
        lblBolmeDurum.Padding = new Padding(3, 0, 0, 0);
        lblBolmeDurum.Name = "lblBolmeDurum";
        lblBolmeDurum.TabIndex = 18;
        //
        // foto
        //
        foto.Dock = DockStyle.Top;
        foto.Height = 92;
        foto.SaltOkunur = true;
        foto.Name = "foto";
        foto.TabIndex = 19;
        //
        // pnlFotoAlt
        //
        pnlFotoAlt.Dock = DockStyle.Top;
        pnlFotoAlt.Height = 8;
        pnlFotoAlt.Name = "pnlFotoAlt";
        pnlFotoAlt.TabIndex = 20;
        //
        // lstBilgi
        //
        lstBilgi.Dock = DockStyle.Top;
        lstBilgi.Name = "lstBilgi";
        lstBilgi.TabIndex = 21;
        //
        // pnlAra
        //
        pnlAra.Dock = DockStyle.Right;
        pnlAra.Width = 12;
        pnlAra.Zemin = Kontroller.PanelZemini.ArkaPlan;
        pnlAra.Name = "pnlAra";
        pnlAra.TabIndex = 22;
        //
        // depo
        //
        depo.Dock = DockStyle.Fill;
        depo.BolmeSecildi += depo_BolmeSecildi;
        depo.Name = "depo";
        depo.TabIndex = 23;
        //
        // SayfaDepo — dolaplar ve bölmeler
        //
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Size = new Size(1070, 650);
        Padding = new Padding(24, 20, 24, 20);
        Controls.Add(depo);
        Controls.Add(pnlAra);
        Controls.Add(kartBolme);
        Controls.Add(pnlArac);
        Name = "SayfaDepo";
        pnlBolme.ResumeLayout(false);
        pnlBolme.PerformLayout();
        pnlTasi.ResumeLayout(false);
        pnlTasi.PerformLayout();
        kartBolme.ResumeLayout(false);
        kartBolme.PerformLayout();
        pnlDoluluk.ResumeLayout(false);
        pnlDoluluk.PerformLayout();
        akisSol.ResumeLayout(false);
        akisSol.PerformLayout();
        akisSag.ResumeLayout(false);
        akisSag.PerformLayout();
        pnlArac.ResumeLayout(false);
        pnlArac.PerformLayout();
        ResumeLayout(false);
    }

    #endregion

    private Kontroller.RenkliPanel pnlArac;
    private FlowLayoutPanel akisSag;
    private Kontroller.ModernButon btnBolmeEkle;
    private Kontroller.ModernButon btnDolapEkle;
    private FlowLayoutPanel akisSol;
    private Kontroller.ModernButon btnHepsi;
    private Kontroller.ModernButon btnBos;
    private Kontroller.ModernButon btnDolu;
    private Kontroller.RenkliPanel pnlDoluluk;
    private Kontroller.Etiket lblDoluluk;
    private Kontroller.IlerlemeCubugu cubuk;
    private Kontroller.Kart kartBolme;
    private Kontroller.RenkliPanel pnlTasi;
    private Kontroller.ModernAcilirListe lstHedef;
    private Kontroller.ModernButon btnTasi;
    private Kontroller.ModernButon btnDetay;
    private Kontroller.RenkliPanel pnlBolme;
    private Kontroller.Etiket lblKod;
    private Kontroller.Etiket lblBolmeDurum;
    private Kontroller.FotografKutusu foto;
    private Kontroller.RenkliPanel pnlFotoAlt;
    private Kontroller.BilgiListesi lstBilgi;
    private Kontroller.RenkliPanel pnlAra;
    private Kontroller.DepoGorunumu depo;
}
