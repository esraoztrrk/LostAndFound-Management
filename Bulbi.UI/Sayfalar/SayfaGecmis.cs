using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Programda yapılan bütün işlemler ve silinen eşyaların durduğu geri dönüşüm kutusu.</summary>
public partial class SayfaGecmis : SayfaTabani
{
    private bool _kutu; // true: geri dönüşüm kutusu açık

    public SayfaGecmis(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        tabloIslem.SutunEkle<IslemKaydi>("Tarih", k => k.Tarih, 60, "dd.MM.yyyy HH:mm");
        tabloIslem.SutunEkle<IslemKaydi>("İşlem", k =>
        {
            KayitSatiri satir = Satirlar.Islemden(k); // renk ve ikon her ekranda aynı yerden gelir
            return new RozetDegeri(Satirlar.TurAdi(k.Tur), () => Satirlar.Islemden(k).Renk, satir.Ikon);
        }, 70);
        tabloIslem.SutunEkle<IslemKaydi>("Açıklama", k => k.Aciklama, 240);

        tabloKutu.SutunEkle<SilinenEsya>("", s => new KucukResim(s.Esya.Fotograf, Ikonlar.Kategoriden(s.Esya.Kategori)), 34);
        tabloKutu.SutunEkle<SilinenEsya>("Kayıt No", s => s.Esya.KayitNo, 80);
        tabloKutu.SutunEkle<SilinenEsya>("Eşya Adı", s => s.Esya.Ad, 140);
        tabloKutu.SutunEkle<SilinenEsya>("Silinme Tarihi", s => s.SilinmeTarihi, 90, "dd.MM.yyyy HH:mm");
        tabloKutu.SutunEkle<SilinenEsya>("Eski Bölmesi", s => s.EskiBolmeKodu ?? "Yoktu", 70);
        tabloKutu.IslemlerEkle(new SatirIslemi(Ikon.GeriYukle, "Geri yükle", GeriYukle, _ => S.Oturum.YoneticiMi));
    }

    public override string Baslik => "İşlem Geçmişi";

    public override void Yenile()
    {
        string aranan = MetinYardimcisi.Sadelestir(txtArama.Text);
        bool Uygun(string metin) => aranan.Length == 0 || MetinYardimcisi.Sadelestir(metin).Contains(aranan);
        int sayi;
        if (_kutu)
        {
            List<SilinenEsya> silinenler = S.Esyalar.SilinenleriGetir().Where(s => Uygun($"{s.Esya.KayitNo} {s.Esya.Ad}")).ToList();
            tabloKutu.Goster(silinenler);
            sayi = silinenler.Count;
        }
        else
        {
            List<IslemKaydi> islemler = S.Islemler.TumunuGetir().Where(k => Uygun($"{Satirlar.TurAdi(k.Tur)} {k.Aciklama}")).ToList();
            tabloIslem.Goster(islemler);
            sayi = islemler.Count;
        }

        lblSayi.Text = _kutu ? $"{sayi} silinen eşya" : $"{sayi} işlem";
        kartTablo.Visible = sayi > 0;
        tabloIslem.Visible = !_kutu;
        tabloKutu.Visible = _kutu;
        bos.Visible = sayi == 0;
        if (sayi > 0) return;
        if (aranan.Length > 0) bos.Goster(Ikon.Ara, "Sonuç bulunamadı", "Arama yazısını değiştirmeyi deneyin.");
        else if (_kutu) bos.Goster(Ikon.Cop, "Geri dönüşüm kutusu boş", "Silinen eşyalar burada durur ve geri yüklenebilir.");
        else bos.Goster(Ikon.Gecmis, "Henüz işlem yok", "Yapılan işlemler burada listelenir.");
    }

    private void GeriYukle(object veri)
    {
        var silinen = (SilinenEsya)veri;
        if (Dene(() => S.Esyalar.GeriYukle(silinen.Id))) Ana.Bildir($"\"{silinen.Esya.Ad}\" geri yüklendi.");
    }

    private void SekmeSec(bool kutu)
    {
        _kutu = kutu;
        (btnKutu.Secili, btnIslemler.Secili) = (kutu, !kutu);
        Dene(Yenile);
    }

    private void btnIslemler_Click(object? sender, EventArgs e) => SekmeSec(kutu: false);
    private void btnKutu_Click(object? sender, EventArgs e) => SekmeSec(kutu: true);
    private void txtArama_TextChanged(object? sender, EventArgs e) => Dene(Yenile);

    private void tabloIslem_SatirAcildi(object veri)
    {
        if (((IslemKaydi)veri).EsyaId is { } id) Ana.DetayAc(id);
        else Ana.Bildir("Bu işlem bir eşyaya bağlı değil.", ToastTuru.Bilgi);
    }

    public override bool AramayaOdaklan()
    {
        txtArama.Odaklan();
        return true;
    }
}
