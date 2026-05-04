using System;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Ses ayarlarının runtime değerlerini taşır.
    /// </summary>
    [Serializable]
    public class SesAyarları
    {
        public float masterVolume;
        public float müzikVolume;
        public float sfxVolume;
        public float voiceVolume;
        public float uiVolume;
        public float dinamikAralık;
        public int speakerMode;
        public bool altyazıAktif;
        public int altyazıBoyutu;
        public bool altyazıArkaAktif;
        public float diyalogBoost;
    }
}
