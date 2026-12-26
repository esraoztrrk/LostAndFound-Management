using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>Kategorileri, konumları ve kurum ayarlarını yönetir. Değişiklikleri yalnızca yönetici yapabilir.</summary>
public class TanimServisi
{
    private readonly IKayitDeposu<Kategori> _kategoriler;
    private readonly IKayitDeposu<Konum> _konumlar;
    private readonly IKayitDeposu<KayipBildirimi> _bildirimler;
    private readonly IEsyaDeposu _esyaDeposu;
    private readonly IAyarDeposu _ayarDeposu;
    private readonly IslemServisi _islemler;
    private readonly OturumServisi _oturum;

    public TanimServisi(
        IKayitDeposu<Kategori> kategoriler, IKayitDeposu<Konum> konumlar, IKayitDeposu<KayipBildirimi> bildirimler,
        IEsyaDeposu esyaDeposu, IAyarDeposu ayarDeposu, IslemServisi islemler, OturumServisi oturum)
    {
        _kategoriler = kategoriler;
        _konumlar = konumlar;
        _bildirimler = bildirimler;
        _esyaDeposu = esyaDeposu;
        _ayarDeposu = ayarDeposu;
        _islemler = islemler;
        _oturum = oturum;
    }

    // ---------------------------- KATEGORİLER ----------------------------

    public List<Kategori> KategorileriGetir() => _kategoriler.TumunuGetir();

    public void KategoriEkle(string ad)
    {
        _oturum.YoneticiOlmali("Kategori eklemek");
        ad = AdiDenetle(ad, _kategoriler.TumunuGetir().Select(k => k.Ad));
        _kategoriler.Ekle(new Kategori { Ad = ad });
        _islemler.DegisiklikBildir();
    }

    /// <summary>Adı değiştirir ve bu kategoriyi kullanan bütün kayıtlara yeni adı yazar.</summary>
    public void KategoriAdiDegistir(int id, string yeniAd)
    {
        _oturum.YoneticiOlmali("Kategori adını değiştirmek");
        Kategori kategori = _kategoriler.IdIleGetir(id) ?? throw new IsKuraliHatasi("Kategori bulunamadı.");
        string eskiAd = kategori.Ad;
        yeniAd = AdiDenetle(yeniAd, _kategoriler.TumunuGetir().Where(k => k.Id != id).Select(k => k.Ad));

        kategori.Ad = yeniAd;
        _kategoriler.Guncelle(kategori);
        foreach (KayipEsya esya in _esyaDeposu.TumunuGetir().Where(e => e.Kategori == eskiAd))
        {
            esya.Kategori = yeniAd;
            _esyaDeposu.Guncelle(esya);
        }
        foreach (KayipBildirimi bildirim in _bildirimler.TumunuGetir().Where(b => b.Kategori == eskiAd))
        {
            bildirim.Kategori = yeniAd;
            _bildirimler.Guncelle(bildirim);
        }
        _islemler.DegisiklikBildir();
    }

    /// <summary>Kullanılan kategori silinemez; yoksa eşyalar olmayan bir kategoriyi gösterirdi.</summary>
    public void KategoriSil(int id)
    {
        _oturum.YoneticiOlmali("Kategori silmek");
        Kategori kategori = _kategoriler.IdIleGetir(id) ?? throw new IsKuraliHatasi("Kategori bulunamadı.");
        int kullanan = _esyaDeposu.TumunuGetir().Count(e => e.Kategori == kategori.Ad)
                     + _bildirimler.TumunuGetir().Count(b => b.Kategori == kategori.Ad);
        if (kullanan > 0)
            throw new IsKuraliHatasi($"\"{kategori.Ad}\" kategorisi {kullanan} kayıtta kullanılıyor, silinemez.");

        _kategoriler.Sil(id);
        _islemler.DegisiklikBildir();
    }

    // ---------------------------- KONUMLAR ----------------------------

    public List<Konum> KonumlariGetir() => _konumlar.TumunuGetir();

