using System.Drawing.Drawing2D;
using System.Drawing.Printing;
using Bulbi.BLL;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Yardimcilar;

/// <summary>
/// Bir belgeyi A4 sayfalara çizer. Hem ekrandaki önizleme hem yazıcı aynı çizimi kullanır;
/// önizlemede ne görünüyorsa kâğıtta da o çıkar.
///
/// Çalışma şekli: Belge küçük "bloklara" (başlık, tablo satırı, imza alanı...) bölünür. Her bloğun
/// yüksekliği ölçülür ve sığdığı kadarı sırayla sayfalara dizilir. Ölçü birimi 1/100 inçtir (A4 = 827 x 1169).
/// </summary>
public sealed class BelgeCizici
{
    private const float KenarBosluk = 70, AltBosluk = 75;
    private static readonly Color _koyu = Color.FromArgb(16, 24, 40), _gri = Color.FromArgb(102, 112, 133);
    private static readonly Color _cizgi = Color.FromArgb(228, 231, 236), _vurgu = Color.FromArgb(123, 41, 194);

    /// <summary>Tek parça halinde çizilen bölüm. TabloBasligi doluysa yeni sayfada önce o tekrarlanır.</summary>
    private record Blok(float Yukseklik, Action<Graphics, float> Ciz, Blok? TabloBasligi = null, bool SonrakiyleKal = false);

    private readonly Belge _belge;
    private readonly List<List<Blok>> _sayfalar = [];

    public BelgeCizici(Belge belge)
    {
        _belge = belge;
        Yatay = belge.Tablolar.Any(t => t.Sutunlar.Count > 7); // çok sütunlu tablo yan sayfaya sığar
        // Yazıların ne kadar yer kaplayacağını ölçmek için küçük, görünmeyen bir resim kullanıyoruz.
        using var olcu = new Bitmap(1, 1);
        olcu.SetResolution(100, 100);
        using Graphics g = Graphics.FromImage(olcu);
        Sayfala(BloklariHazirla(g));
    }

    public bool Yatay { get; }
    public int SayfaSayisi => _sayfalar.Count;
    public SizeF SayfaBoyutu => Yatay ? new SizeF(1169, 827) : new SizeF(827, 1169);
    private float Genislik => SayfaBoyutu.Width - 2 * KenarBosluk;

    /// <summary>İstenen sayfayı çizer (ilk sayfa 0).</summary>
    public void SayfaCiz(Graphics g, int sayfa)
    {
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;

        float y = KenarBosluk * 0.8f;
        foreach (Blok blok in _sayfalar[sayfa])
        {
            blok.Ciz(g, y);
            y += blok.Yukseklik;
        }
        using var kucuk = new Font("Segoe UI", 8F);
        Metin(g, $"BULBİ - Kayıp Eşya Yönetim Sistemi  •  {_belge.Tarih:dd.MM.yyyy HH:mm}  •  Sayfa {sayfa + 1} / {SayfaSayisi}", kucuk, _gri,
            new RectangleF(KenarBosluk, SayfaBoyutu.Height - 52, Genislik, 20), StringAlignment.Center);
    }

    /// <summary>Önizleme için sayfayı resme çizer. olcek 1 ise 827 piksel genişliğinde olur.</summary>
    public Bitmap SayfaResmi(int sayfa, float olcek)
    {
        var resim = new Bitmap((int)(SayfaBoyutu.Width * olcek), (int)(SayfaBoyutu.Height * olcek));
        resim.SetResolution(100, 100);
        using Graphics g = Graphics.FromImage(resim);
        g.Clear(Color.White);
        g.ScaleTransform(olcek, olcek);
        SayfaCiz(g, sayfa);
        return resim;
    }

    /// <summary>Yazıcıya gönderilecek belgeyi hazırlar. PrintPage olayı her sayfa için bir kez çalışır.</summary>
    public PrintDocument YaziciBelgesi()
    {
        var cikti = new PrintDocument { DocumentName = _belge.DosyaAdi };
        cikti.DefaultPageSettings.Landscape = Yatay;
        cikti.OriginAtMargins = false;
        int sayfa = 0;
        cikti.BeginPrint += (_, _) => sayfa = 0;
        cikti.PrintPage += (_, e) =>
        {
            // Yazıcının basamadığı kenar payı kadar kaydır, böylece içerik önizlemedeki yerinde çıkar.
            e.Graphics!.TranslateTransform(-e.PageSettings.HardMarginX, -e.PageSettings.HardMarginY);
            SayfaCiz(e.Graphics, sayfa++);
            e.HasMorePages = sayfa < SayfaSayisi;
        };
        return cikti;
    }

