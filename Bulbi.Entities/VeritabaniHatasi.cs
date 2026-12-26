namespace Bulbi.Entities;

/// <summary>
/// Veritabanına ulaşılamadığında fırlatılan hata (sunucu kapalı, ağ yok, ayar yanlış...).
/// IsKuraliHatasi'ndan ayrıdır: orada kullanıcı yanlış bilgi girmiştir, burada bağlantı sorunu vardır.
/// Mesajda sunucu adı ve şifre gibi gizli bilgiler BULUNMAZ.
/// </summary>
public class VeritabaniHatasi : Exception
{
    public VeritabaniHatasi(string mesaj, Exception? sebep = null) : base(mesaj, sebep) { }
}
