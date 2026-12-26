using Bulbi.Entities;

namespace Bulbi.DAL;

/// <summary>
/// IKayitDeposu sözleşmesinin bellekte çalışan hali.
/// C# her T türü için ayrı bir static liste oluşturur; kategoriler ile konumlar birbirine karışmaz.
/// </summary>
public class SahteKayitDeposu<T> : IKayitDeposu<T> where T : class, IKayit
{
    private static readonly List<T> _kayitlar = new();
    private static int _sonId;

    public void Ekle(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        kayit.Id = ++_sonId;
        _kayitlar.Add(kayit);
    }

    public void Guncelle(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        int sira = _kayitlar.FindIndex(k => k.Id == kayit.Id);
        if (sira < 0) throw new IsKuraliHatasi($"{kayit.Id} numaralı kayıt bulunamadı.");
        _kayitlar[sira] = kayit;
    }

    public void Sil(int id)
    {
        T kayit = IdIleGetir(id) ?? throw new IsKuraliHatasi($"{id} numaralı kayıt bulunamadı.");
        _kayitlar.Remove(kayit);
    }

    public T? IdIleGetir(int id) => _kayitlar.FirstOrDefault(k => k.Id == id);

    public List<T> TumunuGetir() => _kayitlar.ToList();

    /// <summary>Yalnızca birim testleri kullanır (bkz. SahteEsyaDeposu.TestIcinTemizle).</summary>
    public static void TestIcinTemizle()
    {
        _kayitlar.Clear();
        _sonId = 0;
    }
}

/// <summary>Kurum ayarlarını bellekte tutan depo.</summary>
public class SahteAyarDeposu : IAyarDeposu
{
    private static KurumAyarlari _ayarlar = new();

    public KurumAyarlari Getir() => _ayarlar.Kopya();

    public void Kaydet(KurumAyarlari ayarlar)
    {
        ArgumentNullException.ThrowIfNull(ayarlar);
        _ayarlar = ayarlar.Kopya();
    }

    /// <summary>Yalnızca birim testleri kullanır.</summary>
    public static void TestIcinTemizle() => _ayarlar = new KurumAyarlari();
}
