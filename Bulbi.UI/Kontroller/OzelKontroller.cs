using System.ComponentModel;
using System.Drawing.Drawing2D;
using Bulbi.BLL;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Kontroller;

/// <summary>Kendi kendini çizen basit kontrollerin ortak ayarları (titreme önleme ve tema).</summary>
public class CizimTabani : Control, ITemali
{
    public CizimTabani()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = new Font("Segoe UI", 9.5F);
    }

    public virtual void TemaUygula() => Invalidate();

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(ModernButon.ZeminRengi(this));
        e.Graphics.Kaliteli();
    }
}

/// <summary>Sol menüdeki satır. RadioButton'dan türediği için aynı anda yalnızca biri seçili olur.</summary>
public class MenuDugmesi : RadioButton, ITemali
{
    private bool _uzerinde;

    public MenuDugmesi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        AutoSize = false;
        Size = new Size(206, 42);
        Margin = new Padding(0, 0, 0, 3);
        Font = new Font("Segoe UI Semibold", 10F);
        Cursor = Cursors.Hand;
    }

    [DefaultValue(Ikon.Yok)]
    public Ikon Ikon { get; set; } = Ikon.Yok;

    public void TemaUygula() => Invalidate();

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Clear(r.Menu);
        g.Kaliteli();
        // Menü iki temada da logoya uyan liladır; bu yüzden yazı rengi temadan bağımsızdır.
        Color yazi = Checked ? Color.White : LogoRenkleri.Erik;
        var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        if (Checked) g.YuvarlakDoldur(TemaYoneticisi.MenuVurgu, alan, this.Px(10));
        else if (_uzerinde) g.YuvarlakDoldur(TemaYoneticisi.Karistir(r.Menu, Color.White, 0.38), alan, this.Px(10));
        if (Focused && ShowFocusCues && !Checked) g.YuvarlakCerceve(yazi, alan, this.Px(10)); // Tab ile gezerken hangi satırda olduğu görünsün

        int ikon = this.Px(20);
        Ikonlar.Ciz(g, Ikon, new RectangleF(this.Px(14), (Height - ikon) / 2f, ikon, ikon), yazi);
        g.Yaz(Text, Font, yazi, new Rectangle(this.Px(46), 0, Width - this.Px(50), Height));
    }
}

/// <summary>Standart / değerli seçimi gibi iki seçenekli yerlerde kullanılan büyük seçim kartı.</summary>
public class SecimKarti : RadioButton, ITemali
{
    private bool _uzerinde;

    public SecimKarti()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        AutoSize = false;
        Size = new Size(300, 74);
        Font = new Font("Segoe UI Semibold", 10.5F);
        Cursor = Cursors.Hand;
    }

    [DefaultValue(Ikon.Yok)]
    public Ikon Ikon { get; set; } = Ikon.Yok;

    [DefaultValue("")]
    public string Aciklama { get; set; } = "";

    public void TemaUygula() => Invalidate();

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();
        var alan = new RectangleF(1, 1, Width - 3, Height - 3);
        g.YuvarlakDoldur(Checked ? TemaYoneticisi.Soluk(r.Vurgu) : _uzerinde ? TemaYoneticisi.Karistir(r.Kart, r.Vurgu, 0.04) : r.Kart, alan, this.Px(12));
        g.YuvarlakCerceve(Checked ? r.Vurgu : r.Cerceve, alan, this.Px(12), Checked ? 2 : 1);

        int kutu = this.Px(42), ikon = this.Px(22), sol = this.Px(14);
        var ikonKutusu = new RectangleF(sol, (Height - kutu) / 2f, kutu, kutu);
        g.YuvarlakDoldur(Checked ? r.Vurgu : TemaYoneticisi.Soluk(r.IkincilMetin), ikonKutusu, this.Px(10));
        Ikonlar.Ciz(g, Ikon, RectangleF.Inflate(ikonKutusu, -(kutu - ikon) / 2f, -(kutu - ikon) / 2f), Checked ? TemaYoneticisi.VurguUstuMetin : r.IkincilMetin);

        int x = sol + kutu + this.Px(12), en = Width - x - this.Px(36);
        using var ince = new Font("Segoe UI", 9F);
        g.Yaz(Text, Font, r.Metin, new Rectangle(x, Height / 2 - this.Px(21), en, this.Px(21)));
        g.Yaz(Aciklama, ince, r.IkincilMetin, new Rectangle(x, Height / 2 + this.Px(1), en + this.Px(26), this.Px(19)));
        if (Checked)
        {
            int tik = this.Px(20);
            Ikonlar.Ciz(g, Ikon.OnayDaire, new RectangleF(Width - tik - this.Px(12), this.Px(9), tik, tik), r.Vurgu);
        }
    }
}

