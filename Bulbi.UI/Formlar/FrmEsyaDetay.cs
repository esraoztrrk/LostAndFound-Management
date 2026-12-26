using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>Eşyanın fotoğrafı, bütün bilgileri ve işlem geçmişi.</summary>
public partial class FrmEsyaDetay : ModernForm
{
    private readonly IAnaPencere _ana;
    private readonly int _id;

    public FrmEsyaDetay(IAnaPencere ana, int esyaId)
    {
        InitializeComponent();
        (_ana, _id) = (ana, esyaId);
        btnSil.Visible = ana.Servisler.Oturum.YoneticiMi; // silme yetkisi yalnızca Yönetici'dedir (iş katmanı da denetler)
        Goster();
        ana.Servisler.Islemler.VeriDegisti += Goster; // düzenleme ya da teslimden sonra ekran kendini yeniler
    }

    private void Goster()
    {
        Servisler s = _ana.Servisler;
        if (s.Esyalar.TumunuGetir().All(x => x.Id != _id)) return; // az önce silindi, pencere kapanmak üzere
        KayipEsya e = s.Esyalar.Getir(_id);
        TemaRenkleri r = TemaYoneticisi.Renk;

        Text = $"{e.KayitNo} - {e.Ad}";
        lblAd.Text = e.Ad;
        lblNo.Text = $"{e.KayitNo}  •  Kayıt: {e.KayitTarihi:dd.MM.yyyy HH:mm}";
        RozetDegeri durum = RozetDegeri.Durumdan(e), tur = RozetDegeri.Turden(e);
        rozetDurum.Goster(durum.Metin, durum.Renk(), durum.Ikon);
        rozetTur.Goster(tur.Metin, tur.Renk(), tur.Ikon);
        kutuFoto.Fotograf = e.Fotograf;
        kutuFoto.BosIkon = Ikonlar.Kategoriden(e.Kategori);

        bool teslim = e.Durum == EsyaDurumu.TeslimEdildi;
        lstBilgi.Goster(
            ("Kategori", e.Kategori), ("Marka ve model", $"{e.Marka} {e.Model}".Trim()),
            ("Renk", e.Renk), ("Seri numarası", e.SeriNo),
            ("Bulunduğu yer", e.Konum), ("Bulunduğu tarih", e.BulunmaTarihi.ToString("dd.MM.yyyy HH:mm")),
            ("Bulan kişi", e.BulanKisi), ("Bulan kişinin telefonu", s.Maskele(e.BulanTelefon)),
            ("Fiziksel durumu", e.FizikselDurum),
            ("Depo bölmesi", e.BolmeKodu == null ? (teslim ? "Teslim edildi, depoda değil" : "Bölme atanmadı") : $"{e.BolmeKodu} ({e.DepoGirisTarihi:dd.MM.yyyy})"),
            (teslim ? "Sahibini bekleme süresi" : "Geçen süre", $"{e.BeklemeGunu} gün"), ("Ayırt edici özellikler", e.AyirtEdiciOzellikler),
            ("Açıklama", e.Aciklama));

        kutuTeslim.Visible = teslim;
        if (teslim)
            kutuTeslim.Text = $"{e.TeslimAlanAdSoyad} adlı kişiye {e.TeslimTarihi:dd.MM.yyyy HH:mm} tarihinde teslim edildi. " +
                $"Teslim eden: {e.TeslimEdenGorevli}" + (e.TeslimAlanKimlikNo == null ? "" : $" • No: {s.Maskele(e.TeslimAlanKimlikNo)}");

        lstGecmis.Goster(s.Islemler.EsyaninGecmisi(_id).Select(Satirlar.Islemden), "Bu eşya için işlem kaydı yok.");

        // Teslim edilmiş eşyada düğme soluklaşır ama basılabilir: basınca "Bu eşya daha önce teslim edilmiştir" uyarısı çıkar.
        btnTeslim.Stil = teslim ? ButonStili.Saydam : ButonStili.Birincil;
        btnPdf.Text = teslim ? "Teslim Tutanağı" : "PDF Oluştur";
        btnPdf.GenisligiAyarla();
    }

    private void btnTeslim_Click(object? sender, EventArgs e) => _ana.TeslimAc(_id);
    private void btnDuzenle_Click(object? sender, EventArgs e) => _ana.EsyaFormuAc(_id);
    private void btnKapat_Click(object? sender, EventArgs e) => Close();

    private void btnPdf_Click(object? sender, EventArgs e)
    {
        KayipEsya esya = _ana.Servisler.Esyalar.Getir(_id);
        _ana.BelgeAc(esya.Durum == EsyaDurumu.TeslimEdildi
            ? _ana.Servisler.Belgeler.TeslimTutanagi(esya)
            : _ana.Servisler.Belgeler.EsyaFormu(esya));
    }

    private void btnSil_Click(object? sender, EventArgs e)
    {
        if (!FrmOnay.Sor(this, "Eşya silinsin mi?", $"\"{lblAd.Text}\" geri dönüşüm kutusuna taşınacak. Geçmiş sayfasından geri yükleyebilirsiniz.",
            "Sil", Ikon.Cop, ButonStili.Tehlike)) return;
        if (!Dene(() => _ana.Servisler.Esyalar.EsyaSil(_id))) return;
        Close();
        _ana.Bildir("Eşya geri dönüşüm kutusuna taşındı.");
    }

    // İlk odak "Sil" düğmesinde kalmasın; Enter'a yanlışlıkla basılırsa yalnızca pencere kapansın.
    protected override void OnShown(EventArgs e) { base.OnShown(e); btnKapat.Focus(); }

    protected override bool ProcessCmdKey(ref Message msg, Keys tuslar)
    {
        if (tuslar != (Keys.Control | Keys.P)) return base.ProcessCmdKey(ref msg, tuslar);
        btnPdf_Click(this, EventArgs.Empty);
        return true;
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        base.OnFormClosed(e);
        _ana.Servisler.Islemler.VeriDegisti -= Goster;
    }
}
