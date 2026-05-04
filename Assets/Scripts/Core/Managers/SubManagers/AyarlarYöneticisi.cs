using System;
using UnityEngine;
using Sirenix.OdinInspector;
using Sirk.Ayarlar;
using Sirk.Kayıt;

namespace Sirk.Yönetici.Ayarlar
{
    /// <summary>
    /// Tüm oyun ayarlarını yükler, uygular ve kaydeder.
    /// Varsayılan değerleri ScriptableObject'lerden okur, runtime değerlerini KayıtYöneticisi üzerinden yönetir.
    /// </summary>
    public class AyarlarYöneticisi : MonoBehaviour
    {
        /// <summary>Herhangi bir ayar değiştiğinde tetiklenir.</summary>
        public event Action AyarlarDeğişti;

        #region Varsayılan Değerler
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private GrafikVarsayılanları _grafikVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private SesVarsayılanları _sesVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private KontrolVarsayılanları _kontrolVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private OynanışVarsayılanları _oynanışVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private ArayüzVarsayılanları _arayüzVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private ErişilebilirlikVarsayılanları _erişilebilirlikVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private SistemVarsayılanları _sistemVarsayılanları;
        [SerializeField, Required, FoldoutGroup("Varsayılan Değerler")] private GeliştiriciVarsayılanları _geliştiriciVarsayılanları;

        #endregion

        #region Referanslar

        private OyunYöneticisi _oyunYöneticisi;

        #endregion

        #region Runtime Değerler

        /// <summary> Grafik ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public GrafikAyarları Grafik { get; private set; }

        /// <summary> Ses ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public SesAyarları Ses { get; private set; }

        /// <summary> Kontrol ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public KontrolAyarları Kontrol { get; private set; }

        /// <summary> Oynanış ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public OynanışAyarları Oynanış { get; private set; }

        /// <summary> Arayüz ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public ArayüzAyarları Arayüz { get; private set; }

        /// <summary> Erişilebilirlik ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public ErişilebilirlikAyarları Erişilebilirlik { get; private set; }

        /// <summary> Sistem ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public SistemAyarları Sistem { get; private set; }

        /// <summary> Geliştirici ayarlarına erişim noktası. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")] public GeliştiriciAyarları Geliştirici { get; private set; }

        #endregion

        #region Genel API

        /// <summary> Ayarları yükler ve Unity'e uygular. OyunYöneticisi tarafından çağrılır. </summary>
        public void Başlat(OyunYöneticisi oyunYöneticisi)
        {
            _oyunYöneticisi = oyunYöneticisi;

            VarsayılanlarıYükle();

            KayıtVeri kayıtVeri = _oyunYöneticisi.KayıtYöneticisi.Yükle();
            if (kayıtVeri != null)
                KayıttenUygula(kayıtVeri.ayarlar);

            TümünüUygula();
        }

        /// <summary> Mevcut runtime değerlerini diske kaydeder. </summary>
        public void Kaydet()
        {
            KayıtVeri veri = new KayıtVeri
            {
                ayarlar = new AyarlarKayıtVeri
                {
                    grafik = Grafik,
                    ses = Ses,
                    kontrol = Kontrol,
                    oynanış = Oynanış,
                    arayüz = Arayüz,
                    erişilebilirlik = Erişilebilirlik,
                    sistem = Sistem,
                    geliştirici = Geliştirici
                }
            };

            _oyunYöneticisi.KayıtYöneticisi.Kaydet(veri);
            AyarlarDeğişti?.Invoke();
        }

        /// <summary> Tüm ayarları varsayılan değerlere sıfırlar, kaydeder ve uygular. </summary>
        public void VarsayılanaAl()
        {
            VarsayılanlarıYükle();
            Kaydet();
            TümünüUygula();
        }

        /// <summary> Tüm ayarları Unity API'sine uygular. </summary>
        public void TümünüUygula()
        {
            GrafikAyarlarınıUygula();
            SesAyarlarınıUygula();
        }

        #endregion

        #region Dahili

        private void VarsayılanlarıYükle()
        {
            Grafik = _grafikVarsayılanları.VarsayılanOluştur();
            Ses = _sesVarsayılanları.VarsayılanOluştur();
            Kontrol = _kontrolVarsayılanları.VarsayılanOluştur();
            Oynanış = _oynanışVarsayılanları.VarsayılanOluştur();
            Arayüz = _arayüzVarsayılanları.VarsayılanOluştur();
            Erişilebilirlik = _erişilebilirlikVarsayılanları.VarsayılanOluştur();
            Sistem = _sistemVarsayılanları.VarsayılanOluştur();
            Geliştirici = _geliştiriciVarsayılanları.VarsayılanOluştur();
        }

        private void KayıttenUygula(AyarlarKayıtVeri kayıt)
        {
            Grafik = kayıt.grafik;
            Ses = kayıt.ses;
            Kontrol = kayıt.kontrol;
            Oynanış = kayıt.oynanış;
            Arayüz = kayıt.arayüz;
            Erişilebilirlik = kayıt.erişilebilirlik;
            Sistem = kayıt.sistem;
            Geliştirici = kayıt.geliştirici;
        }

        private void GrafikAyarlarınıUygula()
        {
            Screen.SetResolution(
                Grafik.çözünürlükEn,
                Grafik.çözünürlükBoy,
                (FullScreenMode)Grafik.ekranModu,
                new RefreshRate
                {
                    numerator = (uint)Grafik.yenilemeHızı,
                    denominator = (uint)Grafik.yenilemeHızıPaydası
                }
            );

            QualitySettings.vSyncCount = Grafik.vSyncAktif ? 1 : 0;
            Application.targetFrameRate = Grafik.fpsLimiti;
            QualitySettings.SetQualityLevel(Grafik.grafikPreset, true);
            QualitySettings.globalTextureMipmapLimit = Grafik.textureKalitesi;
            QualitySettings.shadowDistance = Grafik.shadowMesafesi;
            QualitySettings.antiAliasing = Grafik.antiAliasing;

            // Grafik.fov, gamma, brightness, contrast, hdrAktif, ambientOcclusion,
            // reflections, volumetrik, motionBlur, depthOfField, bloom değerleri
            // post-processing volume üzerinden uygulanır.
            // TODO: Post-processing sistemi kurulduğunda buraya entegre edilecek.
        }

        private void SesAyarlarınıUygula()
        {
            _oyunYöneticisi.SesYöneticisi.KanallarıUygula(Ses);
        }

        #endregion
    }
}
