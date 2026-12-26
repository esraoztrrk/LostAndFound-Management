namespace Bulbi.BLL;

/// <summary>Fotoğraftan bulunan renk: adı ve ekranda göstermek için kırmızı-yeşil-mavi değerleri.</summary>
public record BulunanRenk(string Ad, byte R, byte G, byte B);

/// <summary>
/// Fotoğraftaki baskın rengi bulur. Yapay zekâ kullanmaz: her noktayı en yakın renk adına
/// bağlar, arka planı ayırır, sonra eşyada en çok geçen adı seçer.
/// </summary>
public class RenkServisi
{
    // Her renk adının örnek değeri.
    private static readonly BulunanRenk[] _palet =
    [
        new("Siyah", 28, 28, 30), new("Beyaz", 246, 246, 246), new("Gri", 128, 128, 130), new("Gümüş", 192, 194, 198),
        new("Kırmızı", 205, 32, 38), new("Bordo", 112, 22, 40), new("Turuncu", 240, 122, 32), new("Sarı", 246, 212, 52),
        new("Altın", 200, 160, 72), new("Yeşil", 46, 140, 68), new("Mavi", 42, 112, 212), new("Lacivert", 26, 42, 96),
        new("Turkuaz", 42, 180, 186), new("Mor", 116, 60, 162), new("Pembe", 236, 130, 172), new("Kahverengi", 112, 70, 42),
        new("Bej", 220, 200, 166)
    ];

    /// <summary>Formdaki renk listesinde gösterilen adlar.</summary>
    public static IReadOnlyList<string> RenkAdlari { get; } =
        [.. _palet.Select(p => p.Ad), "Şeffaf", "Çok renkli"];

    /// <summary>Renk adının ekranda gösterilecek değeri. Bilinmeyen ad için null.</summary>
    public static BulunanRenk? AdindanBul(string ad) => _palet.FirstOrDefault(p => p.Ad == ad);

    /// <summary>
    /// Küçültülmüş fotoğrafın noktalarını inceler.
    /// </summary>
    /// <param name="rgb">Noktalar sırayla: R,G,B,R,G,B... Uzunluğu genişlik x yükseklik x 3 olmalı.</param>
    public BulunanRenk BaskinRengiBul(byte[] rgb, int genislik, int yukseklik)
    {
        if (genislik <= 0 || yukseklik <= 0 || rgb.Length != genislik * yukseklik * 3)
            throw new ArgumentException("Görüntü verisi boyutlarla uyuşmuyor.");

        // 1) Her noktayı en yakın renk adına bağla.
        var adlar = new int[genislik * yukseklik];
        for (int i = 0; i < adlar.Length; i++)
            adlar[i] = EnYakin(rgb[i * 3], rgb[i * 3 + 1], rgb[i * 3 + 2]);

        // 2) Arka planı (masa, duvar) ayır.
        bool[] arkaPlan = ArkaPlaniBul(rgb, adlar, genislik, yukseklik);

        // 3) Arka plan dışındaki noktaları say. Eşya genelde ortada olduğu için
        //    ortadaki noktalar 3 kat değerlidir.
        double[] hepsi = new double[_palet.Length], esya = new double[_palet.Length];
        for (int i = 0; i < adlar.Length; i++)
        {
            int x = i % genislik, y = i / genislik;
            bool orta = Math.Abs(x - genislik / 2.0) < genislik / 4.0 && Math.Abs(y - yukseklik / 2.0) < yukseklik / 4.0;
            double agirlik = orta ? 3 : 1;
            hepsi[adlar[i]] += agirlik;
            if (!arkaPlan[i]) esya[adlar[i]] += agirlik;
        }

        // Geriye neredeyse hiç nokta kalmadıysa eşya fotoğrafı tamamen kaplıyordur; o zaman hepsine bakılır.
        bool kapliyor = esya.Sum() < hepsi.Sum() * 0.04;
        double[] bakilacak = kapliyor ? hepsi : esya;
        int secilen = Array.IndexOf(bakilacak, bakilacak.Max());

        // 4) Seçilen renge ait noktaların ortalamasını alarak gerçek tonu göster.
        long r = 0, g = 0, b = 0, adet = 0;
        for (int i = 0; i < adlar.Length; i++)
        {
            if (adlar[i] != secilen || (arkaPlan[i] && !kapliyor)) continue;
            r += rgb[i * 3];
            g += rgb[i * 3 + 1];
            b += rgb[i * 3 + 2];
            adet++;
        }
        return new BulunanRenk(_palet[secilen].Ad, (byte)(r / adet), (byte)(g / adet), (byte)(b / adet));
    }

