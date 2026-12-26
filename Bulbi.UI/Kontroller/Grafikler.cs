using System.Drawing.Drawing2D;
using Bulbi.BLL;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Kontroller;

/// <summary>Grafiklerin ortak ana sınıfı: tema, titreme önleme ve büyüyerek açılma animasyonu.</summary>
public abstract class GrafikTabani : Control, ITemali
{
    /// <summary>0'dan 1'e giden animasyon değeri. Çubuklar bu oranda çizilir.</summary>
    protected float Ilerleme { get; private set; } = 1;

    protected GrafikTabani()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        SetStyle(ControlStyles.Selectable, false);
        Font = new Font("Segoe UI", 9F);
        Dock = DockStyle.Fill;
    }

    /// <summary>Kategori grafiklerinde sırayla kullanılan renkler.</summary>
    protected static Color SiraRengi(int i)
    {
        Color[] renkler =
        [
            TemaYoneticisi.Renk.Vurgu, Color.FromArgb(14, 165, 233), Color.FromArgb(16, 185, 129), Color.FromArgb(245, 158, 11),
            Color.FromArgb(236, 72, 153), Color.FromArgb(79, 70, 229), Color.FromArgb(148, 163, 184)
        ];
        return renkler[i % renkler.Length];
    }

    public void TemaUygula() => Invalidate();

    protected void AnimasyonuBaslat() => Animasyon.Oynat(this, 550, t => { Ilerleme = t; Invalidate(); });

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(ModernButon.ZeminRengi(this));
        e.Graphics.Kaliteli();
        if (Width > 20 && Height > 20) Ciz(e.Graphics);
    }

    protected abstract void Ciz(Graphics g);

    protected void VeriYok(Graphics g) => g.Yaz("Bu aralıkta kayıt yok.", Font, TemaYoneticisi.Renk.IkincilMetin, ClientRectangle,
        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
}

/// <summary>Bulunan ve teslim edilen eşyaların zamana göre sütun ya da çizgi grafiği.</summary>
public class HareketGrafigi : GrafikTabani
{
    private List<HareketNoktasi> _noktalar = [];
    private bool _cizgi;
    private int _fareX = -1;

    public void Goster(List<HareketNoktasi> noktalar, bool cizgi)
    {
        (_noktalar, _cizgi) = (noktalar, cizgi);
        AnimasyonuBaslat();
    }

    protected override void OnMouseMove(MouseEventArgs e) { _fareX = e.X; Invalidate(); base.OnMouseMove(e); }
    protected override void OnMouseLeave(EventArgs e) { _fareX = -1; Invalidate(); base.OnMouseLeave(e); }

    protected override void Ciz(Graphics g)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;

        // Üstteki açıklama: hangi renk neyi gösteriyor?
        int x0 = 0;
        foreach ((string ad, Color renk) in new[] { ("Bulunan", r.Vurgu), ("Teslim edilen", r.Basari) })
        {
            g.YuvarlakDoldur(renk, new RectangleF(x0, this.Px(6), this.Px(10), this.Px(10)), this.Px(3));
            int en = TextRenderer.MeasureText(g, ad, Font, Size.Empty, TextFormatFlags.NoPadding).Width;
            g.Yaz(ad, Font, r.IkincilMetin, new Rectangle(x0 + this.Px(15), 0, en + 4, this.Px(22)));
            x0 += en + this.Px(36);
        }
        if (_noktalar.All(n => n.Bulunan + n.TeslimEdilen == 0)) { VeriYok(g); return; }

        var alan = new Rectangle(this.Px(26), this.Px(34), Width - this.Px(30), Height - this.Px(60));
        int enCok = Math.Max(1, _noktalar.Max(n => Math.Max(n.Bulunan, n.TeslimEdilen)));
        int adim = Math.Max(1, (int)Math.Ceiling(enCok / 4.0));
        int tavan = (int)Math.Ceiling(enCok / (double)adim) * adim;

