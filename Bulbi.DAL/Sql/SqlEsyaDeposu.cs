using Bulbi.Entities;
using Microsoft.Data.SqlClient;
using static Bulbi.DAL.SqlVeritabani;

namespace Bulbi.DAL;

/// <summary>
/// Eşyaları SQL Server'daki Esyalar tablosunda saklar.
///
/// SahteEsyaDeposu ile AYNI sözleşmeyi (IEsyaDeposu) uygular. Bu yüzden EsyaServisi ve formlar,
/// hangisinin çalıştığını bilmeden ikisiyle de aynı şekilde konuşur. Seçimi Program.cs yapar.
/// </summary>
public class SqlEsyaDeposu : IEsyaDeposu
{
    private readonly SqlVeritabani _veritabani;

    public SqlEsyaDeposu(SqlVeritabani veritabani) => _veritabani = veritabani;

    // JOIN: Esyalar tablosunda kategori ve konumun yalnızca numarası (KategoriId, KonumId) durur.
    // Adlarını öğrenmek için ilgili tabloyla birleştiririz. Her eşyanın bölmesi olmayabilir;
    // LEFT JOIN, bölmesi olmayan eşyanın da listede kalmasını sağlar.
    internal const string SecSql = """
        SELECT e.*, k.Ad AS Kategori, y.Ad AS Konum, b.Dolap, b.No AS BolmeNo
        FROM dbo.Esyalar e
        JOIN dbo.Kategoriler k ON k.Id = e.KategoriId
        JOIN dbo.Konumlar y ON y.Id = e.KonumId
        LEFT JOIN dbo.DepoBolmeleri b ON b.Id = e.BolmeId
        WHERE e.Silindi = @Silindi
        """;

    internal const string EkleSql = """
        INSERT INTO dbo.Esyalar
            (KayitNo, KayitTarihi, Degerli, Ad, BulunmaTarihi, KategoriId, Marka, Model, Renk, SeriNo, KonumId,
             BulanKisi, BulanTelefon, FizikselDurum, AyirtEdiciOzellikler, Aciklama, Fotograf, BolmeId, DepoGirisTarihi,
             Durum, TeslimAlanAdSoyad, TeslimAlanKimlikNo, TeslimAlanTelefon, TeslimAciklamasi, TeslimEdenGorevli, TeslimTarihi)
        OUTPUT INSERTED.Id
        VALUES
            (@KayitNo, @KayitTarihi, @Degerli, @Ad, @BulunmaTarihi, @KategoriId, @Marka, @Model, @Renk, @SeriNo, @KonumId,
             @BulanKisi, @BulanTelefon, @FizikselDurum, @AyirtEdiciOzellikler, @Aciklama, @Fotograf, @BolmeId, @DepoGirisTarihi,
             @Durum, @TeslimAlanAdSoyad, @TeslimAlanKimlikNo, @TeslimAlanTelefon, @TeslimAciklamasi, @TeslimEdenGorevli, @TeslimTarihi)
        """;

    // WHERE'deki son satır çok önemli: kayıt veritabanında zaten teslim edilmişse, başka bir bilgisayarda
    // açık kalmış eski bir ekran onun üstüne yazamaz. Yalnızca AYNI teslimi taşıyan nesne güncelleyebilir.
    internal const string GuncelleSql = """
        UPDATE dbo.Esyalar SET
            Ad = @Ad, BulunmaTarihi = @BulunmaTarihi, KategoriId = @KategoriId, Marka = @Marka, Model = @Model, Renk = @Renk,
            SeriNo = @SeriNo, KonumId = @KonumId, BulanKisi = @BulanKisi, BulanTelefon = @BulanTelefon,
            FizikselDurum = @FizikselDurum, AyirtEdiciOzellikler = @AyirtEdiciOzellikler, Aciklama = @Aciklama,
            Fotograf = @Fotograf, BolmeId = @BolmeId, DepoGirisTarihi = @DepoGirisTarihi,
            Durum = @Durum, TeslimAlanAdSoyad = @TeslimAlanAdSoyad, TeslimAlanKimlikNo = @TeslimAlanKimlikNo,
            TeslimAlanTelefon = @TeslimAlanTelefon, TeslimAciklamasi = @TeslimAciklamasi,
            TeslimEdenGorevli = @TeslimEdenGorevli, TeslimTarihi = @TeslimTarihi
        WHERE Id = @Id AND Silindi = 0
          AND (Durum = 0 OR TeslimTarihi = @TeslimTarihi)
        """;

