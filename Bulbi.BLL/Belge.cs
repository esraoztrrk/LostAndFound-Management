namespace Bulbi.BLL;

/// <summary>Tablo sütunundaki bilginin türü. Excel'de doğru biçimin seçilmesini sağlar.</summary>
public enum SutunTuru
{
    Metin,
    Sayi,
    Tarih,
    Yuzde
}

/// <summary>Bir sütunun başlığı, türü ve sayfadaki göreli genişliği.</summary>
public record BelgeSutunu(string Baslik, SutunTuru Tur = SutunTuru.Metin, double Oran = 1);

/// <summary>Belgedeki bir tablo. BaslikSatiri false ise "Etiket: Değer" listesi gibi çizilir.</summary>
public class BelgeTablosu
{
    public string Ad { get; init; } = "";
    public bool BaslikSatiri { get; init; } = true;
    public List<BelgeSutunu> Sutunlar { get; init; } = [];
    public List<object?[]> Satirlar { get; init; } = [];

    /// <summary>Etiket-değer çiftlerinden iki sütunlu tablo kurar. Değeri boş olanlar atlanır.</summary>
    public static BelgeTablosu Bilgiler(string ad, params (string Etiket, string? Deger)[] satirlar) => new()
    {
        Ad = ad,
        BaslikSatiri = false,
        Sutunlar = [new("Bilgi", Oran: 1), new("Değer", Oran: 2.4)],
        Satirlar = satirlar.Where(s => !string.IsNullOrWhiteSpace(s.Deger)).Select(s => new object?[] { s.Etiket, s.Deger }).ToList()
    };

    /// <summary>Hücredeki değeri okunur yazıya çevirir (tarih → 25.12.2026 14:30, yüzde → %45).</summary>
    public static string Yazi(object? deger, SutunTuru tur) => deger switch
    {
        null => "",
        DateTime t => t.ToString(t.TimeOfDay == TimeSpan.Zero ? "dd.MM.yyyy" : "dd.MM.yyyy HH:mm"),
        double s when tur == SutunTuru.Yuzde => "%" + (s * 100).ToString("0", MetinYardimcisi.Turkce),
        double s => s.ToString("0.0", MetinYardimcisi.Turkce),
        _ => deger.ToString() ?? ""
    };
}

/// <summary>
/// Yazdırılacak bir belgenin İÇERİĞİ. Görünüşü bilmez.
/// PDF'i PdfServisi, ekrandaki önizlemeyi ve yazıcı çıktısını arayüz bu içerikten üretir;
/// böylece PDF ile kâğıtta aynı bilgiler yer alır.
/// </summary>
public class Belge
{
    public string KurumAdi { get; init; } = "";
    public string KurumBilgisi { get; init; } = "";
    public byte[]? Logo { get; init; }
    public string Baslik { get; init; } = "";
    public string BelgeNo { get; init; } = "";
    public DateTime Tarih { get; init; } = DateTime.Now;
    public List<BelgeTablosu> Tablolar { get; init; } = [];

    /// <summary>Altta elle imzalanacak iki alan gösterilsin mi? (teslim tutanağı)</summary>
    public string? SolImza { get; init; }
    public string? SagImza { get; init; }

    public string DipNot { get; init; } = "";

    /// <summary>Kaydederken önerilen dosya adı (uzantısız).</summary>
    public string DosyaAdi { get; init; } = "belge";
}
