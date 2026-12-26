using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>
/// Program açılınca ekranlar boş görünmesin diye örnek kayıtlar oluşturur.
/// Bütün kişiler, telefonlar ve numaralar uydurmadır.
///
/// Teslim edilmiş örnekler de gerçek TeslimEt() metoduyla oluşturulur;
/// "private set" kuralı burada da delinmez (zaten delinmek istense derlenmezdi).
/// </summary>
public class DemoVerisi
{
    private readonly IEsyaDeposu _esyalar;
    private readonly IKayitDeposu<KayipBildirimi> _bildirimler;
    private readonly IKayitDeposu<DepoBolmesi> _bolmeler;
    private readonly IKayitDeposu<Kategori> _kategoriler;
    private readonly IKayitDeposu<Konum> _konumlar;
    private readonly IKayitDeposu<IslemKaydi> _islemler;

    public DemoVerisi(
        IEsyaDeposu esyalar, IKayitDeposu<KayipBildirimi> bildirimler, IKayitDeposu<DepoBolmesi> bolmeler,
        IKayitDeposu<Kategori> kategoriler, IKayitDeposu<Konum> konumlar, IKayitDeposu<IslemKaydi> islemler)
    {
        _esyalar = esyalar;
        _bildirimler = bildirimler;
        _bolmeler = bolmeler;
        _kategoriler = kategoriler;
        _konumlar = konumlar;
        _islemler = islemler;
    }

    /// <summary>Verileri yükler. Depoda kayıt varsa hiçbir şey yapmaz, yani veriler iki kez eklenmez.</summary>
    public void Yukle()
    {
        if (_kategoriler.TumunuGetir().Count > 0 || _esyalar.TumunuGetir().Count > 0) return;

        TanimlariYukle();
        EsyalariYukle();
        BildirimleriYukle();
    }

    private void TanimlariYukle()
    {
        string[] kategoriler =
        [
            "Elektronik", "Telefon", "Bilgisayar ve tablet", "Cüzdan", "Para", "Takı ve mücevher", "Kimlik ve belgeler",
            "Anahtar", "Çanta ve valiz", "Giyim", "Ayakkabı", "Saat", "Gözlük", "Kitap ve kırtasiye", "Aksesuar", "Diğer"
        ];
        foreach (string ad in kategoriler) _kategoriler.Ekle(new Kategori { Ad = ad });

        string[] konumlar =
        [
            "Ana giriş", "Danışma", "Otopark", "Yemekhane", "Bahçe", "Kütüphane", "Koridor", "Amfi 1", "Laboratuvar", "Spor salonu"
        ];
        foreach (string ad in konumlar) _konumlar.Ekle(new Konum { Ad = ad });

        foreach (string dolap in new[] { "A", "B", "C", "D" })
            for (int no = 1; no <= 12; no++)
                _bolmeler.Ekle(new DepoBolmesi { Dolap = dolap, No = no });
    }

    /// <summary>Henüz depoya yazılmamış örnek eşya.</summary>
    private record Ornek(KayipEsya Esya, string? Bolme, (int GunSonra, string Kisi, string? No)? Teslim);

    private readonly List<Ornek> _ornekler = [];

