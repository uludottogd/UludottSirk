using UnityEngine;

namespace Sirk.Oyuncu.Fizik
{
    [RequireComponent(typeof(Rigidbody))]
    /// <summary> Oyuncunun fizik davranışlarını yönetir. </summary>
    /// <remarks> Ağırlık istatistiğini Rigidbody.mass ile senkronize eder. </remarks>
    public class OyuncuFizikSistemi : MonoBehaviour
    {
        #region Referanslar

        private Oyuncu _oyuncu;

        #endregion
        #region Durum

        /// <summary> Oyuncunun şu an havada olup olmadığı. </summary>
        public bool HavadaMı { get; private set; }

        #endregion
        #region Genel API

        /// <summary> Sistemi başlatır ve gerekli referansı alır. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;

            _oyuncu.OyuncuRigidbody.freezeRotation = true;

            _oyuncu.İstatistikler.NormalUzunluk.DeğerDeğişti += UzunlukUygula;
            UzunlukUygula(_oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer);

            _oyuncu.İstatistikler.Genişlik.DeğerDeğişti += GenişlikUygula;
            GenişlikUygula(_oyuncu.İstatistikler.Genişlik.MevcutDeğer);

            _oyuncu.İstatistikler.Ağırlık.DeğerDeğişti += AğırlığıUygula;
            AğırlığıUygula(_oyuncu.İstatistikler.Ağırlık.MevcutDeğer);
        }

        /// <summary> Collider'ı eğilme boyutuna anlık olarak küçültür. </summary>
        public void Eğil()
        {
            float hedefUzunluk = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer
                               * _oyuncu.İstatistikler.EğilmeUzunlukÇarpanı.MevcutDeğer;
            UzunlukUygula(hedefUzunluk);
        }

        /// <summary> Collider'ı normal boyutuna anlık olarak büyütür. </summary>
        public void Doğrul()
        {
            float hedefUzunluk = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer;

            UzunlukUygula(hedefUzunluk);
        }

        /// <summary> Oyuncuyu zıplatır. </summary>
        public void Zıpla()
        {
            if (HavadaMı) return;
            _oyuncu.OyuncuRigidbody.AddForce(Vector3.up * _oyuncu.İstatistikler.ZıplamaGücü.MevcutDeğer, ForceMode.Impulse);
        }

        #endregion
        #region Unity Lifecycle

        private void OnDestroy()
        {
            if (_oyuncu != null)
            {
                _oyuncu.İstatistikler.Ağırlık.DeğerDeğişti -= AğırlığıUygula;
                _oyuncu.İstatistikler.NormalUzunluk.DeğerDeğişti -= UzunlukUygula;
                _oyuncu.İstatistikler.Genişlik.DeğerDeğişti -= GenişlikUygula;

            }
        }

        private void FixedUpdate()
        {
            ZeminKontrolü();
        }

        #endregion
        #region Dahili

        private void UzunlukUygula(float uzunluk)
        {
            float normalUzunluk = _oyuncu.İstatistikler.NormalUzunluk.MevcutDeğer;
            float fark = (normalUzunluk - uzunluk) / 2f;

            _oyuncu.OyuncuCollider.height = uzunluk;
            _oyuncu.OyuncuCollider.center = new Vector3(0f, -fark, 0f);
        }

        private void GenişlikUygula(float genişlik)
        {
            _oyuncu.OyuncuCollider.radius = genişlik;
        }

        private void AğırlığıUygula(float yeniAğırlık)
        {
            _oyuncu.OyuncuRigidbody.mass = yeniAğırlık;
        }

        private void ZeminKontrolü()
        {
            float kontolRadius = 0.2f;
            Vector3 merkez = new Vector3(transform.position.x, _oyuncu.OyuncuCollider.bounds.min.y + kontolRadius, transform.position.z);
            HavadaMı = !Physics.CheckSphere(merkez, kontolRadius);
        }

        #endregion
    }
}
