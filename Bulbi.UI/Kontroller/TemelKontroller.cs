using System.ComponentModel;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Kontroller;

/// <summary>Yazı türleri. Boyut ve renk tek yerden belirlenir, ekranlar birbirine benzer.</summary>
public enum EtiketStili
{
    Normal,
    SayfaBasligi,
    AltBaslik,
    Kalin,
    Yardimci,
    Hata,
    Vurgu
}

/// <summary>Temaya uyan yazı etiketi.</summary>
public class Etiket : Label, ITemali
{
    private EtiketStili _stil = EtiketStili.Normal;

    public Etiket()
    {
        AutoSize = true;
        UseMnemonic = false; // "&" işareti olduğu gibi görünsün
        Margin = new Padding(0);
        TemaUygula();
    }

    [DefaultValue(EtiketStili.Normal)]
    public EtiketStili Stil
    {
        get => _stil;
        set { _stil = value; TemaUygula(); }
    }

    public void TemaUygula()
    {
        Font = _stil switch
        {
            EtiketStili.SayfaBasligi => new Font("Segoe UI Semibold", 20F),
            EtiketStili.AltBaslik => new Font("Segoe UI Semibold", 12.5F),
            EtiketStili.Kalin => new Font("Segoe UI Semibold", 10F),
            EtiketStili.Yardimci or EtiketStili.Hata => new Font("Segoe UI", 9F),
            _ => new Font("Segoe UI", 10F)
        };
        ForeColor = _stil switch
        {
            EtiketStili.Yardimci => TemaYoneticisi.Renk.IkincilMetin,
            EtiketStili.Hata => TemaYoneticisi.Renk.Hata,
            EtiketStili.Vurgu => TemaYoneticisi.Renk.Vurgu,
            _ => TemaYoneticisi.Renk.Metin
        };
    }
}

/// <summary>Buton görünümleri.</summary>
public enum ButonStili
{
    Birincil,
    Ikincil,
    Basari,
    Tehlike,
    Saydam
}

/// <summary>
/// Kendi kendini çizen modern buton: yuvarlak köşe, ikon, üzerine gelme ve basılma efekti.
/// Button'dan türediği için Enter/Escape ve klavye desteği hazır gelir.
/// </summary>
public class ModernButon : Button, ITemali
{
    private ButonStili _stil = ButonStili.Birincil;
    private Ikon _ikon = Ikon.Yok;
    private int _rozet;
    private bool _uzerinde, _basili, _secili;

