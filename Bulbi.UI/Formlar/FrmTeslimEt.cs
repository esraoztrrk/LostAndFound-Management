using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>
/// Teslim penceresi. Zorunlu kuralların uygulandığı yer burası DEĞİLDİR: form bilgileri EsyaServisi'ne verir,
/// servis eşyanın TeslimEt() metodunu çağırır, kuralı eşyanın kendi sınıfı uygular.
/// </summary>
public partial class FrmTeslimEt : ModernForm
{
    private readonly Servisler _s;
    private readonly KayipEsya _esya;

    public FrmTeslimEt(Servisler servisler, int esyaId)
    {
        InitializeComponent();
        _s = servisler;
        _esya = servisler.Esyalar.Getir(esyaId);

        Alanlar[nameof(KayipEsya.TeslimAlanAdSoyad)] = txtAdSoyad;
        Alanlar[nameof(KayipEsya.TeslimAlanKimlikNo)] = txtKimlik;

        lblAd.Text = _esya.Ad;
        lblNo.Text = $"{_esya.KayitNo}  •  {_esya.Kategori}  •  {_esya.Konum}";
        kutuFoto.Fotograf = _esya.Fotograf;
        kutuFoto.BosIkon = Ikonlar.Kategoriden(_esya.Kategori);
        RozetDegeri tur = RozetDegeri.Turden(_esya);
        rozetTur.Goster(tur.Metin, tur.Renk(), tur.Ikon);
        lblTarih.Text = $"Teslim tarihi: {DateTime.Now:dd.MM.yyyy HH:mm} (otomatik)   •   Teslim eden: {servisler.GorevliMetni}";

        // Numara alanı yalnızca değerli eşyada görünür. Kararı if ile tür sorarak değil, eşyanın kendisine sorarak veriyoruz.
        uyari.Visible = bosluk.Visible = txtKimlik.Visible = _esya.KimlikNoZorunlu;
        if (!_esya.KimlikNoZorunlu) ClientSize = new Size(ClientSize.Width, ClientSize.Height - uyari.Height - bosluk.Height - txtKimlik.Height);
    }

    private void btnTeslimEt_Click(object? sender, EventArgs e)
    {
        // Eksik bilgi varsa onay sormadan önce söyleyelim. Denetleyen yine iş katmanının kuralıdır:
        // TeslimEt() ancak onaydan sonra çağrılır.
        bool eksik = string.IsNullOrWhiteSpace(txtAdSoyad.Text) || (_esya.KimlikNoZorunlu && string.IsNullOrWhiteSpace(txtKimlik.Text));
        if (!eksik && !FrmOnay.Sor(this, "Teslimi onaylayın",
            $"{_esya.KayitNo} numaralı \"{_esya.Ad}\", {txtAdSoyad.Text.Trim()} adlı kişiye teslim edilecek. Bu işlem geri alınamaz.",
            "Evet, Teslim Et", Ikon.Teslim, ButonStili.Basari)) return;

        if (Dene(() => _s.Esyalar.TeslimEt(_esya.Id, txtAdSoyad.Text, txtKimlik.Text, txtTelefon.Text, txtAciklama.Text, _s.GorevliMetni)))
            DialogResult = DialogResult.OK;
    }

    private void btnVazgec_Click(object? sender, EventArgs e) => Close();

    protected override void OnShown(EventArgs e) { base.OnShown(e); txtAdSoyad.Odaklan(); }

    /// <summary>Ctrl+S ve Enter teslim düğmesine basmakla aynıdır (çok satırlı açıklama kutusunda Enter satır atlar).</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys tuslar)
    {
        bool enter = tuslar == Keys.Enter && ActiveControl is not null && !txtAciklama.ContainsFocus && !btnVazgec.Focused;
        if (tuslar != (Keys.Control | Keys.S) && !enter) return base.ProcessCmdKey(ref msg, tuslar);
        btnTeslimEt_Click(this, EventArgs.Empty);
        return true;
    }
}
