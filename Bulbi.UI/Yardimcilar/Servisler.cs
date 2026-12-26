using Bulbi.BLL;
using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.UI.Yardimcilar;

/// <summary>
/// Programın bütün servislerini bir arada taşıyan kutu. Formlara tek tek on servis vermek yerine
/// bu kutuyu veriyoruz.
///
/// Hangi deponun kullanılacağı YALNIZCA burada seçilir (DemoModu ya da SqlModu). Formlar ve servisler
/// seçimi bilmez, çünkü hepsi arayüzlerle (IEsyaDeposu, IKayitDeposu) konuşur.
/// </summary>
public class Servisler
{
    public required OturumServisi Oturum { get; init; }
    public required IslemServisi Islemler { get; init; }
    public required DepoServisi Depo { get; init; }
    public required BildirimServisi Bildirimler { get; init; }
    public required EsyaServisi Esyalar { get; init; }
    public required KayipBildirimiServisi Kayiplar { get; init; }
    public required EslestirmeServisi Eslestirme { get; init; }
    public required TanimServisi Tanimlar { get; init; }
    public required IstatistikServisi Istatistik { get; init; }
    public required BelgeServisi Belgeler { get; init; }
    public RenkServisi Renkler { get; } = new();
    public PdfServisi Pdf { get; } = new();
    public ExcelServisi Excel { get; } = new();

    /// <summary>true ise veriler SQL Server'da, false ise bellekteki static List'lerde durur.</summary>
    public bool SqlKullaniliyor { get; private init; }

    /// <summary>Teslim tutanağına yazılacak görevli bilgisi. Örnek: Danışma Birimi (Görevli)</summary>
    public string GorevliMetni => $"{Tanimlar.AyarlariGetir().GorevliAdi} ({Oturum.Aktif?.RolAdi})";

    /// <summary>Kimlik ve telefonu, ayar açıksa yıldızlı gösterir.</summary>
    public string Maskele(string? numara) =>
        Tanimlar.AyarlariGetir().KisiselBilgileriMaskele ? MetinYardimcisi.Maskele(numara) : numara ?? "";

    /// <summary>Verileri bellekte tutan sahte depolarla kurar ve örnek kayıtları yükler.</summary>
    public static Servisler DemoModu()
    {
        IEsyaDeposu esyalar = new SahteEsyaDeposu();
        IKayitDeposu<KayipBildirimi> kayiplar = new SahteKayitDeposu<KayipBildirimi>();
        IKayitDeposu<DepoBolmesi> bolmeler = new SahteKayitDeposu<DepoBolmesi>();
        IKayitDeposu<Kategori> kategoriler = new SahteKayitDeposu<Kategori>();
        IKayitDeposu<Konum> konumlar = new SahteKayitDeposu<Konum>();
        IKayitDeposu<IslemKaydi> islemler = new SahteKayitDeposu<IslemKaydi>();

        new DemoVerisi(esyalar, kayiplar, bolmeler, kategoriler, konumlar, islemler).Yukle();

        return Kur(false, esyalar, kayiplar, bolmeler, kategoriler, konumlar, islemler,
            new SahteKayitDeposu<Bildirim>(), new SahteKayitDeposu<SilinenEsya>(), new SahteKayitDeposu<ReddedilenEslesme>(),
            new SahteAyarDeposu(), new SahteKullaniciDeposu());
    }

    /// <summary>Aynı servisleri bu kez SQL Server depolarıyla kurar. Değişen tek yer burasıdır.</summary>
    public static Servisler SqlModu(string baglantiMetni)
    {
        var veritabani = new SqlVeritabani(baglantiMetni);
        veritabani.HazirligiDenetle(); // sunucu kapalıysa ya da tablolar yoksa giriş ekranından önce anlaşılsın
        var esyalar = new SqlEsyaDeposu(veritabani);
        return Kur(true, esyalar, new SqlKayipBildirimiDeposu(veritabani), new SqlBolmeDeposu(veritabani),
            new SqlKategoriDeposu(veritabani), new SqlKonumDeposu(veritabani), new SqlIslemDeposu(veritabani),
            new SqlBildirimDeposu(veritabani), new SqlSilinenEsyaDeposu(veritabani, esyalar), new SqlRedDeposu(veritabani),
            new SqlAyarDeposu(veritabani), new SqlKullaniciDeposu(veritabani));
    }

    /// <summary>
    /// Servisleri birbirine bağlar (Dependency Injection). Her servis ihtiyacı olanı kurucusundan alır.
    /// Parametreler arayüz türünde olduğu için sahte ve SQL depoları aynı kapıdan girer.
    /// </summary>
    private static Servisler Kur(bool sql,
        IEsyaDeposu esyalar, IKayitDeposu<KayipBildirimi> kayiplar, IKayitDeposu<DepoBolmesi> bolmeler,
        IKayitDeposu<Kategori> kategoriler, IKayitDeposu<Konum> konumlar, IKayitDeposu<IslemKaydi> islemDeposu,
        IKayitDeposu<Bildirim> bildirimDeposu, IKayitDeposu<SilinenEsya> silinenler, IKayitDeposu<ReddedilenEslesme> redler,
        IAyarDeposu ayarlar, IKullaniciDeposu kullanicilar)
    {
        var oturum = new OturumServisi(kullanicilar);
        var islemler = new IslemServisi(islemDeposu);
        var depo = new DepoServisi(esyalar, bolmeler, islemler, oturum);
        var bildirimler = new BildirimServisi(bildirimDeposu, esyalar, ayarlar, depo);
        var tanimlar = new TanimServisi(kategoriler, konumlar, kayiplar, esyalar, ayarlar, islemler, oturum);

        return new Servisler
        {
            SqlKullaniliyor = sql,
            Oturum = oturum,
            Islemler = islemler,
            Depo = depo,
            Bildirimler = bildirimler,
            Tanimlar = tanimlar,
            Esyalar = new EsyaServisi(esyalar, silinenler, depo, bildirimler, islemler, oturum),
            Kayiplar = new KayipBildirimiServisi(kayiplar, islemler),
            Eslestirme = new EslestirmeServisi(esyalar, kayiplar, redler, bildirimler, islemler),
            Istatistik = new IstatistikServisi(esyalar, depo, ayarlar),
            Belgeler = new BelgeServisi(tanimlar, islemler)
        };
    }
}
