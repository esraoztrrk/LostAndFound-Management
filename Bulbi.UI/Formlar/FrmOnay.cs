using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Formlar;

/// <summary>Onay soran ya da tek satır yazı isteyen küçük pencere. Eski görünümlü MessageBox yerine kullanılır.</summary>
public partial class FrmOnay : ModernForm
{
    private readonly Ikon _ikon;
    private readonly Color _renk;

    public FrmOnay(string baslik, string mesaj, string onayYazisi, Ikon ikon, ButonStili stil)
    {
        InitializeComponent();
        Text = lblBaslik.Text = baslik;
        lblMesaj.Text = mesaj;
        btnOnay.Text = onayYazisi;
        btnOnay.Stil = stil;
        _ikon = ikon;
        _renk = stil switch { ButonStili.Tehlike => TemaYoneticisi.Renk.Hata, ButonStili.Basari => TemaYoneticisi.Renk.Basari, _ => TemaYoneticisi.Renk.Vurgu };
        ikonKutu.Paint += IkonCiz;
        AcceptButton = btnOnay;
        CancelButton = btnVazgec;
    }

    /// <summary>Soru sorar. Kullanıcı onaylarsa true döner.</summary>
    public static bool Sor(Form sahip, string baslik, string mesaj, string onayYazisi, Ikon ikon, ButonStili stil = ButonStili.Birincil, string vazgecYazisi = "Vazgeç")
    {
        using var pencere = new FrmOnay(baslik, mesaj, onayYazisi, ikon, stil);
        pencere.btnVazgec.Text = vazgecYazisi;
        return pencere.PerdeyleGoster(sahip) == DialogResult.OK;
    }

    /// <summary>Tek satır yazı ister. Vazgeçilirse null döner.</summary>
    public static string? YaziIste(Form sahip, string baslik, string mesaj, string onayYazisi, Ikon ikon, string ilkDeger = "")
    {
        using var pencere = new FrmOnay(baslik, mesaj, onayYazisi, ikon, ButonStili.Birincil);
        pencere.txtGiris.Visible = true;
        pencere.txtGiris.Text = ilkDeger;
        return pencere.PerdeyleGoster(sahip) == DialogResult.OK ? pencere.txtGiris.Text.Trim() : null;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        // Düğme genişlikleri yazıya, pencere yüksekliği mesajın uzunluğuna göre ayarlanır.
        btnOnay.GenisligiAyarla();
        btnVazgec.GenisligiAyarla();
        btnOnay.Left = ClientSize.Width - btnOnay.Width - this.Px(24);
        btnVazgec.Left = btnOnay.Left - btnVazgec.Width - this.Px(10);

        lblMesaj.Height = TextRenderer.MeasureText(lblMesaj.Text, lblMesaj.Font, new Size(lblMesaj.Width, 0), TextFormatFlags.WordBreak).Height + this.Px(6);
        int y = Math.Max(lblMesaj.Bottom, ikonKutu.Bottom) + this.Px(16);
        if (txtGiris.Visible)
        {
            txtGiris.Top = y;
            y = txtGiris.Bottom + this.Px(18);
        }
        btnOnay.Top = btnVazgec.Top = y;
        ClientSize = new Size(ClientSize.Width, btnOnay.Bottom + this.Px(20));
    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (txtGiris.Visible) txtGiris.Odaklan();
        else btnOnay.Focus();
    }

    private void IkonCiz(object? sender, PaintEventArgs e)
    {
        e.Graphics.Kaliteli();
        var alan = new RectangleF(0, 0, ikonKutu.Width - 1, ikonKutu.Height - 1);
        e.Graphics.YuvarlakDoldur(TemaYoneticisi.Soluk(_renk), alan, alan.Width / 2);
        Ikonlar.Ciz(e.Graphics, _ikon, RectangleF.Inflate(alan, -this.Px(12), -this.Px(12)), _renk);
    }

    private void btnOnay_Click(object? sender, EventArgs e) => DialogResult = DialogResult.OK;
}
