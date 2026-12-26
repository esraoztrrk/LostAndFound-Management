using Bulbi.BLL;
using Bulbi.DAL;
using Bulbi.Entities;

// Static List bütün testlerde ortaktır. İki test aynı anda çalışırsa birbirinin kaydını görür.
// Bu satır testleri sırayla çalıştırır.
[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace Bulbi.Tests;

/// <summary>
/// Test sınıflarının ortak hazırlığı. xUnit her test için sınıfı yeniden oluşturur;
/// yani kurucu her testten ÖNCE çalışır ve listeleri boşaltır. Dispose ise testten SONRA temizler.
/// </summary>
public abstract class TestOrtami : IDisposable
{
    protected readonly SahteEsyaDeposu EsyaDeposu = new();
    protected readonly SahteKayitDeposu<KayipBildirimi> BildirimDeposu = new();
    protected readonly SahteKayitDeposu<IslemKaydi> IslemDeposu = new();
    protected readonly SahteKayitDeposu<Bildirim> UyariDeposu = new();
    protected readonly SahteAyarDeposu AyarDeposu = new();

    protected readonly OturumServisi Oturum = new(new SahteKullaniciDeposu());
    protected readonly IslemServisi Islemler;
    protected readonly DepoServisi Depo;
    protected readonly BildirimServisi Uyarilar;
    protected readonly EsyaServisi Esyalar;
    protected readonly EslestirmeServisi Eslestirme;
    protected readonly KayipBildirimiServisi Kayiplar;
    protected readonly TanimServisi Tanimlar;
    protected readonly IstatistikServisi Istatistik;

    protected TestOrtami()
    {
        Temizle();
        Oturum.GirisYap("admin", "Bulbi123!"); // testler yönetici olarak çalışır
        var bolmeler = new SahteKayitDeposu<DepoBolmesi>();
        Islemler = new IslemServisi(IslemDeposu);
        Depo = new DepoServisi(EsyaDeposu, bolmeler, Islemler, Oturum);
        Uyarilar = new BildirimServisi(UyariDeposu, EsyaDeposu, AyarDeposu, Depo);
        Esyalar = new EsyaServisi(EsyaDeposu, new SahteKayitDeposu<SilinenEsya>(), Depo, Uyarilar, Islemler, Oturum);
        Eslestirme = new EslestirmeServisi(EsyaDeposu, BildirimDeposu, new SahteKayitDeposu<ReddedilenEslesme>(), Uyarilar, Islemler);
        Kayiplar = new KayipBildirimiServisi(BildirimDeposu, Islemler);
        Tanimlar = new TanimServisi(new SahteKayitDeposu<Kategori>(), new SahteKayitDeposu<Konum>(), BildirimDeposu, EsyaDeposu, AyarDeposu, Islemler, Oturum);
        Istatistik = new IstatistikServisi(EsyaDeposu, Depo, AyarDeposu);
    }

    /// <summary>Zorunlu "bulunduğu yer" bilgisi dolu örnek eşyalar.</summary>
    protected static StandartEsya Standart(string ad) => new(ad) { Konum = "Kütüphane" };
    protected static DegerliEsya Degerli(string ad) => new(ad) { Konum = "Yemekhane" };

    protected void DemoYukle() => new DemoVerisi(EsyaDeposu, BildirimDeposu, new SahteKayitDeposu<DepoBolmesi>(),
        new SahteKayitDeposu<Kategori>(), new SahteKayitDeposu<Konum>(), IslemDeposu).Yukle();

    public void Dispose()
    {
        Temizle();
        GC.SuppressFinalize(this);
    }

    private static void Temizle()
    {
        SahteEsyaDeposu.TestIcinTemizle();
        SahteKayitDeposu<KayipBildirimi>.TestIcinTemizle();
        SahteKayitDeposu<IslemKaydi>.TestIcinTemizle();
        SahteKayitDeposu<Bildirim>.TestIcinTemizle();
        SahteKayitDeposu<DepoBolmesi>.TestIcinTemizle();
        SahteKayitDeposu<SilinenEsya>.TestIcinTemizle();
        SahteKayitDeposu<ReddedilenEslesme>.TestIcinTemizle();
        SahteKayitDeposu<Kategori>.TestIcinTemizle();
        SahteKayitDeposu<Konum>.TestIcinTemizle();
        SahteAyarDeposu.TestIcinTemizle();
    }
}
