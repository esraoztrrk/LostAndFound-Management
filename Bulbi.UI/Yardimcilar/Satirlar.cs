using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;

namespace Bulbi.UI.Yardimcilar;

/// <summary>Kayıtları liste satırına çevirir. Aynı kayıt her ekranda aynı ikon ve renkle görünür.</summary>
public static class Satirlar
{
    public static KayitSatiri Esyadan(KayipEsya e, string sagMetin) => new(
        Ikonlar.Kategoriden(e.Kategori), TemaYoneticisi.Renk.Vurgu, e.Ad, $"{e.KayitNo}  •  {e.Konum}", sagMetin, e, Foto: e.Fotograf);

    public static KayitSatiri Islemden(IslemKaydi k)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        (Ikon ikon, Color renk) = k.Tur switch
        {
            IslemTuru.EsyaEklendi => (Ikon.Arti, r.Vurgu),
            IslemTuru.EsyaDuzenlendi or IslemTuru.BildirimDuzenlendi => (Ikon.Kalem, r.Vurgu),
            IslemTuru.EsyaSilindi => (Ikon.Cop, r.Hata),
            IslemTuru.EsyaGeriYuklendi => (Ikon.GeriYukle, r.Basari),
            IslemTuru.TeslimEdildi => (Ikon.OnayDaire, r.Basari),
            IslemTuru.DepoDegisti => (Ikon.Depo, r.Uyari),
            IslemTuru.EslesmeBulundu => (Ikon.Eslesme, r.Uyari),
            IslemTuru.RaporOlusturuldu => (Ikon.Rapor, r.IkincilMetin),
            _ => (Ikon.Kayiplar, r.Hata)
        };
        return new KayitSatiri(ikon, renk, k.Aciklama, $"{TurAdi(k.Tur)}  •  {k.Tarih:dd.MM.yyyy HH:mm}", "", k);
    }

    public static KayitSatiri Bildirimden(Bildirim b)
    {
        TemaRenkleri r = TemaYoneticisi.Renk;
        (Ikon ikon, Color renk) = b.Tur switch
        {
            BildirimTuru.YeniEsya => (Ikon.Arti, r.Vurgu),
            BildirimTuru.OlasiEslesme => (Ikon.Eslesme, r.Uyari),
            BildirimTuru.Teslim => (Ikon.OnayDaire, r.Basari),
            BildirimTuru.UzunBekleme => (Ikon.SaatUyari, r.Uyari),
            BildirimTuru.DepoDoluyor => (Ikon.Depo, r.Hata),
            _ => (Ikon.Takvim, r.Hata)
        };
        return new KayitSatiri(ikon, b.Okundu ? r.IkincilMetin : renk, b.Baslik, b.Mesaj, Once(b.Tarih), b, b.Okundu);
    }

    public static string TurAdi(IslemTuru tur) => tur switch
    {
        IslemTuru.EsyaEklendi => "Eşya ekleme",
        IslemTuru.EsyaDuzenlendi => "Eşya düzenleme",
        IslemTuru.EsyaSilindi => "Eşya silme",
        IslemTuru.EsyaGeriYuklendi => "Geri yükleme",
        IslemTuru.TeslimEdildi => "Teslim",
        IslemTuru.DepoDegisti => "Depo değişikliği",
        IslemTuru.EslesmeBulundu => "Eşleşme",
        IslemTuru.BildirimOlusturuldu => "Kayıp bildirimi",
        IslemTuru.BildirimDuzenlendi => "Bildirim düzenleme",
        IslemTuru.BildirimKapatildi => "Bildirim kapatma",
        _ => "Rapor"
    };

    /// <summary>"Az önce", "3 saat önce", "Dün", "5 gün önce" biçiminde kısa zaman.</summary>
    public static string Once(DateTime tarih)
    {
        TimeSpan gecen = DateTime.Now - tarih;
        if (gecen.TotalMinutes < 1) return "Az önce";
        if (gecen.TotalHours < 1) return $"{(int)gecen.TotalMinutes} dk önce";
        int gun = (DateTime.Today - tarih.Date).Days;
        return gun switch { <= 0 => $"{(int)gecen.TotalHours} saat önce", 1 => "Dün", _ => $"{gun} gün önce" };
    }
}
