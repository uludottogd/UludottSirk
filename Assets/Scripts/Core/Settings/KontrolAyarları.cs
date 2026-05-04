using System;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Kontrol ayarlarının runtime değerlerini taşır.
    /// </summary>
    [Serializable]
    public class KontrolAyarları
    {
        public int inputCihazı;
        public float fareHassasiyeti;
        public bool xEkseniTers;
        public bool yEkseniTers;
        public bool fareYumuşatmaAktif;
        public bool fareİvmelenmesiAktif;
        public float stickHassasiyeti;
        public float deadzone;
        public bool titreşimAktif;
        public float titreşimŞiddeti;
    }
}