    // ------------------------------------------------------------------
    //  SAYFALARA BÖLME
    // ------------------------------------------------------------------

    private void Sayfala(List<Blok> bloklar)
    {
        float sinir = SayfaBoyutu.Height - AltBosluk - KenarBosluk * 0.8f, dolu = 0;
        _sayfalar.Add([]);
        for (int i = 0; i < bloklar.Count; i++)
        {
            Blok blok = bloklar[i];
            // Tablo başlığı sayfanın en altında satırsız kalmasın diye sonraki bloğu da hesaba katıyoruz.
            float gereken = blok.Yukseklik;
            for (int j = i; bloklar[j].SonrakiyleKal && j + 1 < bloklar.Count; j++) gereken += bloklar[j + 1].Yukseklik;

            if (dolu + gereken > sinir && _sayfalar[^1].Count > 0)
            {
                _sayfalar.Add([]);
                dolu = 0;
                if (blok.TabloBasligi is { } baslik)
                {
                    _sayfalar[^1].Add(baslik);
                    dolu += baslik.Yukseklik;
                }
            }
            _sayfalar[^1].Add(blok);
            dolu += blok.Yukseklik;
        }
    }

    private List<Blok> BloklariHazirla(Graphics olcu)
    {
        var bloklar = new List<Blok> { UstBolum() };
        foreach (BelgeTablosu tablo in _belge.Tablolar) TabloBloklari(olcu, tablo, bloklar);
        if (_belge.DipNot.Length > 0)
        {
            float boy;
            using (var font = new Font("Segoe UI", 9F)) boy = olcu.MeasureString(_belge.DipNot, font, (int)Genislik).Height;
            bloklar.Add(new Blok(boy + 24, (g, y) =>
            {
                using var font = new Font("Segoe UI", 9F);
                Metin(g, _belge.DipNot, font, _gri, new RectangleF(KenarBosluk, y + 16, Genislik, boy + 4), sar: true);
            }));
        }
        if (_belge.SolImza != null) bloklar.Add(ImzaBlogu());
        return bloklar;
    }

    private Blok UstBolum() => new(150, (g, y) =>
    {
        using var kurum = new Font("Segoe UI", 14F, FontStyle.Bold);
        using var baslik = new Font("Segoe UI", 16F, FontStyle.Bold);
        using var kucuk = new Font("Segoe UI", 8.5F);
        using var normal = new Font("Segoe UI", 9.5F);
        float x = KenarBosluk;
        using (Bitmap? logo = Fotograflar.Ac(_belge.Logo))
            if (logo != null)
            {
                g.ResimSigdir(logo, new RectangleF(x, y, 80, 60));
                x += 92;
            }
        Metin(g, _belge.KurumAdi, kurum, _koyu, new RectangleF(x, y + 8, Genislik - 92, 28));
        Metin(g, _belge.KurumBilgisi, kucuk, _gri, new RectangleF(x, y + 38, Genislik - 92, 20));

        Metin(g, _belge.Baslik, baslik, _vurgu, new RectangleF(KenarBosluk, y + 72, Genislik, 32));
        Metin(g, $"Belge: {_belge.BelgeNo}   •   Tarih: {_belge.Tarih:dd.MM.yyyy HH:mm}", normal, _gri, new RectangleF(KenarBosluk, y + 106, Genislik, 20));
        using var kalem = new Pen(_vurgu, 1.6f);
        g.DrawLine(kalem, KenarBosluk, y + 132, KenarBosluk + Genislik, y + 132);
    });

