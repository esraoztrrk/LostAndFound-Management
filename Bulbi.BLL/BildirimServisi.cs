using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>Zil simgesindeki bildirimleri üretir ve yönetir.</summary>
public class BildirimServisi
{
    private readonly IKayitDeposu<Bildirim> _depo;
    private readonly IEsyaDeposu _esyaDeposu;
    private readonly IAyarDeposu _ayarDeposu;
    private readonly DepoServisi _depoServisi;

    public BildirimServisi(
        IKayitDeposu<Bildirim> depo, IEsyaDeposu esyaDeposu, IAyarDeposu ayarDeposu, DepoServisi depoServisi)
    {
        _depo = depo;
        _esyaDeposu = esyaDeposu;
        _ayarDeposu = ayarDeposu;
        _depoServisi = depoServisi;
    }

    public List<Bildirim> TumunuGetir() =>
        _depo.TumunuGetir().OrderByDescending(b => b.Tarih).ThenByDescending(b => b.Id).ToList();

    public int OkunmamisSayisi() => _depo.TumunuGetir().Count(b => !b.Okundu);

    /// <summary>
    /// Bildirim ekler. Aynı anahtarla daha önce bildirim oluşmuşsa hiçbir şey yapmaz,
    /// böylece aynı uyarı tekrar tekrar gösterilmez.
    /// </summary>
    public void Ekle(BildirimTuru tur, string baslik, string mesaj, string anahtar,
        int? esyaId = null, int? kayipBildirimiId = null)
    {
        if (_depo.TumunuGetir().Any(b => b.Anahtar == anahtar)) return;

        _depo.Ekle(new Bildirim
        {
            Tur = tur,
            Baslik = baslik,
            Mesaj = mesaj,
            Anahtar = anahtar,
            EsyaId = esyaId,
            KayipBildirimiId = kayipBildirimiId
        });
    }

    public void OkunduYap(int id)
    {
        if (_depo.IdIleGetir(id) is not { } bildirim) return;
        bildirim.Okundu = true;
        _depo.Guncelle(bildirim);
    }

    public void TumunuOkunduYap()
    {
        foreach (Bildirim bildirim in _depo.TumunuGetir().Where(b => !b.Okundu))
            OkunduYap(bildirim.Id);
    }

    /// <summary>
    /// Bekleme süresi ve depo doluluğu uyarılarını denetler. Program açıkken belli aralıklarla çağrılır.
    /// Süresi dolan eşya SİLİNMEZ; yalnızca görevliye haber verilir.
    /// </summary>
    public void SureleriDenetle()
    {
        KurumAyarlari ayar = _ayarDeposu.Getir();
        List<KayipEsya> bekleyenler = _esyaDeposu.TumunuGetir().Where(e => e.Durum == EsyaDurumu.Bulundu).ToList();

        foreach (KayipEsya esya in bekleyenler)
        {
            // Bir eşya için yalnızca ulaştığı EN ÜST uyarı verilir (60 gün geçtiyse 7 gün uyarısı gereksiz).
            if (esya.BeklemeGunu >= ayar.SaklamaSuresiGun)
                Ekle(BildirimTuru.SaklamaSuresiDoldu, "Saklama süresi doldu",
                    $"{esya.KayitNo} • {esya.Ad} için {ayar.SaklamaSuresiGun} günlük süre doldu.",
                    $"saklama-{ayar.SaklamaSuresiGun}-{esya.Id}", esya.Id);
            else if (esya.BeklemeGunu >= ayar.IkinciUyariGun)
                BeklemeUyarisi(esya, ayar.IkinciUyariGun);
            else if (esya.BeklemeGunu >= ayar.IlkUyariGun)
                BeklemeUyarisi(esya, ayar.IlkUyariGun);
        }

        // Artık beklemeyen (teslim edilmiş ya da silinmiş) eşyaların eski uyarıları okundu sayılır.
        HashSet<int> bekleyenIdler = bekleyenler.Select(e => e.Id).ToHashSet();
        foreach (Bildirim eski in _depo.TumunuGetir().Where(b => !b.Okundu
                     && b.Tur is BildirimTuru.UzunBekleme or BildirimTuru.SaklamaSuresiDoldu
                     && b.EsyaId is { } id && !bekleyenIdler.Contains(id)))
            OkunduYap(eski.Id);

        DepoDoluluk doluluk = _depoServisi.DolulukGetir();
        if (doluluk.Toplam > 0 && doluluk.Yuzde >= 80)
            Ekle(BildirimTuru.DepoDoluyor, "Depo kapasitesi azalıyor",
                $"Deponun %{doluluk.Yuzde} kadarı dolu, {doluluk.Bos} boş bölme kaldı.",
                $"depo-{doluluk.Yuzde / 10}-{doluluk.Toplam}"); // her %10'luk artışta bir kez uyarır
    }

    private void BeklemeUyarisi(KayipEsya esya, int gun) =>
        Ekle(BildirimTuru.UzunBekleme, $"{gun} günü aşkın süredir bekliyor",
            $"{esya.KayitNo} • {esya.Ad} {esya.BeklemeGunu} gündür teslim edilmedi.",
            $"bekleme-{gun}-{esya.Id}", esya.Id);
}
