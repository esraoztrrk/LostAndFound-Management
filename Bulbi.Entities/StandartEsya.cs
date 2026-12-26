namespace Bulbi.Entities;

/// <summary>
/// Şemsiye, defter, su matarası, mont gibi günlük kullanım eşyaları.
/// Ortak bilgileri KayipEsya sınıfından miras alır.
/// </summary>
public class StandartEsya : KayipEsya
{
    public StandartEsya(string ad) : base(ad) { }

    public override string TurAdi => "Standart Eşya";

    public override bool KimlikNoZorunlu => false;

    /// <summary>
    /// Standart eşyada numara istenmez, bu yüzden burada ek bir kural yoktur.
    /// Ad soyad denetimi zaten ana sınıftaki TeslimEt() içinde yapılıyor.
    /// </summary>
    protected override void TeslimDogrula(string? kimlikNumarasi)
    {
        // Bilerek boş: standart eşyayı teslim almak için ad soyad yeterlidir.
    }
}
