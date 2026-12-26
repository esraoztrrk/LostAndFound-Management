/* ============================================================================
   BULBİ - Kayıp Eşya Yönetim Sistemi
   2. BETİK: örnek veri. 01_tablolar.sql çalıştıktan SONRA, bir kez çalıştırın.

   Bütün kişiler, telefonlar ve numaralar uydurmadır.
   Tarihler "bugünden şu kadar gün önce" diye hesaplanır; betik ne zaman çalışırsa çalışsın
   örnekler güncel görünür.

   Giriş hesapları:  admin / Bulbi123!  (Yönetici)     gorevli / Gorevli123!  (Görevli)
   Gerçek kullanımdan önce iki şifre de Ayarlar > Güvenlik bölümünden değiştirilmelidir.
   ============================================================================ */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
SET NOCOUNT ON;
SET XACT_ABORT ON;   -- herhangi bir satır hata verirse hiçbiri kaydedilmesin
GO

BEGIN TRANSACTION;

DECLARE @Simdi DATETIME2 = SYSDATETIME();
DECLARE @Bugun DATETIME2 = CAST(@Simdi AS DATE);

INSERT INTO dbo.Kategoriler (Ad) VALUES
    (N'Elektronik'), (N'Telefon'), (N'Bilgisayar ve tablet'), (N'Cüzdan'),
    (N'Para'), (N'Takı ve mücevher'), (N'Kimlik ve belgeler'), (N'Anahtar'),
    (N'Çanta ve valiz'), (N'Giyim'), (N'Ayakkabı'), (N'Saat'),
    (N'Gözlük'), (N'Kitap ve kırtasiye'), (N'Aksesuar'), (N'Diğer');

INSERT INTO dbo.Konumlar (Ad) VALUES
    (N'Ana giriş'), (N'Danışma'), (N'Otopark'), (N'Yemekhane'), (N'Bahçe'),
    (N'Kütüphane'), (N'Koridor'), (N'Amfi 1'), (N'Laboratuvar'), (N'Spor salonu');

-- A, B, C, D dolaplarının her birine 1'den 12'ye kadar bölme (CROSS JOIN: her dolabı her numarayla eşler).
INSERT INTO dbo.DepoBolmeleri (Dolap, No)
SELECT d.Dolap, n.No
FROM (VALUES (N'A'), (N'B'), (N'C'), (N'D')) d (Dolap)
CROSS JOIN (VALUES (1), (2), (3), (4), (5), (6), (7), (8), (9), (10), (11), (12)) n (No)
ORDER BY d.Dolap, n.No;

-- Şifreler değil, PBKDF2 özetleri yazılıdır.
INSERT INTO dbo.Kullanicilar (KullaniciAdi, Rol, Tuz, SifreOzeti) VALUES
    (N'admin', 1, 0x44DD9DBE37876FD7044675DEADED9EB0, 0xC54EA2DBC9A17A6229A6E40EC070CFFBA6093589CC99E12E5184386DE86B3778),
    (N'gorevli', 0, 0x898BCE66C001AAD18BB0D47B6D0C7019, 0x215213F373D6F4177B121733E0773DCD5A83808C5C0735891F1AB576F74F8AF7);

/* ---------- Eşyalar ----------
   GunOnce / Saat : ne zaman bulundu
   Dolap / No     : hangi bölmede (teslim edilmişse NULL)
   TeslimGun      : bulunduktan kaç gün sonra teslim edildi (NULL = hâlâ bekliyor)      */
DECLARE @Ornek TABLE
(
    Degerli BIT, Ad NVARCHAR(200), Kategori NVARCHAR(60), Marka NVARCHAR(200), Model NVARCHAR(200), Renk NVARCHAR(200),
    Konum NVARCHAR(60), GunOnce INT, Saat INT, Dolap NVARCHAR(10), No INT, Ozellik NVARCHAR(2000), SeriNo NVARCHAR(200),
    TeslimGun INT, TeslimAlan NVARCHAR(200), KimlikNo NVARCHAR(50), Bulunma DATETIME2
);

