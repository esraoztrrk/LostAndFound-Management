using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>
/// Giriş ekranı. Oturum kilitlendiğinde de aynı pencere kullanılır; o zaman kullanıcı adı
/// değiştirilemez, yalnızca şifre sorulur.
/// </summary>
public partial class FrmGiris : ModernForm
{
    private readonly Servisler _servisler;
    private readonly bool _kilitEkrani;

    public FrmGiris(Servisler servisler, bool kilitEkrani = false)
    {
        InitializeComponent();
        (_servisler, _kilitEkrani) = (servisler, kilitEkrani);
        Alanlar["KullaniciAdi"] = txtKullanici;
        Alanlar["Sifre"] = txtSifre;
        TemaDugmesiniAyarla();

        if (!kilitEkrani) return;
        Text = "BULBİ - Oturum kilitli";
        lblHosGeldiniz.Text = "Oturum Kilitli";
        lblAciklama.Text = "Kaldığınız yerden devam etmek için şifrenizi girin.";
        txtKullanici.Text = servisler.Oturum.Aktif!.KullaniciAdi;
        txtKullanici.SaltOkunur = true;
        btnGiris.Text = "Kilidi Aç";
        btnBaskaHesap.Visible = true;
    }

    // Kilit ekranı Escape ile kapanırsa kilidin anlamı kalmaz.
    protected override bool EscapeKapatir => !_kilitEkrani;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        Activate();
        if (_kilitEkrani) txtSifre.Odaklan();
        else txtKullanici.Odaklan();
    }

    /// <summary>Şifreyi OturumServisi kontrol eder; form yalnızca sonucu gösterir.</summary>
    private void btnGiris_Click(object? sender, EventArgs e)
    {
        if (!Dene(() => _servisler.Oturum.GirisYap(txtKullanici.Text, txtSifre.Text))) return;
        DialogResult = DialogResult.OK;
    }

    private void btnBaskaHesap_Click(object? sender, EventArgs e) => DialogResult = DialogResult.Abort;

    private void btnTema_Click(object? sender, EventArgs e)
    {
        KullaniciTercihleri.Aktif.TemayiCevir();
        TemaDugmesiniAyarla();
    }

    private void TemaDugmesiniAyarla() => btnTema.Ikon = TemaYoneticisi.KoyuMu ? Ikon.Gunes : Ikon.Ay;
}
