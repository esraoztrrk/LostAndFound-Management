using Bulbi.DAL;
using Bulbi.Entities;
using Bulbi.UI.Formlar;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI;

/// <summary>Programın başladığı yer.</summary>
internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        // Beklenmeyen bir hata programı çökertmesin; kullanıcıya açıklansın.
        Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        Application.ThreadException += (_, e) => HatayiAnlat(e.Exception);
        KullaniciTercihleri.Yukle();

        Servisler servisler;
        try
        {
            servisler = ServisleriKur();
        }
        catch (Exception hata) when (hata is VeritabaniHatasi or IsKuraliHatasi)
        {
            MessageBox.Show(hata.Message, "BULBİ - Veritabanı hazır değil", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        // Çıkış yapılınca giriş ekranına dönmek için döngü kullanıyoruz.
        while (true)
        {
            using (var giris = new FrmGiris(servisler))
                if (giris.ShowDialog() != DialogResult.OK) return;

            using var ana = new FrmAnaSayfa(servisler);
            Application.Run(ana);
            if (!ana.OturumKapatildi) return;
        }
    }

    /// <summary>
    /// Ayar dosyası doluysa SQL Server'ı, değilse bellekteki sahte depoları kullanır.
    /// Programın geri kalanı hangisinin seçildiğini bilmez.
    /// </summary>
    private static Servisler ServisleriKur()
    {
        BaglantiAyarlari ayarlar = BaglantiAyarlari.Oku(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
        return ayarlar.Dolu ? Servisler.SqlModu(ayarlar.BaglantiMetni()) : Servisler.DemoModu();
    }

    /// <summary>Hatanın teknik ayrıntısını dosyaya yazar, kullanıcıya kısa bir açıklama gösterir.</summary>
    private static void HatayiAnlat(Exception hata)
    {
        string klasor = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "Bulbi");
        string dosya = Path.Combine(klasor, "hatalar.txt");
        try
        {
            Directory.CreateDirectory(klasor);
            File.AppendAllText(dosya, $"{DateTime.Now:dd.MM.yyyy HH:mm:ss}  {hata}\n\n");
        }
        catch (Exception yazma) when (yazma is IOException or UnauthorizedAccessException)
        {
            dosya = "(hata dosyası yazılamadı)";
        }
        MessageBox.Show($"Beklenmeyen bir hata oluştu. Yaptığınız son işlem tamamlanmamış olabilir.\n\n{hata.Message}\n\nAyrıntı: {dosya}",
            "BULBİ", MessageBoxButtons.OK, MessageBoxIcon.Error);
    }
}
