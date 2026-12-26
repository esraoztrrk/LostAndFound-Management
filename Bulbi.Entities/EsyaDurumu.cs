namespace Bulbi.Entities;

/// <summary>
/// Bir eşyanın bulunabileceği iki durum.
/// enum = önceden belirlenmiş seçenekler listesi demektir; yanlış yazım ihtimalini ortadan kaldırır.
/// </summary>
public enum EsyaDurumu
{
    /// <summary>Eşya bulundu, sahibini bekliyor.</summary>
    Bulundu,

    /// <summary>Eşya sahibine teslim edildi.</summary>
    TeslimEdildi
}
