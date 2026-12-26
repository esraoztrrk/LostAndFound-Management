using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>Bir ölçütte iki kaydın birbirine uyup uymadığı.</summary>
public enum UyumDurumu
{
    Uyusuyor,
    Kismen,
    Uyusmuyor,
    BilgiYok
}

/// <summary>Tek bir ölçütün sonucu (örnek: Marka, 15 üzerinden 15, JBL = JBL).</summary>
public record EslesmeOlcutu(string Ad, int AzamiPuan, int Puan, UyumDurumu Uyum, string ArananDeger, string BulunanDeger);

/// <summary>Bir kayıp bildirimi ile bulunan bir eşyanın karşılaştırma sonucu.</summary>
public record EslesmeSonucu(KayipBildirimi Bildirim, KayipEsya Esya, List<EslesmeOlcutu> Olcutler, bool TarihUyumsuz)
{
    /// <summary>
    /// Toplam puan (0-100). Eşya, kaybolduğu söylenen günden ÖNCE bulunmuşsa aynı eşya olamaz;
    /// diğer bilgiler tutsa bile puan 49'u geçemez ve sonuç "düşük" kalır.
    /// </summary>
    public int Puan
    {
        get
        {
            int toplam = Olcutler.Sum(o => o.Puan);
            return TarihUyumsuz ? Math.Min(toplam, 49) : toplam;
        }
    }

    public string Seviye => Puan >= 80 ? "Yüksek benzerlik" : Puan >= 50 ? "Orta benzerlik" : "Düşük benzerlik";
}

/// <summary>
/// Kayıp bildirimleri ile bulunan eşyaları karşılaştırıp puan verir.
/// Yapay zekâ servisi kullanmaz; her puanın nereden geldiği açıkça görülebilir.
///
/// Puanlar: Kategori 20, Marka 15, Model 15, Renk 15, Konum 15, Tarih 10, Açıklama 10 = 100
/// </summary>
public class EslestirmeServisi
{
    /// <summary>Bu puandan itibaren görevliye "olası eşleşme" bildirimi gider.</summary>
    public const int BildirimEsigi = 50;

    // Aynı olmayan ama birbirine yakın sayılan kategoriler ve renkler.
    private static readonly string[][] _yakinKategoriler =
        [["elektronik", "telefon", "bilgisayar ve tablet"], ["taki ve mucevher", "saat", "aksesuar"], ["cuzdan", "para", "canta ve valiz"]];

    private static readonly string[][] _yakinRenkler =
        [["mavi", "lacivert", "turkuaz"], ["gri", "gumus"], ["kirmizi", "bordo"], ["beyaz", "bej", "krem"], ["sari", "altin"], ["mor", "pembe"], ["siyah", "lacivert"]];

    private readonly IEsyaDeposu _esyaDeposu;
    private readonly IKayitDeposu<KayipBildirimi> _bildirimDeposu;
    private readonly IKayitDeposu<ReddedilenEslesme> _redDeposu;
    private readonly BildirimServisi _bildirimler;
    private readonly IslemServisi _islemler;

    public EslestirmeServisi(
        IEsyaDeposu esyaDeposu, IKayitDeposu<KayipBildirimi> bildirimDeposu,
        IKayitDeposu<ReddedilenEslesme> redDeposu, BildirimServisi bildirimler, IslemServisi islemler)
    {
        _esyaDeposu = esyaDeposu;
        _bildirimDeposu = bildirimDeposu;
        _redDeposu = redDeposu;
        _bildirimler = bildirimler;
        _islemler = islemler;
    }

    /// <summary>
    /// Açık bildirimleri bekleyen eşyalarla karşılaştırır, en yüksek puanlıyı başa koyar.
    /// Reddedilen eşleşmeler ile kapalı bildirimler ve teslim edilmiş eşyalar listeye girmez.
    /// </summary>
    public List<EslesmeSonucu> EslesmeleriGetir(int enAzPuan = BildirimEsigi)
    {
        List<KayipEsya> esyalar = _esyaDeposu.TumunuGetir().Where(e => e.Durum == EsyaDurumu.Bulundu).ToList();
        HashSet<(int, int)> reddedilenler = _redDeposu.TumunuGetir().Select(r => (r.KayipBildirimiId, r.EsyaId)).ToHashSet();

        var sonuclar = new List<EslesmeSonucu>();
        foreach (KayipBildirimi bildirim in _bildirimDeposu.TumunuGetir().Where(b => !b.Kapali))
        {
            foreach (KayipEsya esya in esyalar)
            {
                if (reddedilenler.Contains((bildirim.Id, esya.Id))) continue;

                EslesmeSonucu sonuc = Karsilastir(bildirim, esya);
                if (sonuc.Puan >= enAzPuan) sonuclar.Add(sonuc);
            }
        }
        return sonuclar.OrderByDescending(s => s.Puan).ToList();
    }

