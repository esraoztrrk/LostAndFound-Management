using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>
/// Ana penceredeki bütün sayfaların ortak ana sınıfı.
/// Ana pencere sayfaları bu türden tanır ve Yenile(), Yazdir() gibi metotları çağırır; hangi sayfa
/// açıksa onun kendi yazdığı (override) hali çalışır. Bu, arayüzdeki çok biçimlilik örneğimizdir.
/// </summary>
public class SayfaTabani : UserControl, ITemali
{
    /// <summary>Visual Studio tasarım ekranı parametresiz kurucuya ihtiyaç duyar.</summary>
    public SayfaTabani()
    {
        DoubleBuffered = true;
        Dock = DockStyle.Fill;
        BackColor = TemaYoneticisi.Renk.ArkaPlan;
    }

    public SayfaTabani(IAnaPencere ana) : this() => Ana = ana;

    protected IAnaPencere Ana { get; } = null!;
    protected Servisler S => Ana.Servisler;

    /// <summary>Üst çubukta yazacak başlık.</summary>
    public virtual string Baslik => "";

    /// <summary>Sayfanın çevresindeki boşluk. Kartları kendi boşluğunu taşıyan sayfalar bunu değiştirir.</summary>
    public virtual Padding KenarBoslugu => new(24, 20, 24, 20);

    /// <summary>Sayfanın açılan pencerelere sahip olarak göstereceği form.</summary>
    protected Form Pencere => FindForm()!;

    /// <summary>Verileri servislerden yeniden okuyup ekrana yazar.</summary>
    public virtual void Yenile() { }

    /// <summary>Ctrl+F. Sayfanın kendi arama kutusu varsa odaklanıp true döner.</summary>
    public virtual bool AramayaOdaklan() => false;

    /// <summary>Ctrl+S. Kaydedecek bir şeyi olan sayfa true döner.</summary>
    public virtual bool Kaydet() => false;

    /// <summary>Ctrl+P. Yazdırılacak bir şeyi olan sayfa true döner.</summary>
    public virtual bool Yazdir() => false;

    /// <summary>Ctrl+E. Excel'e aktarabilen sayfa true döner.</summary>
    public virtual bool ExceleAktar() => false;

    public virtual void TemaUygula() => BackColor = TemaYoneticisi.Renk.ArkaPlan;

    /// <summary>İşlemi yapar; iş kuralı ya da veritabanı hatası çıkarsa sebebini küçük bildirimle gösterir.</summary>
    protected bool Dene(Action islem)
    {
        try
        {
            islem();
            return true;
        }
        catch (Exception hata) when (hata is IsKuraliHatasi or VeritabaniHatasi)
        {
            Ana.Bildir(hata.Message, ToastTuru.Hata);
            return false;
        }
    }
}
