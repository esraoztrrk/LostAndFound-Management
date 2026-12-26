# Kullanım Senaryoları ve Sonuçları

**Deneme tarihi:** 25.12.2026  
**Deneme ortamı:** Demo modu, yani SQL Server bağlanmadan (veriler program belleğinde). Program, Mac üzerinde Windows uygulamalarını çalıştıran Wine ortamında gerçekten açıldı ve düğmelerine basılarak denendi.

> **Dürüst not:** Bu sonuçlar gerçek bir Windows bilgisayarda ve SQL Server'da alınmış **değildir**.
> Wine, şifre doğrulamadaki PBKDF2 işlevini desteklemiyor. Bu yüzden ekran denemeleri, yalnızca bu işlevin eş değeriyle
> değiştirildiği bir kopyada yapıldı. Asıl giriş kodu birim testleriyle denetlendi.
>
> Her senaryonun altındaki "SQL Server sonucu" satırı, bölüm sunucusuna bağlanınca doldurulmak üzere boş bırakıldı.

## Özet

| No | Senaryo | Tür | Sonuç (demo modu) |
|---|---|---|---|
| 1 | Değerli eşya kaydedilir ve eşleşme bulunur | Başarılı | Geçti |
| 2 | Değerli eşya numarasız teslim edilmek istenir | Reddedilen | Geçti |
| 3 | Değerli eşya numarayla teslim edilir | Başarılı | Geçti |
| 4 | Teslim edilen eşya ikinci kez teslim edilmek istenir | Reddedilen | Geçti |
| 5 | Standart eşya yalnızca ad soyadla teslim edilir | Başarılı | Geçti |
| 6 | Eşya adı boş bırakılır | Reddedilen | Geçti |
| 7 | Bulunma tarihi olarak yarın seçilir | Reddedilen | Geçti |
| 8 | Görevli, yönetici işini yapmak ister | Reddedilen | Geçti |
| 9 | Eşya silinir ve geri yüklenir | Başarılı | Geçti |

---

## Senaryo 1: Değerli eşya kaydedilir ve eşleşme bulunur

| | |
|---|---|
| **Başlangıç verisi** | 36 örnek eşya (24 bekleyen, 12 teslim edilmiş), 6 açık kayıp bildirimi |
| **Adımlar** | 1. *Kayıp Bildir*: Ece Yıldız, JBL kulaklık, Elektronik, Siyah, JBL, Tune 510, Yemekhane → Kaydet<br>2. *Eşya Ekle*: DEĞERLİ EŞYA, aynı bilgiler, `siyah-kulaklik.jpg` fotoğrafı, D04 bölmesi → Kaydet |
| **Beklenen sonuç** | Eşya kaydedilir, toplam 37 olur, olası eşleşme haber verilir |
| **Gerçekleşen sonuç** | BLB-2026-0037 numarasıyla kaydedildi. Toplam 37, bekleyen 25, değerli 20 oldu. Fotoğraftan "Siyah" rengi önerildi. **%97** benzerlikle eşleşme bulundu |
| **SQL Server sonucu** | |

## Senaryo 2: Değerli eşya numarasız teslim edilmek istenir (Kural 2)

| | |
|---|---|
| **Başlangıç verisi** | BLB-2026-0037 JBL kulaklık, durumu "Bulundu" |
| **Adımlar** | *Teslim İşlemine Geç* → ad soyad: Ece Yıldız, numara boş → Teslim Et |
| **Beklenen sonuç** | Teslim reddedilir, eşya "Bulundu" kalır |
| **Gerçekleşen sonuç** | "Değerli eşya tesliminde Öğrenci No veya T.C. Kimlik No zorunludur." uyarısı numara kutusunun altında çıktı, teslim yapılmadı |
| **Ret sonrası veri** | Durum, teslim alan, tarih ve bölme değişmedi (birim testi: `T09_BasarisizTeslim_HicbirBilgiyiDegistirmez`) |
| **SQL Server sonucu** | |

![Numarasız teslim uyarısı](ekranlar/numarasiz-teslim-uyarisi.png)

## Senaryo 3: Değerli eşya numarayla teslim edilir

| | |
|---|---|
| **Başlangıç verisi** | BLB-2026-0037, durumu "Bulundu", bölmesi D04 |
| **Adımlar** | Numara: 20231045 → Teslim Et → *Evet, Teslim Et* → *Tutanağı Aç* → *PDF Kaydet* |
| **Beklenen sonuç** | Durum "Teslim Edildi" olur, bölme boşalır, tutanak oluşur |
| **Gerçekleşen sonuç** | Durum "Teslim Edildi" oldu, eşya detayında bölme "Teslim edildi, depoda değil" yazdı. Tek sayfalık PDF kaydedildi, numara belgede `20****45` biçiminde yıldızlı |
| **SQL Server sonucu** | |

## Senaryo 4: Teslim edilen eşya ikinci kez teslim edilmek istenir (Kural 1)

