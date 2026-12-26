using System.Text.Json;
using Bulbi.Entities;
using Microsoft.Data.SqlClient;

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
    public string VeritabaniAdi { get; set; } = "";

    /// <summary>true ise Windows hesabıyla bağlanılır, kullanıcı adı ve şifre gerekmez.</summary>
    public bool WindowsKimligi { get; set; }

    public string KullaniciAdi { get; set; } = "";
    public string Sifre { get; set; } = "";

    /// <summary>
    /// Okul sunucusu kendi hazırladığı güvenlik sertifikasını kullanıyorsa true yapılır.
    /// Yalnızca sunucuyu tanıyorsanız açın.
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
            if (ayar.Dolu && !ayar.WindowsKimligi && string.IsNullOrWhiteSpace(ayar.KullaniciAdi))
                throw new VeritabaniHatasi("appsettings.json dosyasında KullaniciAdi boş. Windows hesabı kullanılacaksa WindowsKimligi değerini true yapın.");
            return ayar;
        }
        catch (JsonException hata)
        {
            throw new VeritabaniHatasi("appsettings.json dosyası okunamadı. Virgül ve tırnak işaretlerini kontrol edin.", hata);
        }
    }

    /// <summary>
    /// SqlConnectionStringBuilder, bağlantı metnini güvenli biçimde birleştirir;
    /// şifrede noktalı virgül gibi özel bir karakter olsa bile metin bozulmaz.
    /// </summary>
    public string BaglantiMetni()
    {
        var kurucu = new SqlConnectionStringBuilder
        {
            DataSource = Sunucu,
            InitialCatalog = VeritabaniAdi,
            IntegratedSecurity = WindowsKimligi,
            TrustServerCertificate = SertifikayaGuven,
            ConnectTimeout = 5, // sunucu kapalıysa program en çok 5 saniye beklesin
            ApplicationName = "Bulbi"
        };
        if (!WindowsKimligi)
        {
            kurucu.UserID = KullaniciAdi;
            kurucu.Password = Sifre;
        }
        return kurucu.ConnectionString;
    }
}
