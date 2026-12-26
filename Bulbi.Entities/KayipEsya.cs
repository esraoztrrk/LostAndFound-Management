namespace Bulbi.Entities;

/// <summary>
/// Bulunan bütün eşyaların ortak ana sınıfı.
///
/// abstract (soyut) olmasının anlamı: "new KayipEsya()" yazılamaz. Çünkü gerçek hayatta
/// "sadece eşya" yoktur; eşya ya değerlidir ya da standarttır. O yüzden yalnızca
/// DegerliEsya ve StandartEsya nesneleri oluşturulabilir.
///
/// Ortak bilgiler (ad, renk, konum...) burada bir kez yazılır, alt sınıflar bunları
/// miras alır. Buna kalıtım (inheritance) denir.
/// </summary>
public abstract class KayipEsya
{
    // Ad ve BulunmaTarihi'nin gerçek değerleri bu gizli alanlarda durur.
    // Dışarıdan sadece aşağıdaki denetimli özellikler üzerinden ulaşılır.
    private string _ad = "";
    private DateTime _bulunmaTarihi = DateTime.Now;

    /// <summary>
    /// protected = bu kurucuyu yalnızca alt sınıflar çağırabilir.
    /// Eşya adı zorunlu olduğu için nesne daha doğarken isteniyor.
    /// </summary>
    protected KayipEsya(string ad)
    {
        Ad = ad;
    }

    // ------------------------------------------------------------------
    //  KAYIT KİMLİĞİ  (bir kere verilir, sonra değişmez)
    // ------------------------------------------------------------------

    /// <summary>Bilgisayarın kullandığı sıra numarası. Depoya eklenirken verilir.</summary>
    public int Id { get; private set; }

    /// <summary>İnsanların okuduğu numara. Örnek: BLB-2026-0001</summary>
    public string KayitNo { get; private set; } = "";

    /// <summary>Eşyanın sisteme girildiği an.</summary>
    public DateTime KayitTarihi { get; private set; } = DateTime.Now;

    // ------------------------------------------------------------------
    //  EŞYANIN TANITICI BİLGİLERİ
    // ------------------------------------------------------------------

