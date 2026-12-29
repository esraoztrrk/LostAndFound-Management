using System.Text.Json;
using Bulbi.Entities;
using MySqlConnector;

namespace Bulbi.DAL;

/// <summary>
/// Veritabanı bağlantı bilgilerini programın yanındaki appsettings.json dosyasından okur.
///
/// Neden kodun içine yazmıyoruz? Kod GitHub'a gider; sunucu adı ve şifre oraya gitmemelidir.
/// Bu yüzden GitHub'da yalnızca değerleri BOŞ olan appsettings.example.json durur. Gerçek bilgiler
/// herkesin kendi bilgisayarındaki appsettings.json dosyasındadır ve .gitignore onu dışarıda tutar.
/// </summary>
public class BaglantiAyarlari
{
    public string Sunucu { get; set; } = "";

    /// <summary>MySQL'in dinlediği kapı numarası. Değiştirilmediyse 3306'dır.</summary>
    public uint Port { get; set; } = 3306;

    public string VeritabaniAdi { get; set; } = "";
    public string KullaniciAdi { get; set; } = "";
    public string Sifre { get; set; } = "";

    /// <summary>
    /// Sunucu kendi hazırladığı güvenlik sertifikasını kullanıyorsa true yapılır. Bilgisayara yeni kurulan
    /// MySQL ve laboratuvar sunucuları genellikle böyledir. Bağlantı, sunucu destekliyorsa yine şifrelidir ama
    /// sunucunun kimliği denetlenmez; bu yüzden yalnızca tanıdığınız sunucuda açın.
    /// </summary>
    public bool SertifikayaGuven { get; set; }

    /// <summary>Sunucu adı boşsa bağlantı ayarlanmamış demektir; program demo modunda çalışır.</summary>
    public bool Dolu => !string.IsNullOrWhiteSpace(Sunucu);

    /// <summary>Ayar dosyasını okur. Dosya yoksa boş ayar döner (demo modu).</summary>
    public static BaglantiAyarlari Oku(string dosyaYolu)
    {
        if (!File.Exists(dosyaYolu)) return new BaglantiAyarlari();
        try
        {
            using JsonDocument belge = JsonDocument.Parse(File.ReadAllText(dosyaYolu));
            BaglantiAyarlari ayar = belge.RootElement.TryGetProperty("Veritabani", out JsonElement bolum)
                ? bolum.Deserialize<BaglantiAyarlari>() ?? new BaglantiAyarlari()
                : new BaglantiAyarlari();

            if (ayar.Dolu && string.IsNullOrWhiteSpace(ayar.VeritabaniAdi))
                throw new VeritabaniHatasi("appsettings.json dosyasında VeritabaniAdi boş bırakılmış.");
            if (ayar.Dolu && string.IsNullOrWhiteSpace(ayar.KullaniciAdi))
                throw new VeritabaniHatasi("appsettings.json dosyasında KullaniciAdi boş bırakılmış.");
            return ayar;
        }
        catch (JsonException hata)
        {
            throw new VeritabaniHatasi("appsettings.json dosyası okunamadı. Virgül ve tırnak işaretlerini kontrol edin.", hata);
        }
    }

    /// <summary>
    /// MySqlConnectionStringBuilder, bağlantı metnini güvenli biçimde birleştirir;
    /// şifrede noktalı virgül gibi özel bir karakter olsa bile metin bozulmaz.
    /// </summary>
    public string BaglantiMetni()
    {
        var kurucu = new MySqlConnectionStringBuilder
        {
            Server = Sunucu,
            Port = Port,
            Database = VeritabaniAdi,
            UserID = KullaniciAdi,
            Password = Sifre,
            // VerifyFull: hep şifreli, ayrıca "bu gerçekten o sunucu mu?" diye bakar. Preferred: sunucu destekliyorsa şifreli.
            SslMode = SertifikayaGuven ? MySqlSslMode.Preferred : MySqlSslMode.VerifyFull,
            ConnectionTimeout = 5, // sunucu kapalıysa program en çok 5 saniye beklesin
            UseXaTransactions = false, // tek sunucu kullandığımız için sıradan transaction yeterli (bkz. TekIslem)
            ApplicationName = "Bulbi"
        };
        return kurucu.ConnectionString;
    }
}
