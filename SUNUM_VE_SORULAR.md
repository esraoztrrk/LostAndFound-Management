# Sunum Metni ve Sorular

## Sunumdan önce hazırlık

- [ ] Programı bir kez açıp kapatın, açıldığından emin olun.
- [ ] `SunumGorselleri/siyah-kulaklik.jpg` dosyasının yerini bilin.
- [ ] Demo modunda kapatınca kayıtların silineceğini unutmayın, sunum boyunca programı kapatmayın.
- [ ] Giriş: `admin` / `Bulbi123!`

---

# 1. Bölüm: Sunum metni (yaklaşık 8 dakika)

### Giriş (1 dakika)

> Merhaba, ben Esra Öztürk. Projemin konusu Kayıp Eşya ve Teslim Takibi, programımın adı BULBİ.
>
> Üniversitede bulunan eşyalar danışma birimine bırakılıyor. Defterle tutulunca iki sorun çıkıyor: Eşyanın nerede olduğu bulunamıyor ve yanlış kişiye ya da iki kez teslim edilmiş gibi yazılabiliyor. BULBİ bu iki sorunu çözüyor.
>
> Programı C# ve Windows Forms ile, dört katmanlı olarak yazdım.

### Yapıyı anlatma (1,5 dakika)

*(Visual Studio'da Solution Explorer'ı gösterin.)*

> Projem dört katmandan oluşuyor. **UI** ekranları, **BLL** iş kurallarını, **DAL** veriye erişimi, **Entities** ise sınıfları içeriyor. Form hiçbir zaman veriye doğrudan ulaşmıyor; önce servise soruyor, servis kuralları denetliyor, sonra depoya kaydettiriyor.
>
> Merkezde soyut `KayipEsya` sınıfı var. `DegerliEsya` ve `StandartEsya` ondan türüyor. Bu ayrımı gerektiren şey teslim kuralı: Değerli eşyada numara zorunlu, standart eşyada değil.

*(`KayipEsya.cs` dosyasında `Durum { get; private set; }` satırını gösterin.)*

> Eşyanın durumu `private set`. Yani hiçbir form durumu değiştiremez; tek yol kuralları denetleyen `TeslimEt` metodu.

### Canlı gösterim (4,5 dakika)

| # | Yapılacak | Söylenecek |
|---|---|---|
| 1 | Giriş yapın | "Şifre düz yazı olarak saklanmıyor, özeti saklanıyor." |
| 2 | **Kayıp Bildir**: Siyah JBL kulaklık, Elektronik, JBL, Siyah, bir yer seçip kaydedin | "Bir öğrenci kulaklığını kaybettiğini söyledi." |
| 3 | **Eşya Ekle**: DEĞERLİ EŞYA kartını seçin. Aynı bilgileri ve aynı yeri girin, `siyah-kulaklik.jpg` fotoğrafını ekleyin, boş bölme seçip kaydedin | "Program fotoğraftan rengi kendisi önerdi." |
| 4 | Çıkan eşleşme bildirimini açın | "İki kayıt yedi ölçüte göre karşılaştırıldı. Puan yalnızca yardımcıdır, kararı görevli verir." |
| 5 | **Teslim İşlemine Geç**: yalnızca ad soyad yazıp teslim etmeyi deneyin | "Kural 2: Değerli eşyada numara zorunlu. Reddetti." |
| 6 | Öğrenci numarası yazıp teslim edin | "Şimdi kabul etti ve bölme boşaldı." |
| 7 | PDF tutanağını gösterin | "Kimlik numarası belgede yıldızlı." |
| 8 | Aynı eşyada tekrar **Teslim Et**'e basın | "Kural 1: Bu eşya daha önce teslim edilmiştir." |
| 9 | Standart eşya olarak "Mavi şemsiye" ekleyip yalnızca ad soyadla teslim edin | "Aynı metot çalıştı ama numara istemedi. Çok biçimlilik bu." |
| 10 | Yeni eşyada tarihi yarın seçip kaydedin | "Kural 3: İleri tarih kabul edilmiyor." |
| 11 | **Raporlar**: Excel'e aktarın, sonra koyu temaya geçin | "Sayılar elle yazılmadı, kayıtlardan hesaplanıyor." |

### Kapanış (1 dakika)

> Kuralları birim testleriyle de denetledim. Program şu an demo modunda bellekte çalışıyor. `IEsyaDeposu` arayüzü sayesinde ayar dosyası doldurulunca SQL Server'a geçiyor ve formlarda hiçbir satır değişmiyor.
>
> Dinlediğiniz için teşekkür ederim, sorularınızı alabilirim.

*(SQL Server bağlantısı yapıldıysa ikinci cümleyi "Veriler bölüm sunucusundaki veritabanında duruyor" diye değiştirin.)*

---

# 2. Bölüm: Sorulabilecek 36 soru

## Nesne yönelimli programlama

