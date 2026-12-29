/* ============================================================================
   BULBİ - Kayıp Eşya Yönetim Sistemi
   2. BETİK: örnek veri. 01_tablolar.sql çalıştıktan SONRA, bir kez çalıştırın.

   Bütün kişiler, telefonlar ve numaralar uydurmadır.
   Tarihler "bugünden şu kadar gün önce" diye hesaplanır; betik ne zaman çalışırsa çalışsın
   örnekler güncel görünür.

   İki giriş hesabı oluşur: admin (Yönetici) ve gorevli (Görevli).
   Gerçek kullanımdan önce iki şifre de Ayarlar > Güvenlik bölümünden değiştirilmelidir.
   ============================================================================ */
SET NAMES utf8mb4;   -- Türkçe harfler bozulmadan gitsin

START TRANSACTION;   -- COMMIT satırına gelinmeden hata çıkarsa hiçbiri kalıcı olmaz

INSERT INTO Kategoriler (Ad) VALUES
    ('Elektronik'), ('Telefon'), ('Bilgisayar ve tablet'), ('Cüzdan'),
    ('Para'), ('Takı ve mücevher'), ('Kimlik ve belgeler'), ('Anahtar'),
    ('Çanta ve valiz'), ('Giyim'), ('Ayakkabı'), ('Saat'),
    ('Gözlük'), ('Kitap ve kırtasiye'), ('Aksesuar'), ('Diğer');

INSERT INTO Konumlar (Ad) VALUES
    ('Ana giriş'), ('Danışma'), ('Otopark'), ('Yemekhane'), ('Bahçe'),
    ('Kütüphane'), ('Koridor'), ('Amfi 1'), ('Laboratuvar'), ('Spor salonu');

-- A, B, C, D dolaplarının her birine 1'den 12'ye kadar bölme (CROSS JOIN: her dolabı her numarayla eşler).
INSERT INTO DepoBolmeleri (Dolap, No)
WITH RECURSIVE n AS (SELECT 1 AS No UNION ALL SELECT No + 1 FROM n WHERE No < 12)   -- 1, 2, 3 ... 12
SELECT d.Dolap, n.No
FROM (SELECT 'A' AS Dolap UNION ALL SELECT 'B' UNION ALL SELECT 'C' UNION ALL SELECT 'D') d
CROSS JOIN n
ORDER BY d.Dolap, n.No;

-- Şifreler değil, PBKDF2 özetleri yazılıdır.
INSERT INTO Kullanicilar (KullaniciAdi, Rol, Tuz, SifreOzeti) VALUES
    ('admin', 1, 0x44DD9DBE37876FD7044675DEADED9EB0, 0xC54EA2DBC9A17A6229A6E40EC070CFFBA6093589CC99E12E5184386DE86B3778),
    ('gorevli', 0, 0x898BCE66C001AAD18BB0D47B6D0C7019, 0x215213F373D6F4177B121733E0773DCD5A83808C5C0735891F1AB576F74F8AF7);

/* ---------- Eşyalar ----------
   GunOnce / Saat : ne zaman bulundu
   Dolap / No     : hangi bölmede (teslim edilmişse NULL)
   TeslimGun      : bulunduktan kaç gün sonra teslim edildi (NULL = hâlâ bekliyor)

   TEMPORARY TABLE: yalnızca bu bağlantının gördüğü geçici tablo, işi bitince silinir. */
CREATE TEMPORARY TABLE Ornek
(
    Degerli BOOLEAN, Ad VARCHAR(200), Kategori VARCHAR(60), Marka VARCHAR(200), Model VARCHAR(200), Renk VARCHAR(200),
    Konum VARCHAR(60), GunOnce INT, Saat INT, Dolap VARCHAR(10), No INT, Ozellik VARCHAR(2000), SeriNo VARCHAR(200),
    TeslimGun INT, TeslimAlan VARCHAR(200), KimlikNo VARCHAR(50)
);

