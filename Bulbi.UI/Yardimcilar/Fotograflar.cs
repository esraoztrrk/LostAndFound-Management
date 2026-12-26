using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Bulbi.Entities;

namespace Bulbi.UI.Yardimcilar;

/// <summary>
/// Fotoğraflarla ilgili işler: dosyadan okuma, küçültme, bozuk dosyayı yakalama ve noktaları verme.
/// Programda fotoğraf hep byte[] olarak dolaşır; dosya yolu saklanmaz.
/// </summary>
public static class Fotograflar
{
    /// <summary>Dosya seçme penceresinde gösterilecek türler.</summary>
    public const string DosyaSuzgeci = "Fotoğraflar (*.jpg;*.jpeg;*.png)|*.jpg;*.jpeg;*.png";

    private const int EnUzunKenar = 1000; // daha büyük fotoğraflar buna küçültülür, bellek boşuna dolmaz
    private const long EnBuyukDosya = 25 * 1024 * 1024;

    // Küçük resimleri her çizimde yeniden üretmemek için saklıyoruz. ConditionalWeakTable, fotoğraf
    // bellekten silinince ona ait küçük resmi de kendiliğinden bırakır; yani bellek sızıntısı olmaz.
    private static readonly ConditionalWeakTable<byte[], Image> _kucukler = new();

    /// <summary>Seçilen dosyayı okur, gerekiyorsa küçültür ve bayt dizisi olarak verir.</summary>
    public static byte[] DosyadanOku(string yol)
    {
        string uzanti = Path.GetExtension(yol).ToLowerInvariant();
        if (uzanti is not (".jpg" or ".jpeg" or ".png"))
            throw new IsKuraliHatasi("Yalnızca JPG, JPEG ve PNG dosyaları seçilebilir.");
        try
        {
            if (new FileInfo(yol).Length > EnBuyukDosya) throw new IsKuraliHatasi("Fotoğraf 25 MB'tan büyük olamaz.");
            using Bitmap resim = Ac(File.ReadAllBytes(yol)) ?? throw new IsKuraliHatasi("Bu dosya bozuk ya da bir fotoğraf değil.");
            return Hazirla(resim);
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            throw new IsKuraliHatasi("Dosya okunamadı. Başka bir programda açık olabilir.");
        }
    }

    /// <summary>Resmi en fazla 1000 piksele küçültüp JPEG olarak sıkıştırır.</summary>
    public static byte[] Hazirla(Image resim)
    {
        using Bitmap kucuk = Kucult(resim, EnUzunKenar);
        using var bellek = new MemoryStream();
        kucuk.Save(bellek, ImageFormat.Jpeg);
        return bellek.ToArray();
    }

    /// <summary>
    /// Bayt dizisini resme çevirir. Veri yoksa ya da bozuksa hata vermez, null döner.
    /// Dönen resmi kullanan taraf işi bitince Dispose etmelidir.
    /// </summary>
    public static Bitmap? Ac(byte[]? veri)
    {
        if (veri == null || veri.Length == 0) return null;
        try
        {
            using var akis = new MemoryStream(veri);
            using Image resim = Image.FromStream(akis);
            YonuDuzelt(resim);
            return new Bitmap(resim); // kopyası, akış kapansa da kullanılabilir
        }
        catch (Exception hata) when (hata is ArgumentException or OutOfMemoryException or ExternalException)
        {
            return null; // GDI+ bozuk resimde bu hataları verir; "fotoğraf yok" gibi davranıyoruz
        }
    }

    /// <summary>Listelerde kullanılan küçük resim. Aynı fotoğraf için bir kez üretilir.</summary>
    public static Image? Kucuk(byte[]? veri)
    {
        if (veri == null) return null;
        if (_kucukler.TryGetValue(veri, out Image? hazir)) return hazir;

        using Bitmap? resim = Ac(veri);
        if (resim == null) return null;
        Image kucuk = Kucult(resim, 360);
        _kucukler.Add(veri, kucuk);
        return kucuk;
    }

    /// <summary>Renk analizi için küçültülmüş resmin noktalarını R,G,B sırasıyla verir.</summary>
    public static (byte[] Rgb, int Genislik, int Yukseklik)? RenkNoktalari(byte[]? veri)
    {
        using Bitmap? resim = Ac(veri);
        if (resim == null) return null;
        using Bitmap kucuk = Kucult(resim, 80); // 80 piksel renk bulmaya yeter, hesap hızlı olur
        byte[] bgra = Noktalar(kucuk);
        var rgb = new byte[kucuk.Width * kucuk.Height * 3];
        for (int i = 0; i < rgb.Length / 3; i++)
            (rgb[i * 3], rgb[i * 3 + 1], rgb[i * 3 + 2]) = (bgra[i * 4 + 2], bgra[i * 4 + 1], bgra[i * 4]);
        return (rgb, kucuk.Width, kucuk.Height);
    }

    /// <summary>Resmin bütün noktalarını mavi, yeşil, kırmızı, saydamlık sırasıyla verir.</summary>
    public static byte[] Noktalar(Bitmap resim)
    {
        var alan = new Rectangle(0, 0, resim.Width, resim.Height);
        BitmapData veri = resim.LockBits(alan, ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
        try
        {
            var noktalar = new byte[resim.Width * resim.Height * 4];
            Marshal.Copy(veri.Scan0, noktalar, 0, noktalar.Length);
            return noktalar;
        }
        finally
        {
            resim.UnlockBits(veri); // finally: hata çıksa bile kilit açılır
        }
    }

    /// <summary>Oranı bozmadan küçültür. Zaten küçükse aynı boyutta kopyasını verir.</summary>
    private static Bitmap Kucult(Image resim, int enUzunKenar)
    {
        double olcek = Math.Min(1.0, enUzunKenar / (double)Math.Max(resim.Width, resim.Height));
        var sonuc = new Bitmap(Math.Max(1, (int)(resim.Width * olcek)), Math.Max(1, (int)(resim.Height * olcek)));
        using Graphics g = Graphics.FromImage(sonuc);
        g.Clear(Color.White); // saydam PNG'nin arkası siyah değil beyaz olsun
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
        g.DrawImage(resim, 0, 0, sonuc.Width, sonuc.Height);
        return sonuc;
    }

    /// <summary>
    /// Telefonlar fotoğrafı yan kaydedip "şu kadar döndür" bilgisini ayrıca yazar (274 numaralı özellik).
    /// Bu bilgiye uymazsak dik çekilen fotoğraf yan görünür.
    /// </summary>
    private static void YonuDuzelt(Image resim)
    {
        const int yonOzelligi = 274;
        if (!resim.PropertyIdList.Contains(yonOzelligi)) return;
        RotateFlipType donus = resim.GetPropertyItem(yonOzelligi)?.Value?[0] switch
        {
            3 => RotateFlipType.Rotate180FlipNone,
            6 => RotateFlipType.Rotate90FlipNone,
            8 => RotateFlipType.Rotate270FlipNone,
            _ => RotateFlipType.RotateNoneFlipNone
        };
        resim.RotateFlip(donus);
    }
}
