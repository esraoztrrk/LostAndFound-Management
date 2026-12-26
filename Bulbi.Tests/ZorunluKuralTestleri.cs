using System.Reflection;
using Bulbi.BLL;
using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.Tests;

/// <summary>Öğretmenin istediği 20 zorunlu kural. Her testin adı neyi denetlediğini söyler.</summary>
public class ZorunluKuralTestleri : TestOrtami
{
    [Fact]
    public void T01_BosEsyaAdi_KabulEdilmez()
    {
        Assert.Throws<IsKuraliHatasi>(() => new StandartEsya(""));
        Assert.Throws<IsKuraliHatasi>(() => new DegerliEsya(null!));
    }

    [Fact]
    public void T02_SadeceBosluktanOlusanAd_KabulEdilmez()
    {
        Assert.Throws<IsKuraliHatasi>(() => new StandartEsya("    "));

        // Sonradan boş ad vermek de engellenir ve eski ad korunur.
        var esya = Standart("Şemsiye");
        Assert.Throws<IsKuraliHatasi>(() => esya.Ad = "\t ");
        Assert.Equal("Şemsiye", esya.Ad);
    }

    [Fact]
    public void T03_StandartEsya_YalnizcaAdSoyadlaTeslimEdilir()
    {
        var esya = Standart("Şemsiye");
        esya.TeslimEt("Ayşe Yılmaz");
        Assert.Equal(EsyaDurumu.TeslimEdildi, esya.Durum);
    }

    [Theory] // Theory: aynı testi farklı değerlerle tekrar çalıştırır.
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void T04_DegerliEsya_NumarasizTeslimEdilemez(string? numara)
    {
        var esya = Degerli("Telefon");
        IsKuraliHatasi hata = Assert.Throws<IsKuraliHatasi>(() => esya.TeslimEt("Ayşe Yılmaz", numara));
        Assert.Equal(nameof(KayipEsya.TeslimAlanKimlikNo), hata.Alan); // form hatayı doğru kutuda göstersin
    }

    [Fact]
    public void T05_DegerliEsya_NumarayaTeslimEdilir()
    {
        var esya = Degerli("Telefon");
        esya.TeslimEt("Ayşe Yılmaz", "20241234");
        Assert.Equal(EsyaDurumu.TeslimEdildi, esya.Durum);
        Assert.Equal("20241234", esya.TeslimAlanKimlikNo);
    }

    [Fact]
    public void T06_AyniEsya_IkinciKezTeslimEdilemez()
    {
        var esya = Standart("Kitap");
        esya.TeslimEt("Ayşe Yılmaz");
        Assert.Throws<IsKuraliHatasi>(() => esya.TeslimEt("Başka Biri"));
        Assert.Equal("Ayşe Yılmaz", esya.TeslimAlanAdSoyad); // ilk teslim bilgisi bozulmadı
    }

    [Fact]
    public void T07_TeslimTarihi_DogruKaydedilir()
    {
        var esya = Standart("Kitap");
        DateTime once = DateTime.Now;
        esya.TeslimEt("Ayşe Yılmaz");
        Assert.InRange(esya.TeslimTarihi!.Value, once, DateTime.Now);
    }

    [Fact]
    public void T08_TeslimAlanBilgisi_DogruKaydedilir()
    {
        var esya = Degerli("Tablet");
        esya.TeslimEt("  Ayşe Yılmaz ", " 12345 ", "0500 000 00 00", "Not", "Görevli");
        Assert.Equal("Ayşe Yılmaz", esya.TeslimAlanAdSoyad); // baştaki sondaki boşluk temizlenir
        Assert.Equal("12345", esya.TeslimAlanKimlikNo);
        Assert.Equal("0500 000 00 00", esya.TeslimAlanTelefon);
        Assert.Equal("Görevli", esya.TeslimEdenGorevli);
    }