INSERT INTO Ornek (Degerli, Ad, Kategori, Marka, Model, Renk, Konum, GunOnce, Saat, Dolap, No, Ozellik, SeriNo, TeslimGun, TeslimAlan, KimlikNo) VALUES
    (1, 'Siyah cüzdan', 'Cüzdan', 'Derimod', 'Klasik', 'Siyah', 'Yemekhane', 58, 12, NULL, NULL, 'İçinde kartlık bölmesi var', '', 4, 'Ahmet Yılmaz', '10000000146'),
    (0, 'Lacivert mont', 'Giyim', 'Kolins', 'Kışlık', 'Lacivert', 'Kütüphane', 52, 17, NULL, NULL, 'Kapüşonlu, M beden', '', 6, 'Baran Tekdal', NULL),
    (1, 'Huawei tablet', 'Bilgisayar ve tablet', 'Huawei', 'MatePad 11', 'Gri', 'Danışma', 47, 10, NULL, NULL, 'Siyah kılıflı', '', 2, 'Selin Akarca', '10000000214'),
    (1, 'JBL Bluetooth kulaklık', 'Elektronik', 'JBL', 'Tune 510BT', 'Mavi', 'Koridor', 41, 15, NULL, NULL, 'Sağ tarafında küçük çizik', '', 5, 'Kerem Dalgıç', '2024100587'),
    (0, 'Siyah şemsiye', 'Aksesuar', 'Zeus', '', 'Siyah', 'Ana giriş', 36, 9, NULL, NULL, 'Otomatik açılır', '', 1, 'Nehir Coşkun', NULL),
    (1, 'Gümüş yüzük', 'Takı ve mücevher', '', '', 'Gümüş', 'Amfi 1', 29, 13, NULL, NULL, 'İç yüzünde tarih yazılı', '', 9, 'Mert Güvener', '10000000388'),
    (0, 'Mavi sırt çantası', 'Çanta ve valiz', 'Eastpak', 'Padded', 'Mavi', 'Yemekhane', 26, 18, NULL, NULL, 'Ön gözünde rozet var', '', 3, 'Zeynep Oral', NULL),
    (0, 'Matematik kitabı', 'Kitap ve kırtasiye', '', '', 'Yeşil', 'Laboratuvar', 19, 11, NULL, NULL, 'Kapağında isim etiketi yok', '', 2, 'Arda Pekcan', NULL),
    (1, 'Casio kol saati', 'Saat', 'Casio', 'Edifice', 'Gümüş', 'Spor salonu', 15, 16, NULL, NULL, 'Metal kordonlu', '', 4, 'Derya Solmaz', '10000000492'),
    (1, 'Xiaomi telefon', 'Telefon', 'Xiaomi', 'Redmi Note 12', 'Mavi', 'Otopark', 11, 20, NULL, NULL, 'Şeffaf kılıflı', '', 1, 'Okan Birsen', '10000000528'),
    (0, 'Gri bere', 'Giyim', '', '', 'Gri', 'Bahçe', 8, 14, NULL, NULL, 'Yün, el örgüsü', '', 3, 'Ceren Uysalgil', NULL),
    (0, 'Siyah termos', 'Diğer', 'Stanley', 'Classic', 'Siyah', 'Kütüphane', 5, 8, NULL, NULL, 'Kapağı çizik', '', 2, 'Tolga Yavaşça', NULL),
    (1, 'Altın kolye', 'Takı ve mücevher', '', '', 'Altın', 'Danışma', 63, 12, 'A', 1, 'Kalp şeklinde ucu var', '', NULL, NULL, NULL),
    (0, 'Bordo atkı', 'Giyim', '', '', 'Bordo', 'Ana giriş', 44, 18, 'B', 1, 'Püsküllü, uzun', '', NULL, NULL, NULL),
    (1, 'Canon fotoğraf makinesi', 'Elektronik', 'Canon', 'EOS 250D', 'Siyah', 'Bahçe', 38, 15, 'A', 2, 'Boyun askısı takılı, 18-55 lens', 'DEMO-CN-250', NULL, NULL, NULL),
    (0, 'Beyaz spor ayakkabı', 'Ayakkabı', 'Adidas', 'Grand Court', 'Beyaz', 'Laboratuvar', 33, 19, 'B', 2, '42 numara, poşet içinde', '', NULL, NULL, NULL),
    (1, 'Araç anahtarı', 'Anahtar', 'Renault', '', 'Siyah', 'Otopark', 28, 21, 'A', 3, 'Deri anahtarlık takılı', '', NULL, NULL, NULL),
    (1, 'Kimlik kartlığı', 'Kimlik ve belgeler', '', '', 'Siyah', 'Danışma', 22, 10, 'A', 4, 'Birden fazla kart içeriyor', '', NULL, NULL, NULL),
    (0, 'Güneş gözlüğü', 'Gözlük', 'Ray-Ban', 'Wayfarer', 'Siyah', 'Bahçe', 17, 13, 'B', 3, 'Kahverengi kılıfında', '', NULL, NULL, NULL),
    (1, 'Gümüş bileklik', 'Takı ve mücevher', 'Pandora', 'Moments', 'Gümüş', 'Yemekhane', 14, 14, 'A', 5, 'Üzerinde üç adet yıldız charm var', '', NULL, NULL, NULL),
    (1, 'Lenovo dizüstü bilgisayar', 'Bilgisayar ve tablet', 'Lenovo', 'ThinkPad E14', 'Siyah', 'Spor salonu', 12, 17, 'C', 1, 'Kapağında gezegen çıkartması', 'DEMO-LN-E14', NULL, NULL, NULL),
    (0, 'Kırmızı suluk', 'Diğer', 'Tupperware', '', 'Kırmızı', 'Koridor', 10, 9, 'B', 4, 'Pipetli kapak, 750 ml', '', NULL, NULL, NULL),
    (1, 'Apple Watch', 'Saat', 'Apple', 'Watch SE', 'Siyah', 'Kütüphane', 9, 11, 'A', 6, 'Siyah silikon kordon', '', NULL, NULL, NULL),
    (0, 'Çizgili defter', 'Kitap ve kırtasiye', 'Mynote', '', 'Turuncu', 'Laboratuvar', 8, 15, 'B', 5, 'Yarısı dolu, spiralli', '', NULL, NULL, NULL),
    (1, 'Siyah Samsung Galaxy telefon', 'Telefon', 'Samsung', 'Galaxy S23', 'Siyah', 'Yemekhane', 6, 13, 'A', 7, 'Ekranın sol üst köşesinde çatlak, siyah kılıf', '', NULL, NULL, NULL),
    (1, 'iPhone 13', 'Telefon', 'Apple', 'iPhone 13', 'Beyaz', 'Amfi 1', 7, 12, 'A', 9, 'Şeffaf kılıflı, ekranı sağlam', '', NULL, NULL, NULL),
    (0, 'Mavi şemsiye', 'Aksesuar', '', '', 'Mavi', 'Kütüphane', 6, 9, 'B', 8, 'Katlanır, saplı', '', NULL, NULL, NULL),
    (0, 'Şeffaf şemsiye', 'Aksesuar', '', '', 'Şeffaf', 'Ana giriş', 5, 18, 'B', 6, 'Beyaz saplı', '', NULL, NULL, NULL),
    (1, 'Zarf içinde para', 'Para', '', '', 'Beyaz', 'Danışma', 4, 16, 'A', 8, 'Kapalı zarf, danışmaya bırakıldı', '', NULL, NULL, NULL),
    (0, 'Yeşil sırt çantası', 'Çanta ve valiz', 'Quechua', 'NH100', 'Yeşil', 'Kütüphane', 4, 10, 'C', 2, 'Yan cebinde mavi suluk var', '', NULL, NULL, NULL),
    (1, 'USB bellek', 'Elektronik', 'SanDisk', 'Ultra 64 GB', 'Siyah', 'Spor salonu', 3, 12, 'D', 1, 'Kırmızı ipli', '', NULL, NULL, NULL),
    (0, 'Siyah eldiven', 'Giyim', '', '', 'Siyah', 'Otopark', 2, 8, 'B', 7, 'Deri, tek çift', '', NULL, NULL, NULL),
    (1, 'Samsung kablosuz kulaklık', 'Elektronik', 'Samsung', 'Galaxy Buds2', 'Beyaz', 'Koridor', 2, 16, 'D', 2, 'Şarj kutusuyla birlikte', '', NULL, NULL, NULL),
    (1, 'Bordo kadın cüzdanı', 'Cüzdan', 'Vakko', '', 'Bordo', 'Amfi 1', 1, 14, 'C', 3, 'Fermuarlı, içinde fotoğraf var', '', NULL, NULL, NULL),
    (0, 'Roman kitabı', 'Kitap ve kırtasiye', '', '', 'Mavi', 'Yemekhane', 1, 17, 'C', 4, 'Arasında ayraç var', '', NULL, NULL, NULL),
    (0, 'Siyah şapka', 'Giyim', 'New Era', '9Forty', 'Siyah', 'Bahçe', 0, 9, 'D', 3, 'Ayarlanabilir arka bant', '', NULL, NULL, NULL);

