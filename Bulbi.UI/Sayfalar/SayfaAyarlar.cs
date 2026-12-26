using Bulbi.Entities;
using Bulbi.UI.Formlar;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Beş bölümlü ayarlar: Genel, Görünüm, Yönetim, Güvenlik, Hakkında.</summary>
public partial class SayfaAyarlar : SayfaTabani
{
    private static readonly int[] _kilitDakikalari = [0, 1, 5, 10, 15, 30]; // 0: otomatik kilit kapalı
    private readonly Dictionary<ModernButon, Kart> _sekmeler;
    private readonly bool _yonetici;

    public SayfaAyarlar(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        _yonetici = S.Oturum.YoneticiMi;
        _sekmeler = new Dictionary<ModernButon, Kart>
        {
            [btnGenel] = kartGenel, [btnGorunum] = kartGorunum, [btnYonetim] = kartYonetim, [btnGuvenlik] = kartGuvenlik, [btnHakkinda] = kartHakkinda
        };
        kutuLogo.HataOlustu += mesaj => Ana.Bildir(mesaj, ToastTuru.Hata);
        lstKilitSuresi.Doldur(_kilitDakikalari.Select(d => d == 0 ? "Kapalı" : $"{d} dakika"));
        TablolariHazirla();
        HakkindaYaz();

        // Kurum ayarlarını yalnızca Yönetici değiştirebilir. İş katmanı da aynı denetimi yapar.
        Control[] yoneticiAlanlari =
        [
            txtKurum, txtKurumTelefon, txtAdres, txtGorevli, kutuLogo, btnLogoKaldir, btnGenelKaydet, btnKategoriEkle, btnKonumEkle, btnDolapEkle,
            txtIlkUyari, txtIkinciUyari, txtSaklama, btnSureKaydet, lstKilitSuresi, anahtarMaske, btnGuvenlikKaydet
        ];
        foreach (Control alan in yoneticiAlanlari) alan.Enabled = _yonetici;
        lblYetki.Visible = !_yonetici;
    }

    public override string Baslik => "Ayarlar";

    /// <summary>Tabloları ve görünüm seçimlerini yeniler. Yazı kutularına dokunmaz; yazılan bilgi kaybolmaz.</summary>
    public override void Yenile()
    {
        tabloKategori.Goster(S.Tanimlar.KategorileriGetir());
        tabloKonum.Goster(S.Tanimlar.KonumlariGetir());
        tabloDolap.Goster(S.Depo.DolaplariGetir());

        KullaniciTercihleri t = KullaniciTercihleri.Aktif;
        (secAcik.Checked, secKoyu.Checked, secSistem.Checked) = (t.Tema == TemaSecimi.Acik, t.Tema == TemaSecimi.Koyu, t.Tema == TemaSecimi.Sistem);
        (anahtarAnimasyon.Checked, anahtarKart.Checked) = (t.Animasyon, t.KartGorunumu);
        secVurgu.Secili = t.Vurgu;
        secVurgu.Invalidate();
    }

    /// <summary>Sayfa her açıldığında kutulara kayıtlı ayarlar yazılır.</summary>
    protected override void OnParentChanged(EventArgs e)
    {
        base.OnParentChanged(e);
        if (Parent != null) Dene(KutulariDoldur);
    }

    private void KutulariDoldur()
    {
        KurumAyarlari a = S.Tanimlar.AyarlariGetir();
        txtKurum.Text = a.KurumAdi;
        txtKurumTelefon.Text = a.Telefon;
        txtAdres.Text = a.Adres;
        txtGorevli.Text = a.GorevliAdi;
        kutuLogo.Fotograf = a.Logo;
        txtIlkUyari.Text = a.IlkUyariGun.ToString();
        txtIkinciUyari.Text = a.IkinciUyariGun.ToString();
        txtSaklama.Text = a.SaklamaSuresiGun.ToString();
        lstKilitSuresi.SeciliMetin = a.OtomatikKilitDakika == 0 ? "Kapalı" : $"{a.OtomatikKilitDakika} dakika";
        anahtarMaske.Checked = a.KisiselBilgileriMaskele;
        foreach (ModernMetinKutusu kutu in new[] { txtKurum, txtGorevli, txtSaklama, txtEskiSifre, txtYeniSifre, txtYeniSifreTekrar }) kutu.Hata = "";
        txtEskiSifre.Text = txtYeniSifre.Text = txtYeniSifreTekrar.Text = "";
    }

    private void Sekme_Click(object? sender, EventArgs e)
    {
        foreach ((ModernButon dugme, Kart kart) in _sekmeler) kart.Visible = dugme.Secili = dugme == sender;
        lblYetki.Visible = !_yonetici && (sender == btnGenel || sender == btnYonetim || sender == btnGuvenlik);
    }

    public override bool Kaydet()
    {
        if (!_yonetici) return false;
        if (kartGenel.Visible) btnGenelKaydet_Click(this, EventArgs.Empty);
        else if (kartYonetim.Visible) btnSureKaydet_Click(this, EventArgs.Empty);
        else if (kartGuvenlik.Visible) btnGuvenlikKaydet_Click(this, EventArgs.Empty);
        else return false;
        return true;
    }

