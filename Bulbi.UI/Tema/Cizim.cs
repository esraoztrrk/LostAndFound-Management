using System.Drawing.Drawing2D;
using System.Drawing.Text;

namespace Bulbi.UI.Tema;

/// <summary>Yuvarlak köşe, gölge, fotoğraf gibi ortak çizim işleri.</summary>
public static class Cizim
{
    /// <summary>
    /// Tasarımda kullanılan pikseli ekranın ölçeğine çevirir. Windows %150 ölçekteyse 20 → 30 olur.
    /// "this Control" sayesinde her kontrolde this.Px(20) diye çağrılabilir.
    /// </summary>
    public static int Px(this Control kontrol, int deger) => kontrol.LogicalToDeviceUnits(deger);

    /// <summary>Çizim kalitesini açar: yumuşak kenar ve net yazı.</summary>
    public static void Kaliteli(this Graphics g)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = TextRenderingHint.ClearTypeGridFit;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;
    }

    /// <summary>Köşeleri yuvarlatılmış dikdörtgen yolu. Kullanan taraf using ile temizlemelidir.</summary>
    public static GraphicsPath YuvarlakYol(RectangleF r, float yaricap)
    {
        var yol = new GraphicsPath();
        float cap = Math.Min(yaricap * 2, Math.Min(r.Width, r.Height));
        if (cap <= 0)
        {
            yol.AddRectangle(r);
            return yol;
        }
        yol.AddArc(r.X, r.Y, cap, cap, 180, 90);
        yol.AddArc(r.Right - cap, r.Y, cap, cap, 270, 90);
        yol.AddArc(r.Right - cap, r.Bottom - cap, cap, cap, 0, 90);
        yol.AddArc(r.X, r.Bottom - cap, cap, cap, 90, 90);
        yol.CloseFigure();
        return yol;
    }

    public static void YuvarlakDoldur(this Graphics g, Color renk, RectangleF alan, float yaricap)
    {
        using GraphicsPath yol = YuvarlakYol(alan, yaricap);
        using var firca = new SolidBrush(renk);
        g.FillPath(firca, yol);
    }

    public static void YuvarlakCerceve(this Graphics g, Color renk, RectangleF alan, float yaricap, float kalinlik = 1)
    {
        using GraphicsPath yol = YuvarlakYol(alan, yaricap);
        using var kalem = new Pen(renk, kalinlik);
        g.DrawPath(kalem, yol);
    }

    /// <summary>Kartların altındaki hafif gölge: giderek soluklaşan üç katman.</summary>
    public static void Golge(this Graphics g, RectangleF alan, float yaricap, float kalinlik)
    {
        int guc = TemaYoneticisi.KoyuMu ? 26 : 9;
        for (int i = 3; i >= 1; i--)
        {
            float buyume = kalinlik * i / 3;
            var katman = new RectangleF(alan.X - buyume / 2, alan.Y + buyume / 2, alan.Width + buyume, alan.Height + buyume / 2);
            g.YuvarlakDoldur(Color.FromArgb(guc, 42, 16, 48), katman, yaricap + buyume / 2);
        }
    }

    /// <summary>Yazıyı alana sığdırır; sığmazsa sonuna üç nokta koyar, taşırmaz.</summary>
    public static void Yaz(this Graphics g, string metin, Font font, Color renk, Rectangle alan,
        TextFormatFlags hizalama = TextFormatFlags.Left | TextFormatFlags.VerticalCenter) =>
        TextRenderer.DrawText(g, metin, font, alan, renk,
            hizalama | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);

    /// <summary>Resmi alanı tamamen kaplayacak şekilde, oranını bozmadan ve köşeleri yuvarlatarak çizer.</summary>
    public static void ResimKapla(this Graphics g, Image resim, RectangleF alan, float yaricap)
    {
        float olcek = Math.Max(alan.Width / resim.Width, alan.Height / resim.Height);
        float w = resim.Width * olcek, h = resim.Height * olcek;
        using GraphicsPath yol = YuvarlakYol(alan, yaricap);
        GraphicsState durum = g.Save();
        g.SetClip(yol, CombineMode.Intersect); // yuvarlak köşelerin dışı çizilmez
        g.DrawImage(resim, alan.X + (alan.Width - w) / 2, alan.Y + (alan.Height - h) / 2, w, h);
        g.Restore(durum);
    }

    /// <summary>Resmi oranını bozmadan alanın içine sığdırır (kırpmaz).</summary>
    public static void ResimSigdir(this Graphics g, Image resim, RectangleF alan)
    {
        float olcek = Math.Min(alan.Width / resim.Width, alan.Height / resim.Height);
        float w = resim.Width * olcek, h = resim.Height * olcek;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.DrawImage(resim, alan.X + (alan.Width - w) / 2, alan.Y + (alan.Height - h) / 2, w, h);
    }

    /// <summary>
    /// Logonun durduğu alanın zeminini boyar: açık liladan koyu lilaya geçiş ve logonun çevresinde ince halkalar.
    /// Logo kutusuz, doğrudan bu zeminin üzerine çizilir.
    /// </summary>
    public static void LogoZemini(this Graphics g, GraphicsPath yol, RectangleF alan, float aci, PointF merkez, float ilkYaricap, float artis)
    {
        using (var gecis = new LinearGradientBrush(alan, LogoRenkleri.AcikLila, LogoRenkleri.Lila, aci)) g.FillPath(gecis, yol);
        GraphicsState durum = g.Save();
        g.SetClip(yol, CombineMode.Intersect);
        for (int i = 0; i < 4; i++)
        {
            float r = ilkYaricap + i * artis;
            using var kalem = new Pen(Color.FromArgb(46 - i * 9, LogoRenkleri.Mor), 1.5f);
            g.DrawEllipse(kalem, merkez.X - r, merkez.Y - r, r * 2, r * 2);
        }
        g.Restore(durum);
    }
}

