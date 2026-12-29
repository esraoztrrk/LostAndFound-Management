using System.Security.Authentication;
using Bulbi.Entities;
using MySqlConnector;

namespace Bulbi.DAL;

/// <summary>
/// MySQL ile konuşan TEK sınıf. Bağlantı açma, komut çalıştırma ve hata çevirme burada bir kez yazılır,
/// bütün depolar bunu kullanır.
///
/// SQL INJECTION'A KARŞI KURAL: Kullanıcının yazdığı değer hiçbir zaman SQL cümlesine eklenmez.
/// Cümlede yalnızca @Ad gibi bir yer tutucu bulunur, değer ayrıca "parametre" olarak gönderilir.
/// Böylece biri eşya adına  '; DROP TABLE Esyalar; --  yazsa bile bu yalnızca bir yazı olarak kaydedilir.
/// </summary>
public class SqlVeritabani
{
    private readonly string _baglantiMetni;

    public SqlVeritabani(string baglantiMetni) => _baglantiMetni = baglantiMetni;

    /// <summary>
    /// Program açılırken çağrılır: sunucuya ulaşılıyor mu, tablolar kurulmuş mu, giriş hesabı var mı?
    /// Sorun varsa ne yapılacağını söyleyen bir VeritabaniHatasi fırlatır.
    /// </summary>
    public void HazirligiDenetle()
    {
        int hesapSayisi = Oku(HesapSaySql, okuyucu => okuyucu.Sayi("Adet"))[0];
        if (hesapSayisi == 0)
            throw new VeritabaniHatasi("Veritabanında giriş hesabı yok. database klasöründeki 02_ornek_veri.sql betiğini çalıştırın.");
    }

    internal const string HesapSaySql = "SELECT COUNT(*) AS Adet FROM Kullanicilar";

