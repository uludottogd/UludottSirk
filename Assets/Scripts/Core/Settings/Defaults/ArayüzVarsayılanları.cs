using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Arayüz ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "ArayüzVarsayılanları", menuName = "Sirk/Ayarlar/Arayüz Varsayılanları")]
    public class ArayüzVarsayılanları : ScriptableObject
    {
        [Header("Görünüm")]
        [Range(0.5f, 2f)] public float uiÖlçek = 1f;
        [Range(1, 3)] public int fontBoyutu = 2;
        [Range(0f, 1f)] public float hudOpasitesi = 1f;

        [Header("Dil & Erişim")]
        public string dil = "tr";
        public int renkKörlüğüModu = 0;
        public bool tooltipAktif = true;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir ArayüzAyarları nesnesi döndürür.</summary>
        public ArayüzAyarları VarsayılanOluştur() => new ArayüzAyarları
        {
            uiÖlçek = uiÖlçek,
            fontBoyutu = fontBoyutu,
            hudOpasitesi = hudOpasitesi,
            dil = dil,
            renkKörlüğüModu = renkKörlüğüModu,
            tooltipAktif = tooltipAktif
        };
    }
}
