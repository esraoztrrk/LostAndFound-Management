using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Bulunan eşyaların listesi: arama, filtreler, tablo ya da kart görünümü.</summary>
public partial class SayfaEsyalar : SayfaTabani
{
    private List<KayipEsya> _sonuc = [];
    private bool _dolduruluyor; // filtre kutuları kodla doldurulurken arama tekrar tekrar çalışmasın
    /// <summary>En son uygulanan "kart görünümüyle açılsın" ayarı. null: henüz hiç uygulanmadı.</summary>
    private bool? _sonKartTercihi;

    public SayfaEsyalar(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        tablo.SutunEkle<KayipEsya>("", e => new KucukResim(e.Fotograf, Ikonlar.Kategoriden(e.Kategori)), 34);
        tablo.SutunEkle<KayipEsya>("Kayıt No", e => e.KayitNo, 74);
        tablo.SutunEkle<KayipEsya>("Eşya Adı", e => e.Ad, 126);
        tablo.SutunEkle<KayipEsya>("Kategori", e => e.Kategori, 76);
        tablo.SutunEkle<KayipEsya>("Tür", RozetDegeri.Turden, 66);
        tablo.SutunEkle<KayipEsya>("Bulunduğu Yer", e => e.Konum, 90);
        tablo.SutunEkle<KayipEsya>("Tarih", e => e.BulunmaTarihi, 62, "dd.MM.yyyy");
        tablo.SutunEkle<KayipEsya>("Durum", RozetDegeri.Durumdan, 86);
        tablo.IslemlerEkle(
            new SatirIslemi(Ikon.Goz, "Detay", v => Ana.DetayAc(((KayipEsya)v).Id)),
            new SatirIslemi(Ikon.Kalem, "Düzenle", v => Ana.EsyaFormuAc(((KayipEsya)v).Id)),
            // Teslim edilmiş satırda düğme soluktur ama basılabilir; basınca iş katmanının uyarısı görünür.
            new SatirIslemi(Ikon.Teslim, "Teslim Et", v => Ana.TeslimAc(((KayipEsya)v).Id), v => ((KayipEsya)v).Durum == EsyaDurumu.Bulundu));

        _dolduruluyor = true;
        lstTur.Doldur(["Tümü", "Standart eşya", "Değerli eşya"]);
        lstDurum.Doldur(["Tümü", "Bulundu", "Teslim Edildi"]);
        lstTur.SeciliIndeks = lstDurum.SeciliIndeks = 0;
        _dolduruluyor = false;
    }

    public override string Baslik => "Eşyalar";

    public override void Yenile()
    {
        // Ayarlar sayfasında "kart görünümüyle açılsın" seçimi değiştiyse burada uygulanır.
        // Değişmediyse kullanıcının bu sayfada seçtiği görünüm (tablo ya da kart) korunur.
        bool kartTercihi = KullaniciTercihleri.Aktif.KartGorunumu;
        if (_sonKartTercihi != kartTercihi)
        {
            _sonKartTercihi = kartTercihi;
            GorunumuAyarla(kartTercihi);
        }

        SecenekleriDoldur();
        Ara();
    }

    /// <summary>Başka sayfadan gelinince (sayı kartı, üst arama) filtreyi kutulara yazar.</summary>
    public void FiltreUygula(EsyaFiltresi f)
    {
        _dolduruluyor = true;
        aramaZamani.Stop();
        txtArama.Text = f.Arama;
        lstKategori.SeciliMetin = f.Kategori ?? "Tümü";
        lstTur.SeciliIndeks = f.Degerli switch { null => 0, false => 1, true => 2 };
        lstDurum.SeciliIndeks = f.Durum switch { null => 0, EsyaDurumu.Bulundu => 1, _ => 2 };
        lstRenk.SeciliMetin = f.Renk ?? "Tümü";
        lstMarka.SeciliMetin = f.Marka ?? "Tümü";
        lstKonum.SeciliMetin = f.Konum ?? "Tümü";
        lstBolme.SeciliMetin = f.BolmeKodu ?? "Tümü";
        secBaslangic.Deger = f.Baslangic;
        secBitis.Deger = f.Bitis;
        _dolduruluyor = false;
        Dene(Ara);
    }

    /// <summary>Marka, renk gibi seçenekler o anda kayıtlı eşyalardan üretilir; listede boş sonuç verecek seçenek olmaz.</summary>
    private void SecenekleriDoldur()
    {
        _dolduruluyor = true;
        List<KayipEsya> hepsi = S.Esyalar.TumunuGetir();
        Doldur(lstKategori, S.Tanimlar.KategorileriGetir().Select(k => k.Ad));
        Doldur(lstKonum, S.Tanimlar.KonumlariGetir().Select(k => k.Ad));
        Doldur(lstRenk, hepsi.Select(e => e.Renk));
        Doldur(lstMarka, hepsi.Select(e => e.Marka));
        Doldur(lstBolme, hepsi.Select(e => e.BolmeKodu ?? ""));
        _dolduruluyor = false;
    }

    private static void Doldur(ModernAcilirListe liste, IEnumerable<string> degerler)
    {
        string secili = liste.SeciliMetin;
        liste.Doldur(degerler.Where(d => d.Length > 0).Distinct().OrderBy(d => d, StringComparer.Create(MetinYardimcisi.Turkce, true)).Prepend("Tümü"));
        liste.SeciliMetin = secili.Length == 0 ? "Tümü" : secili;
    }