    public ModernButon()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(130, 42);
        Margin = new Padding(0, 0, 10, 0);
        Font = new Font("Segoe UI Semibold", 10F);
        Cursor = Cursors.Hand;
    }

    [DefaultValue(ButonStili.Birincil)]
    public ButonStili Stil { get => _stil; set { _stil = value; Invalidate(); } }

    [DefaultValue(Ikon.Yok)]
    public Ikon Ikon { get => _ikon; set { _ikon = value; Invalidate(); } }

    /// <summary>Sağ üst köşedeki küçük kırmızı sayı (okunmamış bildirim). 0 ise görünmez.</summary>
    [DefaultValue(0)]
    public int Rozet { get => _rozet; set { _rozet = value; Invalidate(); } }

    /// <summary>Sekme gibi kullanılan butonlarda seçili görünüm.</summary>
    [DefaultValue(false)]
    public bool Secili { get => _secili; set { _secili = value; Invalidate(); } }

    public void TemaUygula() => Invalidate();

    /// <summary>Genişliği yazıya göre ayarlar.</summary>
    public void GenisligiAyarla()
    {
        int yazi = Text.Length == 0 ? 0 : TextRenderer.MeasureText(Text, Font, Size.Empty, TextFormatFlags.NoPadding).Width + this.Px(8);
        Width = yazi + (_ikon == Ikon.Yok ? 0 : this.Px(20)) + this.Px(28);
    }

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = _basili = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnMouseDown(MouseEventArgs e) { _basili = e.Button == MouseButtons.Left; Invalidate(); base.OnMouseDown(e); }
    protected override void OnMouseUp(MouseEventArgs e) { _basili = false; Invalidate(); base.OnMouseUp(e); }
    protected override void OnEnabledChanged(EventArgs e) { Invalidate(); base.OnEnabledChanged(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(ZeminRengi(this));
        g.Kaliteli();
        TemaRenkleri r = TemaYoneticisi.Renk;

        Color ana = _stil switch { ButonStili.Basari => r.Basari, ButonStili.Tehlike => r.Hata, _ => r.Vurgu };
        bool dolu = _stil is ButonStili.Birincil or ButonStili.Basari or ButonStili.Tehlike;
        Color zemin, yazi;
        if (dolu)
        {
            zemin = _basili ? TemaYoneticisi.Karistir(ana, Color.Black, 0.22) : _uzerinde ? TemaYoneticisi.Karistir(ana, Color.Black, 0.12) : ana;
            yazi = TemaYoneticisi.VurguUstuMetin;
        }
        else
        {
            Color alt = _stil == ButonStili.Ikincil ? r.Kart : ZeminRengi(this);
            double koyuluk = _basili ? 0.20 : _uzerinde ? 0.10 : _secili ? 0.14 : 0;
            zemin = TemaYoneticisi.Karistir(alt, r.Vurgu, koyuluk);
            yazi = _secili ? r.Vurgu : r.Metin;
        }
        if (!Enabled)
        {
            zemin = TemaYoneticisi.Karistir(r.Kart, r.Cerceve, dolu ? 0.8 : 0.3);
            yazi = TemaYoneticisi.Karistir(r.IkincilMetin, r.Kart, 0.35);
        }

        var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        float kose = this.Px(10);
        g.YuvarlakDoldur(zemin, alan, kose);
        if (_stil == ButonStili.Ikincil) g.YuvarlakCerceve(_secili ? r.Vurgu : r.Cerceve, alan, kose);
        // Klavyeyle gezenler hangi butonda olduğunu görsün.
        if (Focused && ShowFocusCues && !_secili) g.YuvarlakCerceve(dolu ? yazi : r.Vurgu, RectangleF.Inflate(alan, -3, -3), kose - 2, 1.5f);

        // İkon ve yazıyı birlikte ortala.
        int ikonBoyu = _ikon == Ikon.Yok ? 0 : this.Px(19);
        int bosluk = _ikon != Ikon.Yok && Text.Length > 0 ? this.Px(7) : 0;
        int yaziEni = Text.Length == 0 ? 0 : TextRenderer.MeasureText(g, Text, Font, Size.Empty, TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix).Width;
        yaziEni = Math.Min(yaziEni, Width - ikonBoyu - bosluk - this.Px(8));
        int x = (Width - ikonBoyu - bosluk - yaziEni) / 2;
        if (_ikon != Ikon.Yok) Ikonlar.Ciz(g, _ikon, new RectangleF(x, (Height - ikonBoyu) / 2f, ikonBoyu, ikonBoyu), yazi);
        if (yaziEni > 0) g.Yaz(Text, Font, yazi, new Rectangle(x + ikonBoyu + bosluk, 0, yaziEni + 2, Height));

        if (_rozet > 0) RozetCiz(g);
    }

    private void RozetCiz(Graphics g)
    {
        string sayi = _rozet > 99 ? "99+" : _rozet.ToString();
        using var font = new Font("Segoe UI Semibold", 7.5F);
        int boy = this.Px(17);
        int en = Math.Max(boy, TextRenderer.MeasureText(sayi, font, Size.Empty, TextFormatFlags.NoPadding).Width + this.Px(8));
        var alan = new Rectangle(Width - en - this.Px(1), this.Px(1), en, boy);
        g.YuvarlakDoldur(TemaYoneticisi.Renk.Hata, alan, boy / 2f);
        g.Yaz(sayi, font, Color.White, alan, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }

    /// <summary>
    /// Kontrolün arkasındaki gerçek rengi bulur. Yuvarlak köşelerin dışında kalan
    /// küçük üçgenler bu renkle boyanır, böylece köşeler saydam görünür.
    /// </summary>
    public static Color ZeminRengi(Control kontrol) => kontrol.Parent?.BackColor ?? TemaYoneticisi.Renk.ArkaPlan;
}

/// <summary>Yuvarlak köşeli, hafif gölgeli kutu. İçine başka kontroller konur.</summary>
public class Kart : Panel, ITemali
{
    public Kart()
    {
        DoubleBuffered = true; // titremeyi önler: önce belleğe çizer, sonra ekrana basar
        ResizeRedraw = true;
        Padding = new Padding(20);
        Margin = new Padding(0, 0, 16, 16);
        TemaUygula();
    }

    [DefaultValue(true)]
    public bool Golgeli { get; set; } = true;

    public void TemaUygula()
    {
        BackColor = TemaYoneticisi.Renk.Kart; // içindeki yazılar bu rengi miras alır
        if (AutoScroll) TemaYoneticisi.KaydirmaCubugunuBoya(this);
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        TemaUygula();
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();
        int golge = Golgeli ? this.Px(4) : 0;
        var alan = new RectangleF(golge / 2f + 0.5f, 0.5f, Width - golge - 1.5f, Height - golge - 1.5f);
        if (Golgeli) g.Golge(alan, this.Px(12), golge);
        g.YuvarlakDoldur(BackColor, alan, this.Px(12));
        g.YuvarlakCerceve(TemaYoneticisi.Renk.Cerceve, alan, this.Px(12));
    }
}

/// <summary>Durumu gösteren küçük renkli etiket (örnek: yeşil zeminde "Teslim edildi").</summary>
public static class Rozet
{
    /// <summary>Rozetin kaplayacağı genişlik: yazı + ikon + kenar boşlukları.</summary>
    public static int Genislik(Control sahip, string metin, Ikon ikon)
    {
        using var font = new Font("Segoe UI Semibold", 8.5F);
        return TextRenderer.MeasureText(metin, font, Size.Empty, TextFormatFlags.NoPadding).Width + sahip.Px(ikon == Ikon.Yok ? 20 : 38);
    }

    /// <summary>Rozeti çizer ve kapladığı alanı döndürür. Tablo ve kartlar da bunu kullanır.</summary>
    public static Rectangle Ciz(Graphics g, Control sahip, string metin, Color renk, Point konum, Ikon ikon = Ikon.Yok)
    {
        using var font = new Font("Segoe UI Semibold", 8.5F);
        int boy = sahip.Px(24), ikonBoyu = ikon == Ikon.Yok ? 0 : sahip.Px(14);
        int yazi = TextRenderer.MeasureText(g, metin, font, Size.Empty, TextFormatFlags.NoPadding).Width;
        var alan = new Rectangle(konum.X, konum.Y, Genislik(sahip, metin, ikon), boy);

        g.YuvarlakDoldur(TemaYoneticisi.Soluk(renk), alan, boy / 2f);
        // Açık zeminde sarı gibi renkler okunmaz; yazı için biraz koyulaştırıyoruz.
        Color yaziRengi = TemaYoneticisi.KoyuMu ? renk : TemaYoneticisi.Karistir(renk, Color.Black, 0.25);
        int x = alan.X + sahip.Px(10);
        if (ikon != Ikon.Yok)
        {
            Ikonlar.Ciz(g, ikon, new RectangleF(x - sahip.Px(2), alan.Y + (boy - ikonBoyu) / 2f, ikonBoyu, ikonBoyu), yaziRengi);
            x += ikonBoyu + sahip.Px(3);
        }
        g.Yaz(metin, font, yaziRengi, new Rectangle(x, alan.Y, yazi + 4, boy));
        return alan;
    }
}

/// <summary>Tek başına kullanılan rozet kontrolü.</summary>
public class DurumEtiketi : Control, ITemali
{
    private Color _renk = Color.Gray;
    private Ikon _ikon;

    public DurumEtiketi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        Size = new Size(180, 26);
    }

    public void Goster(string metin, Color renk, Ikon ikon = Ikon.Yok)
    {
        (Text, _renk, _ikon) = (metin, renk, ikon);
        if (Dock == DockStyle.None) Width = Rozet.Genislik(this, metin, ikon) + 2;
        Invalidate();
    }

    public void TemaUygula() => Invalidate();

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(ModernButon.ZeminRengi(this));
        e.Graphics.Kaliteli();
        if (Text.Length > 0) Rozet.Ciz(e.Graphics, this, Text, _renk, Point.Empty, _ikon);
    }
}

