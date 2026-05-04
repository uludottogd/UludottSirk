using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Ses ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "SesVarsayılanları", menuName = "Sirk/Ayarlar/Ses Varsayılanları")]
    public class SesVarsayılanları : ScriptableObject
    {
        [Header("Ses Seviyeleri")]
        [Range(0f, 1f)] public float masterVolume = 1f;
        [Range(0f, 1f)] public float müzikVolume = 0.8f;
        [Range(0f, 1f)] public float sfxVolume = 1f;
        [Range(0f, 1f)] public float voiceVolume = 1f;
        [Range(0f, 1f)] public float uiVolume = 0.8f;

        [Header("Gelişmiş")]
        [Range(0f, 1f)] public float dinamikAralık = 1f;
        public AudioSpeakerMode speakerMode = AudioSpeakerMode.Stereo;
        [Range(0f, 2f)] public float diyalogBoost = 1f;

        [Header("Altyazı")]
        public bool altyazıAktif = false;
        [Range(1, 3)] public int altyazıBoyutu = 2;
        public bool altyazıArkaAktif = true;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir SesAyarları nesnesi döndürür.</summary>
        public SesAyarları VarsayılanOluştur() => new SesAyarları
        {
            masterVolume = masterVolume,
            müzikVolume = müzikVolume,
            sfxVolume = sfxVolume,
            voiceVolume = voiceVolume,
            uiVolume = uiVolume,
            dinamikAralık = dinamikAralık,
            speakerMode = (int)speakerMode,
            diyalogBoost = diyalogBoost,
            altyazıAktif = altyazıAktif,
            altyazıBoyutu = altyazıBoyutu,
            altyazıArkaAktif = altyazıArkaAktif
        };
    }
}
