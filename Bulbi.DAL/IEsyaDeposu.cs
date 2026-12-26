using Bulbi.Entities;

namespace Bulbi.DAL;

/// <summary>
/// SOYUTLAMA (abstraction): Eşya deposunun NE yapabildiğini söyler, NASIL yaptığını söylemez.
///
/// interface bir sözleşmedir. İş katmanı yalnızca bu sözleşmeyi tanır; verinin bir listede mi
/// yoksa SQL Server'da mı durduğunu bilmez. SQL Server geldiğinde SqlEsyaDeposu adında yeni bir
/// sınıf aynı sözleşmeyi uygular ve programın geri kalanı değişmeden çalışır.
/// </summary>
public interface IEsyaDeposu
{
    void Ekle(KayipEsya esya);
    void Guncelle(KayipEsya esya);
    void Sil(int id);

    /// <summary>Eşyayı bulamazsa null döner; soru işareti (?) bunu anlatır.</summary>
    KayipEsya? IdIleGetir(int id);

    List<KayipEsya> TumunuGetir();
}