-- WITH o AS (...): sorgunun içinde kullanılan, adı "o" olan ara sonuç. Bulunma tarihini hesaplar.
-- Bugünün örneği henüz gelmemiş bir saate denk gelirse beş dakika öncesi kullanılır (gelecek tarih yasak).
-- ROW_NUMBER: her yılın eşyalarına tarih sırasına göre 1, 2, 3... numarası verir (BLB-2026-0001).
INSERT INTO Esyalar
    (KayitNo, KayitTarihi, Degerli, Ad, BulunmaTarihi, KategoriId, Marka, Model, Renk, SeriNo, KonumId, BulanKisi, BulanTelefon,
     FizikselDurum, AyirtEdiciOzellikler, Aciklama, BolmeId, DepoGirisTarihi,
     Durum, TeslimAlanAdSoyad, TeslimAlanKimlikNo, TeslimAlanTelefon, TeslimAciklamasi, TeslimEdenGorevli, TeslimTarihi)
WITH o AS
(
    SELECT t.*, IF(t.Tarih > NOW(), NOW() - INTERVAL 5 MINUTE, t.Tarih) AS Bulunma
    FROM (SELECT Ornek.*, TIMESTAMP(CURDATE()) - INTERVAL GunOnce DAY + INTERVAL Saat HOUR + INTERVAL 20 MINUTE AS Tarih FROM Ornek) t
)
SELECT
    CONCAT('BLB-', YEAR(o.Bulunma), '-', LPAD(ROW_NUMBER() OVER (PARTITION BY YEAR(o.Bulunma) ORDER BY o.Bulunma, o.Ad), 4, '0')),
    o.Bulunma, o.Degerli, o.Ad, o.Bulunma, k.Id, o.Marka, o.Model, o.Renk, o.SeriNo, y.Id, 'Güvenlik görevlisi', '',
    'Kullanılmış, sağlam', o.Ozellik, '', b.Id, IF(b.Id IS NULL, NULL, o.Bulunma),
    IF(o.TeslimGun IS NULL, 0, 1),
    o.TeslimAlan, o.KimlikNo,
    IF(o.TeslimGun IS NULL, NULL, '0500 000 00 00'),
    IF(o.TeslimGun IS NULL, NULL, 'Eşyanın özelliklerini doğru tarif etti.'),
    IF(o.TeslimGun IS NULL, NULL, 'Danışma ve Güvenlik Birimi (Görevli)'),
    o.Bulunma + INTERVAL o.TeslimGun DAY + INTERVAL 35 MINUTE
