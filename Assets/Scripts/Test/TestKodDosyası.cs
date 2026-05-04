using Sirk.Etkileşim;
using Sirenix.OdinInspector;
using UnityEngine;

/// <summary> Etkileşim sisteminin tüm özelliklerini test etmek için kullanılır. </summary>
public class TestKodDosyası : EtkileşilebilirTabanı
{
    #region Ayarlar

    [SerializeField, FoldoutGroup("Kanal Filtresi")]
    [Tooltip("Açıksa sadece aşağıdaki kanallar kabul edilir. Kapalıysa tüm kanallar kabul edilir.")]
    private bool _kanalFiltreAktif = false;

    [SerializeField, FoldoutGroup("Kanal Filtresi"), ShowIf("_kanalFiltreAktif")]
    private EtkileşimKanalı[] _kabülEdilenKanallar = { EtkileşimKanalı.BirincilEylem };

    [SerializeField, FoldoutGroup("Test Ayarları")]
    [Tooltip("Açıksa EtkileşimBaşladı başarısız döner — kilitleme senaryosunu test eder.")]
    private bool _başarısızModAktif = false;

    [SerializeField, FoldoutGroup("Test Ayarları")]
    [Tooltip("Etkileşim başladığında bu nesneyi devre dışı bırakır — tek kullanımlık senaryoyu test eder.")]
    private bool _etkileşimdeSonraDevreDışıBırak = false;

    #endregion
    #region Durum

    [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Durumu")]
    private int _toplamEtkileşimSayısı = 0;

    [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Durumu")]
    private int _başarılıEtkileşimSayısı = 0;

    [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Durumu")]
    private int _başarısızEtkileşimSayısı = 0;

    [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Durumu")]
    private float _sonİlerlemeOranı = 0f;

    #endregion
    #region Genel API

    public override string PromptMetni(in EtkileşimBağlamı bağlam)
    {
        string kanalBilgisi = $"[{bağlam.Kanal}]";
        string araçBilgisi = bağlam.Araç != null ? $" | Araç: {bağlam.Araç.GetType().Name}" : "";
        return $"E — Test Etkileşimi {kanalBilgisi}{araçBilgisi}";
    }

    public override bool KanalıDestekliyorMu(EtkileşimKanalı kanal)
    {
        if (!_kanalFiltreAktif) return true;

        foreach (EtkileşimKanalı kabülEdilen in _kabülEdilenKanallar)
        {
            if (kabülEdilen == kanal) return true;
        }

        Debug.Log($"[Test] '{kanal}' kanalı bu nesne tarafından reddedildi.");
        return false;
    }

    public override EtkileşimSonucu EtkileşimBaşladı(in EtkileşimBağlamı bağlam)
    {
        _toplamEtkileşimSayısı++;

        string bilgi = BağlamBilgisi(bağlam);
        EtkileşimSonucu sonuç = _başarısızModAktif ? EtkileşimSonucu.Başarısız : EtkileşimSonucu.Başarılı;

        Debug.Log($"[Test] Etkileşim başladı ({_toplamEtkileşimSayısı}. kez) | {bilgi} | Anlık sonuç: {sonuç}");

        if (_etkileşimdeSonraDevreDışıBırak)
            EtkileşimiAyarla(false);

        return sonuç;
    }

    public override void EtkileşimİlerlemesiGüncellendi(float oran)
    {
        _sonİlerlemeOranı = oran;

        int yüzde = Mathf.RoundToInt(oran * 100f);
        string çubuk = İlerlemeCubuğuOluştur(oran, 20);
        Debug.Log($"[Test] İlerleme: {çubuk} {yüzde}%");
    }

    public override void EtkileşimBitti(in EtkileşimBağlamı bağlam, EtkileşimSonucu sonuç)
    {
        if (sonuç == EtkileşimSonucu.Başarılı)
            _başarılıEtkileşimSayısı++;
        else
            _başarısızEtkileşimSayısı++;

        string bilgi = BağlamBilgisi(bağlam);
        Debug.Log($"[Test] Etkileşim bitti | {bilgi} | Sonuç: {sonuç} | Başarılı: {_başarılıEtkileşimSayısı} Başarısız: {_başarısızEtkileşimSayısı}");
    }

    #endregion
    #region Dahili

    private string BağlamBilgisi(in EtkileşimBağlamı bağlam)
    {
        string aktör = bağlam.Aktör?.GetType().Name ?? "Bilinmiyor";
        string araç = bağlam.Araç?.GetType().Name ?? "Yok";
        return $"Kanal: {bağlam.Kanal} | Kaynak: {bağlam.Kaynak} | Aktör: {aktör} | Araç: {araç}";
    }

    private string İlerlemeCubuğuOluştur(float oran, int uzunluk)
    {
        int dolu = Mathf.RoundToInt(oran * uzunluk);
        string çubuk = "[";
        for (int i = 0; i < uzunluk; i++)
            çubuk += i < dolu ? "█" : "░";
        çubuk += "]";
        return çubuk;
    }

    #endregion
}
