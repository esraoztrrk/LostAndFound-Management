namespace Bulbi.Entities;

/// <summary>
/// Telefon, cüzdan, bilgisayar, kimlik kartı, altın gibi değerli eşyalar.
/// ": KayipEsya" yazısı kalıtımı gösterir: ad, renk, konum gibi bütün ortak bilgiler
/// ana sınıftan hazır gelir, burada tekrar yazılmaz.
/// </summary>
public class DegerliEsya : KayipEsya
{
    // ": base(ad)" → adı ana sınıfın kurucusuna gönderir, boş ad denetimi orada yapılır.
    public DegerliEsya(string ad) : base(ad) { }

    public override string TurAdi => "Değerli Eşya";

    public override bool KimlikNoZorunlu => true;

    /// <summary>
    /// Değerli eşyanın kuralı: öğrenci numarası veya T.C. kimlik numarası olmadan teslim edilemez.
    /// override = "ana sınıftaki metodun benim için olan hali budur" demektir.
    /// </summary>
    protected override void TeslimDogrula(string? kimlikNumarasi)
    {
        // IsNullOrWhiteSpace hem boş yazıyı hem de sadece boşluktan oluşan yazıyı yakalar.
        if (string.IsNullOrWhiteSpace(kimlikNumarasi))
            throw new IsKuraliHatasi(
                "Değerli eşya tesliminde Öğrenci No veya T.C. Kimlik No zorunludur.",
                nameof(TeslimAlanKimlikNo));
    }
}