    /// <summary>
    /// Eşyanın adı. set kısmında denetim var: boş veya sadece boşluktan oluşan ad kabul edilmez.
    /// Kural burada olduğu için hangi ekrandan gelirse gelsin adsız eşya oluşamaz.
    /// </summary>
    public string Ad
    {
        get => _ad;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new IsKuraliHatasi("Eşya adı boş bırakılamaz.", nameof(Ad));

            _ad = value.Trim(); // Trim: baştaki ve sondaki gereksiz boşlukları siler.
        }
    }

    /// <summary>Eşyanın bulunduğu tarih ve saat. Bugünden ileri bir tarih yazılamaz.</summary>
    public DateTime BulunmaTarihi
    {
        get => _bulunmaTarihi;
        set
        {
            if (value > DateTime.Now)
                throw new IsKuraliHatasi("Bulunma tarihi bugünden ileri bir tarih olamaz.", nameof(BulunmaTarihi));

            _bulunmaTarihi = value;
        }
    }

    public string Kategori { get; set; } = "Diğer";
    public string Marka { get; set; } = "";
    public string Model { get; set; } = "";
    public string Renk { get; set; } = "";
    public string SeriNo { get; set; } = "";

    /// <summary>Eşyanın bulunduğu yer. Boşsa kayıt açılamaz (bkz. KayitIcinDogrula).</summary>
    public string Konum { get; set; } = "";

    public string BulanKisi { get; set; } = "";
    public string BulanTelefon { get; set; } = "";
    public string FizikselDurum { get; set; } = "";
    public string AyirtEdiciOzellikler { get; set; } = "";
    public string Aciklama { get; set; } = "";

    /// <summary>Fotoğraf, dosya yolu olarak değil bayt dizisi (byte[]) olarak bellekte durur.</summary>
    public byte[]? Fotograf { get; set; }

    // ------------------------------------------------------------------
    //  DEPO BİLGİSİ
    // ------------------------------------------------------------------

    /// <summary>Eşyanın durduğu bölmenin kodu (örnek: A03). Bölmede değilse null.</summary>
    public string? BolmeKodu { get; private set; }

    /// <summary>Eşyanın şu anki bölmesine konduğu an.</summary>
    public DateTime? DepoGirisTarihi { get; private set; }

    // ------------------------------------------------------------------
    //  DURUM VE TESLİM BİLGİLERİ  (KAPSÜLLEME burada)
    // ------------------------------------------------------------------

    /// <summary>
    /// KAPSÜLLEME (encapsulation): "private set" sayesinde bu değeri herkes OKUYABİLİR
    /// ama yalnızca bu sınıfın kendisi DEĞİŞTİREBİLİR. Bir formda
    ///     esya.Durum = EsyaDurumu.TeslimEdildi;
    /// yazılırsa program derlenmez. Tek yol, kuralları denetleyen TeslimEt() metodudur.
    /// Her eşya "Bulundu" olarak başlar.
    /// </summary>
    public EsyaDurumu Durum { get; private set; } = EsyaDurumu.Bulundu;

    /// <summary>Durumun ekranda ve belgelerde görünen Türkçe yazılışı.</summary>
    public string DurumAdi => Durum == EsyaDurumu.TeslimEdildi ? "Teslim Edildi" : "Bulundu";

    public string? TeslimAlanAdSoyad { get; private set; }
    public string? TeslimAlanKimlikNo { get; private set; }
    public string? TeslimAlanTelefon { get; private set; }
    public string? TeslimAciklamasi { get; private set; }
    public string? TeslimEdenGorevli { get; private set; }
    public DateTime? TeslimTarihi { get; private set; }

    // ------------------------------------------------------------------
    //  ALT SINIFLARIN DOLDURACAĞI KISIMLAR  (ÇOK BİÇİMLİLİK burada)
    // ------------------------------------------------------------------

    /// <summary>Ekranda görünecek tür adı. Her alt sınıf kendi adını söyler.</summary>
    public abstract string TurAdi { get; }

    /// <summary>
    /// Teslim ederken numara zorunlu mu? Form bunu eşyaya sorar;
    /// "bu değerli mi?" diye kendisi tür kontrolü yapmak zorunda kalmaz.
    /// </summary>
    public abstract bool KimlikNoZorunlu { get; }

    /// <summary>
    /// Türe özel teslim kuralı. abstract olduğu için gövdesi yoktur; her alt sınıf
    /// kendi kuralını "override" ederek yazmak ZORUNDADIR.
    /// Kural çiğnenirse IsKuraliHatasi fırlatır.
    /// </summary>
    protected abstract void TeslimDogrula(string? kimlikNumarasi);

    // ------------------------------------------------------------------
    //  DAVRANIŞLAR
    // ------------------------------------------------------------------

    /// <summary>
    /// Eşyayı sahibine teslim eder. Durum'u değiştiren TEK yer burasıdır.
    ///
    /// Önce BÜTÜN denetimler yapılır, ancak hepsi geçerse bilgiler yazılır. Bu sıralama
    /// sayesinde başarısız bir denemede eşyanın hiçbir bilgisi değişmez.
    /// </summary>
    public void TeslimEt(
        string adSoyad,
        string? kimlikNumarasi = null,
        string? telefon = null,
        string? aciklama = null,
        string? gorevli = null,
        DateTime? teslimTarihi = null)
    {
        // 1) Daha önce teslim edilmişse dur.
        TekrarTeslimiEngelle();

        // 2) Ad soyad her tür eşyada zorunlu.
        if (string.IsNullOrWhiteSpace(adSoyad))
            throw new IsKuraliHatasi("Teslim alan kişinin adı soyadı boş bırakılamaz.", nameof(TeslimAlanAdSoyad));

        // 3) Türe özel kural. Nesne DegerliEsya ise onun, StandartEsya ise onun metodu çalışır.
        //    Hangisinin çalışacağına C# program çalışırken karar verir: çok biçimlilik budur.
        TeslimDogrula(kimlikNumarasi);

        // 4) Teslim tarihi bulunma tarihinden önce ya da gelecekte olamaz.
        DateTime tarih = teslimTarihi ?? DateTime.Now; // ?? : soldaki null ise sağdakini kullan
        if (tarih < BulunmaTarihi || tarih > DateTime.Now)
            throw new IsKuraliHatasi("Teslim tarihi, bulunma tarihi ile bugün arasında olmalıdır.", nameof(TeslimTarihi));

        // 5) Bütün denetimler geçti, artık bilgileri yazabiliriz.
        TeslimAlanAdSoyad = adSoyad.Trim();
        TeslimAlanKimlikNo = BosIseNull(kimlikNumarasi);
        TeslimAlanTelefon = BosIseNull(telefon);
        TeslimAciklamasi = BosIseNull(aciklama);
        TeslimEdenGorevli = BosIseNull(gorevli);
        TeslimTarihi = tarih;
        Durum = EsyaDurumu.TeslimEdildi;

        // 6) Eşya artık depoda değil, bölmesi kendiliğinden boşalır.
        BolmedenCikar();
    }

    /// <summary>
    /// Kayıt açılmadan önce zorunlu bilgileri denetler: eşya adı ve bulunduğu yer boş olamaz,
    /// bulunma tarihi ileri olamaz. EsyaServisi bunu, kaydı depoya göndermeden ÖNCE çağırır.
    /// </summary>
    public void KayitIcinDogrula()
    {
        if (string.IsNullOrWhiteSpace(Ad))
            throw new IsKuraliHatasi("Eşya adı boş bırakılamaz.", nameof(Ad));
        if (string.IsNullOrWhiteSpace(Konum))
            throw new IsKuraliHatasi("Bulunduğu yer boş bırakılamaz.", nameof(Konum));
        if (BulunmaTarihi > DateTime.Now)
            throw new IsKuraliHatasi("Bulunma tarihi bugünden ileri bir tarih olamaz.", nameof(BulunmaTarihi));
    }

    /// <summary>
    /// Depoya eklenirken Id verir. İkinci kez çağrılırsa hata verir,
    /// yani bir eşyanın numarası sonradan değiştirilemez.
    /// </summary>
    public void IdAta(int id)
    {
        if (id <= 0) throw new IsKuraliHatasi("Kayıt numarası sıfırdan büyük olmalıdır.");
        if (Id != 0) throw new IsKuraliHatasi("Bu eşyanın kayıt numarası zaten verilmiş.");
        Id = id;
    }

    /// <summary>BLB-2026-0001 biçimindeki numarayı verir. O da yalnızca bir kez verilebilir.</summary>
    public void KayitNoAta(string kayitNo, DateTime? kayitTarihi = null)
    {
        if (string.IsNullOrWhiteSpace(kayitNo)) throw new IsKuraliHatasi("Kayıt numarası boş olamaz.");
        if (KayitNo.Length > 0) throw new IsKuraliHatasi("Bu eşyanın kayıt numarası zaten verilmiş.");
        KayitNo = kayitNo;
        KayitTarihi = kayitTarihi ?? DateTime.Now;
    }

    /// <summary>Eşyayı bir depo bölmesine koyar. Bölmenin boş olup olmadığını DepoServisi denetler.</summary>
    public void BolmeyeYerlestir(string bolmeKodu, DateTime? tarih = null)
    {
        if (string.IsNullOrWhiteSpace(bolmeKodu)) throw new IsKuraliHatasi("Bölme kodu boş olamaz.");
        if (Durum == EsyaDurumu.TeslimEdildi) throw new IsKuraliHatasi("Teslim edilmiş eşya depoya yerleştirilemez.");
        BolmeKodu = bolmeKodu;
        DepoGirisTarihi = tarih ?? DateTime.Now;
    }

    /// <summary>Eşyayı bölmesinden çıkarır; bölme boşalmış olur.</summary>
    public void BolmedenCikar()
    {
        BolmeKodu = null;
        DepoGirisTarihi = null;
    }

    /// <summary>Teslim edilmiş eşyada hata verir. Teslim penceresi açılmadan önce de aynı kural sorulur.</summary>
    public void TekrarTeslimiEngelle()
    {
        if (Durum == EsyaDurumu.TeslimEdildi)
            throw new IsKuraliHatasi("Bu eşya daha önce teslim edilmiştir. İkinci kez teslim edilemez.");
    }

    /// <summary>
    /// Düzenleme ekranından gelen bilgileri bu eşyaya aktarır.
    /// Dikkat: Durum, teslim bilgileri, numara ve bölme BİLEREK kopyalanmaz. Bu yüzden
    /// teslim edilmiş bir eşya düzenlenerek tekrar "bekliyor" durumuna getirilemez.
    /// </summary>
    public void TanitimBilgileriniGuncelle(KayipEsya yeniBilgiler)
    {
        ArgumentNullException.ThrowIfNull(yeniBilgiler);

        if (Durum == EsyaDurumu.TeslimEdildi && yeniBilgiler.BulunmaTarihi > TeslimTarihi)
            throw new IsKuraliHatasi("Bulunma tarihi, teslim tarihinden sonra olamaz.", nameof(BulunmaTarihi));

        Ad = yeniBilgiler.Ad;
        BulunmaTarihi = yeniBilgiler.BulunmaTarihi;
        Kategori = yeniBilgiler.Kategori;
        Marka = yeniBilgiler.Marka;
        Model = yeniBilgiler.Model;
        Renk = yeniBilgiler.Renk;
        SeriNo = yeniBilgiler.SeriNo;
        Konum = yeniBilgiler.Konum;
        BulanKisi = yeniBilgiler.BulanKisi;
        BulanTelefon = yeniBilgiler.BulanTelefon;
        FizikselDurum = yeniBilgiler.FizikselDurum;
        AyirtEdiciOzellikler = yeniBilgiler.AyirtEdiciOzellikler;
        Aciklama = yeniBilgiler.Aciklama;
        Fotograf = yeniBilgiler.Fotograf;
    }

    /// <summary>
    /// Eşya kaç gündür bekliyor? Teslim edildiyse bulunma ile teslim arasındaki gün sayısını verir.
    /// </summary>
    public int BeklemeGunu => ((TeslimTarihi ?? DateTime.Now).Date - BulunmaTarihi.Date).Days;

    /// <summary>Boş yazıyı null'a çevirir, dolu yazının kenar boşluklarını temizler.</summary>
    private static string? BosIseNull(string? metin) =>
        string.IsNullOrWhiteSpace(metin) ? null : metin.Trim();
}
