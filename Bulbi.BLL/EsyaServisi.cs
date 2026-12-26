using Bulbi.DAL;
using Bulbi.Entities;

namespace Bulbi.BLL;

/// <summary>Eşya listesindeki arama kutusu ve filtrelerin taşıdığı bilgiler. Boş bırakılan filtre uygulanmaz.</summary>
public class EsyaFiltresi
{
    public string Arama { get; set; } = "";
    public string? Kategori { get; set; }
    public bool? Degerli { get; set; }
    public EsyaDurumu? Durum { get; set; }
    public string? Renk { get; set; }
    public string? Marka { get; set; }
    public string? Konum { get; set; }
    public string? BolmeKodu { get; set; }
    public DateTime? Baslangic { get; set; }
    public DateTime? Bitis { get; set; }
}

/// <summary>
/// Eşyalarla ilgili bütün iş kurallarının toplandığı sınıf.
/// Formlar depoya doğrudan dokunmaz, her işlemi buradan ister.
/// </summary>
public class EsyaServisi
{
    // Tür olarak SahteEsyaDeposu değil IEsyaDeposu yazıyor. Servis, arkada
    // static liste mi yoksa SQL Server mı olduğunu bilmez ve bilmesi gerekmez.
    private readonly IEsyaDeposu _esyaDeposu;
    private readonly IKayitDeposu<SilinenEsya> _geriDonusum;
    private readonly DepoServisi _depoServisi;
    private readonly BildirimServisi _bildirimler;
    private readonly IslemServisi _islemler;
    private readonly OturumServisi _oturum;

    /// <summary>
    /// DEPENDENCY INJECTION (bağımlılığı dışarıdan alma): Servis, ihtiyaç duyduğu nesneleri
    /// kendisi "new" ile oluşturmaz, kurucudan alır. Hangi deponun kullanılacağına Program.cs karar verir.
    /// </summary>
    public EsyaServisi(
        IEsyaDeposu esyaDeposu, IKayitDeposu<SilinenEsya> geriDonusum,
        DepoServisi depoServisi, BildirimServisi bildirimler, IslemServisi islemler, OturumServisi oturum)
    {
        _esyaDeposu = esyaDeposu;
        _geriDonusum = geriDonusum;
        _depoServisi = depoServisi;
        _bildirimler = bildirimler;
        _islemler = islemler;
        _oturum = oturum;
    }

    // ------------------------------------------------------------------
    //  OKUMA
    // ------------------------------------------------------------------

    public List<KayipEsya> TumunuGetir() => _esyaDeposu.TumunuGetir();

    /// <summary>Eşyayı getirir. Numara geçersizse anlaşılır bir hata verir.</summary>
    public KayipEsya Getir(int id)
    {
        if (id <= 0) throw new IsKuraliHatasi("Geçersiz kayıt numarası.");
        return _esyaDeposu.IdIleGetir(id) ?? throw new IsKuraliHatasi($"{id} numaralı eşya kaydı bulunamadı.");
    }

    /// <summary>
    /// Arama ve filtreleri uygular. LINQ'in Where metodu "şu şarta uyanları al" demektir;
    /// her filtre bir öncekinin sonucunu daraltır. En yeni eşya en üstte gelir.
    /// </summary>
    public List<KayipEsya> Ara(EsyaFiltresi f)
    {
        IEnumerable<KayipEsya> sonuc = _esyaDeposu.TumunuGetir();

        if (!string.IsNullOrEmpty(f.Kategori)) sonuc = sonuc.Where(e => e.Kategori == f.Kategori);
        if (f.Degerli != null) sonuc = sonuc.Where(e => e is DegerliEsya == f.Degerli);
        if (f.Durum != null) sonuc = sonuc.Where(e => e.Durum == f.Durum);
        if (!string.IsNullOrEmpty(f.Renk)) sonuc = sonuc.Where(e => e.Renk == f.Renk);
        if (!string.IsNullOrEmpty(f.Marka)) sonuc = sonuc.Where(e => e.Marka == f.Marka);
        if (!string.IsNullOrEmpty(f.Konum)) sonuc = sonuc.Where(e => e.Konum == f.Konum);
        if (!string.IsNullOrEmpty(f.BolmeKodu)) sonuc = sonuc.Where(e => e.BolmeKodu == f.BolmeKodu);
        if (f.Baslangic != null) sonuc = sonuc.Where(e => e.BulunmaTarihi.Date >= f.Baslangic.Value.Date);
        if (f.Bitis != null) sonuc = sonuc.Where(e => e.BulunmaTarihi.Date <= f.Bitis.Value.Date);

        // Aranan her kelime eşyanın bir yerinde geçmeli: "siyah telefon" ikisini de arar.
        string[] kelimeler = MetinYardimcisi.Sadelestir(f.Arama).Split(' ', StringSplitOptions.RemoveEmptyEntries);
        if (kelimeler.Length > 0)
        {
            sonuc = sonuc.Where(e =>
            {
                string metin = MetinYardimcisi.Sadelestir(
                    $"{e.KayitNo} {e.Ad} {e.Kategori} {e.Marka} {e.Model} {e.Renk} {e.SeriNo} {e.Konum} {e.BolmeKodu} {e.Aciklama} {e.AyirtEdiciOzellikler}");
                return kelimeler.All(metin.Contains);
            });
        }

        return sonuc.OrderByDescending(e => e.BulunmaTarihi).ThenByDescending(e => e.Id).ToList();
    }