FROM o
JOIN Kategoriler k ON k.Ad = o.Kategori
JOIN Konumlar y ON y.Ad = o.Konum
LEFT JOIN DepoBolmeleri b ON b.Dolap = o.Dolap AND b.No = o.No
ORDER BY o.Bulunma, o.Ad;

DROP TEMPORARY TABLE Ornek;

-- Eşyaların geçmişi. Tur: 0 = eşya eklendi, 4 = teslim edildi, 5 = depo değişti (IslemTuru enum'undaki sıra).
INSERT INTO IslemKayitlari (Tarih, Tur, Aciklama, EsyaId)
SELECT x.Tarih, x.Tur, x.Aciklama, x.EsyaId
FROM
(
    SELECT e.BulunmaTarihi AS Tarih, 0 AS Tur, CONCAT(e.KayitNo, ' • ', e.Ad, ' kaydedildi.') AS Aciklama, e.Id AS EsyaId FROM Esyalar e
    UNION ALL
    SELECT e.DepoGirisTarihi, 5, CONCAT(e.KayitNo, ' ', b.Dolap, LPAD(b.No, 2, '0'), ' bölmesine yerleştirildi.'), e.Id
    FROM Esyalar e JOIN DepoBolmeleri b ON b.Id = e.BolmeId
    UNION ALL
    SELECT e.TeslimTarihi, 4, CONCAT(e.KayitNo, ' • ', e.Ad, ' sahibine teslim edildi.'), e.Id FROM Esyalar e WHERE e.Durum = 1
) x
ORDER BY x.Tarih, x.EsyaId, x.Tur;

/* ---------- Kayıp bildirimleri ---------- */
CREATE TEMPORARY TABLE OrnekBildirim
(
    Kisi VARCHAR(200), EsyaAdi VARCHAR(200), Kategori VARCHAR(60), Marka VARCHAR(200), Model VARCHAR(200), Renk VARCHAR(200),
    Konum VARCHAR(60), GunOnce INT, Aciklama VARCHAR(2000), Ozellik VARCHAR(2000)
);

INSERT INTO OrnekBildirim (Kisi, EsyaAdi, Kategori, Marka, Model, Renk, Konum, GunOnce, Aciklama, Ozellik) VALUES
    ('Ayla Tunçbilek', 'Samsung telefon', 'Telefon', 'Samsung', 'Galaxy S23', 'Siyah', 'Yemekhane', 6, 'Siyah kılıf içinde, ekranın köşesinde çatlak var', 'Ekranın sol üst köşesi çatlak'),
    ('Onur Keskinoğlu', 'Gümüş bileklik', 'Takı ve mücevher', 'Pandora', 'Moments', 'Gümüş', 'Yemekhane', 15, 'Üzerinde yıldız charm bulunan bileklik', 'Üç adet yıldız'),
    ('Pelin Sarıkaya', 'Dizüstü bilgisayar', 'Bilgisayar ve tablet', 'Lenovo', 'ThinkPad E14', 'Siyah', 'Koridor', 13, 'Kapağında gezegen çıkartması olan bilgisayar', 'Gezegen çıkartması'),
    ('Volkan Ersoylu', 'Yeşil çanta', 'Çanta ve valiz', 'Quechua', '', 'Yeşil', 'Kütüphane', 5, 'Yan cebinde suluk olan sırt çantası', ''),
    ('Gizem Altunay', 'Güneş gözlüğü', 'Gözlük', 'Vogue', '', 'Kahverengi', 'Otopark', 20, 'Kemik çerçeveli', ''),
    ('Cem Bozdağlı', 'Bisiklet kaskı', 'Diğer', '', '', 'Sarı', 'Bahçe', 7, 'Yan tarafı çizik', '');

INSERT INTO KayipBildirimleri
    (BildirimNo, BildirenAdSoyad, Telefon, Eposta, EsyaAdi, KategoriId, Marka, Model, Renk, KonumId, KaybolmaTarihi,
     AyirtEdiciOzellikler, Aciklama, KayitTarihi)
WITH b AS
(
    SELECT OrnekBildirim.*, TIMESTAMP(CURDATE()) - INTERVAL GunOnce DAY + INTERVAL 10 HOUR + INTERVAL 20 MINUTE AS Tarih
    FROM OrnekBildirim
)
SELECT
    CONCAT('KYP-', YEAR(b.Tarih), '-', LPAD(ROW_NUMBER() OVER (PARTITION BY YEAR(b.Tarih) ORDER BY b.Tarih), 4, '0')),
    b.Kisi, '0500 000 00 00', 'ornek@bulbi.test', b.EsyaAdi, k.Id, b.Marka, b.Model, b.Renk, y.Id, b.Tarih, b.Ozellik, b.Aciklama, b.Tarih
FROM b
JOIN Kategoriler k ON k.Ad = b.Kategori
JOIN Konumlar y ON y.Ad = b.Konum
ORDER BY b.Tarih;

DROP TEMPORARY TABLE OrnekBildirim;

COMMIT;

SELECT (SELECT COUNT(*) FROM Esyalar)           AS EsyaSayisi,             -- 36 olmalı
       (SELECT COUNT(*) FROM KayipBildirimleri) AS KayipBildirimiSayisi,   -- 6 olmalı
       (SELECT COUNT(*) FROM DepoBolmeleri)     AS BolmeSayisi;            -- 48 olmalı
