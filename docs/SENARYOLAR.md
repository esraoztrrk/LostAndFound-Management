# Kullanım Senaryoları ve Sonuçları

**Birinci deneme:** 25.12.2026, demo modu (veriler program belleğinde). Program, Mac üzerinde Windows uygulamalarını çalıştıran Wine ortamında açıldı ve düğmelerine basılarak denendi.  
**İkinci deneme:** 29.12.2026, Windows 10 ve aynı bilgisayardaki MySQL 8.4.13.

> **Sonuçlar nasıl alındı?**
>
> - "Gerçekleşen sonuç" satırları birinci denemeden. Wine, şifre doğrulamadaki PBKDF2 işlevini desteklemediği için o ekran
>   denemeleri bu işlevin eş değeriyle değiştirildiği bir kopyada yapıldı.
> - "MySQL sonucu" satırları ikinci denemeden. Senaryolar programın iş katmanı (`Bulbi.BLL`) çağrılarak bir deneme veritabanında
>   çalıştırıldı, her işlemden sonra tablolar sorgulanarak denetlendi.
> - Kayıp bildirimi, değerli eşya kaydı, eşleşme, numarasız teslimin reddi, teslim ve ikinci teslimin reddi 29.12.2026'da programın
>   kendi pencerelerinde de denendi (tıklamalar ve yazılar pencerelere bir betikle gönderildi).
> - Laboratuvar sunucusunda (MySQL 8.0.46) 30.12.2026'da program açılarak denendi: eşya kaydı, numarasız teslimin reddi, değerli eşya
>   teslimi ve ikinci teslimin reddi beklendiği gibi çalıştı. Dokuz senaryonun tamamı orada tekrarlanmadı.

## Özet

| No | Senaryo | Tür | Demo modu | MySQL |
|---|---|---|---|---|
| 1 | Değerli eşya kaydedilir ve eşleşme bulunur | Başarılı | Geçti | Geçti |
| 2 | Değerli eşya numarasız teslim edilmek istenir | Reddedilen | Geçti | Geçti |
| 3 | Değerli eşya numarayla teslim edilir | Başarılı | Geçti | Geçti |
| 4 | Teslim edilen eşya ikinci kez teslim edilmek istenir | Reddedilen | Geçti | Geçti |
| 5 | Standart eşya yalnızca ad soyadla teslim edilir | Başarılı | Geçti | Geçti |
| 6 | Eşya adı boş bırakılır | Reddedilen | Geçti | Geçti |
| 7 | Bulunma tarihi olarak yarın seçilir | Reddedilen | Geçti | Geçti |
| 8 | Görevli, yönetici işini yapmak ister | Reddedilen | Geçti | Geçti |
| 9 | Eşya silinir ve geri yüklenir | Başarılı | Geçti | Geçti |

---

## Senaryo 1: Değerli eşya kaydedilir ve eşleşme bulunur

| | |
|---|---|
| **Başlangıç verisi** | 36 örnek eşya (24 bekleyen, 12 teslim edilmiş), 6 açık kayıp bildirimi |
| **Adımlar** | 1. *Kayıp Bildir*: Ece Yıldız, JBL kulaklık, Elektronik, Siyah, JBL, Tune 510, Yemekhane → Kaydet<br>2. *Eşya Ekle*: DEĞERLİ EŞYA, aynı bilgiler, `siyah-kulaklik.jpg` fotoğrafı, D04 bölmesi → Kaydet |
| **Beklenen sonuç** | Eşya kaydedilir, toplam 37 olur, olası eşleşme haber verilir |
| **Gerçekleşen sonuç** | BLB-2026-0037 numarasıyla kaydedildi. Toplam 37, bekleyen 25, değerli 20 oldu. Fotoğraftan "Siyah" rengi önerildi. **%97** benzerlikle eşleşme bulundu |
| **MySQL sonucu** | BLB-2026-0037 numarasıyla D04 bölmesine kaydedildi, `Esyalar` 36'dan 37 satıra çıktı, %97 eşleşme bulundu |