    private void TabloBloklari(Graphics olcu, BelgeTablosu tablo, List<Blok> bloklar)
    {
        bloklar.Add(new Blok(34, (g, y) =>
        {
            using var font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
            Metin(g, tablo.Ad, font, _koyu, new RectangleF(KenarBosluk, y + 10, Genislik, 22));
        }, SonrakiyleKal: true));

        double toplam = tablo.Sutunlar.Sum(s => s.Oran);
        float[] enler = tablo.Sutunlar.Select(s => (float)(Genislik * s.Oran / toplam)).ToArray();
        float punto = tablo.Sutunlar.Count > 7 ? 8F : 9.5F;

        Blok? baslik = null;
        if (tablo.BaslikSatiri)
        {
            baslik = SatirBlogu(olcu, tablo.Sutunlar.Select(s => s.Baslik).ToArray(), tablo, enler, punto, true) with { SonrakiyleKal = tablo.Satirlar.Count > 0 };
            bloklar.Add(baslik);
        }
        foreach (object?[] satir in tablo.Satirlar)
            bloklar.Add(SatirBlogu(olcu, satir.Select((d, i) => BelgeTablosu.Yazi(d, tablo.Sutunlar[i].Tur)).ToArray(), tablo, enler, punto, false) with { TabloBasligi = baslik });

        if (tablo.Satirlar.Count == 0)
            bloklar.Add(new Blok(26, (g, y) =>
            {
                using var font = new Font("Segoe UI", 9.5F);
                Metin(g, "Bu bölümde kayıt yok.", font, _gri, new RectangleF(KenarBosluk, y + 4, Genislik, 20));
            }));
    }

    private static Blok SatirBlogu(Graphics olcu, string[] hucreler, BelgeTablosu tablo, float[] enler, float punto, bool baslik)
    {
        float boy;
        using (var font = new Font("Segoe UI", punto, FontStyle.Bold))
            boy = hucreler.Select((h, i) => olcu.MeasureString(h.Length == 0 ? " " : h, font, (int)enler[i] - 8).Height).Max() + 9;

        return new Blok(boy, (g, y) =>
        {
            float x = KenarBosluk;
            if (baslik)
            {
                using var zemin = new SolidBrush(Color.FromArgb(243, 234, 253));
                g.FillRectangle(zemin, x, y, enler.Sum(), boy);
            }
            for (int i = 0; i < hucreler.Length; i++)
            {
                bool etiket = !tablo.BaslikSatiri && i == 0; // "Etiket: Değer" listesinde soldaki yazı gridir
                using var font = new Font("Segoe UI", punto, baslik || (!tablo.BaslikSatiri && i == 1) ? FontStyle.Bold : FontStyle.Regular);
                bool sagda = tablo.Sutunlar[i].Tur is SutunTuru.Sayi or SutunTuru.Yuzde;
                Metin(g, hucreler[i], font, etiket ? _gri : _koyu, new RectangleF(x + 4, y + 4, enler[i] - 8, boy - 4),
                    sagda ? StringAlignment.Far : StringAlignment.Near, sar: true);
                x += enler[i];
            }
            using var kalem = new Pen(_cizgi);
            g.DrawLine(kalem, KenarBosluk, y + boy, KenarBosluk + enler.Sum(), y + boy);
        });
    }

    /// <summary>Kâğıt üzerinde elle imzalanacak iki alan.</summary>
    private Blok ImzaBlogu() => new(150, (g, y) =>
    {
        using var kalin = new Font("Segoe UI", 10F, FontStyle.Bold);
        using var ince = new Font("Segoe UI", 9F);
        string?[] adlar = [_belge.SolImza, _belge.SagImza];
        for (int i = 0; i < 2; i++)
        {
            float x = KenarBosluk + i * Genislik / 2;
            Metin(g, adlar[i] ?? "", kalin, _koyu, new RectangleF(x, y + 34, Genislik / 2, 22), StringAlignment.Center);
            Metin(g, "Ad soyad / imza:  ........................................", ince, _gri, new RectangleF(x, y + 104, Genislik / 2, 20), StringAlignment.Center);
        }
    });

    private static void Metin(Graphics g, string metin, Font font, Color renk, RectangleF alan,
        StringAlignment hizalama = StringAlignment.Near, bool sar = false)
    {
        using var bicim = new StringFormat { Alignment = hizalama, Trimming = StringTrimming.EllipsisCharacter };
        if (!sar) bicim.FormatFlags |= StringFormatFlags.NoWrap;
        using var firca = new SolidBrush(renk);
        g.DrawString(metin, font, firca, alan, bicim);
    }
}
