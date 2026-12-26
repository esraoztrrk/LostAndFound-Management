using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Fonts;

namespace Bulbi.BLL;

/// <summary>Belge içeriğini A4 boyutunda PDF dosyasına çevirir.</summary>
public class PdfServisi
{
    private static readonly Color _koyu = new(16, 24, 40);
    private static readonly Color _gri = new(102, 112, 133);
    private static readonly Color _cizgi = new(228, 231, 236);
    private static readonly Color _vurgu = new(123, 41, 194);
    private static readonly Color _acikVurgu = new(243, 234, 253);

    /// <summary>static kurucu: sınıf ilk kez kullanılırken bir defa çalışır, yazı tiplerini tanıtır.</summary>
    static PdfServisi()
    {
        GlobalFontSettings.FontResolver ??= new YaziTipiBulucu();
    }

    /// <summary>PDF'i bellekte üretir. Dosyaya yazma işini çağıran taraf yapar.</summary>
    public byte[] Olustur(Belge belge)
    {
        var pdf = new Document();
        pdf.Info.Title = belge.Baslik;
        pdf.Info.Author = belge.KurumAdi;
        Style normal = pdf.Styles[StyleNames.Normal]!;
        normal.Font.Name = YaziTipiBulucu.AileAdi;
        normal.Font.Size = 9.5;
        normal.Font.Color = _koyu;

        // Çok sütunlu tablolar yan sayfaya sığar.
        bool yatay = belge.Tablolar.Any(t => t.Sutunlar.Count > 7);
        Section sayfa = pdf.AddSection();
        sayfa.PageSetup.PageFormat = PageFormat.A4;
        sayfa.PageSetup.Orientation = yatay ? Orientation.Landscape : Orientation.Portrait;
        sayfa.PageSetup.LeftMargin = sayfa.PageSetup.RightMargin = Unit.FromCentimeter(2);
        sayfa.PageSetup.TopMargin = Unit.FromCentimeter(1.6);
        sayfa.PageSetup.BottomMargin = Unit.FromCentimeter(1.8);
        double genislik = yatay ? 25.7 : 17; // kenar boşlukları çıkınca kalan santimetre

        UstBolum(sayfa, belge);
        foreach (BelgeTablosu tablo in belge.Tablolar) TabloEkle(sayfa, tablo, genislik);

        if (belge.DipNot.Length > 0)
        {
            Paragraph not = sayfa.AddParagraph(belge.DipNot);
            not.Format.SpaceBefore = "0.5cm";
            not.Format.Font.Color = _gri;
            not.Format.Font.Size = 9;
        }
        if (belge.SolImza != null) ImzaAlani(sayfa, belge, genislik);

        // Sayfa altı: kurum adı ve sayfa numarası.
        Paragraph alt = sayfa.Footers.Primary.AddParagraph();
        alt.Format.Alignment = ParagraphAlignment.Center;
        alt.Format.Font.Size = 8;
        alt.Format.Font.Color = _gri;
        alt.AddText($"BULBİ - Kayıp Eşya Yönetim Sistemi  •  {DateTime.Now:dd.MM.yyyy HH:mm}  •  Sayfa ");
        alt.AddPageField();
        alt.AddText(" / ");
        alt.AddNumPagesField();

        var cizici = new PdfDocumentRenderer { Document = pdf };
        cizici.RenderDocument();
        using var bellek = new MemoryStream();
        cizici.PdfDocument.Save(bellek, closeStream: false);
        return bellek.ToArray();
    }

    /// <summary>En üstte kurumun logosu ve adı, altında belge başlığı.</summary>
    private static void UstBolum(Section sayfa, Belge belge)
    {
        if (belge.Logo != null)
        {
            var logo = sayfa.AddParagraph().AddImage(ResimVerisi(belge.Logo));
            logo.Height = "1.4cm";
            logo.LockAspectRatio = true;
        }
        Paragraph kurum = sayfa.AddParagraph(belge.KurumAdi);
        kurum.Format.Font.Size = 14;
        kurum.Format.Font.Bold = true;
        if (belge.KurumBilgisi.Length > 0)
        {
            Paragraph bilgi = sayfa.AddParagraph(belge.KurumBilgisi);
            bilgi.Format.Font.Size = 8.5;
            bilgi.Format.Font.Color = _gri;
        }

        Paragraph baslik = sayfa.AddParagraph(belge.Baslik);
        baslik.Format.SpaceBefore = "0.5cm";
        baslik.Format.Font.Size = 16;
        baslik.Format.Font.Bold = true;
        baslik.Format.Font.Color = _vurgu;

        Paragraph no = sayfa.AddParagraph($"Belge: {belge.BelgeNo}   •   Tarih: {belge.Tarih:dd.MM.yyyy HH:mm}");
        no.Format.Font.Color = _gri;
        no.Format.SpaceAfter = "0.2cm";
        no.Format.Borders.Bottom = new Border { Color = _vurgu, Width = 1.2 };
        no.Format.Borders.DistanceFromBottom = "0.15cm";
    }

