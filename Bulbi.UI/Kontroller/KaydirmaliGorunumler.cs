using System.ComponentModel;
using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Kontroller;

/// <summary>
/// Kaydırma çubuğu olan, içeriğini kendisi çizen görünümlerin ortak sınıfı.
/// Yüzlerce küçük kontrol oluşturmak yerine tek kontrol yalnızca ekranda görünen kısmı çizer; bu yüzden hızlıdır.
/// </summary>
public class KaydirmaliGorunum : ScrollableControl, ITemali
{
    public KaydirmaliGorunum()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
        AutoScroll = true;
        TabStop = true;
        Font = new Font("Segoe UI", 9F);
    }

    public virtual void TemaUygula()
    {
        TemaYoneticisi.KaydirmaCubugunuBoya(this);
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); TemaUygula(); }

    // Fareyle üzerine gelince tekerlek hemen çalışsın diye odağı alıyoruz.
    protected override void OnMouseDown(MouseEventArgs e) { Focus(); base.OnMouseDown(e); }
    protected override void OnScroll(ScrollEventArgs e) { base.OnScroll(e); Invalidate(); }
    protected override void OnMouseWheel(MouseEventArgs e) { base.OnMouseWheel(e); Invalidate(); }

    /// <summary>İçeriğin toplam yüksekliği; kaydırma çubuğu buna göre ayarlanır.</summary>
    protected void IcerikBoyu(int boy)
    {
        if (AutoScrollMinSize.Height != boy) AutoScrollMinSize = new Size(0, boy);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.Clear(ModernButon.ZeminRengi(this));
        e.Graphics.Kaliteli();
    }
}

/// <summary>Eşyaları fotoğraflı kartlar halinde gösterir.</summary>
public class KartGorunumu : KaydirmaliGorunum
{
    private List<KayipEsya> _esyalar = [];
    private int _uzerinde = -1, _secili = -1;
    private Point _fare;

    public event Action<KayipEsya>? DetayIstendi;
    public event Action<KayipEsya>? TeslimIstendi;

    public void Goster(List<KayipEsya> esyalar)
    {
        _esyalar = esyalar;
        _uzerinde = _secili = -1;
        Yerlestir();
        Invalidate();
    }

    // Ekrana kaç kart sığıyorsa o kadar sütun; kalan boşluk kartlara paylaştırılır.
    private int Bosluk => this.Px(16);
    private int SutunSayisi => Math.Max(1, (ClientSize.Width + Bosluk) / (this.Px(226) + Bosluk));
    private int KartEni => (ClientSize.Width - this.Px(6) - (SutunSayisi - 1) * Bosluk) / SutunSayisi;
    private int KartBoyu => this.Px(318);

