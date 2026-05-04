using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Erişilebilirlik ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "ErişilebilirlikVarsayılanları", menuName = "Sirk/Ayarlar/Erişilebilirlik Varsayılanları")]
    public class ErişilebilirlikVarsayılanları : ScriptableObject
    {
        public bool yüksekKontrastAktif = false;
        public int renkKörlüğüModu = 0;
        public bool basılıTutYerineAçKapa = true;
        [Range(0, 2)] public int qteZorluk = 1;
        public bool kameraSarsıntısıKapalı = false;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir ErişilebilirlikAyarları nesnesi döndürür.</summary>
        public ErişilebilirlikAyarları VarsayılanOluştur() => new ErişilebilirlikAyarları
        {
            yüksekKontrastAktif = yüksekKontrastAktif,
            renkKörlüğüModu = renkKörlüğüModu,
            basılıTutYerineAçKapa = basılıTutYerineAçKapa,
            qteZorluk = qteZorluk,
            kameraSarsıntısıKapalı = kameraSarsıntısıKapalı
        };
    }
}
