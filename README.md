# BULBİ - Kayıp Eşya Yönetim Sistemi

Nesne Yönelimli Programlama dersi dönem projesi  
**Grup G06 - Esra Öztürk** · Konu: *Kayıp Eşya ve Teslim Takibi* (bireysel proje)

![Ana sayfa](docs/ekranlar/ana-sayfa.png)

<details>
<summary>Diğer ekranlar</summary>

![Kayıp bildir](docs/ekranlar/kayip-bildir.png)
![Olası eşleşmeler](docs/ekranlar/eslesme.png)
![Depo](docs/ekranlar/depo.png)
![Raporlar](docs/ekranlar/raporlar.png)
![Koyu tema](docs/ekranlar/ana-sayfa-koyu.png)

</details>

## Projenin amacı

Üniversite yerleşkesinde bulunan eşyalar danışma ve güvenlik birimine bırakılır. BULBİ bu eşyaları kaydeder,
hangi dolapta durduğunu gösterir, kayıp bildirimi yapan kişilerle eşleştirir ve **doğru kişiye bir kez** teslim edilmesini sağlar.

Programı iki kişi türü kullanır:

| Kullanıcı | Yapabildikleri |
|---|---|
| **Görevli** | Eşya kaydeder, arar, bölmeye yerleştirir, teslim eder, rapor alır |
| **Yönetici** | Görevlinin yaptıklarına ek olarak eşya siler ve geri yükler; kategori, konum, dolap ve kurum ayarlarını değiştirir |

## Üç temel iş kuralı

| Kural | Örnek |
|---|---|
| **1.** Teslim edilen eşya ikinci kez teslim edilemez, durumu dışarıdan değiştirilemez | "Siyah cüzdan" Ahmet Yılmaz'a verildi. Tekrar *Teslim Et* denirse: **"Bu eşya daha önce teslim edilmiştir."** |
| **2.** Değerli eşyada Öğrenci No veya T.C. Kimlik No zorunlu, standart eşyada yalnızca ad soyad yeterli | "iPhone 13" numarasız verilmez, "Mavi şemsiye" ad soyadla verilir |
| **3.** Eşya adı ve bulunduğu yer boş olamaz, bulunma tarihi bugünden ileri olamaz | Tarih olarak yarın seçilip *Kaydet* denirse kayıt açılmaz, uyarı çıkar |

## Kullanılan teknolojiler

| Teknoloji | Sürüm | Ne için |
|---|---|---|
| C# / .NET | .NET 10 (SDK 10.0.4xx) | Programlama dili ve çalışma ortamı |
| Windows Forms | `net10.0-windows` | Ekranlar |
| SQL Server | 2019 ve sonrası için yazıldı | Kalıcı veri (ayar dosyası doldurulunca) |
| Microsoft.Data.SqlClient | 8.0.0 | SQL Server bağlantısı |
| ClosedXML | 0.105.1 | Excel raporu |
| PDFsharp-MigraDoc | 6.2.4 | PDF tutanak ve rapor |
| FlashCap | 1.14.0 | Kameradan fotoğraf çekme |
| xUnit | 2.9.3 | Birim testleri |

## Kurulum

1. **Visual Studio** kurulu olmalı, kurulumda **".NET masaüstü geliştirme"** iş yükü seçilmeli.
   .NET 10 projelerini açmak için **Visual Studio 2026** gerekir; 2022 sürümü .NET 10'u resmî olarak desteklemez.
2. Projeyi indirin ve klasördeki **`Bulbi.sln`** dosyasını açın.
3. NuGet paketleri ilk derlemede kendiliğinden iner. İnmezse: *Solution Explorer → Bulbi.sln'e sağ tık → Restore NuGet Packages*.
4. **Bulbi.UI** projesine sağ tıklayıp **Set as Startup Project** deyin.
5. **F5** ile çalıştırın.

Komut satırından da çalıştırılabilir:

```bash
dotnet run --project Bulbi.UI
```

### Giriş bilgileri

| Hesap | Kullanıcı adı | Şifre |
|---|---|---|
| Yönetici | `admin` | `Bulbi123!` |
| Görevli | `gorevli` | `Gorevli123!` |

Kişiler, telefonlar ve kimlik numaraları **uydurmadır**. Gerçek kullanımdan önce iki şifre de *Ayarlar → Güvenlik* bölümünden değiştirilmelidir.

## Veriler nerede duruyor?

Program iki biçimde çalışır. SQL Server'a bağlıyken ekranın sol altında "SQL modu" yazar. *Ayarlar → Hakkında* bölümündeki "Veri" satırı da hangisinin çalıştığını gösterir.

| | Demo modu | SQL Server modu |
|---|---|---|
| Ne zaman? | `appsettings.json` yoksa ya da `Sunucu` boşsa | `appsettings.json` doluysa |
| Veri nerede? | Bellekteki `static List<KayipEsya>` listesinde | Sunucudaki veritabanında |
| Program kapanınca | Kayıtlar silinir, açılışta 36 örnek eşya yeniden yüklenir | Kayıtlar kalır |

### Ayar dosyasını doldurma

1. `Bulbi.UI` klasöründeki `appsettings.example.json` dosyasını kopyalayın, kopyanın adını **`appsettings.json`** yapın.
2. Derste verilen bilgileri yazın:

```json
{
  "Veritabani": {
    "Sunucu": "SUNUCU-ADRESI",
    "VeritabaniAdi": "VERITABANI-ADI",
    "WindowsKimligi": false,
    "KullaniciAdi": "KULLANICI",
    "Sifre": "SIFRE",
    "SertifikayaGuven": false
  }
}
```

3. SQL Server Management Studio'da **boş** veritabanını seçip sırayla `database/01_tablolar.sql` ve `database/02_ornek_veri.sql` betiklerini çalıştırın.
4. Programı yeniden başlatın.

`appsettings.json` dosyası `.gitignore` içindedir, GitHub'a gitmez. Ayrıntılar: [SQL_SERVER_GECIS.md](SQL_SERVER_GECIS.md)

## Kısa kullanım tarifi

1. **Eşya Ekle** (Ctrl+N): STANDART ya da DEĞERLİ kartını seçin, ad ve bulunduğu yeri yazın, isterseniz fotoğraf ve bölme seçip kaydedin.
2. **Kayıp Bildir**: Eşyasını arayan kişinin bilgilerini girin. Benzer bir eşya varsa program haber verir.
3. **Eşleşmeler**: İki kaydı yan yana karşılaştırın. Puan yalnızca yardımcıdır, teslim kararını görevli verir.
4. **Teslim Et**: Teslim alan kişinin bilgilerini yazıp onaylayın. Bölme kendiliğinden boşalır, PDF tutanak alınabilir.
5. **Raporlar**: Tarih aralığı seçip PDF veya Excel alın.

| Kısayol | Görevi | Kısayol | Görevi |
|---|---|---|---|
| Ctrl+N | Yeni eşya | Ctrl+E | Excel'e aktar |
| Ctrl+F | Ara | Ctrl+L | Ekranı kilitle |
| Ctrl+S | Kaydet | F5 | Yenile |
| Ctrl+P | Yazdır | Esc / Enter | Pencereyi kapat / onayla |

## Özellikler

- Eşya kaydı, fotoğraf (dosya, sürükle-bırak, kamera), fotoğraftan renk önerisi
- Türkçe harf ve büyük-küçük harf ayırmayan arama, filtreler, liste ve kart görünümü
- Kayıp bildirimi ve 100 puanlık açıklanabilir eşleştirme
- Dolap ve bölme yönetimi, boş bölme önerisi, eşya taşıma
- Teslim geçmişi, işlem geçmişi, geri dönüşüm kutusu
- PDF teslim tutanağı, PDF ve Excel raporu, yazdırma
- Bekleme süresi ve dolan depo uyarıları
- Açık ve koyu tema, 5 vurgu rengi, otomatik ekran kilidi, kişisel bilgilerin yıldızlanması

## Proje yapısı

```
Bulbi.sln
├── Bulbi.Entities   Sınıflar: KayipEsya, DegerliEsya, StandartEsya ... (hiçbir katmanı tanımaz)
├── Bulbi.DAL        Veri katmanı: IEsyaDeposu, SahteEsyaDeposu (bellek), Sql/SqlEsyaDeposu
├── Bulbi.BLL        İş kuralları: EsyaServisi, EslestirmeServisi, DepoServisi ...
├── Bulbi.UI         Windows Forms ekranları (başlangıç projesi)
├── Bulbi.Tests      Birim testleri
├── database         SQL betikleri
├── docs             Kapsam, şemalar, senaryolar, bilinen eksikler, kaynaklar
└── SunumGorselleri  Sunumda kullanılacak iki örnek fotoğraf
```

## Testler

```bash
dotnet test Bulbi.sln
```

6 test gerçek bir SQL Server ister ve sunucu tanımlı değilse **atlanır**. Çalıştırma yolu: [SQL_SERVER_GECIS.md](SQL_SERVER_GECIS.md)

## Belgeler

| Belge | İçerik |
|---|---|
| [TEKNIK_ACIKLAMA.md](TEKNIK_ACIKLAMA.md) | Nesne yönelimli programlama konuları projede nerede? |
| [SUNUM_VE_SORULAR.md](SUNUM_VE_SORULAR.md) | Sunum metni ve 36 soru-cevap |
| [SQL_SERVER_GECIS.md](SQL_SERVER_GECIS.md) | SQL Server'a geçiş |
| [docs/KAPSAM.md](docs/KAPSAM.md) | Yapılanlar ve kapsam dışı kalanlar |
| [docs/SINIF_VE_VERI_MODELI.md](docs/SINIF_VE_VERI_MODELI.md) | Sınıf ve tablo şemaları |
| [docs/SENARYOLAR.md](docs/SENARYOLAR.md) | Kullanım senaryoları ve sonuçları |
| [docs/BILINEN_EKSIKLER.md](docs/BILINEN_EKSIKLER.md) | Bilinen eksikler ve denenmeyenler |
| [docs/KAYNAKLAR.md](docs/KAYNAKLAR.md) | Kaynaklar ve lisanslar |
| [docs/GITHUB_ADIMLARI.md](docs/GITHUB_ADIMLARI.md) | GitHub'a yükleme adımları |

## Bağlantılar

- Proje panosu: *(GitHub Projects bağlantısı buraya yazılacak)*
- Son çalışan sürüm: *(etiket ve commit numarası buraya yazılacak)*
