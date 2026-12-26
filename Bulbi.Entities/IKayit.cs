namespace Bulbi.Entities;

/// <summary>
/// Numarası (Id) olan her kayıt türünün uyduğu ortak sözleşme.
/// Bu sayede kayıp bildirimi, kategori, konum gibi türler için tek bir ortak depo sınıfı yetiyor.
/// </summary>
public interface IKayit
{
    int Id { get; set; }
}
