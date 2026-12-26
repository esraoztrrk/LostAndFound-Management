# GitHub Adımları

Bu dosya, ders duyurusunda istenen GitHub teslimini sizin yapmanız için hazırlandı. Depo henüz **oluşturulmadı**.

> **Önemli:** Haftalık ilerleme kayıtları ve commit'ler **gerçek çalışmanızı** göstermelidir. Geçmiş tarihli commit ya da yapılmamış işin kaydını oluşturmayın.

## 1. Depoyu açma

1. GitHub'da **New repository** deyin. Ad örneği: `nyp-g06-bulbi`. **Private** seçilebilir.
2. *Settings → Collaborators* bölümünden öğretmeninizi ekleyin.
3. Visual Studio'da `Bulbi.sln` açıkken *Git → Create Git Repository → Existing remote* deyip depo adresini yapıştırın.

Göndermeden önce **Git Changes** penceresinde şunları kontrol edin:

- [ ] `appsettings.json` listede **yok** (yalnızca `appsettings.example.json` var)
- [ ] `bin`, `obj`, `.vs` klasörleri listede yok

## 2. Pano (GitHub Projects)

*Projects → New project → Board.* Duyurudaki sütunları açın, örneğin: **Yapılacak → Yapılıyor → Kontrol → Bitti**

## 3. Issue'lar

Her issue'da dört bilgi bulunmalı:

```
Görev:            Değerli eşyanın numarasız teslim edilmesini engelle
Sorumlu:          Esra Öztürk
Hedef hafta:      10
Kabul ölçütü:     iPhone 13 numarasız teslim edilmek istenince uyarı çıkar, durum "Bulundu" kalır
```

Açılabilecek issue örnekleri:

| Issue | Hedef hafta |
|---|---|
| Eşya sınıfları ve teslim kuralları | 10 |
| Eşya kaydı ve listeleme ekranı | 10 |
| Teslim ekranı ve ikinci teslim uyarısı | 10 |
| Bölüm sunucusuna bağlanma, betikleri çalıştırma | 12 |
| Altı senaryoyu SQL Server ile deneme | 12 |
| README ve sunum hazırlığı | 13 |
| Haftalık ilerleme kaydı | her hafta |

## 4. Dal (branch) ve Pull Request

1. *Git → New Branch*: örneğin `ozellik/sql-baglantisi`
2. Değişikliği yapın, *Commit* ve *Push* deyin.
3. GitHub'da **Compare & pull request**. Açıklamaya `Closes #3` yazarsanız 3 numaralı issue kendiliğinden kapanır.
4. İnceleyip **Merge** deyin.

## 5. Son çalışan sürümü etiketleme

```bash
git tag -a v1.0 -m "Son çalışan sürüm"
```

```bash
git push origin v1.0
```

Commit numarasını öğrenmek için:

```bash
git rev-parse --short v1.0
```

Etiketi, commit numarasını ve pano bağlantısını `README.md` dosyasının sonundaki **Bağlantılar** bölümüne yazın.

## Teslim takvimi

| Hafta | Beklenen |
|---|---|
| 10 | Sınıflar, iş kuralları, ilk çalışan sürüm |
| 12 | Veritabanı bağlantısı ve senaryolar |
| 13 | Sunum |
