namespace Bulbi.Entities;

/// <summary>Bildirim merkezinde gösterilen bildirim türleri.</summary>
public enum BildirimTuru
{
    YeniEsya,
    OlasiEslesme,
    Teslim,
    UzunBekleme,
    DepoDoluyor,
    SaklamaSuresiDoldu
}

/// <summary>Üst menüdeki zil simgesine tıklayınca görünen tek bir bildirim.</summary>
public class Bildirim : IKayit
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public BildirimTuru Tur { get; set; }
    public string Baslik { get; set; } = "";
    public string Mesaj { get; set; } = "";
    public bool Okundu { get; set; }

    /// <summary>Tıklanınca açılacak eşya (varsa).</summary>
    public int? EsyaId { get; set; }

    /// <summary>Tıklanınca açılacak kayıp bildirimi (varsa).</summary>
    public int? KayipBildirimiId { get; set; }

    /// <summary>
    /// Bildirimin parmak izi (örnek: "bekleme-7-12"). Aynı anahtar ikinci kez gelirse
    /// yeni bildirim oluşturulmaz, böylece aynı uyarı tekrar tekrar çıkmaz.
    /// </summary>
    public string Anahtar { get; set; } = "";
}
