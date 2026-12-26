using Bulbi.Entities;
using Microsoft.Data.SqlClient;
using static Bulbi.DAL.SqlVeritabani;

namespace Bulbi.DAL;

// Aşağıdaki küçük sınıfların her biri tek bir tabloyu anlatır. Ortak işler SqlKayitDeposu'nda olduğu için
// burada yalnızca "hangi tablo, hangi sütunlar" bilgisi kaldı.

public class SqlKategoriDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<Kategori>(veritabani)
{
    protected internal override string Tablo => "Kategoriler";
    protected internal override SqlParameter[] Sutunlar(Kategori k) => [Parametre("Ad", k.Ad)];
    protected override Kategori Cevir(SqlDataReader o) => new() { Id = o.Sayi("Id"), Ad = o.Yazi("Ad") };
}

public class SqlKonumDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<Konum>(veritabani)
{
    protected internal override string Tablo => "Konumlar";
    protected internal override SqlParameter[] Sutunlar(Konum k) => [Parametre("Ad", k.Ad)];
    protected override Konum Cevir(SqlDataReader o) => new() { Id = o.Sayi("Id"), Ad = o.Yazi("Ad") };
}

public class SqlBolmeDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<DepoBolmesi>(veritabani)
{
    protected internal override string Tablo => "DepoBolmeleri";
    protected internal override SqlParameter[] Sutunlar(DepoBolmesi b) => [Parametre("Dolap", b.Dolap), Parametre("No", b.No)];
    protected override DepoBolmesi Cevir(SqlDataReader o) => new() { Id = o.Sayi("Id"), Dolap = o.Yazi("Dolap"), No = o.Sayi("No") };
}

public class SqlIslemDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<IslemKaydi>(veritabani)
{
    protected internal override string Tablo => "IslemKayitlari";

    protected internal override SqlParameter[] Sutunlar(IslemKaydi k) =>
        [Parametre("Tarih", k.Tarih), Parametre("Tur", (int)k.Tur), Parametre("Aciklama", k.Aciklama), Parametre("EsyaId", k.EsyaId)];

    protected override IslemKaydi Cevir(SqlDataReader o) => new()
    {
        Id = o.Sayi("Id"), Tarih = o.Tarih("Tarih"), Tur = (IslemTuru)o.Sayi("Tur"),
        Aciklama = o.Yazi("Aciklama"), EsyaId = o.SayiVeyaNull("EsyaId")
    };
}

public class SqlBildirimDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<Bildirim>(veritabani)
{
    protected internal override string Tablo => "Bildirimler";

    protected internal override SqlParameter[] Sutunlar(Bildirim b) =>
    [
        Parametre("Tarih", b.Tarih), Parametre("Tur", (int)b.Tur), Parametre("Baslik", b.Baslik), Parametre("Mesaj", b.Mesaj),
        Parametre("Okundu", b.Okundu), Parametre("EsyaId", b.EsyaId), Parametre("KayipBildirimiId", b.KayipBildirimiId),
        Parametre("Anahtar", b.Anahtar)
    ];

    protected override Bildirim Cevir(SqlDataReader o) => new()
    {
        Id = o.Sayi("Id"), Tarih = o.Tarih("Tarih"), Tur = (BildirimTuru)o.Sayi("Tur"), Baslik = o.Yazi("Baslik"),
        Mesaj = o.Yazi("Mesaj"), Okundu = o.Mantiksal("Okundu"), EsyaId = o.SayiVeyaNull("EsyaId"),
        KayipBildirimiId = o.SayiVeyaNull("KayipBildirimiId"), Anahtar = o.Yazi("Anahtar")
    };
}

public class SqlRedDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<ReddedilenEslesme>(veritabani)
{
    protected internal override string Tablo => "ReddedilenEslesmeler";

    protected internal override SqlParameter[] Sutunlar(ReddedilenEslesme r) =>
        [Parametre("KayipBildirimiId", r.KayipBildirimiId), Parametre("EsyaId", r.EsyaId)];

    protected override ReddedilenEslesme Cevir(SqlDataReader o) =>
        new() { Id = o.Sayi("Id"), KayipBildirimiId = o.Sayi("KayipBildirimiId"), EsyaId = o.Sayi("EsyaId") };
}

public class SqlKayipBildirimiDeposu(SqlVeritabani veritabani) : SqlKayitDeposu<KayipBildirimi>(veritabani)
{
    protected internal override string Tablo => "KayipBildirimleri";

