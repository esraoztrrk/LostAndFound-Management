using System.Text.RegularExpressions;
using System.Transactions;
using Bulbi.BLL;
using Bulbi.DAL;
using Bulbi.Entities;
using MySqlConnector;

namespace Bulbi.Tests;

/// <summary>
/// Sunucu olmadan yapılabilen SQL denetimleri: programdaki sütunlar betikteki tablolarla aynı mı, başka bir
/// veritabanına ait yazım kalmış mı, ayar dosyası doğru okunuyor mu? SQL yazımını asıl denetleyen,
/// aşağıdaki SqlSunucuTestleri'dir; cümleleri gerçek MySQL'de çalıştırır.
/// </summary>
public class SqlYazimTestleri
{
    private const string OrnekBaglanti = "Server=ornek;Database=ornek";

    /// <summary>Programda sabit olarak yazılı SQL cümleleri.</summary>
    internal static readonly string[] SabitCumleler =
    [
        SqlEsyaDeposu.SecSql, SqlEsyaDeposu.EkleSql, SqlEsyaDeposu.GuncelleSql, SqlEsyaDeposu.SilSql, SqlEsyaDeposu.GeriYukleSql,
        SqlAyarDeposu.SecSql, SqlAyarDeposu.KaydetSql, SqlKullaniciDeposu.SecSql, SqlKullaniciDeposu.GuncelleSql, SqlVeritabani.HesapSaySql
    ];

    /// <summary>Test klasöründen yukarı çıkarak projenin ana klasörünü (Bulbi.sln'in olduğu yer) bulur.</summary>
    internal static string ProjeKlasoru()
    {
        DirectoryInfo? klasor = new(AppContext.BaseDirectory);
        while (klasor != null && !File.Exists(Path.Combine(klasor.FullName, "Bulbi.sln"))) klasor = klasor.Parent;
        return klasor?.FullName ?? throw new DirectoryNotFoundException("Bulbi.sln bulunamadı.");
    }

    /// <summary>MySQL'in tanımadığı, yalnızca SQL Server'da geçerli olan yazımlar cümlede bulunmamalı.</summary>
    private static void MySqlYazimiOlmali(string sql)
    {
        foreach (string yabanci in new[] { "dbo.", "OUTPUT INSERTED", "NVARCHAR", "IDENTITY(", "DATETIME2", "GETDATE", "[", " N'" })
            Assert.DoesNotContain(yabanci, sql, StringComparison.OrdinalIgnoreCase);
    }

    [Theory]
    [InlineData("00_veritabani.sql")]
    [InlineData("01_tablolar.sql")]
    [InlineData("02_ornek_veri.sql")]
    public void Betikler_BaskaVeritabaniYazimiIcermez(string dosya) =>
        MySqlYazimiOlmali(File.ReadAllText(Path.Combine(ProjeKlasoru(), "database", dosya)));

    [Fact]
    public void ProgramdakiSqlCumleleri_BetiktekiSutunlariKullanir()
    {
        foreach (string sql in SabitCumleler) MySqlYazimiOlmali(sql);

        var db = new SqlVeritabani(OrnekBaglanti); // bu testte hiç bağlantı açılmaz
        TabloDenetle(new SqlKategoriDeposu(db), new Kategori());
        TabloDenetle(new SqlKonumDeposu(db), new Konum());
        TabloDenetle(new SqlBolmeDeposu(db), new DepoBolmesi());
        TabloDenetle(new SqlIslemDeposu(db), new IslemKaydi());
        TabloDenetle(new SqlBildirimDeposu(db), new Bildirim());
        TabloDenetle(new SqlRedDeposu(db), new ReddedilenEslesme());
        TabloDenetle(new SqlKayipBildirimiDeposu(db), new KayipBildirimi());
        TabloDenetle(new SqlSilinenEsyaDeposu(db, new SqlEsyaDeposu(db)), new SilinenEsya { Esya = new StandartEsya("x") });
    }

