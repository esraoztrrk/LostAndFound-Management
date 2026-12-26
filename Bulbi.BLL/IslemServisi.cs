using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>
/// İşlem geçmişini tutar ve "veri değişti" haberini yayar.
/// Ana ekran bu habere abone olur; yeni eşya eklenince sayılar kendiliğinden yenilenir.
/// </summary>
public class IslemServisi
{
    private readonly IKayitDeposu<IslemKaydi> _depo;

    public IslemServisi(IKayitDeposu<IslemKaydi> depo) => _depo = depo;

    /// <summary>event = "bir şey olunca bana haber ver" listesi. Arayüz buraya abone olur.</summary>
    public event Action? VeriDegisti;

    public void Kaydet(IslemTuru tur, string aciklama, int? esyaId = null)
    {
        _depo.Ekle(new IslemKaydi { Tur = tur, Aciklama = aciklama, EsyaId = esyaId });
        DegisiklikBildir();
    }

    /// <summary>Geçmişe yazmaya değmeyen ama ekranı etkileyen değişikliklerde kullanılır.</summary>
    public void DegisiklikBildir() => VeriDegisti?.Invoke(); // ?. : abone yoksa hiçbir şey yapma

    /// <summary>En yeni işlem en üstte olacak şekilde bütün geçmiş.</summary>
    public List<IslemKaydi> TumunuGetir() =>
        _depo.TumunuGetir().OrderByDescending(k => k.Tarih).ThenByDescending(k => k.Id).ToList();

    /// <summary>Tek bir eşyanın geçmişi, eskiden yeniye (zaman çizelgesi için).</summary>
    public List<IslemKaydi> EsyaninGecmisi(int esyaId) =>
        _depo.TumunuGetir().Where(k => k.EsyaId == esyaId).OrderBy(k => k.Tarih).ThenBy(k => k.Id).ToList();
}
