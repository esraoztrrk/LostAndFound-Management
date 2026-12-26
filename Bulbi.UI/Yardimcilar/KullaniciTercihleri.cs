using System.Configuration;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Yardimcilar;

/// <summary>
/// Yalnızca görünüm tercihleri: tema, vurgu rengi, animasyon, kart/tablo görünümü.
/// Windows Forms'un kendi kullanıcı ayarlarında saklanır, program kapanınca silinmez.
/// Eşya, teslim ve kişi bilgisi buraya YAZILMAZ.
/// </summary>
public sealed class KullaniciTercihleri : ApplicationSettingsBase
{
    public static KullaniciTercihleri Aktif { get; } = new();

    [UserScopedSetting, DefaultSettingValue("Acik")]
    public TemaSecimi Tema { get => (TemaSecimi)this[nameof(Tema)]; set => this[nameof(Tema)] = value; }

    [UserScopedSetting, DefaultSettingValue("Mor")]
    public string Vurgu { get => (string)this[nameof(Vurgu)]; set => this[nameof(Vurgu)] = value; }

    [UserScopedSetting, DefaultSettingValue("True")]
    public bool Animasyon { get => (bool)this[nameof(Animasyon)]; set => this[nameof(Animasyon)] = value; }

    [UserScopedSetting, DefaultSettingValue("False")]
    public bool KartGorunumu { get => (bool)this[nameof(KartGorunumu)]; set => this[nameof(KartGorunumu)] = value; }

    /// <summary>Tercihleri ekrana yansıtır ve saklar.</summary>
    public void UygulaVeKaydet()
    {
        Uygula();
        Save();
    }

    /// <summary>Açık temadaysa koyuya, koyudaysa açığa geçer.</summary>
    public void TemayiCevir()
    {
        Tema = TemaYoneticisi.KoyuMu ? TemaSecimi.Acik : TemaSecimi.Koyu;
        UygulaVeKaydet();
    }

    /// <summary>Program açılırken çağrılır. Ayar dosyası bozulmuşsa silip varsayılanlarla devam eder.</summary>
    public static void Yukle()
    {
        try
        {
            Aktif.Uygula();
        }
        catch (ConfigurationErrorsException hata)
        {
            string? dosya = hata.Filename ?? (hata.InnerException as ConfigurationErrorsException)?.Filename;
            if (dosya != null && File.Exists(dosya)) File.Delete(dosya);
            Aktif.Reload();
            Aktif.Uygula();
        }
    }

    private void Uygula()
    {
        Bulbi.UI.Tema.Animasyon.Acik = Animasyon;
        TemaYoneticisi.Uygula(Tema, Vurgu);
    }
}
