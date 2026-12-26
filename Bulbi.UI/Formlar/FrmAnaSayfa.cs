using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Sayfalar;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>
/// Programın ana penceresi: solda menü, üstte arama ve bildirimler, ortada seçilen sayfa.
/// Menüye basınca yeni pencere açılmaz; ortadaki sayfa değişir.
/// </summary>
public partial class FrmAnaSayfa : ModernForm, IAnaPencere, IMessageFilter
{
    private readonly Dictionary<Sayfa, MenuDugmesi> _menu;
    private readonly Dictionary<Sayfa, SayfaTabani> _sayfalar = []; // bir kez açılan sayfa saklanır
    private readonly BildirimPaneli _bildirimPaneli = new() { Size = new Size(430, 460) };
    private readonly LogoPaneli _kilitPerdesi = new() { Dock = DockStyle.Fill, Visible = false };
    private SayfaTabani? _acikSayfa;
    private DateTime _sonHareket = DateTime.Now;
    private bool _yenilemeBekliyor, _kilitli;

    public FrmAnaSayfa(Servisler servisler)
    {
        InitializeComponent();
        Servisler = servisler;
        _menu = new Dictionary<Sayfa, MenuDugmesi>
        {
            [Sayfa.AnaSayfa] = menuAnaSayfa, [Sayfa.Esyalar] = menuEsyalar, [Sayfa.Kayiplar] = menuKayiplar,
            [Sayfa.Eslesmeler] = menuEslesmeler, [Sayfa.Depo] = menuDepo,
            [Sayfa.Teslimler] = menuTeslimler, [Sayfa.Raporlar] = menuRaporlar, [Sayfa.Gecmis] = menuGecmis, [Sayfa.Ayarlar] = menuAyarlar
        };
        Controls.Add(_bildirimPaneli);
        Controls.Add(_kilitPerdesi);
        _bildirimPaneli.TumuOkundu += () => Dene(() => { Servisler.Bildirimler.TumunuOkunduYap(); BildirimleriYenile(); });
        _bildirimPaneli.BildirimSecildi += BildirimiAc;

        pnlKisi.Goster(servisler.Oturum.Aktif!.KullaniciAdi, servisler.Oturum.Aktif.RolAdi);
        lblDurum.Text = servisler.SqlKullaniliyor
            ? "SQL modu • Veriler bölüm sunucusundaki veritabanında saklanır."
            : "BULBİ • Kayıp Eşya Yönetim Sistemi";

        var ipucu = new ToolTip();
        components!.Add(ipucu); // pencere kapanınca ipuçları da temizlensin
        ipucu.SetToolTip(btnTema, "Açık / koyu tema");
        ipucu.SetToolTip(btnKilit, "Oturumu kilitle (Ctrl+L)");
        ipucu.SetToolTip(btnBildirim, "Bildirimler");

        txtArama.KeyDown += txtArama_KeyDown;
        servisler.Islemler.VeriDegisti += VeriDegisti;
        TemaYoneticisi.TemaDegisti += TemaDegisti;
        Application.AddMessageFilter(this); // otomatik kilit için fare ve klavye hareketini izler
    }

    public Servisler Servisler { get; }

    /// <summary>Kullanıcı "Çıkış Yap" dediyse true; Program.cs giriş ekranına döner.</summary>
    public bool OturumKapatildi { get; private set; }

