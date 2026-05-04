using System;
using UnityEngine;

namespace Sirk.Yönetici
{
    /// <summary> Oyunun anlık durumunu yönetir. </summary>
    /// <remarks> Durum geçişlerinde input haritasını ve imleç görünürlüğünü otomatik olarak günceller. </remarks>
    public class OyunDurumuYöneticisi : MonoBehaviour
    {
        /// <summary> Oyun durumu her değiştiğinde tetiklenir. Eski durum ve yeni durum iletilir. </summary>
        public event Action<OyunDurumu, OyunDurumu> DurumDeğişti;

        #region Veri

        private OyunDurumu _mevcutDurum;

        private OyunYöneticisi _oyunYöneticisi;

        #endregion

        #region Durum

        /// <summary> Oyunun şu anki durumu. </summary>
        public OyunDurumu MevcutDurum => _mevcutDurum;

        #endregion

        #region Genel API

        /// <summary> Yöneticiyi başlatır. OyunYöneticisi tarafından çağrılır. </summary>
        public void Başlat(OyunYöneticisi oyunYöneticisi)
        {
            _oyunYöneticisi = oyunYöneticisi;

            DurumuAyarla(OyunDurumu.Oynanıyor);
        }

        /// <summary> Oyun durumunu değiştirir ve ilgili sistemleri günceller. </summary>
        public void DurumuDeğiştir(OyunDurumu yeniDurum)
        {
            if (_mevcutDurum == yeniDurum) return;
            DurumuAyarla(yeniDurum);
        }

        #endregion

        #region Dahili

        private void DurumuAyarla(OyunDurumu yeniDurum)
        {
            OyunDurumu eskiDurum = _mevcutDurum;
            _mevcutDurum = yeniDurum;

            InputHaritasınıGüncelle(yeniDurum);
            İmlecîGüncelle(yeniDurum);

            DurumDeğişti?.Invoke(eskiDurum, yeniDurum);
        }

        private void InputHaritasınıGüncelle(OyunDurumu durum)
        {
            switch (durum)
            {
                case OyunDurumu.Oynanıyor:
                    _oyunYöneticisi.InputYöneticisi.OyuncuHaritalarınıEtkinleştir();
                    break;

                case OyunDurumu.Duraklatıldı:
                    _oyunYöneticisi.InputYöneticisi.MenüHaritasınıEtkinleştir();
                    break;
                case OyunDurumu.Diyalog:
                    _oyunYöneticisi.InputYöneticisi.DiyalogHaritasınıEtkinleştir();
                    break;
                case OyunDurumu.Envanter:
                    _oyunYöneticisi.InputYöneticisi.EnvanterHaritasınıEtkinleştir();
                    break;

                case OyunDurumu.AraSahne:
                    _oyunYöneticisi.InputYöneticisi.TümHaritalarıDevreDışıBırak();
                    break;
            }
        }

        private void İmlecîGüncelle(OyunDurumu durum)
        {
            switch (durum)
            {
                case OyunDurumu.Oynanıyor:
                case OyunDurumu.Diyalog:
                case OyunDurumu.Envanter:
                case OyunDurumu.AraSahne:
                    Cursor.lockState = CursorLockMode.Locked;
                    Cursor.visible = false;
                    break;

                case OyunDurumu.Duraklatıldı:
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                    break;
            }
        }

        #endregion
    }
}
