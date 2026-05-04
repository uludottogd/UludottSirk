using UnityEngine;

namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary> Oyuncunun aktif durumunu yönetir ve durum geçişlerini koordine eder. </summary>
    public class OyuncuDurumMakinesi : MonoBehaviour
    {
        #region Veri

        private Oyuncu _oyuncu;
        private OyuncuDurumuTabanı _mevcutDurum;

        private NormalDurumu _normalDurumu;
        private KoşuyorDurumu _koşuyorDurumu;
        private SaklanıyorDurumu _saklanıyorDurumu;
        private KovalanıyorDurumu _kovalanıyorDurumu;
        private DiyalogdaDurumu _diyalogdaDurumu;

        #endregion
        #region Durum

        /// <summary> Oyuncunun şu anki aktif durumu. </summary>
        public OyuncuDurumuTabanı MevcutDurum => _mevcutDurum;

        #endregion
        #region Unity Lifecycle

        private void Update()
        {
            _mevcutDurum?.Güncelle();
        }

        #endregion
        #region Genel API

        /// <summary> Durum makinesini başlatır ve Normal durumuna geçer. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;

            _normalDurumu = new NormalDurumu();
            _koşuyorDurumu = new KoşuyorDurumu();
            _saklanıyorDurumu = new SaklanıyorDurumu();
            _kovalanıyorDurumu = new KovalanıyorDurumu();
            _diyalogdaDurumu = new DiyalogdaDurumu();

            _normalDurumu.Başlat(_oyuncu);
            _koşuyorDurumu.Başlat(_oyuncu);
            _saklanıyorDurumu.Başlat(_oyuncu);
            _kovalanıyorDurumu.Başlat(_oyuncu);
            _diyalogdaDurumu.Başlat(_oyuncu);

            DurumuDeğiştir(_normalDurumu);
        }

        /// <summary> Normal durumuna geçer. </summary>
        public void NormaleDön() => DurumuDeğiştir(_normalDurumu);

        /// <summary> Koşuyor durumuna geçer. </summary>
        public void KoşmayaGeç() => DurumuDeğiştir(_koşuyorDurumu);

        /// <summary> Saklanıyor durumuna geçer. </summary>
        public void SaklanmayaGeç() => DurumuDeğiştir(_saklanıyorDurumu);

        /// <summary> Kovalanıyor durumuna geçer. </summary>
        public void KovalanmayaGeç() => DurumuDeğiştir(_kovalanıyorDurumu);

        /// <summary> Diyalog durumuna geçer. </summary>
        public void DiyaloğaGeç() => DurumuDeğiştir(_diyalogdaDurumu);

        #endregion
        #region Dahili

        private void DurumuDeğiştir(OyuncuDurumuTabanı yeniDurum)
        {
            if (_mevcutDurum == yeniDurum) return;
            _mevcutDurum?.Çık();
            _mevcutDurum = yeniDurum;
            _mevcutDurum.Gir();
        }

        #endregion
    }
}