    /// <summary>Tek bir bildirim ile tek bir eşyayı yedi ölçüte göre puanlar.</summary>
    public EslesmeSonucu Karsilastir(KayipBildirimi b, KayipEsya e)
    {
        // Gün farkı: bulunma günü - kaybolma günü. Eksi çıkarsa eşya kaybolmadan önce bulunmuş demektir.
        int gunFarki = (e.BulunmaTarihi.Date - b.KaybolmaTarihi.Date).Days;

        List<EslesmeOlcutu> olcutler =
        [
            KategoriOlcutu(b.Kategori, e.Kategori),
            MetinOlcutu("Marka", 15, b.Marka, e.Marka),
            MetinOlcutu("Model", 15, b.Model, e.Model),
            RenkOlcutu(b.Renk, e.Renk),
            MetinOlcutu("Konum", 15, b.Konum, e.Konum),
            TarihOlcutu(gunFarki, b.KaybolmaTarihi, e.BulunmaTarihi),
            AciklamaOlcutu(b, e)
        ];
        return new EslesmeSonucu(b, e, olcutler, TarihUyumsuz: gunFarki < 0);
    }

    /// <summary>Görevli "bunlar aynı eşya değil" derse bu ikili bir daha önerilmez.</summary>
    public void Reddet(int kayipBildirimiId, int esyaId)
    {
        _redDeposu.Ekle(new ReddedilenEslesme { KayipBildirimiId = kayipBildirimiId, EsyaId = esyaId });
        _islemler.DegisiklikBildir();
    }

    /// <summary>
    /// Yeni eşya ya da yeni bildirim kaydedilince çağrılır. Eşiği geçen eşleşmeleri görevliye bildirir.
    /// Kendi başına teslim işlemi YAPMAZ, sadece haber verir.
    /// </summary>
    /// <returns>Bulunan eşleşmeler (en yüksek puanlı ilk sırada).</returns>
    public List<EslesmeSonucu> YeniKaydiKarsilastir(int? esyaId = null, int? kayipBildirimiId = null)
    {
        List<EslesmeSonucu> bulunanlar = EslesmeleriGetir()
            .Where(s => (esyaId == null || s.Esya.Id == esyaId) &&
                        (kayipBildirimiId == null || s.Bildirim.Id == kayipBildirimiId))
            .ToList();

        foreach (EslesmeSonucu s in bulunanlar)
        {
            _bildirimler.Ekle(BildirimTuru.OlasiEslesme, "Olası eşleşme bulundu",
                $"{s.Bildirim.BildirimNo} ile {s.Esya.KayitNo} (%{s.Puan} benzerlik)",
                $"eslesme-{s.Bildirim.Id}-{s.Esya.Id}", s.Esya.Id, s.Bildirim.Id);
        }

        if (bulunanlar.Count > 0)
        {
            EslesmeSonucu enIyi = bulunanlar[0];
            _islemler.Kaydet(IslemTuru.EslesmeBulundu,
                $"{enIyi.Esya.KayitNo} ile {enIyi.Bildirim.BildirimNo} arasında %{enIyi.Puan} olası eşleşme bulundu.",
                enIyi.Esya.Id);
        }
        return bulunanlar;
    }

    // ------------------------------------------------------------------
    //  ÖLÇÜTLER
    //  Ortak kural: iki taraftan biri boşsa 0 puan ve "bilgi yok". İki boş bilginin
    //  birbirine eşit olması benzerlik sayılmaz, yoksa boş kayıtlar yüksek puan alırdı.
    // ------------------------------------------------------------------

    private static EslesmeOlcutu KategoriOlcutu(string aranan, string bulunan)
    {
        const int azami = 20;
        string a = MetinYardimcisi.Sadelestir(aranan), b = MetinYardimcisi.Sadelestir(bulunan);

        // "Diğer" bir şey anlatmaz; iki kaydın da "Diğer" olması onları benzer yapmaz.
        if (a is "" or "diger" || b is "" or "diger") return BilgiYok("Kategori", azami, aranan, bulunan);
        if (a == b) return new("Kategori", azami, azami, UyumDurumu.Uyusuyor, aranan, bulunan);
        if (AyniGrupta(_yakinKategoriler, a, b)) return new("Kategori", azami, azami / 2, UyumDurumu.Kismen, aranan, bulunan);
        return new("Kategori", azami, 0, UyumDurumu.Uyusmuyor, aranan, bulunan);
    }