    // Satır gerçekten silinmez, "Silindi" işareti konur (pasife alma). Böylece geri yüklenebilir.
    internal const string SilSql = """
        UPDATE dbo.Esyalar SET Silindi = 1, BolmeId = NULL, DepoGirisTarihi = NULL
        WHERE Id = @Id AND Silindi = 0 AND Durum = 0
        """;

    internal const string GeriYukleSql = "UPDATE dbo.Esyalar SET Silindi = 0 WHERE Id = @Id AND Silindi = 1";

    public void Ekle(KayipEsya esya)
    {
        ArgumentNullException.ThrowIfNull(esya);

        // Numarası olan eşya geri dönüşüm kutusundan dönüyordur; yeni satır açmak yerine işaretini kaldırırız.
        if (esya.Id != 0)
        {
            if (_veritabani.Uygula(GeriYukleSql, Parametre("Id", esya.Id)) == 0)
                throw new IsKuraliHatasi($"{esya.KayitNo} numaralı kayıt zaten var.");
            return;
        }

        esya.IdAta(_veritabani.EkleVeIdAl(EkleSql, Parametreler(esya)));
    }

    public void Guncelle(KayipEsya esya)
    {
        ArgumentNullException.ThrowIfNull(esya);
        if (_veritabani.Uygula(GuncelleSql, Parametreler(esya)) > 0) return;

        // Hiç satır değişmediyse nedeni bulup açıkça söyleyelim.
        throw IdIleGetir(esya.Id)?.Durum == EsyaDurumu.TeslimEdildi
            ? new IsKuraliHatasi("Bu eşya daha önce teslim edilmiştir. İşlem başka bir bilgisayarda yapılmış olabilir.")
            : KayitYok(esya.Id);
    }

    public void Sil(int id)
    {
        if (_veritabani.Uygula(SilSql, Parametre("Id", id)) == 0) throw KayitYok(id);
    }

    public KayipEsya? IdIleGetir(int id) =>
        _veritabani.Oku(SecSql + " AND e.Id = @Id", Cevir, Parametre("Silindi", false), Parametre("Id", id)).FirstOrDefault();

    public List<KayipEsya> TumunuGetir() => _veritabani.Oku(SecSql, Cevir, Parametre("Silindi", false));

    /// <summary>Geri dönüşüm kutusundaki eşyalar. Yalnızca SqlSilinenEsyaDeposu kullanır.</summary>
    internal List<KayipEsya> SilinmisleriGetir() => _veritabani.Oku(SecSql, Cevir, Parametre("Silindi", true));

    /// <summary>
    /// Veritabanı satırını nesneye çevirir. "Degerli" sütunu hangi alt sınıfın oluşturulacağını söyler.
    /// Dikkat: burada bile Durum elle değiştirilemez; teslim bilgisi yine TeslimEt() ile yüklenir.
    /// </summary>
    private static KayipEsya Cevir(SqlDataReader o)
    {
        string ad = o.Yazi("Ad");
        KayipEsya esya = o.Mantiksal("Degerli") ? new DegerliEsya(ad) : new StandartEsya(ad);

        esya.IdAta(o.Sayi("Id"));
        esya.KayitNoAta(o.Yazi("KayitNo"), o.Tarih("KayitTarihi"));
        esya.BulunmaTarihi = EnGecSimdi(o.Tarih("BulunmaTarihi"));
        esya.Kategori = o.Yazi("Kategori");
        esya.Marka = o.Yazi("Marka");
        esya.Model = o.Yazi("Model");
        esya.Renk = o.Yazi("Renk");
        esya.SeriNo = o.Yazi("SeriNo");
        esya.Konum = o.Yazi("Konum");
        esya.BulanKisi = o.Yazi("BulanKisi");
        esya.BulanTelefon = o.Yazi("BulanTelefon");
        esya.FizikselDurum = o.Yazi("FizikselDurum");
        esya.AyirtEdiciOzellikler = o.Yazi("AyirtEdiciOzellikler");
        esya.Aciklama = o.Yazi("Aciklama");
        esya.Fotograf = o.Resim("Fotograf");

        if (o.SayiVeyaNull("BolmeNo") is { } no)
            esya.BolmeyeYerlestir(new DepoBolmesi { Dolap = o.Yazi("Dolap"), No = no }.Kod, o.TarihVeyaNull("DepoGirisTarihi"));

        if ((EsyaDurumu)o.Sayi("Durum") == EsyaDurumu.TeslimEdildi)
            esya.TeslimEt(o.Yazi("TeslimAlanAdSoyad"), o.YaziVeyaNull("TeslimAlanKimlikNo"), o.YaziVeyaNull("TeslimAlanTelefon"),
                o.YaziVeyaNull("TeslimAciklamasi"), o.YaziVeyaNull("TeslimEdenGorevli"), EnGecSimdi(o.Tarih("TeslimTarihi")));
        return esya;
    }

