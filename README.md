# BULBİ - Kayıp Eşya Yönetim Sistemi

Nesne Yönelimli Programlama dersi dönem projesi  
**Grup G06 - Esra Öztürk** · Konu: *Kayıp Eşya ve Teslim Takibi* (bireysel proje)

Üniversite yerleşkesinde bulunan eşyalar danışma ve güvenlik birimine bırakılır. BULBİ bu eşyaları kaydeder,
hangi dolapta durduğunu gösterir, kayıp bildirimi yapan kişilerle eşleştirir ve **doğru kişiye bir kez** teslim edilmesini sağlar.

C#, .NET 10, Windows Forms ve MySQL ile katmanlı mimaride geliştirilmiştir.

## Kurulum

### 1. Veritabanı

MySQL 8.0.16 veya daha yeni bir sürüm gerekir. MySQL Workbench ya da phpMyAdmin'de betikleri sırayla çalıştırın:

1. `database/00_veritabani.sql`: veritabanını oluşturur. Size hazır, boş bir veritabanı verildiyse bu adımı atlayıp o veritabanını seçin.
2. `database/01_tablolar.sql`: tabloları oluşturur.
3. `database/02_ornek_veri.sql`: hesapları ve örnek kayıtları yükler. Yalnızca bir kez çalıştırılır.

### 2. Bağlantı ayarı

`Bulbi.UI` klasöründeki `appsettings.example.json` dosyasını kopyalayın, kopyanın adını `appsettings.json` yapın ve kendi bilgilerinizi yazın:

```json
{
  "Veritabani": {
    "Sunucu": "SUNUCU-ADRESI",
    "Port": 3306,
    "VeritabaniAdi": "VERITABANI-ADI",
    "KullaniciAdi": "KULLANICI",
    "Sifre": "SIFRE",
    "SertifikayaGuven": false
  }
}
```

Sunucuyu tanıyorsanız (kendi bilgisayarınız ya da dersin sunucusu) `SertifikayaGuven` değerini `true` yapın. `appsettings.json` GitHub'a gönderilmez.
Bu dosya yoksa program veritabanı olmadan, örnek kayıtlarla açılır; kapatılınca yapılan değişiklikler silinir.

### 3. Programı çalıştırma

1. Visual Studio 2026'yı **".NET masaüstü geliştirme"** iş yüküyle kurun.
2. `Bulbi.sln` dosyasını açın. Gerekli paketler ilk derlemede kendiliğinden iner.
3. **Bulbi.UI** projesine sağ tıklayıp **Set as Startup Project** deyin.
4. **F5** ile çalıştırın. MySQL'e bağlandığında ekranın sol altında "SQL modu" yazar.

## Kullanım

| Hesap | Kullanıcı adı | Yapabildikleri |
|---|---|---|
| Görevli | `gorevli` | Eşya kaydeder, arar, bölmeye yerleştirir, teslim eder, rapor alır |
| Yönetici | `admin` | Bunlara ek olarak eşya siler ve geri yükler; kategori, konum, dolap ve kurum ayarlarını değiştirir |

Depo herkese açık olduğu için şifreler burada yazmaz, proje sahibinden istenir.

1. **Eşya Ekle:** STANDART ya da DEĞERLİ kartını seçin, eşyanın adını ve bulunduğu yeri yazıp kaydedin.
2. **Kayıp Bildir:** Eşyasını arayan kişinin bilgilerini girin. Benzer bir eşya varsa program haber verir.
3. **Eşleşmeler:** İki kaydı yan yana karşılaştırın. Teslim kararını görevli verir.
4. **Teslim Et:** Teslim alan kişinin bilgilerini yazıp onaylayın. Değerli eşyada Öğrenci No veya T.C. Kimlik No zorunludur.
5. **Raporlar:** Tarih aralığı seçip PDF veya Excel alın.

Programdaki kişiler, telefonlar ve kimlik numaraları uydurmadır.

## Rapor ve video

- [Proje raporu](docs/Proje_Raporu.pdf)
- [Tanıtım videosu](docs/Proje_Tanitim.mp4) (anlatım sesi bilgisayarla üretilmiştir: Supertonic 3, OpenRAIL-M; sherpa-onnx, Apache-2.0)
