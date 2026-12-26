using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Kontroller;

/// <summary>
/// Bütün form alanlarının ortak ana sınıfı: üstte başlık, ortada çerçeveli kutu, altta hata yazısı.
/// Metin kutusu, açılır liste ve tarih seçici bundan türer; ortak çizim bir kez yazılmıştır.
/// (Arayüzde de kalıtım ve çok biçimlilik kullanıyoruz.)
/// </summary>
public abstract class AlanTabani : Control, ITemali
{
    protected const int BaslikBoyu = 23, KutuBoyu = 42, HataBoyu = 19;

    private string _baslik = "", _hata = "";
    private bool _zorunlu;

    protected AlanTabani()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = new Font("Segoe UI", 10F);
        Size = new Size(240, BaslikBoyu + KutuBoyu + HataBoyu);
        Margin = new Padding(0, 0, 16, 4);
    }

    /// <summary>Kutunun üstündeki yazı. Boşsa başlık ve hata için yer ayrılmaz (arama kutusu gibi).</summary>
    [DefaultValue("")]
    public string Baslik { get => _baslik; set { _baslik = value; YerlesimiGuncelle(); } }

    /// <summary>Başlığın yanına kırmızı yıldız koyar.</summary>
    [DefaultValue(false)]
    public bool Zorunlu { get => _zorunlu; set { _zorunlu = value; Invalidate(); } }

    /// <summary>Doluysa kutunun çerçevesi kırmızı olur ve altında bu yazı görünür.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string Hata { get => _hata; set { _hata = value; Invalidate(); } }

    /// <summary>Alan şu an klavyeden giriş alıyor mu? Her alt sınıf kendisi cevaplar.</summary>
    protected abstract bool Odakli { get; }

    /// <summary>Çerçeveli kutunun yeri.</summary>
    protected Rectangle Kutu
    {
        get
        {
            int ust = _baslik.Length > 0 ? this.Px(BaslikBoyu) : 0;
            int alt = _baslik.Length > 0 ? this.Px(HataBoyu) : 0;
            return new Rectangle(0, ust, Width - 1, Math.Max(this.Px(30), Height - ust - alt - 1));
        }
    }

    public virtual void TemaUygula() => Invalidate();

    /// <summary>İçteki kontrollerin yerini kutuya göre ayarlar.</summary>
    protected virtual void YerlesimiGuncelle() => Invalidate();

    protected override void OnSizeChanged(EventArgs e) { base.OnSizeChanged(e); YerlesimiGuncelle(); }
    protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); TemaUygula(); YerlesimiGuncelle(); }
    protected override void OnEnabledChanged(EventArgs e) { base.OnEnabledChanged(e); TemaUygula(); }

    protected Color KutuZemini => Enabled ? TemaYoneticisi.Renk.Alan : TemaYoneticisi.Karistir(TemaYoneticisi.Renk.Alan, TemaYoneticisi.Renk.Cerceve, 0.45);

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();

        if (_baslik.Length > 0)
        {
            using var font = new Font("Segoe UI Semibold", 9.5F);
            int en = TextRenderer.MeasureText(g, _baslik, font, Size.Empty, TextFormatFlags.NoPadding).Width;
            g.Yaz(_baslik, font, r.Metin, new Rectangle(1, 0, Width - 2, this.Px(BaslikBoyu - 3)));
            if (_zorunlu) g.Yaz("*", font, r.Hata, new Rectangle(en + this.Px(4), 0, this.Px(12), this.Px(BaslikBoyu - 3)));
        }

        RectangleF kutu = Kutu;
        kutu.Offset(0.5f, 0.5f);
        kutu.Width -= 1;
        kutu.Height -= 1;
        g.YuvarlakDoldur(KutuZemini, kutu, this.Px(9));
        Color cerceve = _hata.Length > 0 ? r.Hata : Odakli ? r.Vurgu : r.Cerceve;
        g.YuvarlakCerceve(cerceve, kutu, this.Px(9), Odakli || _hata.Length > 0 ? 1.6f : 1f);
        KutuIciniCiz(g, Kutu);

        if (_hata.Length > 0 && _baslik.Length > 0)
        {
            using var kucuk = new Font("Segoe UI", 8.5F);
            g.Yaz(_hata, kucuk, r.Hata, new Rectangle(1, Kutu.Bottom + this.Px(2), Width - 2, this.Px(HataBoyu - 2)));
        }
    }

    /// <summary>Kutunun içine ne çizileceğini alt sınıf belirler.</summary>
    protected virtual void KutuIciniCiz(Graphics g, Rectangle kutu) { }
}