/// <summary>
/// Fotoğraf alanı: önizleme gösterir, tıklanınca dosya seçtirir, üzerine dosya bırakılabilir.
/// Fotoğraf yoksa kategoriye uygun ikon görünür.
/// </summary>
public class FotografKutusu : CizimTabani
{
    private byte[]? _veri;
    private Bitmap? _resim;
    private Ikon _ikon = Ikon.Resim;
    private bool _surukleniyor;

    public FotografKutusu()
    {
        Size = new Size(280, 220);
        TabStop = true;
    }

    /// <summary>Kullanıcı fotoğraf seçince ya da bırakınca tetiklenir.</summary>
    public event EventHandler? FotografDegisti;

    /// <summary>Bozuk dosya gibi durumlarda gösterilecek uyarı.</summary>
    public event Action<string>? HataOlustu;

    /// <summary>Fotoğraf değiştirilemez, yalnızca gösterilir (detay ekranı).</summary>
    [DefaultValue(false)]
    public bool SaltOkunur { get; set; }

    [DefaultValue("Fotoğraf seçmek için tıklayın ya da buraya sürükleyin")]
    public string BosMetin { get; set; } = "Fotoğraf seçmek için tıklayın ya da buraya sürükleyin";

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public byte[]? Fotograf
    {
        get => _veri;
        set
        {
            _veri = value;
            _resim?.Dispose(); // eski resmi hemen bırak, bellekte birikmesin
            _resim = Fotograflar.Ac(value);
            Invalidate();
        }
    }

    [DefaultValue(Ikon.Resim)]
    public Ikon BosIkon { get => _ikon; set { _ikon = value; Invalidate(); } }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        AllowDrop = !SaltOkunur && !DesignMode;
        Cursor = SaltOkunur ? Cursors.Default : Cursors.Hand;
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (!SaltOkunur) DosyaSec();
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (!SaltOkunur && e.KeyCode is Keys.Space) DosyaSec();
    }

    /// <summary>Bilgisayardan fotoğraf seçtirir.</summary>
    public void DosyaSec()
    {
        using var pencere = new OpenFileDialog { Filter = Fotograflar.DosyaSuzgeci, Title = "Fotoğraf seç" };
        if (pencere.ShowDialog(FindForm()) == DialogResult.OK) Yukle(pencere.FileName);
    }

    /// <summary>Dosyayı okur. Bozuksa eski fotoğraf yerinde kalır ve uyarı verilir.</summary>
    public void Yukle(string yol)
    {
        try
        {
            Fotograf = Fotograflar.DosyadanOku(yol);
            FotografDegisti?.Invoke(this, EventArgs.Empty);
        }
        catch (Entities.IsKuraliHatasi hata)
        {
            HataOlustu?.Invoke(hata.Message);
        }
    }

    protected override void OnDragEnter(DragEventArgs e)
    {
        base.OnDragEnter(e);
        _surukleniyor = e.Data?.GetDataPresent(DataFormats.FileDrop) == true;
        e.Effect = _surukleniyor ? DragDropEffects.Copy : DragDropEffects.None;
        Invalidate();
    }

    protected override void OnDragLeave(EventArgs e) { _surukleniyor = false; Invalidate(); base.OnDragLeave(e); }

    protected override void OnDragDrop(DragEventArgs e)
    {
        base.OnDragDrop(e);
        _surukleniyor = false;
        Invalidate();
        if (e.Data?.GetData(DataFormats.FileDrop) is string[] { Length: > 0 } dosyalar) Yukle(dosyalar[0]);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        var alan = new RectangleF(1, 1, Width - 3, Height - 3);
        float kose = this.Px(12);
        if (_resim != null)
        {
            g.YuvarlakDoldur(TemaYoneticisi.Karistir(r.Kart, r.IkincilMetin, 0.10), alan, kose);
            g.ResimSigdir(_resim, RectangleF.Inflate(alan, -this.Px(4), -this.Px(4)));
            g.YuvarlakCerceve(_surukleniyor ? r.Vurgu : r.Cerceve, alan, kose, _surukleniyor ? 2 : 1);
            return;
        }

        g.YuvarlakDoldur(_surukleniyor ? TemaYoneticisi.Soluk(r.Vurgu) : TemaYoneticisi.Karistir(r.Kart, r.Vurgu, 0.035), alan, kose);
        using (GraphicsPath yol = Cizim.YuvarlakYol(alan, kose))
        using (var kalem = new Pen(_surukleniyor || Focused ? r.Vurgu : r.Cerceve, 1.5f) { DashStyle = SaltOkunur ? DashStyle.Solid : DashStyle.Dash })
            g.DrawPath(kalem, yol);

        if (SaltOkunur && Height < this.Px(110)) // küçük kutuda yazıya yer yok, yalnızca ikon
        {
            float boy = Height * 0.5f;
            Ikonlar.Ciz(g, _ikon, new RectangleF((Width - boy) / 2f, (Height - boy) / 2f, boy, boy), r.Vurgu);
            return;
        }
        int ikon = Math.Min(this.Px(SaltOkunur ? 84 : 44), Height / 2), y = SaltOkunur ? (Height - ikon) / 2 - this.Px(10) : (Height - ikon) / 2 - this.Px(20);
        Ikonlar.Ciz(g, _ikon, new RectangleF((Width - ikon) / 2f, y, ikon, ikon), r.Vurgu);
        string metin = SaltOkunur ? "Fotoğraf eklenmemiş" : BosMetin;
        TextRenderer.DrawText(g, metin, Font, new Rectangle(this.Px(14), y + ikon + this.Px(8), Width - this.Px(28), this.Px(44)), r.IkincilMetin,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _resim?.Dispose();
        base.Dispose(disposing);
    }
}