    /// <summary>Cümlelerde yabancı yazım var mı ve kullanılan her sütun, betikteki tabloda gerçekten var mı?</summary>
    private static void TabloDenetle<T>(SqlKayitDeposu<T> depo, T kayit) where T : class, IKayit
    {
        MySqlParameter[] sutunlar = depo.Sutunlar(kayit);
        MySqlYazimiOlmali(depo.SecSql);
        MySqlYazimiOlmali(depo.EkleSql(sutunlar));
        MySqlYazimiOlmali(depo.GuncelleSql(sutunlar));

        HashSet<string> tablo = BetiktekiSutunlar(depo.Tablo);
        foreach (MySqlParameter s in sutunlar) Assert.Contains(s.ParameterName[1..], tablo);
    }

    [Fact]
    public void EsyaCumleleri_BetiktekiSutunlarlaAyni()
    {
        HashSet<string> tablo = BetiktekiSutunlar("Esyalar");
        // Ekleme cümlesindeki parantez içi sütun listesi.
        string liste = SqlEsyaDeposu.EkleSql[(SqlEsyaDeposu.EkleSql.IndexOf('(') + 1)..SqlEsyaDeposu.EkleSql.IndexOf(')')];
        string[] sutunlar = liste.Split(',', StringSplitOptions.TrimEntries);

        Assert.All(sutunlar, s => Assert.Contains(s, tablo));
        // Id'yi MySQL verir, Silindi varsayılan 0'dır; geri kalan her sütun yazılmalıdır.
        Assert.Equal(tablo.Count - 2, sutunlar.Length);
    }

    /// <summary>Betikteki CREATE TABLE bölümünden sütun adlarını okur. CONSTRAINT ile başlayan satırlar sütun değil, kuraldır.</summary>
    private static HashSet<string> BetiktekiSutunlar(string tabloAdi)
    {
        string betik = File.ReadAllText(Path.Combine(ProjeKlasoru(), "database", "01_tablolar.sql"));
        Match tablo = Regex.Match(betik, $@"CREATE TABLE {tabloAdi}\s*\((.*?)\n\);", RegexOptions.Singleline);
        Assert.True(tablo.Success, tabloAdi + " tablosu betikte bulunamadı");
        return Regex.Matches(tablo.Groups[1].Value, @"^    ([A-Za-z]+) +(?:INT|VARCHAR|DATETIME|BOOLEAN|TINYINT|LONGBLOB|VARBINARY)\b", RegexOptions.Multiline)
            .Select(m => m.Groups[1].Value).ToHashSet();
    }

    [Fact]
    public void AyarDosyasi_OrnektekiDegerlerBos_DemoModundaCalisir()
    {
        BaglantiAyarlari ayar = BaglantiAyarlari.Oku(Path.Combine(ProjeKlasoru(), "Bulbi.UI", "appsettings.example.json"));

        Assert.False(ayar.Dolu); // GitHub'a giden örnek dosyada sunucu bilgisi olmamalı
        Assert.Equal("", ayar.Sifre);
        Assert.False(BaglantiAyarlari.Oku("olmayan-dosya.json").Dolu);
    }

    [Fact]
    public void AyarDosyasi_DoluysaBaglantiMetniOlusur_BozuksaAcikHataVerir()
    {
        string yol = Path.GetTempFileName();
        try
        {
            File.WriteAllText(yol, """{ "Veritabani": { "Sunucu": "okul", "Port": 3307, "VeritabaniAdi": "Bulbi", "KullaniciAdi": "g06", "Sifre": "a;b=c" } }""");
            var cozulen = new MySqlConnectionStringBuilder(BaglantiAyarlari.Oku(yol).BaglantiMetni());
            Assert.Equal(("okul", 3307u), (cozulen.Server, cozulen.Port));
            Assert.Equal("a;b=c", cozulen.Password); // özel karakterli şifre bozulmadı

            // Sertifika denetimi, açıkça kapatılmadıkça açık kalmalı.
            Assert.Equal(MySqlSslMode.VerifyFull, cozulen.SslMode);

            File.WriteAllText(yol, "{ bozuk");
            Assert.Throws<VeritabaniHatasi>(() => BaglantiAyarlari.Oku(yol));

            File.WriteAllText(yol, """{ "Veritabani": { "Sunucu": "okul" } }""");
            Assert.Throws<VeritabaniHatasi>(() => BaglantiAyarlari.Oku(yol));
        }
        finally { File.Delete(yol); }
    }
}