    /// <summary>SELECT çalıştırır. Gelen her satırı "cevir" metoduyla bir nesneye dönüştürür.</summary>
    public List<T> Oku<T>(string sql, Func<MySqlDataReader, T> cevir, params MySqlParameter[] parametreler) =>
        Calistir(sql, parametreler, komut =>
        {
            var sonuc = new List<T>();
            using MySqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read()) sonuc.Add(cevir(okuyucu)); // Read: sıradaki satıra geçer, satır bitince false döner
            return sonuc;
        });

    /// <summary>INSERT, UPDATE, DELETE çalıştırır ve etkilenen satır sayısını verir.</summary>
    public int Uygula(string sql, params MySqlParameter[] parametreler) =>
        Calistir(sql, parametreler, komut => komut.ExecuteNonQuery());

    /// <summary>INSERT çalıştırır ve MySQL'in AUTO_INCREMENT ile verdiği yeni Id'yi döndürür.</summary>
    public int EkleVeIdAl(string sql, params MySqlParameter[] parametreler) =>
        Calistir(sql, parametreler, komut =>
        {
            komut.ExecuteNonQuery();
            return Convert.ToInt32(komut.LastInsertedId);
        });

    /// <summary>
    /// C# değerini SQL parametresine çevirir. null değer veritabanında NULL olur.
    /// Tarihler, tabloda DATETIME(6) olduğu için saniyenin milyonda birine kadar korunur.
    /// </summary>
    public static MySqlParameter Parametre(string ad, object? deger) => new("@" + ad, deger ?? DBNull.Value);

    /// <summary>Fotoğraf gibi bayt dizileri için parametre (boş olsa bile türü belli olmalıdır).</summary>
    public static MySqlParameter ResimParametresi(string ad, byte[]? deger) =>
        new("@" + ad, MySqlDbType.LongBlob) { Value = (object?)deger ?? DBNull.Value };

    private T Calistir<T>(string sql, MySqlParameter[] parametreler, Func<MySqlCommand, T> komutuKullan)
    {
        try
        {
            // using: blok bitince (hata olsa bile) bağlantı kapanır. Açık unutulan bağlantılar sunucuyu yorar.
            using var baglanti = new MySqlConnection(_baglantiMetni);
            baglanti.Open();
            using var komut = new MySqlCommand(sql, baglanti);
            komut.Parameters.AddRange(parametreler);
            return komutuKullan(komut);
        }
        catch (MySqlException hata)
        {
            throw HatayiCevir(hata);
        }
    }

    /// <summary>
    /// MySQL'in İngilizce hatasını kullanıcının anlayacağı Türkçe mesaja çevirir.
    /// Bu hatalar normalde görülmez, çünkü iş katmanı kuralları önce denetler. Veritabanındaki kurallar
    /// ikinci güvenlik kapısıdır: iki bilgisayar aynı anda aynı bölmeyi seçerse burası devreye girer.
    /// </summary>
    private static Exception HatayiCevir(MySqlException hata) => hata.Number switch
    {
        1062 => new IsKuraliHatasi("Bu bilgi az önce başka bir kayıtta kullanıldı. Listeyi yenileyip tekrar deneyin."),
        1451 or 1452 or 3819 or 1048 => new IsKuraliHatasi("Bu işlem veritabanı kurallarına uymuyor ya da kayıt başka yerde kullanılıyor."),
        1406 => new IsKuraliHatasi("Yazdığınız bilgilerden biri çok uzun. Lütfen kısaltın."),
        1205 or 1213 => new IsKuraliHatasi("Bu kayıt şu anda başka bir bilgisayarda değiştiriliyor. Biraz sonra tekrar deneyin."),
        1146 => new VeritabaniHatasi("Veritabanında tablolar bulunamadı. Önce database klasöründeki 01_tablolar.sql betiğini çalıştırın.", hata),
        1045 => new VeritabaniHatasi("Veritabanı kullanıcı adı veya şifresi kabul edilmedi. appsettings.json dosyasını kontrol edin.", hata),
        1044 or 1049 => new VeritabaniHatasi("Veritabanı bulunamadı ya da bu kullanıcının izni yok. appsettings.json dosyasındaki VeritabaniAdi değerini kontrol edin.", hata),
        _ when hata.InnerException is AuthenticationException => new VeritabaniHatasi("Sunucunun güvenlik sertifikası doğrulanamadı. Sunucuyu tanıyorsanız appsettings.json dosyasında SertifikayaGuven değerini true yapın.", hata),
        _ => new VeritabaniHatasi("Veritabanı sunucusuna ulaşılamadı. Ağ bağlantısını ve appsettings.json dosyasını kontrol edin.", hata)
    };
}

/// <summary>
/// Okuyucudan değer almayı kısaltan yardımcılar. Veritabanındaki NULL, C# tarafında null'a çevrilir.
/// "this MySqlDataReader" yazımı sayesinde okuyucu.Yazi("Ad") gibi kullanılabilir (extension method).
/// </summary>
internal static class OkuyucuYardimcisi
{
    public static string Yazi(this MySqlDataReader o, string sutun) => o.YaziVeyaNull(sutun) ?? "";
    public static string? YaziVeyaNull(this MySqlDataReader o, string sutun) => o[sutun] as string;
    public static int Sayi(this MySqlDataReader o, string sutun) => Convert.ToInt32(o[sutun]);
    public static int? SayiVeyaNull(this MySqlDataReader o, string sutun) => o[sutun] is DBNull ? null : Convert.ToInt32(o[sutun]);
    public static bool Mantiksal(this MySqlDataReader o, string sutun) => (bool)o[sutun];
    public static DateTime Tarih(this MySqlDataReader o, string sutun) => (DateTime)o[sutun];
    public static DateTime? TarihVeyaNull(this MySqlDataReader o, string sutun) => o[sutun] as DateTime?;
    public static byte[]? Resim(this MySqlDataReader o, string sutun) => o[sutun] as byte[];
}
