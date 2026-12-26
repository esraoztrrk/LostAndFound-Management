using Bulbi.BLL;
using Bulbi.UI.Kontroller;

namespace Bulbi.UI.Yardimcilar;

/// <summary>Sol menüdeki sayfalar.</summary>
public enum Sayfa
{
    AnaSayfa,
    Esyalar,
    Kayiplar,
    Eslesmeler,
    Depo,
    Teslimler,
    Raporlar,
    Gecmis,
    Ayarlar
}

/// <summary>
/// Sayfaların ana pencereden isteyebileceği işler. Sayfalar FrmAnaSayfa sınıfını değil bu arayüzü bilir;
/// böylece her sayfa kendi işine bakar, pencere açma işini ana pencere yapar.
/// </summary>
public interface IAnaPencere
{
    Servisler Servisler { get; }

    void SayfayaGit(Sayfa sayfa);

    /// <summary>Eşyalar sayfasını verilen filtreyle açar (istatistik kartları, genel arama).</summary>
    void EsyalariGoster(EsyaFiltresi filtre);

    /// <summary>Teslimler sayfasını verilen tarih aralığıyla açar (rapordaki kart).</summary>
    void TeslimleriGoster(DateTime baslangic, DateTime bitis);

    void DetayAc(int esyaId);
    void TeslimAc(int esyaId);

    /// <summary>id boşsa yeni kayıt, doluysa düzenleme penceresi açar.</summary>
    void EsyaFormuAc(int? esyaId = null);

    void KayipFormuAc(int? bildirimId = null);

    /// <summary>Eşleşmeler sayfasında verilen kayda ait karşılaştırmayı seçer.</summary>
    void EslesmeyiGoster(int? kayipBildirimiId, int? esyaId);

    /// <summary>Belgeyi önizleme, PDF ve yazdırma penceresinde açar.</summary>
    void BelgeAc(Belge belge);

    /// <summary>Ekrandaki bilgileri gizleyip şifre sorar.</summary>
    void Kilitle();

    void Bildir(string metin, ToastTuru tur = ToastTuru.Basari);
}