/// <summary>
/// Gerçek MySQL isteyen testlerin işareti. BULBI_SQL ortam değişkeni yoksa test ATLANIR,
/// "başarılı" sayılmaz. Değişkene BOŞ bir deneme veritabanının bağlantı metni yazılır.
/// </summary>
public sealed class SqlFactAttribute : FactAttribute
{
    public SqlFactAttribute()
    {
        if (string.IsNullOrEmpty(Environment.GetEnvironmentVariable("BULBI_SQL")))
            Skip = "BULBI_SQL tanımlı değil: gerçek MySQL testi atlandı.";
    }
}

/// <summary>Aynı iş kurallarını bu kez gerçek MySQL üzerinde dener.</summary>
public class SqlSunucuTestleri
{
    private static bool _kuruldu;
    private readonly SqlVeritabani _db;
    private readonly SqlEsyaDeposu _esyaDeposu;
    private readonly SqlBolmeDeposu _bolmeler;
    private readonly OturumServisi _oturum;
    private readonly IslemServisi _islemler;
    private readonly DepoServisi _depo;
    private readonly EsyaServisi _esyalar;
    private readonly KayipBildirimiServisi _kayiplar;
    private readonly TanimServisi _tanimlar;

    public SqlSunucuTestleri()
    {
        string baglanti = Environment.GetEnvironmentVariable("BULBI_SQL") ?? "";
        _db = new SqlVeritabani(baglanti);
        Kur(baglanti);

        _esyaDeposu = new SqlEsyaDeposu(_db);
        _bolmeler = new SqlBolmeDeposu(_db);
        var ayarlar = new SqlAyarDeposu(_db);
        var bildirimler = new SqlKayipBildirimiDeposu(_db);
        _oturum = new OturumServisi(new SqlKullaniciDeposu(_db));
        _oturum.GirisYap("admin", "Bulbi123!");
        _islemler = new IslemServisi(new SqlIslemDeposu(_db));
        _depo = new DepoServisi(_esyaDeposu, _bolmeler, _islemler, _oturum);
        var uyarilar = new BildirimServisi(new SqlBildirimDeposu(_db), _esyaDeposu, ayarlar, _depo);
        _esyalar = new EsyaServisi(_esyaDeposu, new SqlSilinenEsyaDeposu(_db, _esyaDeposu), _depo, uyarilar, _islemler, _oturum);
        _kayiplar = new KayipBildirimiServisi(bildirimler, _islemler);
        _tanimlar = new TanimServisi(new SqlKategoriDeposu(_db), new SqlKonumDeposu(_db), bildirimler, _esyaDeposu, ayarlar, _islemler, _oturum);
    }

    /// <summary>Boş veritabanında iki betiği bir kez çalıştırır. 00_veritabani.sql atlanır, çünkü deneme veritabanı zaten açılmıştır.</summary>
    private static void Kur(string baglanti)
    {
        if (_kuruldu || baglanti.Length == 0) return;
        using var b = new MySqlConnection(baglanti);
        b.Open();
        foreach (string dosya in new[] { "01_tablolar.sql", "02_ornek_veri.sql" })
        {
            string metin = File.ReadAllText(Path.Combine(SqlYazimTestleri.ProjeKlasoru(), "database", dosya));
            using var komut = new MySqlCommand(metin, b);
            komut.ExecuteNonQuery();
        }
        _kuruldu = true;
    }

