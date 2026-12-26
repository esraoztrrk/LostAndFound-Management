using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Formlar;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Sayfalar;

/// <summary>Depodaki dolaplar ve bölmeler. Bölmeye tıklanınca sağda içindeki eşya görünür.</summary>
public partial class SayfaDepo : SayfaTabani
{
    private List<BolmeDurumu> _bolmeler = [];
    private List<KayipEsya> _bekleyenler = []; // henüz bölmesi olmayan eşyalar
    private bool? _dolu; // null: tümü, true: dolu bölmeler, false: boş bölmeler

    public SayfaDepo(IAnaPencere ana) : base(ana)
    {
        InitializeComponent();
        btnDolapEkle.Visible = btnBolmeEkle.Visible = S.Oturum.YoneticiMi; // iş katmanı da ayrıca denetler
    }

    public override string Baslik => "Depo";

    private BolmeDurumu? Secili => _bolmeler.FirstOrDefault(b => b.Bolme.Kod == depo.SeciliKod);

    public override void Yenile()
    {
        _bolmeler = S.Depo.BolmeleriGetir();
        _bekleyenler = S.Esyalar.TumunuGetir().Where(e => e.Durum == EsyaDurumu.Bulundu && e.BolmeKodu == null).ToList();
        if (Secili == null) depo.SeciliKod = (_bolmeler.FirstOrDefault(b => b.Dolu) ?? _bolmeler.FirstOrDefault())?.Bolme.Kod;
        depo.Goster(_bolmeler, _dolu);

        DepoDoluluk d = S.Depo.DolulukGetir();
        string? oneri = S.Depo.BosBolmeOner();
        lblDoluluk.Text = $"%{d.Yuzde} dolu  •  {d.Dolu}/{d.Toplam} bölme" + (oneri == null ? "" : $"  •  Öneri: {oneri}");
        TemaRenkleri r = TemaYoneticisi.Renk;
        cubuk.Goster(d.Yuzde, d.Yuzde >= 90 ? r.Hata : d.Yuzde >= 70 ? r.Uyari : r.Vurgu);
        BolmeyiGoster();
    }

    private void BolmeyiGoster()
    {
        if (Secili is not { } b)
        {
            kartBolme.Visible = false;
            return;
        }
        kartBolme.Visible = true;
        KayipEsya? e = b.Esya;
        lblKod.Text = $"{b.Bolme.Kod} bölmesi";
        lblBolmeDurum.Text = e == null ? "Boş" : e is DegerliEsya ? "Dolu  •  Değerli eşya" : "Dolu  •  Standart eşya";
        foto.Visible = lstBilgi.Visible = btnDetay.Visible = pnlFotoAlt.Visible = e != null;
        if (e != null)
        {
            foto.Fotograf = e.Fotograf;
            foto.BosIkon = Ikonlar.Kategoriden(e.Kategori);
            lstBilgi.Goster(("Eşya", e.Ad), ("Kayıt numarası", e.KayitNo), ("Depoya giriş", e.DepoGirisTarihi?.ToString("dd.MM.yyyy HH:mm")),
                ("Bekleme süresi", $"{e.BeklemeGunu} gün"));
            lstHedef.Baslik = "Başka bölmeye taşı";
            lstHedef.YerTutucu = "Boş bölme seçin";
            lstHedef.Doldur(_bolmeler.Where(x => !x.Dolu).Select(x => x.Bolme.Kod));
            btnTasi.Text = "Taşı";
        }
        else
        {
            lstHedef.Baslik = "Bu bölmeye konacak eşya";
            lstHedef.YerTutucu = _bekleyenler.Count == 0 ? "Bölmesiz eşya yok" : "Eşya seçin";
            lstHedef.Doldur(_bekleyenler.Select(x => $"{x.KayitNo}  {x.Ad}"));
            btnTasi.Text = "Yerleştir";
        }
        lstHedef.SeciliIndeks = -1;
    }

    private void depo_BolmeSecildi(BolmeDurumu bolme) => BolmeyiGoster(); // görünüm SeciliKod'u kendisi değiştirir

    private void btnTasi_Click(object? sender, EventArgs e)
    {
        if (lstHedef.SeciliIndeks < 0)
        {
            Ana.Bildir(Secili!.Dolu ? "Önce boş bir bölme seçin." : "Önce bölmeye konacak eşyayı seçin.", ToastTuru.Bilgi);
            return;
        }
        BolmeDurumu b = Secili!;
        (int id, string hedef) = b.Esya is { } esya ? (esya.Id, lstHedef.SeciliMetin) : (_bekleyenler[lstHedef.SeciliIndeks].Id, b.Bolme.Kod);
        if (!Dene(() => S.Depo.Yerlestir(id, hedef))) return;
        depo.SeciliKod = hedef;
        Ana.Bildir($"Eşya {hedef} bölmesine yerleştirildi.");
    }

    private void btnDetay_Click(object? sender, EventArgs e)
    {
        if (Secili?.Esya is { } esya) Ana.DetayAc(esya.Id);
    }

    private void Suzgec_Click(object? sender, EventArgs e)
    {
        _dolu = sender == btnDolu ? true : sender == btnBos ? false : null;
        (btnHepsi.Secili, btnDolu.Secili, btnBos.Secili) = (_dolu == null, _dolu == true, _dolu == false);
        Dene(Yenile);
    }

    private void btnDolapEkle_Click(object? sender, EventArgs e)
    {
        if (!FrmOnay.Sor(Pencere, "Yeni dolap eklensin mi?", "Depoya 12 bölmeli yeni bir dolap eklenecek.", "Dolap Ekle", Ikon.Depo)) return;
        string ad = "";
        if (Dene(() => ad = S.Depo.DolapEkle())) Ana.Bildir($"{ad} dolabı eklendi.");
    }

    private void btnBolmeEkle_Click(object? sender, EventArgs e)
    {
        if (Secili == null) return;
        string dolap = Secili.Bolme.Dolap, kod = "";
        if (!FrmOnay.Sor(Pencere, "Bölme eklensin mi?", $"Seçili bölmenin bulunduğu {dolap} dolabına bir bölme eklenecek.", "Bölme Ekle", Ikon.Arti)) return;
        if (Dene(() => kod = S.Depo.BolmeEkle(dolap))) Ana.Bildir($"{kod} bölmesi eklendi.");
    }
}
