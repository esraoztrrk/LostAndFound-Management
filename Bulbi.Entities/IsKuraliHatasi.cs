namespace Bulbi.Entities;

/// <summary>
/// Bir iş kuralı çiğnendiğinde fırlatılan hata (örnek: "Eşya adı boş bırakılamaz").
/// Kendi hata sınıfımızı yazdık, çünkü böylece "kullanıcı yanlış bilgi girdi" durumunu
/// "program bozuldu" durumundan ayırabiliyoruz.
/// </summary>
public class IsKuraliHatasi : Exception
{
    /// <summary>
    /// Hatanın hangi bilgiyle ilgili olduğu (örnek: "Ad"). Form, bu isme bakarak
    /// mesajı doğru kutunun altında gösterir. Belirli bir alanla ilgili değilse null olur.
    /// </summary>
    public string? Alan { get; }

    public IsKuraliHatasi(string mesaj, string? alan = null) : base(mesaj)
    {
        Alan = alan;
    }
}