/// <summary>"Etiket — değer" satırlarını iki sütun halinde gösterir (detay ekranları).</summary>
public class BilgiListesi : CizimTabani
{
    private List<(string Etiket, string Deger)> _satirlar = [];

    public BilgiListesi() => SetStyle(ControlStyles.Selectable, false);

    /// <summary>Kaç sütun yan yana dizilecek.</summary>
    [DefaultValue(1)]
    public int Sutun { get; set; } = 1;

    /// <summary>Bilgileri gösterir. Boş değerler "—" olarak görünür.</summary>
    public void Goster(params (string Etiket, string? Deger)[] satirlar)
    {
        _satirlar = satirlar.Select(s => (s.Etiket, string.IsNullOrWhiteSpace(s.Deger) ? "—" : s.Deger!)).ToList();
        YuksekligiAyarla();
    }

    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); YuksekligiAyarla(); }

    private int HucreEni => (Width - (Sutun - 1) * this.Px(16)) / Sutun;

    /// <summary>Uzun açıklamalar birden çok satıra bölünür; satırın yüksekliği en uzun yazıya göre hesaplanır.</summary>
    private int SatirBoyu(int satir)
    {
        using var font = new Font("Segoe UI Semibold", 9.75F);
        int enBuyuk = this.Px(18);
        for (int i = satir * Sutun; i < Math.Min(_satirlar.Count, (satir + 1) * Sutun); i++)
            enBuyuk = Math.Max(enBuyuk, TextRenderer.MeasureText(_satirlar[i].Deger, font, new Size(Math.Max(10, HucreEni), 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix).Height);
        return enBuyuk + this.Px(27);
    }

    private int SatirSayisi => (_satirlar.Count + Sutun - 1) / Sutun;

    private void YuksekligiAyarla()
    {
        if (_satirlar.Count > 0 && Dock is DockStyle.Top or DockStyle.None) Height = Enumerable.Range(0, SatirSayisi).Sum(SatirBoyu);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        TemaRenkleri r = TemaYoneticisi.Renk;
        using var kucuk = new Font("Segoe UI", 8.5F);
        using var kalin = new Font("Segoe UI Semibold", 9.75F);
        int y = 0;
        for (int satir = 0; satir < SatirSayisi; satir++)
        {
            int boy = SatirBoyu(satir);
            for (int s = 0; s < Sutun && satir * Sutun + s < _satirlar.Count; s++)
            {
                (string etiket, string deger) = _satirlar[satir * Sutun + s];
                int x = s * (HucreEni + this.Px(16));
                e.Graphics.Yaz(etiket, kucuk, r.IkincilMetin, new Rectangle(x, y, HucreEni, this.Px(17)));
                TextRenderer.DrawText(e.Graphics, deger, kalin, new Rectangle(x - this.Px(2), y + this.Px(17), HucreEni, boy - this.Px(18)), r.Metin,
                    TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
            y += boy;
        }
    }
}

/// <summary>Eşleşme ekranındaki karşılaştırma tablosu: her ölçüt için iki değer, puan ve uyum rengi.</summary>
public class OlcutTablosu : CizimTabani
{
    private List<EslesmeOlcutu> _olcutler = [];

    public OlcutTablosu() => SetStyle(ControlStyles.Selectable, false);

    public void Goster(List<EslesmeOlcutu> olcutler)
    {
        _olcutler = olcutler;
        Height = this.Px(30) + olcutler.Count * this.Px(40);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        using var kucuk = new Font("Segoe UI Semibold", 8.75F);
        using var kalin = new Font("Segoe UI Semibold", 9.5F);
        int olcut = this.Px(96), puan = this.Px(112), orta = (Width - olcut - puan) / 2;
        int[] x = [this.Px(8), olcut, olcut + orta, Width - puan];
        string[] basliklar = ["Ölçüt", "Kayıp bildirimi", "Bulunan eşya", "Puan"];
        for (int i = 0; i < 4; i++) g.Yaz(basliklar[i], kucuk, r.IkincilMetin, new Rectangle(x[i], 0, orta - this.Px(8), this.Px(28)));

        for (int i = 0; i < _olcutler.Count; i++)
        {
            EslesmeOlcutu o = _olcutler[i];
            (Color renk, Ikon ikon) = o.Uyum switch
            {
                UyumDurumu.Uyusuyor => (r.Basari, Ikon.OnayDaire),
                UyumDurumu.Kismen => (r.Uyari, Ikon.Bilgi),
                UyumDurumu.Uyusmuyor => (r.Hata, Ikon.Kapat),
                _ => (r.IkincilMetin, Ikon.Bilgi)
            };
            int y = this.Px(30) + i * this.Px(40), boy = this.Px(36);
            // Renge ek olarak ikon da var; renkleri ayırt edemeyen biri de sonucu anlayabilir.
            g.YuvarlakDoldur(TemaYoneticisi.Soluk(renk), new RectangleF(0, y, Width - 1, boy), this.Px(8));
            g.Yaz(o.Ad, kalin, r.Metin, new Rectangle(x[0], y, olcut - this.Px(10), boy));
            g.Yaz(Dolu(o.ArananDeger), Font, r.Metin, new Rectangle(x[1], y, orta - this.Px(8), boy));
            g.Yaz(Dolu(o.BulunanDeger), Font, r.Metin, new Rectangle(x[2], y, orta - this.Px(8), boy));
            int boyut = this.Px(18);
            Ikonlar.Ciz(g, ikon, new RectangleF(x[3], y + (boy - boyut) / 2f, boyut, boyut), renk);
            g.Yaz(o.Uyum == UyumDurumu.BilgiYok ? "Bilgi yok" : $"{o.Puan} / {o.AzamiPuan}", kalin, r.Metin, new Rectangle(x[3] + this.Px(24), y, puan - this.Px(26), boy));
        }
    }

    private static string Dolu(string metin) => metin.Length == 0 ? "—" : metin;
}

/// <summary>Vurgu rengini seçmek için renkli daireler.</summary>
public class RenkSecici : CizimTabani
{
    public RenkSecici()
    {
        Size = new Size(260, 44);
        Cursor = Cursors.Hand;
        TabStop = true;
    }

    public event Action<string>? RenkSecildi;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Secili { get; set; } = "Mor";

    private void Sec(int i)
    {
        if (i < 0 || i >= TemaYoneticisi.VurguSecenekleri.Length) return;
        Secili = TemaYoneticisi.VurguSecenekleri[i].Ad;
        Invalidate();
        RenkSecildi?.Invoke(Secili);
    }

    protected override void OnMouseClick(MouseEventArgs e) { base.OnMouseClick(e); Focus(); Sec(e.X / this.Px(46)); }

    protected override bool IsInputKey(Keys tus) => tus is Keys.Left or Keys.Right || base.IsInputKey(tus);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        int simdiki = Array.FindIndex(TemaYoneticisi.VurguSecenekleri, v => v.Ad == Secili);
        if (e.KeyCode == Keys.Right) Sec(simdiki + 1);
        else if (e.KeyCode == Keys.Left) Sec(simdiki - 1);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        for (int i = 0; i < TemaYoneticisi.VurguSecenekleri.Length; i++)
        {
            var v = TemaYoneticisi.VurguSecenekleri[i];
            Color renk = TemaYoneticisi.KoyuMu ? v.Koyu : v.Acik;
            var alan = new RectangleF(i * this.Px(46) + this.Px(4), this.Px(6), this.Px(32), this.Px(32));
            e.Graphics.YuvarlakDoldur(renk, alan, alan.Width / 2);
            if (v.Ad != Secili) continue;
            e.Graphics.YuvarlakCerceve(renk, RectangleF.Inflate(alan, this.Px(3), this.Px(3)), alan.Width / 2 + this.Px(3), 2);
            Ikonlar.Ciz(e.Graphics, Ikon.Tik, RectangleF.Inflate(alan, -this.Px(7), -this.Px(7)), TemaYoneticisi.VurguUstuMetin);
        }
    }
}

/// <summary>Giriş ekranının sol yarısı: logonun renklerinden lila zemin, logo, program adı ve slogan.</summary>
public class LogoPaneli : CizimTabani
{
    public LogoPaneli()
    {
        SetStyle(ControlStyles.Selectable, false);
        Dock = DockStyle.Left;
        Width = 460;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        g.Kaliteli();
        if (Width < 2 || Height < 2) return;
        float mx = Width / 2f, my = Height * 0.42f;
        using (var yol = new GraphicsPath())
        {
            yol.AddRectangle(ClientRectangle);
            g.LogoZemini(yol, ClientRectangle, 55f, new PointF(mx, my), this.Px(140), this.Px(48));
        }

        // Süs: halkaların üzerinde kaybolabilecek eşyaların ikonları.
        (Ikon Ikon, float Aci, int Halka)[] susler =
        [
            (Ikon.Telefon, 232, 1), (Ikon.Anahtar, 308, 1), (Ikon.Cuzdan, 128, 1), (Ikon.Saat, 52, 1), (Ikon.Canta, 270, 2), (Ikon.Gozluk, 90, 2)
        ];
        foreach ((Ikon ikon, float aci, int halka) in susler)
        {
            float yaricap = this.Px(92 + halka * 48), radyan = aci * MathF.PI / 180;
            float x = mx + yaricap * MathF.Cos(radyan), y = my + yaricap * MathF.Sin(radyan), kutu = this.Px(44), boy = this.Px(22);
            g.YuvarlakDoldur(LogoRenkleri.Mor, new RectangleF(x - kutu / 2, y - kutu / 2, kutu, kutu), this.Px(13));
            Ikonlar.Ciz(g, ikon, new RectangleF(x - boy / 2, y - boy / 2, boy, boy), LogoRenkleri.AcikLila);
        }
        float logoEni = Math.Min(this.Px(368), Width - this.Px(48)), logoBoyu = logoEni * 0.34f;
        g.ResimSigdir(Kaynaklar.Logo, new RectangleF(mx - logoEni / 2, my - logoBoyu / 2, logoEni, logoBoyu));

        using var alt = new Font("Segoe UI Semibold", 15F);
        using var slogan = new Font("Segoe UI", 11F);
        const TextFormatFlags orta = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        int ust = (int)(Height * 0.82f);
        g.Yaz("Kayıp Eşya Yönetim Sistemi", alt, LogoRenkleri.Erik, new Rectangle(0, ust, Width, this.Px(32)), orta);
        g.Yaz("Kaybolan eşyalar, yeniden buluşan sahipler.", slogan, LogoRenkleri.Erik, new Rectangle(0, ust + this.Px(36), Width, this.Px(26)), orta);
    }
}

/// <summary>Zemin rengini temadan alan panelin hangi rengi kullanacağı.</summary>
public enum PanelZemini
{
    Kart,
    ArkaPlan,
    Menu
}

/// <summary>Temaya uyan düz panel. İstenirse alt ya da üst kenarına ince çizgi çizer.</summary>
public class RenkliPanel : Panel, ITemali
{
    private PanelZemini _zemin = PanelZemini.Kart;

    public RenkliPanel()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
        TemaUygula();
    }

    [DefaultValue(PanelZemini.Kart)]
    public PanelZemini Zemin { get => _zemin; set { _zemin = value; TemaUygula(); } }

    [DefaultValue(false)]
    public bool AltCizgi { get; set; }

    [DefaultValue(false)]
    public bool UstCizgi { get; set; }

    /// <summary>İçerideki kontrollerin yerleşeceği alan. Çizgi payı ayrılıyor, yoksa üzerini kapatırlar.</summary>
    public override Rectangle DisplayRectangle
    {
        get
        {
            Rectangle alan = base.DisplayRectangle;
            if (UstCizgi) alan = new Rectangle(alan.X, alan.Y + 1, alan.Width, alan.Height - 1);
            if (AltCizgi) alan.Height -= 1;
            return alan;
        }
    }

    public void TemaUygula()
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        BackColor = _zemin switch { PanelZemini.Menu => r.Menu, PanelZemini.ArkaPlan => r.ArkaPlan, _ => r.Kart };
        if (AutoScroll) TemaYoneticisi.KaydirmaCubugunuBoya(this);
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); TemaUygula(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        using var kalem = new Pen(TemaYoneticisi.Renk.Cerceve);
        if (AltCizgi) e.Graphics.DrawLine(kalem, 0, Height - 1, Width, Height - 1);
        if (UstCizgi) e.Graphics.DrawLine(kalem, 0, 0, Width, 0);
    }
}

