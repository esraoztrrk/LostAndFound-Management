using Bulbi.BLL;
using Bulbi.Entities;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Tema;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>Eşyasını kaybeden kişinin bildirimi. Bulunan eşyalardan ayrı bir kayıttır.</summary>
public partial class FrmKayipBildirimi : ModernForm
{
    private readonly IAnaPencere _ana;
    private readonly KayipBildirimi? _duzenlenen;

    public FrmKayipBildirimi(IAnaPencere ana, int? bildirimId = null)
    {
        InitializeComponent();
        _ana = ana;
        if (bildirimId != null) _duzenlenen = S.Kayiplar.Getir(bildirimId.Value);

        Alanlar[nameof(KayipBildirimi.BildirenAdSoyad)] = txtBildiren;
        Alanlar[nameof(KayipBildirimi.EsyaAdi)] = txtEsyaAdi;
        Alanlar[nameof(KayipBildirimi.KaybolmaTarihi)] = secTarih;
        Alanlar[nameof(KayipBildirimi.Eposta)] = txtEposta;
        kutuFoto.HataOlustu += mesaj => Toast.Goster(this, mesaj, ToastTuru.Hata);

        lstKategori.Doldur(S.Tanimlar.KategorileriGetir().Select(k => k.Ad));
        lstKonum.Doldur(S.Tanimlar.KonumlariGetir().Select(k => k.Ad));
        lstRenk.Doldur(RenkServisi.RenkAdlari);

        if (_duzenlenen == null)
        {
            lblBildirimNo.Text = S.Kayiplar.SonrakiBildirimNo();
            secTarih.Deger = DateTime.Today;
        }
        else BilgileriYaz(_duzenlenen);
    }

    private Servisler S => _ana.Servisler;
    public int? KaydedilenId { get; private set; }

    private void BilgileriYaz(KayipBildirimi b)
    {
        lblBaslik.Text = b.Kapali ? $"Kapalı bildirim: {b.KapanmaNedeni}" : "Kayıp bildirimini düzenle";
        lblBildirimNo.Text = b.BildirimNo;
        txtBildiren.Text = b.BildirenAdSoyad;
        txtTelefon.Text = b.Telefon;
        txtEposta.Text = b.Eposta;
        txtEsyaAdi.Text = b.EsyaAdi;
        lstKategori.SeciliMetin = b.Kategori;
        lstRenk.SeciliMetin = b.Renk;
        txtMarka.Text = b.Marka;
        txtModel.Text = b.Model;
        lstKonum.SeciliMetin = b.Konum;
        secTarih.Deger = b.KaybolmaTarihi.Date;
        txtOzellik.Text = b.AyirtEdiciOzellikler;
        txtAciklama.Text = b.Aciklama;
        kutuFoto.Fotograf = b.Fotograf;
        btnBildirimiKapat.Visible = !b.Kapali;
        btnKaydet.Visible = !b.Kapali; // kapalı bildirim yalnızca görüntülenir
    }

    private void btnKaydet_Click(object? sender, EventArgs e)
    {
        bool tamam = Dene(() =>
        {
            // Yeni bir nesne dolduruluyor; kural hatası çıkarsa listedeki asıl kayıt bozulmamış olur.
            KayipBildirimi b = new()
            {
                Id = _duzenlenen?.Id ?? 0,
                BildirimNo = _duzenlenen?.BildirimNo ?? "",
                KayitTarihi = _duzenlenen?.KayitTarihi ?? DateTime.Now,
                BildirenAdSoyad = txtBildiren.Text.Trim(),
                Telefon = txtTelefon.Text.Trim(),
                Eposta = txtEposta.Text.Trim(),
                EsyaAdi = txtEsyaAdi.Text.Trim(),
                Kategori = lstKategori.SeciliMetin,
                Renk = lstRenk.SeciliMetin,
                Marka = txtMarka.Text.Trim(),
                Model = txtModel.Text.Trim(),
                Konum = lstKonum.SeciliMetin,
                KaybolmaTarihi = secTarih.Deger ?? DateTime.Today,
                AyirtEdiciOzellikler = txtOzellik.Text.Trim(),
                Aciklama = txtAciklama.Text.Trim(),
                Fotograf = kutuFoto.Fotograf
            };
            if (_duzenlenen == null) S.Kayiplar.Ekle(b);
            else S.Kayiplar.Guncelle(b);
            KaydedilenId = b.Id;
        });
        if (tamam) DialogResult = DialogResult.OK;
    }

    private void btnBildirimiKapat_Click(object? sender, EventArgs e)
    {
        string? neden = FrmOnay.YaziIste(this, "Bildirimi kapat", "Bildirim neden kapatılıyor?", "Bildirimi Kapat", Ikon.OnayDaire, "Eşya sahibine ulaştı");
        if (neden != null && Dene(() => S.Kayiplar.Kapat(_duzenlenen!.Id, neden))) DialogResult = DialogResult.OK;
    }

    protected override void OnShown(EventArgs e) { base.OnShown(e); txtBildiren.Odaklan(); }

    private void btnFotoSec_Click(object? sender, EventArgs e) => kutuFoto.DosyaSec();
    private void btnFotoKaldir_Click(object? sender, EventArgs e) => kutuFoto.Fotograf = null;
    private void btnIptal_Click(object? sender, EventArgs e) => Close();

    protected override bool ProcessCmdKey(ref Message msg, Keys tuslar)
    {
        if (tuslar != (Keys.Control | Keys.S) || !btnKaydet.Visible) return base.ProcessCmdKey(ref msg, tuslar);
        btnKaydet_Click(this, EventArgs.Empty);
        return true;
    }
}