    [SqlFact]
    public void OrnekVeri_BosVeritabaninaYuklenir()
    {
        Assert.True(_esyalar.TumunuGetir().Count >= 36);
        Assert.Equal(48, _depo.BolmeleriGetir().Count);
        Assert.Contains(_esyalar.TumunuGetir(), e => e.Ad == "Siyah cüzdan" && e.TeslimAlanAdSoyad == "Ahmet Yılmaz");
        Assert.True(_kayiplar.TumunuGetir().Count >= 6);
    }

    [SqlFact]
    public void Esya_EklenirOkunurDuzenlenirTeslimEdilir()
    {
        var esya = new DegerliEsya("Deneme telefonu") { Konum = "Kütüphane", Kategori = "Telefon", Fotograf = [1, 2, 3] };
        _esyalar.EsyaEkle(esya, _depo.BosBolmeOner());

        KayipEsya okunan = _esyalar.Getir(esya.Id);
        Assert.IsType<DegerliEsya>(okunan);
        Assert.Equal([1, 2, 3], okunan.Fotograf);
        Assert.NotNull(okunan.BolmeKodu);

        // Reddedilen işlemden sonra veritabanındaki durum değişmemeli.
        Assert.Throws<IsKuraliHatasi>(() => _esyalar.TeslimEt(esya.Id, "Ayşe Demir", null));
        Assert.Equal(EsyaDurumu.Bulundu, _esyalar.Getir(esya.Id).Durum);

        _esyalar.TeslimEt(esya.Id, "Ayşe Demir", "2024100001");
        KayipEsya teslim = _esyalar.Getir(esya.Id);
        Assert.Equal(EsyaDurumu.TeslimEdildi, teslim.Durum);
        Assert.Null(teslim.BolmeKodu);

        Assert.Throws<IsKuraliHatasi>(() => _esyalar.TeslimEt(esya.Id, "Başka Biri", "2024100002"));
        Assert.Equal("Ayşe Demir", _esyalar.Getir(esya.Id).TeslimAlanAdSoyad);
    }

    [SqlFact]
    public void IkiBilgisayarAyniEsyayiTeslimEderse_IkincisiReddedilir()
    {
        var esya = new StandartEsya("Yarış şemsiyesi") { Konum = "Koridor" };
        _esyalar.EsyaEkle(esya);

        // İki ekran da eşyayı "Bulundu" iken açmış olsun.
        KayipEsya birinci = _esyaDeposu.IdIleGetir(esya.Id)!, ikinci = _esyaDeposu.IdIleGetir(esya.Id)!;
        birinci.TeslimEt("Birinci Kişi");
        _esyaDeposu.Guncelle(birinci);
        ikinci.TeslimEt("İkinci Kişi");

        Assert.Throws<IsKuraliHatasi>(() => _esyaDeposu.Guncelle(ikinci));
        Assert.Equal("Birinci Kişi", _esyalar.Getir(esya.Id).TeslimAlanAdSoyad);
    }

    [SqlFact]
    public void SilinenEsya_GeriYuklenir()
    {
        var esya = new StandartEsya("Silinecek defter") { Konum = "Koridor" };
        _esyalar.EsyaEkle(esya, _depo.BosBolmeOner());
        string? bolme = _esyalar.Getir(esya.Id).BolmeKodu;

        _esyalar.EsyaSil(esya.Id);
        Assert.DoesNotContain(_esyalar.TumunuGetir(), e => e.Id == esya.Id);

        _esyalar.GeriYukle(_esyalar.SilinenleriGetir().Single(s => s.Esya.Id == esya.Id).Id);
        Assert.Equal(bolme, _esyalar.Getir(esya.Id).BolmeKodu);
    }

