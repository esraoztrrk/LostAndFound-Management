# BULBİ - Kayıp Eşya Yönetim Sistemi

Nesne Yönelimli Programlama dersi dönem projesi  
**Grup G06 - Esra Öztürk** · Konu: *Kayıp Eşya ve Teslim Takibi* (bireysel proje)

## Proje kapsamı

C# Windows Forms ve SQL kullanılarak geliştirilmiş kayıp eşya kayıt ve teslim takip otomasyonu

Bu projenin amacı, herhangi bir yerde unutulan veya kaybolan eşyaların kayıt altına alınmasını, bu eşyaların takibinin yapılmasını ve sahibine güvenli bir şekilde teslim edilmesini sağlayan bir masaüstü uygulaması geliştirmektir.

Bu masaüstü uygulaması, üniversite yerleşkesindeki danışma ve güvenlik birimi görevlileri tarafından kullanılmak üzere tasarlanmıştır. Görevli; yerleşke içinde bulunup birime getirilen eşyaları sisteme kaydeder, eşya türüne (standart veya değerli eşya) göre sınıflandırır, eşyasını arayan öğrenci/personel için listeden arama yapar ve eşya sahibine teslim edildiğinde teslim alan kişinin bilgilerini işleyerek süreci 'Teslim Edildi' durumunda tamamlar.

## İş kuralları ve somut örnekler

- **Kural:** Durumu zaten "Teslim Edildi" olan bir eşya ikinci kez teslim edilemez ve durumu dışarıdan doğrudan değiştirilemez.
- **Somut Örnek:** Kayıt numarası 104 olan siyah cüzdan, Ahmet Yılmaz'a teslim edilip durumu "Teslim Edildi" yapıldıktan sonra; aynı kayıt seçilip tekrar "Teslim Et" butonuna basılırsa sistem "Bu eşya daha önce teslim edilmiştir" uyarısı verir ve işlemi engeller.

- **Kural:** Eşyalar Standart Eşya (şemsiye, defter, su matarası vb.) ve Değerli Eşya (telefon, cüzdan, bilgisayar, kimlik kartı vb.) olarak ikiye ayrılır. Standart eşya tesliminde yalnızca teslim alan kişinin Ad-Soyad bilgisi yeterliyken; Değerli Eşya tesliminde teslim alan kişinin Öğrenci Numarası veya T.C. Kimlik Numarası girilmeden teslim işlemi tamamlanamaz.
- **Somut Örnek:** Depodaki "iPhone 13" (Değerli Eşya) teslim edilmek istendiğinde görevli sadece "Ayşe Demir" yazıp Kimlik/Öğrenci No alanını boş bırakırsa sistem kaydı reddeder. Ancak "Mavi Şemsiye" (Standart Eşya) tesliminde sadece "Ayşe Demir" yazılması teslimin tamamlanması için yeterlidir.

- **Kural:** Eşya adı ve bulunduğu yer bilgisi boş bırakılarak kayıt açılamaz; ayrıca eşyanın bulunma tarihi bugünün tarihinden ileri bir tarih olamaz.
- **Somut Örnek:** Görevli eşya adını boş bırakarak veya bulunma tarihini yarının tarihi seçerek "Kaydet" butonuna bastığında sistem kaydı veritabanına iletmeden önce reddeder ve kullanıcıya uyarı gösterir.

## Kullanacak kişiler

- Yönetici
- Görevli

## Kullanılan teknolojiler

- C#
- Windows Forms (WinForms)
- SQL (MySQL)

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

**[Proje raporu](docs/Proje_Raporu.pdf)**

**Tanıtım videosu** ([indir](docs/Proje_Tanitim.mp4?raw=true))

https://github.com/user-attachments/assets/8ce65233-c57c-4bd8-a070-7eb7ebb3fb4f

Anlatım sesi bilgisayarla üretilmiştir: Supertonic 3 (OpenRAIL-M), sherpa-onnx (Apache-2.0).

## Proje takip panosu

Projenin geliştirme sürecini ve görevlerin durumlarını aşağıdaki GitHub Projects panosu üzerinden takip edebilirsiniz.

🔗 [LostAndFound - Görev Takip Panosu](https://github.com/users/esraoztrrk/projects/2)