    private void EsyalariYukle()
    {
        // --- Teslim edilmiş eşyalar (teslim: kaç gün sonra, kime) ---
        Ekle(new DegerliEsya("Siyah cüzdan"), "Cüzdan", "Derimod", "Klasik", "Siyah", "Yemekhane", 58, 12, null,
            "İçinde kartlık bölmesi var", (4, "Ahmet Yılmaz", "10000000146"));
        Ekle(new StandartEsya("Lacivert mont"), "Giyim", "Kolins", "Kışlık", "Lacivert", "Kütüphane", 52, 17, null,
            "Kapüşonlu, M beden", (6, "Baran Tekdal", null));
        Ekle(new DegerliEsya("Huawei tablet"), "Bilgisayar ve tablet", "Huawei", "MatePad 11", "Gri", "Danışma", 47, 10, null,
            "Siyah kılıflı", (2, "Selin Akarca", "10000000214"));
        Ekle(new DegerliEsya("JBL Bluetooth kulaklık"), "Elektronik", "JBL", "Tune 510BT", "Mavi", "Koridor", 41, 15, null,
            "Sağ tarafında küçük çizik", (5, "Kerem Dalgıç", "2024100587"));
        Ekle(new StandartEsya("Siyah şemsiye"), "Aksesuar", "Zeus", "", "Siyah", "Ana giriş", 36, 9, null,
            "Otomatik açılır", (1, "Nehir Coşkun", null));
        Ekle(new DegerliEsya("Gümüş yüzük"), "Takı ve mücevher", "", "", "Gümüş", "Amfi 1", 29, 13, null,
            "İç yüzünde tarih yazılı", (9, "Mert Güvener", "10000000388"));
        Ekle(new StandartEsya("Mavi sırt çantası"), "Çanta ve valiz", "Eastpak", "Padded", "Mavi", "Yemekhane", 26, 18, null,
            "Ön gözünde rozet var", (3, "Zeynep Oral", null));
        Ekle(new StandartEsya("Matematik kitabı"), "Kitap ve kırtasiye", "", "", "Yeşil", "Laboratuvar", 19, 11, null,
            "Kapağında isim etiketi yok", (2, "Arda Pekcan", null));
        Ekle(new DegerliEsya("Casio kol saati"), "Saat", "Casio", "Edifice", "Gümüş", "Spor salonu", 15, 16, null,
            "Metal kordonlu", (4, "Derya Solmaz", "10000000492"));
        Ekle(new DegerliEsya("Xiaomi telefon"), "Telefon", "Xiaomi", "Redmi Note 12", "Mavi", "Otopark", 11, 20, null,
            "Şeffaf kılıflı", (1, "Okan Birsen", "10000000528"));
        Ekle(new StandartEsya("Gri bere"), "Giyim", "", "", "Gri", "Bahçe", 8, 14, null,
            "Yün, el örgüsü", (3, "Ceren Uysalgil", null));
        Ekle(new StandartEsya("Siyah termos"), "Diğer", "Stanley", "Classic", "Siyah", "Kütüphane", 5, 8, null,
            "Kapağı çizik", (2, "Tolga Yavaşça", null));

        // --- Teslim bekleyen eşyalar (son sütun: depo bölmesi) ---
        Ekle(new DegerliEsya("Altın kolye"), "Takı ve mücevher", "", "", "Altın", "Danışma", 63, 12, "A01", "Kalp şeklinde ucu var");
        Ekle(new StandartEsya("Bordo atkı"), "Giyim", "", "", "Bordo", "Ana giriş", 44, 18, "B01", "Püsküllü, uzun");
        Ekle(new DegerliEsya("Canon fotoğraf makinesi"), "Elektronik", "Canon", "EOS 250D", "Siyah", "Bahçe", 38, 15, "A02",
            "Boyun askısı takılı, 18-55 lens", seriNo: "DEMO-CN-250");
        Ekle(new StandartEsya("Beyaz spor ayakkabı"), "Ayakkabı", "Adidas", "Grand Court", "Beyaz", "Laboratuvar", 33, 19, "B02", "42 numara, poşet içinde");
        Ekle(new DegerliEsya("Araç anahtarı"), "Anahtar", "Renault", "", "Siyah", "Otopark", 28, 21, "A03", "Deri anahtarlık takılı");
        Ekle(new DegerliEsya("Kimlik kartlığı"), "Kimlik ve belgeler", "", "", "Siyah", "Danışma", 22, 10, "A04", "Birden fazla kart içeriyor");
        Ekle(new StandartEsya("Güneş gözlüğü"), "Gözlük", "Ray-Ban", "Wayfarer", "Siyah", "Bahçe", 17, 13, "B03", "Kahverengi kılıfında");
        Ekle(new DegerliEsya("Gümüş bileklik"), "Takı ve mücevher", "Pandora", "Moments", "Gümüş", "Yemekhane", 14, 14, "A05",
            "Üzerinde üç adet yıldız charm var");
        Ekle(new DegerliEsya("Lenovo dizüstü bilgisayar"), "Bilgisayar ve tablet", "Lenovo", "ThinkPad E14", "Siyah", "Spor salonu", 12, 17, "C01",
            "Kapağında gezegen çıkartması", seriNo: "DEMO-LN-E14");
        Ekle(new StandartEsya("Kırmızı suluk"), "Diğer", "Tupperware", "", "Kırmızı", "Koridor", 10, 9, "B04", "Pipetli kapak, 750 ml");
        Ekle(new DegerliEsya("Apple Watch"), "Saat", "Apple", "Watch SE", "Siyah", "Kütüphane", 9, 11, "A06", "Siyah silikon kordon");
        Ekle(new StandartEsya("Çizgili defter"), "Kitap ve kırtasiye", "Mynote", "", "Turuncu", "Laboratuvar", 8, 15, "B05", "Yarısı dolu, spiralli");
        Ekle(new DegerliEsya("Siyah Samsung Galaxy telefon"), "Telefon", "Samsung", "Galaxy S23", "Siyah", "Yemekhane", 6, 13, "A07",
            "Ekranın sol üst köşesinde çatlak, siyah kılıf");
        Ekle(new DegerliEsya("iPhone 13"), "Telefon", "Apple", "iPhone 13", "Beyaz", "Amfi 1", 7, 12, "A09", "Şeffaf kılıflı, ekranı sağlam");
        Ekle(new StandartEsya("Mavi şemsiye"), "Aksesuar", "", "", "Mavi", "Kütüphane", 6, 9, "B08", "Katlanır, saplı");
        Ekle(new StandartEsya("Şeffaf şemsiye"), "Aksesuar", "", "", "Şeffaf", "Ana giriş", 5, 18, "B06", "Beyaz saplı");
        Ekle(new DegerliEsya("Zarf içinde para"), "Para", "", "", "Beyaz", "Danışma", 4, 16, "A08", "Kapalı zarf, danışmaya bırakıldı");
        Ekle(new StandartEsya("Yeşil sırt çantası"), "Çanta ve valiz", "Quechua", "NH100", "Yeşil", "Kütüphane", 4, 10, "C02",
            "Yan cebinde mavi suluk var");
        Ekle(new DegerliEsya("USB bellek"), "Elektronik", "SanDisk", "Ultra 64 GB", "Siyah", "Spor salonu", 3, 12, "D01", "Kırmızı ipli");
        Ekle(new StandartEsya("Siyah eldiven"), "Giyim", "", "", "Siyah", "Otopark", 2, 8, "B07", "Deri, tek çift");
        Ekle(new DegerliEsya("Samsung kablosuz kulaklık"), "Elektronik", "Samsung", "Galaxy Buds2", "Beyaz", "Koridor", 2, 16, "D02", "Şarj kutusuyla birlikte");
        Ekle(new DegerliEsya("Bordo kadın cüzdanı"), "Cüzdan", "Vakko", "", "Bordo", "Amfi 1", 1, 14, "C03", "Fermuarlı, içinde fotoğraf var");
        Ekle(new StandartEsya("Roman kitabı"), "Kitap ve kırtasiye", "", "", "Mavi", "Yemekhane", 1, 17, "C04", "Arasında ayraç var");
        Ekle(new StandartEsya("Siyah şapka"), "Giyim", "New Era", "9Forty", "Siyah", "Bahçe", 0, 9, "D03", "Ayarlanabilir arka bant");

        // En eski eşya ilk numarayı alsın diye tarihe göre sıralayıp kaydediyoruz.
        foreach (Ornek ornek in _ornekler.OrderBy(o => o.Esya.BulunmaTarihi)) Kaydet(ornek);
        _ornekler.Clear();
    }

