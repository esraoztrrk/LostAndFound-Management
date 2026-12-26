using System.Transactions;

namespace Bulbi.BLL;

/// <summary>
/// Birkaç kaydı "ya hepsi ya hiçbiri" kuralıyla yazar. Buna TRANSACTION denir.
///
/// Örnek: Teslimde eşyanın durumu değişir, bölmesi boşalır ve geçmişe satır yazılır. Tam ortada ağ koparsa
/// SQL Server yapılanların hepsini geri alır, yarım kalmış bir teslim oluşmaz.
/// Demo modunda (bellekteki listede) bir etkisi yoktur, zararı da yoktur.
/// </summary>
internal static class TekIslem
{
    public static void Yap(Action adimlar)
    {
        var ayar = new TransactionOptions { IsolationLevel = IsolationLevel.ReadCommitted };
        using var kapsam = new TransactionScope(TransactionScopeOption.Required, ayar);

        adimlar();         // burada hata çıkarsa aşağıdaki satıra gelinmez ve her şey geri alınır
        kapsam.Complete(); // "hepsi başarılı, kaydet"
    }
}