/// <summary>Modern metin kutusu. İçinde sıradan bir TextBox durur, çerçeveyi biz çizeriz.</summary>
public class ModernMetinKutusu : AlanTabani
{
    private readonly TextBox _kutu = new() { BorderStyle = BorderStyle.None };
    private Ikon _ikon;
    private bool _sifre, _sifreGorunur;

    public ModernMetinKutusu()
    {
        SetStyle(ControlStyles.Selectable, false); // odak dıştaki kontrole değil içteki kutuya gitsin
        Controls.Add(_kutu);
        _kutu.TextChanged += (_, _) => { Hata = ""; OnTextChanged(EventArgs.Empty); };
        _kutu.GotFocus += (_, _) => Invalidate();
        _kutu.LostFocus += (_, _) => Invalidate();
        _kutu.KeyDown += (_, e) => OnKeyDown(e);
    }

    /// <summary>Kutudaki yazı.</summary>
    [AllowNull, DefaultValue("")]
    public override string Text { get => _kutu.Text; set => _kutu.Text = value ?? ""; }

    /// <summary>Kutu boşken görünen soluk açıklama.</summary>
    [DefaultValue("")]
    public string YerTutucu { get => _kutu.PlaceholderText; set => _kutu.PlaceholderText = value; }

    [DefaultValue(Ikon.Yok)]
    public Ikon Ikon { get => _ikon; set { _ikon = value; YerlesimiGuncelle(); } }

    /// <summary>Yazılanı nokta olarak gösterir, sağa göz simgesi koyar.</summary>
    [DefaultValue(false)]
    public bool Sifre { get => _sifre; set { _sifre = value; _kutu.UseSystemPasswordChar = value; YerlesimiGuncelle(); } }

    [DefaultValue(false)]
    public bool CokSatirli
    {
        get => _kutu.Multiline;
        set { _kutu.Multiline = value; _kutu.AcceptsReturn = value; YerlesimiGuncelle(); }
    }

    [DefaultValue(200)]
    public int EnFazlaKarakter { get => _kutu.MaxLength; set => _kutu.MaxLength = value; }

    [DefaultValue(false)]
    public bool SaltOkunur { get => _kutu.ReadOnly; set { _kutu.ReadOnly = value; TemaUygula(); } }

    protected override bool Odakli => _kutu.Focused;

    /// <summary>Alana tıklanmış gibi yazmaya hazırlar.</summary>
    public void Odaklan()
    {
        _kutu.Focus();
        _kutu.SelectAll();
    }

    public override void TemaUygula()
    {
        _kutu.BackColor = KutuZemini;
        _kutu.ForeColor = TemaYoneticisi.Renk.Metin;
        if (_kutu.Multiline) TemaYoneticisi.KaydirmaCubugunuBoya(_kutu);
        base.TemaUygula();
    }

    private Rectangle GozAlani => new(Kutu.Right - this.Px(38), Kutu.Y, this.Px(38), Kutu.Height);

    protected override void YerlesimiGuncelle()
    {
        Rectangle k = Kutu;
        int sol = k.X + this.Px(_ikon == Ikon.Yok ? 12 : 38);
        int sag = _sifre ? this.Px(40) : this.Px(12);
        if (_kutu.Multiline)
            _kutu.SetBounds(sol, k.Y + this.Px(9), k.Width - sol - sag, k.Height - this.Px(18));
        else
            _kutu.SetBounds(sol, k.Y + (k.Height - _kutu.PreferredHeight) / 2 + 1, k.Width - sol - sag, _kutu.PreferredHeight);
        base.YerlesimiGuncelle();
    }