    /// <summary>
    /// Kayıtlı ayarların kopyasını alır, istenen alanları değiştirir ve kaydeder.
    /// Diğer bölümlerin ayarları olduğu gibi kalır.
    /// </summary>
    private void AyarKaydet(Action<KurumAyarlari> degistir, string mesaj, Dictionary<string, ModernMetinKutusu>? alanlar = null)
    {
        foreach (ModernMetinKutusu kutu in alanlar?.Values.ToArray() ?? []) kutu.Hata = "";
        try
        {
            KurumAyarlari ayarlar = S.Tanimlar.AyarlariGetir();
            degistir(ayarlar);
            S.Tanimlar.AyarlariKaydet(ayarlar);
            Ana.Bildir(mesaj);
        }
        catch (IsKuraliHatasi hata) when (hata.Alan != null && alanlar?.ContainsKey(hata.Alan) == true)
        {
            alanlar[hata.Alan].Hata = hata.Message;
            Ana.Bildir(hata.Message, ToastTuru.Hata);
        }
        catch (Exception hata) when (hata is IsKuraliHatasi or VeritabaniHatasi)
        {
            Ana.Bildir(hata.Message, ToastTuru.Hata);
        }
    }

    // ------------------------ GENEL ------------------------

    private void btnGenelKaydet_Click(object? sender, EventArgs e) => AyarKaydet(a =>
    {
        a.KurumAdi = txtKurum.Text.Trim();
        a.Telefon = txtKurumTelefon.Text.Trim();
        a.Adres = txtAdres.Text.Trim();
        a.GorevliAdi = txtGorevli.Text.Trim();
        a.Logo = kutuLogo.Fotograf;
    }, "Kurum bilgileri kaydedildi.", new() { [nameof(KurumAyarlari.KurumAdi)] = txtKurum, [nameof(KurumAyarlari.GorevliAdi)] = txtGorevli });

    private void btnLogoKaldir_Click(object? sender, EventArgs e) => kutuLogo.Fotograf = null;

    // ------------------------ GÖRÜNÜM ------------------------

    private void Tema_Click(object? sender, EventArgs e)
    {
        KullaniciTercihleri.Aktif.Tema = sender == secAcik ? TemaSecimi.Acik : sender == secKoyu ? TemaSecimi.Koyu : TemaSecimi.Sistem;
        KullaniciTercihleri.Aktif.UygulaVeKaydet();
    }

    private void secVurgu_RenkSecildi(string ad)
    {
        KullaniciTercihleri.Aktif.Vurgu = ad;
        KullaniciTercihleri.Aktif.UygulaVeKaydet();
    }

    private void Tercih_Click(object? sender, EventArgs e)
    {
        KullaniciTercihleri.Aktif.Animasyon = anahtarAnimasyon.Checked;
        KullaniciTercihleri.Aktif.KartGorunumu = anahtarKart.Checked;
        KullaniciTercihleri.Aktif.UygulaVeKaydet();
    }

    // ------------------------ YÖNETİM ------------------------

    private void TablolariHazirla()
    {
        bool Yonetici(object _) => _yonetici;

        tabloKategori.SutunEkle<Kategori>("Kategoriler", k => k.Ad, 100);
        tabloKategori.IslemlerEkle(
            new SatirIslemi(Ikon.Kalem, "Adını değiştir", v => AdDegistir("Kategori", ((Kategori)v).Ad, ad => S.Tanimlar.KategoriAdiDegistir(((Kategori)v).Id, ad)), Yonetici),
            new SatirIslemi(Ikon.Cop, "Sil", v => TanimSil("Kategori", ((Kategori)v).Ad, () => S.Tanimlar.KategoriSil(((Kategori)v).Id)), Yonetici));

        tabloKonum.SutunEkle<Konum>("Konumlar", k => k.Ad, 100);
        tabloKonum.IslemlerEkle(
            new SatirIslemi(Ikon.Kalem, "Adını değiştir", v => AdDegistir("Konum", ((Konum)v).Ad, ad => S.Tanimlar.KonumAdiDegistir(((Konum)v).Id, ad)), Yonetici),
            new SatirIslemi(Ikon.Cop, "Sil", v => TanimSil("Konum", ((Konum)v).Ad, () => S.Tanimlar.KonumSil(((Konum)v).Id)), Yonetici));

        tabloDolap.SutunEkle<string>("Dolaplar", d => $"{d} dolabı", 100);
        tabloDolap.IslemlerEkle(new SatirIslemi(Ikon.Cop, "Boş dolabı sil", v => TanimSil("Dolap", $"{v} dolabı", () => S.Depo.DolapSil((string)v)), Yonetici));
    }

    private void AdDegistir(string tur, string eskiAd, Action<string> degistir)
    {
        string? ad = FrmOnay.YaziIste(Pencere, $"{tur} adını değiştir", "Bu adı kullanan bütün kayıtlar da güncellenir.", "Kaydet", Ikon.Kalem, eskiAd);
        if (ad != null && ad != eskiAd && Dene(() => degistir(ad))) Ana.Bildir($"{tur} adı güncellendi.");
    }