    // Bildirimde kategori ve konum boş bırakılabilir, bu yüzden LEFT JOIN.
    protected internal override string SecSql => """
        SELECT t.*, k.Ad AS Kategori, y.Ad AS Konum
        FROM dbo.KayipBildirimleri t
        LEFT JOIN dbo.Kategoriler k ON k.Id = t.KategoriId
        LEFT JOIN dbo.Konumlar y ON y.Id = t.KonumId
        """;

    protected internal override SqlParameter[] Sutunlar(KayipBildirimi b) =>
    [
        Parametre("BildirimNo", b.BildirimNo), Parametre("BildirenAdSoyad", b.BildirenAdSoyad), Parametre("Telefon", b.Telefon),
        Parametre("Eposta", b.Eposta), Parametre("EsyaAdi", b.EsyaAdi),
        Parametre("KategoriId", IdBul("SELECT Id FROM dbo.Kategoriler WHERE Ad = @Ad", b.Kategori)),
        Parametre("Marka", b.Marka), Parametre("Model", b.Model), Parametre("Renk", b.Renk),
        Parametre("KonumId", IdBul("SELECT Id FROM dbo.Konumlar WHERE Ad = @Ad", b.Konum)),
        Parametre("KaybolmaTarihi", b.KaybolmaTarihi), Parametre("AyirtEdiciOzellikler", b.AyirtEdiciOzellikler),
        Parametre("Aciklama", b.Aciklama), ResimParametresi("Fotograf", b.Fotograf), Parametre("KayitTarihi", b.KayitTarihi),
        Parametre("Kapali", b.Kapali), Parametre("KapanmaTarihi", b.KapanmaTarihi), Parametre("KapanmaNedeni", b.KapanmaNedeni)
    ];

    protected override KayipBildirimi Cevir(SqlDataReader o)
    {
        var bildirim = new KayipBildirimi
        {
            Id = o.Sayi("Id"), BildirimNo = o.Yazi("BildirimNo"), BildirenAdSoyad = o.Yazi("BildirenAdSoyad"),
            Telefon = o.Yazi("Telefon"), Eposta = o.Yazi("Eposta"), EsyaAdi = o.Yazi("EsyaAdi"), Kategori = o.Yazi("Kategori"),
            Marka = o.Yazi("Marka"), Model = o.Yazi("Model"), Renk = o.Yazi("Renk"), Konum = o.Yazi("Konum"),
            KaybolmaTarihi = o.Tarih("KaybolmaTarihi"), AyirtEdiciOzellikler = o.Yazi("AyirtEdiciOzellikler"),
            Aciklama = o.Yazi("Aciklama"), Fotograf = o.Resim("Fotograf"), KayitTarihi = o.Tarih("KayitTarihi")
        };
        if (o.Mantiksal("Kapali")) bildirim.Kapat(o.Yazi("KapanmaNedeni"), o.TarihVeyaNull("KapanmaTarihi"));
        return bildirim;
    }

    private int? IdBul(string sql, string ad) =>
        ad.Length == 0 ? null : Veritabani.Oku(sql, o => (int?)o.GetInt32(0), Parametre("Ad", ad)).FirstOrDefault();
}

/// <summary>
/// Geri dönüşüm kutusu. Eşyanın kendisi Esyalar tablosunda "Silindi = 1" olarak durur;
/// bu tabloda ne zaman silindiği ve eski bölmesi yazılıdır.
/// </summary>
public class SqlSilinenEsyaDeposu(SqlVeritabani veritabani, SqlEsyaDeposu esyalar) : SqlKayitDeposu<SilinenEsya>(veritabani)
{
    private Dictionary<int, KayipEsya> _silinmisler = [];

    protected internal override string Tablo => "SilinenEsyalar";

    protected internal override SqlParameter[] Sutunlar(SilinenEsya s) =>
        [Parametre("EsyaId", s.Esya.Id), Parametre("SilinmeTarihi", s.SilinmeTarihi), Parametre("EskiBolmeKodu", s.EskiBolmeKodu)];

    public override List<SilinenEsya> TumunuGetir()
    {
        _silinmisler = esyalar.SilinmisleriGetir().ToDictionary(e => e.Id);
        return base.TumunuGetir(); // base: ana sınıftaki asıl metodu çağırır
    }

    public override SilinenEsya? IdIleGetir(int id) => TumunuGetir().FirstOrDefault(s => s.Id == id);

