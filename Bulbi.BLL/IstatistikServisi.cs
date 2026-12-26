using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>Bir istatistik kartı: şu anki değer ve 7 gün öncesine göre fark.</summary>
public record KartDegeri(int Deger, int HaftalikFark);

/// <summary>Raporlar sayfasının tepesindeki genel sayılar.</summary>
public record PanoOzeti(
    KartDegeri Toplam, KartDegeri Bekleyen, KartDegeri TeslimEdilen, KartDegeri Degerli,
    int BasariYuzdesi, double? OrtalamaTeslimGunu, DepoDoluluk Depo);

/// <summary>Grafikteki bir nokta: o gün (hafta, ay) kaç eşya bulundu, kaçı teslim edildi.</summary>
public record HareketNoktasi(string Etiket, int Bulunan, int TeslimEdilen);

/// <summary>Dağılım satırı (örnek: Telefon, 6 adet).</summary>
public record Dagilim(string Ad, int Adet);

/// <summary>Seçilen tarih aralığının raporu.</summary>
public record DonemRaporu(
    DateTime Baslangic, DateTime Bitis,
    int Bulunan, int TeslimEdilen, int Bekleyen, int Degerli, int Standart,
    int BasariYuzdesi, double? OrtalamaTeslimGunu, DepoDoluluk Depo,
    List<HareketNoktasi> Hareketler, List<Dagilim> Kategoriler, List<Dagilim> Konumlar,
    List<KayipEsya> UzunBekleyenler);

/// <summary>
/// Bütün sayıları gerçek kayıtlardan hesaplar. Hiçbir sayı elle yazılmamıştır;
/// yeni eşya eklenince sonuçlar da değişir.
/// </summary>
public class IstatistikServisi
{
    private readonly IEsyaDeposu _esyaDeposu;
    private readonly DepoServisi _depoServisi;
    private readonly IAyarDeposu _ayarDeposu;

    public IstatistikServisi(IEsyaDeposu esyaDeposu, DepoServisi depoServisi, IAyarDeposu ayarDeposu)
    {
        _esyaDeposu = esyaDeposu;
        _depoServisi = depoServisi;
        _ayarDeposu = ayarDeposu;
    }

    public PanoOzeti OzetGetir()
    {
        List<KayipEsya> hepsi = _esyaDeposu.TumunuGetir();
        DateTime simdi = DateTime.Now, gecenHafta = simdi.AddDays(-7);

        // Aynı sayımı iki farklı an için yapıp farkını alıyoruz: şimdi ve 7 gün önce.
        KartDegeri Kart(Func<DateTime, int> say) => new(say(simdi), say(simdi) - say(gecenHafta));

        return new PanoOzeti(
            Toplam: Kart(an => hepsi.Count(e => e.BulunmaTarihi <= an)),
            Bekleyen: Kart(an => hepsi.Count(e => e.BulunmaTarihi <= an && !(e.TeslimTarihi <= an))),
            TeslimEdilen: Kart(an => hepsi.Count(e => e.TeslimTarihi <= an)),
            Degerli: Kart(an => hepsi.Count(e => e is DegerliEsya && e.BulunmaTarihi <= an)),
            BasariYuzdesi: BasariYuzdesi(hepsi),
            OrtalamaTeslimGunu: OrtalamaTeslimGunu(hepsi),
            Depo: _depoServisi.DolulukGetir());
    }

    /// <summary>Son "gunSayisi" günün günlük hareketleri (bugün dahil).</summary>
    public List<HareketNoktasi> GunlukHareketler(int gunSayisi) =>
        Hareketler(DateTime.Today.AddDays(1 - gunSayisi), DateTime.Today, gunlukZorla: true);

    public List<Dagilim> KategoriDagilimi() => Grupla(_esyaDeposu.TumunuGetir(), e => e.Kategori);

    /// <summary>En az "gun" gündür teslim edilmemiş eşyalar, en eskisi başta.</summary>
    public List<KayipEsya> UzunBekleyenler(int gun) =>
        _esyaDeposu.TumunuGetir()
            .Where(e => e.Durum == EsyaDurumu.Bulundu && e.BeklemeGunu >= gun)
            .OrderBy(e => e.BulunmaTarihi)
            .ToList();

