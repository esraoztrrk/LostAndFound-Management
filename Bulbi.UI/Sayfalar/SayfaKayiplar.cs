using Bulbi.Entities;
using Bulbi.UI.Formlar;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Eşyasını kaybeden kişilerin bildirimleri.</summary>
public partial class SayfaKayiplar : SayfaTabani
{
    private bool? _kapali = false; // null: hepsi, false: açık bildirimler, true: kapalı bildirimler

    public SayfaKayiplar(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        tablo.SutunEkle<KayipBildirimi>("", b => new KucukResim(b.Fotograf, Ikonlar.Kategoriden(b.Kategori)), 34);
        tablo.SutunEkle<KayipBildirimi>("Bildirim No", b => b.BildirimNo, 76);
        tablo.SutunEkle<KayipBildirimi>("Aranan Eşya", b => b.EsyaAdi, 120);
        tablo.SutunEkle<KayipBildirimi>("Bildiren", b => b.BildirenAdSoyad, 96);
        tablo.SutunEkle<KayipBildirimi>("Kaybolduğu Yer", b => b.Konum, 84);
        tablo.SutunEkle<KayipBildirimi>("Tarih", b => b.KaybolmaTarihi, 64, "dd.MM.yyyy");
        tablo.SutunEkle<KayipBildirimi>("Durum", b => b.Kapali
            ? new RozetDegeri("Kapalı", () => TemaYoneticisi.Renk.IkincilMetin, Ikon.Kilit)
            : new RozetDegeri("Aranıyor", () => TemaYoneticisi.Renk.Uyari, Ikon.Ara), 74);
        tablo.IslemlerEkle(
            new SatirIslemi(Ikon.Eslesme, "Eşyalarla karşılaştır", Karsilastir, Acik),
            new SatirIslemi(Ikon.Kalem, "Aç ve düzenle", v => Ana.KayipFormuAc(((KayipBildirimi)v).Id)),
            new SatirIslemi(Ikon.OnayDaire, "Bildirimi kapat", Kapat, Acik));
    }

    public override string Baslik => "Kayıp Bildirimleri";

    private static bool Acik(object veri) => !((KayipBildirimi)veri).Kapali;

    public override void Yenile()
    {
        List<KayipBildirimi> sonuc = S.Kayiplar.Ara(txtArama.Text, _kapali).OrderByDescending(b => b.KayitTarihi).ToList();
        lblSayi.Text = $"{sonuc.Count} bildirim";
        kartTablo.Visible = sonuc.Count > 0;
        bos.Visible = sonuc.Count == 0;
        if (sonuc.Count > 0) tablo.Goster(sonuc);
        else if (txtArama.Text.Length > 0) bos.Goster(Ikon.Ara, "Sonuç bulunamadı", "Arama yazısını değiştirmeyi deneyin.");
        else bos.Goster(Ikon.Kayiplar, _kapali == true ? "Kapalı bildirim yok" : "Kayıp bildirimi yok", "Eşyasını arayan biri gelince \"Yeni Bildirim\" ile kaydedin.");
    }

    private void Karsilastir(object veri)
    {
        var bildirim = (KayipBildirimi)veri;
        if (bildirim.Kapali) Ana.Bildir("Bu bildirim kapatılmış, karşılaştırma yapılmaz.", ToastTuru.Bilgi);
        else if (S.Eslestirme.EslesmeleriGetir().Any(s => s.Bildirim.Id == bildirim.Id)) Ana.EslesmeyiGoster(bildirim.Id, null);
        else Ana.Bildir($"\"{bildirim.EsyaAdi}\" için şu an benzer bir eşya yok. Yeni eşya eklenince otomatik karşılaştırılır.", ToastTuru.Bilgi);
    }

    private void Kapat(object veri)
    {
        var bildirim = (KayipBildirimi)veri;
        if (bildirim.Kapali)
        {
            Ana.Bildir($"Bu bildirim zaten kapalı: {bildirim.KapanmaNedeni}", ToastTuru.Bilgi);
            return;
        }
        string? neden = FrmOnay.YaziIste(Pencere, "Bildirimi kapat", $"\"{bildirim.EsyaAdi}\" bildirimi neden kapatılıyor?", "Bildirimi Kapat", Ikon.OnayDaire, "Eşya sahibine ulaştı");
        if (neden != null && Dene(() => S.Kayiplar.Kapat(bildirim.Id, neden))) Ana.Bildir("Bildirim kapatıldı.");
    }

    private void Durum_Click(object? sender, EventArgs e)
    {
        _kapali = sender == btnAcik ? false : sender == btnKapali ? true : null;
        (btnAcik.Secili, btnKapali.Secili, btnHepsi.Secili) = (_kapali == false, _kapali == true, _kapali == null);
        Dene(Yenile);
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

    private void btnYeni_Click(object? sender, EventArgs e) => Ana.KayipFormuAc();
    private void tablo_SatirAcildi(object veri) => Ana.KayipFormuAc(((KayipBildirimi)veri).Id);

    public override bool AramayaOdaklan()
    {
        txtArama.Odaklan();
        return true;
    }
}
