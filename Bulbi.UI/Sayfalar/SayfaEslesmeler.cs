using Bulbi.BLL;
using Bulbi.UI.Formlar;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>
/// Kayıp bildirimi ile bulunan eşyayı yan yana gösterir. Puanın hangi ölçütten geldiği açıkça yazar.
/// Program hiçbir eşyayı kendiliğinden teslim etmez; kararı her zaman görevli verir.
/// </summary>
public partial class SayfaEslesmeler : SayfaTabani
{
    private List<EslesmeSonucu> _eslesmeler = [];
    private EslesmeSonucu? _secili;

    public SayfaEslesmeler(IAnaPencere ana) : base(ana) => InitializeComponent();

    public override string Baslik => "Olası Eşleşmeler";

    public override void Yenile()
    {
        _eslesmeler = S.Eslestirme.EslesmeleriGetir(); // puana göre sıralı gelir, en yüksek başta
        _secili = Bul(_secili?.Bildirim.Id, _secili?.Esya.Id) ?? _eslesmeler.FirstOrDefault();
        Goster();
    }

    /// <summary>Başka sayfadan gelinen eşleşmeyi seçer.</summary>
    public void Sec(int? bildirimId, int? esyaId)
    {
        EslesmeSonucu? bulunan = Bul(bildirimId, esyaId);
        if (bulunan == null) Ana.Bildir("Bu eşleşme artık listede değil: eşya teslim edilmiş ya da eşleşme reddedilmiş olabilir.", ToastTuru.Bilgi);
        else _secili = bulunan;
        Goster();
    }

    private EslesmeSonucu? Bul(int? bildirimId, int? esyaId) => bildirimId == null && esyaId == null
        ? null
        : _eslesmeler.FirstOrDefault(s => (bildirimId == null || s.Bildirim.Id == bildirimId) && (esyaId == null || s.Esya.Id == esyaId));

    private static Color PuanRengi(int puan) => puan >= 80 ? TemaYoneticisi.Renk.Basari : TemaYoneticisi.Renk.Uyari;

    private void Goster()
    {
        lstEslesme.Goster(_eslesmeler.Select(s => new KayitSatiri(Ikonlar.Kategoriden(s.Esya.Kategori), PuanRengi(s.Puan), s.Esya.Ad,
            $"{s.Bildirim.BildirenAdSoyad} arıyor", $"%{s.Puan}", s, Foto: s.Esya.Fotograf, Secili: s == _secili)), "Olası eşleşme yok.");

        bool var = _secili != null;
        pnlKaydir.Visible = pnlAlt.Visible = var;
        bos.Visible = !var;
        if (_secili is not { } secili)
        {
            bos.Goster(Ikon.Eslesme, "Olası eşleşme yok", "Yeni eşya ya da kayıp bildirimi eklendikçe karşılaştırma kendiliğinden yapılır.");
            return;
        }

        lblPuan.Text = $"%{secili.Puan}";
        lblPuan.ForeColor = PuanRengi(secili.Puan);
        lblSeviye.Text = secili.Seviye;
        cubuk.Goster(secili.Puan, PuanRengi(secili.Puan));
        fotoKayip.Fotograf = secili.Bildirim.Fotograf;
        fotoKayip.BosIkon = Ikonlar.Kategoriden(secili.Bildirim.Kategori);
        fotoEsya.Fotograf = secili.Esya.Fotograf;
        fotoEsya.BosIkon = Ikonlar.Kategoriden(secili.Esya.Kategori);
        lblKayip.Text = $"ARANAN  •  {secili.Bildirim.BildirimNo}\n{secili.Bildirim.EsyaAdi}";
        lblEsya.Text = $"BULUNAN  •  {secili.Esya.KayitNo}\n{secili.Esya.Ad}";
        tabloOlcut.Goster(secili.Olcutler);
    }

    private void lstEslesme_SatirTiklandi(KayitSatiri satir)
    {
        _secili = (EslesmeSonucu)satir.Veri!;
        Goster();
        pnlKaydir.AutoScrollPosition = Point.Empty; // yeni karşılaştırma baştan görünsün
    }

    private void btnTeslim_Click(object? sender, EventArgs e) => Ana.TeslimAc(_secili!.Esya.Id);
    private void btnDetay_Click(object? sender, EventArgs e) => Ana.DetayAc(_secili!.Esya.Id);

    private void btnReddet_Click(object? sender, EventArgs e)
    {
        EslesmeSonucu s = _secili!;
        if (!FrmOnay.Sor(Pencere, "Eşleşme reddedilsin mi?", $"\"{s.Esya.Ad}\" ile {s.Bildirim.BildirimNo} numaralı bildirim farklı eşyalar olarak işaretlenir ve bir daha önerilmez.",
            "Eşleşmeyi Reddet", Ikon.Kapat, ButonStili.Tehlike)) return;
        if (Dene(() => S.Eslestirme.Reddet(s.Bildirim.Id, s.Esya.Id))) Ana.Bildir("Eşleşme reddedildi.");
    }
}
