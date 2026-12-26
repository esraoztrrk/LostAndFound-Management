namespace Bulbi.Entities;

/// <summary>
/// "Eşyamı kaybettim" diyen kişinin bildirimi.
/// KayipEsya'dan ayrı bir sınıftır: orada elimizdeki eşya, burada aranan eşya anlatılır.
/// </summary>
public class KayipBildirimi : IKayit
{
    public int Id { get; set; }

    /// <summary>Örnek: KYP-2026-0001</summary>
    public string BildirimNo { get; set; } = "";

    public string BildirenAdSoyad { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string Eposta { get; set; } = "";
    public string EsyaAdi { get; set; } = "";
    public string Kategori { get; set; } = "";
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public string Renk { get; set; } = "";
    public string Konum { get; set; } = "";
    public DateTime KaybolmaTarihi { get; set; } = DateTime.Now;
    public string AyirtEdiciOzellikler { get; set; } = "";
    public string Aciklama { get; set; } = "";
    public byte[]? Fotograf { get; set; }
    public DateTime KayitTarihi { get; set; } = DateTime.Now;

    // Bildirimin açık/kapalı bilgisi de dışarıdan doğrudan değiştirilemez, Kapat() kullanılır.
    public bool Kapali { get; private set; }
    public DateTime? KapanmaTarihi { get; private set; }
    public string KapanmaNedeni { get; private set; } = "";

    /// <summary>
    /// Bildirimi kapatır (eşya bulundu ya da arama bırakıldı). Tarih verilmezse şu an kullanılır;
    /// tarihi yalnızca veri katmanı, eski kaydı veritabanından okurken verir.
    /// </summary>
    public void Kapat(string neden, DateTime? tarih = null)
    {
        if (Kapali) throw new IsKuraliHatasi("Bu bildirim zaten kapatılmış.");
        Kapali = true;
        KapanmaTarihi = tarih ?? DateTime.Now;
        KapanmaNedeni = neden;
    }
}
