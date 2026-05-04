using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Grafik ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "GrafikVarsayılanları", menuName = "Sirk/Ayarlar/Grafik Varsayılanları")]
    public class GrafikVarsayılanları : ScriptableObject
    {
        [Header("Ekran")]
        public int çözünürlükEn = 1920;
        public int çözünürlükBoy = 1080;
        public FullScreenMode ekranModu = FullScreenMode.FullScreenWindow;
        public int yenilemeHızı = 60;
        public int yenilemeHızıPaydası = 1;
        public bool vSyncAktif = true;
        public int fpsLimiti = 60;

        [Header("Kamera")]
        public float fov = 80f;
        public float gamma = 1f;
        public float brightness = 1f;
        public float contrast = 1f;
        public bool hdrAktif = false;

        [Header("Kalite")]
        public int grafikPreset = 2;
        public int textureKalitesi = 0;
        public int shadowKalitesi = 2;
        public float shadowMesafesi = 150f;
        public int antiAliasing = 2;

        [Header("Post Processing")]
        public bool ambientOcclusionAktif = true;
        public bool reflectionsAktif = true;
        public bool volumetrikAktif = true;
        public bool motionBlurAktif = false;
        public bool depthOfFieldAktif = true;
        public bool bloomAktif = true;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir GrafikAyarları nesnesi döndürür.</summary>
        public GrafikAyarları VarsayılanOluştur() => new GrafikAyarları
        {
            çözünürlükEn = çözünürlükEn,
            çözünürlükBoy = çözünürlükBoy,
            ekranModu = (int)ekranModu,
            yenilemeHızı = yenilemeHızı,
            yenilemeHızıPaydası = yenilemeHızıPaydası,
            vSyncAktif = vSyncAktif,
            fpsLimiti = fpsLimiti,
            fov = fov,
            gamma = gamma,
            brightness = brightness,
            contrast = contrast,
            hdrAktif = hdrAktif,
            grafikPreset = grafikPreset,
            textureKalitesi = textureKalitesi,
            shadowKalitesi = shadowKalitesi,
            shadowMesafesi = shadowMesafesi,
            antiAliasing = antiAliasing,
            ambientOcclusionAktif = ambientOcclusionAktif,
            reflectionsAktif = reflectionsAktif,
            volumetrikAktif = volumetrikAktif,
            motionBlurAktif = motionBlurAktif,
            depthOfFieldAktif = depthOfFieldAktif,
            bloomAktif = bloomAktif
        };
    }
}