    /// <summary>İki tarih arasının (iki gün de dahil) ayrıntılı raporunu hazırlar.</summary>
    public DonemRaporu RaporGetir(DateTime baslangic, DateTime bitis)
    {
        if (bitis.Date < baslangic.Date)
            throw new IsKuraliHatasi("Bitiş tarihi, başlangıç tarihinden önce olamaz.");

        List<KayipEsya> hepsi = _esyaDeposu.TumunuGetir();
        List<KayipEsya> bulunan = hepsi.Where(e => Arasinda(e.BulunmaTarihi, baslangic, bitis)).ToList();
        List<KayipEsya> teslim = hepsi.Where(e => e.TeslimTarihi is { } t && Arasinda(t, baslangic, bitis)).ToList();

        return new DonemRaporu(
            baslangic.Date, bitis.Date,
            Bulunan: bulunan.Count,
            TeslimEdilen: teslim.Count,
            Bekleyen: bulunan.Count(e => e.Durum == EsyaDurumu.Bulundu),
            Degerli: bulunan.Count(e => e is DegerliEsya),
            Standart: bulunan.Count(e => e is StandartEsya),
            BasariYuzdesi: BasariYuzdesi(bulunan),
            OrtalamaTeslimGunu: OrtalamaTeslimGunu(teslim),
            Depo: _depoServisi.DolulukGetir(),
            Hareketler: Hareketler(baslangic.Date, bitis.Date, gunlukZorla: false),
            Kategoriler: Grupla(bulunan, e => e.Kategori),
            Konumlar: Grupla(bulunan, e => e.Konum),
            UzunBekleyenler: UzunBekleyenler(_ayarDeposu.Getir().IkinciUyariGun));
    }

    // ------------------------------------------------------------------
    //  YARDIMCI HESAPLAR
    // ------------------------------------------------------------------

    /// <summary>Bulunan eşyaların yüzde kaçı sahibine ulaştı?</summary>
    private static int BasariYuzdesi(List<KayipEsya> esyalar) =>
        esyalar.Count == 0 ? 0 : (int)Math.Round(100.0 * esyalar.Count(e => e.Durum == EsyaDurumu.TeslimEdildi) / esyalar.Count);

    /// <summary>Teslim edilenler ortalama kaç günde teslim edildi? Hiç teslim yoksa null.</summary>
    private static double? OrtalamaTeslimGunu(List<KayipEsya> esyalar)
    {
        List<double> gunler = esyalar.Where(e => e.TeslimTarihi != null)
            .Select(e => (e.TeslimTarihi!.Value - e.BulunmaTarihi).TotalDays).ToList();
        return gunler.Count == 0 ? null : gunler.Average();
    }

    /// <summary>GroupBy: aynı kategorideki eşyaları bir araya toplar, sonra her grubu sayarız.</summary>
    private static List<Dagilim> Grupla(List<KayipEsya> esyalar, Func<KayipEsya, string> ozellik) =>
        esyalar.GroupBy(e => string.IsNullOrWhiteSpace(ozellik(e)) ? "Belirtilmemiş" : ozellik(e))
            .Select(g => new Dagilim(g.Key, g.Count()))
            .OrderByDescending(d => d.Adet).ThenBy(d => d.Ad, StringComparer.Create(MetinYardimcisi.Turkce, true))
            .ToList();

    /// <summary>
    /// Tarih aralığını parçalara böler: kısa aralık günlük, orta aralık haftalık, uzun aralık aylık.
    /// Yoksa bir yıllık grafikte 365 sütun olurdu ve okunmazdı.
    /// </summary>
    private List<HareketNoktasi> Hareketler(DateTime baslangic, DateTime bitis, bool gunlukZorla)
    {
        List<KayipEsya> hepsi = _esyaDeposu.TumunuGetir();
        int gun = (bitis - baslangic).Days + 1;
        var noktalar = new List<HareketNoktasi>();

        DateTime parcaBasi = baslangic;
        while (parcaBasi <= bitis)
        {
            DateTime sonraki;
            string etiket;
            if (gunlukZorla || gun <= 31)
            {
                sonraki = parcaBasi.AddDays(1);
                etiket = parcaBasi.ToString("d MMM", MetinYardimcisi.Turkce);
            }
            else if (gun <= 120)
            {
                sonraki = parcaBasi.AddDays(7);
                etiket = parcaBasi.ToString("d MMM", MetinYardimcisi.Turkce);
            }
            else
            {
                sonraki = new DateTime(parcaBasi.Year, parcaBasi.Month, 1).AddMonths(1);
                etiket = parcaBasi.ToString("MMM yy", MetinYardimcisi.Turkce);
            }

            DateTime parcaSonu = sonraki.AddDays(-1) < bitis ? sonraki.AddDays(-1) : bitis;
            noktalar.Add(new HareketNoktasi(etiket,
                hepsi.Count(e => Arasinda(e.BulunmaTarihi, parcaBasi, parcaSonu)),
                hepsi.Count(e => e.TeslimTarihi is { } t && Arasinda(t, parcaBasi, parcaSonu))));
            parcaBasi = sonraki;
        }
        return noktalar;
    }

    private static bool Arasinda(DateTime tarih, DateTime baslangic, DateTime bitis) =>
        tarih.Date >= baslangic.Date && tarih.Date <= bitis.Date;
}
