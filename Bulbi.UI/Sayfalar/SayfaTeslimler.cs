using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Tamamlanan teslimler. Buradaki kayıtlar yalnızca görüntülenir; ikinci kez teslim yapılamaz.</summary>
public partial class SayfaTeslimler : SayfaTabani
{
    private List<KayipEsya> _sonuc = [];
    private bool _dolduruluyor;

    public SayfaTeslimler(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        tablo.SutunEkle<KayipEsya>("", e => new KucukResim(e.Fotograf, Ikonlar.Kategoriden(e.Kategori)), 34);
        tablo.SutunEkle<KayipEsya>("Kayıt No", e => e.KayitNo, 74);
        tablo.SutunEkle<KayipEsya>("Eşya", e => e.Ad, 108);
        tablo.SutunEkle<KayipEsya>("Tür", RozetDegeri.Turden, 66);
        tablo.SutunEkle<KayipEsya>("Teslim Alan", e => e.TeslimAlanAdSoyad, 88);
        tablo.SutunEkle<KayipEsya>("Kimlik No", e => e.TeslimAlanKimlikNo == null ? "Gerekmedi" : S.Maskele(e.TeslimAlanKimlikNo), 80);
        tablo.SutunEkle<KayipEsya>("Teslim Tarihi", e => e.TeslimTarihi, 84, "dd.MM.yyyy HH:mm");
        tablo.SutunEkle<KayipEsya>("Görevli", e => e.TeslimEdenGorevli, 92);
        tablo.SutunEkle<KayipEsya>("Bekleme", e => e.BeklemeGunu, 48, "0 'gün'");
        tablo.IslemlerEkle(
            new SatirIslemi(Ikon.Goz, "Detay", v => Ana.DetayAc(((KayipEsya)v).Id)),
            new SatirIslemi(Ikon.Pdf, "Teslim tutanağı", v => Ana.BelgeAc(S.Belgeler.TeslimTutanagi((KayipEsya)v))));
    }

    public override string Baslik => "Teslim Geçmişi";

    public override void Yenile()
    {
        // Önce iş katmanındaki ortak arama, sonra teslim tarihine göre daraltma.
        List<KayipEsya> hepsi = S.Esyalar.Ara(new EsyaFiltresi { Durum = EsyaDurumu.TeslimEdildi });
        string aranan = MetinYardimcisi.Sadelestir(txtArama.Text);
        _sonuc = hepsi
            .Where(e => aranan.Length == 0 || MetinYardimcisi.Sadelestir($"{e.KayitNo} {e.Ad} {e.TeslimAlanAdSoyad} {e.TeslimEdenGorevli}").Contains(aranan))
            .Where(e => secBaslangic.Deger == null || e.TeslimTarihi!.Value.Date >= secBaslangic.Deger.Value.Date)
            .Where(e => secBitis.Deger == null || e.TeslimTarihi!.Value.Date <= secBitis.Deger.Value.Date)
            .OrderByDescending(e => e.TeslimTarihi)
            .ToList();

        lblSayi.Text = _sonuc.Count == hepsi.Count ? $"Toplam {hepsi.Count} teslim" : $"{hepsi.Count} teslimden {_sonuc.Count} tanesi gösteriliyor";
        kartTablo.Visible = _sonuc.Count > 0;
        bos.Visible = _sonuc.Count == 0;
        if (_sonuc.Count > 0) tablo.Goster(_sonuc);
        else if (hepsi.Count == 0) bos.Goster(Ikon.Teslim, "Henüz teslim yapılmadı", "Teslim edilen eşyalar burada listelenir.");
        else bos.Goster(Ikon.Ara, "Sonuç bulunamadı", "Aramayı ya da tarih aralığını değiştirin.");
    }

    public void TarihUygula(DateTime baslangic, DateTime bitis)
    {
        _dolduruluyor = true;
        txtArama.Text = "";
        secBaslangic.Deger = baslangic;
        secBitis.Deger = bitis;
        _dolduruluyor = false;
        Dene(Yenile);
    }

    private void Tarih_Degisti(object? sender, EventArgs e)
    {
        if (!_dolduruluyor) Dene(Yenile);
    }

    private void txtArama_TextChanged(object? sender, EventArgs e)
    {
        aramaZamani.Stop();
        aramaZamani.Start();
    }

    private void aramaZamani_Tick(object? sender, EventArgs e)
    {
        aramaZamani.Stop();
        Dene(Yenile);
    }

    private void tablo_SatirAcildi(object veri) => Ana.DetayAc(((KayipEsya)veri).Id);
    private void btnExcel_Click(object? sender, EventArgs e) => ExceleAktar();
    private void btnYazdir_Click(object? sender, EventArgs e) => Yazdir();

    public override bool AramayaOdaklan()
    {
        txtArama.Odaklan();
        return true;
    }

    public override bool ExceleAktar()
    {
        if (_sonuc.Count == 0) Ana.Bildir("Aktarılacak teslim yok.", ToastTuru.Bilgi);
        else Dosyalar.Kaydet(Pencere, Dosyalar.ExcelTuru, $"Teslimler-{DateTime.Now:yyyy-MM-dd}.xlsx", () => S.Excel.Olustur([S.Belgeler.TeslimTablosu(_sonuc)]));
        return true;
    }

    public override bool Yazdir()
    {
        if (_sonuc.Count == 0) Ana.Bildir("Yazdırılacak teslim yok.", ToastTuru.Bilgi);
        else Ana.BelgeAc(S.Belgeler.ListeBelgesi("Teslim Listesi", S.Belgeler.TeslimTablosu(_sonuc)));
        return true;
    }
}
