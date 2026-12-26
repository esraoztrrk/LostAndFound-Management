using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>Bir bölme ve içindeki eşya. Esya null ise bölme boştur.</summary>
public record BolmeDurumu(DepoBolmesi Bolme, KayipEsya? Esya)
{
    public bool Dolu => Esya != null;
}

/// <summary>Kaç bölmenin kaçı dolu?</summary>
public record DepoDoluluk(int Toplam, int Dolu)
{
    public int Bos => Toplam - Dolu;

    // Toplam 0 iken bölme yapılırsa program hata verir, bu yüzden önce kontrol ediyoruz.
    public int Yuzde => Toplam == 0 ? 0 : (int)Math.Round(100.0 * Dolu / Toplam);
}

/// <summary>
/// Dolap ve bölmeleri yönetir. Bir bölmede aynı anda tek eşya olması kuralı buradadır.
/// Eşya yerleştirmeyi herkes yapar; dolap ve bölme eklemek ya da silmek Yönetici işidir.
/// </summary>
public class DepoServisi
{
    private readonly IEsyaDeposu _esyaDeposu;
    private readonly IKayitDeposu<DepoBolmesi> _bolmeDeposu;
    private readonly IslemServisi _islemler;
    private readonly OturumServisi _oturum;

    public DepoServisi(IEsyaDeposu esyaDeposu, IKayitDeposu<DepoBolmesi> bolmeDeposu, IslemServisi islemler, OturumServisi oturum)
    {
        _esyaDeposu = esyaDeposu;
        _bolmeDeposu = bolmeDeposu;
        _islemler = islemler;
        _oturum = oturum;
    }

    /// <summary>Bütün bölmeleri, içlerindeki eşyalarla birlikte verir.</summary>
    public List<BolmeDurumu> BolmeleriGetir()
    {
        // Dictionary: "A03" kodunu verince o bölmedeki eşyayı hemen bulan sözlük.
        Dictionary<string, KayipEsya> yerlesim = _esyaDeposu.TumunuGetir()
            .Where(e => e.BolmeKodu != null)
            .ToDictionary(e => e.BolmeKodu!);

        return _bolmeDeposu.TumunuGetir()
            .OrderBy(b => b.Dolap, StringComparer.Ordinal).ThenBy(b => b.No)
            .Select(b => new BolmeDurumu(b, yerlesim.GetValueOrDefault(b.Kod)))
            .ToList();
    }

    public List<string> DolaplariGetir() =>
        _bolmeDeposu.TumunuGetir().Select(b => b.Dolap).Distinct().OrderBy(d => d, StringComparer.Ordinal).ToList();

    public DepoDoluluk DolulukGetir()
    {
        List<BolmeDurumu> bolmeler = BolmeleriGetir();
        return new DepoDoluluk(bolmeler.Count, bolmeler.Count(b => b.Dolu));
    }

    /// <summary>Boş bölme önerir: en çok boş yeri olan dolabın ilk boş bölmesi. Yer yoksa null.</summary>
    public string? BosBolmeOner() =>
        BolmeleriGetir()
            .Where(b => !b.Dolu)
            .GroupBy(b => b.Bolme.Dolap)
            .OrderByDescending(dolap => dolap.Count())
            .FirstOrDefault()?.First().Bolme.Kod;

    /// <summary>
    /// Bölme bu eşya için uygun mu? Bölme yoksa ya da başka eşya varsa hata verir.
    /// Kayıttan ÖNCE çağrılır, böylece yarım kalmış kayıt oluşmaz.
    /// </summary>
    public void BolmeUygunMu(string bolmeKodu, int esyaId)
    {
        BolmeDurumu durum = BolmeleriGetir().FirstOrDefault(b => b.Bolme.Kod == bolmeKodu)
            ?? throw new IsKuraliHatasi($"{bolmeKodu} kodlu bölme bulunamadı.", nameof(KayipEsya.BolmeKodu));

        if (durum.Esya != null && durum.Esya.Id != esyaId)
            throw new IsKuraliHatasi(
                $"{bolmeKodu} bölmesi dolu ({durum.Esya.KayitNo}). Lütfen boş bir bölme seçin.",
                nameof(KayipEsya.BolmeKodu));
    }