## Senaryo 2: Değerli eşya numarasız teslim edilmek istenir (Kural 2)

| | |
|---|---|
| **Başlangıç verisi** | BLB-2026-0037 JBL kulaklık, durumu "Bulundu" |
| **Adımlar** | *Teslim İşlemine Geç* → ad soyad: Ece Yıldız, numara boş → Teslim Et |
| **Beklenen sonuç** | Teslim reddedilir, eşya "Bulundu" kalır |
| **Gerçekleşen sonuç** | "Değerli eşya tesliminde Öğrenci No veya T.C. Kimlik No zorunludur." uyarısı numara kutusunun altında çıktı, teslim yapılmadı |
| **Ret sonrası veri** | Durum, teslim alan, tarih ve bölme değişmedi (birim testi: `T09_BasarisizTeslim_HicbirBilgiyiDegistirmez`) |
| **MySQL sonucu** | Aynı uyarıyla reddedildi, satırın hiçbir değeri değişmedi |

## Senaryo 3: Değerli eşya numarayla teslim edilir

| | |
|---|---|
| **Başlangıç verisi** | BLB-2026-0037, durumu "Bulundu", bölmesi D04 |
| **Adımlar** | Numara: 20231045 → Teslim Et → *Evet, Teslim Et* → *Tutanağı Aç* → *PDF Kaydet* |
| **Beklenen sonuç** | Durum "Teslim Edildi" olur, bölme boşalır, tutanak oluşur |
| **Gerçekleşen sonuç** | Durum "Teslim Edildi" oldu, eşya detayında bölme "Teslim edildi, depoda değil" yazdı. Tek sayfalık PDF kaydedildi, numara belgede `20****45` biçiminde yıldızlı |
| **MySQL sonucu** | `Durum` 1 oldu, `BolmeId` boşaldı, PDF tutanak oluştu, numara `20****45` biçiminde yıldızlı |

## Senaryo 4: Teslim edilen eşya ikinci kez teslim edilmek istenir (Kural 1)

| | |
|---|---|
| **Başlangıç verisi** | BLB-2026-0037, durumu "Teslim Edildi", teslim alan Ece Yıldız |
| **Adımlar** | Eşyalar listesinde aynı satırın *Teslim Et* düğmesine basılır |
| **Beklenen sonuç** | Uyarı verilir, teslim penceresi açılmaz |
| **Gerçekleşen sonuç** | "Bu eşya daha önce teslim edilmiştir. İkinci kez teslim edilemez." uyarısı çıktı, pencere açılmadı |
| **Ret sonrası veri** | Teslim alan kişi ve durum değişmedi (birim testi: `Kural1_SiyahCuzdan_AhmetYilmazaTeslimEdildiktenSonra_TekrarTeslimEdilemez`) |
| **MySQL sonucu** | Aynı uyarıyla reddedildi, teslim alan kişi ve tarih değişmedi |

## Senaryo 5: Standart eşya yalnızca ad soyadla teslim edilir (Kural 2)

| | |
|---|---|
| **Başlangıç verisi** | Yeni kaydedilen "Kalem kutusu", STANDART EŞYA, Otopark |
| **Adımlar** | *Teslim Et* → ad soyad: Ali Demir → onayla |
| **Beklenen sonuç** | Numara istenmeden teslim edilir |
| **Gerçekleşen sonuç** | Teslim penceresinde numara kutusu görünmedi, eşya teslim edildi, durum "Teslim Edildi" oldu |
| **MySQL sonucu** | BLB-2026-0038, Ali Demir'e numara istenmeden teslim edildi |

## Senaryo 6: Eşya adı boş bırakılır (Kural 3)