    private void TanimSil(string tur, string ad, Action sil)
    {
        if (FrmOnay.Sor(Pencere, $"{tur} silinsin mi?", $"\"{ad}\" silinecek. Kullanılan kayıtlar silinemez.", "Sil", Ikon.Cop, ButonStili.Tehlike) && Dene(sil))
            Ana.Bildir($"{tur} silindi.");
    }

    private void btnKategoriEkle_Click(object? sender, EventArgs e)
    {
        string? ad = FrmOnay.YaziIste(Pencere, "Yeni kategori", "Kategorinin adını yazın.", "Ekle", Ikon.Etiket);
        if (ad != null && Dene(() => S.Tanimlar.KategoriEkle(ad))) Ana.Bildir("Kategori eklendi.");
    }

    private void btnKonumEkle_Click(object? sender, EventArgs e)
    {
        string? ad = FrmOnay.YaziIste(Pencere, "Yeni konum", "Yerleşkedeki yerin adını yazın.", "Ekle", Ikon.Konum);
        if (ad != null && Dene(() => S.Tanimlar.KonumEkle(ad))) Ana.Bildir("Konum eklendi.");
    }

    private void btnDolapEkle_Click(object? sender, EventArgs e)
    {
        if (!FrmOnay.Sor(Pencere, "Yeni dolap eklensin mi?", "Depoya 12 bölmeli yeni bir dolap eklenecek.", "Dolap Ekle", Ikon.Depo)) return;
        string ad = "";
        if (Dene(() => ad = S.Depo.DolapEkle())) Ana.Bildir($"{ad} dolabı eklendi.");
    }

    private void btnSureKaydet_Click(object? sender, EventArgs e) => AyarKaydet(a =>
    {
        a.IlkUyariGun = GunOku(txtIlkUyari);
        a.IkinciUyariGun = GunOku(txtIkinciUyari);
        a.SaklamaSuresiGun = GunOku(txtSaklama);
    }, "Süreler kaydedildi.");

    /// <summary>Yazıyı sayıya çevirir. TryParse, "abc" gibi bir yazıda programı durdurmadan false döner.</summary>
    private static int GunOku(ModernMetinKutusu kutu) => int.TryParse(kutu.Text, out int gun) && gun > 0
        ? gun
        : throw new IsKuraliHatasi($"\"{kutu.Baslik}\" için sıfırdan büyük bir sayı yazın.");

    // ------------------------ GÜVENLİK ------------------------

    private void btnGuvenlikKaydet_Click(object? sender, EventArgs e) => AyarKaydet(a =>
    {
        a.OtomatikKilitDakika = lstKilitSuresi.SeciliMetin == "Kapalı" ? 0 : int.Parse(lstKilitSuresi.SeciliMetin.Split(' ')[0]);
        a.KisiselBilgileriMaskele = anahtarMaske.Checked;
    }, "Güvenlik ayarları kaydedildi.");

    private void btnSifreDegistir_Click(object? sender, EventArgs e)
    {
        Dictionary<string, ModernMetinKutusu> alanlar = new() { ["EskiSifre"] = txtEskiSifre, ["YeniSifre"] = txtYeniSifre, ["YeniSifreTekrar"] = txtYeniSifreTekrar };
        foreach (ModernMetinKutusu kutu in alanlar.Values) kutu.Hata = "";
        try
        {
            S.Oturum.SifreDegistir(txtEskiSifre.Text, txtYeniSifre.Text, txtYeniSifreTekrar.Text);
            foreach (ModernMetinKutusu kutu in alanlar.Values) kutu.Text = "";
            Ana.Bildir("Şifreniz değiştirildi.");
        }
        catch (IsKuraliHatasi hata) when (hata.Alan != null && alanlar.ContainsKey(hata.Alan))
        {
            alanlar[hata.Alan].Hata = hata.Message;
            alanlar[hata.Alan].Odaklan();
        }
        catch (Exception hata) when (hata is IsKuraliHatasi or VeritabaniHatasi)
        {
            Ana.Bildir(hata.Message, ToastTuru.Hata);
        }
    }

    private void btnKilitle_Click(object? sender, EventArgs e) => Ana.Kilitle();

    // ------------------------ HAKKINDA ------------------------

    private void HakkindaYaz()
    {
        lstHakkinda.Goster(
            ("Sürüm", "1.0.0"),
            ("Hazırlayan", "Esra Öztürk (G06)"),
            ("Ders projesi", "Nesne Yönelimli Programlama - Kayıp Eşya ve Teslim Takibi"),
            ("Teknolojiler", "C#, .NET 10, Windows Forms, SQL Server"),
            ("Mimari", "Arayüz, iş katmanı, veri katmanı ve varlıklar"),
            ("Veri", S.SqlKullaniliyor ? "SQL Server veritabanı" : "Program belleği (kapanınca başa döner)"),
            ("Kütüphaneler", "PDFsharp-MigraDoc, ClosedXML, FlashCap"),
            ("İkonlar", "Material Design Icons (Apache 2.0)"));
    }
}
