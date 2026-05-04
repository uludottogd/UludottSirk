using System;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Arayüz ayarlarının runtime değerlerini taşır.
    /// </summary>
    [Serializable]
    public class ArayüzAyarları
    {
        public float uiÖlçek;
        public string dil;
        public int fontBoyutu;
        public int renkKörlüğüModu;
        public float hudOpasitesi;
        public bool tooltipAktif;
    }
}
