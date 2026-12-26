using System.ComponentModel;
using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Kontroller;

/// <summary>Kayıt listesindeki tek satır.</summary>
public record KayitSatiri(Ikon Ikon, Color Renk, string Baslik, string AltMetin, string SagMetin = "", object? Veri = null, bool Soluk = false, byte[]? Foto = null, bool Secili = false);

/// <summary>
/// İkonlu, tıklanabilir satırlardan oluşan sade liste.
/// Ana sayfadaki son eşyalar, bildirimler ve zaman çizelgesi bununla gösterilir.
/// </summary>
public class KayitListesi : Control, ITemali
{
    private List<KayitSatiri> _satirlar = [];
    private int _uzerinde = -1;
    private string _bosMetin = "Kayıt yok.";

    public KayitListesi()
    {
        SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        Font = new Font("Segoe UI", 9F);
        Dock = DockStyle.Top;
    }

    public event Action<KayitSatiri>? SatirTiklandi;

    /// <summary>true ise satırlar tıklanamaz ve ikonların arası çizgiyle bağlanır (zaman çizelgesi).</summary>
    [DefaultValue(false)]
    public bool ZamanCizelgesi { get; set; }

    [DefaultValue(56)]
    public int SatirBoyu { get; set; } = 56;

    /// <summary>Satırları gösterir ve yüksekliği satır sayısına göre ayarlar.</summary>
    public void Goster(IEnumerable<KayitSatiri> satirlar, string bosMetin)
    {
        _satirlar = satirlar.ToList();
        _bosMetin = bosMetin;
        _uzerinde = -1;
        Height = Math.Max(1, _satirlar.Count) * this.Px(SatirBoyu);
        Invalidate();
    }

    public void TemaUygula() => Invalidate();

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        int i = e.Y / this.Px(SatirBoyu);
        if (ZamanCizelgesi || i >= _satirlar.Count) i = -1;
        if (i == _uzerinde) return;
        _uzerinde = i;
        Cursor = i >= 0 ? Cursors.Hand : Cursors.Default;
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e) { _uzerinde = -1; Invalidate(); base.OnMouseLeave(e); }

    protected override void OnMouseClick(MouseEventArgs e)
    {
        base.OnMouseClick(e);
        int i = e.Y / this.Px(SatirBoyu);
        if (e.Button == MouseButtons.Left && !ZamanCizelgesi && i < _satirlar.Count) SatirTiklandi?.Invoke(_satirlar[i]);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        Graphics g = e.Graphics;
        TemaRenkleri r = TemaYoneticisi.Renk;
        g.Clear(ModernButon.ZeminRengi(this));
        g.Kaliteli();
        int boy = this.Px(SatirBoyu);
        if (_satirlar.Count == 0)
        {
            g.Yaz(_bosMetin, Font, r.IkincilMetin, new Rectangle(0, 0, Width, boy), TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }

        using var kalin = new Font("Segoe UI Semibold", 9.75F);
        int kutu = this.Px(38), ikon = this.Px(20);
        for (int i = 0; i < _satirlar.Count; i++)
        {
            KayitSatiri s = _satirlar[i];
            int y = i * boy;
            if (i == _uzerinde) g.YuvarlakDoldur(TemaYoneticisi.Karistir(ModernButon.ZeminRengi(this), r.Vurgu, 0.07), new RectangleF(0, y + 1, Width - 1, boy - 3), this.Px(9));
            if (s.Secili) g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), new RectangleF(0, y + 1, Width - 1, boy - 3), this.Px(9));
            if (ZamanCizelgesi && i < _satirlar.Count - 1)
            {
                using var cizgi = new Pen(r.Cerceve, this.Px(2));
                float x = this.Px(6) + kutu / 2f;
                g.DrawLine(cizgi, x, y + boy / 2f + kutu / 2f, x, y + boy * 1.5f - kutu / 2f);
            }
            var ikonKutusu = new RectangleF(this.Px(6), y + (boy - kutu) / 2f, kutu, kutu);
            g.YuvarlakDoldur(TemaYoneticisi.Soluk(s.Renk), ikonKutusu, ZamanCizelgesi ? kutu / 2f : this.Px(10));
            if (Fotograflar.Kucuk(s.Foto) is { } foto) g.ResimKapla(foto, ikonKutusu, this.Px(10));
            else Ikonlar.Ciz(g, s.Ikon, RectangleF.Inflate(ikonKutusu, -(kutu - ikon) / 2f, -(kutu - ikon) / 2f), s.Renk);

            int sag = s.SagMetin.Length == 0 ? 0 : TextRenderer.MeasureText(g, s.SagMetin, Font, Size.Empty, TextFormatFlags.NoPadding).Width + this.Px(8);
            int sol = this.Px(6) + kutu + this.Px(12), en = Width - sol - sag - this.Px(10);
            g.Yaz(s.Baslik, kalin, s.Soluk ? r.IkincilMetin : r.Metin, new Rectangle(sol, y + boy / 2 - this.Px(19), en, this.Px(19)));
            g.Yaz(s.AltMetin, Font, r.IkincilMetin, new Rectangle(sol, y + boy / 2 + this.Px(1), en, this.Px(18)));
            if (sag > 0) g.Yaz(s.SagMetin, Font, r.IkincilMetin, new Rectangle(Width - sag - this.Px(6), y, sag, boy), TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }
}

