/* ============================================================================
   BULBİ - Kayıp Eşya Yönetim Sistemi
   1. BETİK: tabloları ve tablolar arası ilişkileri oluşturur.

   Nasıl çalıştırılır: SQL Server Management Studio'da BOŞ bir veritabanı seçin,
   bu dosyayı açıp "Execute" düğmesine basın. Sonra 02_ornek_veri.sql'i çalıştırın.

   Kısaltmalar:  PK = birincil anahtar   FK = yabancı anahtar (başka tabloya bağ)
                 UQ = aynısı iki kez olamaz   CK = değerin uyması gereken kural
   ============================================================================ */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* ---------- Tanım tabloları ---------- */

CREATE TABLE dbo.Kategoriler
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kategoriler PRIMARY KEY,
    Ad NVARCHAR(60)      NOT NULL CONSTRAINT UQ_Kategoriler_Ad UNIQUE
);

CREATE TABLE dbo.Konumlar
(
    Id INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Konumlar PRIMARY KEY,
    Ad NVARCHAR(60)      NOT NULL CONSTRAINT UQ_Konumlar_Ad UNIQUE
);

CREATE TABLE dbo.DepoBolmeleri
(
    Id    INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_DepoBolmeleri PRIMARY KEY,
    Dolap NVARCHAR(10)      NOT NULL,
    No    INT               NOT NULL CONSTRAINT CK_DepoBolmeleri_No CHECK (No BETWEEN 1 AND 99),
    CONSTRAINT UQ_DepoBolmeleri UNIQUE (Dolap, No)   -- aynı dolapta aynı numara iki kez olamaz
);

CREATE TABLE dbo.Kullanicilar
(
    Id           INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Kullanicilar PRIMARY KEY,
    KullaniciAdi NVARCHAR(50)      NOT NULL CONSTRAINT UQ_Kullanicilar_Ad UNIQUE,
    Rol          TINYINT           NOT NULL CONSTRAINT CK_Kullanicilar_Rol CHECK (Rol IN (0, 1)),  -- 0 Görevli, 1 Yönetici
    Tuz          VARBINARY(16)     NOT NULL,
    SifreOzeti   VARBINARY(32)     NOT NULL   -- şifrenin kendisi hiçbir yerde saklanmaz
);

CREATE TABLE dbo.KurumAyarlari
(
    Id                      INT            NOT NULL CONSTRAINT PK_KurumAyarlari PRIMARY KEY
                                                    CONSTRAINT CK_KurumAyarlari_TekSatir CHECK (Id = 1),
    KurumAdi                NVARCHAR(200)  NOT NULL,
    Adres                   NVARCHAR(500)  NOT NULL CONSTRAINT DF_Ayar_Adres DEFAULT N'',
    Telefon                 NVARCHAR(50)   NOT NULL CONSTRAINT DF_Ayar_Telefon DEFAULT N'',
    GorevliAdi              NVARCHAR(200)  NOT NULL,
    Logo                    VARBINARY(MAX) NULL,
    SaklamaSuresiGun        INT            NOT NULL CONSTRAINT DF_Ayar_Saklama DEFAULT 60,
    IlkUyariGun             INT            NOT NULL CONSTRAINT DF_Ayar_Uyari1 DEFAULT 7,
    IkinciUyariGun          INT            NOT NULL CONSTRAINT DF_Ayar_Uyari2 DEFAULT 30,
    OtomatikKilitDakika     INT            NOT NULL CONSTRAINT DF_Ayar_Kilit DEFAULT 10,
    KisiselBilgileriMaskele BIT            NOT NULL CONSTRAINT DF_Ayar_Maske DEFAULT 1,
    CONSTRAINT CK_KurumAyarlari_Sureler CHECK (IlkUyariGun >= 1 AND IlkUyariGun < IkinciUyariGun AND IkinciUyariGun < SaklamaSuresiGun)
);
GO

/* ---------- Ana tablo: bulunan eşyalar ----------
   DegerliEsya ve StandartEsya sınıflarının ikisi de bu tabloda durur.
   "Degerli" sütunu satırın hangi sınıfa ait olduğunu söyler.                       */

