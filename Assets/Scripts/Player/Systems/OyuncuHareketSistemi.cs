using UnityEngine;

namespace Sirk.Oyuncu.Hareket
{
    /// <summary> Oyuncunun birinci şahıs hareketini yönetir. </summary>
    [RequireComponent(typeof(Rigidbody))]
    public class OyuncuHareketSistemi : MonoBehaviour
    {
        #region Veri

        private Oyuncu _oyuncu;

        #endregion

        #region Durum

        /// <summary> Hareket sisteminin aktif olup olmadığı. False iken oyuncu hareket edemez. </summary>
        public bool Aktif { get; set; } = true;

        /// <summary> Hareket hızına uygulanacak çarpan. Durum makinesi tarafından ayarlanır. </summary>
        public float HızÇarpanı { get; set; } = 1f;

        #endregion
        #region Unity Lifecycle

        private void FixedUpdate()
        {
            HareketGirişiniİşle();
        }

        #endregion

        #region Genel API

        /// <summary> Sistemi başlatır ve gerekli referansı alır. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;
        }

        #endregion

        #region Dahili

        private void HareketGirişiniİşle()
        {
            if (!Aktif) return;

            Vector2 hareketGirdisi = _oyuncu.InputSistemi.HareketGirdisi();
            float hız = _oyuncu.İstatistikler.HareketHızı.MevcutDeğer * HızÇarpanı;

            Vector3 yön = transform.right * hareketGirdisi.x + transform.forward * hareketGirdisi.y;
            Vector3 hedefHız = yön * hız;

            hedefHız.y = _oyuncu.OyuncuRigidbody.linearVelocity.y;

            _oyuncu.OyuncuRigidbody.linearVelocity = hedefHız;
        }

        #endregion
    }
}
