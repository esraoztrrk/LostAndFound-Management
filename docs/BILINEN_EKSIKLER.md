# Bilinen Eksikler ve Denenmeyenler

Bu liste, projenin neyi **yapmadığını** ya da neyin **henüz denenmediğini** açıkça yazar.

## Henüz denenmeyenler

| Konu | Durum | Ne yapılmalı? |
|---|---|---|
| Gerçek Windows bilgisayar | Program Windows için derlendi, ekranları Mac'te Wine ortamında denendi | Teslimden önce bir Windows bilgisayarda açıp baştan sona denenmeli |
| Visual Studio tasarım ekranı | Designer dosyaları derleniyor, Visual Studio'da açılıp bakılmadı | Birkaç formu tasarım görünümünde açıp kontrol edin |
| Laboratuvar MySQL sunucusu | Betikler ve testler kendi bilgisayarımdaki MySQL 8.4.13 ile çalıştırıldı, laboratuvar sunucusunda henüz denenmedi | [MYSQL_KURULUM.md](../MYSQL_KURULUM.md) içindeki denetim listesini uygulayın |
| Kamera | Kamera olmayan bilgisayardaki uyarı görüldü, gerçek kamerayla fotoğraf çekilmedi | Kameralı bir bilgisayarda *Eşya Ekle → Kamera* deneyin |
| Yazıcı | Önizleme görüldü, kâğıda baskı alınmadı | *Yazdır* düğmesini "Microsoft Print to PDF" ile deneyebilirsiniz |

## Bilinen sınırlar

- **Demo modunda** program kapanınca kayıtlar silinir. Bu beklenen davranıştır.
- Yeni kullanıcı açma ekranı yoktur; `admin` ve `gorevli` hesapları hazır gelir.
- Şifresini unutan kullanıcı için "şifremi unuttum" özelliği yoktur.
- T.C. kimlik numarasının geçerli olup olmadığı denetlenmez, yalnızca boş olmadığı denetlenir. Aynı kutuya öğrenci numarası da yazılabildiği için uzunluk sınırı konmadı.
- Fotoğraftan renk önerisi tahmindir. Arka planla aynı renkteki eşyada yanılabilir, bu yüzden kararı görevli verir.
- Eşleştirme kelimelere bakar, eş anlamlıları bilmez: "kulaklık" ile "kulaküstü" aynı sayılmaz.
- SQL modunda başka bilgisayarda yapılan değişiklik ekrana kendiliğinden gelmez, F5 ile yenilenir.
- Pencere en küçük boyuna (1100x700) indirilince ana sayfadaki "Teslim Bekleyen" başlığı üç noktayla kısalır.

## Öğrencinin tamamlayacağı işler

- [ ] GitHub deposu, issue'lar, pano ve etiket ([GITHUB_ADIMLARI.md](GITHUB_ADIMLARI.md))
- [ ] Bölüm sunucusuna bağlanma
- [ ] [SENARYOLAR.md](SENARYOLAR.md) içindeki "MySQL sonucu" satırları
- [ ] README sonundaki pano ve sürüm bağlantıları