    /// <summary>Kaydı giren bilgisayarın saati biraz ileriyse tarih "gelecekte" görünür; o zaman şu an kullanılır.</summary>
    private static DateTime EnGecSimdi(DateTime tarih) => tarih > DateTime.Now ? DateTime.Now : tarih;

    private SqlParameter[] Parametreler(KayipEsya e) =>
    [
        Parametre("Id", e.Id),
        Parametre("KayitNo", e.KayitNo),
        Parametre("KayitTarihi", e.KayitTarihi),
        Parametre("Degerli", e is DegerliEsya),
        Parametre("Ad", e.Ad),
        Parametre("BulunmaTarihi", e.BulunmaTarihi),
        Parametre("KategoriId", TanimIdBul("Kategoriler", e.Kategori, nameof(e.Kategori))),
        Parametre("Marka", e.Marka),
        Parametre("Model", e.Model),
        Parametre("Renk", e.Renk),
        Parametre("SeriNo", e.SeriNo),
        Parametre("KonumId", TanimIdBul("Konumlar", e.Konum, nameof(e.Konum))),
        Parametre("BulanKisi", e.BulanKisi),
        Parametre("BulanTelefon", e.BulanTelefon),
        Parametre("FizikselDurum", e.FizikselDurum),
        Parametre("AyirtEdiciOzellikler", e.AyirtEdiciOzellikler),
        Parametre("Aciklama", e.Aciklama),
        ResimParametresi("Fotograf", e.Fotograf),
        Parametre("BolmeId", BolmeIdBul(e.BolmeKodu)),
        Parametre("DepoGirisTarihi", e.DepoGirisTarihi),
        Parametre("Durum", (int)e.Durum),
        Parametre("TeslimAlanAdSoyad", e.TeslimAlanAdSoyad),
        Parametre("TeslimAlanKimlikNo", e.TeslimAlanKimlikNo),
        Parametre("TeslimAlanTelefon", e.TeslimAlanTelefon),
        Parametre("TeslimAciklamasi", e.TeslimAciklamasi),
        Parametre("TeslimEdenGorevli", e.TeslimEdenGorevli),
        Parametre("TeslimTarihi", e.TeslimTarihi)
    ];

    /// <summary>
    /// Kategori ya da konum adının Id'sini bulur. Tablo adı kullanıcıdan gelmez, yukarıda
    /// kodun içinde sabit yazılıdır; bu yüzden cümleye eklenmesi güvenlidir. Ad ise parametredir.
    /// </summary>
    private int TanimIdBul(string tablo, string ad, string alan) =>
        _veritabani.Oku($"SELECT Id FROM dbo.{tablo} WHERE Ad = @Ad", o => o.GetInt32(0), Parametre("Ad", ad))
            .Select(id => (int?)id).FirstOrDefault()
        ?? throw new IsKuraliHatasi($"\"{ad}\" tanımlı değil. Önce Ayarlar bölümünden ekleyin.", alan);

    private int? BolmeIdBul(string? kod)
    {
        if (kod == null) return null;
        // "A03" → dolap "A", bölme 3. Son iki hane bölme numarasıdır.
        return _veritabani.Oku("SELECT Id FROM dbo.DepoBolmeleri WHERE Dolap = @Dolap AND No = @No", o => o.GetInt32(0),
                Parametre("Dolap", kod[..^2]), Parametre("No", int.Parse(kod[^2..])))
            .Select(id => (int?)id).FirstOrDefault()
            ?? throw new IsKuraliHatasi($"{kod} kodlu bölme bulunamadı.", nameof(KayipEsya.BolmeKodu));
    }

    private static IsKuraliHatasi KayitYok(int id) => new($"{id} numaralı eşya kaydı bulunamadı.");
}