/// <summary>Aç/kapat anahtarı (ayarlar ekranı).</summary>
public class AnahtarDugme : CheckBox, ITemali
{
    public AnahtarDugme()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        AutoSize = false;
        Size = new Size(320, 34);
        Cursor = Cursors.Hand;
        Font = new Font("Segoe UI", 10F);
        Margin = new Padding(0, 0, 0, 8);
    }

    public void TemaUygula() => Invalidate();

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();
        int en = this.Px(42), boy = this.Px(23), y = (Height - boy) / 2;
        g.YuvarlakDoldur(Checked ? r.Vurgu : TemaYoneticisi.Karistir(r.Cerceve, r.IkincilMetin, 0.35), new RectangleF(1, y, en, boy), boy / 2f);
        int top = boy - this.Px(6);
        g.YuvarlakDoldur(Color.White, new RectangleF(Checked ? 1 + en - top - this.Px(3) : 1 + this.Px(3), y + this.Px(3), top, top), top / 2f);
        g.Yaz(Text, Font, r.Metin, new Rectangle(en + this.Px(12), 0, Width - en - this.Px(12), Height));
        if (Focused && ShowFocusCues) g.YuvarlakCerceve(r.Vurgu, new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f), this.Px(6));
    }
}

/// <summary>Liste boşken gösterilen ikonlu açıklama.</summary>
public class BosDurum : Control, ITemali
{
    private Ikon _ikon = Ikon.BosKutu;
    private string _aciklama = "";

    public BosDurum()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        Dock = DockStyle.Fill;
    }

    public void Goster(Ikon ikon, string baslik, string aciklama)
    {
        (_ikon, Text, _aciklama) = (ikon, baslik, aciklama);
        Invalidate();
    }

    public void TemaUygula() => Invalidate();

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();
        int daire = this.Px(72), ikon = this.Px(34), y = Math.Max(this.Px(6), Height / 2 - this.Px(80));
        g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), new RectangleF((Width - daire) / 2f, y, daire, daire), daire / 2f);
        Ikonlar.Ciz(g, _ikon, new RectangleF((Width - ikon) / 2f, y + (daire - ikon) / 2f, ikon, ikon), r.Vurgu);
        using var kalin = new Font("Segoe UI Semibold", 12F);
        using var ince = new Font("Segoe UI", 10F);
        const TextFormatFlags orta = TextFormatFlags.HorizontalCenter | TextFormatFlags.Top;
        g.Yaz(Text, kalin, r.Metin, new Rectangle(8, y + daire + this.Px(14), Width - 16, this.Px(28)), orta);
        TextRenderer.DrawText(g, _aciklama, ince, new Rectangle(this.Px(20), y + daire + this.Px(44), Width - this.Px(40), this.Px(60)),
            r.IkincilMetin, orta | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }
}
