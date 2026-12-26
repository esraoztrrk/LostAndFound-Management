# Teknik Açıklama

Bu belge, derste işlenen konuların projede **nerede** ve **neden** kullanıldığını gerçek kodla gösterir.
Örnekler kısaltılmıştır; tamamı yazılan dosyadadır.

## Kısa özet

| Konu | Dosya |
|---|---|
| Kapsülleme, `private set` | `Bulbi.Entities/KayipEsya.cs` |
| Soyut sınıf, kalıtım, `override` | `KayipEsya.cs`, `DegerliEsya.cs`, `StandartEsya.cs` |
| Çok biçimlilik | `KayipEsya.TeslimEt()`, `EsyaServisi.TeslimEt()` |
| Arayüz (interface), soyutlama | `Bulbi.DAL/IEsyaDeposu.cs`, `IKayitDeposu.cs` |
| Static List | `Bulbi.DAL/SahteEsyaDeposu.cs` |
| LINQ | `Bulbi.BLL/EsyaServisi.cs`, `IstatistikServisi.cs` |
| Dependency Injection | `Bulbi.UI/Yardimcilar/Servisler.cs` |
| Katmanlı mimari | Dört ayrı proje: UI, BLL, DAL, Entities |

---

## 1. Katmanlı mimari

Program dört projeye bölündü. Her birinin tek bir görevi var:

```
Bulbi.UI   (ekranlar)     "Kullanıcı ne gördü, neye bastı?"
   ↓
Bulbi.BLL  (iş kuralları)  "Buna izin var mı?"
   ↓
Bulbi.DAL  (veri)          "Nereye yazayım, nereden okuyayım?"

Bulbi.Entities (sınıflar)  Üç katman da bu sınıfları kullanır
```

**Örnek: "Teslim Et" düğmesine basılınca ne olur?**

1. **Form** kutulardaki yazıları alır, servisi çağırır (`Bulbi.UI/Formlar/FrmTeslimEt.cs`):

```csharp
if (Dene(() => _s.Esyalar.TeslimEt(_esya.Id, txtAdSoyad.Text, txtKimlik.Text, txtTelefon.Text, txtAciklama.Text, _s.GorevliMetni)))
    DialogResult = DialogResult.OK;
```

2. **Servis** eşyayı bulur, kuralları uygulatır, depoya kaydettirir (`Bulbi.BLL/EsyaServisi.cs`):

```csharp
esya.TeslimEt(adSoyad, kimlikNumarasi, telefon, aciklama, gorevli);
_esyaDeposu.Guncelle(esya);
```

3. **Depo** kaydı saklar (`Bulbi.DAL`).
4. Sonuç forma döner: başarılıysa pencere kapanır ve liste yenilenir, hata varsa mesaj gösterilir.

**Neden böyle?** Formda SQL cümlesi ve iş kuralı yoktur. Kural değişirse yalnızca BLL, veritabanı değişirse yalnızca DAL değişir.

### BLL (iş katmanı)

"Yapılabilir mi?" sorusunun cevabı buradadır. Örnek: dolu bölmeye ikinci eşya konamaz, görevli eşya silemez.

```csharp
public void EsyaSil(int id)
{
    _oturum.YoneticiOlmali("Eşya silmek");
    KayipEsya esya = Getir(id);
    if (esya.Durum == EsyaDurumu.TeslimEdildi)
        throw new IsKuraliHatasi("Teslim edilmiş eşyanın kaydı silinemez. Teslim geçmişi korunmalıdır.");
    ...
```

### DAL (veri katmanı)

Yalnızca saklar ve okur. "Değerli mi, numara girilmiş mi?" gibi sorular sormaz.

---

## 2. Kapsülleme (encapsulation) ve `private set`

**Tanım:** Nesnenin bilgisini dışarıya kapatıp yalnızca denetimli yollarla değiştirilmesine izin vermek.

**Dosya:** `Bulbi.Entities/KayipEsya.cs`

```csharp
public EsyaDurumu Durum { get; private set; } = EsyaDurumu.Bulundu;
```

- `get` → herkes **okuyabilir**.
- `private set` → yalnızca `KayipEsya` sınıfının kendisi **değiştirebilir**.

