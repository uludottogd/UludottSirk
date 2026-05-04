using System.Collections;
using UnityEngine;

namespace Sirk.Oyuncu.Görsel
{
    /// <summary> Oyuncunun görsel mesh geçişlerini yönetir. </summary>
    public class OyuncuGörselSistemi : MonoBehaviour
    {
        #region Sabitler

        private const float GEÇİŞ_HIZI = 0.15f;

        #endregion
        #region Veri

        private Oyuncu _oyuncu;
        private Vector3 _hedefScale;
        private Vector3 _hedefPosition;
        private Coroutine _geçişCoroutine;

        #endregion
        #region Genel API

        /// <summary> Sistemi başlatır. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;

            _hedefScale = _oyuncu.MeshTransform.localScale;
            _hedefPosition = _oyuncu.MeshTransform.localPosition;

            _oyuncu.İstatistikler.NormalUzunluk.DeğerDeğişti += UzunlukUygula;
            UzunlukUygula(_oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer);

            _oyuncu.İstatistikler.Genişlik.DeğerDeğişti += GenişlikUygula;
            GenişlikUygula(_oyuncu.İstatistikler.Genişlik.MevcutDeğer);
        }

        /// <summary> Mesh'i eğilme boyutuna yumuşak geçişle küçültür. </summary>
        public void Eğil()
        {
            float hedefUzunluk = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer
                               * _oyuncu.İstatistikler.EğilmeUzunlukÇarpanı.MevcutDeğer;
            UzunlukUygula(hedefUzunluk);
        }

        /// <summary> Mesh'i normal boyutuna yumuşak geçişle büyütür. </summary>
        public void Doğrul()
        {
            UzunlukUygula(_oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer);
        }

        #endregion
        #region Unity Lifecycle

        private void OnDestroy()
        {
            if (_oyuncu != null)
            {
                _oyuncu.İstatistikler.NormalUzunluk.DeğerDeğişti -= UzunlukUygula;
                _oyuncu.İstatistikler.Genişlik.DeğerDeğişti -= GenişlikUygula;
            }
        }

        #endregion
        #region Dahili

        private void UzunlukUygula(float uzunluk)
        {
            float normalUzunluk = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer;
            float fark = (normalUzunluk - uzunluk) / 2f;

            _hedefScale.y = uzunluk / 2f;
            _hedefPosition.y = -fark;

            GeçişiYenidenBaşlat();
        }

        private void GenişlikUygula(float genişlik)
        {
            _hedefScale.x = genişlik * 2f;
            _hedefScale.z = genişlik * 2f;

            GeçişiYenidenBaşlat();
        }

        private void GeçişiYenidenBaşlat()
        {
            if (_geçişCoroutine != null) StopCoroutine(_geçişCoroutine);
            _geçişCoroutine = StartCoroutine(MeshGeçişi(() => _geçişCoroutine = null));
        }

        private IEnumerator MeshGeçişi(System.Action bitti)
        {
            Vector3 başlangıçScale = _oyuncu.MeshTransform.localScale;
            Vector3 başlangıçPosition = _oyuncu.MeshTransform.localPosition;
            float geçenSüre = 0f;

            while (geçenSüre < GEÇİŞ_HIZI)
            {
                geçenSüre += Time.deltaTime;
                float t = geçenSüre / GEÇİŞ_HIZI;

                _oyuncu.MeshTransform.localScale = Vector3.Lerp(başlangıçScale, _hedefScale, t);
                _oyuncu.MeshTransform.localPosition = Vector3.Lerp(başlangıçPosition, _hedefPosition, t);

                yield return null;
            }

            _oyuncu.MeshTransform.localScale = _hedefScale;
            _oyuncu.MeshTransform.localPosition = _hedefPosition;
            bitti?.Invoke();
        }

        #endregion
    }
}
