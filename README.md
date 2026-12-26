# nyp-g06-KayipEsyaYonetimi
C# Windows Forms ve SQL kullanılarak geliştirilmiş kayıp eşya kayıt ve teslim takip otomasyonu
Bu projenin amacı, herhangi bir yerde unutulan veya kaybolan eşyaların kayıt altına alınmasını, bu eşyaların takibinin yapılmasını ve sahibine güvenli bir şekilde teslim edilmesini sağlayan bir masaüstü uygulaması geliştirmektir.
Bu masaüstü uygulaması, üniversite yerleşkesindeki danışma ve güvenlik birimi görevlileri tarafından kullanılmak üzere tasarlanmıştır. Görevli; yerleşke içinde bulunup birime getirilen eşyaları sisteme kaydeder, eşya türüne (standart veya değerli eşya) göre sınıflandırır, eşyasını arayan öğrenci/personel için listeden arama yapar ve eşya sahibine teslim edildiğinde teslim alan kişinin bilgilerini işleyerek süreci 'Teslim Edildi' durumunda tamamlar.

## İş Kuralları Ve Somut Örnekler
• Kural: Durumu zaten "Teslim Edildi" olan bir eşya ikinci kez teslim edilemez ve durumu dışarıdan doğrudan değiştirilemez.
• Somut Örnek: Kayıt numarası 104 olan siyah cüzdan, Ahmet Yılmaz'a teslim edilip durumu "Teslim Edildi" yapıldıktan sonra; aynı kayıt seçilip tekrar "Teslim Et" butonuna basılırsa sistem "Bu eşya daha önce teslim edilmiştir" uyarısı verir ve işlemi engeller.

• Kural: Eşyalar Standart Eşya (şemsiye, defter, su matarası vb.) ve Değerli Eşya (telefon, cüzdan, bilgisayar, kimlik kartı vb.) olarak ikiye ayrılır. Standart eşya tesliminde yalnızca teslim alan kişinin Ad-Soyad bilgisi yeterliyken; Değerli Eşya tesliminde teslim alan kişinin Öğrenci Numarası veya T.C. Kimlik Numarası girilmeden teslim işlemi tamamlanamaz.
• Somut Örnek: Depodaki "iPhone 13" (Değerli Eşya) teslim edilmek istendiğinde görevli sadece "Ayşe Demir" yazıp Kimlik/Öğrenci No alanını boş bırakırsa sistem kaydı reddeder. Ancak "Mavi Şemsiye" (Standart Eşya) tesliminde sadece "Ayşe Demir" yazılması teslimin tamamlanması için yeterlidir.

• Kural: Eşya adı ve bulunduğu yer bilgisi boş bırakılarak kayıt açılamaz; ayrıca eşyanın bulunma tarihi bugünün tarihinden ileri bir tarih olamaz.
• Somut Örnek: Görevli eşya adını boş bırakarak veya bulunma tarihini yarının tarihi seçerek "Kaydet" butonuna bastığında sistem kaydı veritabanına iletmeden önce reddeder ve kullanıcıya uyarı gösterir.

### Kullanacak Kişiler
- Yönetici
- Görevli

#### Kullanılan Teknolojiler
- C#
- Windows Forms (WinForms)
- SQL

##### 📊 Proje Takip Panosu

Projenin geliştirme sürecini ve görevlerin durumlarını aşağıdaki GitHub Projects panosu üzerinden takip edebilirsiniz.

🔗 [LostAndFound - Görev Takip Panosu](https://github.com/users/esraoztrrk/projects/2)
