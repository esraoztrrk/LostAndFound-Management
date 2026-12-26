# Kapsam

**Proje:** G06 - Kayıp Eşya ve Teslim Takibi (BULBİ)  
**Hazırlayan:** Esra Öztürk (bireysel)

## Çözülen sorun

Yerleşkede bulunan eşyalar danışma ve güvenlik birimine bırakılır. Kâğıtla takipte eşyanın hangi dolapta olduğu, kime verildiği ve
aynı eşyanın ikinci kez verilip verilmediği kolayca karışır. Program bu üç soruyu tek ekrandan cevaplar.

## Kullanacak kişiler

| Rol | Ne yapar? |
|---|---|
| Görevli | Eşya ve kayıp bildirimi kaydeder, arar, bölmeye yerleştirir, teslim eder, rapor alır |
| Yönetici | Ek olarak eşya siler/geri yükler; kategori, konum, dolap ve kurum ayarlarını yönetir |

## Zorunlu kurallar

1. Eşyanın durumu yalnızca `TeslimEt()` ile değişir. Teslim edilen eşya ikinci kez teslim edilemez.
2. Standart eşyada ad soyad yeterlidir. Değerli eşyada Öğrenci No veya T.C. Kimlik No zorunludur.
3. Eşya adı ve bulunduğu yer boş olamaz. Bulunma tarihi bugünden ileri olamaz.

## Yapılanlar

| Bölüm | İçerik |
|---|---|
| Giriş | İki hesap, hatalı denemede bekletme, ekran kilidi |
| Ana sayfa | Sayılar, hızlı işlemler, son eşyalar, olası eşleşmeler |
| Eşyalar | Ekleme, düzenleme, silme, arama, filtre, liste/kart görünümü, fotoğraf |
| Kayıplar | Kayıp bildirimi açma, düzenleme, kapatma |
| Eşleşmeler | Yedi ölçütlü, 100 puanlık karşılaştırma |
| Depo | Dolap ve bölmeler, boş bölme önerisi, taşıma |
| Teslimler | Teslim geçmişi, PDF tutanak |
| Raporlar | Tarih aralığına göre sayılar ve grafikler, PDF, Excel, yazdırma |
| Geçmiş | İşlem kayıtları, geri dönüşüm kutusu |
| Ayarlar | Kurum bilgileri, tema, kategori/konum/dolap yönetimi, şifre değiştirme |

## Kapsam dışı bırakılanlar

| Konu | Neden? |
|---|---|
| Ekranda dijital imza | İstenmedi. PDF tutanakta elle imza için boş satır var |
| QR kod | İstenmedi. Eşya, kayıt numarası yazılarak bulunuyor |
| Kat planı ve konum haritası | Gereksiz bulundu. Konum, kayıt formlarında listeden seçiliyor |
| Yeni kullanıcı açma ekranı | İki hazır hesap bu birim için yeterli |
| E-posta ve SMS gönderme | Dış servis ve kişisel veri izni gerektirir |
| İnternetten erişim / mobil uygulama | Proje bir Windows Forms uygulaması |