    private void BildirimleriYukle()
    {
        // İlk dört bildirim bilerek depodaki eşyalara benziyor: eşleştirme ekranında örnek görünsün.
        BildirimEkle("Ayla Tunçbilek", "Samsung telefon", "Telefon", "Samsung", "Galaxy S23", "Siyah", "Yemekhane", 6,
            "Siyah kılıf içinde, ekranın köşesinde çatlak var", "Ekranın sol üst köşesi çatlak");
        BildirimEkle("Onur Keskinoğlu", "Gümüş bileklik", "Takı ve mücevher", "Pandora", "Moments", "Gümüş", "Yemekhane", 15,
            "Üzerinde yıldız charm bulunan bileklik", "Üç adet yıldız");
        BildirimEkle("Pelin Sarıkaya", "Dizüstü bilgisayar", "Bilgisayar ve tablet", "Lenovo", "ThinkPad E14", "Siyah", "Koridor", 13,
            "Kapağında gezegen çıkartması olan bilgisayar", "Gezegen çıkartması");
        BildirimEkle("Volkan Ersoylu", "Yeşil çanta", "Çanta ve valiz", "Quechua", "", "Yeşil", "Kütüphane", 5,
            "Yan cebinde suluk olan sırt çantası", "");
        BildirimEkle("Gizem Altunay", "Güneş gözlüğü", "Gözlük", "Vogue", "", "Kahverengi", "Otopark", 20, "Kemik çerçeveli", "");
        BildirimEkle("Cem Bozdağlı", "Bisiklet kaskı", "Diğer", "", "", "Sarı", "Bahçe", 7, "Yan tarafı çizik", "");
    }