CREATE TABLE dbo.Esyalar
(
    Id                   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Esyalar PRIMARY KEY,
    KayitNo              NVARCHAR(20)      NOT NULL CONSTRAINT UQ_Esyalar_KayitNo UNIQUE,
    KayitTarihi          DATETIME2         NOT NULL,
    Degerli              BIT               NOT NULL,
    Ad                   NVARCHAR(200)     NOT NULL,
    BulunmaTarihi        DATETIME2         NOT NULL,
    KategoriId           INT               NOT NULL CONSTRAINT FK_Esyalar_Kategoriler REFERENCES dbo.Kategoriler (Id),
    Marka                NVARCHAR(200)     NOT NULL,
    Model                NVARCHAR(200)     NOT NULL,
    Renk                 NVARCHAR(200)     NOT NULL,
    SeriNo               NVARCHAR(200)     NOT NULL,
    KonumId              INT               NOT NULL CONSTRAINT FK_Esyalar_Konumlar REFERENCES dbo.Konumlar (Id),
    BulanKisi            NVARCHAR(200)     NOT NULL,
    BulanTelefon         NVARCHAR(50)      NOT NULL,
    FizikselDurum        NVARCHAR(200)     NOT NULL,
    AyirtEdiciOzellikler NVARCHAR(2000)    NOT NULL,
    Aciklama             NVARCHAR(2000)    NOT NULL,
    Fotograf             VARBINARY(MAX)    NULL,
    BolmeId              INT               NULL     CONSTRAINT FK_Esyalar_DepoBolmeleri REFERENCES dbo.DepoBolmeleri (Id),
    DepoGirisTarihi      DATETIME2         NULL,

    Durum                TINYINT           NOT NULL CONSTRAINT DF_Esyalar_Durum DEFAULT 0,   -- 0 Bulundu, 1 Teslim Edildi
    TeslimAlanAdSoyad    NVARCHAR(200)     NULL,
    TeslimAlanKimlikNo   NVARCHAR(50)      NULL,
    TeslimAlanTelefon    NVARCHAR(50)      NULL,
    TeslimAciklamasi     NVARCHAR(2000)    NULL,
    TeslimEdenGorevli    NVARCHAR(200)     NULL,
    TeslimTarihi         DATETIME2         NULL,

    Silindi              BIT               NOT NULL CONSTRAINT DF_Esyalar_Silindi DEFAULT 0,  -- 1 = geri dönüşüm kutusunda

    -- Aşağıdaki kurallar programdaki iş kurallarının ikinci kapısıdır. Programı atlayıp doğrudan
    -- veritabanına yazan biri de aynı kurallara takılır.
    CONSTRAINT CK_Esyalar_AdDolu CHECK (LEN(LTRIM(Ad)) > 0),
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

-- Bir bölmede aynı anda tek eşya durabilir. Bölmesi olmayan (NULL) eşyalar bu kuralın dışındadır.
CREATE UNIQUE INDEX UQ_Esyalar_Bolme ON dbo.Esyalar (BolmeId) WHERE BolmeId IS NOT NULL;
CREATE INDEX IX_Esyalar_BulunmaTarihi ON dbo.Esyalar (BulunmaTarihi);
GO

/* ---------- Kayıp bildirimleri ---------- */

CREATE TABLE dbo.KayipBildirimleri
(
    Id                   INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_KayipBildirimleri PRIMARY KEY,
    BildirimNo           NVARCHAR(20)      NOT NULL CONSTRAINT UQ_KayipBildirimleri_No UNIQUE,
    BildirenAdSoyad      NVARCHAR(200)     NOT NULL,
    Telefon              NVARCHAR(50)      NOT NULL,
    Eposta               NVARCHAR(200)     NOT NULL,
    EsyaAdi              NVARCHAR(200)     NOT NULL,
    KategoriId           INT               NULL     CONSTRAINT FK_KayipBildirimleri_Kategoriler REFERENCES dbo.Kategoriler (Id),
    Marka                NVARCHAR(200)     NOT NULL,
    Model                NVARCHAR(200)     NOT NULL,
    Renk                 NVARCHAR(200)     NOT NULL,
    KonumId              INT               NULL     CONSTRAINT FK_KayipBildirimleri_Konumlar REFERENCES dbo.Konumlar (Id),
    KaybolmaTarihi       DATETIME2         NOT NULL,
    AyirtEdiciOzellikler NVARCHAR(2000)    NOT NULL,
    Aciklama             NVARCHAR(2000)    NOT NULL,
    Fotograf             VARBINARY(MAX)    NULL,
    KayitTarihi          DATETIME2         NOT NULL,
    Kapali               BIT               NOT NULL CONSTRAINT DF_KayipBildirimleri_Kapali DEFAULT 0,
    KapanmaTarihi        DATETIME2         NULL,
    KapanmaNedeni        NVARCHAR(500)     NOT NULL CONSTRAINT DF_KayipBildirimleri_Neden DEFAULT N''
);
GO

/* ---------- Eşyaya bağlı kayıtlar (bir eşyanın BİRDEN ÇOK işlemi ve bildirimi olabilir) ---------- */

CREATE TABLE dbo.ReddedilenEslesmeler
(
    Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_ReddedilenEslesmeler PRIMARY KEY,
    KayipBildirimiId INT               NOT NULL CONSTRAINT FK_Red_KayipBildirimleri REFERENCES dbo.KayipBildirimleri (Id),
    EsyaId           INT               NOT NULL CONSTRAINT FK_Red_Esyalar REFERENCES dbo.Esyalar (Id),
    CONSTRAINT UQ_ReddedilenEslesmeler UNIQUE (KayipBildirimiId, EsyaId)
);

CREATE TABLE dbo.SilinenEsyalar
(
    Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_SilinenEsyalar PRIMARY KEY,
    EsyaId        INT               NOT NULL CONSTRAINT FK_SilinenEsyalar_Esyalar REFERENCES dbo.Esyalar (Id)
                                             CONSTRAINT UQ_SilinenEsyalar_Esya UNIQUE,
    SilinmeTarihi DATETIME2         NOT NULL,
    EskiBolmeKodu NVARCHAR(20)      NULL
);

CREATE TABLE dbo.IslemKayitlari
(
    Id       INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_IslemKayitlari PRIMARY KEY,
    Tarih    DATETIME2         NOT NULL,
    Tur      TINYINT           NOT NULL,   -- IslemTuru enum'undaki sıra
    Aciklama NVARCHAR(500)     NOT NULL,
    EsyaId   INT               NULL     CONSTRAINT FK_IslemKayitlari_Esyalar REFERENCES dbo.Esyalar (Id)
);
CREATE INDEX IX_IslemKayitlari_Esya ON dbo.IslemKayitlari (EsyaId);

CREATE TABLE dbo.Bildirimler
(
    Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Bildirimler PRIMARY KEY,
    Tarih            DATETIME2         NOT NULL,
    Tur              TINYINT           NOT NULL,   -- BildirimTuru enum'undaki sıra
    Baslik           NVARCHAR(200)     NOT NULL,
    Mesaj            NVARCHAR(500)     NOT NULL,
    Okundu           BIT               NOT NULL CONSTRAINT DF_Bildirimler_Okundu DEFAULT 0,
    EsyaId           INT               NULL     CONSTRAINT FK_Bildirimler_Esyalar REFERENCES dbo.Esyalar (Id),
    KayipBildirimiId INT               NULL     CONSTRAINT FK_Bildirimler_KayipBildirimleri REFERENCES dbo.KayipBildirimleri (Id),
    Anahtar          NVARCHAR(100)     NOT NULL CONSTRAINT UQ_Bildirimler_Anahtar UNIQUE   -- aynı uyarı iki kez oluşmaz
);
GO

/* ---------- Programın açılması için gereken tek satırlık ayar kaydı ---------- */
INSERT INTO dbo.KurumAyarlari (Id, KurumAdi, GorevliAdi)
VALUES (1, N'Üniversite Kayıp Eşya Birimi', N'Danışma ve Güvenlik Birimi');
GO