    protected override void KutuIciniCiz(Graphics g, Rectangle kutu)
    {
        int boy = this.Px(19);
        if (_ikon != Ikon.Yok)
            Ikonlar.Ciz(g, _ikon, new RectangleF(kutu.X + this.Px(12), kutu.Y + (kutu.Height - boy) / 2f, boy, boy), TemaYoneticisi.Renk.IkincilMetin);
        if (_sifre)
            Ikonlar.Ciz(g, _sifreGorunur ? Ikon.GozKapali : Ikon.Goz,
                new RectangleF(GozAlani.X + this.Px(8), kutu.Y + (kutu.Height - boy) / 2f, boy, boy), TemaYoneticisi.Renk.IkincilMetin);
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        Cursor = _sifre && GozAlani.Contains(e.Location) ? Cursors.Hand : Kutu.Contains(e.Location) ? Cursors.IBeam : Cursors.Default;
        base.OnMouseMove(e);
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (_sifre && GozAlani.Contains(e.Location))
        {
            _sifreGorunur = !_sifreGorunur;
            _kutu.UseSystemPasswordChar = !_sifreGorunur;
            Invalidate();
        }
        _kutu.Focus();
        base.OnMouseDown(e);
    }
}

/// <summary>Tıklanınca altında pencere açılan alanların (liste, takvim) ortak davranışı.</summary>
public abstract class AcilirAlan : AlanTabani
{
    private ToolStripDropDown? _pencere;
    private long _kapanma;

    protected AcilirAlan()
    {
        SetStyle(ControlStyles.Selectable, true);
        TabStop = true;
        Cursor = Cursors.Hand;
    }

    protected override bool Odakli => Focused || _pencere is { Visible: true };

    /// <summary>Açılacak pencerenin içeriğini alt sınıf hazırlar.</summary>
    protected abstract Control IcerikHazirla();

    protected void Ac()
    {
        // Açıkken kutuya tekrar tıklanınca pencere zaten kapanır; hemen yeniden açılmasını önle.
        if (Environment.TickCount64 - _kapanma < 150) return;

        Control icerik = IcerikHazirla();
        var tasiyici = new ToolStripControlHost(icerik) { AutoSize = false, Size = icerik.Size, Margin = Padding.Empty, Padding = Padding.Empty };
        _pencere = new ToolStripDropDown { Padding = new Padding(1), BackColor = TemaYoneticisi.Renk.Cerceve, DropShadowEnabled = true };
        _pencere.Items.Add(tasiyici);
        ToolStripDropDown buPencere = _pencere;
        _pencere.Closed += (_, _) =>
        {
            _kapanma = Environment.TickCount64;
            Invalidate();
            BeginInvoke(buPencere.Dispose); // kapanma işlemi bittikten sonra belleği temizle
        };
        _pencere.Show(this, new Point(Kutu.X, Kutu.Bottom + this.Px(3)));
        icerik.Focus();
        Invalidate();
    }

    protected void PencereyiKapat() => _pencere?.Close();

    protected override void OnMouseDown(MouseEventArgs e)
    {
        base.OnMouseDown(e);
        if (!Enabled || e.Button != MouseButtons.Left) return;
        Focus();
        if (Kutu.Contains(e.Location)) Ac();
    }

    protected override bool IsInputKey(Keys tus) => tus is Keys.Up or Keys.Down || base.IsInputKey(tus);
    protected override void OnGotFocus(EventArgs e) { base.OnGotFocus(e); Invalidate(); }
    protected override void OnLostFocus(EventArgs e) { base.OnLostFocus(e); Invalidate(); }
}

/// <summary>Modern açılır liste. Yukarı/aşağı ok, boşluk ve harf tuşlarıyla da kullanılabilir.</summary>
public class ModernAcilirListe : AcilirAlan
{
    private List<string> _ogeler = [];
    private int _secili = -1;

    /// <summary>Seçim değişince haber verir.</summary>
    public event EventHandler? SecimDegisti;