| | |
|---|---|
| **Başlangıç verisi** | 37 eşya |
| **Adımlar** | *Yeni Eşya* → hiçbir şey yazmadan Ctrl+S |
| **Beklenen sonuç** | Kayıt açılmaz |
| **Gerçekleşen sonuç** | Ad kutusu kırmızı oldu, "Eşya adı boş bırakılamaz." yazdı, pencere açık kaldı |
| **Ret sonrası veri** | Depoya kayıt gitmedi. Boş bulunduğu yer de aynı biçimde reddediliyor (birim testleri: `Kural3_AdBosVeyaTarihYarin_DepoyaIletilmedenReddedilir`, `Kural3_BulunduguYerBossa_KayitAcilmaz`) |
| **MySQL sonucu** | "Eşya adı boş bırakılamaz." ve "Bulunduğu yer boş bırakılamaz." ile reddedildi, satır sayısı 38'de kaldı |

## Senaryo 7: Bulunma tarihi olarak yarın seçilir (Kural 3)

| | |
|---|---|
| **Başlangıç verisi** | Ad: Kalem kutusu, yer: Otopark, bugün 25.12.2026 |
| **Adımlar** | Takvimden 26 Aralık 2026 seçilir → Kaydet |
| **Beklenen sonuç** | Kayıt açılmaz |
| **Gerçekleşen sonuç** | "Bulunma tarihi bugünden ileri bir tarih olamaz." uyarısı çıktı. Tarih bugüne alınınca kayıt açıldı |
| **MySQL sonucu** | Aynı uyarıyla reddedildi, satır sayısı 38'de kaldı |

## Senaryo 8: Görevli, yönetici işini yapmak ister

| | |
|---|---|
| **Başlangıç verisi** | `gorevli` hesabıyla giriş yapılmış |
| **Adımlar** | Eşya detayı açılır; *Ayarlar → Yönetim* bölümüne girilir |
| **Beklenen sonuç** | Silme ve tanım değiştirme yapılamaz |
| **Gerçekleşen sonuç** | Eşya detayında *Sil* düğmesi yok. Kategori, konum ve dolap düğmeleri pasif, "Bu bölümdeki bilgileri yalnızca Yönetici hesabı değiştirebilir." yazıyor. İş katmanı da ayrıca engelliyor (birim testi: `Gorevli_KaydedipTeslimEdebilir_AmaSilemezVeAyarDegistiremez`) |
| **MySQL sonucu** | Silme ve ayar değiştirme iş katmanında reddedildi, satır sayısı 38'de kaldı |

## Senaryo 9: Eşya silinir ve geri yüklenir

| | |
|---|---|
| **Başlangıç verisi** | `admin` hesabı, BLB-2026-0036 Siyah şapka, bölmesi D03 |
| **Adımlar** | Detay → *Sil* → onayla → *Geçmiş → Geri Dönüşüm* → geri yükle simgesi |
| **Beklenen sonuç** | Eşya listeden kalkar, sonra geri gelir |
| **Gerçekleşen sonuç** | Toplam 36'dan 35'e indi, eşya geri dönüşüm kutusunda göründü. Geri yüklenince toplam yeniden 36 oldu, kutu boşaldı |
| **MySQL sonucu** | Etkin eşya 38'den 37'ye indi, geri yüklenince 38 oldu, D03 bölmesi geri geldi, kutu boşaldı |

---

## Birim testleri

29.12.2026, Windows 10 ve MySQL 8.4.13 ile: **62 başarılı, 0 başarısız, 0 atlandı.**  
Veritabanı tanımlanmadan çalıştırılırsa 54 test geçer, gerçek MySQL isteyen 8 test atlanır. Çalıştırma: `dotnet test Bulbi.sln`. MySQL testleri için **boş** bir deneme veritabanının bağlantı metni `BULBI_SQL` ortam değişkenine yazılır.

## MySQL'de ret sonrası denetim

Reddedilen her işlemden sonra MySQL Workbench ya da phpMyAdmin'de şu sorgu çalıştırılıp değerlerin **değişmediği** görülmelidir:

```sql
SELECT KayitNo, Ad, Durum, TeslimAlanAdSoyad, TeslimAlanKimlikNo, TeslimTarihi, BolmeId
FROM Esyalar
WHERE KayitNo = 'BLB-2026-0037';
```