    [Fact]
    public void T09_BasarisizTeslim_HicbirBilgiyiDegistirmez()
    {
        Depo.DolapEkle();
        var esya = Degerli("Altın yüzük");
        Esyalar.EsyaEkle(esya, "A01");

        Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(esya.Id, "Ayşe Yılmaz", " "));
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(esya.Id, " ", "12345"));

        Assert.Equal(EsyaDurumu.Bulundu, esya.Durum);
        Assert.Null(esya.TeslimAlanAdSoyad);
        Assert.Null(esya.TeslimAlanKimlikNo);
        Assert.Null(esya.TeslimTarihi);
        Assert.Equal("A01", esya.BolmeKodu);
    }

    [Fact]
    public void T10_DurumSetteri_PrivateOlmali()
    {
        // Reflection: sınıfın yapısını program çalışırken incelemek.
        PropertyInfo durum = typeof(KayipEsya).GetProperty(nameof(KayipEsya.Durum))!;
        Assert.True(durum.GetMethod!.IsPublic);
        Assert.True(durum.SetMethod!.IsPrivate);
        Assert.Equal(EsyaDurumu.Bulundu, new StandartEsya("Kalem").Durum); // başlangıç durumu

        // EsyaDurumu parametresi alan başka bir geçiş metodu da olmamalı.
        Assert.DoesNotContain(typeof(KayipEsya).GetMethods(), m => m.GetParameters().Any(p => p.ParameterType == typeof(EsyaDurumu)));
    }

    [Fact]
    public void T11_IEsyaDeposuUzerinden_KayitEklenir()
    {
        IEsyaDeposu depo = new SahteEsyaDeposu(); // değişkenin türü interface
        var esya = Standart("Şapka");
        depo.Ekle(esya);
        Assert.True(esya.Id > 0);
        Assert.Same(esya, depo.IdIleGetir(esya.Id));
    }

    [Fact]
    public void T12_SahteDepo_KayitlariListelerAmaIcListeyiVermez()
    {
        EsyaDeposu.Ekle(new StandartEsya("Şapka"));
        EsyaDeposu.Ekle(new DegerliEsya("Laptop"));
        Assert.Equal(2, EsyaDeposu.TumunuGetir().Count);

        EsyaDeposu.TumunuGetir().Clear();               // dönen listeyi boşaltmak
        Assert.Equal(2, EsyaDeposu.TumunuGetir().Count); // asıl listeyi etkilemez

        FieldInfo liste = typeof(SahteEsyaDeposu).GetField("_esyalar", BindingFlags.NonPublic | BindingFlags.Static)!;
        Assert.True(liste.IsPrivate && liste.IsStatic && liste.IsInitOnly); // private static readonly
        Assert.Equal(typeof(List<KayipEsya>), liste.FieldType);
    }

    [Fact]
    public void T13_Esya_IdIleBulunur()
    {
        var esya = Standart("Şapka");
        Esyalar.EsyaEkle(esya);
        Assert.Equal("Şapka", Esyalar.Getir(esya.Id).Ad);
    }

    [Fact]
    public void T14_SilinenEsya_AktifListedenKalkar_GeriYuklenebilir()
    {
        Depo.DolapEkle();
        var esya = Standart("Şapka");
        Esyalar.EsyaEkle(esya, "A01");
        string no = esya.KayitNo;

        Esyalar.EsyaSil(esya.Id);
        Assert.Empty(Esyalar.TumunuGetir());
        Assert.Equal(0, Depo.DolulukGetir().Dolu);

        Esyalar.GeriYukle(Esyalar.SilinenleriGetir().Single().Id);
        KayipEsya geri = Esyalar.TumunuGetir().Single();
        Assert.Equal((no, "A01", EsyaDurumu.Bulundu), (geri.KayitNo, geri.BolmeKodu, geri.Durum));
        Assert.Empty(Esyalar.SilinenleriGetir());
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-5)]
    [InlineData(9999)]
    public void T15_GecersizId_KontrolluHataVerir(int id)
    {
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.Getir(id));
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaSil(id));
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(id, "Ayşe", "1"));
    }

    [Fact]
    public void T16_OrtakReferansUzerinden_CokBicimlilikCalisir()
    {
        // Aynı liste, aynı metot çağrısı, farklı davranış.
        List<KayipEsya> esyalar = [new StandartEsya("Şemsiye"), new DegerliEsya("Telefon")];

        esyalar[0].TeslimEt("Ayşe Yılmaz");
        Assert.Throws<IsKuraliHatasi>(() => esyalar[1].TeslimEt("Ayşe Yılmaz"));

        Assert.Equal(EsyaDurumu.TeslimEdildi, esyalar[0].Durum);
        Assert.Equal(EsyaDurumu.Bulundu, esyalar[1].Durum);
        Assert.True(typeof(KayipEsya).IsAbstract);
    }

    [Fact]
    public void T17_TeslimSonrasi_DepoBolmesiBosalir()
    {
        Depo.DolapEkle();
        var esya = Standart("Mont");
        Esyalar.EsyaEkle(esya, "A03");
        Assert.True(Depo.BolmeleriGetir().Single(b => b.Bolme.Kod == "A03").Dolu);

        Esyalar.TeslimEt(esya.Id, "Ayşe Yılmaz", null);
        Assert.False(Depo.BolmeleriGetir().Single(b => b.Bolme.Kod == "A03").Dolu);
    }

    [Fact]
    public void T18_DoluBolmeye_IkinciEsyaAtanamaz()
    {
        Depo.DolapEkle();
        Esyalar.EsyaEkle(Standart("Mont"), "A01");

        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaEkle(Standart("Kitap"), "A01"));
        Assert.Single(Esyalar.TumunuGetir()); // reddedilen eşya yarım kayıt olarak kalmadı

        var ucuncu = Standart("Suluk");
        Esyalar.EsyaEkle(ucuncu, "A02");
        Assert.Throws<IsKuraliHatasi>(() => Depo.Yerlestir(ucuncu.Id, "A01")); // taşıma yoluyla da olmaz
        Assert.Equal("A02", ucuncu.BolmeKodu);
    }

    [Fact]
    public void T19_EksikVeriler_SahteYuksekPuanUretmez()
    {
        // İki kayıtta da marka, model, renk, konum boş. Boş = boş diye puan verilmemeli.
        var bildirim = new KayipBildirimi { EsyaAdi = "Bir şey", Kategori = "Diğer", KaybolmaTarihi = DateTime.Now };
        EslesmeSonucu sonuc = Eslestirme.Karsilastir(bildirim, new StandartEsya("Nesne"));

        Assert.True(sonuc.Puan <= 10, $"Puan {sonuc.Puan} çıktı"); // yalnızca tarih uyumu
        Assert.All(sonuc.Olcutler.Where(o => o.Ad is "Marka" or "Model" or "Renk" or "Konum" or "Kategori"),
            o => Assert.Equal((0, UyumDurumu.BilgiYok), (o.Puan, o.Uyum)));
    }

    [Fact]
    public void T20_PanoSayilari_GercekKayitlarlaTutarli()
    {
        DemoYukle();
        List<KayipEsya> hepsi = Esyalar.TumunuGetir();
        PanoOzeti once = Istatistik.OzetGetir();
        Assert.Equal(hepsi.Count, once.Toplam.Deger);
        Assert.Equal(hepsi.Count(e => e.Durum == EsyaDurumu.Bulundu), once.Bekleyen.Deger);
        Assert.Equal(hepsi.Count(e => e.Durum == EsyaDurumu.TeslimEdildi), once.TeslimEdilen.Deger);
        Assert.Equal(hepsi.Count(e => e is DegerliEsya), once.Degerli.Deger);

        // Yeni kayıt ve teslim sonrası sayılar kendiliğinden değişmeli.
        var yeni = Standart("Yeni şemsiye");
        Esyalar.EsyaEkle(yeni);
        Esyalar.TeslimEt(yeni.Id, "Ayşe Yılmaz", null);
        PanoOzeti sonra = Istatistik.OzetGetir();
        Assert.Equal(once.Toplam.Deger + 1, sonra.Toplam.Deger);
        Assert.Equal(once.TeslimEdilen.Deger + 1, sonra.TeslimEdilen.Deger);
        Assert.Equal(once.Bekleyen.Deger, sonra.Bekleyen.Deger);
    }
}