    [SqlFact]
    public void ZararliYazi_YalnizcaYaziOlarakKaydedilir()
    {
        // MySQL'de ters bölü (\) özel anlam taşır, bu yüzden onu da deniyoruz.
        const string yazi = @"\'; DROP TABLE Bildirimler; -- \";
        var esya = new StandartEsya(yazi) { Konum = "Koridor" };
        _esyalar.EsyaEkle(esya);
        Assert.Equal(yazi, _esyalar.Getir(esya.Id).Ad); // tablo silinseydi EsyaEkle bildirim yazarken hata verirdi
    }

    [SqlFact]
    public void Bildirim_Tanim_Ayar_VeSifre_Kaydedilir()
    {
        var bildirim = new KayipBildirimi { BildirenAdSoyad = "Deneme Kişi", EsyaAdi = "Kalemlik", Konum = "Koridor" };
        _kayiplar.Ekle(bildirim);
        _kayiplar.Kapat(bildirim.Id, "Bulundu");
        Assert.True(_kayiplar.Getir(bildirim.Id).Kapali);

        _tanimlar.KategoriEkle("Deneme kategorisi");
        Kategori kategori = _tanimlar.KategorileriGetir().Single(k => k.Ad == "Deneme kategorisi");
        _tanimlar.KategoriAdiDegistir(kategori.Id, "Yeni ad");
        _tanimlar.KategoriSil(kategori.Id);

        KurumAyarlari ayar = _tanimlar.AyarlariGetir();
        ayar.Telefon = "0212 000 00 00";
        _tanimlar.AyarlariKaydet(ayar);
        Assert.Equal("0212 000 00 00", _tanimlar.AyarlariGetir().Telefon);

        _oturum.SifreDegistir("Bulbi123!", "YeniSifre1", "YeniSifre1");
        _oturum.SifreDegistir("YeniSifre1", "Bulbi123!", "Bulbi123!"); // diğer testler için eski haline
    }

    [SqlFact]
    public void YarimKalanIslem_TamamenGeriAlinir()
    {
        int once = _esyalar.TumunuGetir().Count;
        var esya = new StandartEsya("Yarım kalan kayıt") { Konum = "Koridor" };

        // Programın kullandığı TekIslem ile aynı ayar; iç içe transaction'ların ayarı aynı olmalıdır.
        var ayar = new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted };
        using (new TransactionScope(TransactionScopeOption.Required, ayar))
        {
            _esyalar.EsyaEkle(esya);
            Assert.Equal(once + 1, _esyalar.TumunuGetir().Count); // kendi içinde görünür
        } // Complete() çağrılmadı: tam ortada elektrik kesilmiş gibi

        Assert.Equal(once, _esyalar.TumunuGetir().Count);
        Assert.DoesNotContain(_islemler.TumunuGetir(), i => i.EsyaId == esya.Id);
    }

    [SqlFact]
    public void VeritabaniKurallari_ProgramAtlansaBileKorur()
    {
        var esya = new DegerliEsya("Kural denemesi") { Konum = "Koridor" };
        _esyalar.EsyaEkle(esya);

        // Program yerine doğrudan SQL yazan biri, değerli eşyayı numarasız teslim edilmiş gösteremez.
        Assert.Throws<IsKuraliHatasi>(() => _db.Uygula(
            "UPDATE Esyalar SET Durum = 1, TeslimAlanAdSoyad = 'X', TeslimTarihi = NOW(6), BolmeId = NULL WHERE Id = @Id", SqlVeritabani.Parametre("Id", esya.Id)));
        // Kullanılan bir kategori silinemez (yabancı anahtar).
        Assert.Throws<IsKuraliHatasi>(() => _db.Uygula("DELETE FROM Kategoriler WHERE Ad = 'Diğer'"));
        Assert.Equal(EsyaDurumu.Bulundu, _esyalar.Getir(esya.Id).Durum);
    }
}
