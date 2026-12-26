using System.Globalization;
using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>
/// Eşya ekleme ve düzenleme penceresi. Form yalnızca kutulardaki bilgileri toplar;
/// kuralları (boş ad, ileri tarih, dolu bölme) iş katmanı denetler.
/// </summary>
public partial class FrmEsyaEkle : ModernForm
{
    private const string DepoyaKonmadi = "Depoya konmadı";
    private readonly IAnaPencere _ana;
    private readonly KayipEsya? _duzenlenen; // null ise yeni kayıt yapılıyor

    public FrmEsyaEkle(IAnaPencere ana, int? esyaId = null)
    {
        InitializeComponent();
        _ana = ana;
        if (esyaId != null) _duzenlenen = S.Esyalar.Getir(esyaId.Value);

        // İş kuralı hatası hangi alanı söylüyorsa mesaj o kutunun altında görünür.
        Alanlar[nameof(KayipEsya.Ad)] = txtAd;
        Alanlar[nameof(KayipEsya.Konum)] = lstKonum;
        Alanlar[nameof(KayipEsya.BulunmaTarihi)] = secTarih;
        Alanlar[nameof(KayipEsya.BolmeKodu)] = lstBolme;
        kutuFoto.HataOlustu += mesaj => Toast.Goster(this, mesaj, ToastTuru.Hata);

        lstKategori.Doldur(S.Tanimlar.KategorileriGetir().Select(k => k.Ad));
        lstKonum.Doldur(S.Tanimlar.KonumlariGetir().Select(k => k.Ad));
        lstRenk.Doldur(RenkServisi.RenkAdlari);
        lstFiziksel.Doldur(["Yeni gibi", "Kullanılmış, sağlam", "Yıpranmış", "Hasarlı"]);
        lstDolap.Doldur([DepoyaKonmadi, .. S.Depo.DolaplariGetir().Select(d => d + " Dolabı")]);

        if (_duzenlenen == null) Temizle();
        else BilgileriYaz(_duzenlenen);
    }

    private Servisler S => _ana.Servisler;

    /// <summary>Kaydedilen eşyanın numarası; ana pencere eşleşme bildirimi göstermek için kullanır.</summary>
    public int? KaydedilenId { get; private set; }

    // ------------------------ FORMU DOLDURMA ------------------------

    private void Temizle()
    {
        foreach (ModernMetinKutusu kutu in tabloSol.Controls.OfType<ModernMetinKutusu>().Concat(tabloSag.Controls.OfType<ModernMetinKutusu>()))
            kutu.Text = "";
        foreach (AlanTabani alan in Alanlar.Values) alan.Hata = "";
        secStandart.Checked = true;
        lstKategori.SeciliMetin = "Diğer";
        lstKonum.SeciliIndeks = lstRenk.SeciliIndeks = -1;
        lstFiziksel.SeciliIndeks = 1;
        secTarih.Deger = DateTime.Today;
        txtSaat.Text = DateTime.Now.ToString("HH:mm");
        kutuFoto.Fotograf = null;
        oneriRenk.Goster(null);
        lblKayitNo.Text = S.Esyalar.SonrakiKayitNo();
        BolmeSec(S.Depo.BosBolmeOner()); // ilk boş bölmeyi kendisi önerir
    }

    private void BilgileriYaz(KayipEsya e)
    {
        Text = "Eşyayı Düzenle";
        lblBaslik.Text = "Eşya bilgilerini düzenle";
        lblKayitNo.Text = e.KayitNo;
        btnTemizle.Visible = btnKaydetYeni.Visible = false;

        // Kayıtlı bir nesnenin sınıfı sonradan değişemez; bu yüzden tür seçimi kapalıdır.
        secDegerli.Checked = e.KimlikNoZorunlu;
        secStandart.Enabled = secDegerli.Enabled = false;

        txtAd.Text = e.Ad;
        lstKategori.SeciliMetin = e.Kategori;
        txtMarka.Text = e.Marka;
        txtModel.Text = e.Model;
        txtSeriNo.Text = e.SeriNo;
        lstRenk.SeciliMetin = e.Renk;
        lstKonum.SeciliMetin = e.Konum;
        lstFiziksel.SeciliMetin = e.FizikselDurum;
        secTarih.Deger = e.BulunmaTarihi.Date;
        txtSaat.Text = e.BulunmaTarihi.ToString("HH:mm");
        txtBulan.Text = e.BulanKisi;
        txtBulanTelefon.Text = e.BulanTelefon;
        txtOzellik.Text = e.AyirtEdiciOzellikler;
        txtAciklama.Text = e.Aciklama;
        kutuFoto.Fotograf = e.Fotograf;
        BolmeSec(e.BolmeKodu);
        if (e.Durum == EsyaDurumu.TeslimEdildi) lstDolap.Enabled = lstBolme.Enabled = false; // teslim edilen eşya depoda değildir
    }

    // ------------------------ DEPO SEÇİMİ ------------------------

    private void BolmeSec(string? kod)
    {
        lstDolap.SeciliIndeks = 0;
        BolmeleriDoldur();
        if (kod == null) return;
        lstDolap.SeciliMetin = kod[..1] + " Dolabı"; // kodun ilk harfi dolabın adıdır: "A03"
        BolmeleriDoldur();
        lstBolme.SeciliMetin = kod;
    }

    private void lstDolap_SecimDegisti(object? sender, EventArgs e) => BolmeleriDoldur();