    /// <summary>Hiçbir şey seçili değilken görünen yazı.</summary>
    [DefaultValue("Seçiniz")]
    public string YerTutucu { get; set; } = "Seçiniz";

    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public int SeciliIndeks
    {
        get => _secili;
        set
        {
            int yeni = value >= 0 && value < _ogeler.Count ? value : -1;
            if (yeni == _secili) return;
            _secili = yeni;
            Hata = "";
            Invalidate();
            SecimDegisti?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>Seçili yazı; seçim yoksa boş yazı. Listede olmayan bir değer verilirse listeye eklenir.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public string SeciliMetin
    {
        get => _secili < 0 ? "" : _ogeler[_secili];
        set
        {
            if (value.Length > 0 && !_ogeler.Contains(value)) _ogeler.Add(value);
            SeciliIndeks = _ogeler.IndexOf(value);
        }
    }

    /// <summary>Listeyi doldurur ve önceki seçimi (hâlâ listedeyse) korur.</summary>
    public void Doldur(IEnumerable<string> ogeler)
    {
        string onceki = SeciliMetin;
        _ogeler = ogeler.ToList();
        _secili = _ogeler.IndexOf(onceki);
        Invalidate();
    }

    protected override Control IcerikHazirla()
    {
        int satir = this.Px(34);
        var liste = new ListBox
        {
            BorderStyle = BorderStyle.None,
            DrawMode = DrawMode.OwnerDrawFixed,
            ItemHeight = satir,
            IntegralHeight = false,
            Font = Font,
            BackColor = TemaYoneticisi.Renk.Kart,
            Size = new Size(Math.Max(Width - 2, this.Px(150)), Math.Max(1, Math.Min(_ogeler.Count, 8)) * satir + 2)
        };
        liste.HandleCreated += (_, _) => TemaYoneticisi.KaydirmaCubugunuBoya(liste);
        foreach (string oge in _ogeler) liste.Items.Add(oge);
        liste.SelectedIndex = _secili;

        liste.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            TemaRenkleri r = TemaYoneticisi.Renk;
            bool vurgulu = (e.State & DrawItemState.Selected) != 0;
            using var zemin = new SolidBrush(vurgulu ? TemaYoneticisi.Soluk(r.Vurgu) : r.Kart);
            e.Graphics.FillRectangle(zemin, e.Bounds);
            e.Graphics.Yaz(_ogeler[e.Index], Font, vurgulu ? r.Vurgu : r.Metin,
                new Rectangle(e.Bounds.X + this.Px(12), e.Bounds.Y, e.Bounds.Width - this.Px(20), e.Bounds.Height));
        };
        liste.MouseMove += (_, e) =>
        {
            int i = liste.IndexFromPoint(e.Location);
            if (i >= 0 && i != liste.SelectedIndex) liste.SelectedIndex = i;
        };
        liste.MouseClick += (_, e) =>
        {
            int i = liste.IndexFromPoint(e.Location);
            if (i >= 0) Sec(i);
        };
        liste.KeyDown += (_, e) =>
        {
            if (e.KeyCode is Keys.Enter or Keys.Space && liste.SelectedIndex >= 0) Sec(liste.SelectedIndex);
        };
        return liste;

        void Sec(int i)
        {
            PencereyiKapat();
            Focus();
            SeciliIndeks = i;
        }
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode == Keys.Down && !e.Alt) SeciliIndeks = Math.Min(_secili + 1, _ogeler.Count - 1);
        else if (e.KeyCode == Keys.Up && _secili > 0) SeciliIndeks = _secili - 1;
        else if (e.KeyCode is Keys.Space or Keys.F4 || (e.KeyCode == Keys.Down && e.Alt)) Ac();
    }

    /// <summary>Harfe basınca o harfle başlayan bir sonraki seçeneğe geçer.</summary>
    protected override void OnKeyPress(KeyPressEventArgs e)
    {
        base.OnKeyPress(e);
        if (!char.IsLetterOrDigit(e.KeyChar)) return;
        for (int i = 1; i <= _ogeler.Count; i++)
        {
            int aday = (_secili + i + _ogeler.Count) % _ogeler.Count;
            if (!_ogeler[aday].StartsWith(e.KeyChar.ToString(), true, BLL.MetinYardimcisi.Turkce)) continue;
            SeciliIndeks = aday;
            break;
        }
    }