/// <summary>Sol menünün tepesinde logoyu, altında oturum açan kişinin adını gösterir.</summary>
public class MarkaPaneli : CizimTabani
{
    private string _altYazi = "";

    public MarkaPaneli() => SetStyle(ControlStyles.Selectable, false);

    /// <summary>Boşsa orijinal logo, doluysa bu ikon ve yanında kişi bilgisi çizilir.</summary>
    [DefaultValue(Ikon.Yok)]
    public Ikon Ikon { get; set; } = Ikon.Yok;

    public void Goster(string baslik, string altYazi)
    {
        (Text, _altYazi) = (baslik, altYazi);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        if (Ikon == Ikon.Yok)
        {
            g.ResimSigdir(Kaynaklar.Logo, new RectangleF(this.Px(6), this.Px(10), Width - this.Px(12), Height - this.Px(24)));
            return;
        }
        int kutu = this.Px(34), x = this.Px(12), sol = x + kutu + this.Px(11), orta = Height / 2;
        var alan = new RectangleF(x, (Height - kutu) / 2f, kutu, kutu);
        g.YuvarlakDoldur(LogoRenkleri.Mor, alan, kutu / 2f);
        Ikonlar.Ciz(g, Ikon, RectangleF.Inflate(alan, -this.Px(7), -this.Px(7)), Color.White);
        using var kalin = new Font("Segoe UI Semibold", 9.75F);
        using var ince = new Font("Segoe UI", 8.5F);
        g.Yaz(Text, kalin, LogoRenkleri.Erik, new Rectangle(sol, orta - this.Px(17), Width - sol - 4, this.Px(18)));
        g.Yaz(_altYazi, ince, TemaYoneticisi.Karistir(LogoRenkleri.Erik, BackColor, 0.2), new Rectangle(sol, orta + this.Px(1), Width - sol - 4, this.Px(17)));
    }
}

