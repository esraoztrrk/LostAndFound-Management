/* ============================================================================
   BULBİ - Kayıp Eşya Yönetim Sistemi
   1. BETİK: tabloları ve tablolar arası ilişkileri oluşturur.

   MySQL 8.0.16 ve sonrası gerekir (daha eski sürümler CHECK kurallarını uygulamaz).

   Nasıl çalıştırılır: MySQL Workbench'te BOŞ bir veritabanını çift tıklayıp seçin,
   bu dosyayı açıp şimşek düğmesine basın. Sonra 02_ornek_veri.sql'i çalıştırın.

   Kısaltmalar:  PK = birincil anahtar   FK = yabancı anahtar (başka tabloya bağ)
                 UQ = aynısı iki kez olamaz   CK = değerin uyması gereken kural
   ============================================================================ */
SET NAMES utf8mb4;   -- Türkçe harfler bozulmadan gitsin

-- Yeni tablolar Türkçe harf kurallarını kullansın (örneğin "ı" ile "i" ayrı harflerdir).
ALTER DATABASE CHARACTER SET utf8mb4 COLLATE utf8mb4_turkish_ci;

/* ---------- Tanım tabloları ---------- */

CREATE TABLE Kategoriler
(
    Id INT         NOT NULL AUTO_INCREMENT,   -- AUTO_INCREMENT: numarayı MySQL kendisi verir
    Ad VARCHAR(60) NOT NULL,
    CONSTRAINT PK_Kategoriler PRIMARY KEY (Id),
    CONSTRAINT UQ_Kategoriler_Ad UNIQUE (Ad)
);

CREATE TABLE Konumlar
(
    Id INT         NOT NULL AUTO_INCREMENT,
    Ad VARCHAR(60) NOT NULL,
    CONSTRAINT PK_Konumlar PRIMARY KEY (Id),
    CONSTRAINT UQ_Konumlar_Ad UNIQUE (Ad)
);

CREATE TABLE DepoBolmeleri
(
    Id    INT         NOT NULL AUTO_INCREMENT,
    Dolap VARCHAR(10) NOT NULL,
    No    INT         NOT NULL,
    CONSTRAINT PK_DepoBolmeleri PRIMARY KEY (Id),
    CONSTRAINT UQ_DepoBolmeleri UNIQUE (Dolap, No),   -- aynı dolapta aynı numara iki kez olamaz
    CONSTRAINT CK_DepoBolmeleri_No CHECK (No BETWEEN 1 AND 99)
);

CREATE TABLE Kullanicilar
(
    Id           INT           NOT NULL AUTO_INCREMENT,
    -- Kullanıcı adında "ADMIN" ile "admin" aynı sayılsın diye Türkçe yerine genel harf kuralı seçildi.
    KullaniciAdi VARCHAR(50)   CHARACTER SET utf8mb4 COLLATE utf8mb4_unicode_ci NOT NULL,
    Rol          TINYINT       NOT NULL,   -- 0 Görevli, 1 Yönetici
    Tuz          VARBINARY(16) NOT NULL,
    SifreOzeti   VARBINARY(32) NOT NULL,   -- şifrenin kendisi hiçbir yerde saklanmaz
    CONSTRAINT PK_Kullanicilar PRIMARY KEY (Id),
    CONSTRAINT UQ_Kullanicilar_Ad UNIQUE (KullaniciAdi),
    CONSTRAINT CK_Kullanicilar_Rol CHECK (Rol IN (0, 1))
);

CREATE TABLE KurumAyarlari
(
    Id                      INT          NOT NULL,
    KurumAdi                VARCHAR(200) NOT NULL,
    Adres                   VARCHAR(500) NOT NULL DEFAULT '',
    Telefon                 VARCHAR(50)  NOT NULL DEFAULT '',
    GorevliAdi              VARCHAR(200) NOT NULL,
    Logo                    LONGBLOB     NULL,
    SaklamaSuresiGun        INT          NOT NULL DEFAULT 60,
    IlkUyariGun             INT          NOT NULL DEFAULT 7,
    IkinciUyariGun          INT          NOT NULL DEFAULT 30,
    OtomatikKilitDakika     INT          NOT NULL DEFAULT 10,
    KisiselBilgileriMaskele BOOLEAN      NOT NULL DEFAULT TRUE,
    CONSTRAINT PK_KurumAyarlari PRIMARY KEY (Id),
    CONSTRAINT CK_KurumAyarlari_TekSatir CHECK (Id = 1),
    CONSTRAINT CK_KurumAyarlari_Sureler CHECK (IlkUyariGun >= 1 AND IlkUyariGun < IkinciUyariGun AND IkinciUyariGun < SaklamaSuresiGun)
);