**1. Sınıf ile nesne arasındaki fark nedir?**  
Sınıf kalıptır, nesne o kalıptan üretilen gerçek örnektir. `DegerliEsya` sınıftır, "iPhone 13" kaydı ondan üretilmiş bir nesnedir.

**2. Neden abstract class kullandın?**  
Eşya ya değerlidir ya standarttır, "yalnızca eşya" yoktur. `KayipEsya` soyut olduğu için `new KayipEsya()` yazılamaz. Ayrıca ortak bilgileri bir kez yazmamı sağladı.

**3. Interface ne işe yarıyor?**  
Sözleşmedir. `IEsyaDeposu` "ekle, güncelle, sil, getir yapabilmelisin" der ama nasıl yapılacağını söylemez. Bu yüzden bellekteki depo ile SQL deposu birbirinin yerine geçebiliyor.

**4. Abstract class ile interface farkı nedir?**  
Soyut sınıf ortak kod taşır ve "-dır" ilişkisi kurar: Değerli eşya bir kayıp eşyadır. Arayüz yalnızca ne yapılacağını söyler. Bir sınıf tek sınıftan türeyebilir ama birden çok arayüz uygulayabilir.

**5. Private set neden gerekli?**  
Durumu herkes okuyabilsin ama yalnızca sınıfın kendisi değiştirebilsin diye. Yoksa bir form, kuralları atlayıp eşyayı "teslim edildi" yapabilirdi.

**6. Kapsülleme (encapsulation) nedir, nerede var?**  
Bilgiyi koruyup yalnızca denetimli yolla değiştirmektir. `Durum` özelliğinde ve boş yazıyı reddeden `Ad` özelliğinde var.

**7. Kalıtımı neden kullandın?**  
Değerli ve standart eşyanın ad, renk, konum gibi bilgileri aynı. Bunları iki kez yazmamak için ana sınıfa koydum, yalnızca farklı olan teslim kuralını alt sınıflara yazdım.

**8. Polymorphism nerede kullanıldı?**  
`KayipEsya.TeslimEt()` içinde `TeslimDogrula()` çağrılıyor. Nesne değerliyse numara isteyen, standartsa istemeyen metot çalışıyor. Aynı satır, farklı davranış.

**9. Override ne demek?**  
Ana sınıftaki metodun alt sınıfta yeniden yazılmasıdır. `DegerliEsya`, `TeslimDogrula` metodunu override ederek numara denetimi ekliyor.

**10. `protected` ne demek?**  
Yalnızca sınıfın kendisi ve alt sınıfları kullanabilir demektir. `TeslimDogrula` protected olduğu için formdan doğrudan çağrılamaz.

**11. `: base(ad)` ne yapıyor?**  
Adı ana sınıfın kurucusuna gönderiyor. Boş ad denetimi orada yapıldığı için iki alt sınıfta tekrar yazmadım.

**12. Çok biçimlilik olmasaydı ne yapardın?**  
Serviste "değerliyse şunu, standartsa bunu yap" diye `if` yazardım. Yeni tür gelince bütün `if`leri bulup değiştirmem gerekirdi.

**13. Sınıflar arasında bire-çok ilişki nerede?**  
Bir kategorinin birden çok eşyası, bir eşyanın da birden çok işlem kaydı var. Veritabanında `KategoriId` ve `EsyaId` yabancı anahtarlarıyla kuruluyor.

## Katmanlar ve veri

**14. BLL ve DAL arasındaki fark nedir?**  
BLL "buna izin var mı?" sorusuna cevap verir. DAL yalnızca saklar ve okur, kural bilmez.

**15. Neden katmanlara ayırdın?**  
Her değişikliğin tek yeri olsun diye. Veritabanı değişirse yalnızca DAL, kural değişirse yalnızca BLL değişir.

**16. Form neden veritabanına doğrudan bağlanmıyor?**  
Bağlansaydı kuralları atlayabilirdi ve aynı SQL her formda tekrarlanırdı. Form yalnızca servisi çağırıp sonucu gösteriyor.

**17. Neden static List kullandın?**  
Veritabanı bilgileri verilene kadar kayıtları tutmak için. `static` olduğu için programda tek liste var, bütün ekranlar aynı veriyi görüyor.

**18. Program kapanınca veriler neden siliniyor?**  
Demo modunda kayıtlar bellekte (RAM) duruyor, program kapanınca bellek boşalıyor. SQL modunda veriler sunucuda kalıyor.

**19. SQL Server gelince ne değişecek?**  
Kodda hiçbir şey. İki betiği çalıştırıp `appsettings.json` dosyasını dolduruyorum. `Program.cs` dosyanın dolu olduğunu görüp `SqlEsyaDeposu` ile başlıyor.

**20. Dependency Injection nedir?**  
Sınıfın ihtiyacı olan nesneyi kendisinin üretmeyip dışarıdan almasıdır. `EsyaServisi` depoyu kurucusundan alıyor, bu yüzden testte bellekteki depoyu, okulda SQL deposunu verebiliyorum.