/// <summary>Tablodaki bir satır düğmesi (detay, düzenle, teslim et...).</summary>
/// <param name="Uygun">
/// Satıra bakarak işlemin uygun olup olmadığını söyler. Uygun değilse düğme soluk çizilir ama yine tıklanabilir;
/// tıklanınca iş katmanı neden olmayacağını açıklar (örnek: "Bu eşya daha önce teslim edilmiştir").
/// </param>
public record SatirIslemi(Ikon Ikon, string Ipucu, Action<object> Calistir, Func<object, bool>? Uygun = null);

/// <summary>
/// Temaya uyan modern tablo. DataGridView'in eski gri görünümü yerine ferah satırlar,
/// renkli durum rozetleri, küçük fotoğraflar ve ikonlu işlem düğmeleri çizer.
/// </summary>
public class ModernTablo : DataGridView, ITemali
{
    private const string IslemSutunu = "islemler";

    /// <summary>Her sütunun değerinin satır nesnesinden nasıl alınacağı.</summary>
    private readonly List<Func<object, object?>> _okuyucular = [];
    private readonly ToolTip _ipucu = new();
    private List<SatirIslemi> _islemler = [];
    private List<object> _veriler = [];
    private int _siralanan = -1, _fareSatiri = -1, _fareIslemi = -1;
    private bool _azalan;

    /// <summary>Satıra çift tıklanınca ya da Enter'a basılınca tetiklenir.</summary>
    public event Action<object>? SatirAcildi;

    public ModernTablo()
    {
        DoubleBuffered = true;
        AutoGenerateColumns = false;
        ReadOnly = true;
        AllowUserToAddRows = AllowUserToDeleteRows = AllowUserToResizeRows = false;
        AllowUserToOrderColumns = false;
        MultiSelect = false;
        RowHeadersVisible = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.None; // satır çizgisini OnRowPostPaint tek parça halinde çiziyor
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        EnableHeadersVisualStyles = false;
        ShowCellToolTips = false; // hazır ipuçları İngilizce; Türkçelerini _ipucu gösteriyor
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        ScrollBars = ScrollBars.Vertical;
        Dock = DockStyle.Fill;
        Font = new Font("Segoe UI", 9.5F);
        TemaUygula();
    }

    /// <summary>Seçili hücrenin eski görünümlü noktalı çerçevesi çizilmesin; satırın tamamı zaten renkleniyor.</summary>
    protected override bool ShowFocusCues => false;