/// <summary>Zil düğmesine basınca açılan bildirim listesi.</summary>
public class BildirimPaneli : Kart
{
    private readonly Etiket _baslik = new() { Text = "Bildirimler", Stil = EtiketStili.AltBaslik, AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft };
    private readonly ModernButon _okundu = new() { Text = "Tümünü okundu yap", Stil = ButonStili.Saydam, Ikon = Ikon.Tik, Dock = DockStyle.Right, Width = 178 };
    private readonly KayitListesi _liste = new() { SatirBoyu = 62 };
    private readonly RenkliPanel _kaydir = new() { Dock = DockStyle.Fill, AutoScroll = true };

    public BildirimPaneli()
    {
        Padding = new Padding(16, 12, 12, 16);
        Visible = false;
        var ust = new RenkliPanel { Dock = DockStyle.Top, Height = 44 };
        ust.Controls.Add(_baslik);
        ust.Controls.Add(_okundu);
        _kaydir.Controls.Add(_liste);
        Controls.Add(_kaydir);
        Controls.Add(ust);
        _okundu.Click += (_, _) => TumuOkundu?.Invoke();
        _liste.SatirTiklandi += satir => BildirimSecildi?.Invoke((Entities.Bildirim)satir.Veri!);
    }

    public event Action? TumuOkundu;
    public event Action<Entities.Bildirim>? BildirimSecildi;

