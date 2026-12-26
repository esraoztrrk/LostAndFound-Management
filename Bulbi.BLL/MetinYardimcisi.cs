using System.Globalization;
using System.Text;

namespace Bulbi.BLL;

/// <summary>Yazılarla ilgili ortak işler: Türkçe karşılaştırma, maskeleme, numara üretme.</summary>
public static class MetinYardimcisi
{
    /// <summary>Türkçe kuralları: "I" harfinin küçüğü "ı", "İ" harfinin küçüğü "i" olur.</summary>
    public static readonly CultureInfo Turkce = CultureInfo.GetCultureInfo("tr-TR");

    // Karşılaştırmada anlam taşımayan kelimeler. "ve" ortak diye iki eşya benzer sayılmasın.
    private static readonly HashSet<string> _onemsizKelimeler =
        ["ve", "ile", "bir", "icin", "olan", "var", "yok", "cok", "gibi", "renkli", "renk", "uzerinde", "icinde", "esya", "adet"];

    /// <summary>
    /// Yazıyı karşılaştırmaya hazırlar: küçük harfe çevirir, Türkçe harfleri sadeleştirir,
    /// noktalama işaretlerini atar. "Şemsiye!" ile "semsiye" aynı sonuca ulaşır.
    /// </summary>
    public static string Sadelestir(string? metin)
    {
        if (string.IsNullOrWhiteSpace(metin)) return "";

        var sonuc = new StringBuilder(metin.Length);
        foreach (char harf in metin.ToLower(Turkce))
        {
            char yeni = harf switch
            {
                'ç' => 'c',
                'ğ' => 'g',
                'ı' => 'i',
                'ö' => 'o',
                'ş' => 's',
                'ü' => 'u',
                'â' => 'a',
                'î' => 'i',
                'û' => 'u',
                _ => char.IsLetterOrDigit(harf) ? harf : ' ' // harf ve rakam dışındakiler boşluk olur
            };

            // Yan yana iki boşluk oluşmasın.
            if (yeni != ' ' || (sonuc.Length > 0 && sonuc[^1] != ' '))
                sonuc.Append(yeni);
        }
        return sonuc.ToString().Trim();
    }

    /// <summary>Yazıyı anlamlı kelimelere böler. HashSet aynı kelimeyi iki kez tutmaz.</summary>
    public static HashSet<string> Kelimeler(params string?[] metinler) =>
        Sadelestir(string.Join(' ', metinler))
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Where(k => k.Length > 1 && !_onemsizKelimeler.Contains(k))
            .ToHashSet();

    /// <summary>
    /// Kimlik ya da telefon numarasını gizler: ilk 2 ve son 2 karakter kalır, arası yıldız olur.
    /// "12345678901" → "12*******01"
    /// </summary>
    public static string Maskele(string? numara)
    {
        if (string.IsNullOrWhiteSpace(numara)) return "";
        numara = numara.Trim();

        // Çok kısa numarada baş ve sonu göstermek numaranın kendisini göstermek olurdu.
        if (numara.Length <= 5) return new string('*', numara.Length);

        return numara[..2] + new string('*', numara.Length - 4) + numara[^2..];
    }

    /// <summary>
    /// Sıradaki kayıt numarasını üretir: BLB-2026-0001, BLB-2026-0002...
    /// O yıla ait en büyük numarayı bulup bir artırır.
    /// </summary>
    public static string SonrakiNumara(string onEk, int yil, IEnumerable<string> kullanilanlar)
    {
        string bas = $"{onEk}-{yil}-";
        int enBuyuk = kullanilanlar
            .Where(no => no.StartsWith(bas, StringComparison.Ordinal))
            .Select(no => int.TryParse(no[bas.Length..], out int sayi) ? sayi : 0)
            .DefaultIfEmpty(0) // hiç kayıt yoksa 0 kabul et
            .Max();
        return $"{bas}{enBuyuk + 1:D4}";
    }
}