    /// <summary>
    /// Eşyayı bölmeye koyar veya başka bölmeye taşır.
    /// bolmeKodu null verilirse eşya bölmesinden çıkarılır.
    /// </summary>
    public void Yerlestir(int esyaId, string? bolmeKodu)
    {
        KayipEsya esya = _esyaDeposu.IdIleGetir(esyaId)
            ?? throw new IsKuraliHatasi($"{esyaId} numaralı eşya kaydı bulunamadı.");

        string? eskiKod = esya.BolmeKodu;
        if (eskiKod == bolmeKodu) return; // zaten orada, yapacak iş yok

        if (bolmeKodu == null)
        {
            esya.BolmedenCikar();
        }
        else
        {
            BolmeUygunMu(bolmeKodu, esyaId);
            esya.BolmeyeYerlestir(bolmeKodu);
        }
        _esyaDeposu.Guncelle(esya);

        string aciklama = (eskiKod, bolmeKodu) switch
        {
            (null, _) => $"{esya.KayitNo} {bolmeKodu} bölmesine yerleştirildi.",
            (_, null) => $"{esya.KayitNo} {eskiKod} bölmesinden çıkarıldı.",
            _ => $"{esya.KayitNo} {eskiKod} bölmesinden {bolmeKodu} bölmesine taşındı."
        };
        _islemler.Kaydet(IslemTuru.DepoDegisti, aciklama, esyaId);
    }

    /// <summary>Sıradaki harfle yeni dolap ekler ve adını döndürür (A, B, C, D varsa E).</summary>
    public string DolapEkle(int bolmeSayisi = 12)
    {
        _oturum.YoneticiOlmali("Dolap eklemek");
        if (bolmeSayisi is < 1 or > 60)
            throw new IsKuraliHatasi("Bölme sayısı 1 ile 60 arasında olmalıdır.");

        List<string> dolaplar = DolaplariGetir();
        string? yeniAd = Enumerable.Range('A', 26).Select(h => ((char)h).ToString()).FirstOrDefault(h => !dolaplar.Contains(h));
        if (yeniAd == null) throw new IsKuraliHatasi("En fazla 26 dolap eklenebilir.");

        for (int no = 1; no <= bolmeSayisi; no++)
            _bolmeDeposu.Ekle(new DepoBolmesi { Dolap = yeniAd, No = no });

        _islemler.Kaydet(IslemTuru.DepoDegisti, $"{yeniAd} dolabı {bolmeSayisi} bölmeyle eklendi.");
        return yeniAd;
    }

    /// <summary>Var olan dolabın sonuna bir bölme ekler ve kodunu döndürür.</summary>
    public string BolmeEkle(string dolap)
    {
        _oturum.YoneticiOlmali("Bölme eklemek");
        List<DepoBolmesi> bolmeler = _bolmeDeposu.TumunuGetir().Where(b => b.Dolap == dolap).ToList();
        if (bolmeler.Count == 0) throw new IsKuraliHatasi($"{dolap} dolabı bulunamadı.");
        if (bolmeler.Count >= 60) throw new IsKuraliHatasi("Bir dolapta en fazla 60 bölme olabilir.");

        var yeni = new DepoBolmesi { Dolap = dolap, No = bolmeler.Max(b => b.No) + 1 };
        _bolmeDeposu.Ekle(yeni);
        _islemler.Kaydet(IslemTuru.DepoDegisti, $"{yeni.Kod} bölmesi eklendi.");
        return yeni.Kod;
    }

    /// <summary>Dolabı siler. İçinde eşya varsa silinmesine izin vermez.</summary>
    public void DolapSil(string dolap)
    {
        _oturum.YoneticiOlmali("Dolap silmek");
        List<BolmeDurumu> bolmeler = BolmeleriGetir().Where(b => b.Bolme.Dolap == dolap).ToList();
        if (bolmeler.Count == 0) throw new IsKuraliHatasi($"{dolap} dolabı bulunamadı.");
        if (bolmeler.Any(b => b.Dolu))
            throw new IsKuraliHatasi($"{dolap} dolabında eşya var. Önce eşyaları başka bölmelere taşıyın.");

        foreach (BolmeDurumu bolme in bolmeler) _bolmeDeposu.Sil(bolme.Bolme.Id);
        _islemler.Kaydet(IslemTuru.DepoDegisti, $"{dolap} dolabı silindi.");
    }
}