    /// <summary>Yeni kayıtta kullanılacak numara. Silinenler de sayılır ki aynı numara ikinci kez verilmesin.</summary>
    public string SonrakiKayitNo() => MetinYardimcisi.SonrakiNumara("BLB", DateTime.Now.Year,
        _esyaDeposu.TumunuGetir().Select(e => e.KayitNo).Concat(_geriDonusum.TumunuGetir().Select(s => s.Esya.KayitNo)));

    // ------------------------------------------------------------------
    //  YAZMA
    // ------------------------------------------------------------------

    /// <summary>
    /// Yeni eşya kaydeder. Parametre türü KayipEsya olduğu için hem DegerliEsya hem
    /// StandartEsya verilebilir; metot ikisini de aynı şekilde kaydeder.
    /// </summary>
    public void EsyaEkle(KayipEsya esya, string? bolmeKodu = null)
    {
        ArgumentNullException.ThrowIfNull(esya);

        // Ad, bulunduğu yer ve tarih denetimi. Kural çiğnenirse hata fırlar ve aşağıdaki
        // satırlar çalışmaz; yani hatalı kayıt depoya (ve veritabanına) hiç ulaşmaz.
        esya.KayitIcinDogrula();

        // Bölme kaydetmeden ÖNCE denetlenir; dolu çıkarsa eşya hiç eklenmemiş olur.
        if (bolmeKodu != null) _depoServisi.BolmeUygunMu(bolmeKodu, esya.Id);

        TekIslem.Yap(() =>
        {
            if (esya.KayitNo.Length == 0) esya.KayitNoAta(SonrakiKayitNo());
            _esyaDeposu.Ekle(esya);

            _islemler.Kaydet(IslemTuru.EsyaEklendi, $"{esya.KayitNo} • {esya.Ad} kaydedildi.", esya.Id);
            _bildirimler.Ekle(BildirimTuru.YeniEsya, "Yeni eşya kaydedildi", $"{esya.KayitNo} • {esya.Ad}", $"yeni-{esya.Id}", esya.Id);

            if (bolmeKodu != null) _depoServisi.Yerlestir(esya.Id, bolmeKodu);
        });
    }

    /// <summary>
    /// Eşyanın tanıtım bilgilerini günceller. Durum ve teslim bilgileri bu yolla değişmez,
    /// çünkü TanitimBilgileriniGuncelle() onları bilerek kopyalamaz.
    /// </summary>
    public void EsyaGuncelle(int id, KayipEsya yeniBilgiler, string? bolmeKodu)
    {
        ArgumentNullException.ThrowIfNull(yeniBilgiler);
        KayipEsya esya = Getir(id);
        yeniBilgiler.KayitIcinDogrula();
        bool bekliyor = esya.Durum == EsyaDurumu.Bulundu;
        if (bekliyor && bolmeKodu != null) _depoServisi.BolmeUygunMu(bolmeKodu, id);

        TekIslem.Yap(() =>
        {
            esya.TanitimBilgileriniGuncelle(yeniBilgiler);
            _esyaDeposu.Guncelle(esya);
            _islemler.Kaydet(IslemTuru.EsyaDuzenlendi, $"{esya.KayitNo} • {esya.Ad} bilgileri düzenlendi.", id);

            if (bekliyor) _depoServisi.Yerlestir(id, bolmeKodu); // teslim edilmiş eşya depoya konmaz
        });
    }

