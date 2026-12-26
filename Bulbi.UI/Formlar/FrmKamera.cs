using System.ComponentModel;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>Kameradan eşya fotoğrafı çeker. Pencere kapanınca kamerayı bırakır.</summary>
public partial class FrmKamera : ModernForm
{
    private readonly KameraOkuyucu _kamera = new();
    private byte[]? _sonKare;
    private bool _isleniyor, _kapaniyor;

    public FrmKamera() => InitializeComponent();

    /// <summary>Çekilen fotoğraf; pencere Tamam ile kapanınca eşya formu bunu alır.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public byte[]? Fotograf { get; private set; }

    protected override async void OnShown(EventArgs e)
    {
        base.OnShown(e);
        if (DesignMode) return;
        _kamera.KareGeldi += KareGeldi;
        try
        {
            bool acik = await _kamera.BaslatAsync();
            if (!_kapaniyor) DurumYaz(acik, "Bu bilgisayarda kamera bulunamadı.");
        }
        catch (Exception) when (!_kapaniyor)
        {
            // Kamera sürücüleri çok farklı hatalar verebilir. Hepsinde sonuç aynıdır: kamerasız devam et.
            DurumYaz(false, "Kamera açılamadı. Başka bir program kullanıyor olabilir.");
        }
    }

    private void DurumYaz(bool acik, string hata)
    {
        btnCek.Enabled = acik;
        lblDurum.Text = acik ? "Eşyayı ortalayıp Fotoğraf Çek düğmesine basın." : hata + " Fotoğrafı bilgisayardan seçebilirsiniz.";
    }

    /// <summary>Kameranın iş parçacığında çalışır; ekrana dokunmak için BeginInvoke ile ana iş parçacığına geçer.</summary>
    private void KareGeldi(byte[] kare)
    {
        if (_isleniyor || _kapaniyor || !IsHandleCreated) return; // önceki kare bitmeden yenisini alma, birikmesin
        _isleniyor = true;
        BeginInvoke(() =>
        {
            if (!_kapaniyor)
            {
                Image? eski = resim.Image;
                resim.Image = Fotograflar.Ac(kare);
                eski?.Dispose();
                _sonKare = kare;
            }
            _isleniyor = false;
        });
    }

    private void btnCek_Click(object? sender, EventArgs e)
    {
        using Bitmap? goruntu = Fotograflar.Ac(_sonKare);
        if (goruntu == null) return; // ilk kare henüz gelmedi
        Fotograf = Fotograflar.Hazirla(goruntu);
        DialogResult = DialogResult.OK;
    }

    private void btnVazgec_Click(object? sender, EventArgs e) => Close();

    protected override async void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        _kapaniyor = true;
        _kamera.KareGeldi -= KareGeldi;
        resim.Image?.Dispose();
        await _kamera.DisposeAsync();
    }
}