    public void Goster(List<Entities.Bildirim> bildirimler)
    {
        _okundu.Enabled = bildirimler.Any(b => !b.Okundu);
        _liste.Goster(bildirimler.Select(Satirlar.Bildirimden), "Yeni bildirim yok.");
    }
}

/// <summary>Formların içinde duran renkli açıklama kutusu (örnek: değerli eşya uyarısı).</summary>
public class BilgiKutusu : CizimTabani
{
    private bool _uyari;

    public BilgiKutusu()
    {
        SetStyle(ControlStyles.Selectable, false);
        Size = new Size(400, 60);
    }

    /// <summary>true ise turuncu uyarı, false ise mavi bilgi kutusu olur.</summary>
    [DefaultValue(false)]
    public bool Uyari { get => _uyari; set { _uyari = value; Invalidate(); } }

    protected override void OnTextChanged(EventArgs e) { base.OnTextChanged(e); Invalidate(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        Color renk = _uyari ? TemaYoneticisi.Renk.Uyari : TemaYoneticisi.Renk.Vurgu;
        var alan = new RectangleF(0.5f, 0.5f, Width - 1.5f, Height - 1.5f);
        g.YuvarlakDoldur(TemaYoneticisi.Soluk(renk), alan, this.Px(10));
        g.YuvarlakCerceve(TemaYoneticisi.Karistir(TemaYoneticisi.Renk.Kart, renk, 0.45), alan, this.Px(10));
        int ikon = this.Px(22), sol = this.Px(46);
        Ikonlar.Ciz(g, _uyari ? Ikon.Uyari : Ikon.Bilgi, new RectangleF(this.Px(13), (Height - ikon) / 2f, ikon, ikon), renk);
        var yazi = new Rectangle(sol, 0, Width - sol - this.Px(12), Height);
        Size olcu = TextRenderer.MeasureText(g, Text, Font, new Size(yazi.Width, 0), TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
        TextRenderer.DrawText(g, Text, Font, yazi with { Y = Math.Max(2, (Height - olcu.Height) / 2), Height = Height - 4 }, TemaYoneticisi.Renk.Metin,
            TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
    }
}

/// <summary>Fotoğraftan bulunan rengi küçük bir daireyle gösterir; tıklanınca o renk forma yazılır.</summary>
public class RenkOnerisi : CizimTabani
{
    private BulunanRenk? _renk;

    public RenkOnerisi()
    {
        Size = new Size(280, 40);
        Cursor = Cursors.Hand;
        Visible = false;
    }

    public event Action<string>? Kullanildi;

    public void Goster(BulunanRenk? renk)
    {
        _renk = renk;
        Visible = renk != null;
        Invalidate();
    }

    protected override void OnClick(EventArgs e)
    {
        base.OnClick(e);
        if (_renk != null) Kullanildi?.Invoke(_renk.Ad);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_renk == null) return;
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), new RectangleF(0, 0, Width - 1, Height - 1), this.Px(9));
        int cap = this.Px(20);
        var daire = new RectangleF(this.Px(10), (Height - cap) / 2f, cap, cap);
        g.YuvarlakDoldur(Color.FromArgb(_renk.R, _renk.G, _renk.B), daire, cap / 2f);
        g.YuvarlakCerceve(r.IkincilMetin, daire, cap / 2f);
        using var kalin = new Font("Segoe UI Semibold", 9F);
        g.Yaz($"Baskın renk: {_renk.Ad}", kalin, r.Metin, new Rectangle(this.Px(38), 0, Width - this.Px(100), Height));
        g.Yaz("Kullan", kalin, r.Vurgu, new Rectangle(Width - this.Px(60), 0, this.Px(50), Height), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
    }
}

/// <summary>Hakkında sekmesinde logoyu kendi lila zemininde gösteren kutu.</summary>
public class LogoKutusu : CizimTabani
{
    public LogoKutusu() => SetStyle(ControlStyles.Selectable, false);

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 20 || Height < 20) return;
        var alan = new RectangleF(0, 0, Width - 1, Height - 1);
        using GraphicsPath yol = Cizim.YuvarlakYol(alan, this.Px(16));
        e.Graphics.LogoZemini(yol, alan, 12f, new PointF(Width / 2f, Height / 2f), this.Px(180), this.Px(60));
        e.Graphics.ResimSigdir(Kaynaklar.Logo, RectangleF.Inflate(alan, -this.Px(20), -this.Px(24)));
    }
}

