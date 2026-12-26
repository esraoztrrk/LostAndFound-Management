using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>
/// Teslim tutanağı, eşya formu ve raporların içeriğini hazırlar.
/// Kimlik ve telefon numaraları belgelere maskeli yazılır.
/// </summary>
public class BelgeServisi
{
    private readonly TanimServisi _tanimlar;
    private readonly IslemServisi _islemler;

    public BelgeServisi(TanimServisi tanimlar, IslemServisi islemler)
    {
        _tanimlar = tanimlar;
        _islemler = islemler;
    }

    /// <summary>Teslim edilmiş eşyanın tutanağı. Teslim edilmemişse belge üretmez.</summary>
    public Belge TeslimTutanagi(KayipEsya e)
    {
        if (e.Durum != EsyaDurumu.TeslimEdildi)
            throw new IsKuraliHatasi("Teslim tutanağı yalnızca teslim edilmiş eşyalar için hazırlanabilir.");

        return BelgeOlustur("KAYIP EŞYA TESLİM TUTANAĞI", "TTN-" + e.KayitNo[4..], e.KayitNo + "-teslim-tutanagi",
            [
                EsyaBilgileri(e),
                BelgeTablosu.Bilgiler("Teslim Bilgileri",
                    ("Teslim alan", e.TeslimAlanAdSoyad),
                    ("Kimlik / öğrenci no", MetinYardimcisi.Maskele(e.TeslimAlanKimlikNo)),
                    ("Telefon", MetinYardimcisi.Maskele(e.TeslimAlanTelefon)),
                    ("Teslim tarihi", e.TeslimTarihi?.ToString("dd.MM.yyyy HH:mm")),
                    ("Teslim eden görevli", e.TeslimEdenGorevli),
                    ("Açıklama", e.TeslimAciklamasi))
            ],
            solImza: "Teslim Eden", sagImza: "Teslim Alan",
            dipNot: "Yukarıda bilgileri yazılı eşya, belirtilen tarihte eksiksiz olarak teslim edilmiş ve teslim alınmıştır.",
            tarih: e.TeslimTarihi);
    }

    /// <summary>Henüz teslim edilmemiş eşyalar için bilgi formu.</summary>
    public Belge EsyaFormu(KayipEsya e) =>
        BelgeOlustur("EŞYA BİLGİ FORMU", e.KayitNo, e.KayitNo + "-bilgi-formu",
            [EsyaBilgileri(e), BelgeTablosu.Bilgiler("Kayıt Bilgileri",
                ("Durum", e.DurumAdi),
                ("Depo bölmesi", e.BolmeKodu ?? "Yerleştirilmedi"),
                ("Bekleme süresi", $"{e.BeklemeGunu} gün"),
                ("Bulan kişi", e.BulanKisi))]);

    /// <summary>Rapor ekranındaki bilgilerin yazdırılabilir hali.</summary>
    public Belge Rapor(DonemRaporu r) =>
        BelgeOlustur("KAYIP EŞYA RAPORU", $"{r.Baslangic:dd.MM.yyyy} - {r.Bitis:dd.MM.yyyy}",
            $"bulbi-rapor-{r.Baslangic:yyyyMMdd}-{r.Bitis:yyyyMMdd}", RaporTablolari(r),
            dipNot: "Bu rapor, sistemdeki kayıtlardan hesaplanmıştır.");

    /// <summary>Ekrandaki eşya listesini yazdırılabilir belgeye çevirir.</summary>
    public Belge ListeBelgesi(string baslik, BelgeTablosu tablo) =>
        BelgeOlustur(baslik, $"{tablo.Satirlar.Count} kayıt", MetinYardimcisi.Sadelestir(baslik).Replace(' ', '-'), [tablo]);

    // ------------------------------------------------------------------
    //  TABLOLAR (Excel ve yazdırma aynı tabloları kullanır)
    // ------------------------------------------------------------------

    public BelgeTablosu EsyaTablosu(IEnumerable<KayipEsya> esyalar) => new()
    {
        Ad = "Eşyalar",
        Sutunlar =
        [
            new("Kayıt No", Oran: 1.3), new("Eşya Adı", Oran: 2), new("Kategori", Oran: 1.3), new("Tür", Oran: 1.1), new("Marka"),
            new("Model"), new("Renk", Oran: 0.9), new("Bulunduğu Yer", Oran: 1.2), new("Bulunma Tarihi", SutunTuru.Tarih, 1.3),
            new("Bölme", Oran: 0.7), new("Durum", Oran: 1.2), new("Bekleme (gün)", SutunTuru.Sayi, 0.9)
        ],
        Satirlar = esyalar.Select(e => new object?[]
        {
            e.KayitNo, e.Ad, e.Kategori, e.TurAdi, e.Marka, e.Model, e.Renk, e.Konum, e.BulunmaTarihi,
            e.BolmeKodu ?? "-", e.DurumAdi, e.BeklemeGunu
        }).ToList()
    };

