namespace Sirk.Etkileşim
{
    /// <summary>
    /// Etkileşim alabilecek her nesnenin implemente etmesi gereken arayüz.
    /// Kapı, eşya, NPC gibi tüm etkileşilebilir nesneler bunu implemente eder.
    /// </summary>
    public interface IEtkileşilebilir
    {
        /// <summary> Şu an etkileşime açık mı? </summary>
        bool EtkileşimeAçıkMı { get; }

        /// <summary> Nesnenin etkileşim modu. </summary>
        EtkileşimModu MevcutEtkileşimModu { get; }

        /// <summary> Tutma modunda gereken süre. Anlık modda kullanılmaz. </summary>
        float EtkileşimSüresi { get; }

        /// <summary> Bu nesnenin verilen kanalı destekleyip desteklemediğini döndürür. </summary>
        bool KanalıDestekliyorMu(EtkileşimKanalı kanal);

        /// <summary> Yaklaşıldığında gösterilecek prompt metni. </summary>
        string PromptMetni(in EtkileşimBağlamı bağlam);

        /// <summary> Etkileşim başladığında çağrılır. </summary>
        /// <remarks> Anlık modda sonucu döndürür. Tutma modunda sonuç sistem tarafından belirleneceğinden dönüş değeri kullanılmaz. </remarks>
        EtkileşimSonucu EtkileşimBaşladı(in EtkileşimBağlamı bağlam);

        /// <summary> Tutma modunda her frame çağrılır. </summary>
        /// <remarks> Tuşa basıldığı an 0, süre dolduğunda 1 iletilir. </remarks>
        void EtkileşimİlerlemesiGüncellendi(float oran);

        /// <summary> Etkileşim bittiğinde sonuçla birlikte çağrılır. </summary>
        void EtkileşimBitti(in EtkileşimBağlamı bağlam, EtkileşimSonucu sonuç);
    }
}