/* ---------- Ana tablo: bulunan eşyalar ----------
   DegerliEsya ve StandartEsya sınıflarının ikisi de bu tabloda durur.
   "Degerli" sütunu satırın hangi sınıfa ait olduğunu söyler.                       */

CREATE TABLE Esyalar
(
    Id                   INT           NOT NULL AUTO_INCREMENT,
    KayitNo              VARCHAR(20)   NOT NULL,
    KayitTarihi          DATETIME(6)   NOT NULL,
    Degerli              BOOLEAN       NOT NULL,
    Ad                   VARCHAR(200)  NOT NULL,
    BulunmaTarihi        DATETIME(6)   NOT NULL,
    KategoriId           INT           NOT NULL,
    Marka                VARCHAR(200)  NOT NULL,
    Model                VARCHAR(200)  NOT NULL,
    Renk                 VARCHAR(200)  NOT NULL,
    SeriNo               VARCHAR(200)  NOT NULL,
    KonumId              INT           NOT NULL,
    BulanKisi            VARCHAR(200)  NOT NULL,
    BulanTelefon         VARCHAR(50)   NOT NULL,
    FizikselDurum        VARCHAR(200)  NOT NULL,
    AyirtEdiciOzellikler VARCHAR(2000) NOT NULL,
    Aciklama             VARCHAR(2000) NOT NULL,
    Fotograf             LONGBLOB      NULL,
    BolmeId              INT           NULL,
    DepoGirisTarihi      DATETIME(6)   NULL,

    Durum                TINYINT       NOT NULL DEFAULT 0,   -- 0 Bulundu, 1 Teslim Edildi
    TeslimAlanAdSoyad    VARCHAR(200)  NULL,
    TeslimAlanKimlikNo   VARCHAR(50)   NULL,
    TeslimAlanTelefon    VARCHAR(50)   NULL,
    TeslimAciklamasi     VARCHAR(2000) NULL,
    TeslimEdenGorevli    VARCHAR(200)  NULL,
    TeslimTarihi         DATETIME(6)   NULL,

    Silindi              BOOLEAN       NOT NULL DEFAULT FALSE,   -- TRUE = geri dönüşüm kutusunda

    CONSTRAINT PK_Esyalar PRIMARY KEY (Id),
    CONSTRAINT UQ_Esyalar_KayitNo UNIQUE (KayitNo),
    -- Bir bölmede aynı anda tek eşya durabilir. MySQL'de UNIQUE, boş (NULL) değerleri saymaz;
    -- bu yüzden bölmesi olmayan birden çok eşya olabilir.
    CONSTRAINT UQ_Esyalar_Bolme UNIQUE (BolmeId),

    CONSTRAINT FK_Esyalar_Kategoriler   FOREIGN KEY (KategoriId) REFERENCES Kategoriler (Id),
    CONSTRAINT FK_Esyalar_Konumlar      FOREIGN KEY (KonumId)    REFERENCES Konumlar (Id),
    CONSTRAINT FK_Esyalar_DepoBolmeleri FOREIGN KEY (BolmeId)    REFERENCES DepoBolmeleri (Id),

    -- Aşağıdaki kurallar programdaki iş kurallarının ikinci kapısıdır. Programı atlayıp doğrudan
    -- veritabanına yazan biri de aynı kurallara takılır.
    CONSTRAINT CK_Esyalar_AdDolu CHECK (CHAR_LENGTH(TRIM(Ad)) > 0),
    CONSTRAINT CK_Esyalar_TeslimBilgisi CHECK
    (
        (Durum = 0 AND TeslimTarihi IS NULL AND TeslimAlanAdSoyad IS NULL AND TeslimAlanKimlikNo IS NULL)
        OR
        (Durum = 1 AND TeslimTarihi IS NOT NULL AND TeslimTarihi >= BulunmaTarihi AND TeslimAlanAdSoyad IS NOT NULL
                   AND BolmeId IS NULL AND Silindi = 0)
    ),
    CONSTRAINT CK_Esyalar_DegerliKimlik CHECK (Durum = 0 OR Degerli = 0 OR TeslimAlanKimlikNo IS NOT NULL),
    CONSTRAINT CK_Esyalar_SilinenBolme CHECK (Silindi = 0 OR BolmeId IS NULL)
);

CREATE INDEX IX_Esyalar_BulunmaTarihi ON Esyalar (BulunmaTarihi);

/* ---------- Kayıp bildirimleri ---------- */

