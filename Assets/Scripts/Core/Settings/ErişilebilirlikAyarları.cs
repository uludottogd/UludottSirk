using System;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Erişilebilirlik ayarlarının runtime değerlerini taşır.
    /// </summary>
    [Serializable]
    public class ErişilebilirlikAyarları
    {
        public bool yüksekKontrastAktif;
        public int renkKörlüğüModu;
        public bool basılıTutYerineAçKapa;
        public int qteZorluk;
        public bool kameraSarsıntısıKapalı;
    }
}
