namespace Bulbi.Entities;

/// <summary>Ayarlar ekranındaki kurum bilgileri ve kurallar.</summary>
public class KurumAyarlari
{
    public string KurumAdi { get; set; } = "Üniversite Kayıp Eşya Birimi";
    public string Adres { get; set; } = "";
    public string Telefon { get; set; } = "";
    public string GorevliAdi { get; set; } = "Danışma ve Güvenlik Birimi";
    public byte[]? Logo { get; set; }

    /// <summary>Eşya kaç gün saklanır? Süre dolunca eşya SİLİNMEZ, yalnızca uyarı verilir.</summary>
    public int SaklamaSuresiGun { get; set; } = 60;

    /// <summary>İlk bekleme uyarısı kaçıncı günde verilsin?</summary>
    public int IlkUyariGun { get; set; } = 7;

    /// <summary>İkinci bekleme uyarısı kaçıncı günde verilsin?</summary>
    public int IkinciUyariGun { get; set; } = 30;

    /// <summary>Kaç dakika hareketsizlikte ekran kilitlensin? 0 = hiç kilitlenmesin.</summary>
    public int OtomatikKilitDakika { get; set; } = 10;

    /// <summary>Kimlik ve telefon bilgileri listelerde yıldızlı görünsün mü?</summary>
    public bool KisiselBilgileriMaskele { get; set; } = true;

    /// <summary>Ayarların kopyası. Ekranda yapılan değişiklik, kaydedilene kadar asıl ayarları etkilemez.</summary>
    public KurumAyarlari Kopya() => (KurumAyarlari)MemberwiseClone();
}
