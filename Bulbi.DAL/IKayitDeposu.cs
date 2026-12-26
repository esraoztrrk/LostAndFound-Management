using Bulbi.Entities;

namespace Bulbi.DAL;

/// <summary>
/// Eşya dışındaki kayıtlar (kayıp bildirimi, bölme, kategori, konum, işlem kaydı...) için ortak sözleşme.
///
/// &lt;T&gt; "hangi tür olduğunu sonra söyleyeceğim" demektir (generic). Örneğin
/// IKayitDeposu&lt;Kategori&gt; kategorileri, IKayitDeposu&lt;Konum&gt; konumları saklar.
/// Böylece aynı beş metodu her tür için baştan yazmıyoruz.
/// </summary>
public interface IKayitDeposu<T> where T : class, IKayit
{
    void Ekle(T kayit);
    void Guncelle(T kayit);
    void Sil(int id);
    T? IdIleGetir(int id);
    List<T> TumunuGetir();
}

/// <summary>Kurum ayarları tek bir kayıttan oluştuğu için onun sözleşmesi daha kısadır.</summary>
public interface IAyarDeposu
{
    KurumAyarlari Getir();
    void Kaydet(KurumAyarlari ayarlar);
}