    private static EslesmeOlcutu RenkOlcutu(string aranan, string bulunan)
    {
        const int azami = 15;
        string a = MetinYardimcisi.Sadelestir(aranan), b = MetinYardimcisi.Sadelestir(bulunan);

        if (a == "" || b == "") return BilgiYok("Renk", azami, aranan, bulunan);
        if (a == b) return new("Renk", azami, azami, UyumDurumu.Uyusuyor, aranan, bulunan);
        if (AyniGrupta(_yakinRenkler, a, b)) return new("Renk", azami, 8, UyumDurumu.Kismen, aranan, bulunan);
        return new("Renk", azami, 0, UyumDurumu.Uyusmuyor, aranan, bulunan);
    }

    /// <summary>
    /// Marka, model ve konum için: tam aynıysa tam puan, bazı kelimeler ortaksa
    /// ortak kelime oranı kadar puan ("Galaxy S22" ile "Galaxy S21" → yarısı).
    /// </summary>
    private static EslesmeOlcutu MetinOlcutu(string ad, int azami, string aranan, string bulunan)
    {
        string a = MetinYardimcisi.Sadelestir(aranan), b = MetinYardimcisi.Sadelestir(bulunan);

        if (a == "" || b == "") return BilgiYok(ad, azami, aranan, bulunan);
        if (a == b) return new(ad, azami, azami, UyumDurumu.Uyusuyor, aranan, bulunan);

        HashSet<string> x = a.Split(' ').ToHashSet(), y = b.Split(' ').ToHashSet();
        double oran = (double)x.Intersect(y).Count() / Math.Max(x.Count, y.Count);
        int puan = (int)Math.Round(azami * oran);
        return new(ad, azami, puan, puan > 0 ? UyumDurumu.Kismen : UyumDurumu.Uyusmuyor, aranan, bulunan);
    }

    /// <summary>Eşya kaybolduktan ne kadar kısa süre sonra bulunduysa puan o kadar yüksektir.</summary>
    private static EslesmeOlcutu TarihOlcutu(int gunFarki, DateTime kaybolma, DateTime bulunma)
    {
        int puan = gunFarki switch
        {
            < 0 => 0,   // kaybolmadan önce bulunmuş olamaz
            <= 1 => 10,
            <= 3 => 8,
            <= 7 => 5,
            <= 30 => 2,
            _ => 0
        };
        UyumDurumu uyum = puan >= 8 ? UyumDurumu.Uyusuyor : puan > 0 ? UyumDurumu.Kismen : UyumDurumu.Uyusmuyor;
        return new("Tarih", 10, puan, uyum, kaybolma.ToString("dd.MM.yyyy"), bulunma.ToString("dd.MM.yyyy"));
    }

    /// <summary>Eşya adı, açıklama ve ayırt edici özelliklerdeki ortak kelimelere bakar.</summary>
    private static EslesmeOlcutu AciklamaOlcutu(KayipBildirimi b, KayipEsya e)
    {
        const int azami = 10;
        HashSet<string> x = MetinYardimcisi.Kelimeler(b.EsyaAdi, b.Aciklama, b.AyirtEdiciOzellikler);
        HashSet<string> y = MetinYardimcisi.Kelimeler(e.Ad, e.Aciklama, e.AyirtEdiciOzellikler);
        if (x.Count == 0 || y.Count == 0) return BilgiYok("Açıklama", azami, b.EsyaAdi, e.Ad);

        // Kısa olan metnin kelimelerinin ne kadarı ötekinde de geçiyor? En az 3 kelime üzerinden
        // hesaplanır ki tek kelimelik bir açıklama tam puan almasın.
        int ortak = x.Intersect(y).Count();
        double oran = Math.Min(1.0, (double)ortak / Math.Max(3, Math.Min(x.Count, y.Count)));
        int puan = (int)Math.Round(azami * oran);

        UyumDurumu uyum = puan >= 7 ? UyumDurumu.Uyusuyor : puan > 0 ? UyumDurumu.Kismen : UyumDurumu.Uyusmuyor;
        return new("Açıklama", azami, puan, uyum, b.EsyaAdi, e.Ad);
    }

    private static bool AyniGrupta(string[][] gruplar, string a, string b) =>
        gruplar.Any(g => g.Contains(a) && g.Contains(b));

    private static EslesmeOlcutu BilgiYok(string ad, int azami, string aranan, string bulunan) =>
        new(ad, azami, 0, UyumDurumu.BilgiYok, aranan, bulunan);
}