**21. LINQ'u nerede kullandın?**  
Filtrelemede `Where`, sıralamada `OrderByDescending`, sayımda `Count`, kategori dağılımında `GroupBy` kullandım.

**22. `IKayitDeposu<T>` içindeki T nedir?**  
Türün sonradan belirleneceğini söyler, buna generic denir. Aynı kodu kategori, konum ve bildirim için ayrı ayrı yazmamı önledi.

**23. SQL injection nedir, nasıl önledin?**  
Birinin kutuya SQL kodu yazıp veritabanına zarar vermesidir. Değerleri cümleye eklemiyorum, `@Ad` gibi parametrelerle ayrı gönderiyorum.

**24. Transaction neden gerekli?**  
Teslimde birkaç kayıt birlikte değişiyor. Ortada hata olursa hepsi geri alınsın, yarım teslim kalmasın diye.

**25. Bağlantı şifresi nerede duruyor?**  
`appsettings.json` dosyasında. Bu dosya `.gitignore` içinde olduğu için GitHub'a gitmiyor; orada yalnızca boş örneği var.

## İş kuralları ve özellikler

**26. İkinci teslimi nasıl engelledin?**  
`TeslimEt()` metodunun ilk işi durumu denetlemek. Teslim edilmişse `IsKuraliHatasi` fırlatıyor. SQL'de de `UPDATE` cümlesinin koşulu aynı şeyi ikinci kez denetliyor.

**27. İki bilgisayar aynı eşyayı aynı anda teslim ederse?**  
İlk yazan kazanır. İkinci `UPDATE` hiçbir satırı değiştirmez, program da "daha önce teslim edilmiştir" der. Bunun testi yazılı; gerçek sunucuda çalıştırılması gerekiyor.

**28. Standart ve değerli eşya nasıl ayrılıyor?**  
Kaydederken görevli kart seçiyor. Karta göre `DegerliEsya` ya da `StandartEsya` nesnesi üretiliyor. Tabloda bunu `Degerli` sütunu saklıyor.

**29. Başarısız teslimden sonra eşyanın bilgileri bozulur mu?**  
Hayır. Önce bütün denetimler yapılıyor, bilgiler en son yazılıyor. `T09_BasarisizTeslim_HicbirBilgiyiDegistirmez` testi bunu denetliyor.

**30. Eşleştirme algoritması nasıl çalışıyor?**  
Kategori 20, marka, model, renk ve konum 15'er, tarih ve açıklama 10'ar puan. Toplam 100. 50 ve üstü görevliye bildiriliyor.

**31. Eşleştirmede yapay zekâ var mı?**  
Hayır, kurallı puanlama var. Her puanın nereden geldiği ekranda görünüyor.

**32. Eşya kaybolmadan önce bulunmuşsa ne oluyor?**  
Aynı eşya olamaz. Diğer bilgiler tutsa bile puan 49'u geçemiyor, yani bildirim gitmiyor.

**33. Fotoğraftan rengi nasıl buluyor?**  
Fotoğrafın kenarlarından başlayıp arka planı ayırıyor, kalan noktalarda en çok geçen rengi seçiyor. Yalnızca öneridir, görevli değiştirebilir.

**34. Şifreyi nasıl saklıyorsun?**  
Şifrenin kendisini değil PBKDF2 ile çıkarılmış özetini saklıyorum. Özetten şifreye geri dönülemez.

**35. Yönetici ile görevlinin farkı ne?**  
Görevli kaydeder, arar, teslim eder. Silme, geri yükleme, kategori, konum, dolap ve kurum ayarları yöneticiye ait. Düğmeyi gizlemekle kalmadım, iş katmanında da denetledim.

**36. Projede yapay zekâdan yararlandın mı?**  
*(Kendi cümlenizle ve dürüstçe cevaplayın.)* Evet, kodlama ve belgelerde yapay zekâ yardımı aldım, bunu kaynaklar bölümüne yazdım. Kodun nasıl çalıştığını çalıştım, istediğiniz bölümü açıklayabilirim.

---

## Canlı kodda sorulursa bakılacak yerler

| "Bana şunu göster" | Dosya |
|---|---|
| `private set` | `Bulbi.Entities/KayipEsya.cs` → `Durum` |
| Çok biçimlilik | `Bulbi.Entities/KayipEsya.cs` → `TeslimEt()` |
| Override | `Bulbi.Entities/DegerliEsya.cs` |
| Interface | `Bulbi.DAL/IEsyaDeposu.cs` |
| Static List | `Bulbi.DAL/SahteEsyaDeposu.cs` |
| İş kuralı | `Bulbi.BLL/EsyaServisi.cs` |
| SQL sorgusu | `Bulbi.DAL/Sql/SqlEsyaDeposu.cs` |
| Depo seçimi | `Bulbi.UI/Program.cs` → `ServisleriKur()` |
| Testler | `Bulbi.Tests/HocaninOrnekleriTestleri.cs` |
