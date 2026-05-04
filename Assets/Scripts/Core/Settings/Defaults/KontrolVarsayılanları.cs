using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Kontrol ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "KontrolVarsayılanları", menuName = "Sirk/Ayarlar/Kontrol Varsayılanları")]
    public class KontrolVarsayılanları : ScriptableObject
    {
        [Header("Genel")]
        public int inputCihazı = 0;

        [Header("Klavye & Fare")]
        [Range(1f, 200f)] public float fareHassasiyeti = 100f;
        public bool xEkseniTers = false;
        public bool yEkseniTers = false;
        public bool fareYumuşatmaAktif = false;
        public bool fareİvmelenmesiAktif = false;

        [Header("Gamepad")]
        [Range(0f, 2f)] public float stickHassasiyeti = 1f;
        [Range(0f, 0.5f)] public float deadzone = 0.1f;
        public bool titreşimAktif = true;
        [Range(0f, 1f)] public float titreşimŞiddeti = 1f;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir KontrolAyarları nesnesi döndürür.</summary>
        public KontrolAyarları VarsayılanOluştur() => new KontrolAyarları
        {
            inputCihazı = inputCihazı,
            fareHassasiyeti = fareHassasiyeti,
            xEkseniTers = xEkseniTers,
            yEkseniTers = yEkseniTers,
            fareYumuşatmaAktif = fareYumuşatmaAktif,
            fareİvmelenmesiAktif = fareİvmelenmesiAktif,
            stickHassasiyeti = stickHassasiyeti,
            deadzone = deadzone,
            titreşimAktif = titreşimAktif,
            titreşimŞiddeti = titreşimŞiddeti
        };
    }
}