    public void KonumEkle(string ad)
    {
        _oturum.YoneticiOlmali("Konum eklemek");
        ad = AdiDenetle(ad, _konumlar.TumunuGetir().Select(k => k.Ad));
        _konumlar.Ekle(new Konum { Ad = ad });
        _islemler.DegisiklikBildir();
    }

    public void KonumAdiDegistir(int id, string yeniAd)
    {
        _oturum.YoneticiOlmali("Konum adını değiştirmek");
        Konum konum = _konumlar.IdIleGetir(id) ?? throw new IsKuraliHatasi("Konum bulunamadı.");
        string eskiAd = konum.Ad;
        yeniAd = AdiDenetle(yeniAd, _konumlar.TumunuGetir().Where(k => k.Id != id).Select(k => k.Ad));

        konum.Ad = yeniAd;
        _konumlar.Guncelle(konum);
        foreach (KayipEsya esya in _esyaDeposu.TumunuGetir().Where(e => e.Konum == eskiAd))
        {
            esya.Konum = yeniAd;
            _esyaDeposu.Guncelle(esya);
        }
        foreach (KayipBildirimi bildirim in _bildirimler.TumunuGetir().Where(b => b.Konum == eskiAd))
        {
            bildirim.Konum = yeniAd;
            _bildirimler.Guncelle(bildirim);
        }
        _islemler.DegisiklikBildir();
    }

    public void KonumSil(int id)
    {
        _oturum.YoneticiOlmali("Konum silmek");
        Konum konum = _konumlar.IdIleGetir(id) ?? throw new IsKuraliHatasi("Konum bulunamadı.");
        int kullanan = _esyaDeposu.TumunuGetir().Count(e => e.Konum == konum.Ad)
                     + _bildirimler.TumunuGetir().Count(b => b.Konum == konum.Ad);
        if (kullanan > 0)
            throw new IsKuraliHatasi($"\"{konum.Ad}\" konumu {kullanan} kayıtta kullanılıyor, silinemez.");

        _konumlar.Sil(id);
        _islemler.DegisiklikBildir();
    }

    // ---------------------------- KURUM AYARLARI ----------------------------

    public KurumAyarlari AyarlariGetir() => _ayarDeposu.Getir();

    public void AyarlariKaydet(KurumAyarlari ayarlar)
    {
        ArgumentNullException.ThrowIfNull(ayarlar);
        _oturum.YoneticiOlmali("Kurum ayarlarını değiştirmek");
        if (string.IsNullOrWhiteSpace(ayarlar.KurumAdi))
            throw new IsKuraliHatasi("Kurum adı boş bırakılamaz.", nameof(KurumAyarlari.KurumAdi));
        if (string.IsNullOrWhiteSpace(ayarlar.GorevliAdi))
            throw new IsKuraliHatasi("Yetkili görevli adı boş bırakılamaz.", nameof(KurumAyarlari.GorevliAdi));
        if (ayarlar.IlkUyariGun < 1 || ayarlar.IkinciUyariGun <= ayarlar.IlkUyariGun || ayarlar.SaklamaSuresiGun <= ayarlar.IkinciUyariGun)
            throw new IsKuraliHatasi("Süreler sırayla artmalıdır: ilk uyarı < ikinci uyarı < saklama süresi.", nameof(KurumAyarlari.SaklamaSuresiGun));

        _ayarDeposu.Kaydet(ayarlar);
        _islemler.DegisiklikBildir();
    }

    /// <summary>Ad boş mu, daha önce kullanılmış mı? Uygunsa temizlenmiş halini döndürür.</summary>
    private static string AdiDenetle(string? ad, IEnumerable<string> mevcutlar)
    {
        if (string.IsNullOrWhiteSpace(ad)) throw new IsKuraliHatasi("Ad boş bırakılamaz.");
        ad = ad.Trim();
        string sade = MetinYardimcisi.Sadelestir(ad);
        if (mevcutlar.Any(m => MetinYardimcisi.Sadelestir(m) == sade))
            throw new IsKuraliHatasi($"\"{ad}\" zaten kayıtlı.");
        return ad;
    }
}