CREATE TABLE KayipBildirimleri
(
    Id                   INT           NOT NULL AUTO_INCREMENT,
    BildirimNo           VARCHAR(20)   NOT NULL,
    BildirenAdSoyad      VARCHAR(200)  NOT NULL,
    Telefon              VARCHAR(50)   NOT NULL,
    Eposta               VARCHAR(200)  NOT NULL,
    EsyaAdi              VARCHAR(200)  NOT NULL,
    KategoriId           INT           NULL,
    Marka                VARCHAR(200)  NOT NULL,
    Model                VARCHAR(200)  NOT NULL,
    Renk                 VARCHAR(200)  NOT NULL,
    KonumId              INT           NULL,
    KaybolmaTarihi       DATETIME(6)   NOT NULL,
    AyirtEdiciOzellikler VARCHAR(2000) NOT NULL,
    Aciklama             VARCHAR(2000) NOT NULL,
    Fotograf             LONGBLOB      NULL,
    KayitTarihi          DATETIME(6)   NOT NULL,
    Kapali               BOOLEAN       NOT NULL DEFAULT FALSE,
    KapanmaTarihi        DATETIME(6)   NULL,
    KapanmaNedeni        VARCHAR(500)  NOT NULL DEFAULT '',
    CONSTRAINT PK_KayipBildirimleri PRIMARY KEY (Id),
    CONSTRAINT UQ_KayipBildirimleri_No UNIQUE (BildirimNo),
    CONSTRAINT FK_KayipBildirimleri_Kategoriler FOREIGN KEY (KategoriId) REFERENCES Kategoriler (Id),
    CONSTRAINT FK_KayipBildirimleri_Konumlar    FOREIGN KEY (KonumId)    REFERENCES Konumlar (Id)
);

/* ---------- Eşyaya bağlı kayıtlar (bir eşyanın BİRDEN ÇOK işlemi ve bildirimi olabilir) ---------- */

CREATE TABLE ReddedilenEslesmeler
(
    Id               INT NOT NULL AUTO_INCREMENT,
    KayipBildirimiId INT NOT NULL,
    EsyaId           INT NOT NULL,
    CONSTRAINT PK_ReddedilenEslesmeler PRIMARY KEY (Id),
    CONSTRAINT UQ_ReddedilenEslesmeler UNIQUE (KayipBildirimiId, EsyaId),
    CONSTRAINT FK_Red_KayipBildirimleri FOREIGN KEY (KayipBildirimiId) REFERENCES KayipBildirimleri (Id),
    CONSTRAINT FK_Red_Esyalar           FOREIGN KEY (EsyaId)           REFERENCES Esyalar (Id)
);

CREATE TABLE SilinenEsyalar
(
    Id            INT         NOT NULL AUTO_INCREMENT,
    EsyaId        INT         NOT NULL,
    SilinmeTarihi DATETIME(6) NOT NULL,
    EskiBolmeKodu VARCHAR(20) NULL,
    CONSTRAINT PK_SilinenEsyalar PRIMARY KEY (Id),
    CONSTRAINT UQ_SilinenEsyalar_Esya UNIQUE (EsyaId),
    CONSTRAINT FK_SilinenEsyalar_Esyalar FOREIGN KEY (EsyaId) REFERENCES Esyalar (Id)
);

CREATE TABLE IslemKayitlari
(
    Id       INT          NOT NULL AUTO_INCREMENT,
    Tarih    DATETIME(6)  NOT NULL,
    Tur      TINYINT      NOT NULL,   -- IslemTuru enum'undaki sıra
    Aciklama VARCHAR(500) NOT NULL,
    EsyaId   INT          NULL,
    CONSTRAINT PK_IslemKayitlari PRIMARY KEY (Id),
    CONSTRAINT FK_IslemKayitlari_Esyalar FOREIGN KEY (EsyaId) REFERENCES Esyalar (Id)
);

CREATE TABLE Bildirimler
(
    Id               INT          NOT NULL AUTO_INCREMENT,
    Tarih            DATETIME(6)  NOT NULL,
    Tur              TINYINT      NOT NULL,   -- BildirimTuru enum'undaki sıra
    Baslik           VARCHAR(200) NOT NULL,
    Mesaj            VARCHAR(500) NOT NULL,
    Okundu           BOOLEAN      NOT NULL DEFAULT FALSE,
    EsyaId           INT          NULL,
    KayipBildirimiId INT          NULL,
    Anahtar          VARCHAR(100) NOT NULL,
    CONSTRAINT PK_Bildirimler PRIMARY KEY (Id),
    CONSTRAINT UQ_Bildirimler_Anahtar UNIQUE (Anahtar),   -- aynı uyarı iki kez oluşmaz
    CONSTRAINT FK_Bildirimler_Esyalar           FOREIGN KEY (EsyaId)           REFERENCES Esyalar (Id),
    CONSTRAINT FK_Bildirimler_KayipBildirimleri FOREIGN KEY (KayipBildirimiId) REFERENCES KayipBildirimleri (Id)
);

/* ---------- Programın açılması için gereken tek satırlık ayar kaydı ---------- */
INSERT INTO KurumAyarlari (Id, KurumAdi, GorevliAdi)
VALUES (1, 'Üniversite Kayıp Eşya Birimi', 'Danışma ve Güvenlik Birimi');