    private void Yerlestir() => IcerikBoyu((_esyalar.Count + SutunSayisi - 1) / SutunSayisi * (KartBoyu + Bosluk));

    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Yerlestir(); }

    private Rectangle KartAlani(int i) => new(
        i % SutunSayisi * (KartEni + Bosluk) + 1,
        i / SutunSayisi * (KartBoyu + Bosluk) + AutoScrollPosition.Y + 1, KartEni, KartBoyu);

    private Rectangle DetayAlani(Rectangle k) => new(k.X + this.Px(12), k.Bottom - this.Px(46), (k.Width - this.Px(32)) / 2, this.Px(34));
    private Rectangle TeslimAlani(Rectangle k) => new(k.X + this.Px(20) + (k.Width - this.Px(32)) / 2, k.Bottom - this.Px(46), (k.Width - this.Px(32)) / 2, this.Px(34));

    private int KartBul(Point nokta)
    {
        for (int i = 0; i < _esyalar.Count; i++)
            if (KartAlani(i).Contains(nokta)) return i;
        return -1;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        _fare = e.Location;
        _uzerinde = KartBul(e.Location);
        Cursor = _uzerinde >= 0 ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e) { _uzerinde = -1; _fare = new Point(-1, -1); Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = KartBul(e.Location);
        if (i < 0 || e.Button != MouseButtons.Left) return;
        _secili = i;
        Invalidate();
        if (TeslimAlani(KartAlani(i)).Contains(e.Location)) TeslimIstendi?.Invoke(_esyalar[i]);
        else DetayIstendi?.Invoke(_esyalar[i]);
    }

    protected override bool IsInputKey(Keys tus) => tus is Keys.Left or Keys.Right or Keys.Up or Keys.Down || base.IsInputKey(tus);

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        int adim = e.KeyCode switch { Keys.Right => 1, Keys.Left => -1, Keys.Down => SutunSayisi, Keys.Up => -SutunSayisi, _ => 0 };
        if (adim != 0 && _esyalar.Count > 0)
        {
            _secili = Math.Clamp(_secili + adim, 0, _esyalar.Count - 1);
            Rectangle k = KartAlani(_secili);
            // Seçilen kart ekranın dışındaysa oraya kaydır.
            if (k.Y < 0 || k.Bottom > ClientSize.Height) AutoScrollPosition = new Point(0, _secili / SutunSayisi * (KartBoyu + Bosluk));
            Invalidate();
        }
        else if (e.KeyCode == Keys.Enter && _secili >= 0) DetayIstendi?.Invoke(_esyalar[_secili]);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        for (int i = 0; i < _esyalar.Count; i++)
        {
            Rectangle k = KartAlani(i);
            if (k.Bottom >= 0 && k.Y <= ClientSize.Height) KartCiz(e.Graphics, k, _esyalar[i], i);
        }
    }

    private void KartCiz(Graphics g, Rectangle k, KayipEsya esya, int i)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        float kose = this.Px(12);
        g.Golge(k, kose, this.Px(i == _uzerinde ? 7 : 4));
        g.YuvarlakDoldur(r.Kart, k, kose);
        g.YuvarlakCerceve(i == _secili || i == _uzerinde ? r.Vurgu : r.Cerceve, k, kose);

        var foto = new Rectangle(k.X + this.Px(10), k.Y + this.Px(10), k.Width - this.Px(20), this.Px(126));
        if (Fotograflar.Kucuk(esya.Fotograf) is { } resim) g.ResimKapla(resim, foto, this.Px(9));
        else
        {
            g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), foto, this.Px(9));
            int boy = this.Px(54);
            Ikonlar.Ciz(g, Ikonlar.Kategoriden(esya.Kategori), new RectangleF(foto.X + (foto.Width - boy) / 2f, foto.Y + (foto.Height - boy) / 2f, boy, boy), r.Vurgu);
        }

        using var ad = new Font("Segoe UI Semibold", 10.5F);
        int x = k.X + this.Px(14), en = k.Width - this.Px(28), y = foto.Bottom + this.Px(8);
        g.Yaz(esya.Ad, ad, r.Metin, new Rectangle(x, y, en, this.Px(22)));
        g.Yaz($"{esya.KayitNo}  •  {esya.Kategori}", Font, r.IkincilMetin, new Rectangle(x, y + this.Px(23), en, this.Px(18)));
        g.Yaz($"{esya.BulunmaTarihi:dd.MM.yyyy}  •  {esya.Konum}", Font, r.IkincilMetin, new Rectangle(x, y + this.Px(42), en, this.Px(18)));

        RozetDegeri durum = RozetDegeri.Durumdan(esya), tur = RozetDegeri.Turden(esya);
        Rectangle ilk = Rozet.Ciz(g, this, durum.Metin, durum.Renk(), new Point(x, y + this.Px(67)), durum.Ikon);
        // Tür etiketi dar kartta sığmayabilir; o zaman yalnızca ikonlu kısa hali çizilir.
        string kisa = esya.KimlikNoZorunlu ? "Değerli" : "Standart";
        Rozet.Ciz(g, this, kisa, tur.Renk(), new Point(ilk.Right + this.Px(6), y + this.Px(67)), tur.Ikon);

        bool uygun = esya.Durum == EsyaDurumu.Bulundu;
        Dugme(g, DetayAlani(k), "Detay", Ikon.Goz, false, true);
        Dugme(g, TeslimAlani(k), "Teslim Et", Ikon.Teslim, true, uygun);
    }

    private void Dugme(Graphics g, Rectangle alan, string yazi, Ikon ikon, bool dolu, bool uygun)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        bool uzerinde = alan.Contains(_fare);
        Color zemin = dolu && uygun ? (uzerinde ? r.VurguKoyu : r.Vurgu) : uzerinde ? TemaYoneticisi.Soluk(r.Vurgu) : r.Kart;
        Color renk = dolu && uygun ? TemaYoneticisi.VurguUstuMetin : uygun ? r.Metin : TemaYoneticisi.Karistir(r.Kart, r.IkincilMetin, 0.6);
        g.YuvarlakDoldur(zemin, alan, this.Px(8));
        if (!(dolu && uygun)) g.YuvarlakCerceve(r.Cerceve, alan, this.Px(8));
        using var font = new Font("Segoe UI Semibold", 9F);
        int boy = this.Px(15), en = TextRenderer.MeasureText(g, yazi, font, Size.Empty, TextFormatFlags.NoPadding).Width, x = alan.X + (alan.Width - en - boy - this.Px(5)) / 2;
        Ikonlar.Ciz(g, ikon, new RectangleF(x, alan.Y + (alan.Height - boy) / 2f, boy, boy), renk);
        g.Yaz(yazi, font, renk, new Rectangle(x + boy + this.Px(5), alan.Y, en + 4, alan.Height));
    }
}

