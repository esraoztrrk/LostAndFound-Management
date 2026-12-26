using System.Security.Cryptography;
using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>
/// Girişi denetler ve o an programı kimin kullandığını bilir.
/// İki hazır hesap vardır: Yönetici ve Görevli. Üye olma ekranı bilerek yoktur.
///
/// Şifre hiçbir yerde düz yazı olarak durmaz. Şifreden PBKDF2 yöntemiyle bir "özet" çıkarılır ve
/// yalnızca özet saklanır. Özetten şifreye geri dönülemez; girişte yazılan şifrenin özeti
/// çıkarılıp saklananla karşılaştırılır.
/// </summary>
public class OturumServisi
{
    private const int TekrarSayisi = 100_000; // işlemi bilerek yavaşlatır, şifre denemeyi zorlaştırır
    private const int OzetUzunlugu = 32;
    private const int EnCokDeneme = 5;

    private readonly IKullaniciDeposu _hesaplar;

    public OturumServisi(IKullaniciDeposu hesaplar) => _hesaplar = hesaplar;

    private int _hataliDeneme;
    private DateTime _beklemeBitisi = DateTime.MinValue;

    /// <summary>Şu an giriş yapmış kullanıcı. Kimse giriş yapmadıysa null.</summary>
    public Kullanici? Aktif { get; private set; }

    public bool YoneticiMi => Aktif?.Rol == KullaniciRolu.Yonetici;

    /// <summary>Bilgiler doğruysa oturumu açar, yanlışsa Türkçe açıklamalı hata verir.</summary>
    public void GirisYap(string kullaniciAdi, string sifre)
    {
        if (string.IsNullOrWhiteSpace(kullaniciAdi)) throw new IsKuraliHatasi("Kullanıcı adını yazın.", "KullaniciAdi");
        if (string.IsNullOrEmpty(sifre)) throw new IsKuraliHatasi("Şifrenizi yazın.", "Sifre");

        // 5 hatalı denemeden sonra 30 saniye beklenir.
        int kalan = (int)Math.Ceiling((_beklemeBitisi - DateTime.Now).TotalSeconds);
        if (kalan > 0) throw new IsKuraliHatasi($"Çok fazla hatalı deneme. {kalan} saniye sonra deneyin.", "Sifre");

        Kullanici? hesap = _hesaplar.AdIleGetir(kullaniciAdi.Trim());
        if (hesap == null || !SifreDogruMu(hesap, sifre))
        {
            if (++_hataliDeneme >= EnCokDeneme)
            {
                _hataliDeneme = 0;
                _beklemeBitisi = DateTime.Now.AddSeconds(30);
            }
            throw new IsKuraliHatasi("Kullanıcı adı veya şifre hatalı.", "Sifre");
        }
        _hataliDeneme = 0;
        Aktif = hesap;
    }

    public void CikisYap() => Aktif = null;

    /// <summary>
    /// Yalnızca yöneticinin yapabileceği işlerin başında çağrılır. Görevli denerse işlem durur.
    /// Denetim iş katmanında olduğu için ekrandaki bir düğme yanlışlıkla açık kalsa bile kural bozulmaz.
    /// </summary>
    public void YoneticiOlmali(string islem)
    {
        if (!YoneticiMi) throw new IsKuraliHatasi($"{islem} için yönetici hesabıyla giriş yapılmalıdır.");
    }

    /// <summary>Giriş yapan kişinin şifresini değiştirir. Demo modunda program kapanınca demo şifresine döner.</summary>
    public void SifreDegistir(string eskiSifre, string yeniSifre, string yeniSifreTekrar)
    {
        Kullanici hesap = Aktif ?? throw new IsKuraliHatasi("Önce giriş yapmalısınız.");
        if (!SifreDogruMu(hesap, eskiSifre)) throw new IsKuraliHatasi("Mevcut şifre hatalı.", "EskiSifre");
        if (yeniSifre.Length < 8 || !yeniSifre.Any(char.IsLetter) || !yeniSifre.Any(char.IsDigit))
            throw new IsKuraliHatasi("En az 8 karakter olmalı, harf ve rakam içermelidir.", "YeniSifre");
        if (yeniSifre != yeniSifreTekrar) throw new IsKuraliHatasi("Yeni şifreler birbirini tutmuyor.", "YeniSifreTekrar");

        hesap.Tuz = RandomNumberGenerator.GetBytes(16);
        hesap.SifreOzeti = OzetCikar(yeniSifre, hesap.Tuz);
        _hesaplar.Guncelle(hesap);
    }

    // FixedTimeEquals: iki özeti her zaman aynı sürede karşılaştırır, süreden ipucu verilmez.
    private static bool SifreDogruMu(Kullanici hesap, string sifre) =>
        CryptographicOperations.FixedTimeEquals(OzetCikar(sifre, hesap.Tuz), hesap.SifreOzeti);

    private static byte[] OzetCikar(string sifre, byte[] tuz) =>
        Rfc2898DeriveBytes.Pbkdf2(sifre, tuz, TekrarSayisi, HashAlgorithmName.SHA256, OzetUzunlugu);
}