        // Yatay kılavuz çizgileri ve soldaki sayılar.
        using (var kalem = new Pen(r.Cerceve))
            for (int d = 0; d <= tavan; d += adim)
            {
                float y = alan.Bottom - (float)d / tavan * alan.Height;
                g.DrawLine(kalem, alan.X, y, alan.Right, y);
                g.Yaz(d.ToString(), Font, r.IkincilMetin, new Rectangle(0, (int)y - this.Px(9), this.Px(20), this.Px(18)), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            }

        float dilim = alan.Width / (float)_noktalar.Count;
        int etiketAtla = Math.Max(1, (int)Math.Ceiling(this.Px(50) / dilim)); // etiketler üst üste binmesin
        int secili = _fareX < alan.X || _fareX >= alan.Right ? -1 : Math.Min(_noktalar.Count - 1, (int)((_fareX - alan.X) / dilim));

        float Y(int deger) => alan.Bottom - deger / (float)tavan * alan.Height * Ilerleme;

        for (int i = 0; i < _noktalar.Count; i++)
        {
            float orta = alan.X + dilim * (i + 0.5f);
            if (i == secili)
            {
                using var golge = new SolidBrush(Color.FromArgb(TemaYoneticisi.KoyuMu ? 30 : 16, r.Vurgu));
                g.FillRectangle(golge, alan.X + dilim * i, alan.Y, dilim, alan.Height);
            }
            if (!_cizgi)
            {
                float cubuk = Math.Min(this.Px(16), dilim * 0.34f);
                Cubuk(g, r.Vurgu, orta - cubuk - 1, Y(_noktalar[i].Bulunan), cubuk, alan.Bottom);
                Cubuk(g, r.Basari, orta + 1, Y(_noktalar[i].TeslimEdilen), cubuk, alan.Bottom);
            }
            if (i % etiketAtla == 0)
                g.Yaz(_noktalar[i].Etiket, Font, r.IkincilMetin, new Rectangle((int)(orta - this.Px(35)), alan.Bottom + this.Px(4), this.Px(70), this.Px(20)),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        if (_cizgi)
        {
            Cizgi(g, r.Vurgu, alan, _noktalar.Select((n, i) => new PointF(alan.X + dilim * (i + 0.5f), Y(n.Bulunan))).ToArray());
            Cizgi(g, r.Basari, alan, _noktalar.Select((n, i) => new PointF(alan.X + dilim * (i + 0.5f), Y(n.TeslimEdilen))).ToArray());
        }
        if (secili >= 0) IpucuCiz(g, alan, alan.X + dilim * (secili + 0.5f), _noktalar[secili]);
    }

    private void Cubuk(Graphics g, Color renk, float x, float y, float en, float taban)
    {
        if (taban - y < 1) return;
        var alan = new RectangleF(x, y, en, taban - y);
        g.YuvarlakDoldur(renk, alan, Math.Min(this.Px(4), en / 2));
        using var firca = new SolidBrush(renk);
        g.FillRectangle(firca, x, Math.Max(y, taban - this.Px(4)), en, Math.Min(this.Px(4), taban - y)); // tabanı düz olsun
    }

    private void Cizgi(Graphics g, Color renk, Rectangle alan, PointF[] noktalar)
    {
        if (noktalar.Length > 1)
        {
            using (var dolgu = new GraphicsPath())
            {
                dolgu.AddLines(noktalar);
                dolgu.AddLine(noktalar[^1], new PointF(noktalar[^1].X, alan.Bottom));
                dolgu.AddLine(new PointF(noktalar[^1].X, alan.Bottom), new PointF(noktalar[0].X, alan.Bottom));
                using var firca = new SolidBrush(Color.FromArgb(28, renk));
                g.FillPath(firca, dolgu);
            }
            using var kalem = new Pen(renk, this.Px(2)) { LineJoin = LineJoin.Round };
            g.DrawLines(kalem, noktalar);
        }
        float cap = noktalar.Length > 40 ? 0 : this.Px(6);
        foreach (PointF n in noktalar) g.YuvarlakDoldur(renk, new RectangleF(n.X - cap / 2, n.Y - cap / 2, cap, cap), cap / 2);
    }

    /// <summary>Farenin üzerindeki günün sayılarını küçük bir kutuda gösterir.</summary>
    private void IpucuCiz(Graphics g, Rectangle alan, float x, HareketNoktasi n)
    {
        string metin = $"{n.Etiket}   Bulunan: {n.Bulunan}   Teslim: {n.TeslimEdilen}";
        int en = TextRenderer.MeasureText(g, metin, Font, Size.Empty, TextFormatFlags.NoPadding).Width + this.Px(20);
        var kutu = new Rectangle((int)Math.Clamp(x - en / 2f, 0, Math.Max(0, Width - en - 1)), Math.Max(0, alan.Y - this.Px(6)), en, this.Px(26));
        g.YuvarlakDoldur(TemaYoneticisi.KoyuMu ? Color.FromArgb(226, 232, 240) : Color.FromArgb(42, 16, 48), kutu, this.Px(7));
        g.Yaz(metin, Font, TemaYoneticisi.KoyuMu ? Color.FromArgb(15, 23, 42) : Color.White, kutu, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

/// <summary>Halka grafik: kategorilerin payları ve yanında açıklama listesi.</summary>
public class HalkaGrafik : GrafikTabani
{
    private List<Dagilim> _dilimler = [];

    /// <summary>En büyük 6 dilimi gösterir, kalanları "Diğerleri" altında toplar.</summary>
    public void Goster(List<Dagilim> dagilim)
    {
        _dilimler = dagilim.Count <= 7 ? dagilim : [.. dagilim.Take(6), new Dagilim("Diğerleri", dagilim.Skip(6).Sum(d => d.Adet))];
        AnimasyonuBaslat();
    }

    protected override void Ciz(Graphics g)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        int toplam = _dilimler.Sum(d => d.Adet);
        if (toplam == 0) { VeriYok(g); return; }

        int cap = Math.Min(Height - this.Px(10), (int)(Width * 0.44));
        float kalinlik = cap * 0.17f;
        var halka = new RectangleF(kalinlik / 2 + 1, (Height - cap) / 2f + kalinlik / 2, cap - kalinlik, cap - kalinlik);

        float aci = -90; // saat 12 yönünden başla
        for (int i = 0; i < _dilimler.Count; i++)
        {
            float pay = 360f * _dilimler[i].Adet / toplam * Ilerleme;
            using var kalem = new Pen(SiraRengi(i), kalinlik);
            float bosluk = _dilimler.Count > 1 ? Math.Min(1.6f, pay / 3) : 0;
            g.DrawArc(kalem, halka, aci + bosluk / 2, Math.Max(0.1f, pay - bosluk));
            aci += pay;
        }
        using var buyuk = new Font("Segoe UI Semibold", 20F);
        const TextFormatFlags orta = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        int merkezY = Height / 2;
        g.Yaz(toplam.ToString(), buyuk, r.Metin, new Rectangle(0, merkezY - this.Px(27), cap, this.Px(36)), orta);
        g.Yaz("eşya", Font, r.IkincilMetin, new Rectangle(0, merkezY + this.Px(8), cap, this.Px(18)), orta);

        // Sağdaki açıklama listesi.
        int satir = Math.Min(this.Px(28), (Height - this.Px(4)) / _dilimler.Count);
        int x = cap + this.Px(20), y = (Height - satir * _dilimler.Count) / 2;
        for (int i = 0; i < _dilimler.Count; i++, y += satir)
        {
            g.YuvarlakDoldur(SiraRengi(i), new RectangleF(x, y + (satir - this.Px(10)) / 2f, this.Px(10), this.Px(10)), this.Px(3));
            g.Yaz(_dilimler[i].Ad, Font, r.Metin, new Rectangle(x + this.Px(16), y, Width - x - this.Px(76), satir));
            g.Yaz($"{_dilimler[i].Adet}  (%{Math.Round(100.0 * _dilimler[i].Adet / toplam)})", Font, r.IkincilMetin,
                new Rectangle(Width - this.Px(62), y, this.Px(60), satir), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>Yatay çubuk listesi (örnek: en yoğun konumlar).</summary>
public class YatayCubuklar : GrafikTabani
{
    private List<Dagilim> _satirlar = [];

    public void Goster(List<Dagilim> satirlar, int enFazla = 7)
    {
        _satirlar = satirlar.Take(enFazla).ToList();
        AnimasyonuBaslat();
    }

    protected override void Ciz(Graphics g)
    {
        if (_satirlar.Count == 0) { VeriYok(g); return; }
        TemaRenkleri r = TemaYoneticisi.Renk;
        int enCok = _satirlar.Max(s => s.Adet), satir = Math.Min(this.Px(36), Height / _satirlar.Count);
        int etiket = Math.Min(this.Px(130), Width / 3), y = 0;
        foreach (Dagilim s in _satirlar)
        {
            g.Yaz(s.Ad, Font, r.Metin, new Rectangle(0, y, etiket - this.Px(8), satir));
            float boy = this.Px(12), tam = Width - etiket - this.Px(34), en = tam * s.Adet / enCok * Ilerleme;
            g.YuvarlakDoldur(TemaYoneticisi.Karistir(r.Kart, r.Cerceve, 0.6), new RectangleF(etiket, y + (satir - boy) / 2, tam, boy), boy / 2);
            g.YuvarlakDoldur(r.Vurgu, new RectangleF(etiket, y + (satir - boy) / 2, Math.Max(boy, en), boy), boy / 2);
            g.Yaz(s.Adet.ToString(), Font, r.Metin, new Rectangle(Width - this.Px(28), y, this.Px(26), satir), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            y += satir;
        }
    }
}

/// <summary>Yüzdeyi halka biçiminde gösterir (başarı oranı, depo doluluğu).</summary>
public class IlerlemeHalkasi : GrafikTabani
{
    private int _yuzde;
    private string _baslik = "", _aciklama = "";
    private Color? _renk;

    public void Goster(int yuzde, string baslik, string aciklama, Color? renk = null)
    {
        (_yuzde, _baslik, _aciklama, _renk) = (Math.Clamp(yuzde, 0, 100), baslik, aciklama, renk);
        AnimasyonuBaslat();
    }

    protected override void Ciz(Graphics g)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        int cap = Math.Min(Height - this.Px(8), Math.Min(this.Px(120), (int)(Width * 0.46)));
        float kalinlik = cap * 0.12f;
        var halka = new RectangleF(kalinlik / 2 + 1, (Height - cap) / 2f + kalinlik / 2, cap - kalinlik, cap - kalinlik);
        using (var zemin = new Pen(TemaYoneticisi.Karistir(r.Kart, r.Cerceve, 0.8), kalinlik)) g.DrawEllipse(zemin, halka);
        if (_yuzde > 0)
        {
            using var kalem = new Pen(_renk ?? r.Vurgu, kalinlik) { StartCap = LineCap.Round, EndCap = LineCap.Round };
            g.DrawArc(kalem, halka, -90, Math.Max(0.1f, 360f * _yuzde / 100 * Ilerleme));
        }
        using var buyuk = new Font("Segoe UI Semibold", 15F);
        g.Yaz($"%{(int)Math.Round(_yuzde * Ilerleme)}", buyuk, r.Metin, new Rectangle(0, 0, cap, Height), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

        using var kalin = new Font("Segoe UI Semibold", 10.5F);
        int x = cap + this.Px(16);
        g.Yaz(_baslik, kalin, r.Metin, new Rectangle(x, Height / 2 - this.Px(26), Width - x, this.Px(24)));
        TextRenderer.DrawText(g, _aciklama, Font, new Rectangle(x, Height / 2, Width - x, this.Px(52)), r.IkincilMetin,
            TextFormatFlags.WordBreak | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);
    }
}

/// <summary>Düz ilerleme çubuğu (eşleşme yüzdesi, depo doluluğu).</summary>
public class IlerlemeCubugu : GrafikTabani
{
    private int _yuzde;
    private Color? _renk;

    public IlerlemeCubugu()
    {
        Dock = DockStyle.None;
        Size = new Size(200, 12);
    }

    public void Goster(int yuzde, Color? renk = null)
    {
        (_yuzde, _renk) = (Math.Clamp(yuzde, 0, 100), renk);
        AnimasyonuBaslat();
    }

    // Çubuk ince olduğu için ana sınıftaki "20 pikselden büyükse çiz" kuralı yerine kendi çizimini yapar.
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(ModernButon.ZeminRengi(this));
        e.Graphics.Kaliteli();
        Ciz(e.Graphics);
    }

    protected override void Ciz(Graphics g)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        float boy = Height - 1;
        g.YuvarlakDoldur(TemaYoneticisi.Karistir(r.Kart, r.Cerceve, 0.9), new RectangleF(0, 0, Width - 1, boy), boy / 2);
        if (_yuzde > 0) g.YuvarlakDoldur(_renk ?? r.Vurgu, new RectangleF(0, 0, Math.Max(boy, (Width - 1) * _yuzde / 100f * Ilerleme), boy), boy / 2);
    }
}

/// <summary>Ana sayfadaki sayı kartı: ikon, büyük sayı, başlık ve haftalık değişim. Tıklanabilir.</summary>
public class IstatistikKarti : GrafikTabani
{
    private Ikon _ikon;
    private Color _renk;
    private string _baslik = "", _altMetin = "";
    private int _deger, _onceki;
    private bool _uzerinde;

    public IstatistikKarti()
    {
        SetStyle(ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
        Margin = new Padding(0, 0, 16, 0);
    }

    public void Goster(Ikon ikon, Color renk, string baslik, int deger, string altMetin)
    {
        _onceki = _deger;
        (_ikon, _renk, _baslik, _deger, _altMetin) = (ikon, renk, baslik, deger, altMetin);
        AccessibleName = $"{baslik}: {deger}"; // ekran okuyucular için
        AnimasyonuBaslat();
    }

    protected override void OnMouseEnter(EventArgs e) { _uzerinde = true; Invalidate(); base.OnMouseEnter(e); }
    protected override void OnMouseLeave(EventArgs e) { _uzerinde = false; Invalidate(); base.OnMouseLeave(e); }
    protected override void OnGotFocus(EventArgs e) { Invalidate(); base.OnGotFocus(e); }
    protected override void OnLostFocus(EventArgs e) { Invalidate(); base.OnLostFocus(e); }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Enter or Keys.Space) OnClick(EventArgs.Empty);
    }

    protected override void Ciz(Graphics g)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        int golge = this.Px(4);
        var alan = new RectangleF(golge / 2f + 0.5f, 0.5f, Width - golge - 1.5f, Height - golge - 1.5f);
        g.Golge(alan, this.Px(12), _uzerinde ? golge * 1.4f : golge);
        g.YuvarlakDoldur(r.Kart, alan, this.Px(12));
        g.YuvarlakCerceve(_uzerinde || Focused ? _renk : r.Cerceve, alan, this.Px(12), _uzerinde || Focused ? 1.4f : 1);

        int kutu = this.Px(46), ikon = this.Px(24), x = this.Px(18);
        var ikonKutusu = new RectangleF(alan.Right - kutu - this.Px(16), this.Px(18), kutu, kutu);
        g.YuvarlakDoldur(TemaYoneticisi.Soluk(_renk), ikonKutusu, this.Px(12));
        Ikonlar.Ciz(g, _ikon, RectangleF.Inflate(ikonKutusu, -(kutu - ikon) / 2f, -(kutu - ikon) / 2f), _renk);

        using var baslikYazi = new Font("Segoe UI", 10F);
        using var sayiYazi = new Font("Segoe UI Semibold", 23F);
        int sagSinir = (int)ikonKutusu.X - x - this.Px(6);
        g.Yaz(_baslik, baslikYazi, r.IkincilMetin, new Rectangle(x, this.Px(16), sagSinir, this.Px(22)));
        int gorunen = (int)Math.Round(_onceki + (_deger - _onceki) * Ilerleme); // sayı eskisinden yenisine doğru artar
        g.Yaz(gorunen.ToString(), sayiYazi, r.Metin, new Rectangle(x - 1, this.Px(37), sagSinir, this.Px(42)));
        g.Yaz(_altMetin, Font, r.IkincilMetin, new Rectangle(x, this.Px(84), Width - x * 2, this.Px(20)));
    }
}
