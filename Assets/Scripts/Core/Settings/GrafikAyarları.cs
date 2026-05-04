using System;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Grafik ayarlarının runtime değerlerini taşır.
    /// </summary>
    [Serializable]
    public class GrafikAyarları
    {
        public int çözünürlükEn;
        public int çözünürlükBoy;
        public int ekranModu;
        public int yenilemeHızı;
        public int yenilemeHızıPaydası;
        public bool vSyncAktif;
        public int fpsLimiti;
        public float fov;
        public float gamma;
        public float brightness;
        public float contrast;
        public bool hdrAktif;
        public int grafikPreset;
        public int textureKalitesi;
        public int shadowKalitesi;
        public float shadowMesafesi;
        public int antiAliasing;
        public bool ambientOcclusionAktif;
        public bool reflectionsAktif;
        public bool volumetrikAktif;
        public bool motionBlurAktif;
        public bool depthOfFieldAktif;
        public bool bloomAktif;
    }
}
