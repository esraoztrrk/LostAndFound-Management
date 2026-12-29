using Bulbi.Entities;

namespace Bulbi.DAL;

/// <summary>
/// Eşyaları geçici olarak bellekte tutan depo. Gerçek veritabanı gelene kadar kullanılır,
/// adındaki "Sahte" bunu anlatır.
/// </summary>
public class SahteEsyaDeposu : IEsyaDeposu
{
    /// <summary>
    /// STATIC LIST: Bütün kayıtların durduğu liste.
    /// private  → dışarıdan kimse listeye doğrudan ulaşamaz.
    /// static   → listeden programda yalnızca bir tane vardır, bütün ekranlar aynı veriyi görür.
    /// readonly → listenin yerine başka bir liste konamaz (içine eşya eklenebilir).
    /// Program kapanınca bellek boşalır, kayıtlar da silinir. Bu aşamada istenen budur.
    /// </summary>
    private static readonly List<KayipEsya> _esyalar = new();

    /// <summary>En son verilen numara. MySQL'deki otomatik artan (AUTO_INCREMENT) sütunun karşılığı.</summary>
    private static int _sonId;

    public void Ekle(KayipEsya esya)
    {
        ArgumentNullException.ThrowIfNull(esya);

        // Yeni eşyanın numarası 0'dır, sıradaki numarayı alır.
        // Geri dönüşüm kutusundan dönen eşyanın numarası vardır, eskisi korunur.
        if (esya.Id == 0)
            esya.IdAta(++_sonId);

        // Aynı Id ya da aynı kayıt numarası ikinci kez eklenemez.
        if (_esyalar.Any(e => e.Id == esya.Id || (esya.KayitNo.Length > 0 && e.KayitNo == esya.KayitNo)))
            throw new IsKuraliHatasi($"{esya.KayitNo} numaralı kayıt zaten var.");

        _esyalar.Add(esya);
    }

    public void Guncelle(KayipEsya esya)
    {
        ArgumentNullException.ThrowIfNull(esya);

        int sira = _esyalar.FindIndex(e => e.Id == esya.Id); // bulamazsa -1 döner
        if (sira < 0) throw KayitYok(esya.Id);

        _esyalar[sira] = esya;
    }

    public void Sil(int id)
    {
        KayipEsya esya = IdIleGetir(id) ?? throw KayitYok(id);
        _esyalar.Remove(esya);
    }

    public KayipEsya? IdIleGetir(int id) => _esyalar.FirstOrDefault(e => e.Id == id);

    /// <summary>
    /// ToList() yeni bir liste oluşturur. Asıl listeyi vermiyoruz; yoksa dışarıdan biri
    /// yanlışlıkla Clear() yazıp bütün kayıtları silebilirdi.
    /// </summary>
    public List<KayipEsya> TumunuGetir() => _esyalar.ToList();

    /// <summary>
    /// Listeyi boşaltır. IEsyaDeposu sözleşmesinde yoktur, sadece birim testleri kullanır:
    /// static liste bütün testlerde ortak olduğu için her test temiz bir listeyle başlamalıdır.
    /// </summary>
    public static void TestIcinTemizle()
    {
        _esyalar.Clear();
        _sonId = 0;
    }

    private static IsKuraliHatasi KayitYok(int id) => new($"{id} numaralı eşya kaydı bulunamadı.");
}