/// <summary>Logonun kendi renkleri. Logo her iki temada da aynı kaldığı için bunlar temayla değişmez.</summary>
public static class LogoRenkleri
{
    public static readonly Color Mor = Color.FromArgb(123, 41, 194);        // harflerin rengi
    public static readonly Color Erik = Color.FromArgb(59, 3, 54);          // çizginin rengi, lila üzerinde yazı rengi
    public static readonly Color Lila = Color.FromArgb(200, 166, 246);
    public static readonly Color AcikLila = Color.FromArgb(242, 232, 254);
}

/// <summary>Programın içine gömülü logo ve simge.</summary>
public static class Kaynaklar
{
    /// <summary>BULBİ yazısıyla birlikte tam logo.</summary>
    public static Image Logo { get; } = Image.FromStream(Ac("logo.png"));

    /// <summary>Yalnızca büyüteçli ayıcık.</summary>
    public static Image Simge { get; } = Image.FromStream(Ac("simge.png"));

    /// <summary>Pencerelerin ve görev çubuğunun simgesi.</summary>
    public static Icon ProgramSimgesi { get; } = new(Ac("bulbi.ico"));

    // Image.FromStream resmi kullandığı sürece akışın açık kalmasını ister; bu yüzden kapatmıyoruz.
    // Bu üç kaynak program boyunca bir kez yüklenir.
    private static Stream Ac(string dosya) =>
        typeof(Kaynaklar).Assembly.GetManifestResourceStream("Bulbi.UI.Resources." + dosya)
        ?? throw new InvalidOperationException($"{dosya} programın içinde bulunamadı.");
}

/// <summary>Kısa süreli yumuşak hareketler (sayıların artarak gelmesi, bildirimin kayması).</summary>
public static class Animasyon
{
    public static bool Acik { get; set; } = true;

    /// <summary>
    /// "kare" işlevini 0'dan 1'e giden değerlerle ardı ardına çağırır.
    /// Animasyon kapalıysa doğrudan son hali (1) gösterir.
    /// </summary>
    public static void Oynat(Control sahip, int sureMs, Action<float> kare)
    {
        if (!Acik || !sahip.IsHandleCreated)
        {
            kare(1);
            return;
        }
        long baslangic = Environment.TickCount64;
        var zamanlayici = new System.Windows.Forms.Timer { Interval = 15 };
        zamanlayici.Tick += (_, _) =>
        {
            float t = Math.Min(1f, (Environment.TickCount64 - baslangic) / (float)sureMs);
            if (sahip.IsDisposed || t >= 1f) zamanlayici.Dispose(); // iş bitince zamanlayıcıyı temizle
            if (sahip.IsDisposed) return;
            kare(1 - MathF.Pow(1 - t, 3)); // hızlı başlar, yavaşlayarak durur
        };
        kare(0);
        zamanlayici.Start();
    }
}
