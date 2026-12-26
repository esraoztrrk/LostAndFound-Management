using System.Drawing.Printing;
using Bulbi.BLL;
using Bulbi.UI.Kontroller;
using Bulbi.UI.Yardimcilar;

namespace Bulbi.UI.Formlar;

/// <summary>Tutanak ve raporların önizlemesi; PDF olarak kaydetme ve yazdırma.</summary>
public partial class FrmBelge : ModernForm
{
    private readonly Belge _belge;
    private readonly BelgeCizici _cizici;
    private readonly PdfServisi _pdf;

    public FrmBelge(Belge belge, PdfServisi pdf)
    {
        InitializeComponent();
        (_belge, _pdf) = (belge, pdf);
        _cizici = new BelgeCizici(belge);
        Text = lblBaslik.Text = belge.Baslik;
        gorunum.Goster(_cizici);
    }

    private void btnPdf_Click(object? sender, EventArgs e) =>
        Dosyalar.Kaydet(this, "PDF belgesi (*.pdf)|*.pdf", _belge.DosyaAdi + ".pdf", () => _pdf.Olustur(_belge));

    private void btnYazdir_Click(object? sender, EventArgs e)
    {
        using PrintDocument cikti = _cizici.YaziciBelgesi();
        Dosyalar.Yazdir(this, cikti);
    }

    private void btnYakinlas_Click(object? sender, EventArgs e) => gorunum.Yakinlastir(1.2f);
    private void btnUzaklas_Click(object? sender, EventArgs e) => gorunum.Yakinlastir(1 / 1.2f);

    protected override bool ProcessCmdKey(ref Message msg, Keys tuslar)
    {
        switch (tuslar)
        {
            case Keys.Control | Keys.P: btnYazdir_Click(this, EventArgs.Empty); return true;
            case Keys.Control | Keys.S: btnPdf_Click(this, EventArgs.Empty); return true;
            default: return base.ProcessCmdKey(ref msg, tuslar);
        }
    }
}