INSERT INTO @Ornek (Degerli, Ad, Kategori, Marka, Model, Renk, Konum, GunOnce, Saat, Dolap, No, Ozellik, SeriNo, TeslimGun, TeslimAlan, KimlikNo) VALUES
    (1, N'Siyah cüzdan', N'Cüzdan', N'Derimod', N'Klasik', N'Siyah', N'Yemekhane', 58, 12, NULL, NULL, N'İçinde kartlık bölmesi var', N'', 4, N'Ahmet Yılmaz', N'10000000146'),
    (0, N'Lacivert mont', N'Giyim', N'Kolins', N'Kışlık', N'Lacivert', N'Kütüphane', 52, 17, NULL, NULL, N'Kapüşonlu, M beden', N'', 6, N'Baran Tekdal', NULL),
    (1, N'Huawei tablet', N'Bilgisayar ve tablet', N'Huawei', N'MatePad 11', N'Gri', N'Danışma', 47, 10, NULL, NULL, N'Siyah kılıflı', N'', 2, N'Selin Akarca', N'10000000214'),
    (1, N'JBL Bluetooth kulaklık', N'Elektronik', N'JBL', N'Tune 510BT', N'Mavi', N'Koridor', 41, 15, NULL, NULL, N'Sağ tarafında küçük çizik', N'', 5, N'Kerem Dalgıç', N'2024100587'),
    (0, N'Siyah şemsiye', N'Aksesuar', N'Zeus', N'', N'Siyah', N'Ana giriş', 36, 9, NULL, NULL, N'Otomatik açılır', N'', 1, N'Nehir Coşkun', NULL),
    (1, N'Gümüş yüzük', N'Takı ve mücevher', N'', N'', N'Gümüş', N'Amfi 1', 29, 13, NULL, NULL, N'İç yüzünde tarih yazılı', N'', 9, N'Mert Güvener', N'10000000388'),
    (0, N'Mavi sırt çantası', N'Çanta ve valiz', N'Eastpak', N'Padded', N'Mavi', N'Yemekhane', 26, 18, NULL, NULL, N'Ön gözünde rozet var', N'', 3, N'Zeynep Oral', NULL),
    (0, N'Matematik kitabı', N'Kitap ve kırtasiye', N'', N'', N'Yeşil', N'Laboratuvar', 19, 11, NULL, NULL, N'Kapağında isim etiketi yok', N'', 2, N'Arda Pekcan', NULL),
    (1, N'Casio kol saati', N'Saat', N'Casio', N'Edifice', N'Gümüş', N'Spor salonu', 15, 16, NULL, NULL, N'Metal kordonlu', N'', 4, N'Derya Solmaz', N'10000000492'),
    (1, N'Xiaomi telefon', N'Telefon', N'Xiaomi', N'Redmi Note 12', N'Mavi', N'Otopark', 11, 20, NULL, NULL, N'Şeffaf kılıflı', N'', 1, N'Okan Birsen', N'10000000528'),
    (0, N'Gri bere', N'Giyim', N'', N'', N'Gri', N'Bahçe', 8, 14, NULL, NULL, N'Yün, el örgüsü', N'', 3, N'Ceren Uysalgil', NULL),
    (0, N'Siyah termos', N'Diğer', N'Stanley', N'Classic', N'Siyah', N'Kütüphane', 5, 8, NULL, NULL, N'Kapağı çizik', N'', 2, N'Tolga Yavaşça', NULL),
    (1, N'Altın kolye', N'Takı ve mücevher', N'', N'', N'Altın', N'Danışma', 63, 12, N'A', 1, N'Kalp şeklinde ucu var', N'', NULL, NULL, NULL),
    (0, N'Bordo atkı', N'Giyim', N'', N'', N'Bordo', N'Ana giriş', 44, 18, N'B', 1, N'Püsküllü, uzun', N'', NULL, NULL, NULL),
    (1, N'Canon fotoğraf makinesi', N'Elektronik', N'Canon', N'EOS 250D', N'Siyah', N'Bahçe', 38, 15, N'A', 2, N'Boyun askısı takılı, 18-55 lens', N'DEMO-CN-250', NULL, NULL, NULL),
    (0, N'Beyaz spor ayakkabı', N'Ayakkabı', N'Adidas', N'Grand Court', N'Beyaz', N'Laboratuvar', 33, 19, N'B', 2, N'42 numara, poşet içinde', N'', NULL, NULL, NULL),
    (1, N'Araç anahtarı', N'Anahtar', N'Renault', N'', N'Siyah', N'Otopark', 28, 21, N'A', 3, N'Deri anahtarlık takılı', N'', NULL, NULL, NULL),
    (1, N'Kimlik kartlığı', N'Kimlik ve belgeler', N'', N'', N'Siyah', N'Danışma', 22, 10, N'A', 4, N'Birden fazla kart içeriyor', N'', NULL, NULL, NULL),
    (0, N'Güneş gözlüğü', N'Gözlük', N'Ray-Ban', N'Wayfarer', N'Siyah', N'Bahçe', 17, 13, N'B', 3, N'Kahverengi kılıfında', N'', NULL, NULL, NULL),
    (1, N'Gümüş bileklik', N'Takı ve mücevher', N'Pandora', N'Moments', N'Gümüş', N'Yemekhane', 14, 14, N'A', 5, N'Üzerinde üç adet yıldız charm var', N'', NULL, NULL, NULL),
    (1, N'Lenovo dizüstü bilgisayar', N'Bilgisayar ve tablet', N'Lenovo', N'ThinkPad E14', N'Siyah', N'Spor salonu', 12, 17, N'C', 1, N'Kapağında gezegen çıkartması', N'DEMO-LN-E14', NULL, NULL, NULL),
    (0, N'Kırmızı suluk', N'Diğer', N'Tupperware', N'', N'Kırmızı', N'Koridor', 10, 9, N'B', 4, N'Pipetli kapak, 750 ml', N'', NULL, NULL, NULL),
    (1, N'Apple Watch', N'Saat', N'Apple', N'Watch SE', N'Siyah', N'Kütüphane', 9, 11, N'A', 6, N'Siyah silikon kordon', N'', NULL, NULL, NULL),
    (0, N'Çizgili defter', N'Kitap ve kırtasiye', N'Mynote', N'', N'Turuncu', N'Laboratuvar', 8, 15, N'B', 5, N'Yarısı dolu, spiralli', N'', NULL, NULL, NULL),
    (1, N'Siyah Samsung Galaxy telefon', N'Telefon', N'Samsung', N'Galaxy S23', N'Siyah', N'Yemekhane', 6, 13, N'A', 7, N'Ekranın sol üst köşesinde çatlak, siyah kılıf', N'', NULL, NULL, NULL),
    (1, N'iPhone 13', N'Telefon', N'Apple', N'iPhone 13', N'Beyaz', N'Amfi 1', 7, 12, N'A', 9, N'Şeffaf kılıflı, ekranı sağlam', N'', NULL, NULL, NULL),
    (0, N'Mavi şemsiye', N'Aksesuar', N'', N'', N'Mavi', N'Kütüphane', 6, 9, N'B', 8, N'Katlanır, saplı', N'', NULL, NULL, NULL),
    (0, N'Şeffaf şemsiye', N'Aksesuar', N'', N'', N'Şeffaf', N'Ana giriş', 5, 18, N'B', 6, N'Beyaz saplı', N'', NULL, NULL, NULL),
    (1, N'Zarf içinde para', N'Para', N'', N'', N'Beyaz', N'Danışma', 4, 16, N'A', 8, N'Kapalı zarf, danışmaya bırakıldı', N'', NULL, NULL, NULL),
    (0, N'Yeşil sırt çantası', N'Çanta ve valiz', N'Quechua', N'NH100', N'Yeşil', N'Kütüphane', 4, 10, N'C', 2, N'Yan cebinde mavi suluk var', N'', NULL, NULL, NULL),
    (1, N'USB bellek', N'Elektronik', N'SanDisk', N'Ultra 64 GB', N'Siyah', N'Spor salonu', 3, 12, N'D', 1, N'Kırmızı ipli', N'', NULL, NULL, NULL),
    (0, N'Siyah eldiven', N'Giyim', N'', N'', N'Siyah', N'Otopark', 2, 8, N'B', 7, N'Deri, tek çift', N'', NULL, NULL, NULL),
    (1, N'Samsung kablosuz kulaklık', N'Elektronik', N'Samsung', N'Galaxy Buds2', N'Beyaz', N'Koridor', 2, 16, N'D', 2, N'Şarj kutusuyla birlikte', N'', NULL, NULL, NULL),
    (1, N'Bordo kadın cüzdanı', N'Cüzdan', N'Vakko', N'', N'Bordo', N'Amfi 1', 1, 14, N'C', 3, N'Fermuarlı, içinde fotoğraf var', N'', NULL, NULL, NULL),
    (0, N'Roman kitabı', N'Kitap ve kırtasiye', N'', N'', N'Mavi', N'Yemekhane', 1, 17, N'C', 4, N'Arasında ayraç var', N'', NULL, NULL, NULL),
    (0, N'Siyah şapka', N'Giyim', N'New Era', N'9Forty', N'Siyah', N'Bahçe', 0, 9, N'D', 3, N'Ayarlanabilir arka bant', N'', NULL, NULL, NULL);