    private void Ekle(KayipEsya esya, string kategori, string marka, string model, string renk, string konum,
        int gunOnce, int saat, string? bolme, string ozellik, (int GunSonra, string Kisi, string? No)? teslim = null, string seriNo = "")
    {
        esya.Kategori = kategori;
        esya.Marka = marka;
        esya.Model = model;
        esya.Renk = renk;
        esya.Konum = konum;
        esya.SeriNo = seriNo;
        esya.BulunmaTarihi = GecmisAn(gunOnce, saat);
        esya.AyirtEdiciOzellikler = ozellik;
        esya.FizikselDurum = "Kullanılmış, sağlam";
        esya.BulanKisi = "Güvenlik görevlisi";
        _ornekler.Add(new Ornek(esya, bolme, teslim));
    }

    /// <summary>Örnek eşyayı depoya, işlemlerini de geçmişe yazar.</summary>
    private void Kaydet(Ornek ornek)
    {
        KayipEsya esya = ornek.Esya;
        DateTime bulunma = esya.BulunmaTarihi;

        esya.KayitNoAta(MetinYardimcisi.SonrakiNumara("BLB", bulunma.Year, _esyalar.TumunuGetir().Select(e => e.KayitNo)), bulunma);
        _esyalar.Ekle(esya);
        IslemYaz(IslemTuru.EsyaEklendi, $"{esya.KayitNo} • {esya.Ad} kaydedildi.", esya.Id, bulunma);

        if (ornek.Bolme != null)
        {
            esya.BolmeyeYerlestir(ornek.Bolme, bulunma);
            IslemYaz(IslemTuru.DepoDegisti, $"{esya.KayitNo} {ornek.Bolme} bölmesine yerleştirildi.", esya.Id, bulunma);
        }
        if (ornek.Teslim is { } t)
        {
            DateTime teslimAni = bulunma.AddDays(t.GunSonra).AddMinutes(35);
            esya.TeslimEt(t.Kisi, t.No, "0500 000 00 00", "Eşyanın özelliklerini doğru tarif etti.", "Danışma ve Güvenlik Birimi (Görevli)", teslimAni);
            IslemYaz(IslemTuru.TeslimEdildi, $"{esya.KayitNo} • {esya.Ad} sahibine teslim edildi.", esya.Id, teslimAni);
        }
        _esyalar.Guncelle(esya);
    }

    private void BildirimEkle(string kisi, string esyaAdi, string kategori, string marka, string model, string renk,
        string konum, int gunOnce, string aciklama, string ozellik)
    {
        DateTime tarih = GecmisAn(gunOnce, 10);
        _bildirimler.Ekle(new KayipBildirimi
        {
            BildirimNo = MetinYardimcisi.SonrakiNumara("KYP", tarih.Year, _bildirimler.TumunuGetir().Select(b => b.BildirimNo)),
            BildirenAdSoyad = kisi,
            Telefon = "0500 000 00 00",
            Eposta = "ornek@bulbi.test",
            EsyaAdi = esyaAdi,
            Kategori = kategori,
            Marka = marka,
            Model = model,
            Renk = renk,
            Konum = konum,
            KaybolmaTarihi = tarih,
            KayitTarihi = tarih,
            Aciklama = aciklama,
            AyirtEdiciOzellikler = ozellik
        });
    }

    private void IslemYaz(IslemTuru tur, string aciklama, int esyaId, DateTime tarih) =>
        _islemler.Ekle(new IslemKaydi { Tur = tur, Aciklama = aciklama, EsyaId = esyaId, Tarih = tarih });

    /// <summary>Kaç gün önce, saat kaçta? Sonuç gelecekte kalırsa birkaç dakika öncesi kullanılır.</summary>
    private static DateTime GecmisAn(int gunOnce, int saat)
    {
        DateTime an = DateTime.Today.AddDays(-gunOnce).AddHours(saat).AddMinutes(20);
        return an <= DateTime.Now ? an : DateTime.Now.AddMinutes(-5);
    }
}
