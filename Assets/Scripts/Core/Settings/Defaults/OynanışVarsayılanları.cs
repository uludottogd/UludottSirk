using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Oynanış ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "OynanışVarsayılanları", menuName = "Sirk/Ayarlar/Oynanış Varsayılanları")]
    public class OynanışVarsayılanları : ScriptableObject
    {
        [Header("Oyun")]
        public int zorluk = 1;
        public bool tutorialAktif = true;
        public bool otoKayıtAktif = true;

        [Header("Arayüz")]
        public bool hudAktif = true;
        public int hudModu = 1;

        [Header("Kamera")]
        [Range(0f, 1f)] public float kameraSarsıntısı = 1f;
        public bool yEkseniTers = false;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir OynanışAyarları nesnesi döndürür.</summary>
        public OynanışAyarları VarsayılanOluştur() => new OynanışAyarları
        {
            zorluk = zorluk,
            tutorialAktif = tutorialAktif,
            otoKayıtAktif = otoKayıtAktif,
            hudAktif = hudAktif,
            hudModu = hudModu,
            kameraSarsıntısı = kameraSarsıntısı,
            yEkseniTers = yEkseniTers
        };
    }
}