/// <summary>Ana sayfanın tepesindeki renkli karşılama alanı.</summary>
public class KarsilamaPaneli : CizimTabani
{
    private string _selam = "", _tarih = "";

    public KarsilamaPaneli() => SetStyle(ControlStyles.Selectable, false);

    public void Goster(string selam, string tarih)
    {
        (_selam, _tarih) = (selam, tarih);
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (Width < 20 || Height < 20) return;
        Graphics g = e.Graphics;
        var alan = new RectangleF(0, 0, Width - 1, Height - 1);
        using GraphicsPath yol = Cizim.YuvarlakYol(alan, this.Px(16));
        float logoEni = this.Px(286), logoBoyu = this.Px(94), mx = Width - logoEni / 2 - this.Px(30), my = Height / 2f;
        g.LogoZemini(yol, alan, 12f, new PointF(mx, my), this.Px(116), this.Px(46));
        g.ResimSigdir(Kaynaklar.Logo, new RectangleF(mx - logoEni / 2, my - logoBoyu / 2, logoEni, logoBoyu));

        using var buyuk = new Font("Segoe UI Semibold", 21F);
        using var orta = new Font("Segoe UI", 11F);
        using var kucuk = new Font("Segoe UI Semibold", 9.5F);
        int sol = this.Px(30), en = (int)(mx - logoEni / 2) - sol - this.Px(16), ust = Height / 2 - this.Px(52);
        g.Yaz(_tarih, kucuk, LogoRenkleri.Mor, new Rectangle(sol + 2, ust, en, this.Px(22)));
        g.Yaz(_selam, buyuk, LogoRenkleri.Erik, new Rectangle(sol, ust + this.Px(24), en, this.Px(44)));
        g.Yaz("Kaybolan eşyalar, yeniden buluşan sahipler.", orta, LogoRenkleri.Erik, new Rectangle(sol + 1, ust + this.Px(72), en, this.Px(26)));
    }
}