    protected override void KutuIciniCiz(Graphics g, Rectangle kutu)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        var yazi = new Rectangle(kutu.X + this.Px(12), kutu.Y, kutu.Width - this.Px(42), kutu.Height);
        g.Yaz(_secili < 0 ? YerTutucu : SeciliMetin, Font, _secili < 0 || !Enabled ? r.IkincilMetin : r.Metin, yazi);
        int boy = this.Px(20);
        Ikonlar.Ciz(g, Ikon.OkAsagi, new RectangleF(kutu.Right - boy - this.Px(10), kutu.Y + (kutu.Height - boy) / 2f, boy, boy), r.IkincilMetin);
    }
}

/// <summary>Modern tarih seçici. Tıklanınca temaya uygun takvim açılır.</summary>
public class ModernTarihSecici : AcilirAlan
{
    private DateTime? _deger;

    public event EventHandler? DegerDegisti;

    [DefaultValue("Tarih seçin")]
    public string YerTutucu { get; set; } = "Tarih seçin";

    /// <summary>true ise sağda çarpı görünür ve tarih boşaltılabilir (filtrelerde).</summary>
    [DefaultValue(false)]
    public bool BosOlabilir { get; set; }

    /// <summary>Seçili gün; seçilmediyse null.</summary>
    [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public DateTime? Deger
    {
        get => _deger;
        set
        {
            if (_deger == value?.Date) return;
            _deger = value?.Date;
            Hata = "";
            Invalidate();
            DegerDegisti?.Invoke(this, EventArgs.Empty);
        }
    }

    private bool SilmeGorunur => BosOlabilir && _deger != null;

    protected override Control IcerikHazirla()
    {
        var takvim = new TakvimPaneli(_deger ?? DateTime.Today) { Size = new Size(this.Px(286), this.Px(300)) };
        takvim.GunSecildi += gun =>
        {
            PencereyiKapat();
            Focus();
            Deger = gun;
        };
        return takvim;
    }

    protected override void OnMouseDown(MouseEventArgs e)
    {
        if (SilmeGorunur && e.X > Kutu.Right - this.Px(36) && Kutu.Contains(e.Location))
        {
            Deger = null;
            return;
        }
        base.OnMouseDown(e);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        base.OnKeyDown(e);
        if (e.KeyCode is Keys.Space or Keys.F4) Ac();
        else if (e.KeyCode is Keys.Up or Keys.Down)
            Deger = (_deger ?? DateTime.Today).AddDays(e.KeyCode == Keys.Up ? 1 : -1);
    }

    protected override void KutuIciniCiz(Graphics g, Rectangle kutu)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        string metin = _deger?.ToString("d MMM yyyy", BLL.MetinYardimcisi.Turkce) ?? YerTutucu;
        g.Yaz(metin, Font, _deger == null ? r.IkincilMetin : r.Metin, new Rectangle(kutu.X + this.Px(12), kutu.Y, kutu.Width - this.Px(42), kutu.Height));
        int boy = this.Px(18);
        Ikonlar.Ciz(g, SilmeGorunur ? Ikon.Kapat : Ikon.Takvim, new RectangleF(kutu.Right - boy - this.Px(11), kutu.Y + (kutu.Height - boy) / 2f, boy, boy), r.IkincilMetin);
    }
}

/// <summary>
/// Açılan takvim. Gelecek günler soluk görünür ama seçilebilir: "ileri tarih olmaz" kuralını takvim değil,
/// Kaydet'e basıldığında iş katmanı uygular ve uyarısını tarih kutusunun altında gösterir.
/// </summary>
public class TakvimPaneli : Control
{
    private static readonly string[] _gunler = ["Pt", "Sa", "Ça", "Pe", "Cu", "Ct", "Pz"];
    private readonly DateTime _secili;
    private DateTime _ay;
    private Point _fare = new(-1, -1);