/// <summary>Depodaki dolapları ve bölmeleri çizer. Boş, dolu ve değerli bölmeler renk + yazı + ikonla ayrılır.</summary>
public class DepoGorunumu : KaydirmaliGorunum
{
    private List<BolmeDurumu> _bolmeler = [];
    private readonly Dictionary<string, Rectangle> _alanlar = []; // bölme kodu -> ekrandaki yeri
    private string? _uzerinde;
    private bool? _dolu;

    public event Action<BolmeDurumu>? BolmeSecildi;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string? SeciliKod { get; set; }

    /// <summary>dolu: null ise hepsi, true ise yalnızca dolu, false ise yalnızca boş bölmeler gösterilir.</summary>
    public void Goster(List<BolmeDurumu> bolmeler, bool? dolu)
    {
        (_bolmeler, _dolu) = (bolmeler, dolu);
        Yerlestir();
        Invalidate();
    }

    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Yerlestir(); }

    /// <summary>Geniş ekranda iki dolap yan yana, dar ekranda alt alta dizilir.</summary>
    private void Yerlestir()
    {
        _alanlar.Clear();
        int bosluk = this.Px(16), yanYana = ClientSize.Width > this.Px(760) ? 2 : 1;
        int dolapEni = (ClientSize.Width - this.Px(8) - (yanYana - 1) * bosluk) / yanYana;
        int hucreEni = (dolapEni - this.Px(32) - 3 * this.Px(8)) / 4, hucreBoyu = this.Px(66);
        int[] y = new int[yanYana];
        foreach (var dolap in _bolmeler.GroupBy(b => b.Bolme.Dolap).OrderBy(d => d.Key.Length).ThenBy(d => d.Key))
        {
            List<BolmeDurumu> gorunen = dolap.Where(b => _dolu == null || b.Dolu == _dolu).ToList();
            int sutun = Array.IndexOf(y, y.Min()), satir = Math.Max(1, (gorunen.Count + 3) / 4);
            int boy = this.Px(58) + satir * (hucreBoyu + this.Px(8)) + this.Px(8);
            var kutu = new Rectangle(sutun * (dolapEni + bosluk) + 1, y[sutun] + 1, dolapEni, boy);
            _alanlar["*" + dolap.Key] = kutu; // başında yıldız olanlar dolabın kendi çerçevesi
            for (int i = 0; i < gorunen.Count; i++)
                _alanlar[gorunen[i].Bolme.Kod] = new Rectangle(
                    kutu.X + this.Px(16) + i % 4 * (hucreEni + this.Px(8)), kutu.Y + this.Px(50) + i / 4 * (hucreBoyu + this.Px(8)), hucreEni, hucreBoyu);
            y[sutun] += boy + bosluk;
        }
        IcerikBoyu(y.Max());
    }

    private Rectangle Kaydir(Rectangle alan) => alan with { Y = alan.Y + AutoScrollPosition.Y };

    private BolmeDurumu? Bul(Point nokta) => _bolmeler.FirstOrDefault(b => _alanlar.TryGetValue(b.Bolme.Kod, out Rectangle a) && Kaydir(a).Contains(nokta));

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        string? kod = Bul(e.Location)?.Bolme.Kod;
        if (kod == _uzerinde) return;
        _uzerinde = kod;
        Cursor = kod != null ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e) { _uzerinde = null; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (Bul(e.Location) is not { } bolme) return;
        SeciliKod = bolme.Bolme.Kod;
        Invalidate();
        BolmeSecildi?.Invoke(bolme);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        using var baslik = new Font("Segoe UI Semibold", 12F);
        using var kod = new Font("Segoe UI Semibold", 10.5F);
        using var kucuk = new Font("Segoe UI", 8.5F);

        foreach ((string ad, Rectangle alan) in _alanlar.Where(a => a.Key[0] == '*'))
        {
            Rectangle k = Kaydir(alan);
            var bolmeler = _bolmeler.Where(b => "*" + b.Bolme.Dolap == ad).ToList();
            g.Golge(k, this.Px(12), this.Px(4));
            g.YuvarlakDoldur(r.Kart, k, this.Px(12));
            g.YuvarlakCerceve(r.Cerceve, k, this.Px(12));
            int ikon = this.Px(20);
            Ikonlar.Ciz(g, Ikon.Depo, new RectangleF(k.X + this.Px(16), k.Y + this.Px(15), ikon, ikon), r.Vurgu);
            g.Yaz($"{ad[1..]} Dolabı", baslik, r.Metin, new Rectangle(k.X + this.Px(43), k.Y + this.Px(11), k.Width / 2, this.Px(28)));
            g.Yaz($"{bolmeler.Count(b => b.Dolu)} / {bolmeler.Count} dolu", kucuk, r.IkincilMetin, new Rectangle(k.Right - this.Px(130), k.Y + this.Px(11), this.Px(114), this.Px(28)), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
            if (_dolu != null && !bolmeler.Any(b => b.Dolu == _dolu))
                g.Yaz(_dolu == true ? "Bu dolapta dolu bölme yok." : "Bu dolapta boş bölme yok.", kucuk, r.IkincilMetin, new Rectangle(k.X + this.Px(16), k.Y + this.Px(50), k.Width - this.Px(32), this.Px(50)));
        }

        foreach (BolmeDurumu b in _bolmeler)
        {
            if (!_alanlar.TryGetValue(b.Bolme.Kod, out Rectangle alan)) continue;
            Rectangle k = Kaydir(alan);
            if (k.Bottom < 0 || k.Y > ClientSize.Height) continue;
            bool degerli = b.Esya?.KimlikNoZorunlu == true;
            Color renk = !b.Dolu ? r.Basari : degerli ? r.Hata : r.Uyari;
            Color zemin = TemaYoneticisi.Karistir(r.Kart, renk, b.Bolme.Kod == _uzerinde ? 0.24 : 0.13);
            g.YuvarlakDoldur(zemin, k, this.Px(9));
            bool secili = b.Bolme.Kod == SeciliKod;
            g.YuvarlakCerceve(secili ? r.Vurgu : TemaYoneticisi.Karistir(r.Kart, renk, 0.55), k, this.Px(9), secili ? 2.4f : 1);
            g.Yaz(b.Bolme.Kod, kod, r.Metin, new Rectangle(k.X + this.Px(9), k.Y + this.Px(7), k.Width - this.Px(34), this.Px(22)));
            int boy = this.Px(17);
            Ikonlar.Ciz(g, !b.Dolu ? Ikon.BosKutu : degerli ? Ikon.Mucevher : Ikon.Esyalar, new RectangleF(k.Right - boy - this.Px(8), k.Y + this.Px(9), boy, boy),
                TemaYoneticisi.KoyuMu ? renk : TemaYoneticisi.Karistir(renk, Color.Black, 0.2));
            g.Yaz(b.Esya?.Ad ?? "Boş", kucuk, r.IkincilMetin, new Rectangle(k.X + this.Px(9), k.Y + this.Px(34), k.Width - this.Px(16), this.Px(20)));
        }
    }
}

