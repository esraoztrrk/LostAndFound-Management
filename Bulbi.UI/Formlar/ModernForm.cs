using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Formlar;

/// <summary>
/// Bütün pencerelerin ortak ana sınıfı. Simge, tema rengi, Escape ile kapanma ve hata gösterme
/// burada bir kez yazıldı; FrmGiris, FrmTeslimEt gibi pencereler bunları miras alır.
/// </summary>
public class ModernForm : Form
{
    /// <summary>
    /// İş kuralındaki alan adını (örnek: "Ad") ekrandaki kutuya bağlar.
    /// Hata gelince mesaj doğru kutunun altında görünür.
    /// </summary>
    protected readonly Dictionary<string, AlanTabani> Alanlar = [];

    public ModernForm()
    {
        DoubleBuffered = true;
        KeyPreview = true; // tuşlar önce forma gelsin (Escape, Ctrl+S)
        Icon = Kaynaklar.ProgramSimgesi;
        BackColor = TemaYoneticisi.Renk.Kart;
        StartPosition = FormStartPosition.CenterParent;
        ShowInTaskbar = false;
        MinimizeBox = MaximizeBox = false;
        TemaYoneticisi.TemaDegisti += TemayiYenile;
    }

    /// <summary>Pencerenin zemin rengi: küçük pencerelerde kart rengi, ana pencerede arka plan rengi.</summary>
    protected virtual Color Zemin => TemaYoneticisi.Renk.Kart;

    /// <summary>Escape tuşu pencereyi kapatsın mı? (Kilit ekranı bunu kapatır.)</summary>
    protected virtual bool EscapeKapatir => true;

    private void TemayiYenile()
    {
        BackColor = Zemin;
        TemaYoneticisi.PencereyiBoya(this);
        TemaYoneticisi.Boya(this);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        TemayiYenile();
        // Pencere ekrandan büyükse (küçük ekran, yüksek ölçek) sığacak kadar küçült.
        Rectangle ekran = Screen.FromControl(this).WorkingArea;
        if (Width > ekran.Width || Height > ekran.Height)
        {
            MinimumSize = Size.Empty;
            Size = new Size(Math.Min(Width, ekran.Width), Math.Min(Height, ekran.Height));
            CenterToScreen();
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Escape && EscapeKapatir && Modal && !e.Handled) Close();
    }

    /// <summary>
    /// İşlemi yapar. İş kuralı hatası çıkarsa mesajı ilgili kutunun altında, alanı belli değilse
    /// küçük bildirimde gösterir. İşlem başarılıysa true döner.
    /// </summary>
    protected bool Dene(Action islem)
    {
        foreach (AlanTabani alan in Alanlar.Values) alan.Hata = "";
        try
        {
            islem();
            return true;
        }
        catch (IsKuraliHatasi hata)
        {
            if (hata.Alan != null && Alanlar.TryGetValue(hata.Alan, out AlanTabani? alan))
            {
                alan.Hata = hata.Message;
                (alan.Parent as ScrollableControl)?.ScrollControlIntoView(alan);
                if (alan is ModernMetinKutusu kutu) kutu.Odaklan();
                else alan.Focus();
            }
            else Toast.Goster(this, hata.Message, ToastTuru.Hata);
        }
        catch (VeritabaniHatasi hata)
        {
            Toast.Goster(this, hata.Message, ToastTuru.Hata);
        }
        return false;
    }

    /// <summary>
    /// Pencereyi, arkadaki ana pencereyi hafifçe karartarak açar. Dikkat açılan pencerede kalır.
    /// </summary>
    public DialogResult PerdeyleGoster(Form sahip)
    {
        Form ust = sahip.TopLevelControl as Form ?? sahip;
        using var perde = new Form
        {
            FormBorderStyle = FormBorderStyle.None,
            StartPosition = FormStartPosition.Manual,
            ShowInTaskbar = false,
            BackColor = Color.Black,
            Opacity = 0.42
        };
        Rectangle alan = ust.RectangleToScreen(ust.ClientRectangle);
        perde.Bounds = alan;
        perde.Show(ust);
        perde.Bounds = alan;
        try
        {
            return ShowDialog(ust);
        }
        finally
        {
            perde.Close();
            ust.Activate();
        }
    }

    protected override void Dispose(bool disposing)
    {
        // Abonelikten çıkmazsak kapanan pencere bellekten silinemez.
        if (disposing) TemaYoneticisi.TemaDegisti -= TemayiYenile;
        base.Dispose(disposing);
    }
}
