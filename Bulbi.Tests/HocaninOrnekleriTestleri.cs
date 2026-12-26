using Bulbi.BLL;
using Bulbi.Entities;

namespace Bulbi.Tests;

/// <summary>Öğretmenin verdiği "İş Kuralları ve Somut Örnekler" bölümünün birebir karşılığı.</summary>
public class HocaninOrnekleriTestleri : TestOrtami
{
    [Fact]
    public void Kural1_SiyahCuzdan_AhmetYilmazaTeslimEdildiktenSonra_TekrarTeslimEdilemez()
    {
        DegerliEsya cuzdan = Degerli("Siyah cüzdan");
        Esyalar.EsyaEkle(cuzdan);
        Esyalar.TeslimEt(cuzdan.Id, "Ahmet Yılmaz", "2024100104");

        IsKuraliHatasi hata = Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(cuzdan.Id, "Başka Biri", "1"));
        Assert.StartsWith("Bu eşya daha önce teslim edilmiştir", hata.Message);
        Assert.Equal((EsyaDurumu.TeslimEdildi, "Ahmet Yılmaz"), (cuzdan.Durum, cuzdan.TeslimAlanAdSoyad));
    }

    [Fact]
    public void Kural2_IPhone13_NumarasizReddedilir_MaviSemsiye_AdSoyadlaTeslimEdilir()
    {
        DegerliEsya telefon = Degerli("iPhone 13");
        StandartEsya semsiye = Standart("Mavi Şemsiye");
        Esyalar.EsyaEkle(telefon);
        Esyalar.EsyaEkle(semsiye);

        Assert.Throws<IsKuraliHatasi>(() => Esyalar.TeslimEt(telefon.Id, "Ayşe Demir", ""));
        Esyalar.TeslimEt(semsiye.Id, "Ayşe Demir", "");

        Assert.Equal(EsyaDurumu.Bulundu, telefon.Durum);
        Assert.Equal(EsyaDurumu.TeslimEdildi, semsiye.Durum);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Kural3_BulunduguYerBossa_KayitAcilmaz(string konum)
    {
        IsKuraliHatasi hata = Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaEkle(new StandartEsya("Defter") { Konum = konum }));
        Assert.Equal(nameof(KayipEsya.Konum), hata.Alan);
        Assert.Empty(EsyaDeposu.TumunuGetir()); // depoya hiç ulaşmadı

        // Düzenlerken de yer bilgisi silinemez.
        StandartEsya defter = Standart("Defter");
        Esyalar.EsyaEkle(defter);
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaGuncelle(defter.Id, new StandartEsya("Defter") { Konum = konum }, null));
        Assert.Equal("Kütüphane", defter.Konum);
    }

    [Fact]
    public void Kural3_AdBosVeyaTarihYarin_DepoyaIletilmedenReddedilir()
    {
        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaEkle(new StandartEsya("") { Konum = "Amfi" }));
        IsKuraliHatasi hata = Assert.Throws<IsKuraliHatasi>(() =>
            Esyalar.EsyaEkle(new StandartEsya("Defter") { Konum = "Amfi", BulunmaTarihi = DateTime.Today.AddDays(1) }));
        Assert.Equal(nameof(KayipEsya.BulunmaTarihi), hata.Alan);
        Assert.Empty(EsyaDeposu.TumunuGetir());
    }

    [Fact]
    public void Gorevli_KaydedipTeslimEdebilir_AmaSilemezVeAyarDegistiremez()
    {
        Oturum.GirisYap("gorevli", "Gorevli123!");
        StandartEsya esya = Standart("Su matarası");
        Esyalar.EsyaEkle(esya);

        Assert.Throws<IsKuraliHatasi>(() => Esyalar.EsyaSil(esya.Id));
        Assert.Throws<IsKuraliHatasi>(() => Tanimlar.KategoriEkle("Yeni"));
        Assert.Throws<IsKuraliHatasi>(() => Depo.DolapEkle());
        Assert.Throws<IsKuraliHatasi>(() => Tanimlar.AyarlariKaydet(new KurumAyarlari()));
        Assert.Single(Esyalar.TumunuGetir());

        Esyalar.TeslimEt(esya.Id, "Ayşe Demir", null);
        Assert.Equal(EsyaDurumu.TeslimEdildi, esya.Durum);
    }
}