    protected override SilinenEsya Cevir(SqlDataReader o) => new()
    {
        Id = o.Sayi("Id"), Esya = _silinmisler[o.Sayi("EsyaId")],
        SilinmeTarihi = o.Tarih("SilinmeTarihi"), EskiBolmeKodu = o.YaziVeyaNull("EskiBolmeKodu")
    };
}

/// <summary>Kurum ayarları tabloda tek satırdır (Id = 1).</summary>
public class SqlAyarDeposu(SqlVeritabani veritabani) : IAyarDeposu
{
    internal const string SecSql = "SELECT * FROM dbo.KurumAyarlari WHERE Id = 1";

    internal const string KaydetSql = """
        UPDATE dbo.KurumAyarlari SET
            KurumAdi = @KurumAdi, Adres = @Adres, Telefon = @Telefon, GorevliAdi = @GorevliAdi, Logo = @Logo,
            SaklamaSuresiGun = @SaklamaSuresiGun, IlkUyariGun = @IlkUyariGun, IkinciUyariGun = @IkinciUyariGun,
            OtomatikKilitDakika = @OtomatikKilitDakika, KisiselBilgileriMaskele = @KisiselBilgileriMaskele
        WHERE Id = 1
        """;

    public KurumAyarlari Getir() => veritabani.Oku(SecSql, o => new KurumAyarlari
    {
        KurumAdi = o.Yazi("KurumAdi"), Adres = o.Yazi("Adres"), Telefon = o.Yazi("Telefon"), GorevliAdi = o.Yazi("GorevliAdi"),
        Logo = o.Resim("Logo"), SaklamaSuresiGun = o.Sayi("SaklamaSuresiGun"),
        IlkUyariGun = o.Sayi("IlkUyariGun"), IkinciUyariGun = o.Sayi("IkinciUyariGun"),
        OtomatikKilitDakika = o.Sayi("OtomatikKilitDakika"), KisiselBilgileriMaskele = o.Mantiksal("KisiselBilgileriMaskele")
    }).FirstOrDefault() ?? new KurumAyarlari();

    public void Kaydet(KurumAyarlari a)
    {
        ArgumentNullException.ThrowIfNull(a);
        int satir = veritabani.Uygula(KaydetSql,
            Parametre("KurumAdi", a.KurumAdi), Parametre("Adres", a.Adres), Parametre("Telefon", a.Telefon),
            Parametre("GorevliAdi", a.GorevliAdi), ResimParametresi("Logo", a.Logo),
            Parametre("SaklamaSuresiGun", a.SaklamaSuresiGun), Parametre("IlkUyariGun", a.IlkUyariGun),
            Parametre("IkinciUyariGun", a.IkinciUyariGun), Parametre("OtomatikKilitDakika", a.OtomatikKilitDakika),
            Parametre("KisiselBilgileriMaskele", a.KisiselBilgileriMaskele));
        if (satir == 0) throw new VeritabaniHatasi("Ayar kaydı bulunamadı. 01_tablolar.sql betiğini yeniden çalıştırın.");
    }
}

/// <summary>Giriş hesapları. Tabloda şifre yoktur, yalnızca tuz ve özet vardır.</summary>
public class SqlKullaniciDeposu(SqlVeritabani veritabani) : IKullaniciDeposu
{
    internal const string SecSql = "SELECT KullaniciAdi, Rol, Tuz, SifreOzeti FROM dbo.Kullanicilar WHERE KullaniciAdi = @KullaniciAdi";
    internal const string GuncelleSql = "UPDATE dbo.Kullanicilar SET Tuz = @Tuz, SifreOzeti = @SifreOzeti WHERE KullaniciAdi = @KullaniciAdi";

    public Kullanici? AdIleGetir(string kullaniciAdi) => veritabani.Oku(SecSql, o => new Kullanici
    {
        KullaniciAdi = o.Yazi("KullaniciAdi"), Rol = (KullaniciRolu)o.Sayi("Rol"),
        Tuz = o.Resim("Tuz")!, SifreOzeti = o.Resim("SifreOzeti")!
    }, Parametre("KullaniciAdi", kullaniciAdi)).FirstOrDefault();

    public void Guncelle(Kullanici k)
    {
        int satir = veritabani.Uygula(GuncelleSql,
            Parametre("KullaniciAdi", k.KullaniciAdi), ResimParametresi("Tuz", k.Tuz), ResimParametresi("SifreOzeti", k.SifreOzeti));
        if (satir == 0) throw new IsKuraliHatasi("Kullanıcı bulunamadı.");
    }
}
