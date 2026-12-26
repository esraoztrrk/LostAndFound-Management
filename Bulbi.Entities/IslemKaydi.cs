namespace Bulbi.Entities;

/// <summary>İşlem geçmişinde tutulan işlem türleri.</summary>
public enum IslemTuru
{
    EsyaEklendi,
    EsyaDuzenlendi,
    EsyaSilindi,
    EsyaGeriYuklendi,
    TeslimEdildi,
    DepoDegisti,
    EslesmeBulundu,
    BildirimOlusturuldu,
    BildirimDuzenlendi,
    BildirimKapatildi,
    RaporOlusturuldu
}

/// <summary>
/// "Ne zaman, ne yapıldı?" sorusunun cevabı olan tek satırlık kayıt.
/// Kimlik numarası gibi özel bilgiler buraya yazılmaz.
/// </summary>
public class IslemKaydi : IKayit
{
    public int Id { get; set; }
    public DateTime Tarih { get; set; } = DateTime.Now;
    public IslemTuru Tur { get; set; }
    public string Aciklama { get; set; } = "";

    /// <summary>İşlem bir eşyayla ilgiliyse onun numarası. Detay ekranındaki zaman çizelgesi bunu kullanır.</summary>
    public int? EsyaId { get; set; }
}
