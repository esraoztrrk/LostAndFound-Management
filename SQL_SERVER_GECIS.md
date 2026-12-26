# SQL Server'a Geçiş

SQL Server kodu **hazırdır**. Okulun sunucu bilgileri gelince kod yazmak gerekmez; iki betik çalıştırılır ve bir ayar dosyası doldurulur.

> **Dürüst not:** SQL betikleri ve cümleleri Microsoft'un T-SQL çözümleyicisiyle **yazım** açısından denetlendi. Gerçek bir SQL Server üzerinde henüz **çalıştırılmadı**. Bölüm sunucusuna ilk bağlanışta aşağıdaki "Denetim listesi" uygulanmalıdır.

## Geçiş adımları

1. SQL Server Management Studio'yu (SSMS) açıp size verilen sunucuya bağlanın.
2. Size ayrılan **boş** veritabanını seçin.
3. `database/01_tablolar.sql` dosyasını açıp **Execute** deyin. Tablolar oluşur.
4. `database/02_ornek_veri.sql` dosyasını açıp **Execute** deyin. Hesaplar ve örnek kayıtlar yüklenir. Bu betik yalnızca **bir kez** çalıştırılır.
5. `Bulbi.UI/appsettings.example.json` dosyasını kopyalayın, adını `appsettings.json` yapın ve doldurun:

| Alan | Ne yazılır? |
|---|---|
| `Sunucu` | Sunucu adresi (örnek biçim: `sunucu.okul.edu.tr` ya da `sunucu,1433`) |
| `VeritabaniAdi` | Size verilen veritabanının adı |
| `WindowsKimligi` | Okul Windows hesabıyla bağlanılıyorsa `true`, yoksa `false` |
| `KullaniciAdi`, `Sifre` | `WindowsKimligi` `false` ise doldurulur |
| `SertifikayaGuven` | Sunucu kendi sertifikasını kullanıyorsa ve sunucuyu tanıyorsanız `true` |

6. Programı çalıştırın. Sol altta **"SQL modu"** yazmalıdır.

## Ne değişir, ne değişmez?

| Katman | Değişen |
|---|---|
| UI (formlar) | Hiçbir şey |
| BLL (iş kuralları) | Hiçbir şey |
| Entities | Hiçbir şey |
| DAL | `SahteEsyaDeposu` yerine `SqlEsyaDeposu` çalışır |

Nedeni: `EsyaServisi` depoyu değil, `IEsyaDeposu` sözleşmesini tanır.

## Depo değişimi nerede yapılıyor?

`Bulbi.UI/Program.cs`:

```csharp
private static Servisler ServisleriKur()
{
    BaglantiAyarlari ayarlar = BaglantiAyarlari.Oku(Path.Combine(AppContext.BaseDirectory, "appsettings.json"));
    return ayarlar.Dolu ? Servisler.SqlModu(ayarlar.BaglantiMetni()) : Servisler.DemoModu();
}
```

Ayar dosyası yoksa ya da `Sunucu` boşsa program demo modunda açılır. Bu yüzden projeyi indiren herkes sunucu olmadan da deneyebilir.

## Tablolar ve ilişkiler

| Tablo | İçeriği | İlişkisi |
|---|---|---|
| `Kategoriler`, `Konumlar` | Seçim listeleri | Bir kategorinin/konumun **birden çok** eşyası olur |
| `DepoBolmeleri` | Dolap ve bölme numaraları | Bir bölmede **en fazla bir** eşya durur |
| `Esyalar` | Değerli ve standart eşyalar | `Degerli` sütunu hangi sınıf olduğunu söyler |
| `KayipBildirimleri` | Eşyasını arayanlar | Kategori ve konuma bağlıdır |
| `ReddedilenEslesmeler` | "Aynı eşya değil" denenler | Bildirim ve eşyaya bağlıdır |
| `SilinenEsyalar` | Geri dönüşüm kutusu | Eşyaya bağlıdır |
| `IslemKayitlari`, `Bildirimler` | Geçmiş ve uyarılar | Bir eşyanın **birden çok** kaydı olur |
| `Kullanicilar` | İki hesap (şifre özeti) | |
| `KurumAyarlari` | Tek satırlık ayarlar | |

Şema: [docs/SINIF_VE_VERI_MODELI.md](docs/SINIF_VE_VERI_MODELI.md)

### Kurallar veritabanında da var

İş kuralları önce BLL'de denetlenir. Veritabanındaki kısıtlar **ikinci güvenlik kapısıdır**:

| Kısıt | Koruduğu kural |
|---|---|
| `CK_Esyalar_AdDolu` | Eşya adı boş olamaz |
| `KonumId ... NOT NULL` | Bulunduğu yer boş olamaz |
| `CK_Esyalar_DegerliKimlik` | Değerli eşya numarasız teslim edilemez |
| `CK_Esyalar_TeslimBilgisi` | Teslim edilen kayıtta tarih ve ad soyad bulunur, bölme boştur |
| `UQ_Esyalar_Bolme` | Bir bölmede iki eşya duramaz |

## `SqlEsyaDeposu` nasıl çalışır?

Dosya: `Bulbi.DAL/Sql/SqlEsyaDeposu.cs`. `SahteEsyaDeposu` ile aynı sözleşmeyi uygular:

```csharp
public class SqlEsyaDeposu : IEsyaDeposu
```

Tablodan okunan satır doğru sınıfa çevrilir:

```csharp
KayipEsya esya = o.Mantiksal("Degerli") ? new DegerliEsya(ad) : new StandartEsya(ad);
```

### Parametreli sorgu

Kullanıcının yazdığı değer SQL cümlesine **eklenmez**, ayrı gönderilir:

```csharp
_veritabani.Oku(SecSql + " AND e.Id = @Id", Cevir, Parametre("Silindi", false), Parametre("Id", id))
```

Biri eşya adına `'; DROP TABLE Esyalar; --` yazsa bile bu yalnızca bir yazı olarak kaydedilir.

### İki bilgisayar aynı anda teslim ederse?

`UPDATE` cümlesinin koşulu bunu engeller:

```sql
WHERE Id = @Id AND Silindi = 0
  AND (Durum = 0 OR TeslimTarihi = @TeslimTarihi)
```

İlk bilgisayar teslimi yazar. İkincinin cümlesi hiçbir satırı değiştirmez, program bunu görüp **"Bu eşya daha önce teslim edilmiştir"** der.

### Transaction: ya hepsi ya hiçbiri

Teslimde üç iş yapılır: eşyanın durumu değişir, bölme boşalır, geçmişe satır yazılır. Ortada ağ koparsa yarım kayıt kalmamalıdır. `Bulbi.BLL/TekIslem.cs`:

```csharp
using var kapsam = new TransactionScope(TransactionScopeOption.Required, ayar);
adimlar();         // burada hata çıkarsa aşağıdaki satıra gelinmez ve her şey geri alınır
kapsam.Complete(); // "hepsi başarılı, kaydet"
```

## Bağlantı bilgilerinin güvenliği

- `appsettings.json` `.gitignore` içindedir. GitHub'a yalnızca değerleri boş olan `appsettings.example.json` gider.
- Şifre yanlışlıkla GitHub'a giderse dosyayı silmek yetmez, çünkü eski sürümlerde kalır. **Şifre değiştirilmelidir.**
- Hata mesajlarında sunucu adı ve şifre gösterilmez.
- `Release` klasörünü birine verirken içinde `appsettings.json` olmadığını kontrol edin.

## Denetim listesi (ilk bağlanışta)

- [ ] İki betik hatasız çalıştı
- [ ] Programın sol altında "SQL modu" yazıyor
- [ ] Yeni eşya kaydedildi, program kapatılıp açılınca kayıt duruyor
- [ ] Değerli eşya numarasız teslim edilmek istendi, reddedildi. Aşağıdaki sorguda `Durum` hâlâ `0`:

```sql
SELECT KayitNo, Ad, Durum, TeslimAlanAdSoyad, TeslimTarihi FROM dbo.Esyalar WHERE KayitNo = N'BLB-2026-0001';
```

- [ ] Numarayla teslim edildi, `Durum` `1` oldu
- [ ] İkinci teslim reddedildi, `TeslimAlanAdSoyad` değişmedi

### Otomatik SQL testleri

6 test gerçek sunucu ister. **Boş bir deneme veritabanı** açıp bağlantı metnini `BULBI_SQL` değişkenine yazın. Testler tabloları kendileri kurar, bu yüzden dolu veritabanında kullanmayın.

PowerShell:

```powershell
$env:BULBI_SQL = "Server=SUNUCU;Database=DENEME_VERITABANI;Integrated Security=true;TrustServerCertificate=true"
dotnet test Bulbi.Tests
```

## Sık görülen hatalar

| Mesaj | Çözüm |
|---|---|
| "Veritabanı sunucusuna ulaşılamadı" | Okul ağına ya da VPN'e bağlı mısınız? `Sunucu` doğru mu? |
| "Veritabanı kullanıcı adı veya şifresi kabul edilmedi" | `KullaniciAdi` ve `Sifre` alanlarını kontrol edin |
| "Veritabanında tablolar bulunamadı" | `01_tablolar.sql` çalıştırılmamış ya da yanlış veritabanı seçilmiş |
| "Veritabanında giriş hesabı yok" | `02_ornek_veri.sql` çalıştırılmamış |
