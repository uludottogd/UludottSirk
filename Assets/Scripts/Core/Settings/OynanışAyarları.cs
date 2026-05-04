using System;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Oynanış ayarlarının runtime değerlerini taşır.
    /// </summary>
    [Serializable]
    public class OynanışAyarları
    {
        public int zorluk;
        public bool tutorialAktif;
        public bool otoKayıtAktif;
        public bool hudAktif;
        public int hudModu;
        public float kameraSarsıntısı;
        public bool yEkseniTers;
    }
}