    private static void TabloEkle(Section sayfa, BelgeTablosu veri, double genislik)
    {
        Paragraph ad = sayfa.AddParagraph(veri.Ad);
        ad.Format.SpaceBefore = "0.45cm";
        ad.Format.SpaceAfter = "0.15cm";
        ad.Format.Font.Size = 11.5;
        ad.Format.Font.Bold = true;
        ad.Format.KeepWithNext = true; // başlık sayfa sonunda tek başına kalmasın

        Table tablo = sayfa.AddTable();
        tablo.Format.Font.Size = veri.Sutunlar.Count > 7 ? 8 : 9.5;
        tablo.TopPadding = tablo.BottomPadding = 3;
        tablo.Borders.Bottom = new Border { Color = _cizgi, Width = 0.5 };

        double toplamOran = veri.Sutunlar.Sum(s => s.Oran);
        foreach (BelgeSutunu sutun in veri.Sutunlar)
            tablo.AddColumn(Unit.FromCentimeter(genislik * sutun.Oran / toplamOran)).Format.Alignment =
                sutun.Tur is SutunTuru.Sayi or SutunTuru.Yuzde ? ParagraphAlignment.Right : ParagraphAlignment.Left;

        if (veri.BaslikSatiri)
        {
            Row baslik = tablo.AddRow();
            baslik.HeadingFormat = true; // tablo ikinci sayfaya taşarsa başlık orada da görünür
            baslik.Format.Font.Bold = true;
            baslik.Shading.Color = _acikVurgu;
            for (int i = 0; i < veri.Sutunlar.Count; i++) baslik.Cells[i].AddParagraph(veri.Sutunlar[i].Baslik);
        }
        foreach (object?[] degerler in veri.Satirlar)
        {
            Row satir = tablo.AddRow();
            for (int i = 0; i < degerler.Length; i++)
                satir.Cells[i].AddParagraph(BelgeTablosu.Yazi(degerler[i], veri.Sutunlar[i].Tur));
            if (!veri.BaslikSatiri)
            {
                satir.Cells[0].Format.Font.Color = _gri;
                satir.Cells[1].Format.Font.Bold = true;
            }
        }
        if (veri.Satirlar.Count == 0)
        {
            Paragraph bos = sayfa.AddParagraph("Bu bölümde kayıt yok.");
            bos.Format.Font.Color = _gri;
        }
    }

    /// <summary>Kâğıt üzerinde elle imzalanacak iki boş alan.</summary>
    private static void ImzaAlani(Section sayfa, Belge belge, double genislik)
    {
        Table tablo = sayfa.AddTable();
        tablo.KeepTogether = true;
        tablo.AddColumn(Unit.FromCentimeter(genislik / 2));
        tablo.AddColumn(Unit.FromCentimeter(genislik / 2));
        Row satir = tablo.AddRow();
        satir.TopPadding = "1cm";
        string?[] adlar = [belge.SolImza, belge.SagImza];
        for (int i = 0; i < 2; i++)
        {
            Paragraph p = satir.Cells[i].AddParagraph(adlar[i] ?? "");
            p.Format.Alignment = ParagraphAlignment.Center;
            p.Format.Font.Bold = true;
            Paragraph cizgi = satir.Cells[i].AddParagraph("Ad soyad / imza:  ...............................................");
            cizgi.Format.Alignment = ParagraphAlignment.Center;
            cizgi.Format.SpaceBefore = "1.2cm";
            cizgi.Format.Font.Color = _gri;
        }
    }

    /// <summary>MigraDoc, "base64:" ile başlayan yazıyı dosya yerine bellekteki resim olarak okur.</summary>
    private static string ResimVerisi(byte[] resim) => "base64:" + Convert.ToBase64String(resim);

    /// <summary>
    /// PDF'e gömülecek yazı tipini bilgisayarda bulur. Türkçe harfleri (ğ, ş, İ) içeren
    /// Segoe UI tercih edilir, yoksa Arial kullanılır.
    /// </summary>
    private sealed class YaziTipiBulucu : IFontResolver
    {
        public const string AileAdi = "BulbiYazi";

        // Sırayla denenir: Windows'taki Segoe UI, Windows'taki Arial, Mac'teki Arial, Linux'taki Liberation.
        private static readonly (string Normal, string Kalin)[] _adaylar =
        [
            (WindowsYolu("segoeui.ttf"), WindowsYolu("segoeuib.ttf")),
            (WindowsYolu("arial.ttf"), WindowsYolu("arialbd.ttf")),
            ("/System/Library/Fonts/Supplemental/Arial.ttf", "/System/Library/Fonts/Supplemental/Arial Bold.ttf"),
            ("/usr/share/fonts/truetype/liberation/LiberationSans-Regular.ttf", "/usr/share/fonts/truetype/liberation/LiberationSans-Bold.ttf")
        ];

        public FontResolverInfo ResolveTypeface(string aile, bool kalin, bool italik) => new(kalin ? "kalin" : "normal");

        public byte[] GetFont(string yuzAdi)
        {
            foreach ((string normal, string kalin) in _adaylar)
            {
                string yol = yuzAdi == "kalin" ? kalin : normal;
                if (File.Exists(yol)) return File.ReadAllBytes(yol);
            }
            throw new Bulbi.Entities.IsKuraliHatasi("PDF için gerekli yazı tipi (Segoe UI veya Arial) bu bilgisayarda bulunamadı.");
        }

        private static string WindowsYolu(string dosya) =>
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Fonts), dosya);
    }
}