    public void TemaUygula()
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        BackgroundColor = r.Kart;
        DefaultCellStyle.BackColor = r.Kart;
        DefaultCellStyle.ForeColor = r.Metin;
        DefaultCellStyle.SelectionBackColor = TemaYoneticisi.Soluk(r.Vurgu);
        DefaultCellStyle.SelectionForeColor = r.Metin;
        DefaultCellStyle.Padding = new Padding(8, 0, 4, 0);
        ColumnHeadersDefaultCellStyle.BackColor = ColumnHeadersDefaultCellStyle.SelectionBackColor = TemaYoneticisi.Karistir(r.Kart, r.ArkaPlan, 0.8);
        ColumnHeadersDefaultCellStyle.ForeColor = ColumnHeadersDefaultCellStyle.SelectionForeColor = r.IkincilMetin;
        ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
        ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 0, 0);
        ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
        TemaYoneticisi.KaydirmaCubugunuBoya(VerticalScrollBar);
        Invalidate();
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        ColumnHeadersHeight = this.Px(42);
        RowTemplate.Height = this.Px(54);
        foreach (DataGridViewRow satir in Rows) satir.Height = RowTemplate.Height;
        TemaUygula();
    }

    // ------------------------ SÜTUN TANIMLAMA ------------------------

    /// <summary>
    /// Sütun ekler. "deger", satırdaki nesneden bu sütunda gösterilecek bilgiyi alan küçük işlevdir;
    /// örnek: (KayipEsya e) => e.Ad
    /// </summary>
    public void SutunEkle<T>(string baslik, Func<T, object?> deger, int oran, string bicim = "")
    {
        Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = baslik,
            FillWeight = oran,
            MinimumWidth = 40,
            SortMode = DataGridViewColumnSortMode.Programmatic,
            DefaultCellStyle = { Format = bicim }
        });
        _okuyucular.Add(nesne => deger((T)nesne));
    }

    /// <summary>Satır sonundaki ikonlu düğmeleri ekler. Sütun tanımlarının sonunda çağrılmalıdır.</summary>
    public void IslemlerEkle(params SatirIslemi[] islemler)
    {
        _islemler = [.. islemler];
        Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = IslemSutunu,
            HeaderText = "İşlemler",
            AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            Width = LogicalToDeviceUnits(Math.Max(88, 38 * islemler.Length + 16)),
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
        _okuyucular.Add(_ => null);
    }

    /// <summary>Tabloyu doldurur; seçili satırı ve sıralamayı korur.</summary>
    public void Goster<T>(IEnumerable<T> veriler) where T : class
    {
        object? secili = SeciliVeri;
        _veriler = [.. veriler];
        if (_siralanan >= 0) Sirala();
        SatirlariDoldur(secili);
    }

    [Browsable(false)]
    public object? SeciliVeri => CurrentRow?.Tag;

    private void SatirlariDoldur(object? secili)
    {
        SuspendLayout();
        Rows.Clear();
        if (_veriler.Count > 0)
        {
            Rows.Add(_veriler.Count);
            for (int i = 0; i < _veriler.Count; i++)
            {
                DataGridViewRow satir = Rows[i];
                satir.Tag = _veriler[i];
                satir.Height = RowTemplate.Height;
                for (int s = 0; s < _okuyucular.Count; s++) satir.Cells[s].Value = _okuyucular[s](_veriler[i]);
            }
        }
        ResumeLayout();
        ClearSelection();
        // Veriler veritabanından yeniden okununca nesneler yenidir; bu yüzden aynı kaydı numarasından buluyoruz.
        int sira = secili == null ? -1 : _veriler.FindIndex(v => v == secili || (Numara(v) is { } no && no == Numara(secili)));
        if (sira >= 0) CurrentCell = Rows[sira].Cells[0];
    }

    private static int? Numara(object veri) => veri switch { KayipEsya e => e.Id, IKayit k => k.Id, _ => null };

    // ------------------------ SIRALAMA ------------------------

    protected override void OnColumnHeaderMouseClick(DataGridViewCellMouseEventArgs e)
    {
        base.OnColumnHeaderMouseClick(e);
        if (Columns[e.ColumnIndex].SortMode == DataGridViewColumnSortMode.NotSortable) return;

        _azalan = _siralanan == e.ColumnIndex && !_azalan; // aynı başlığa ikinci tık yönü çevirir
        _siralanan = e.ColumnIndex;
        object? secili = SeciliVeri;
        Sirala();
        SatirlariDoldur(secili);
        foreach (DataGridViewColumn s in Columns)
            s.HeaderCell.SortGlyphDirection = s.Index != _siralanan ? SortOrder.None : _azalan ? SortOrder.Descending : SortOrder.Ascending;
    }

    private void Sirala()
    {
        Func<object, object?> oku = _okuyucular[_siralanan];
        // Yazılar Türkçe alfabeye göre (ç, c'den sonra), sayı ve tarihler kendi değerine göre sıralanır.
        Comparer<object?> karsilastir = Comparer<object?>.Create((a, b) => (a, b) switch
        {
            (null, null) => 0,
            (null, _) => -1,
            (_, null) => 1,
            (IComparable x, not string) => x.CompareTo(b),
            _ => string.Compare(a.ToString(), b.ToString(), true, MetinYardimcisi.Turkce)
        });
        _veriler = (_azalan ? _veriler.OrderByDescending(oku, karsilastir) : _veriler.OrderBy(oku, karsilastir)).ToList();
    }

    // ------------------------ ÇİZİM ------------------------

    /// <summary>Satırların arasına, sütunlarda kesilmeyen ince bir çizgi çizer.</summary>
    protected override void OnRowPostPaint(DataGridViewRowPostPaintEventArgs e)
    {
        base.OnRowPostPaint(e);
        using var kalem = new Pen(TemaYoneticisi.Renk.Cerceve);
        e.Graphics.DrawLine(kalem, e.RowBounds.Left, e.RowBounds.Bottom - 1, e.RowBounds.Right, e.RowBounds.Bottom - 1);
    }

    protected override void OnCellPainting(DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || e.Graphics == null) { base.OnCellPainting(e); return; }

        bool islemHucresi = Columns[e.ColumnIndex].Name == IslemSutunu;
        if (!islemHucresi && e.Value is not (RozetDegeri or KucukResim)) { base.OnCellPainting(e); return; }

        e.PaintBackground(e.CellBounds, true);
        Graphics g = e.Graphics;
        g.Kaliteli();
        Rectangle h = e.CellBounds;
        if (e.Value is RozetDegeri rozet)
        {
            g.SetClip(h);
            Rozet.Ciz(g, this, rozet.Metin, rozet.Renk(), new Point(h.X + this.Px(6), h.Y + (h.Height - this.Px(24)) / 2), rozet.Ikon);
            g.ResetClip();
        }
        else if (e.Value is KucukResim kucuk)
        {
            int boy = this.Px(38);
            var alan = new RectangleF(h.X + this.Px(8), h.Y + (h.Height - boy) / 2f, boy, boy);
            if (Fotograflar.Kucuk(kucuk.Veri) is { } resim) g.ResimKapla(resim, alan, this.Px(8));
            else
            {
                g.YuvarlakDoldur(TemaYoneticisi.Soluk(TemaYoneticisi.Renk.Vurgu), alan, this.Px(8));
                Ikonlar.Ciz(g, kucuk.Ikon, RectangleF.Inflate(alan, -this.Px(9), -this.Px(9)), TemaYoneticisi.Renk.Vurgu);
            }
        }
        else if (islemHucresi)
        {
            object veri = Rows[e.RowIndex].Tag!;
            for (int i = 0; i < _islemler.Count; i++)
            {
                Rectangle d = IslemAlani(h, i);
                bool uygun = _islemler[i].Uygun?.Invoke(veri) ?? true;
                bool uzerinde = e.RowIndex == _fareSatiri && i == _fareIslemi;
                TemaRenkleri r = TemaYoneticisi.Renk;
                if (uzerinde) g.YuvarlakDoldur(TemaYoneticisi.Soluk(r.Vurgu), d, this.Px(8));
                Color renk = !uygun ? TemaYoneticisi.Karistir(r.Kart, r.IkincilMetin, 0.38) : uzerinde ? r.Vurgu : r.IkincilMetin;
                Ikonlar.Ciz(g, _islemler[i].Ikon, RectangleF.Inflate(d, -this.Px(7), -this.Px(7)), renk);
            }
        }
        e.Handled = true; // "bu hücreyi ben çizdim, sen çizme"
    }

    private Rectangle IslemAlani(Rectangle hucre, int i) =>
        new(hucre.X + this.Px(8) + i * this.Px(38), hucre.Y + (hucre.Height - this.Px(34)) / 2, this.Px(34), this.Px(34));

    // ------------------------ FARE VE KLAVYE ------------------------

    /// <summary>Farenin altındaki işlem düğmesinin sırası, yoksa -1.</summary>
    private int IslemBul(DataGridViewCellMouseEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0 || Columns[e.ColumnIndex].Name != IslemSutunu) return -1;
        var hucre = new Rectangle(Point.Empty, GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, false).Size);
        return Enumerable.Range(0, _islemler.Count).FirstOrDefault(n => IslemAlani(hucre, n).Contains(e.Location), -1);
    }

    protected override void OnCellMouseMove(DataGridViewCellMouseEventArgs e)
    {
        base.OnCellMouseMove(e);
        int islem = IslemBul(e);
        if (islem == _fareIslemi && e.RowIndex == _fareSatiri) return;
        (_fareIslemi, _fareSatiri) = (islem, e.RowIndex);
        Cursor = islem >= 0 ? Cursors.Hand : Cursors.Default;
        _ipucu.SetToolTip(this, islem >= 0 ? _islemler[islem].Ipucu : KesilenYazi(e.RowIndex, e.ColumnIndex));
        if (Columns.Contains(IslemSutunu)) InvalidateColumn(Columns[IslemSutunu]!.Index);
    }

    protected override void OnCellMouseEnter(DataGridViewCellEventArgs e)
    {
        base.OnCellMouseEnter(e);
        _ipucu.SetToolTip(this, KesilenYazi(e.RowIndex, e.ColumnIndex));
    }

    /// <summary>Yazı sütuna sığmayıp "..." ile kesildiyse tamamını verir; ipucu olarak gösterilir.</summary>
    private string? KesilenYazi(int satir, int sutun)
    {
        if (satir < 0 || sutun < 0 || Rows[satir].Cells[sutun].FormattedValue is not string { Length: > 0 } yazi) return null;
        return TextRenderer.MeasureText(yazi, Font).Width + this.Px(8) > Columns[sutun].Width ? yazi : null;
    }

    protected override void OnCellMouseClick(DataGridViewCellMouseEventArgs e)
    {
        base.OnCellMouseClick(e);
        int islem = IslemBul(e);
        if (e.Button == MouseButtons.Left && islem >= 0) _islemler[islem].Calistir(Rows[e.RowIndex].Tag!);
    }

    protected override void OnCellMouseDoubleClick(DataGridViewCellMouseEventArgs e)
    {
        base.OnCellMouseDoubleClick(e);
        if (e.RowIndex >= 0 && Columns[e.ColumnIndex].Name != IslemSutunu) SatirAcildi?.Invoke(Rows[e.RowIndex].Tag!);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && SeciliVeri is { } veri)
        {
            SatirAcildi?.Invoke(veri);
            e.Handled = true;
            return;
        }
        base.OnKeyDown(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) _ipucu.Dispose();
        base.Dispose(disposing);
    }
}