Formda `esya.Durum = EsyaDurumu.TeslimEdildi;` yazılırsa program **derlenmez**. Durumu değiştiren tek yer `TeslimEt()` metodudur ve o da önce bütün kuralları denetler.

Kapsüllemenin ikinci örneği eşya adıdır. Boş ad hangi ekrandan gelirse gelsin kabul edilmez:

```csharp
public string Ad
{
    get => _ad;
    set
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new IsKuraliHatasi("Eşya adı boş bırakılamaz.", nameof(Ad));
        _ad = value.Trim();
    }
}
```

**İlgili test:** `T10_DurumSetteri_PrivateOlmali`

---

## 3. Soyut sınıf (abstract class)

**Tanım:** Kendisinden nesne üretilemeyen, alt sınıflara ortak bilgi ve kural veren sınıf.

**Dosya:** `Bulbi.Entities/KayipEsya.cs`

```csharp
public abstract class KayipEsya
{
    public abstract string TurAdi { get; }
    public abstract bool KimlikNoZorunlu { get; }
    protected abstract void TeslimDogrula(string? kimlikNumarasi);
}
```

**Neden?** Gerçek hayatta "yalnızca eşya" diye bir şey yoktur; eşya ya değerlidir ya standarttır. `new KayipEsya()` yazmak anlamsız olurdu, `abstract` bunu yasaklar.
Ayrıca `TeslimDogrula` metodunun gövdesi yoktur: her alt sınıf kendi kuralını yazmak **zorundadır**, unutursa program derlenmez.

---

## 4. Kalıtım (inheritance)

**Tanım:** Bir sınıfın başka bir sınıfın bilgilerini ve davranışlarını devralması.

**Dosyalar:** `DegerliEsya.cs`, `StandartEsya.cs`

```csharp
public class DegerliEsya : KayipEsya
{
    public DegerliEsya(string ad) : base(ad) { }
```

`: KayipEsya` sayesinde ad, renk, konum, tarih, fotoğraf gibi ortak bilgiler bir kez yazıldı. `: base(ad)` adı ana sınıfın kurucusuna gönderir, boş ad denetimi orada yapılır.

**Hangi iş kuralı bunu gerektirdi?** *Kural 2*: Değerli eşyada numara zorunlu, standart eşyada değil. İki tür her şeyde aynı, yalnızca **teslim kuralında** farklıdır. Ortak kısım ana sınıfta, farklı kısım alt sınıflardadır.

---

## 5. `override`

**Tanım:** Ana sınıfın bıraktığı metodun, alt sınıfta yeniden yazılması.

```csharp
// DegerliEsya.cs
protected override void TeslimDogrula(string? kimlikNumarasi)
{
    if (string.IsNullOrWhiteSpace(kimlikNumarasi))
        throw new IsKuraliHatasi("Değerli eşya tesliminde Öğrenci No veya T.C. Kimlik No zorunludur.", nameof(TeslimAlanKimlikNo));
}
```

`StandartEsya` içinde aynı metodun gövdesi bilerek kuralsızdır, çünkü standart eşyada ad soyad yeterlidir ve o denetim zaten ana sınıfta yapılır.

---

## 6. Çok biçimlilik (polymorphism)

**Tanım:** Aynı komutun, nesnenin gerçek türüne göre farklı çalışması.

**Dosya:** `Bulbi.Entities/KayipEsya.cs`, `TeslimEt()` metodu

```csharp
TekrarTeslimiEngelle();          // 1) daha önce verildi mi?
...
TeslimDogrula(kimlikNumarasi);   // 3) DegerliEsya ise onun, StandartEsya ise onun metodu çalışır
```

Servis eşyanın türünü sormaz:

```csharp
KayipEsya esya = Getir(id);                 // değerli de olabilir, standart da
esya.TeslimEt(adSoyad, kimlikNumarasi, ...); // doğru kural kendiliğinden çalışır
```

**Faydası:** Yarın "Yiyecek" diye üçüncü bir tür gelirse yalnızca yeni bir sınıf yazılır; `EsyaServisi.TeslimEt()` değişmez.

**İlgili test:** `T16_OrtakReferansUzerinden_CokBicimlilikCalisir`

---

## 7. Arayüz (interface) ve soyutlama (abstraction)

**Tanım:** Arayüz bir sözleşmedir: **ne** yapılacağını söyler, **nasıl** yapılacağını söylemez.

