using Bulbi.Entities;
using MySqlConnector;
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
    protected internal abstract MySqlParameter[] Sutunlar(T kayit);

    protected abstract T Cevir(MySqlDataReader okuyucu);

    /// <summary>Çoğu tabloda düz SELECT yeterlidir; JOIN gereken alt sınıf bunu değiştirir (virtual/override).</summary>
    protected internal virtual string SecSql => $"SELECT t.* FROM {Tablo} t";

    // Sütun adları kodun içinden gelir, kullanıcıdan gelmez. Değerler ise hep parametredir.
    // Ters tırnak (`Ad`), MySQL'e "bu bir sütun adıdır" der; ad özel bir kelimeyle aynı olsa bile karışmaz.
    internal string EkleSql(IEnumerable<MySqlParameter> p) =>
        $"INSERT INTO {Tablo} ({string.Join(", ", p.Select(x => $"`{x.ParameterName[1..]}`"))}) " +
        $"VALUES ({string.Join(", ", p.Select(x => x.ParameterName))})";

    internal string GuncelleSql(IEnumerable<MySqlParameter> p) =>
        $"UPDATE {Tablo} SET {string.Join(", ", p.Select(x => $"`{x.ParameterName[1..]}` = {x.ParameterName}"))} WHERE Id = @Id";

    public virtual void Ekle(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        MySqlParameter[] sutunlar = Sutunlar(kayit);
        kayit.Id = Veritabani.EkleVeIdAl(EkleSql(sutunlar), sutunlar);
    }

    public void Guncelle(T kayit)
    {
        ArgumentNullException.ThrowIfNull(kayit);
        MySqlParameter[] sutunlar = Sutunlar(kayit);
        if (Veritabani.Uygula(GuncelleSql(sutunlar), [.. sutunlar, Parametre("Id", kayit.Id)]) == 0) throw KayitYok(kayit.Id);
    }

    public void Sil(int id)
    {
        if (Veritabani.Uygula($"DELETE FROM {Tablo} WHERE Id = @Id", Parametre("Id", id)) == 0) throw KayitYok(id);
    }

    public virtual T? IdIleGetir(int id) =>
        Veritabani.Oku($"{SecSql} WHERE t.Id = @Id", Cevir, Parametre("Id", id)).FirstOrDefault();

    public virtual List<T> TumunuGetir() => Veritabani.Oku($"{SecSql} ORDER BY t.Id", Cevir);

    private static IsKuraliHatasi KayitYok(int id) => new($"{id} numaralı kayıt bulunamadı.");
}