    /// <summary>
    /// "Teslim Et" düğmesine basılınca önce bu sorulur. Eşya daha önce teslim edildiyse uyarı verir,
    /// teslim penceresi hiç açılmaz.
    /// </summary>
    public void TeslimeUygunlukDenetle(int id) => Getir(id).TekrarTeslimiEngelle();

    /// <summary>
    /// Eşyayı teslim eder. Asıl kuralları eşyanın kendi TeslimEt() metodu uygular:
    /// aşağıdaki tek satır, eşya değerliyse numara ister, standartsa istemez.
    /// Burada "if (değerliyse)" yazmamıza gerek kalmaz; çok biçimliliğin faydası budur.
    /// </summary>
    public void TeslimEt(int id, string adSoyad, string? kimlikNumarasi, string? telefon = null,
        string? aciklama = null, string? gorevli = null)
    {
        KayipEsya esya = Getir(id);
        string? eskiBolme = esya.BolmeKodu; // teslimden sonra boşalacağı için şimdiden not alıyoruz

        TekIslem.Yap(() =>
        {
            esya.TeslimEt(adSoyad, kimlikNumarasi, telefon, aciklama, gorevli);
            _esyaDeposu.Guncelle(esya);

            if (eskiBolme != null)
                _islemler.Kaydet(IslemTuru.DepoDegisti, $"{eskiBolme} bölmesi teslim nedeniyle boşaldı.", id);

            // Kimlik numarası gizli bilgidir, işlem geçmişine yazılmaz.
            _islemler.Kaydet(IslemTuru.TeslimEdildi, $"{esya.KayitNo} • {esya.Ad} sahibine teslim edildi.", id);
            _bildirimler.Ekle(BildirimTuru.Teslim, "Eşya teslim edildi", $"{esya.KayitNo} • {esya.Ad}", $"teslim-{id}", id);
            _bildirimler.SureleriDenetle(); // bu eşyanın eski bekleme uyarıları kapansın
        });
    }

    /// <summary>Eşyayı geri dönüşüm kutusuna taşır. Teslim edilmiş kayıtlar silinemez.</summary>
    public void EsyaSil(int id)
    {
        _oturum.YoneticiOlmali("Eşya silmek");
        KayipEsya esya = Getir(id);
        if (esya.Durum == EsyaDurumu.TeslimEdildi)
            throw new IsKuraliHatasi("Teslim edilmiş eşyanın kaydı silinemez. Teslim geçmişi korunmalıdır.");

        string? eskiBolme = esya.BolmeKodu;
        TekIslem.Yap(() =>
        {
            _esyaDeposu.Sil(id);
            esya.BolmedenCikar();
            _geriDonusum.Ekle(new SilinenEsya { Esya = esya, EskiBolmeKodu = eskiBolme });

            _islemler.Kaydet(IslemTuru.EsyaSilindi, $"{esya.KayitNo} • {esya.Ad} geri dönüşüm kutusuna taşındı.", id);
        });
    }

    public List<SilinenEsya> SilinenleriGetir() =>
        _geriDonusum.TumunuGetir().OrderByDescending(s => s.SilinmeTarihi).ToList();

    /// <summary>
    /// Silinen eşyayı geri getirir. Eski bölmesi hâlâ boşsa oraya konur, dolduysa bölmesiz kalır.
    /// </summary>
    public void GeriYukle(int silinenKayitId)
    {
        _oturum.YoneticiOlmali("Silinen eşyayı geri yüklemek");
        SilinenEsya silinen = _geriDonusum.IdIleGetir(silinenKayitId)
            ?? throw new IsKuraliHatasi("Geri yüklenecek kayıt bulunamadı.");

        TekIslem.Yap(() =>
        {
            _esyaDeposu.Ekle(silinen.Esya);
            _geriDonusum.Sil(silinenKayitId);
            _islemler.Kaydet(IslemTuru.EsyaGeriYuklendi, $"{silinen.Esya.KayitNo} • {silinen.Esya.Ad} geri yüklendi.", silinen.Esya.Id);

            bool bolmeBos = _depoServisi.BolmeleriGetir().Any(b => !b.Dolu && b.Bolme.Kod == silinen.EskiBolmeKodu);
            if (bolmeBos) _depoServisi.Yerlestir(silinen.Esya.Id, silinen.EskiBolmeKodu);
        });
    }
}