    /// <summary>Seçilen dolabın yalnızca boş bölmelerini (ve düzenlenen eşyanın kendi bölmesini) listeler.</summary>
    private void BolmeleriDoldur()
    {
        bool depoda = lstDolap.SeciliIndeks > 0;
        List<string> kodlar = !depoda ? [] : S.Depo.BolmeleriGetir()
            .Where(b => lstDolap.SeciliMetin.StartsWith(b.Bolme.Dolap + " ") && (!b.Dolu || b.Esya!.Id == _duzenlenen?.Id))
            .Select(b => b.Bolme.Kod).ToList();
        lstBolme.Doldur(kodlar);
        lstBolme.Enabled = depoda;
        if (lstBolme.SeciliIndeks < 0) lstBolme.SeciliIndeks = 0;
    }

    // ------------------------ KAYDETME ------------------------

    /// <summary>
    /// Kutulardaki bilgilerden nesne oluşturur. Seçilen karta göre DegerliEsya ya da StandartEsya üretilir;
    /// ikisi de KayipEsya olduğu için metot ortak türü döndürür (çok biçimlilik).
    /// </summary>
    private KayipEsya FormdanOku()
    {
        if (!TimeOnly.TryParseExact(txtSaat.Text.Trim(), ["HH:mm", "H:mm"], CultureInfo.InvariantCulture, DateTimeStyles.None, out TimeOnly saat))
        {
            txtSaat.Hata = "Saat 14:30 biçiminde olmalıdır.";
            throw new IsKuraliHatasi("Bulunduğu saati 14:30 biçiminde yazın.");
        }
        DateTime tarih = (secTarih.Deger ?? DateTime.Today).Date + saat.ToTimeSpan();

        KayipEsya esya = secDegerli.Checked ? new DegerliEsya(txtAd.Text) : new StandartEsya(txtAd.Text);
        esya.BulunmaTarihi = tarih;
        esya.Kategori = lstKategori.SeciliMetin.Length > 0 ? lstKategori.SeciliMetin : "Diğer";
        esya.Marka = txtMarka.Text.Trim();
        esya.Model = txtModel.Text.Trim();
        esya.SeriNo = txtSeriNo.Text.Trim();
        esya.Renk = lstRenk.SeciliMetin;
        esya.Konum = lstKonum.SeciliMetin;
        esya.FizikselDurum = lstFiziksel.SeciliMetin;
        esya.BulanKisi = txtBulan.Text.Trim();
        esya.BulanTelefon = txtBulanTelefon.Text.Trim();
        esya.AyirtEdiciOzellikler = txtOzellik.Text.Trim();
        esya.Aciklama = txtAciklama.Text.Trim();
        esya.Fotograf = kutuFoto.Fotograf;
        return esya;
    }

    private bool Kaydet() => Dene(() =>
    {
        KayipEsya esya = FormdanOku();
        string? bolme = lstDolap.SeciliIndeks > 0 && lstBolme.SeciliIndeks >= 0 ? lstBolme.SeciliMetin : null;
        if (_duzenlenen == null)
        {
            S.Esyalar.EsyaEkle(esya, bolme);
            KaydedilenId = esya.Id;
        }
        else
        {
            S.Esyalar.EsyaGuncelle(_duzenlenen.Id, esya, bolme);
            KaydedilenId = _duzenlenen.Id;
        }
    });

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        if (Kaydet()) DialogResult = DialogResult.OK;
    }

    private void btnKaydetYeni_Click(object? sender, EventArgs e)
    {
        if (!Kaydet()) return;
        string no = lblKayitNo.Text;
        int eslesme = S.Eslestirme.YeniKaydiKarsilastir(esyaId: KaydedilenId).Count;
        Temizle();
        pnlKaydir.AutoScrollPosition = Point.Empty;
        txtAd.Odaklan();
        Toast.Goster(this, eslesme == 0 ? $"{no} kaydedildi. Yeni eşya girebilirsiniz." : $"{no} kaydedildi. {eslesme} olası eşleşme bulundu.");
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => Temizle();
    private void btnIptal_Click(object? sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys tuslar)
    {
        if (tuslar != (Keys.Control | Keys.S)) return base.ProcessCmdKey(ref msg, tuslar);
        btnKaydet_Click(this, EventArgs.Empty);
        return true;
    }

    protected override void OnShown(EventArgs e) { base.OnShown(e); txtAd.Odaklan(); }

    // ------------------------ FOTOĞRAF VE RENK ------------------------

    private void btnFotoSec_Click(object? sender, EventArgs e) => kutuFoto.DosyaSec();

    private void btnFotoKaldir_Click(object? sender, EventArgs e)
    {
        kutuFoto.Fotograf = null;
        oneriRenk.Goster(null);
    }

    private void btnKamera_Click(object? sender, EventArgs e)
    {
        using var kamera = new FrmKamera();
        if (kamera.ShowDialog(this) != DialogResult.OK) return;
        kutuFoto.Fotograf = kamera.Fotograf;
        kutuFoto_FotografDegisti(this, EventArgs.Empty);
    }

    /// <summary>Fotoğraf değişince baskın rengi bulup öneri olarak gösterir. Karar kullanıcınındır.</summary>
    private void kutuFoto_FotografDegisti(object? sender, EventArgs e)
    {
        if (Fotograflar.RenkNoktalari(kutuFoto.Fotograf) is not { } n) return;
        oneriRenk.Goster(S.Renkler.BaskinRengiBul(n.Rgb, n.Genislik, n.Yukseklik));
    }

    private void oneriRenk_Kullanildi(string renk) => lstRenk.SeciliMetin = renk;
}