    public BelgeTablosu TeslimTablosu(IEnumerable<KayipEsya> teslimler) => new()
    {
        Ad = "Teslimler",
        Sutunlar =
        [
            new("Kayıt No", Oran: 1.3), new("Eşya Adı", Oran: 2), new("Tür", Oran: 1.2), new("Teslim Alan", Oran: 1.6),
            new("Kimlik / Öğrenci No", Oran: 1.4), new("Teslim Tarihi", SutunTuru.Tarih, 1.4), new("Görevli", Oran: 1.4),
            new("Bekleme (gün)", SutunTuru.Sayi, 0.9)
        ],
        Satirlar = teslimler.Select(e => new object?[]
        {
            e.KayitNo, e.Ad, e.TurAdi, e.TeslimAlanAdSoyad, MetinYardimcisi.Maskele(e.TeslimAlanKimlikNo),
            e.TeslimTarihi, e.TeslimEdenGorevli, e.BeklemeGunu
        }).ToList()
    };

    public List<BelgeTablosu> RaporTablolari(DonemRaporu r)
    {
        var tablolar = new List<BelgeTablosu>
        {
            BelgeTablosu.Bilgiler("Özet",
                ("Tarih aralığı", $"{r.Baslangic:dd.MM.yyyy} - {r.Bitis:dd.MM.yyyy}"),
                ("Bulunan eşya", r.Bulunan.ToString()),
                ("Bu dönemde teslim edilen", r.TeslimEdilen.ToString()),
                ("Hâlâ bekleyen", r.Bekleyen.ToString()),
                ("Değerli / standart", $"{r.Degerli} / {r.Standart}"),
                ("Teslim başarı oranı", $"%{r.BasariYuzdesi}"),
                ("Ortalama teslim süresi", r.OrtalamaTeslimGunu is { } gun ? $"{gun.ToString("0.0", MetinYardimcisi.Turkce)} gün" : "Teslim yok"),
                ("Depo doluluğu", $"%{r.Depo.Yuzde} ({r.Depo.Dolu} / {r.Depo.Toplam} bölme)")),
            DagilimTablosu("Kategoriler", "Kategori", r.Kategoriler),
            DagilimTablosu("Konumlar", "Konum", r.Konumlar)
        };
        if (r.UzunBekleyenler.Count > 0)
            tablolar.Add(new BelgeTablosu
            {
                Ad = "Uzun Süredir Bekleyenler",
                Sutunlar = [new("Kayıt No", Oran: 1.3), new("Eşya Adı", Oran: 2.2), new("Bulunduğu Yer", Oran: 1.4),
                    new("Bulunma Tarihi", SutunTuru.Tarih, 1.4), new("Bekleme (gün)", SutunTuru.Sayi)],
                Satirlar = r.UzunBekleyenler.Select(e => new object?[] { e.KayitNo, e.Ad, e.Konum, e.BulunmaTarihi, e.BeklemeGunu }).ToList()
            });
        return tablolar;
    }

    /// <summary>Rapor dışa aktarıldığında işlem geçmişine yazar.</summary>
    public void RaporKaydiEkle(string aciklama) => _islemler.Kaydet(IslemTuru.RaporOlusturuldu, aciklama);

    private static BelgeTablosu DagilimTablosu(string ad, string sutun, List<Dagilim> dagilim)
    {
        double toplam = Math.Max(1, dagilim.Sum(d => d.Adet));
        return new BelgeTablosu
        {
            Ad = ad,
            Sutunlar = [new(sutun, Oran: 2.5), new("Adet", SutunTuru.Sayi), new("Oran", SutunTuru.Yuzde)],
            Satirlar = dagilim.Select(d => new object?[] { d.Ad, d.Adet, d.Adet / toplam }).ToList()
        };
    }

    private static BelgeTablosu EsyaBilgileri(KayipEsya e) => BelgeTablosu.Bilgiler("Eşya Bilgileri",
        ("Kayıt numarası", e.KayitNo),
        ("Eşya adı", e.Ad),
        ("Türü", e.TurAdi),
        ("Kategori", e.Kategori),
        ("Marka / model", $"{e.Marka} {e.Model}".Trim()),
        ("Renk", e.Renk),
        ("Seri numarası", e.SeriNo),
        ("Bulunduğu tarih", e.BulunmaTarihi.ToString("dd.MM.yyyy HH:mm")),
        ("Bulunduğu yer", e.Konum),
        ("Fiziksel durumu", e.FizikselDurum),
        ("Ayırt edici özellikler", e.AyirtEdiciOzellikler),
        ("Açıklama", e.Aciklama));

    private Belge BelgeOlustur(string baslik, string belgeNo, string dosyaAdi, List<BelgeTablosu> tablolar,
        string? solImza = null, string? sagImza = null, string dipNot = "", DateTime? tarih = null)
    {
        KurumAyarlari kurum = _tanimlar.AyarlariGetir();
        return new Belge
        {
            KurumAdi = kurum.KurumAdi,
            KurumBilgisi = string.Join("  •  ", new[] { kurum.Adres, kurum.Telefon }.Where(s => !string.IsNullOrWhiteSpace(s))),
            Logo = kurum.Logo,
            Baslik = baslik,
            BelgeNo = belgeNo,
            Tarih = tarih ?? DateTime.Now,
            Tablolar = tablolar,
            SolImza = solImza,
            SagImza = sagImza,
            DipNot = dipNot,
            DosyaAdi = dosyaAdi
        };
    }
}