/// <summary>Tabloda rozet olarak çizilecek değer. Renk işlev olduğu için tema değişince güncel kalır.</summary>
public record RozetDegeri(string Metin, Func<Color> Renk, Ikon Ikon) : IComparable
{
    public int CompareTo(object? diger) => string.Compare(Metin, (diger as RozetDegeri)?.Metin, true, MetinYardimcisi.Turkce);
    public override string ToString() => Metin;

    public static RozetDegeri Durumdan(KayipEsya e) => e.Durum == EsyaDurumu.TeslimEdildi
        ? new(e.DurumAdi, () => TemaYoneticisi.Renk.Basari, Ikon.OnayDaire)
        : new(e.DurumAdi, () => TemaYoneticisi.Renk.Uyari, Ikon.SaatDuvar);

    public static RozetDegeri Turden(KayipEsya e) => e.KimlikNoZorunlu
        ? new("Değerli", () => TemaYoneticisi.Renk.Vurgu, Ikon.Mucevher)
        : new("Standart", () => TemaYoneticisi.Renk.IkincilMetin, Ikon.Etiket);
}

/// <summary>Tabloda küçük fotoğraf, fotoğraf yoksa kategori ikonu.</summary>
public record KucukResim(byte[]? Veri, Ikon Ikon) : IComparable
{
    public int CompareTo(object? diger) => (Veri != null).CompareTo((diger as KucukResim)?.Veri != null);
    public override string ToString() => "";
}
