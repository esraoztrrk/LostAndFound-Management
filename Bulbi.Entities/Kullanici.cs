namespace Bulbi.Entities;

/// <summary>Programı kullanacak iki kişi türü.</summary>
public enum KullaniciRolu
{
    /// <summary>Danışma / güvenlik görevlisi: eşya kaydeder, arar, teslim eder.</summary>
    Gorevli,

    /// <summary>Yönetici: görevlinin yaptıklarına ek olarak kayıt siler, ayarları ve tanımları değiştirir.</summary>
    Yonetici
}

/// <summary>Giriş yapabilen hesap. Şifrenin kendisi değil, yalnızca özeti saklanır.</summary>
public class Kullanici
{
    public required string KullaniciAdi { get; init; }
    public required KullaniciRolu Rol { get; init; }
    public required byte[] Tuz { get; set; }
    public required byte[] SifreOzeti { get; set; }

    public string RolAdi => Rol == KullaniciRolu.Yonetici ? "Yönetici" : "Görevli";
}