| | |
|---|---|
| **Başlangıç verisi** | BLB-2026-0037, durumu "Teslim Edildi", teslim alan Ece Yıldız |
| **Adımlar** | Eşyalar listesinde aynı satırın *Teslim Et* düğmesine basılır |
| **Beklenen sonuç** | Uyarı verilir, teslim penceresi açılmaz |
| **Gerçekleşen sonuç** | "Bu eşya daha önce teslim edilmiştir. İkinci kez teslim edilemez." uyarısı çıktı, pencere açılmadı |
| **Ret sonrası veri** | Teslim alan kişi ve durum değişmedi (birim testi: `Kural1_SiyahCuzdan_AhmetYilmazaTeslimEdildiktenSonra_TekrarTeslimEdilemez`) |
| **SQL Server sonucu** | |

![İkinci teslim uyarısı](ekranlar/ikinci-teslim-uyarisi.png)

## Senaryo 5: Standart eşya yalnızca ad soyadla teslim edilir (Kural 2)

| | |
|---|---|
| **Başlangıç verisi** | Yeni kaydedilen "Kalem kutusu", STANDART EŞYA, Otopark |
| **Adımlar** | *Teslim Et* → ad soyad: Ali Demir → onayla |
| **Beklenen sonuç** | Numara istenmeden teslim edilir |
| **Gerçekleşen sonuç** | Teslim penceresinde numara kutusu görünmedi, eşya teslim edildi, durum "Teslim Edildi" oldu |
| **SQL Server sonucu** | |

## Senaryo 6: Eşya adı boş bırakılır (Kural 3)

| | |
|---|---|
| **Başlangıç verisi** | 37 eşya |
| **Adımlar** | *Yeni Eşya* → hiçbir şey yazmadan Ctrl+S |
| **Beklenen sonuç** | Kayıt açılmaz |
| **Gerçekleşen sonuç** | Ad kutusu kırmızı oldu, "Eşya adı boş bırakılamaz." yazdı, pencere açık kaldı |
| **Ret sonrası veri** | Depoya kayıt gitmedi. Boş bulunduğu yer de aynı biçimde reddediliyor (birim testleri: `Kural3_AdBosVeyaTarihYarin_DepoyaIletilmedenReddedilir`, `Kural3_BulunduguYerBossa_KayitAcilmaz`) |
| **SQL Server sonucu** | |

## Senaryo 7: Bulunma tarihi olarak yarın seçilir (Kural 3)

| | |
|---|---|
| **Başlangıç verisi** | Ad: Kalem kutusu, yer: Otopark, bugün 25.12.2026 |
| **Adımlar** | Takvimden 26 Aralık 2026 seçilir → Kaydet |
| **Beklenen sonuç** | Kayıt açılmaz |
| **Gerçekleşen sonuç** | "Bulunma tarihi bugünden ileri bir tarih olamaz." uyarısı çıktı. Tarih bugüne alınınca kayıt açıldı |
| **SQL Server sonucu** | |

![Yarının tarihi uyarısı](ekranlar/yarin-tarihi-uyarisi.png)

## Senaryo 8: Görevli, yönetici işini yapmak ister

| | |
|---|---|
| **Başlangıç verisi** | `gorevli` hesabıyla giriş yapılmış |
| **Adımlar** | Eşya detayı açılır; *Ayarlar → Yönetim* bölümüne girilir |
| **Beklenen sonuç** | Silme ve tanım değiştirme yapılamaz |
| **Gerçekleşen sonuç** | Eşya detayında *Sil* düğmesi yok. Kategori, konum ve dolap düğmeleri pasif, "Bu bölümdeki bilgileri yalnızca Yönetici hesabı değiştirebilir." yazıyor. İş katmanı da ayrıca engelliyor (birim testi: `Gorevli_KaydedipTeslimEdebilir_AmaSilemezVeAyarDegistiremez`) |
| **SQL Server sonucu** | |

## Senaryo 9: Eşya silinir ve geri yüklenir

| | |
|---|---|
| **Başlangıç verisi** | `admin` hesabı, BLB-2026-0036 Siyah şapka, bölmesi D03 |
| **Adımlar** | Detay → *Sil* → onayla → *Geçmiş → Geri Dönüşüm* → geri yükle simgesi |
| **Beklenen sonuç** | Eşya listeden kalkar, sonra geri gelir |
| **Gerçekleşen sonuç** | Toplam 36'dan 35'e indi, eşya geri dönüşüm kutusunda göründü. Geri yüklenince toplam yeniden 36 oldu, kutu boşaldı |
| **SQL Server sonucu** | |

---

## Birim testleri

`dotnet test Bulbi.sln` sonucu: **53 başarılı, 0 başarısız, 6 atlandı.**  
Atlanan 6 test gerçek SQL Server ister. Çalıştırma yolu: [SQL_SERVER_GECIS.md](../SQL_SERVER_GECIS.md)

## SQL Server'da ret sonrası denetim

Reddedilen her işlemden sonra SSMS'te şu sorgu çalıştırılıp değerlerin **değişmediği** görülmelidir:

```sql
SELECT KayitNo, Ad, Durum, TeslimAlanAdSoyad, TeslimAlanKimlikNo, TeslimTarihi, BolmeId
FROM dbo.Esyalar
WHERE KayitNo = N'BLB-2026-0037';
```
