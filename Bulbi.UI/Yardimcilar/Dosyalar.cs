using System.Diagnostics;
using System.Drawing.Printing;
using Bulbi.UI.Kontroller;

namespace Bulbi.UI.Yardimcilar;

/// <summary>Dosya kaydetme ve yazdırma. Aynı kodu her formda tekrar yazmamak için tek yerde toplandı.</summary>
public static class Dosyalar
{
    public const string ExcelTuru = "Excel dosyası (*.xlsx)|*.xlsx";

    /// <summary>
    /// Kaydedilecek yeri sorar ve dosyayı yazar. İçerik ancak kullanıcı yer seçtikten sonra hazırlanır.
    /// Bildirime tıklanınca dosya kendi programında açılır.
    /// </summary>
    /// <returns>Dosya yazıldıysa true.</returns>
    public static bool Kaydet(Form sahip, string tur, string onerilenAd, Func<byte[]> icerik)
    {
        using var pencere = new SaveFileDialog { Filter = tur, FileName = onerilenAd, OverwritePrompt = true };
        if (pencere.ShowDialog(sahip) != DialogResult.OK) return false;
        try
        {
            File.WriteAllBytes(pencere.FileName, icerik());
        }
        catch (Exception hata) when (hata is IOException or UnauthorizedAccessException)
        {
            Toast.Goster(sahip, "Dosya kaydedilemedi. Aynı adlı dosya açık olabilir ya da klasöre yazma izniniz yok.", ToastTuru.Hata);
            return false;
        }
        Toast.Goster(sahip, $"{Path.GetFileName(pencere.FileName)} kaydedildi. Açmak için tıklayın.", ToastTuru.Basari, () => Ac(sahip, pencere.FileName));
        return true;
    }

    private static void Ac(Form sahip, string dosya)
    {
        try
        {
            Process.Start(new ProcessStartInfo(dosya) { UseShellExecute = true })?.Dispose();
        }
        catch (System.ComponentModel.Win32Exception)
        {
            Toast.Goster(sahip, "Bu dosyayı açacak bir program bulunamadı.", ToastTuru.Hata);
        }
    }

    /// <summary>Yazıcı seçtirip yazdırır.</summary>
    public static void Yazdir(Form sahip, PrintDocument belge)
    {
        using var pencere = new PrintDialog { Document = belge, UseEXDialog = true };
        if (pencere.ShowDialog(sahip) != DialogResult.OK) return;
        try
        {
            belge.Print();
            Toast.Goster(sahip, "Belge yazıcıya gönderildi.");
        }
        catch (Exception hata) when (hata is InvalidPrinterException or System.ComponentModel.Win32Exception)
        {
            Toast.Goster(sahip, "Yazıcıya ulaşılamadı. Yazıcının açık ve kurulu olduğunu kontrol edin.", ToastTuru.Hata);
        }
    }
}
