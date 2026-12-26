using Bulbi.DAL;
using System.Text;
using Bulbi.BLL;
using Bulbi.Entities;
using ClosedXML.Excel;

namespace Bulbi.Tests;

/// <summary>Zorunlu listenin dışındaki özelliklerin testleri.</summary>
public class EkOzellikTestleri : TestOrtami
{
    [Fact]
    public void GelecekTarihliKayit_Reddedilir()
    {
        var esya = Standart("Kalem");
        Assert.Throws<IsKuraliHatasi>(() => esya.BulunmaTarihi = DateTime.Now.AddDays(1));
    }

    [Fact]
    public void KayitNumaralari_SiraliVeBenzersizdir()
    {
        var a = Standart("Bir");
        var b = Degerli("İki");
        Esyalar.EsyaEkle(a);
        Esyalar.EsyaEkle(b);
        Assert.Equal($"BLB-{DateTime.Now.Year}-0001", a.KayitNo);
        Assert.Equal($"BLB-{DateTime.Now.Year}-0002", b.KayitNo);

        Esyalar.EsyaSil(b.Id); // silinen numara yeniden kullanılmaz
        Assert.Equal($"BLB-{DateTime.Now.Year}-0003", Esyalar.SonrakiKayitNo());

        var kopya = Standart("Kopya");
        kopya.KayitNoAta(a.KayitNo);
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaEkle(kopya));
    }

    [Fact]
    public void TeslimEdilmisEsya_DuzenlemeyleGeriAlinamaz_VeSilinemez()
    {
        var esya = Standart("Kitap");
        Esyalar.EsyaEkle(esya);
        Esyalar.TeslimEt(esya.Id, "Ayşe Yılmaz", null);

        Esyalar.EsyaGuncelle(esya.Id, new StandartEsya("Roman") { Konum = "Kütüphane", BulunmaTarihi = esya.BulunmaTarihi }, null);
        Assert.Equal(("Roman", EsyaDurumu.TeslimEdildi, "Ayşe Yılmaz"), (esya.Ad, esya.Durum, esya.TeslimAlanAdSoyad));
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaSil(esya.Id));
    }

    [Fact]
    public void Arama_TurkceHarfVeBuyukKucukAyirmaz()
    {
        Esyalar.EsyaEkle(new StandartEsya("IŞIKLI ŞEMSİYE") { Konum = "Kütüphane", Renk = "Kırmızı" });
        Esyalar.EsyaEkle(new DegerliEsya("Telefon") { Konum = "Yemekhane", Marka = "Samsung" });

        Assert.Single(Esyalar.Ara(new EsyaFiltresi { Arama = "ışıklı şemsiye" }));
        Assert.Single(Esyalar.Ara(new EsyaFiltresi { Arama = "semsiye kirmizi" }));
        Assert.Single(Esyalar.Ara(new EsyaFiltresi { Degerli = true }));
        Assert.Equal(2, Esyalar.Ara(new EsyaFiltresi()).Count);
    }

    [Fact]
    public void AyniKayitlar_YuzPuanAlir_TarihUyumsuzsaDusukKalir()
    {
        var bildirim = new KayipBildirimi
        {
            BildirenAdSoyad = "Ayşe", EsyaAdi = "Siyah JBL kulaklık", Kategori = "Elektronik", Marka = "JBL", Model = "Tune 510BT",
            Renk = "Siyah", Konum = "Kafeterya", KaybolmaTarihi = DateTime.Now.AddHours(-3)
        };
        KayipEsya Kulaklik(DateTime tarih) => new DegerliEsya("Siyah JBL kulaklık")
        {
            Kategori = "Elektronik", Marka = "jbl", Model = "Tune 510BT", Renk = "Siyah", Konum = "Kafeterya", BulunmaTarihi = tarih
        };

        Assert.Equal(100, Eslestirme.Karsilastir(bildirim, Kulaklik(DateTime.Now)).Puan);

        EslesmeSonucu uyumsuz = Eslestirme.Karsilastir(bildirim, Kulaklik(DateTime.Now.AddDays(-10)));
        Assert.True(uyumsuz.TarihUyumsuz);
        Assert.True(uyumsuz.Puan < 50);
    }

    [Fact]
    public void Eslesme_ReddedilinceTekrarOnerilmez_VeTeslimYapmaz()
    {
        DemoYukle();
        EslesmeSonucu ilk = Eslestirme.EslesmeleriGetir()[0];
        Assert.Equal(EsyaDurumu.Bulundu, ilk.Esya.Durum);

        Eslestirme.Reddet(ilk.Bildirim.Id, ilk.Esya.Id);
        Assert.DoesNotContain(Eslestirme.EslesmeleriGetir(), s => s.Bildirim.Id == ilk.Bildirim.Id && s.Esya.Id == ilk.Esya.Id);
    }

    [Fact]
    public void DemoVerisi_IstenenSayilariSaglar_VeIkiKezYuklenmez()
    {
        DemoYukle();
        DemoYukle();
        List<KayipEsya> hepsi = Esyalar.TumunuGetir();
        Assert.InRange(hepsi.Count, 30, 60);
        Assert.True(hepsi.Count(e => e is StandartEsya) >= 10);
        Assert.True(hepsi.Count(e => e is DegerliEsya) >= 10);
        Assert.Contains(hepsi, e => e.Durum == EsyaDurumu.TeslimEdildi);
        Assert.True(Kayiplar.TumunuGetir().Count >= 5);
        Assert.True(Eslestirme.EslesmeleriGetir().Count >= 3);
        Assert.Equal(hepsi.Count, hepsi.Select(e => e.KayitNo).Distinct().Count());
    }

    [Fact]
    public void Uyarilar_TekrarOlusmaz()
    {
        DemoYukle();
        Uyarilar.SureleriDenetle();
        int sayi = Uyarilar.TumunuGetir().Count;
        Uyarilar.SureleriDenetle();
        Assert.True(sayi > 0);
        Assert.Equal(sayi, Uyarilar.TumunuGetir().Count);
    }

    [Fact]
    public void KimlikNumarasi_IslemGecmisineYazilmaz_ListedeMaskelenir()
    {
        var esya = Degerli("Telefon");
        Esyalar.EsyaEkle(esya);
        Esyalar.TeslimEt(esya.Id, "Ayşe Yılmaz", "98765432109");
        Assert.DoesNotContain(Islemler.TumunuGetir(), k => k.Aciklama.Contains("98765432109"));
        Assert.Equal("98*******09", MetinYardimcisi.Maskele("98765432109"));
        Assert.Equal("****", MetinYardimcisi.Maskele("1234"));
    }

    [Fact]
    public void KullanilanKategori_Silinemez_AdiDegisinceEsyayaYansir()
    {
        Tanimlar.KategoriEkle("Telefon");
        var esya = new DegerliEsya("Telefon") { Kategori = "Telefon", Konum = "Otopark" };
        Esyalar.EsyaEkle(esya);
        int id = Tanimlar.KategorileriGetir().Single().Id;

        Assert.Throws<IsKuraliHatasi>(() => Tanimlar.KategoriSil(id));
        Assert.Throws<IsKuraliHatasi>(() => Tanimlar.KategoriEkle("TELEFON"));
        Tanimlar.KategoriAdiDegistir(id, "Cep telefonu");
        Assert.Equal("Cep telefonu", esya.Kategori);
    }

    [Fact]
    public void Giris_DogruSifreyiKabulEder_YanlisiReddeder()
    {
        var oturum = new OturumServisi(new SahteKullaniciDeposu());
        oturum.GirisYap("gorevli", "Gorevli123!");
        Assert.False(oturum.YoneticiMi);
        oturum.GirisYap("admin", "Bulbi123!");
        Assert.True(oturum.YoneticiMi);
        Assert.Throws<IsKuraliHatasi>(() => oturum.GirisYap("admin", "bulbi123!"));
        Assert.Throws<IsKuraliHatasi>(() => oturum.GirisYap("baskasi", "Bulbi123!"));

        oturum.SifreDegistir("Bulbi123!", "YeniSifre1", "YeniSifre1");
        oturum.GirisYap("admin", "YeniSifre1");
        Assert.Throws<IsKuraliHatasi>(() => oturum.GirisYap("admin", "Bulbi123!"));
    }

    [Fact]
    public void Pdf_VeExcel_GercekDosyaUretir()
    {
        DemoYukle();
        var belgeler = new BelgeServisi(Tanimlar, Islemler);
        KayipEsya teslimli = Esyalar.TumunuGetir().First(e => e is DegerliEsya && e.Durum == EsyaDurumu.TeslimEdildi);

        byte[] tutanak = new PdfServisi().Olustur(belgeler.TeslimTutanagi(teslimli));
        Assert.Equal("%PDF", Encoding.ASCII.GetString(tutanak, 0, 4));
        Assert.Throws<IsKuraliHatasi>(() => belgeler.TeslimTutanagi(new StandartEsya("Kalem")));

        DonemRaporu rapor = Istatistik.RaporGetir(DateTime.Today.AddDays(-60), DateTime.Today);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(new PdfServisi().Olustur(belgeler.Rapor(rapor)), 0, 4));

        List<KayipEsya> hepsi = Esyalar.TumunuGetir();
        using var kitap = new XLWorkbook(new MemoryStream(new ExcelServisi().Olustur([belgeler.EsyaTablosu(hepsi)])));
        IXLWorksheet sayfa = kitap.Worksheet("Eşyalar");
        Assert.Equal("Kayıt No", sayfa.Cell(1, 1).GetString());
        Assert.Equal(hepsi.Count + 1, sayfa.LastRowUsed()!.RowNumber());
        Assert.Equal(XLDataType.DateTime, sayfa.Cell(2, 9).DataType);

        // Ekranla kontrol etmek isteyenler için: BULBI_CIKTI ayarlıysa örnek dosyalar oraya yazılır.
        if (Environment.GetEnvironmentVariable("BULBI_CIKTI") is { Length: > 0 } klasor)
        {
            File.WriteAllBytes(Path.Combine(klasor, "tutanak.pdf"), tutanak);
            File.WriteAllBytes(Path.Combine(klasor, "rapor.pdf"), new PdfServisi().Olustur(belgeler.Rapor(rapor)));
            File.WriteAllBytes(Path.Combine(klasor, "liste.pdf"), new PdfServisi().Olustur(belgeler.ListeBelgesi("Eşya Listesi", belgeler.EsyaTablosu(hepsi))));
            File.WriteAllBytes(Path.Combine(klasor, "rapor.xlsx"), new ExcelServisi().Olustur([.. belgeler.RaporTablolari(rapor), belgeler.EsyaTablosu(hepsi)]));
        }
    }

    [Theory]
    [InlineData(30, 30, 30, "Siyah")]
    [InlineData(200, 30, 40, "Kırmızı")]
    [InlineData(30, 45, 100, "Lacivert")]
    public void RenkAnalizi_ArkaPlaniAyiklarVeEsyaninRenginiBulur(byte r, byte g, byte b, string beklenen)
    {
        // 20x20 beyaz zemin, ortada 8x8 renkli kare.
        var rgb = new byte[20 * 20 * 3];
        for (int i = 0; i < 400; i++)
        {
            bool esya = i % 20 is >= 6 and < 14 && i / 20 is >= 6 and < 14;
            (rgb[i * 3], rgb[i * 3 + 1], rgb[i * 3 + 2]) = esya ? (r, g, b) : ((byte)250, (byte)250, (byte)250);
        }
        Assert.Equal(beklenen, new RenkServisi().BaskinRengiBul(rgb, 20, 20).Ad);
    }

    [Fact]
    public void RenkAnalizi_IsigiDegisenZemindeDeEsyayiSecer()
    {
        // Masa üstte gümüş, altta bej görünüyor; siyah eşya ortada küçük bir yer kaplıyor.
        var rgb = new byte[20 * 20 * 3];
        for (int i = 0; i < 400; i++)
        {
            bool esya = i % 20 is >= 7 and < 13 && i / 20 is >= 7 and < 13;
            (rgb[i * 3], rgb[i * 3 + 1], rgb[i * 3 + 2]) = esya ? ((byte)25, (byte)25, (byte)28)
                : i / 20 < 10 ? ((byte)194, (byte)196, (byte)200) : ((byte)222, (byte)202, (byte)168);
        }
        Assert.Equal("Siyah", new RenkServisi().BaskinRengiBul(rgb, 20, 20).Ad);

        // Kumaş gibi fotoğrafın tamamını kaplayan eşyada da bir renk bulunur.
        var kumas = new byte[20 * 20 * 3];
        for (int i = 0; i < 400; i++) (kumas[i * 3], kumas[i * 3 + 1], kumas[i * 3 + 2]) = ((byte)205, (byte)32, (byte)38);
        Assert.Equal("Kırmızı", new RenkServisi().BaskinRengiBul(kumas, 20, 20).Ad);
    }

    [Fact]
    public void SunumSenaryosu_BastanSonaCalisir()
    {
        DemoYukle();
        PanoOzeti once = Istatistik.OzetGetir();

        // Kayıp bildirimi + bulunan kulaklık → olası eşleşme
        var bildirim = new KayipBildirimi
        {
            BildirenAdSoyad = "Örnek Kişi", EsyaAdi = "Siyah JBL kulaklık", Kategori = "Elektronik", Marka = "JBL",
            Model = "Tune 510BT", Renk = "Siyah", Konum = "Kafeterya", KaybolmaTarihi = DateTime.Now.AddMinutes(-30)
        };
        Kayiplar.Ekle(bildirim);
        var kulaklik = new DegerliEsya("Siyah JBL kulaklık")
        {
            Kategori = "Elektronik", Marka = "JBL", Model = "Tune 510BT", Renk = "Siyah", Konum = "Kafeterya"
        };
        string bolme = Depo.BosBolmeOner()!;
        Esyalar.EsyaEkle(kulaklik, bolme);
        Assert.True(Eslestirme.YeniKaydiKarsilastir(esyaId: kulaklik.Id)[0].Puan >= 80);

        // Numarasız teslim reddedilir, numarayla kabul edilir, bölme boşalır, ikinci teslim reddedilir
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(kulaklik.Id, "Örnek Kişi", ""));
        Esyalar.TeslimEt(kulaklik.Id, "Örnek Kişi", "2024100001");
        Assert.False(Depo.BolmeleriGetir().Single(b => b.Bolme.Kod == bolme).Dolu);
        Assert.Equal(once.TeslimEdilen.Deger + 1, Istatistik.OzetGetir().TeslimEdilen.Deger);
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(kulaklik.Id, "Örnek Kişi", "2024100001"));

        // Standart şemsiye yalnızca ad soyadla teslim edilir
        var semsiye = Standart("Şemsiye");
        Esyalar.EsyaEkle(semsiye);
        Esyalar.TeslimEt(semsiye.Id, "Başka Kişi", null);
        Assert.Equal(EsyaDurumu.TeslimEdildi, semsiye.Durum);
    }
}
