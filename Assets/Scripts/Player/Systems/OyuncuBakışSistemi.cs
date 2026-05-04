using System.Collections;
using UnityEngine;

namespace Sirk.Oyuncu.Bakış
{
    /// <summary> Oyuncunun birinci şahıs kamera bakışını yönetir. </summary>
    /// <remarks> Yatay dönüşü oyuncu gövdesine, dikey dönüşü kameraya uygular. </remarks>
    public class OyuncuBakışSistemi : MonoBehaviour
    {
        #region Sabitler
        private const float KAMERA_YUKARI_LİMİT = -90f;
        private const float KAMERA_AŞAĞI_LİMİT = 90f;

        private const float EĞİLME_GEÇİŞ_HIZI = 0.15f;
        private const float FOV_AZALMA_ORANI = 0.85f;
        private const float KAMERA_YÜKSEKLİK_ORANI = 0.3f;
        private const float KAMERA_EĞİLME_YÜKSEKLİK_ORANI = -0.3f;

        #endregion
        #region Veri

        private Oyuncu _oyuncu;
        private float _xEksenDönüşü;
        private float _başlangıçFov;
        private float _hedefKameraY;
        private float _hedefFov;
        private bool _eğiliyorMu;
        private Coroutine _kameraGeçişCoroutine;

        #endregion
        #region Unity Lifecycle

        private void OnDestroy()
        {
            if (_oyuncu != null)
                _oyuncu.İstatistikler.NormalUzunluk.DeğerDeğişti -= UzunlukGüncellemesi;
        }

        private void Update()
        {
            BakışGirişiniİşle();
        }

        #endregion
        #region Genel API

        /// <summary> Sistemi başlatır ve gerekli referansı alır. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;
            _xEksenDönüşü = 0f;
            _başlangıçFov = Camera.main.fieldOfView;
            _hedefFov = _başlangıçFov;

            _oyuncu.İstatistikler.NormalUzunluk.DeğerDeğişti += UzunlukGüncellemesi;
            UzunlukGüncellemesi(_oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer);
        }

        /// <summary> Eğilme görsel geçişini başlatır. </summary>
        public void Eğil()
        {
            _eğiliyorMu = true;
            float uzunluk = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer
                          * _oyuncu.İstatistikler.EğilmeUzunlukÇarpanı.MevcutDeğer;
            _hedefKameraY = uzunluk * KAMERA_EĞİLME_YÜKSEKLİK_ORANI;
            _hedefFov = _başlangıçFov * FOV_AZALMA_ORANI;
            KameraGeçişiniYenidenBaşlat();
        }

        /// <summary> Doğrulma görsel geçişini başlatır. </summary>
        public void Doğrul()
        {
            _eğiliyorMu = false;
            _hedefKameraY = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer * KAMERA_YÜKSEKLİK_ORANI;
            _hedefFov = _başlangıçFov;
            KameraGeçişiniYenidenBaşlat();
        }

        #endregion
        #region Dahili

        private void BakışGirişiniİşle()
        {
            if (_oyuncu == null) return;

            Vector2 fareGirdisi = _oyuncu.InputSistemi.BakışGirdisi();

            float temelHassasiyet = _oyuncu.AyarlarYöneticisi.Kontrol.fareHassasiyeti;

            float çarpan = _oyuncu.İstatistikler.FareHassasiyetiÇarpanı.MevcutDeğer;
            float etkinHassasiyet = temelHassasiyet * çarpan;

            float fareX = fareGirdisi.x * etkinHassasiyet * Time.deltaTime;
            float fareY = fareGirdisi.y * etkinHassasiyet * Time.deltaTime;

            _xEksenDönüşü -= fareY;
            _xEksenDönüşü = Mathf.Clamp(_xEksenDönüşü, KAMERA_YUKARI_LİMİT, KAMERA_AŞAĞI_LİMİT);

            _oyuncu.KameraTransform.localRotation = Quaternion.Euler(_xEksenDönüşü, 0f, 0f);
            transform.Rotate(Vector3.up * fareX);
        }

        private void UzunlukGüncellemesi(float uzunluk)
        {
            float etkinUzunluk = _eğiliyorMu
                ? uzunluk * _oyuncu.İstatistikler.EğilmeUzunlukÇarpanı.MevcutDeğer
                : uzunluk;

            _hedefKameraY = etkinUzunluk * KAMERA_YÜKSEKLİK_ORANI;
            KameraGeçişiniYenidenBaşlat();
        }

        private void KameraGeçişiniYenidenBaşlat()
        {
            if (_kameraGeçişCoroutine != null) StopCoroutine(_kameraGeçişCoroutine);
            _kameraGeçişCoroutine = StartCoroutine(GörselGeçiş(() => _kameraGeçişCoroutine = null));
        }

        private IEnumerator GörselGeçiş(System.Action bitti)
        {
            Camera kamera = Camera.main;
            Vector3 başlangıçKamera = _oyuncu.KameraTransform.localPosition;
            float başlangıçFov = kamera.fieldOfView;
            float geçenSüre = 0f;

            while (geçenSüre < EĞİLME_GEÇİŞ_HIZI)
            {
                geçenSüre += Time.deltaTime;
                float t = geçenSüre / EĞİLME_GEÇİŞ_HIZI;

                _oyuncu.KameraTransform.localPosition = Vector3.Lerp(başlangıçKamera, new Vector3(0f, _hedefKameraY, 0f), t);
                kamera.fieldOfView = Mathf.Lerp(başlangıçFov, _hedefFov, t);

                yield return null;
            }

            _oyuncu.KameraTransform.localPosition = new Vector3(0f, _hedefKameraY, 0f);
            kamera.fieldOfView = _hedefFov;
            bitti?.Invoke();
        }

        #endregion
    }
}
