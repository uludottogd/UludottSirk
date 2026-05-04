namespace Sirk.Etkileşim
{
    /// <summary> Bir etkileşim anındaki tüm bağlam bilgisini taşır. </summary>
    /// <remarks> Etkileşilebilir nesneler bu bilgiye bakarak ne yapacaklarına karar verirler. </remarks>
    public readonly struct EtkileşimBağlamı
    {
        /// <summary> Etkileşimi başlatan aktör. </summary>
        public IEtkileşimci Aktör { get; }

        /// <summary> Kullanılan araç. Doğrudan etkileşimde null'dır. </summary>
        public IEtkileşimAracı Araç { get; }

        /// <summary> Etkileşimin tetiklendiği kaynak. </summary>
        public EtkileşimKaynağı Kaynak { get; }

        /// <summary> Etkileşim kanalı. </summary>
        public EtkileşimKanalı Kanal { get; }

        public EtkileşimBağlamı(IEtkileşimci aktör, IEtkileşimAracı araç, EtkileşimKaynağı kaynak, EtkileşimKanalı kanal)
        {
            Aktör = aktör;
            Araç = araç;
            Kaynak = kaynak;
            Kanal = kanal;
        }
    }
}
