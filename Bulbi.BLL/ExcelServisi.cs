using ClosedXML.Excel;

namespace Bulbi.BLL;

/// <summary>Tabloları gerçek .xlsx dosyasına çevirir. Her tablo ayrı bir sayfa olur.</summary>
public class ExcelServisi
{
    public byte[] Olustur(IEnumerable<BelgeTablosu> tablolar)
    {
        using var kitap = new XLWorkbook();
        foreach (BelgeTablosu tablo in tablolar) SayfaEkle(kitap, tablo);

        using var bellek = new MemoryStream();
        kitap.SaveAs(bellek);
        return bellek.ToArray();
    }

    private static void SayfaEkle(XLWorkbook kitap, BelgeTablosu tablo)
    {
        IXLWorksheet sayfa = kitap.Worksheets.Add(tablo.Ad);
        int sutunSayisi = tablo.Sutunlar.Count;

        // 1. satır: Türkçe başlıklar.
        for (int s = 0; s < sutunSayisi; s++) sayfa.Cell(1, s + 1).Value = tablo.Sutunlar[s].Baslik;
        IXLRange baslik = sayfa.Range(1, 1, 1, sutunSayisi);
        baslik.Style.Font.Bold = true;
        baslik.Style.Font.FontColor = XLColor.White;
        baslik.Style.Fill.BackgroundColor = XLColor.FromHtml("#7B29C2");
        baslik.Style.Alignment.Vertical = XLAlignmentVerticalValues.Center;
        sayfa.Row(1).Height = 24;

        // Veriler: sayı sayı olarak, tarih tarih olarak yazılır ki Excel'de sıralama ve toplama çalışsın.
        for (int r = 0; r < tablo.Satirlar.Count; r++)
            for (int s = 0; s < sutunSayisi; s++)
                sayfa.Cell(r + 2, s + 1).Value = tablo.Satirlar[r][s] switch
                {
                    null => Blank.Value,
                    int sayi => sayi,
                    double ondalik => ondalik,
                    DateTime tarih => tarih,
                    object diger => diger.ToString()
                };

        for (int s = 0; s < sutunSayisi; s++)
        {
            IXLColumn sutun = sayfa.Column(s + 1);
            sutun.Style.NumberFormat.Format = tablo.Sutunlar[s].Tur switch
            {
                SutunTuru.Tarih => "dd.mm.yyyy hh:mm",
                SutunTuru.Sayi => "#,##0",
                SutunTuru.Yuzde => "0%",
                _ => "@"
            };
            // Genişlik en uzun yazıya göre ayarlanır, çok uzun açıklamalar 45 karakterde sınırlanır.
            int enUzun = tablo.Satirlar.Select(satir => BelgeTablosu.Yazi(satir[s], tablo.Sutunlar[s].Tur).Length)
                .Append(tablo.Sutunlar[s].Baslik.Length + 3).Max();
            sutun.Width = Math.Clamp(enUzun + 3, 10, 45);
        }

        if (tablo.BaslikSatiri && tablo.Satirlar.Count > 0)
            sayfa.Range(1, 1, tablo.Satirlar.Count + 1, sutunSayisi).SetAutoFilter(); // başlıktaki filtre okları
        sayfa.SheetView.FreezeRows(1); // aşağı kaydırınca başlık yerinde kalır
    }
}