**Dosya:** `Bulbi.DAL/IEsyaDeposu.cs`

```csharp
public interface IEsyaDeposu
{
    void Ekle(KayipEsya esya);
    void Guncelle(KayipEsya esya);
    void Sil(int id);
    KayipEsya? IdIleGetir(int id);
    List<KayipEsya> TumunuGetir();
}
```

Bu sözleşmeyi iki sınıf uygular:

| Sınıf | Veriyi nerede tutar? |
|---|---|
| `SahteEsyaDeposu` | Bellekteki `static List` |
| `SqlEsyaDeposu` | SQL Server'daki `Esyalar` tablosu |

`EsyaServisi` hangisinin çalıştığını bilmez. Soyutlama budur: gereksiz ayrıntıyı gizlemek.

**Soyut sınıf ile arayüz farkı:** Soyut sınıf "**-dır**" ilişkisidir (değerli eşya bir kayıp eşya*dır*) ve hazır kod taşıyabilir. Arayüz "**-yapabilir**" ilişkisidir (bu sınıf eşya saklaya*bilir*).

### Generic arayüz

Kategori, konum, bildirim gibi kayıtlar için aynı beş metodu tekrar yazmamak üzere `IKayitDeposu<T>` kullanıldı (`Bulbi.DAL/IKayitDeposu.cs`):

```csharp
public interface IKayitDeposu<T> where T : class, IKayit
```

`T` yerine `Kategori`, `Konum`, `DepoBolmesi` gibi türler gelir. `where` satırı "T, `Id` bilgisi olan bir kayıt olmalı" der.

---

## 8. Static List

**Dosya:** `Bulbi.DAL/SahteEsyaDeposu.cs`

```csharp
private static readonly List<KayipEsya> _esyalar = new();
```

| Kelime | Anlamı |
|---|---|
| `private` | Dışarıdan kimse listeye doğrudan ulaşamaz |
| `static` | Programda bu listeden tek bir tane vardır, bütün ekranlar aynı veriyi görür |
| `readonly` | Listenin yerine başka liste konamaz (içine eşya eklenebilir) |

`TumunuGetir()` listenin kendisini değil **kopyasını** verir (`_esyalar.ToList()`). Yoksa dışarıdan biri `Clear()` yazıp bütün kayıtları silebilirdi.

Program kapanınca bellek boşalır, bu yüzden demo modunda kayıtlar kalıcı değildir.

---

## 9. LINQ

**Tanım:** Listelerde arama, süzme, sıralama ve sayma işlemlerini kısa yazma yöntemi.

**Süzme ve sıralama** (`Bulbi.BLL/EsyaServisi.cs`):

```csharp
if (f.Baslangic != null) sonuc = sonuc.Where(e => e.BulunmaTarihi.Date >= f.Baslangic.Value.Date);
...
return sonuc.OrderByDescending(e => e.BulunmaTarihi).ThenByDescending(e => e.Id).ToList();
```

**Sayma** (`Bulbi.BLL/IstatistikServisi.cs`):

```csharp
hepsi.Count(e => e is DegerliEsya && e.BulunmaTarihi <= an)
```

| Metot | Görevi |
|---|---|
| `Where` | Koşula uyanları seçer |
| `Select` | Her elemanı başka bir şeye çevirir |
| `OrderBy` / `OrderByDescending` | Sıralar |
| `GroupBy` | Gruplar (kategori dağılımı) |
| `Any` / `All` / `Count` | Var mı / hepsi mi / kaç tane |
| `FirstOrDefault` | İlkini verir, yoksa `null` |

`e => ...` yazımı **lambda** ifadesidir: "e adlı eşya için şunu yap" demektir.

---

## 10. Dependency Injection (bağımlılığı dışarıdan verme)

**Tanım:** Bir sınıfın ihtiyaç duyduğu nesneyi kendisinin üretmemesi, kurucusundan hazır alması.

**Dosya:** `Bulbi.BLL/DepoServisi.cs`

```csharp
public DepoServisi(IEsyaDeposu esyaDeposu, IKayitDeposu<DepoBolmesi> bolmeDeposu, IslemServisi islemler, OturumServisi oturum)
{
    _esyaDeposu = esyaDeposu;
    ...
}
```

