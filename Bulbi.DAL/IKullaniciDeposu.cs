using Bulbi.Entities;

namespace Bulbi.DAL;

/// <summary>Giriş yapabilen hesapların deposu. Yeni hesap açma ekranı olmadığı için sözleşme kısadır.</summary>
public interface IKullaniciDeposu
{
    /// <summary>Hesabı kullanıcı adıyla bulur (büyük/küçük harf fark etmez). Yoksa null döner.</summary>
    Kullanici? AdIleGetir(string kullaniciAdi);

    /// <summary>Şifre değişince yeni özeti saklar.</summary>
    void Guncelle(Kullanici kullanici);
}

/// <summary>
/// İki demo hesabı bellekte tutar: admin (Yönetici) ve gorevli (Görevli).
/// Şifrelerin kendisi değil, özetleri yazılıdır (nasıl çıkarıldığı: OturumServisi).
/// </summary>
public class SahteKullaniciDeposu : IKullaniciDeposu
{
    // Tuz (salt): aynı şifrelerin bile farklı özet vermesini sağlayan rastgele veri.
    private readonly List<Kullanici> _hesaplar =
    [
        new()
        {
            KullaniciAdi = "admin", Rol = KullaniciRolu.Yonetici,
            Tuz = Convert.FromBase64String("RN2dvjeHb9cERnXere2esA=="),
            SifreOzeti = Convert.FromBase64String("xU6i28mhemIppuQOwHDP+6YJNYnMmeEuUYQ4behrN3g=")
        },
        new()
        {
            KullaniciAdi = "gorevli", Rol = KullaniciRolu.Gorevli,
            Tuz = Convert.FromBase64String("iYvOZsABqtGLsNR7bQxwGQ=="),
            SifreOzeti = Convert.FromBase64String("IVIT83PW9Bd7Ehcz4Hc9zVqDgIxcBzWJHxq1dvdPivc=")
        }
    ];

    public Kullanici? AdIleGetir(string kullaniciAdi) => _hesaplar.FirstOrDefault(h =>
        string.Equals(h.KullaniciAdi, kullaniciAdi, StringComparison.OrdinalIgnoreCase));

    // Hesap nesnesi zaten listedeki nesnenin kendisi olduğu için ek bir iş gerekmez.
    public void Guncelle(Kullanici kullanici)
    {
        if (!_hesaplar.Contains(kullanici)) throw new IsKuraliHatasi("Kullanıcı bulunamadı.");
    }
}
