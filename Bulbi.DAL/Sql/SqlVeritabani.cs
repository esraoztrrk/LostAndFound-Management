using System.Data;
using Bulbi.Entities;
using Microsoft.Data.SqlClient;

namespace Bulbi.DAL;

/// <summary>
/// SQL Server ile konuşan TEK sınıf. Bağlantı açma, komut çalıştırma ve hata çevirme burada bir kez yazılır,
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

    internal const string HesapSaySql = "SELECT COUNT(*) AS Adet FROM dbo.Kullanicilar";

    /// <summary>SELECT çalıştırır. Gelen her satırı "cevir" metoduyla bir nesneye dönüştürür.</summary>
    public List<T> Oku<T>(string sql, Func<SqlDataReader, T> cevir, params SqlParameter[] parametreler) =>
        Calistir(sql, parametreler, komut =>
        {
            var sonuc = new List<T>();
            using SqlDataReader okuyucu = komut.ExecuteReader();
            while (okuyucu.Read()) sonuc.Add(cevir(okuyucu)); // Read: sıradaki satıra geçer, satır bitince false döner
            return sonuc;
        });

    /// <summary>INSERT, UPDATE, DELETE çalıştırır ve etkilenen satır sayısını verir.</summary>
    public int Uygula(string sql, params SqlParameter[] parametreler) =>
        Calistir(sql, parametreler, komut => komut.ExecuteNonQuery());

    /// <summary>INSERT çalıştırır ve SQL Server'ın verdiği yeni Id'yi döndürür (OUTPUT INSERTED.Id).</summary>
    public int EkleVeIdAl(string sql, params SqlParameter[] parametreler) =>
        Calistir(sql, parametreler, komut => Convert.ToInt32(komut.ExecuteScalar()));

    /// <summary>
    /// C# değerini SQL parametresine çevirir. null değer veritabanında NULL olur.
    /// Tarih için DateTime2 seçilir; eski "datetime" türü saniyenin küçük kısmını yuvarlar.
    /// </summary>
    public static SqlParameter Parametre(string ad, object? deger)
    {
        var parametre = new SqlParameter("@" + ad, deger ?? DBNull.Value);
        if (deger is DateTime) parametre.SqlDbType = SqlDbType.DateTime2;
        return parametre;
    }

    /// <summary>Fotoğraf gibi bayt dizileri için parametre (boş olsa bile türü belli olmalıdır).</summary>
    public static SqlParameter ResimParametresi(string ad, byte[]? deger) =>
        new("@" + ad, SqlDbType.VarBinary, -1) { Value = (object?)deger ?? DBNull.Value };

    private T Calistir<T>(string sql, SqlParameter[] parametreler, Func<SqlCommand, T> komutuKullan)
    {
        try
        {
            // using: blok bitince (hata olsa bile) bağlantı kapanır. Açık unutulan bağlantılar sunucuyu yorar.
            using var baglanti = new SqlConnection(_baglantiMetni);
            baglanti.Open();
            using var komut = new SqlCommand(sql, baglanti);
            komut.Parameters.AddRange(parametreler);
            return komutuKullan(komut);
        }
        catch (SqlException hata)
        {
            throw HatayiCevir(hata);
        }
    }

    /// <summary>
    /// SQL Server'ın İngilizce hatasını kullanıcının anlayacağı Türkçe mesaja çevirir.
    /// Bu hatalar normalde görülmez, çünkü iş katmanı kuralları önce denetler. Veritabanındaki kurallar
    /// ikinci güvenlik kapısıdır: iki bilgisayar aynı anda aynı bölmeyi seçerse burası devreye girer.
    /// </summary>
    private static Exception HatayiCevir(SqlException hata) => hata.Number switch
    {
        2601 or 2627 => new IsKuraliHatasi("Bu bilgi az önce başka bir kayıtta kullanıldı. Listeyi yenileyip tekrar deneyin."),
        547 => new IsKuraliHatasi("Bu işlem veritabanı kurallarına uymuyor ya da kayıt başka yerde kullanılıyor."),
        2628 or 8152 => new IsKuraliHatasi("Yazdığınız bilgilerden biri çok uzun. Lütfen kısaltın."),
        208 => new VeritabaniHatasi("Veritabanında tablolar bulunamadı. Önce database klasöründeki 01_tablolar.sql betiğini çalıştırın.", hata),
        18456 => new VeritabaniHatasi("Veritabanı kullanıcı adı veya şifresi kabul edilmedi. appsettings.json dosyasını kontrol edin.", hata),
        _ => new VeritabaniHatasi("Veritabanı sunucusuna ulaşılamadı. Ağ bağlantısını ve appsettings.json dosyasını kontrol edin.", hata)
    };
}

/// <summary>
/// Okuyucudan değer almayı kısaltan yardımcılar. Veritabanındaki NULL, C# tarafında null'a çevrilir.
/// "this SqlDataReader" yazımı sayesinde okuyucu.Yazi("Ad") gibi kullanılabilir (extension method).
/// </summary>
internal static class OkuyucuYardimcisi
{
    public static string Yazi(this SqlDataReader o, string sutun) => o.YaziVeyaNull(sutun) ?? "";
    public static string? YaziVeyaNull(this SqlDataReader o, string sutun) => o[sutun] as string;
    public static int Sayi(this SqlDataReader o, string sutun) => Convert.ToInt32(o[sutun]);
    public static int? SayiVeyaNull(this SqlDataReader o, string sutun) => o[sutun] is DBNull ? null : Convert.ToInt32(o[sutun]);
    public static bool Mantiksal(this SqlDataReader o, string sutun) => (bool)o[sutun];
    public static DateTime Tarih(this SqlDataReader o, string sutun) => (DateTime)o[sutun];
    public static DateTime? TarihVeyaNull(this SqlDataReader o, string sutun) => o[sutun] as DateTime?;
    public static byte[]? Resim(this SqlDataReader o, string sutun) => o[sutun] as byte[];
}