    /// <summary>
    /// Paint'teki boya kovası gibi çalışır: fotoğrafın kenarından başlar, rengi yavaş yavaş değişen
    /// komşu noktalara yayılır, keskin bir renk farkına (eşyanın kenarına) gelince durur.
    /// Böylece ışık yüzünden bir köşesi açık, bir köşesi koyu görünen masa da arka plan sayılır.
    /// </summary>
    private static bool[] ArkaPlaniBul(byte[] rgb, int[] adlar, int genislik, int yukseklik)
    {
        const int enCokFark = 30; // komşu iki noktanın R, G ve B farklarının toplamı
        List<int> kenar = Enumerable.Range(0, adlar.Length)
            .Where(i => i % genislik == 0 || i % genislik == genislik - 1 || i < genislik || i >= adlar.Length - genislik).ToList();
        // Kenara az değen renk eşyanın kendisi olabilir (örnek: ucu dışarı taşan atkı); oradan başlamıyoruz.
        HashSet<int> baslangicRenkleri = kenar.GroupBy(i => adlar[i]).Where(g => g.Count() >= kenar.Count * 0.15).Select(g => g.Key).ToHashSet();

        var arkaPlan = new bool[adlar.Length];
        var sira = new Queue<int>(kenar.Where(i => baslangicRenkleri.Contains(adlar[i]))); // Queue: ilk giren ilk çıkar
        foreach (int i in sira) arkaPlan[i] = true;
        while (sira.Count > 0)
        {
            int i = sira.Dequeue(), x = i % genislik, y = i / genislik;
            foreach ((int kx, int ky) in new[] { (x - 1, y), (x + 1, y), (x, y - 1), (x, y + 1) })
            {
                if (kx < 0 || ky < 0 || kx >= genislik || ky >= yukseklik) continue;
                int k = ky * genislik + kx;
                if (arkaPlan[k] || Fark(rgb, i, k) > enCokFark) continue;
                arkaPlan[k] = true;
                sira.Enqueue(k);
            }
        }
        return arkaPlan;
    }

    private static int Fark(byte[] rgb, int a, int b) =>
        Math.Abs(rgb[a * 3] - rgb[b * 3]) + Math.Abs(rgb[a * 3 + 1] - rgb[b * 3 + 1]) + Math.Abs(rgb[a * 3 + 2] - rgb[b * 3 + 2]);

    /// <summary>
    /// İki renk arasındaki uzaklığı ölçüp paletteki en yakın rengin sırasını verir.
    /// Göz yeşile daha duyarlı olduğu için yeşil farkı daha ağır sayılır.
    /// </summary>
    private static int EnYakin(int r, int g, int b)
    {
        int enIyi = 0;
        double enKucuk = double.MaxValue;
        for (int i = 0; i < _palet.Length; i++)
        {
            BulunanRenk p = _palet[i];
            double ortKirmizi = (r + p.R) / 2.0;
            double dr = r - p.R, dg = g - p.G, db = b - p.B;
            double uzaklik = (2 + ortKirmizi / 256) * dr * dr + 4 * dg * dg + (2 + (255 - ortKirmizi) / 256) * db * db;
            if (uzaklik >= enKucuk) continue;
            enKucuk = uzaklik;
            enIyi = i;
        }
        return enIyi;
    }
}
