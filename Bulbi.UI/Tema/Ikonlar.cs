using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Runtime.InteropServices;

namespace Bulbi.UI.Tema;

/// <summary>
/// Programda kullanılan ikonlar. Her birinin değeri, ikonlar.ttf içindeki karakterin kodudur.
/// İkonlar resim değil yazı tipi olduğu için her boyutta net görünür ve istenen renkle çizilir.
/// </summary>
public enum Ikon
{
    Yok = 0,
    AnaSayfa = 0xE000,
    Esyalar,
    Kayiplar,
    Eslesme,
    Depo,
    Teslim = 0xE006, // yazı tipinde bir önceki kod kullanılmıyor
    Rapor,
    Gecmis,
    Ayarlar,
    Cikis,
    Zil,
    Ay,
    Gunes,
    Ara,
    Arti,
    Kalem,
    Cop,
    Goz,
    GozKapali,
    Onay,
    OnayDaire,
    Kapat,
    Uyari,
    UyariDaire,
    Bilgi,
    Telefon,
    Bilgisayar,
    Cuzdan,
    Para,
    Mucevher,
    Kimlik,
    Anahtar,
    Canta,
    Giyim,
    Ayakkabi,
    Saat,
    Gozluk,
    Kitap,
    Elektronik,
    Aksesuar,
    Diger,
    Yazici = 0xE02D, // yazı tipinde aradaki üç kod kullanılmıyor
    Pdf,
    Excel,
    Kamera,
    Resim,
    Kilit,
    Kisi,
    KisiDaire,
    GeriYukle,
    Takvim,
    SaatDuvar,
    SaatUyari,
    Izgara,
    Liste,
    OkAsagi,
    OkSag,
    OkSol,
    Tasi,
    Palet,
    Kalkan,
    Yildiz,
    Yenile,
    Filtre,
    FiltreTemizle,
    Kaydet,
    Etiket,
    Kurum,
    Kutu,
    BosKutu,
    Konum,
    Yuzde,
    Buyut,
    Klasor,
    Trend,
    Kronometre,
    Belge,
    Tik,
    Eposta
}

/// <summary>İkonları çizer ve kategoriye uygun ikonu seçer.</summary>
public static class Ikonlar
{
    // Yazı tipi programın içine gömülüdür; bilgisayara kurulması gerekmez.
    private static readonly PrivateFontCollection _koleksiyon = new();
    private static readonly FontFamily _aile = YaziTipiniYukle();

    /// <summary>İkonu verilen karenin tam ortasına çizer.</summary>
    public static void Ciz(Graphics g, Ikon ikon, RectangleF alan, Color renk)
    {
        if (ikon == Ikon.Yok) return;
        float boy = Math.Min(alan.Width, alan.Height);

        using var yol = new GraphicsPath();
        yol.AddString(((char)ikon).ToString(), _aile, (int)FontStyle.Regular, boy, PointF.Empty, StringFormat.GenericTypographic);
        RectangleF cizilen = yol.GetBounds(); // ikonun gerçekte kapladığı yer; onu alanın ortasına taşıyoruz
        using var tasi = new Matrix();
        tasi.Translate(alan.X + (alan.Width - cizilen.Width) / 2 - cizilen.X, alan.Y + (alan.Height - cizilen.Height) / 2 - cizilen.Y);
        yol.Transform(tasi);

        SmoothingMode eski = g.SmoothingMode;
        g.SmoothingMode = SmoothingMode.AntiAlias; // kenarları yumuşatır
        using var firca = new SolidBrush(renk);
        g.FillPath(firca, yol);
        g.SmoothingMode = eski;
    }

    /// <summary>Fotoğrafı olmayan eşyada gösterilecek ikon.</summary>
    public static Ikon Kategoriden(string kategori) => kategori switch
    {
        "Elektronik" => Ikon.Elektronik,
        "Telefon" => Ikon.Telefon,
        "Bilgisayar ve tablet" => Ikon.Bilgisayar,
        "Cüzdan" => Ikon.Cuzdan,
        "Para" => Ikon.Para,
        "Takı ve mücevher" => Ikon.Mucevher,
        "Kimlik ve belgeler" => Ikon.Kimlik,
        "Anahtar" => Ikon.Anahtar,
        "Çanta ve valiz" => Ikon.Canta,
        "Giyim" => Ikon.Giyim,
        "Ayakkabı" => Ikon.Ayakkabi,
        "Saat" => Ikon.Saat,
        "Gözlük" => Ikon.Gozluk,
        "Kitap ve kırtasiye" => Ikon.Kitap,
        "Aksesuar" => Ikon.Aksesuar,
        _ => Ikon.Diger
    };

    private static FontFamily YaziTipiniYukle()
    {
        using Stream akis = typeof(Ikonlar).Assembly.GetManifestResourceStream("Bulbi.UI.Resources.ikonlar.ttf")
            ?? throw new InvalidOperationException("İkon yazı tipi programın içinde bulunamadı.");
        var veri = new byte[akis.Length];
        akis.ReadExactly(veri);

        // Yazı tipi belleği program boyunca kullanılacağı için serbest bırakılmaz (yalnızca 11 KB).
        IntPtr bellek = Marshal.AllocCoTaskMem(veri.Length);
        Marshal.Copy(veri, 0, bellek, veri.Length);
        _koleksiyon.AddMemoryFont(bellek, veri.Length);
        return _koleksiyon.Families[0];
    }
}
