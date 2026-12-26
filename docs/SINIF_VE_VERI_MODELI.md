# Sınıf ve Veri Modeli

Şemalar [Mermaid](https://mermaid.js.org) ile yazılmıştır. GitHub bu dosyayı açınca şemaları kendiliğinden çizer.

## 1. Sınıf şeması: eşyalar

```mermaid
classDiagram
    class KayipEsya {
        <<abstract>>
        +int Id
        +string KayitNo
        +string Ad
        +DateTime BulunmaTarihi
        +string Konum
        +string? BolmeKodu
        +EsyaDurumu Durum «private set»
        +string? TeslimAlanAdSoyad
        +TeslimEt(adSoyad, kimlikNumarasi)
        +TekrarTeslimiEngelle()
        +KayitIcinDogrula()
        +TurAdi* string
        +KimlikNoZorunlu* bool
        #TeslimDogrula(kimlikNumarasi)*
    }
    class DegerliEsya {
        +KimlikNoZorunlu = true
        #TeslimDogrula(kimlikNumarasi)
    }
    class StandartEsya {
        +KimlikNoZorunlu = false
        #TeslimDogrula(kimlikNumarasi)
    }
    class EsyaDurumu {
        <<enumeration>>
        Bulundu
        TeslimEdildi
    }
    KayipEsya <|-- DegerliEsya
    KayipEsya <|-- StandartEsya
    KayipEsya --> EsyaDurumu
```

**Kalıtımı hangi iş kuralı gerektirdi?** Kural 2. İki eşya türünün bütün bilgileri aynıdır, yalnızca teslim koşulu farklıdır.
Ortak kısım `KayipEsya` sınıfında, farklı olan `TeslimDogrula` alt sınıflardadır.

## 2. Sınıf şeması: katmanlar ve depolar

```mermaid
classDiagram
    class FrmTeslimEt {
        <<Form>>
        btnTeslimEt_Click()
    }
    class EsyaServisi {
        +EsyaEkle(esya, bolmeKodu)
        +EsyaGuncelle(id, bilgiler, bolmeKodu)
        +TeslimEt(id, adSoyad, kimlikNumarasi)
        +EsyaSil(id)
    }
    class DepoServisi
    class IslemServisi
    class OturumServisi
    class IEsyaDeposu {
        <<interface>>
        +Ekle(esya)
        +Guncelle(esya)
        +Sil(id)
        +IdIleGetir(id)
        +TumunuGetir()
    }
    class SahteEsyaDeposu {
        -List~KayipEsya~ _esyalar$
    }
    class SqlEsyaDeposu {
        -SqlVeritabani _veritabani
    }
    FrmTeslimEt --> EsyaServisi : çağırır
    EsyaServisi --> IEsyaDeposu : kullanır
    EsyaServisi --> DepoServisi
    EsyaServisi --> IslemServisi
    EsyaServisi --> OturumServisi
    IEsyaDeposu <|.. SahteEsyaDeposu
    IEsyaDeposu <|.. SqlEsyaDeposu
```

**Arayüzü hangi ihtiyaç gerektirdi?** Veritabanı bilgileri sonradan verileceği için programın önce bellekte, sonra SQL Server'da çalışması gerekiyordu.
`IEsyaDeposu` sayesinde depo değişirken `EsyaServisi` ve formlar değişmez.

## 3. Teslim işleminin akışı

```mermaid
sequenceDiagram
    actor G as Görevli
    participant F as FrmTeslimEt (UI)
    participant S as EsyaServisi (BLL)
    participant E as KayipEsya (Entities)
    participant D as IEsyaDeposu (DAL)
    G->>F: Bilgileri yazar, Teslim Et
    F->>S: TeslimEt(id, adSoyad, kimlikNo)
    S->>D: IdIleGetir(id)
    D-->>S: eşya
    S->>E: TeslimEt(...)
    alt Kural çiğnendi
        E-->>S: IsKuraliHatasi
        S-->>F: IsKuraliHatasi
        F-->>G: Uyarı mesajı (hiçbir kayıt değişmez)
    else Bütün kurallar tamam
        E-->>S: Durum = TeslimEdildi
        S->>D: Guncelle(eşya)
        S-->>F: tamam
        F-->>G: Pencere kapanır, liste yenilenir
    end
```

## 4. Veri modeli (tablolar)

```mermaid
erDiagram
    Kategoriler ||--o{ Esyalar : "sınıflandırır"
    Konumlar ||--o{ Esyalar : "bulunduğu yer"
    DepoBolmeleri |o--o| Esyalar : "içinde durur"
    Kategoriler |o--o{ KayipBildirimleri : ""
    Konumlar |o--o{ KayipBildirimleri : "kaybolduğu yer"
    Esyalar |o--o{ IslemKayitlari : "geçmişi"
    Esyalar |o--o{ Bildirimler : ""
    KayipBildirimleri |o--o{ Bildirimler : ""
    Esyalar ||--o{ ReddedilenEslesmeler : ""
    KayipBildirimleri ||--o{ ReddedilenEslesmeler : ""
    Esyalar ||--o| SilinenEsyalar : ""

    Esyalar {
        int Id PK
        nvarchar KayitNo UK
        bit Degerli "1 DegerliEsya, 0 StandartEsya"
        nvarchar Ad
        datetime2 BulunmaTarihi
        int KategoriId FK
        int KonumId FK
        int BolmeId FK "boş olabilir"
        tinyint Durum "0 Bulundu, 1 Teslim Edildi"
        nvarchar TeslimAlanAdSoyad
        nvarchar TeslimAlanKimlikNo
        datetime2 TeslimTarihi
        bit Silindi
    }
    KayipBildirimleri {
        int Id PK
        nvarchar BildirimNo UK
        nvarchar BildirenAdSoyad
        nvarchar EsyaAdi
        int KategoriId FK
        int KonumId FK
        datetime2 KaybolmaTarihi
        bit Kapali
    }
    Kategoriler {
        int Id PK
        nvarchar Ad UK
    }
    Konumlar {
        int Id PK
        nvarchar Ad UK
    }
    DepoBolmeleri {
        int Id PK
        nvarchar Dolap
        int No
    }
    IslemKayitlari {
        int Id PK
        datetime2 Tarih
        tinyint Tur
        nvarchar Aciklama
        int EsyaId FK
    }
    Bildirimler {
        int Id PK
        nvarchar Baslik
        nvarchar Anahtar UK
        int EsyaId FK
        int KayipBildirimiId FK
    }
    ReddedilenEslesmeler {
        int Id PK
        int KayipBildirimiId FK
        int EsyaId FK
    }
    SilinenEsyalar {
        int Id PK
        int EsyaId FK
        datetime2 SilinmeTarihi
    }
    Kullanicilar {
        int Id PK
        nvarchar KullaniciAdi UK
        tinyint Rol "0 Görevli, 1 Yönetici"
        varbinary Tuz
        varbinary SifreOzeti
    }
    KurumAyarlari {
        int Id PK "tek satır"
        nvarchar KurumAdi
        nvarchar GorevliAdi
        int SaklamaSuresiGun
    }
```

Şemada önemli sütunlar gösterildi. Tam liste: `database/01_tablolar.sql`

### Kalıtım tabloya nasıl taşındı?

`DegerliEsya` ve `StandartEsya` **aynı tabloda** durur, `Degerli` sütunu hangi sınıf olduğunu söyler.
İki sınıfın bilgileri aynı olduğu için iki ayrı tablo açmak gereksiz tekrar olurdu.
