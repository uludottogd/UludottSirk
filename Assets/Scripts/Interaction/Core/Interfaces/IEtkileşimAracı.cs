namespace Sirk.Etkileşim
{
    /// <summary> Elde tutulabilen ve etkileşimde araç olarak kullanılabilen her eşyanın implemente etmesi gereken arayüz. </summary>
    public interface IEtkileşimAracı
    {
        /// <summary> Bu aracın verilen kanalı destekleyip desteklemediğini döndürür. </summary>
        bool KanalıDestekliyorMu(EtkileşimKanalı kanal);

        /// <summary> Bu aracın verilen etkileşilebilirle uyumlu olup olmadığını döndürür. </summary>
        bool HedefleUyumluMu(IEtkileşilebilir hedef);

        /// <summary> Araç hedefsiz kullanıldığında çağrılır. </summary>
        EtkileşimSonucu Kullan(in EtkileşimBağlamı bağlam);

        /// <summary> Araç bir hedefe karşı kullanıldığında çağrılır. </summary>
        EtkileşimSonucu HedefeKullan(in EtkileşimBağlamı bağlam, IEtkileşilebilir hedef);
    }
}
