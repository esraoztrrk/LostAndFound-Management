using FlashCap;

namespace Bulbi.UI.Yardimcilar;

/// <summary>
/// Bilgisayarın kamerasını açar ve gelen her kareyi bildirir. Kamera yoksa hata vermez, yalnızca false döner;
/// böylece kamerasız bilgisayarda program sorunsuz çalışır.
/// </summary>
public sealed class KameraOkuyucu : IAsyncDisposable
{
    private CaptureDevice? _aygit;

    /// <summary>Yeni kare gelince tetiklenir. Kamera kendi iş parçacığında çalışır, ekran kendisininkinde.</summary>
    public event Action<byte[]>? KareGeldi;

    /// <summary>İlk uygun kamerayı başlatır. Kamera bulunamazsa false döner.</summary>
    public async Task<bool> BaslatAsync()
    {
        foreach (CaptureDeviceDescriptor kamera in new CaptureDevices().EnumerateDescriptors())
        {
            // 640 piksele en yakın görüntü boyu hem net hem hızlıdır.
            VideoCharacteristics? bicim = kamera.Characteristics
                .Where(b => b.PixelFormat != PixelFormats.Unknown)
                .OrderBy(b => Math.Abs(b.Width - 640))
                .FirstOrDefault();
            if (bicim == null) continue;

            _aygit = await kamera.OpenAsync(bicim, kare => KareGeldi?.Invoke(kare.Buffer.CopyImage()));
            await _aygit.StartAsync();
            return true;
        }
        return false;
    }

    public async ValueTask DisposeAsync()
    {
        if (_aygit == null) return;
        await _aygit.StopAsync();
        await _aygit.DisposeAsync();
        _aygit = null;
    }
}
