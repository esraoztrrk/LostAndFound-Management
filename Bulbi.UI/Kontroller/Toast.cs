using Bulbi.UI.Tema;

namespace Bulbi.UI.Kontroller;

public enum ToastTuru
{
    Basari,
    Bilgi,
    Hata
}

/// <summary>
/// Sağ altta birkaç saniye görünüp kaybolan küçük bildirim. MessageBox gibi işi durdurmaz,
/// kullanıcının "Tamam"a basması gerekmez.
/// </summary>
public sealed class Toast : Control
{
    private readonly ToastTuru _tur;
    private readonly Action? _tiklaninca;
    private readonly System.Windows.Forms.Timer _sure;

    private Toast(string metin, ToastTuru tur, Action? tiklaninca)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
        SetStyle(ControlStyles.Selectable, false);
        (Text, _tur, _tiklaninca) = (metin, tur, tiklaninca);
        Font = new Font("Segoe UI", 10F);
        AccessibleRole = AccessibleRole.Alert;
        Anchor = AnchorStyles.Right | AnchorStyles.Bottom;
        if (tiklaninca != null) Cursor = Cursors.Hand;
        // Hata mesajı okunabilsin diye daha uzun durur.
        _sure = new System.Windows.Forms.Timer { Interval = tur == ToastTuru.Hata || tiklaninca != null ? 6000 : 3200 };
        _sure.Tick += (_, _) => Dispose();
    }

    /// <summary>Bildirimi pencerenin sağ alt köşesinde gösterir. Eskisi duruyorsa onun yerini alır.</summary>
    public static void Goster(Control sahip, string metin, ToastTuru tur = ToastTuru.Basari, Action? tiklaninca = null)
    {
        Form? form = sahip as Form ?? sahip.FindForm();
        if (form == null || form.IsDisposed) return;
        foreach (Toast eski in form.Controls.OfType<Toast>().ToList()) eski.Dispose();

        var toast = new Toast(metin, tur, tiklaninca);
        int en = Math.Min(form.Px(420), form.ClientSize.Width - form.Px(40)), yaziEni = en - form.Px(76);
        int boy = TextRenderer.MeasureText(metin, toast.Font, new Size(yaziEni, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height + form.Px(30);
        toast.Size = new Size(en, Math.Max(form.Px(56), boy));
        int hedef = form.ClientSize.Height - toast.Height - form.Px(44);
        toast.Location = new Point(form.ClientSize.Width - en - form.Px(24), hedef);
        form.Controls.Add(toast);
        toast.BringToFront();
        toast._sure.Start();
        Animasyon.Oynat(toast, 220, t => { if (!toast.IsDisposed && t < 1) toast.Top = hedef + (int)((1 - t) * toast.Px(24)); else if (!toast.IsDisposed) toast.Top = form.ClientSize.Height - toast.Height - form.Px(44); });
    }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        _tiklaninca?.Invoke();
        Dispose();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        (Color renk, Ikon ikon) = _tur switch
        {
            ToastTuru.Basari => (r.Basari, Ikon.OnayDaire),
            ToastTuru.Hata => (r.Hata, Ikon.UyariDaire),
            _ => (r.Vurgu, Ikon.Bilgi)
        };
        g.Clear(r.Kart);
        g.Kaliteli();
        using (var serit = new SolidBrush(renk)) g.FillRectangle(serit, 0, 0, this.Px(5), Height);
        using (var kalem = new Pen(r.Cerceve)) g.DrawRectangle(kalem, 0, 0, Width - 1, Height - 1);
        int boy = this.Px(24);
        Ikonlar.Ciz(g, ikon, new RectangleF(this.Px(18), (Height - boy) / 2f, boy, boy), renk);
        var alan = new Rectangle(this.Px(54), 0, Width - this.Px(76), Height);
        Size olcu = TextRenderer.MeasureText(g, Text, Font, new Size(alan.Width, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Text, Font, alan with { Y = (Height - olcu.Height) / 2, Height = olcu.Height + 4 }, r.Metin, TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _sure.Dispose();
        base.Dispose(disposing);
    }
}