-- Bugünün örneği henüz gelmemiş bir saate denk gelirse beş dakika öncesi kullanılır (gelecek tarih yasak).
UPDATE @Ornek SET Bulunma = DATEADD(MINUTE, 20, DATEADD(HOUR, Saat, DATEADD(DAY, -GunOnce, @Bugun)));
UPDATE @Ornek SET Bulunma = DATEADD(MINUTE, -5, @Simdi) WHERE Bulunma > @Simdi;

-- ROW_NUMBER: her yılın eşyalarına tarih sırasına göre 1, 2, 3... numarası verir (BLB-2026-0001).
INSERT INTO dbo.Esyalar
    (KayitNo, KayitTarihi, Degerli, Ad, BulunmaTarihi, KategoriId, Marka, Model, Renk, SeriNo, KonumId, BulanKisi, BulanTelefon,
     FizikselDurum, AyirtEdiciOzellikler, Aciklama, BolmeId, DepoGirisTarihi,
     Durum, TeslimAlanAdSoyad, TeslimAlanKimlikNo, TeslimAlanTelefon, TeslimAciklamasi, TeslimEdenGorevli, TeslimTarihi)
SELECT
    CONCAT(N'BLB-', YEAR(o.Bulunma), N'-', RIGHT(CONCAT(N'000', ROW_NUMBER() OVER (PARTITION BY YEAR(o.Bulunma) ORDER BY o.Bulunma, o.Ad)), 4)),
    o.Bulunma, o.Degerli, o.Ad, o.Bulunma, k.Id, o.Marka, o.Model, o.Renk, o.SeriNo, y.Id, N'Güvenlik görevlisi', N'',
    N'Kullanılmış, sağlam', o.Ozellik, N'', b.Id, CASE WHEN b.Id IS NULL THEN NULL ELSE o.Bulunma END,
    CASE WHEN o.TeslimGun IS NULL THEN 0 ELSE 1 END,
    o.TeslimAlan, o.KimlikNo,
    CASE WHEN o.TeslimGun IS NULL THEN NULL ELSE N'0500 000 00 00' END,
    CASE WHEN o.TeslimGun IS NULL THEN NULL ELSE N'Eşyanın özelliklerini doğru tarif etti.' END,
    CASE WHEN o.TeslimGun IS NULL THEN NULL ELSE N'Danışma ve Güvenlik Birimi (Görevli)' END,
    DATEADD(MINUTE, 35, DATEADD(DAY, o.TeslimGun, o.Bulunma))