    public event Action<DateTime>? GunSecildi;

    public TakvimPaneli(DateTime secili)
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.Selectable, true);
        _secili = secili.Date;
        _ay = new DateTime(secili.Year, secili.Month, 1);
        BackColor = TemaYoneticisi.Renk.Kart;
        Font = new Font("Segoe UI", 9.5F);
    }

    private int Baslik => this.Px(44);
    private Rectangle SolOk => new(this.Px(6), 0, this.Px(40), Baslik);
    private Rectangle SagOk => new(Width - this.Px(46), 0, this.Px(40), Baslik);

    /// <summary>Takvimdeki 42 kutunun (6 hafta x 7 gün) gün ve yerlerini sırayla verir.</summary>
    private IEnumerable<(DateTime Gun, Rectangle Alan)> Gunler()
    {
        int en = (Width - this.Px(16)) / 7, boy = (Height - Baslik - this.Px(34)) / 6;
        int bosluk = ((int)_ay.DayOfWeek + 6) % 7; // Pazartesi haftanın ilk günü olsun
        for (int i = 0; i < 42; i++)
            yield return (_ay.AddDays(i - bosluk), new Rectangle(this.Px(8) + i % 7 * en, Baslik + this.Px(26) + i / 7 * boy, en, boy));
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Kaliteli();
        const TextFormatFlags orta = TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter;
        using var kalin = new Font("Segoe UI Semibold", 10.5F);
        g.Yaz(_ay.ToString("MMMM yyyy", BLL.MetinYardimcisi.Turkce), kalin, r.Metin, new Rectangle(0, 0, Width, Baslik), orta);
        foreach ((Rectangle alan, Ikon ikon) in new[] { (SolOk, Ikon.OkSol), (SagOk, Ikon.OkSag) })
        {
            if (alan.Contains(_fare)) g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), Rectangle.Inflate(alan, -this.Px(4), -this.Px(6)), this.Px(8));
            Ikonlar.Ciz(g, ikon, Rectangle.Inflate(alan, -this.Px(10), -this.Px(12)), r.Metin);
        }

        int en = (Width - this.Px(16)) / 7;
        for (int i = 0; i < 7; i++)
            g.Yaz(_gunler[i], Font, r.IkincilMetin, new Rectangle(this.Px(8) + i * en, Baslik, en, this.Px(24)), orta);

        foreach ((DateTime gun, Rectangle alan) in Gunler())
        {
            bool gelecek = gun > DateTime.Today, secili = gun == _secili;
            int cap = Math.Min(alan.Width, alan.Height) - this.Px(3);
            var daire = new RectangleF(alan.X + (alan.Width - cap) / 2f, alan.Y + (alan.Height - cap) / 2f, cap, cap);
            if (secili) g.YuvarlakDoldur(r.Vurgu, daire, cap / 2f);
            else if (alan.Contains(_fare)) g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), daire, cap / 2f);
            else if (gun == DateTime.Today) g.YuvarlakCerceve(r.Vurgu, daire, cap / 2f);

            Color yazi = secili ? TemaYoneticisi.VurguUstuMetin
                : gelecek || gun.Month != _ay.Month ? TemaYoneticisi.Karistir(r.Kart, r.IkincilMetin, gelecek ? 0.45 : 0.75) : r.Metin;
            g.Yaz(gun.Day.ToString(), Font, yazi, alan, orta);
        }
    }

    protected override void OnMouseMove(MouseEventArgs e) { _fare = e.Location; Invalidate(); base.OnMouseMove(e); }
    protected override void OnMouseLeave(EventArgs e) { _fare = new Point(-1, -1); Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        if (SolOk.Contains(e.Location)) _ay = _ay.AddMonths(-1);
        else if (SagOk.Contains(e.Location)) _ay = _ay.AddMonths(1);
        else
        {
            foreach ((DateTime gun, Rectangle alan) in Gunler())
                if (alan.Contains(e.Location))
                {
                    GunSecildi?.Invoke(gun);
                    return;
                }
        }
        Invalidate();
    }
}
