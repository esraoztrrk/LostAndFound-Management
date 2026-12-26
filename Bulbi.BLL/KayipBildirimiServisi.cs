using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>"Eşyamı kaybettim" bildirimlerinin iş kuralları.</summary>
public class KayipBildirimiServisi
{
    private readonly IKayitDeposu<KayipBildirimi> _depo;
    private readonly IslemServisi _islemler;

    public KayipBildirimiServisi(IKayitDeposu<KayipBildirimi> depo, IslemServisi islemler)
    {
        _depo = depo;
        _islemler = islemler;
    }

    public KayipBildirimi Getir(int id) =>
        _depo.IdIleGetir(id) ?? throw new IsKuraliHatasi($"{id} numaralı kayıp bildirimi bulunamadı.");

    public List<KayipBildirimi> TumunuGetir() => _depo.TumunuGetir();

    /// <summary>Bildirimlerde arar. kapali: null = hepsi, false = yalnız açık, true = yalnız kapalı.</summary>
    public List<KayipBildirimi> Ara(string arama, bool? kapali = null, string? kategori = null)
    {
        string[] kelimeler = MetinYardimcisi.Sadelestir(arama).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        return _depo.TumunuGetir()
            .Where(b => kapali == null || b.Kapali == kapali)
            .Where(b => string.IsNullOrEmpty(kategori) || b.Kategori == kategori)
            .Where(b =>
            {
                string metin = MetinYardimcisi.Sadelestir(
                    $"{b.BildirimNo} {b.EsyaAdi} {b.BildirenAdSoyad} {b.Kategori} {b.Marka} {b.Model} {b.Renk} {b.Konum} {b.Aciklama}");
                return kelimeler.All(metin.Contains);
            })
            .OrderBy(b => b.Kapali)                   // açık olanlar önce
            .ThenByDescending(b => b.KaybolmaTarihi)
            .ToList();
    }

    public string SonrakiBildirimNo() =>
        MetinYardimcisi.SonrakiNumara("KYP", DateTime.Now.Year, _depo.TumunuGetir().Select(b => b.BildirimNo));

    public void Ekle(KayipBildirimi bildirim)
    {
        Denetle(bildirim);
        if (bildirim.BildirimNo.Length == 0) bildirim.BildirimNo = SonrakiBildirimNo();
        _depo.Ekle(bildirim);
        _islemler.Kaydet(IslemTuru.BildirimOlusturuldu, $"{bildirim.BildirimNo} • {bildirim.EsyaAdi} için kayıp bildirimi oluşturuldu.");
    }

    public void Guncelle(KayipBildirimi bildirim)
    {
        Denetle(bildirim);
        _depo.Guncelle(bildirim);
        _islemler.Kaydet(IslemTuru.BildirimDuzenlendi, $"{bildirim.BildirimNo} • {bildirim.EsyaAdi} bildirimi düzenlendi.");
    }

    public void Kapat(int id, string neden)
    {
        KayipBildirimi bildirim = Getir(id);
        bildirim.Kapat(neden);
        _depo.Guncelle(bildirim);
        _islemler.Kaydet(IslemTuru.BildirimKapatildi, $"{bildirim.BildirimNo} kapatıldı: {neden}");
    }

    private static void Denetle(KayipBildirimi b)
    {
        ArgumentNullException.ThrowIfNull(b);
        if (string.IsNullOrWhiteSpace(b.BildirenAdSoyad))
            throw new IsKuraliHatasi("Bildiren kişinin adı soyadı boş bırakılamaz.", nameof(b.BildirenAdSoyad));
        if (string.IsNullOrWhiteSpace(b.EsyaAdi))
            throw new IsKuraliHatasi("Kaybolan eşyanın adı boş bırakılamaz.", nameof(b.EsyaAdi));
        if (b.KaybolmaTarihi > DateTime.Now)
            throw new IsKuraliHatasi("Kaybolma tarihi gelecekte olamaz.", nameof(b.KaybolmaTarihi));

        // MailAddress.TryCreate: yazılan şey e-posta biçiminde mi, .NET kendisi denetler.
        if (!string.IsNullOrWhiteSpace(b.Eposta) && !System.Net.Mail.MailAddress.TryCreate(b.Eposta, out _))
            throw new IsKuraliHatasi("E-posta adresi geçerli değil.", nameof(b.Eposta));
    }
}