FROM @Ornek o
JOIN dbo.Kategoriler k ON k.Ad = o.Kategori
JOIN dbo.Konumlar y ON y.Ad = o.Konum
LEFT JOIN dbo.DepoBolmeleri b ON b.Dolap = o.Dolap AND b.No = o.No
ORDER BY o.Bulunma, o.Ad;

-- Eşyaların geçmişi. Tur: 0 = eşya eklendi, 4 = teslim edildi, 5 = depo değişti (IslemTuru enum'undaki sıra).
INSERT INTO dbo.IslemKayitlari (Tarih, Tur, Aciklama, EsyaId)
SELECT x.Tarih, x.Tur, x.Aciklama, x.EsyaId
FROM
(
    SELECT e.BulunmaTarihi AS Tarih, 0 AS Tur, CONCAT(e.KayitNo, N' • ', e.Ad, N' kaydedildi.') AS Aciklama, e.Id AS EsyaId FROM dbo.Esyalar e
    UNION ALL
    SELECT e.DepoGirisTarihi, 5, CONCAT(e.KayitNo, N' ', b.Dolap, FORMAT(b.No, '00'), N' bölmesine yerleştirildi.'), e.Id
    FROM dbo.Esyalar e JOIN dbo.DepoBolmeleri b ON b.Id = e.BolmeId
    UNION ALL
    SELECT e.TeslimTarihi, 4, CONCAT(e.KayitNo, N' • ', e.Ad, N' sahibine teslim edildi.'), e.Id FROM dbo.Esyalar e WHERE e.Durum = 1
) x
ORDER BY x.Tarih, x.EsyaId, x.Tur;

/* ---------- Kayıp bildirimleri ---------- */
DECLARE @Bildirim TABLE
(
    Kisi NVARCHAR(200), EsyaAdi NVARCHAR(200), Kategori NVARCHAR(60), Marka NVARCHAR(200), Model NVARCHAR(200), Renk NVARCHAR(200),
    Konum NVARCHAR(60), GunOnce INT, Aciklama NVARCHAR(2000), Ozellik NVARCHAR(2000), Tarih DATETIME2
);

INSERT INTO @Bildirim (Kisi, EsyaAdi, Kategori, Marka, Model, Renk, Konum, GunOnce, Aciklama, Ozellik) VALUES
    (N'Ayla Tunçbilek', N'Samsung telefon', N'Telefon', N'Samsung', N'Galaxy S23', N'Siyah', N'Yemekhane', 6, N'Siyah kılıf içinde, ekranın köşesinde çatlak var', N'Ekranın sol üst köşesi çatlak'),
    (N'Onur Keskinoğlu', N'Gümüş bileklik', N'Takı ve mücevher', N'Pandora', N'Moments', N'Gümüş', N'Yemekhane', 15, N'Üzerinde yıldız charm bulunan bileklik', N'Üç adet yıldız'),
    (N'Pelin Sarıkaya', N'Dizüstü bilgisayar', N'Bilgisayar ve tablet', N'Lenovo', N'ThinkPad E14', N'Siyah', N'Koridor', 13, N'Kapağında gezegen çıkartması olan bilgisayar', N'Gezegen çıkartması'),
    (N'Volkan Ersoylu', N'Yeşil çanta', N'Çanta ve valiz', N'Quechua', N'', N'Yeşil', N'Kütüphane', 5, N'Yan cebinde suluk olan sırt çantası', N''),
    (N'Gizem Altunay', N'Güneş gözlüğü', N'Gözlük', N'Vogue', N'', N'Kahverengi', N'Otopark', 20, N'Kemik çerçeveli', N''),
    (N'Cem Bozdağlı', N'Bisiklet kaskı', N'Diğer', N'', N'', N'Sarı', N'Bahçe', 7, N'Yan tarafı çizik', N'');

UPDATE @Bildirim SET Tarih = DATEADD(MINUTE, 20, DATEADD(HOUR, 10, DATEADD(DAY, -GunOnce, @Bugun)));

INSERT INTO dbo.KayipBildirimleri
    (BildirimNo, BildirenAdSoyad, Telefon, Eposta, EsyaAdi, KategoriId, Marka, Model, Renk, KonumId, KaybolmaTarihi,
     AyirtEdiciOzellikler, Aciklama, KayitTarihi)
SELECT
    CONCAT(N'KYP-', YEAR(b.Tarih), N'-', RIGHT(CONCAT(N'000', ROW_NUMBER() OVER (PARTITION BY YEAR(b.Tarih) ORDER BY b.Tarih)), 4)),
    b.Kisi, N'0500 000 00 00', N'ornek@bulbi.test', b.EsyaAdi, k.Id, b.Marka, b.Model, b.Renk, y.Id, b.Tarih, b.Ozellik, b.Aciklama, b.Tarih
FROM @Bildirim b
JOIN dbo.Kategoriler k ON k.Ad = b.Kategori
JOIN dbo.Konumlar y ON y.Ad = b.Konum
ORDER BY b.Tarih;

COMMIT TRANSACTION;

SELECT (SELECT COUNT(*) FROM dbo.Esyalar)           AS EsyaSayisi,             -- 36 olmalı
       (SELECT COUNT(*) FROM dbo.KayipBildirimleri) AS KayipBildirimiSayisi,   -- 6 olmalı
       (SELECT COUNT(*) FROM dbo.DepoBolmeleri)     AS BolmeSayisi;            -- 48 olmalı
GO