    private EsyaFiltresi FiltreOku()
    {
        static string? Deger(ModernAcilirListe liste) => liste.SeciliIndeks <= 0 ? null : liste.SeciliMetin; // 0: "Tümü"
        return new EsyaFiltresi
        {
            Arama = txtArama.Text,
            Kategori = Deger(lstKategori),
            Degerli = lstTur.SeciliIndeks switch { 1 => false, 2 => true, _ => null },
            Durum = lstDurum.SeciliIndeks switch { 1 => EsyaDurumu.Bulundu, 2 => EsyaDurumu.TeslimEdildi, _ => null },
            Renk = Deger(lstRenk),
            Marka = Deger(lstMarka),
            Konum = Deger(lstKonum),
            BolmeKodu = Deger(lstBolme),
            Baslangic = secBaslangic.Deger,
            Bitis = secBitis.Deger
        };
    }

    private void Ara()
    {
        EsyaFiltresi f = FiltreOku();
        _sonuc = S.Esyalar.Ara(f);
        int toplam = S.Esyalar.TumunuGetir().Count;
        int filtre = new object?[] { f.Kategori, f.Degerli, f.Durum, f.Renk, f.Marka, f.Konum, f.BolmeKodu, f.Baslangic, f.Bitis }.Count(x => x != null);

        btnFiltre.Text = filtre == 0 ? "Filtreler" : $"Filtreler ({filtre})";
        btnFiltre.GenisligiAyarla();
        btnFiltre.Secili = filtre > 0 || kartFiltre.Visible;
        lblSayi.Text = _sonuc.Count == toplam ? $"Toplam {toplam} kayıt" : $"{toplam} kayıttan {_sonuc.Count} tanesi gösteriliyor";

        bool kart = btnKart.Secili;
        kartTablo.Visible = _sonuc.Count > 0 && !kart;
        kartlar.Visible = _sonuc.Count > 0 && kart;
        bos.Visible = _sonuc.Count == 0;
        if (_sonuc.Count == 0)
        {
            if (toplam == 0) bos.Goster(Ikon.Esyalar, "Henüz eşya yok", "\"Yeni Eşya\" düğmesiyle ilk kaydı ekleyin.");
            else bos.Goster(Ikon.Ara, "Sonuç bulunamadı", "Arama yazısını değiştirin ya da filtreleri temizleyin.");
        }
        else if (kart) kartlar.Goster(_sonuc);
        else tablo.Goster(_sonuc);
    }

    // ------------------------ OLAYLAR ------------------------

    // Her harfte değil, yazmaya kısa ara verilince arar; hızlı yazarken ekran takılmaz.
    private void txtArama_TextChanged(object? sender, EventArgs e)
    {
        if (_dolduruluyor) return;
        aramaZamani.Stop();
        aramaZamani.Start();
    }

    private void aramaZamani_Tick(object? sender, EventArgs e)
    {
        aramaZamani.Stop();
        Dene(Ara);
    }

    private void Filtre_Degisti(object? sender, EventArgs e)
    {
        if (!_dolduruluyor) Dene(Ara);
    }

    private void btnFiltre_Click(object? sender, EventArgs e)
    {
        kartFiltre.Visible = !kartFiltre.Visible;
        Dene(Ara);
    }

    private void btnTemizle_Click(object? sender, EventArgs e) => FiltreUygula(new EsyaFiltresi());

    private void GorunumuAyarla(bool kart) => (btnKart.Secili, btnTablo.Secili) = (kart, !kart);

    private void btnTablo_Click(object? sender, EventArgs e) { GorunumuAyarla(kart: false); Dene(Ara); }
    private void btnKart_Click(object? sender, EventArgs e) { GorunumuAyarla(kart: true); Dene(Ara); }
    private void btnYeni_Click(object? sender, EventArgs e) => Ana.EsyaFormuAc();
    private void btnExcel_Click(object? sender, EventArgs e) => ExceleAktar();

    private void tablo_SatirAcildi(object veri) => Ana.DetayAc(((KayipEsya)veri).Id);
    private void kartlar_DetayIstendi(KayipEsya esya) => Ana.DetayAc(esya.Id);
    private void kartlar_TeslimIstendi(KayipEsya esya) => Ana.TeslimAc(esya.Id);

    // ------------------------ KISAYOLLAR ------------------------

    public override bool AramayaOdaklan()
    {
        txtArama.Odaklan();
        return true;
    }

    /// <summary>Ekranda ne görünüyorsa (arama ve filtre uygulanmış hali) onu aktarır.</summary>
    public override bool ExceleAktar()
    {
        if (_sonuc.Count == 0) Ana.Bildir("Aktarılacak kayıt yok.", ToastTuru.Bilgi);
        else Dosyalar.Kaydet(Pencere, Dosyalar.ExcelTuru, $"Esyalar-{DateTime.Now:yyyy-MM-dd}.xlsx", () => S.Excel.Olustur([S.Belgeler.EsyaTablosu(_sonuc)]));
        return true;
    }

    public override bool Yazdir()
    {
        if (_sonuc.Count == 0) Ana.Bildir("Yazdırılacak kayıt yok.", ToastTuru.Bilgi);
        else Ana.BelgeAc(S.Belgeler.ListeBelgesi("Eşya Listesi", S.Belgeler.EsyaTablosu(_sonuc)));
        return true;
    }
}
