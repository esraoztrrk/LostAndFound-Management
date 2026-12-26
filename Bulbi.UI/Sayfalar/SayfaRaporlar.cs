using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Seçilen tarih aralığının sayıları ve grafikleri. Hepsi kayıtlardan hesaplanır, PDF ve Excel'e aktarılır.</summary>
public partial class SayfaRaporlar : SayfaTabani
{
    private DonemRaporu? _rapor;
    private bool _dolduruluyor;

    public SayfaRaporlar(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        DonemSec(btnAy);
    }

    public override string Baslik => "Raporlar";
    public override Padding KenarBoslugu => new(24, 20, 8, 0);

    // ------------------------ TARİH SEÇİMİ ------------------------

    /// <summary>Hazır dönem düğmeleri: bugün, son 7 gün, son 30 gün, son 1 yıl.</summary>
    private void DonemSec(object? dugme)
    {
        _dolduruluyor = true;
        secBitis.Deger = DateTime.Today;
        secBaslangic.Deger = dugme == btnGun ? DateTime.Today
            : dugme == btnHafta ? DateTime.Today.AddDays(-6)
            : dugme == btnAy ? DateTime.Today.AddDays(-29)
            : DateTime.Today.AddYears(-1).AddDays(1);
        _dolduruluyor = false;
        foreach (ModernButon b in new[] { btnGun, btnHafta, btnAy, btnYil }) b.Secili = b == dugme;
    }

    private void Donem_Click(object? sender, EventArgs e)
    {
        DonemSec(sender);
        Dene(Yenile);
    }

    private void Tarih_Degisti(object? sender, EventArgs e)
    {
        if (_dolduruluyor) return;
        foreach (ModernButon b in new[] { btnGun, btnHafta, btnAy, btnYil }) b.Secili = false; // artık özel aralık
        Dene(Yenile);
    }

    // ------------------------ GÖSTERİM ------------------------

    public override void Yenile()
    {
        DonemRaporu p = _rapor = S.Istatistik.RaporGetir(secBaslangic.Deger ?? DateTime.Today, secBitis.Deger ?? DateTime.Today);
        TemaRenkleri r = TemaYoneticisi.Renk;
        lblDonem.Text = p.Baslangic == p.Bitis
            ? p.Bitis.ToString("d MMMM yyyy", MetinYardimcisi.Turkce)
            : $"{p.Baslangic.ToString("d MMMM yyyy", MetinYardimcisi.Turkce)} - {p.Bitis.ToString("d MMMM yyyy", MetinYardimcisi.Turkce)}";

        krtBulunan.Goster(Ikon.Esyalar, r.Vurgu, "Bulunan Eşya", p.Bulunan, "Bu dönemde bulunan");
        krtTeslim.Goster(Ikon.OnayDaire, r.Basari, "Teslim Edilen", p.TeslimEdilen,
            p.OrtalamaTeslimGunu is { } gun ? $"Ortalama {gun.ToString("0.0", MetinYardimcisi.Turkce)} günde" : "Bu dönemde teslim yok");
        krtBekleyen.Goster(Ikon.Kronometre, r.Uyari, "Hâlâ Bekleyen", p.Bekleyen, "Dönemde bulunanlardan");
        krtDegerli.Goster(Ikon.Mucevher, r.Hata, "Değerli Eşya", p.Degerli, $"{p.Standart} standart eşya");

        grfHareket.Goster(p.Hareketler, btnCizgi.Secili);
        grfKategori.Goster(p.Kategoriler);
        grfBasari.Goster(p.BasariYuzdesi, "Teslim başarı oranı", $"{p.Bulunan} eşyadan {p.Bulunan - p.Bekleyen} tanesi sahibinde", r.Basari);
        int degerliYuzde = p.Bulunan == 0 ? 0 : (int)Math.Round(100.0 * p.Degerli / p.Bulunan);
        grfDegerli.Goster(degerliYuzde, "Değerli eşya oranı", $"{p.Degerli} değerli, {p.Standart} standart", r.Uyari);
        grfDepo.Goster(p.Depo.Yuzde, "Depo doluluğu", $"{p.Depo.Dolu} dolu, {p.Depo.Bos} boş bölme", r.Vurgu);
        grfEnCok.Goster(p.Kategoriler);
        grfKonum.Goster(p.Konumlar);
        lstUzun.Goster(p.UzunBekleyenler.Take(5).Select(e => Satirlar.Esyadan(e, $"{e.BeklemeGunu} gündür bekliyor") with { Renk = r.Uyari }),
            "Uzun süredir bekleyen eşya yok.");
    }

    private void btnSutun_Click(object? sender, EventArgs e) => GrafigiDegistir(cizgi: false);
    private void btnCizgi_Click(object? sender, EventArgs e) => GrafigiDegistir(cizgi: true);

    private void GrafigiDegistir(bool cizgi)
    {
        (btnCizgi.Secili, btnSutun.Secili) = (cizgi, !cizgi);
        if (_rapor != null) grfHareket.Goster(_rapor.Hareketler, cizgi);
    }

    // ------------------------ KARTLAR ------------------------

    private void KartiAc(Action<EsyaFiltresi>? ek = null)
    {
        if (_rapor == null) return;
        var filtre = new EsyaFiltresi { Baslangic = _rapor.Baslangic, Bitis = _rapor.Bitis };
        ek?.Invoke(filtre);
        Ana.EsyalariGoster(filtre);
    }

    private void krtBulunan_Click(object? sender, EventArgs e) => KartiAc();
    private void krtBekleyen_Click(object? sender, EventArgs e) => KartiAc(f => f.Durum = EsyaDurumu.Bulundu);
    private void krtDegerli_Click(object? sender, EventArgs e) => KartiAc(f => f.Degerli = true);

    private void krtTeslim_Click(object? sender, EventArgs e)
    {
        if (_rapor != null) Ana.TeslimleriGoster(_rapor.Baslangic, _rapor.Bitis);
    }

    private void lstUzun_SatirTiklandi(KayitSatiri satir) => Ana.DetayAc(((KayipEsya)satir.Veri!).Id);

    // ------------------------ DIŞA AKTARMA ------------------------

    private void btnPdf_Click(object? sender, EventArgs e) => Yazdir();
    private void btnExcel_Click(object? sender, EventArgs e) => ExceleAktar();

    /// <summary>Önizleme penceresini açar; PDF kaydetme ve yazdırma oradan yapılır.</summary>
    public override bool Yazdir()
    {
        if (_rapor == null) return true;
        Dene(() => S.Belgeler.RaporKaydiEkle($"{lblDonem.Text} raporu hazırlandı."));
        Ana.BelgeAc(S.Belgeler.Rapor(_rapor));
        return true;
    }

    public override bool ExceleAktar()
    {
        if (_rapor is not { } rapor) return true;
        if (Dosyalar.Kaydet(Pencere, Dosyalar.ExcelTuru, $"Rapor-{rapor.Baslangic:yyyy-MM-dd}-{rapor.Bitis:yyyy-MM-dd}.xlsx",
            () => S.Excel.Olustur(S.Belgeler.RaporTablolari(rapor))))
            Dene(() => S.Belgeler.RaporKaydiEkle($"{lblDonem.Text} raporu Excel'e aktarıldı."));
        return true;
    }
}
