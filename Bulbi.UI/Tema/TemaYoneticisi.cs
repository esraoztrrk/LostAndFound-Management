using System.Runtime.InteropServices;
using Microsoft.Win32;

namespace Bulbi.UI.Tema;

/// <summary>Ayarlar ekranındaki tema seçenekleri.</summary>
public enum TemaSecimi
{
    Acik,
    Koyu,
    Sistem
}

/// <summary>Bir temanın bütün renkleri. Ekranlar rengi buradan ister, kendileri renk uydurmaz.</summary>
public record TemaRenkleri(
    Color ArkaPlan, Color Kart, Color Menu, Color Metin, Color IkincilMetin, Color Cerceve,
    Color Vurgu, Color VurguKoyu, Color Basari, Color Uyari, Color Hata, Color Alan);

/// <summary>Teması değişince renklerini yenilemesi gereken kontrollerin sözleşmesi.</summary>
public interface ITemali
{
    void TemaUygula();
}

/// <summary>
/// Renklerin tek yönetim yeri. Tema değişince açık olan bütün pencereler buradan haber alır.
/// </summary>
public static class TemaYoneticisi
{
    // Bütün tonlar logodan geliyor: morlar harflerden, lilalar ayıcıktan, koyu erik rengi logonun çerçevesinden.
    private static readonly TemaRenkleri _acik = new(
        ArkaPlan: Renkten("#F8F4FE"), Kart: Color.White, Menu: Renkten("#E6D6FB"),
        Metin: Renkten("#2A1030"), IkincilMetin: Renkten("#6E6079"), Cerceve: Renkten("#E6DCF2"),
        Vurgu: Renkten("#7B29C2"), VurguKoyu: Renkten("#6A23A7"),
        Basari: Renkten("#16A34A"), Uyari: Renkten("#F59E0B"), Hata: Renkten("#DC2626"), Alan: Color.White);

    private static readonly TemaRenkleri _koyu = new(
        ArkaPlan: Renkten("#181021"), Kart: Renkten("#251A33"), Menu: Renkten("#B99AE6"),
        Metin: Renkten("#FAF6FE"), IkincilMetin: Renkten("#B0A2C2"), Cerceve: Renkten("#40324F"),
        Vurgu: Renkten("#C08BFF"), VurguKoyu: Renkten("#A578DB"),
        Basari: Renkten("#22C55E"), Uyari: Renkten("#FBBF24"), Hata: Renkten("#F87171"), Alan: Renkten("#1E152A"));

    /// <summary>Ayarlardan seçilebilen vurgu renkleri (ad, açık tema tonu, koyu tema tonu). İlki logonun moru.</summary>
    public static readonly (string Ad, Color Acik, Color Koyu)[] VurguSecenekleri =
    [
        ("Mor", Renkten("#7B29C2"), Renkten("#C08BFF")),
        ("İndigo", Renkten("#4F46E5"), Renkten("#818CF8")),
        ("Mavi", Renkten("#2563EB"), Renkten("#60A5FA")),
        ("Turkuaz", Renkten("#0D9488"), Renkten("#2DD4BF")),
        ("Pembe", Renkten("#DB2777"), Renkten("#F472B6"))
    ];

    /// <summary>Menüde seçili satırın rengi. Menü iki temada da lila olduğu için hep koyu ton kullanılır.</summary>
    public static Color MenuVurgu { get; private set; } = _acik.Vurgu;

    public static TemaRenkleri Renk { get; private set; } = _acik;
    public static bool KoyuMu { get; private set; }

    /// <summary>Tema değişince tetiklenir; açık pencereler buraya abone olur.</summary>
    public static event Action? TemaDegisti;

