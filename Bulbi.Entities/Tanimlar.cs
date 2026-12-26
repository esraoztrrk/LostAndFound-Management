namespace Bulbi.Entities;

/// <summary>Eşya kategorisi (Telefon, Giyim...). Görevli yenisini ekleyebilir.</summary>
public class Kategori : IKayit
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}

/// <summary>Kurumun içindeki bir yer (Kafeterya, Otopark...).</summary>
public class Konum : IKayit
{
    public int Id { get; set; }
    public string Ad { get; set; } = "";
}

/// <summary>Silinen ama geri yüklenebilen eşya. Geri dönüşüm kutusunda durur.</summary>
public class SilinenEsya : IKayit
{
    public int Id { get; set; }
    public required KayipEsya Esya { get; set; }
    public DateTime SilinmeTarihi { get; set; } = DateTime.Now;

    /// <summary>Silinmeden önce durduğu bölme. Geri yüklenirken hâlâ boşsa oraya geri konur.</summary>
    public string? EskiBolmeKodu { get; set; }
}

/// <summary>Görevlinin "bu ikisi aynı eşya değil" dediği eşleşme. Bir daha önerilmez.</summary>
public class ReddedilenEslesme : IKayit
{
    public int Id { get; set; }
    public int KayipBildirimiId { get; set; }
    public int EsyaId { get; set; }
}