Sınıfın içinde `new SahteEsyaDeposu()` **yazmaz**. Hangi deponun verileceğine tek bir yer karar verir: `Bulbi.UI/Yardimcilar/Servisler.cs`

```csharp
public static Servisler DemoModu()  { IEsyaDeposu esyalar = new SahteEsyaDeposu(); ... }
public static Servisler SqlModu(string baglantiMetni) { var esyalar = new SqlEsyaDeposu(veritabani); ... }
```

Seçimi `Program.cs` yapar:

```csharp
return ayarlar.Dolu ? Servisler.SqlModu(ayarlar.BaglantiMetni()) : Servisler.DemoModu();
```

**Faydası:** Veritabanına geçerken servisler ve ekranlar değişmez; testler de veritabanı olmadan çalışır.
Hazır bir DI kütüphanesi kullanılmadı, bağlantılar anlaşılsın diye elle yazıldı.

---

## 11. Sınıflar arası ilişkiler

| İlişki | Örnek |
|---|---|
| Kalıtım | `DegerliEsya` → `KayipEsya` |
| Arayüz uygulama | `SqlEsyaDeposu` → `IEsyaDeposu` |
| Bire-çok | Bir kategorinin birden çok eşyası, bir eşyanın birden çok işlem kaydı olur |
| Sahip olma | `SilinenEsya` içinde bir `KayipEsya` vardır |

Şemalar: [docs/SINIF_VE_VERI_MODELI.md](docs/SINIF_VE_VERI_MODELI.md)

---

## 12. Hata yönetimi

İki ayrı hata sınıfı vardır (`Bulbi.Entities`):

- `IsKuraliHatasi`: Kullanıcı eksik ya da yanlış bilgi girdi. Mesaj ilgili kutunun yanında gösterilir.
- `VeritabaniHatasi`: Sunucuya ulaşılamadı. Mesajda sunucu adı ve şifre **yer almaz**.

Formlardaki `Dene(...)` metodu yalnızca bu iki hatayı yakalar. Beklenmeyen bir hata çıkarsa `Program.cs` onu `hatalar.txt` dosyasına yazar ve kullanıcıya bilgi verir.

---

## 13. Olay (event)

`Bulbi.BLL/IslemServisi.cs`:

```csharp
public event Action? VeriDegisti;
```

Yeni eşya kaydedilince servis "veri değişti" der, açık olan ekran bunu duyup sayıları yeniler. Servis ekranı tanımaz; sadece haber verir. Böylece BLL, UI katmanına bağımlı olmaz.

---

## 14. Güvenlik

| Konu | Nasıl yapıldı? | Dosya |
|---|---|---|
| Şifre | Düz yazı saklanmaz; PBKDF2 ile özeti saklanır | `OturumServisi.cs` |
| Hatalı giriş | 5 denemeden sonra 30 saniye bekletilir | `OturumServisi.cs` |
| SQL injection | Değerler cümleye eklenmez, parametre olarak gönderilir | `SqlVeritabani.cs` |
| Yetki | Yönetici işleri iş katmanında denetlenir, düğmeyi gizlemekle yetinilmez | `YoneticiOlmali()` |
| Kişisel bilgi | Kimlik ve telefon listelerde yıldızlı görünür, işlem geçmişine yazılmaz | `MetinYardimcisi.cs`, `EsyaServisi.cs` |
| Bağlantı bilgisi | Kodda yoktur, GitHub'a gitmeyen `appsettings.json` dosyasındadır | `BaglantiAyarlari.cs` |

---

## 15. Eşleştirme puanı

Yapay zekâ servisi kullanılmaz; kurallar `Bulbi.BLL/EslestirmeServisi.cs` dosyasındadır.

| Ölçüt | En çok puan | Ölçüt | En çok puan |
|---|---|---|---|
| Kategori | 20 | Konum | 15 |
| Marka | 15 | Tarih | 10 |
| Model | 15 | Açıklama | 10 |
| Renk | 15 | **Toplam** | **100** |

- Bir tarafta bilgi yoksa o ölçüt 0 puan alır. İki boş bilgi "aynı" sayılmaz.
- Lacivert ile mavi gibi yakın renkler kısmi puan alır.
- Eşya, kaybolduğu söylenen günden **önce** bulunmuşsa puan 49'u geçemez.
- 50 puan ve üstü görevliye bildirilir. Program kendi başına teslim **yapmaz**.
