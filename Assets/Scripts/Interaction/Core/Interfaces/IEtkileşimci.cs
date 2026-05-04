namespace Sirk.Etkileşim
{
    /// <summary>
    /// Etkileşim başlatabilecek her aktörün implemente etmesi gereken arayüz.
    /// Oyuncu ve NPC bu arayüzü implemente eder.
    /// </summary>
    public interface IEtkileşimci
    {
        /// <summary> Aktörün şu an elinde tuttuğu araç. Yoksa null. </summary>
        IEtkileşimAracı EldekiAraç { get; }
    }
}
