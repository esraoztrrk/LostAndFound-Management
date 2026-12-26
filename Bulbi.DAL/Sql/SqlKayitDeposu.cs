using Bulbi.Entities;
using Microsoft.Data.SqlClient;
using static Bulbi.DAL.SqlVeritabani;

namespace Bulbi.DAL;

/// <summary>
/// Eşya dışındaki tabloların ortak SQL deposu (abstract ana sınıf).
///
/// Ekle, Guncelle, Sil, IdIleGetir ve TumunuGetir metotları her tabloda aynıdır; burada bir kez yazıldı.
/// Tablodan tabloya değişen üç şeyi alt sınıf söyler: tablonun adı, hangi sütuna ne yazılacağı ve
/// gelen satırın nesneye nasıl çevrileceği. Kalıtım ve çok biçimliliğin veri katmanındaki örneğidir.
/// </summary>
public abstract class SqlKayitDeposu<T> : IKayitDeposu<T> where T : class, IKayit
{
    protected readonly SqlVeritabani Veritabani;

    protected SqlKayitDeposu(SqlVeritabani veritabani) => Veritabani = veritabani;

    protected internal abstract string Tablo { get; }

    /// <summary>Kaydın sütunları. Parametre adı (@Ad) ile sütun adı (Ad) her zaman aynıdır.</summary>
    protected internal abstract SqlParameter[] Sutunlar(T kayit);

    protected abstract T Cevir(SqlDataReader okuyucu);

    /// <summary>Çoğu tabloda düz SELECT yeterlidir; JOIN gereken alt sınıf bunu değiştirir (virtual/override).</summary>
    protected internal virtual string SecSql => $"SELECT t.* FROM dbo.{Tablo} t";

    // Sütun adları kodun içinden gelir, kullanıcıdan gelmez. Değerler ise hep parametredir.
    internal string EkleSql(IEnumerable<SqlParameter> p) =>
        $"INSERT INTO dbo.{Tablo} ({string.Join(", ", p.Select(x => $"[{x.ParameterName[1..]}]"))}) " +
        $"OUTPUT INSERTED.Id VALUES ({string.Join(", ", p.Select(x => x.ParameterName))})";

    internal string GuncelleSql(IEnumerable<SqlParameter> p) =>
        $"UPDATE dbo.{Tablo} SET {string.Join(", ", p.Select(x => $"[{x.ParameterName[1..]}] = {x.ParameterName}"))} WHERE Id = @Id";

    public virtual void Ekle(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        SqlParameter[] sutunlar = Sutunlar(kayit);
        kayit.Id = Veritabani.EkleVeIdAl(EkleSql(sutunlar), sutunlar);
    }

    public void Guncelle(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        SqlParameter[] sutunlar = Sutunlar(kayit);
        if (Veritabani.Uygula(GuncelleSql(sutunlar), [.. sutunlar, Parametre("Id", kayit.Id)]) == 0) throw KayitYok(kayit.Id);
    }

    public void Sil(int id)
    {
        if (Veritabani.Uygula($"DELETE FROM dbo.{Tablo} WHERE Id = @Id", Parametre("Id", id)) == 0) throw KayitYok(id);
    }

    public virtual T? IdIleGetir(int id) =>
        Veritabani.Oku($"{SecSql} WHERE t.Id = @Id", Cevir, Parametre("Id", id)).FirstOrDefault();

    public virtual List<T> TumunuGetir() => Veritabani.Oku($"{SecSql} ORDER BY t.Id", Cevir);

    private static IsKuraliHatasi KayitYok(int id) => new($"{id} numaralı kayıt bulunamadı.");
}
