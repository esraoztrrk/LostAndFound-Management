namespace Bulbi.Entities;

/// <summary>
/// Bir dolabın içindeki tek bir bölme (örnek: A dolabının 3. bölmesi = A03).
///
/// "Dolu mu?" bilgisi burada SAKLANMAZ. Hangi eşyanın nerede durduğunu eşyanın kendi
/// BolmeKodu bilgisi söyler. Aynı bilgi iki yerde tutulsaydı, biri güncellenip diğeri
/// unutulduğunda çelişki çıkardı.
/// </summary>
public class DepoBolmesi : IKayit
{
    public int Id { get; set; }

    /// <summary>Dolabın harfi veya adı (örnek: A).</summary>
    public string Dolap { get; set; } = "";

    /// <summary>Bölmenin dolap içindeki sırası (1, 2, 3...).</summary>
    public int No { get; set; }

    /// <summary>Dolap + iki haneli sıra. D2 biçimi 3'ü "03" yapar.</summary>
    public string Kod => $"{Dolap}{No:D2}";
}