/// <summary>Ana sayfadaki büyük işlem kartı: ikon, başlık, kısa açıklama. Fareyle üzerine gelince renklenir.</summary>
public class IslemKarti : Button, ITemali
{
    private bool _uzerinde;
    private Color _renk = Color.Empty;

    public IslemKarti()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Size = new Size(240, 112);
        Font = new Font("Segoe UI Semibold", 12F);
        Cursor = Cursors.Hand;
    }

    [DefaultValue(Ikon.Yok)]
    public Ikon Ikon { get; set; } = Ikon.Yok;

    [DefaultValue("")]
    public string Aciklama { get; set; } = "";

    /// <summary>İkon kutusunun rengi. Sayfa, temaya göre verir.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color Renk { get => _renk; set { _renk = value; Invalidate(); } }

    public void TemaUygula() => Invalidate();

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        Color renk = _renk.IsEmpty ? r.Vurgu : _renk;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();
        int golge = this.Px(4), kutu = this.Px(50), ikon = this.Px(26);
        var alan = new RectangleF(golge / 2f + 0.5f, 0.5f, Width - golge - 1.5f, Height - golge - 1.5f);
        g.Golge(alan, this.Px(14), _uzerinde ? golge * 1.4f : golge);
        g.YuvarlakDoldur(_uzerinde ? TemaYoneticisi.Karistir(r.Kart, renk, 0.07) : r.Kart, alan, this.Px(14));
        g.YuvarlakCerceve(_uzerinde || (Focused && ShowFocusCues) ? renk : r.Cerceve, alan, this.Px(14), _uzerinde ? 1.5f : 1);

        var ikonKutusu = new RectangleF(this.Px(18), (Height - golge - kutu) / 2f, kutu, kutu);
        g.YuvarlakDoldur(renk, ikonKutusu, this.Px(14));
        Ikonlar.Ciz(g, Ikon, RectangleF.Inflate(ikonKutusu, -(kutu - ikon) / 2f, -(kutu - ikon) / 2f), TemaYoneticisi.VurguUstuMetin);

        int x = this.Px(82), en = Width - x - this.Px(12), orta = (Height - golge) / 2;
        using var ince = new Font("Segoe UI", 9F);
        g.Yaz(Text, Font, r.Metin, new Rectangle(x, orta - this.Px(25), en, this.Px(26)));
        TextRenderer.DrawText(g, Aciklama, ince, new Rectangle(x, orta + this.Px(3), en, this.Px(34)), r.IkincilMetin,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | TextFormatFlags.NoPadding);
    }
}