    protected override Color Zemin => TemaYoneticisi.Renk.ArkaPlan;

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);
        ActiveControl = null; // imleç arama kutusunda beklemesin, kutudaki ipucu yazısı görünsün
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        if (Screen.FromControl(this).WorkingArea.Width <= 1400) WindowState = FormWindowState.Maximized; // küçük ekranda tam ekran başla
        TemaDugmesiniAyarla();
        SaatiYaz();
        Dene(Servisler.Bildirimler.SureleriDenetle);
        SayfayaGit(Sayfa.AnaSayfa);
        BildirimleriYenile();
    }

    // ------------------------ SAYFALAR ------------------------

    public void SayfayaGit(Sayfa sayfa)
    {
        _bildirimPaneli.Visible = false;
        if (!_sayfalar.TryGetValue(sayfa, out SayfaTabani? yeni)) _sayfalar[sayfa] = yeni = SayfaOlustur(sayfa);
        _menu[sayfa].Checked = true;
        lblBaslik.Text = yeni.Baslik;

        if (_acikSayfa != yeni)
        {
            pnlIcerik.SuspendLayout();
            if (_acikSayfa != null) pnlIcerik.Controls.Remove(_acikSayfa); // sayfa silinmez, sonra tekrar gösterilir
            pnlIcerik.Controls.Add(yeni);
            _acikSayfa = yeni;
            TemaYoneticisi.Boya(yeni); // sayfa gizliyken tema değişmiş olabilir
            pnlIcerik.ResumeLayout();
            // Hafif geçiş: sayfa birkaç piksel aşağıdan yerine oturur.
            Padding asil = yeni.KenarBoslugu;
            Animasyon.Oynat(yeni, 160, t => yeni.Padding = new Padding(
                this.Px(asil.Left), this.Px(asil.Top) + (int)(this.Px(14) * (1 - t)), this.Px(asil.Right), this.Px(asil.Bottom)));
        }
        Dene(yeni.Yenile);
    }

    /// <summary>Menüdeki seçime göre doğru sayfa nesnesini oluşturur. Hepsi SayfaTabani türündedir.</summary>
    private SayfaTabani SayfaOlustur(Sayfa sayfa) => sayfa switch
    {
        Sayfa.Esyalar => new SayfaEsyalar(this),
        Sayfa.Kayiplar => new SayfaKayiplar(this),
        Sayfa.Eslesmeler => new SayfaEslesmeler(this),
        Sayfa.Depo => new SayfaDepo(this),
        Sayfa.Teslimler => new SayfaTeslimler(this),
        Sayfa.Raporlar => new SayfaRaporlar(this),
        Sayfa.Gecmis => new SayfaGecmis(this),
        Sayfa.Ayarlar => new SayfaAyarlar(this),
        _ => new SayfaAnaSayfa(this)
    };

    private void Menu_Click(object? sender, EventArgs e) => SayfayaGit(_menu.First(m => m.Value == sender).Key);

    public void EsyalariGoster(EsyaFiltresi filtre)
    {
        SayfayaGit(Sayfa.Esyalar);
        ((SayfaEsyalar)_sayfalar[Sayfa.Esyalar]).FiltreUygula(filtre);
    }

    public void TeslimleriGoster(DateTime baslangic, DateTime bitis)
    {
        SayfayaGit(Sayfa.Teslimler);
        ((SayfaTeslimler)_sayfalar[Sayfa.Teslimler]).TarihUygula(baslangic, bitis);
    }

    public void EslesmeyiGoster(int? kayipBildirimiId, int? esyaId)
    {
        SayfayaGit(Sayfa.Eslesmeler);
        ((SayfaEslesmeler)_sayfalar[Sayfa.Eslesmeler]).Sec(kayipBildirimiId, esyaId);
    }

    // ------------------------ PENCERELER ------------------------

    /// <summary>En üstte açık duran pencere. Yeni pencere onun üzerinde açılır.</summary>
    private Form EnUstteki => Application.OpenForms.OfType<ModernForm>().LastOrDefault(f => f.Modal && f.Visible) ?? this;

    /// <summary>Pencereyi açar, kapanınca kaynaklarını temizler. Kayıt bulunamazsa sebebi bildirilir.</summary>
    private void PencereAc<T>(Func<T> olustur, Action<T>? tamamsa = null) where T : ModernForm => Dene(() =>
    {
        using T pencere = olustur();
        if (pencere.PerdeyleGoster(EnUstteki) == DialogResult.OK) tamamsa?.Invoke(pencere);
    });

    public void DetayAc(int esyaId) => PencereAc(() => new FrmEsyaDetay(this, esyaId));

    public void TeslimAc(int esyaId) => Dene(() =>
    {
        // Kural 1: teslim edilmiş eşya ikinci kez teslim edilemez. Uyarı metni iş katmanından gelir.
        Servisler.Esyalar.TeslimeUygunlukDenetle(esyaId);
        PencereAc(() => new FrmTeslimEt(Servisler, esyaId), _ =>
        {
            KayipEsya esya = Servisler.Esyalar.Getir(esyaId);
            if (FrmOnay.Sor(EnUstteki, "Teslim tamamlandı", $"\"{esya.Ad}\" sahibine teslim edildi. Teslim tutanağını şimdi açmak ister misiniz?",
                "Tutanağı Aç", Ikon.OnayDaire, ButonStili.Basari, "Daha sonra"))
                BelgeAc(Servisler.Belgeler.TeslimTutanagi(esya));
        });
    });

    public void EsyaFormuAc(int? esyaId = null) => PencereAc(() => new FrmEsyaEkle(this, esyaId), pencere =>
    {
        int id = pencere.KaydedilenId!.Value;
        EslesmeyiBildir(esyaId == null ? "Eşya kaydedildi." : "Değişiklikler kaydedildi.", Servisler.Eslestirme.YeniKaydiKarsilastir(esyaId: id));
    });

    public void KayipFormuAc(int? bildirimId = null) => PencereAc(() => new FrmKayipBildirimi(this, bildirimId), pencere =>
    {
        // Bildirim kapatıldıysa KaydedilenId boştur, karşılaştırma yapılmaz.
        if (pencere.KaydedilenId is { } id) EslesmeyiBildir("Kayıp bildirimi kaydedildi.", Servisler.Eslestirme.YeniKaydiKarsilastir(kayipBildirimiId: id));
        else Bildir("Kayıp bildirimi kapatıldı.");
    });

    /// <summary>Kayıttan sonra benzer eşya bulunduysa bildirime tıklayınca karşılaştırma açılır.</summary>
    private void EslesmeyiBildir(string mesaj, List<EslesmeSonucu> eslesmeler)
    {
        if (eslesmeler.Count == 0)
        {
            Bildir(mesaj);
            return;
        }
        EslesmeSonucu ilk = eslesmeler[0];
        Toast.Goster(EnUstteki, $"{mesaj} %{ilk.Puan} benzerlikle olası eşleşme bulundu. Karşılaştırmak için tıklayın.", ToastTuru.Bilgi,
            () =>
            {
                // Arada açık detay penceresi varsa önce o kapanır, sonra karşılaştırma sayfasına geçilir.
                foreach (ModernForm acik in Application.OpenForms.OfType<ModernForm>().Where(f => f.Modal).ToList()) acik.Close();
                EslesmeyiGoster(ilk.Bildirim.Id, ilk.Esya.Id);
            });
    }

    public void BelgeAc(Belge belge) => PencereAc(() => new FrmBelge(belge, Servisler.Pdf));

    public void Bildir(string metin, ToastTuru tur = ToastTuru.Basari) => Toast.Goster(EnUstteki, metin, tur);

    // ------------------------ VERİ DEĞİŞİNCE YENİLEME ------------------------

    /// <summary>
    /// Bir işlem birden çok kayıt üretebilir (teslim + bölme boşaltma + bildirim). Her biri için ekranı
    /// ayrı ayrı yenilemek yerine BeginInvoke ile sıraya bir kez yenileme koyuyoruz.
    /// </summary>
    private void VeriDegisti()
    {
        if (_yenilemeBekliyor || !IsHandleCreated) return;
        _yenilemeBekliyor = true;
        BeginInvoke(() =>
        {
            _yenilemeBekliyor = false;
            if (_acikSayfa != null) Dene(_acikSayfa.Yenile);
            BildirimleriYenile();
        });
    }

    // ------------------------ BİLDİRİMLER ------------------------

    private void BildirimleriYenile() => Dene(() =>
    {
        btnBildirim.Rozet = Servisler.Bildirimler.OkunmamisSayisi();
        if (_bildirimPaneli.Visible) _bildirimPaneli.Goster(Servisler.Bildirimler.TumunuGetir());
    });

    private void btnBildirim_Click(object? sender, EventArgs e)
    {
        _bildirimPaneli.Visible = !_bildirimPaneli.Visible;
        if (!_bildirimPaneli.Visible) return;
        _bildirimPaneli.Location = new Point(ClientSize.Width - _bildirimPaneli.Width - this.Px(16), pnlUst.Bottom + this.Px(6));
        _bildirimPaneli.Height = Math.Min(this.Px(520), ClientSize.Height - pnlUst.Bottom - this.Px(50));
        _bildirimPaneli.BringToFront();
        BildirimleriYenile();
    }

    /// <summary>Bildirime tıklanınca ilgili kaydı açar.</summary>
    private void BildirimiAc(Bildirim b)
    {
        _bildirimPaneli.Visible = false;
        Dene(() => Servisler.Bildirimler.OkunduYap(b.Id));
        BildirimleriYenile();
        if (b.Tur == BildirimTuru.OlasiEslesme) EslesmeyiGoster(b.KayipBildirimiId, b.EsyaId);
        else if (b.Tur == BildirimTuru.DepoDoluyor) SayfayaGit(Sayfa.Depo);
        else if (b.EsyaId is { } id) DetayAc(id);
    }

    // ------------------------ ÜST ÇUBUK VE KISAYOLLAR ------------------------

    private void txtArama_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode != Keys.Enter) return;
        e.SuppressKeyPress = true; // Enter'ın "ding" sesini engeller
        EsyalariGoster(new EsyaFiltresi { Arama = txtArama.Text });
        txtArama.Text = "";
    }

    private void btnKilit_Click(object? sender, EventArgs e) => Kilitle();

    private void btnTema_Click(object? sender, EventArgs e) => KullaniciTercihleri.Aktif.TemayiCevir();

    /// <summary>Tema üst düğmeden de Ayarlar sayfasından da değişse burası çalışır.</summary>
    private void TemaDegisti()
    {
        TemaDugmesiniAyarla();
        if (_acikSayfa != null) Dene(_acikSayfa.Yenile); // liste satırlarındaki renkler de yeni temadan alınsın
    }

    private void TemaDugmesiniAyarla() => btnTema.Ikon = TemaYoneticisi.KoyuMu ? Ikon.Gunes : Ikon.Ay;

    /// <summary>Klavye kısayolları. Sayfa o işlemi desteklemiyorsa (false dönerse) tuş normal görevini yapar.</summary>
    protected override bool ProcessCmdKey(ref Message msg, Keys tuslar)
    {
        bool yapildi = true;
        switch (tuslar)
        {
            case Keys.Control | Keys.N: EsyaFormuAc(); break;
            case Keys.Control | Keys.F: if (_acikSayfa?.AramayaOdaklan() != true) txtArama.Odaklan(); break;
            case Keys.Control | Keys.S: yapildi = _acikSayfa?.Kaydet() == true; break;
            case Keys.Control | Keys.P: yapildi = _acikSayfa?.Yazdir() == true; break;
            case Keys.Control | Keys.E: yapildi = _acikSayfa?.ExceleAktar() == true; break;
            case Keys.Control | Keys.L: Kilitle(); break;
            case Keys.F5: if (_acikSayfa != null && Dene(_acikSayfa.Yenile)) Bildir("Veriler yenilendi.", ToastTuru.Bilgi); break;
            case Keys.Escape when _bildirimPaneli.Visible: _bildirimPaneli.Visible = false; break;
            default: yapildi = false; break;
        }
        return yapildi || base.ProcessCmdKey(ref msg, tuslar);
    }

    // ------------------------ KİLİT VE ÇIKIŞ ------------------------

    private void zamanlayici_Tick(object? sender, EventArgs e)
    {
        SaatiYaz();
        if (_kilitli) return;
        Dene(Servisler.Bildirimler.SureleriDenetle);
        int dakika = 0;
        Dene(() => dakika = Servisler.Tanimlar.AyarlariGetir().OtomatikKilitDakika);
        if (dakika > 0 && DateTime.Now - _sonHareket >= TimeSpan.FromMinutes(dakika)) Kilitle();
    }

    private void SaatiYaz() => lblSaat.Text = DateTime.Now.ToString("d MMMM yyyy  HH:mm", MetinYardimcisi.Turkce);

    /// <summary>Programa gelen her Windows mesajı önce buradan geçer; fare ya da klavye ise zamanı not alırız.</summary>
    public bool PreFilterMessage(ref Message m)
    {
        const int farehareketi = 0x0200, tusBasma = 0x0100, fareTiklama = 0x0201, tekerlek = 0x020A;
        if (m.Msg is farehareketi or tusBasma or fareTiklama or tekerlek) _sonHareket = DateTime.Now;
        return false; // false: mesajı engelleme, normal yoluna devam etsin
    }

    /// <summary>Ekrandaki bilgileri gizler ve şifre sorar.</summary>
    public void Kilitle()
    {
        if (_kilitli) return;
        _kilitli = true;
        _bildirimPaneli.Visible = false;
        // Açık kalan pencerelerdeki kişisel bilgiler de görünmesin.
        List<Form> acikPencereler = Application.OpenForms.Cast<Form>().Where(f => f != this && f.Visible).ToList();
        List<double> saydamliklar = acikPencereler.Select(f => f.Opacity).ToList();
        acikPencereler.ForEach(f => f.Opacity = 0);
        _kilitPerdesi.Visible = true;
        _kilitPerdesi.BringToFront();

        DialogResult sonuc;
        using (var giris = new FrmGiris(Servisler, kilitEkrani: true)) sonuc = giris.ShowDialog(this);

        _kilitPerdesi.Visible = false;
        _kilitli = false;
        _sonHareket = DateTime.Now;
        if (sonuc == DialogResult.OK)
        {
            for (int i = 0; i < acikPencereler.Count; i++) acikPencereler[i].Opacity = saydamliklar[i];
            return;
        }
        acikPencereler.ForEach(f => f.Close());
        OturumKapatildi = sonuc == DialogResult.Abort; // "Başka hesapla giriş" değilse program kapanır
        Close();
    }

    private void menuCikis_Click(object? sender, EventArgs e)
    {
        OturumKapatildi = true;
        Close();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        Servisler.Islemler.VeriDegisti -= VeriDegisti;
        TemaYoneticisi.TemaDegisti -= TemaDegisti;
        Application.RemoveMessageFilter(this);
        foreach (SayfaTabani sayfa in _sayfalar.Values) sayfa.Dispose();
        Servisler.Oturum.CikisYap();
    }
}