/// <summary>Belgenin sayfalarını alt alta gösteren önizleme.</summary>
public class BelgeGorunumu : KaydirmaliGorunum
{
    private BelgeCizici? _cizici;
    private float _yakinlik; // 0 ise sayfa pencerenin genişliğine sığdırılır
    private readonly Dictionary<int, Bitmap> _resimler = []; // çizilmiş sayfalar; kaydırırken yeniden çizilmesin

    public void Goster(BelgeCizici cizici)
    {
        _cizici = cizici;
        Yerlestir();
    }

    /// <summary>Yakınlaştırır (1.2 gibi) ya da uzaklaştırır (0.8 gibi).</summary>
    public void Yakinlastir(float carpan)
    {
        _yakinlik = Math.Clamp(Olcek * carpan, 0.4f, 3f);
        Yerlestir();
    }

    private float Olcek => _yakinlik > 0 ? _yakinlik
        : Math.Clamp((ClientSize.Width - this.Px(60)) / (_cizici?.SayfaBoyutu.Width ?? 827), 0.3f, 1.35f * DeviceDpi / 96f);

    private void Yerlestir()
    {
        if (_cizici == null) return;
        ResimleriBirak();
        SizeF sayfa = _cizici.SayfaBoyutu;
        AutoScrollMinSize = new Size(_yakinlik > 0 ? (int)(sayfa.Width * Olcek) + this.Px(30) : 0,
            (int)((sayfa.Height * Olcek + this.Px(20)) * _cizici.SayfaSayisi) + this.Px(20));
        Invalidate();
    }

    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); Yerlestir(); }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (_cizici == null) return;
        Graphics g = e.Graphics;
        g.Clear(TemaYoneticisi.Karistir(TemaYoneticisi.Renk.ArkaPlan, TemaYoneticisi.Renk.IkincilMetin, 0.16));
        int w = (int)(_cizici.SayfaBoyutu.Width * Olcek), h = (int)(_cizici.SayfaBoyutu.Height * Olcek);
        for (int i = 0; i < _cizici.SayfaSayisi; i++)
        {
            int x = Math.Max(this.Px(15), (ClientSize.Width - w) / 2) + AutoScrollPosition.X, y = this.Px(20) + i * (h + this.Px(20)) + AutoScrollPosition.Y;
            if (y > ClientSize.Height || y + h < 0) continue; // görünmeyen sayfayı çizme
            // Kâğıt her temada beyazdır; koyu temada da çıktının gerçek hali görünür.
            if (!_resimler.TryGetValue(i, out Bitmap? resim)) _resimler[i] = resim = _cizici.SayfaResmi(i, Olcek);
            g.DrawImage(resim, x, y, w, h);
        }
    }

    private void ResimleriBirak()
    {
        foreach (Bitmap resim in _resimler.Values) resim.Dispose();
        _resimler.Clear();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) ResimleriBirak();
        base.Dispose(disposing);
    }
}
