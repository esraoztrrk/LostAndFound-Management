using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>
/// Ana sayfa: karşılama, sayı kartları, en çok yapılan dört işlem ve özet listeler.
/// Buradaki hiçbir sayı elle yazılmadı; hepsi o anki kayıtlardan hesaplanır.
/// Ayrıntılı grafikler Raporlar sayfasındadır.
/// </summary>
public partial class SayfaAnaSayfa : SayfaTabani
{
    public SayfaAnaSayfa(IAnaPencere ana) : base(ana) => InitializeComponent();

    public override string Baslik => "Ana Sayfa";
    public override Padding KenarBoslugu => new(24, 20, 8, 0);

    public override void Yenile()
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        string selam = DateTime.Now.Hour switch { >= 5 and < 12 => "Günaydın", >= 12 and < 18 => "İyi günler", _ => "İyi akşamlar" };
        pnlKarsilama.Goster($"{selam}, hoş geldiniz", DateTime.Now.ToString("d MMMM yyyy, dddd", MetinYardimcisi.Turkce));
        (krtEkle.Renk, krtKayip.Renk, krtTeslim.Renk) = (r.Vurgu, r.Hata, r.Basari);

        SayilariGoster(r);
        ListeleriGoster(r);
    }

    private void SayilariGoster(TemaRenkleri r)
    {
        PanoOzeti ozet = S.Istatistik.OzetGetir();
        krtToplam.Goster(Ikon.Esyalar, r.Vurgu, "Toplam Eşya", ozet.Toplam.Deger, Fark(ozet.Toplam, "kayıt"));
        krtBekleyen.Goster(Ikon.Kronometre, r.Uyari, "Teslim Bekleyen", ozet.Bekleyen.Deger, Fark(ozet.Bekleyen, "bekleyen"));
        krtTeslimEdilen.Goster(Ikon.OnayDaire, r.Basari, "Teslim Edilen", ozet.TeslimEdilen.Deger, Fark(ozet.TeslimEdilen, "teslim"));
        krtDegerli.Goster(Ikon.Mucevher, r.Hata, "Değerli Eşya", ozet.Degerli.Deger, Fark(ozet.Degerli, "değerli"));

        grfDurum.Goster([new Dagilim("Teslim edilen", ozet.TeslimEdilen.Deger), new Dagilim("Bekleyen", ozet.Bekleyen.Deger)]);
        grfBasari.Goster(ozet.BasariYuzdesi, "Teslim başarı oranı", $"{ozet.Toplam.Deger} eşyadan {ozet.TeslimEdilen.Deger} tanesi sahibine ulaştı", r.Basari);
    }

    private void ListeleriGoster(TemaRenkleri r)
    {
        List<KayipEsya> esyalar = S.Esyalar.TumunuGetir();
        lstSonEklenen.Goster(esyalar.OrderByDescending(e => e.KayitTarihi).Take(5).Select(e => Satirlar.Esyadan(e, Satirlar.Once(e.KayitTarihi))),
            "Henüz eşya eklenmedi.");
        lstSonTeslim.Goster(esyalar.Where(e => e.TeslimTarihi != null).OrderByDescending(e => e.TeslimTarihi).Take(5)
            .Select(e => Satirlar.Esyadan(e, Satirlar.Once(e.TeslimTarihi!.Value)) with { Renk = r.Basari }), "Henüz teslim edilen eşya yok.");
        lstUzun.Goster(S.Istatistik.UzunBekleyenler(S.Tanimlar.AyarlariGetir().IlkUyariGun).Take(5)
            .Select(e => Satirlar.Esyadan(e, $"{e.BeklemeGunu} gündür") with { Renk = r.Uyari }), "Uzun süredir bekleyen eşya yok.");
        lstEslesme.Goster(S.Eslestirme.EslesmeleriGetir().Take(5).Select(s => new KayitSatiri(Ikonlar.Kategoriden(s.Esya.Kategori),
            s.Puan >= 80 ? r.Basari : r.Uyari, s.Esya.Ad, $"{s.Bildirim.BildirimNo}  •  {s.Bildirim.EsyaAdi}", $"%{s.Puan}", s, Foto: s.Esya.Fotograf)),
            "Şu an olası eşleşme yok.");
    }

    /// <summary>Son 7 gündeki değişimi yazıya çevirir. Örnek: "Son 7 günde +4 kayıt"</summary>
    private static string Fark(KartDegeri kart, string birim) =>
        kart.HaftalikFark == 0 ? "Son 7 günde değişmedi" : $"Son 7 günde {kart.HaftalikFark:+#;-#} {birim}";

    // Sayı kartları, kendi sayısını oluşturan eşyaların listesini açar.
    private void krtToplam_Click(object? sender, EventArgs e) => Ana.EsyalariGoster(new EsyaFiltresi());
    private void krtBekleyen_Click(object? sender, EventArgs e) => Ana.EsyalariGoster(new EsyaFiltresi { Durum = EsyaDurumu.Bulundu });
    private void krtTeslimEdilen_Click(object? sender, EventArgs e) => Ana.EsyalariGoster(new EsyaFiltresi { Durum = EsyaDurumu.TeslimEdildi });
    private void krtDegerli_Click(object? sender, EventArgs e) => Ana.EsyalariGoster(new EsyaFiltresi { Degerli = true });

    private void krtEkle_Click(object? sender, EventArgs e) => Ana.EsyaFormuAc();
    private void krtKayip_Click(object? sender, EventArgs e) => Ana.KayipFormuAc();
    private void krtTeslim_Click(object? sender, EventArgs e) => Ana.EsyalariGoster(new EsyaFiltresi { Durum = EsyaDurumu.Bulundu });

    private void EsyaSatiri_Tiklandi(KayitSatiri satir) => Ana.DetayAc(((KayipEsya)satir.Veri!).Id);

    private void lstEslesme_SatirTiklandi(KayitSatiri satir)
    {
        var eslesme = (EslesmeSonucu)satir.Veri!;
        Ana.EslesmeyiGoster(eslesme.Bildirim.Id, eslesme.Esya.Id);
    }
}