    /// <summary>Seçilen temayı ve vurgu rengini etkinleştirir.</summary>
    public static void Uygula(TemaSecimi secim, string vurguAdi)
    {
        KoyuMu = secim == TemaSecimi.Koyu || (secim == TemaSecimi.Sistem && SistemKoyuMu());
        var vurgu = VurguSecenekleri.FirstOrDefault(v => v.Ad == vurguAdi, VurguSecenekleri[0]);
        TemaRenkleri temel = KoyuMu ? _koyu : _acik;
        Color ton = KoyuMu ? vurgu.Koyu : vurgu.Acik;
        MenuVurgu = vurgu.Acik;

        // "with": kaydın kopyasını alır, yalnızca yazılan alanları değiştirir.
        Renk = temel with { Vurgu = ton, VurguKoyu = Karistir(ton, Color.Black, 0.14) };
        TemaDegisti?.Invoke();
    }

    /// <summary>
    /// Bir kontrolü ve içindekilerin hepsini gezip renklerini yeniler.
    /// Metot kendini çağırır (özyineleme), böylece en içteki kontrole kadar ulaşır.
    /// </summary>
    public static void Boya(Control kok)
    {
        if (kok is ITemali temali) temali.TemaUygula();
        foreach (Control cocuk in kok.Controls) Boya(cocuk);
        kok.Invalidate();
    }

    /// <summary>İki rengi karıştırır. oran 0 ise ilk renk, 1 ise ikinci renk çıkar.</summary>
    public static Color Karistir(Color a, Color b, double oran) => Color.FromArgb(
        (int)(a.R + (b.R - a.R) * oran), (int)(a.G + (b.G - a.G) * oran), (int)(a.B + (b.B - a.B) * oran));

    /// <summary>Bir rengin kart üzerinde duran çok açık tonu (ikon ve etiket zeminleri için).</summary>
    public static Color Soluk(Color renk) => Karistir(Renk.Kart, renk, KoyuMu ? 0.22 : 0.11);

    /// <summary>Vurgu rengi zemininin üzerine yazılacak yazı rengi.</summary>
    public static Color VurguUstuMetin => KoyuMu ? Renkten("#1E0A2A") : Color.White;

    /// <summary>Pencere başlık çubuğunu ve kaydırma çubuklarını temaya uydurur.</summary>
    public static void PencereyiBoya(Form form)
    {
        if (!form.IsHandleCreated) return;
        int koyu = KoyuMu ? 1 : 0;
        // 20 numaralı özellik: koyu başlık çubuğu. Eski Windows sürümleri tanımazsa hata kodu döner, zararı yoktur.
        _ = DwmSetWindowAttribute(form.Handle, 20, ref koyu, sizeof(int));
        int baslik = ColorTranslator.ToWin32(Renk.Kart);
        _ = DwmSetWindowAttribute(form.Handle, 35, ref baslik, sizeof(int)); // 35: başlık rengi (Windows 11)
    }

    /// <summary>Kaydırma çubuğu olan kontrole koyu ya da açık görünüm verir.</summary>
    public static void KaydirmaCubugunuBoya(Control kontrol)
    {
        if (kontrol.IsHandleCreated) _ = SetWindowTheme(kontrol.Handle, KoyuMu ? "DarkMode_Explorer" : "Explorer", null);
    }

    /// <summary>Windows ayarlarında "koyu uygulama modu" açık mı?</summary>
    private static bool SistemKoyuMu() =>
        Registry.GetValue(@"HKEY_CURRENT_USER\Software\Microsoft\Windows\CurrentVersion\Themes\Personalize", "AppsUseLightTheme", 1) is 0;

    private static Color Renkten(string html) => ColorTranslator.FromHtml(html);

    // Windows'un kendi işlevleri. .NET'te karşılığı olmadığı için doğrudan çağrılıyor.
    [DllImport("dwmapi.dll")]
    private static extern int DwmSetWindowAttribute(IntPtr pencere, int ozellik, ref int deger, int boyut);

    [DllImport("uxtheme.dll", CharSet = CharSet.Unicode)]
    private static extern int SetWindowTheme(IntPtr pencere, string? uygulama, string? liste);
}
