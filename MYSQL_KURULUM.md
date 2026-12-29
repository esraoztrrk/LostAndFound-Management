# MySQL Kurulumu ve Bağlantı

Program MySQL'e iki yerde bağlanabilir: **kendi bilgisayarınıza** kurduğunuz MySQL'e ya da **laboratuvar sunucusuna**.
İkisinde de kod değişmez; yalnızca `appsettings.json` dosyası değişir.

> Laboratuvar sunucusunun adresi, kullanıcı adı ve şifresi bu belgeye **bilerek yazılmadı**, çünkü depo herkese açıktır.
> Bu bilgiler dersin bağlantı rehberindedir. Kampüs dışından bağlanırken üniversitenin VPN'i açık olmalıdır.

## Adımlar

1. MySQL Workbench ya da phpMyAdmin ile sunucuya bağlanın.
2. **Boş** veritabanını seçin. Kendi bilgisayarınızda veritabanı yoksa önce `database/00_veritabani.sql` betiğini çalıştırın.
3. `database/01_tablolar.sql` betiğini çalıştırın. Tablolar oluşur.
4. `database/02_ornek_veri.sql` betiğini çalıştırın. Hesaplar ve örnek kayıtlar yüklenir. Bu betik yalnızca **bir kez** çalıştırılır.
5. `Bulbi.UI/appsettings.example.json` dosyasını kopyalayın, adını `appsettings.json` yapın ve doldurun:

| Alan | Ne yazılır? |
|---|---|
| `Sunucu` | Sunucu adresi (kendi bilgisayarınız için `127.0.0.1`) |
| `Port` | Kapı numarası (değiştirilmediyse `3306`) |
| `VeritabaniAdi` | Size verilen veritabanının adı |
| `KullaniciAdi`, `Sifre` | MySQL kullanıcınız |
| `SertifikayaGuven` | Kendi bilgisayarınızda ve tanıdığınız laboratuvar sunucusunda `true` |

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
SELECT KayitNo, Ad, Durum, TeslimAlanAdSoyad, TeslimTarihi FROM Esyalar WHERE KayitNo = 'BLB-2026-0001';
```

- [ ] Numarayla teslim edildi, `Durum` `1` oldu
- [ ] İkinci teslim reddedildi, `TeslimAlanAdSoyad` değişmedi

### Otomatik SQL testleri

8 test gerçek sunucu ister. **Boş bir deneme veritabanı** açıp bağlantı metnini `BULBI_SQL` değişkenine yazın. Testler tabloları kendileri kurar, bu yüzden dolu veritabanında kullanmayın.

PowerShell:

```powershell
$env:BULBI_SQL = "Server=127.0.0.1;Port=3306;Database=DENEME_VERITABANI;User ID=KULLANICI;Password=SIFRE;UseXaTransactions=false"
dotnet test Bulbi.Tests
```

## Sık görülen hatalar

| Mesaj | Çözüm |
|---|---|
| "Veritabanı sunucusuna ulaşılamadı" | MySQL çalışıyor mu? `Sunucu` ve `Port` doğru mu? Laboratuvar sunucusu için VPN açık mı? |
| "Sunucunun güvenlik sertifikası doğrulanamadı" | Sunucuyu tanıyorsanız `SertifikayaGuven` değerini `true` yapın |
| "Veritabanı bulunamadı ya da bu kullanıcının izni yok" | `VeritabaniAdi` alanını kontrol edin |
| "Veritabanı kullanıcı adı veya şifresi kabul edilmedi" | `KullaniciAdi` ve `Sifre` alanlarını kontrol edin |
| "Veritabanında tablolar bulunamadı" | `01_tablolar.sql` çalıştırılmamış ya da yanlış veritabanı seçilmiş |
| "Veritabanında giriş hesabı yok" | `02_ornek_veri.sql` çalıştırılmamış |
