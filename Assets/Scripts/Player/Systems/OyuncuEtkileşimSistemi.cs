using UnityEngine;
using Sirk.Etkileşim;

namespace Sirk.Oyuncu.Etkileşim
{
    /// <summary> Oyuncunun dünya etkileşimlerini yönetir. </summary>
    /// <remarks> Raycast ile etkileşilebilir nesneleri algılar, bağlam oluşturur ve hedefe iletir. </remarks>
    public class OyuncuEtkileşimSistemi : MonoBehaviour
    {
        #region Sabitler
        private const float ALGI_YARIÇAPI = 0.055f;
        private const int ALGI_FRAME_ARALIĞI = 10; // Her 10 frame'de bir algılamayı günceller (yaklaşık 6 kez/saniye @60fps)

        private const string ETKİLEŞİLEBİLİR_KATMANI = "Etkileşilebilir";
        private const string ENGEL_KATMANI = "Engel";

        #endregion
        #region Veri

        private Oyuncu _oyuncu;
        private IEtkileşilebilir _mevcutHedef;
        private EtkileşimKanalı? _aktifTutmaKanalı;
        private float _basılıKalmaSüresi;
        private int _frameSayacı;

        private int _etkileşilebilirKatmanMaskesi;
        private int _engelKatmanMaskesi;

        #endregion
        #region Genel API

        /// <summary> Sistemi başlatır. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;

            _etkileşilebilirKatmanMaskesi = LayerMask.GetMask(ETKİLEŞİLEBİLİR_KATMANI);
            _engelKatmanMaskesi = LayerMask.GetMask(ENGEL_KATMANI);
        }

        /// <summary> Bir etkileşim kanalı tetiklendiğinde çağrılır. </summary>
        public void KanalTetiklendi(EtkileşimKanalı kanal)
        {
            IEtkileşimAracı araç = _oyuncu.EldekiAraç;

            if (araç != null && araç.KanalıDestekliyorMu(kanal))
            {
                EtkileşimBağlamı bağlam = BağlamOluştur(kanal);

                if (_mevcutHedef != null && araç.HedefleUyumluMu(_mevcutHedef))
                    araç.HedefeKullan(bağlam, _mevcutHedef);
                else
                    araç.Kullan(bağlam);

                return;
            }

            if (_mevcutHedef == null) return;
            if (!_mevcutHedef.EtkileşimeAçıkMı) return;
            if (!_mevcutHedef.KanalıDestekliyorMu(kanal)) return;

            EtkileşimBağlamı hedefBağlam = BağlamOluştur(kanal);
            EtkileşimSonucu sonuç = _mevcutHedef.EtkileşimBaşladı(hedefBağlam);

            if (_mevcutHedef.MevcutEtkileşimModu == EtkileşimModu.Anlık)
            {
                _mevcutHedef.EtkileşimBitti(hedefBağlam, sonuç);
                return;
            }

            _aktifTutmaKanalı = kanal;
            _basılıKalmaSüresi = 0f;
        }

        /// <summary> Bir etkileşim kanalı bırakıldığında çağrılır. </summary>
        public void KanalBırakıldı(EtkileşimKanalı kanal)
        {
            if (_aktifTutmaKanalı != kanal) return;

            _aktifTutmaKanalı = null;
            _basılıKalmaSüresi = 0f;

            if (_mevcutHedef != null)
            {
                _mevcutHedef.EtkileşimİlerlemesiGüncellendi(0f);
                _mevcutHedef.EtkileşimBitti(BağlamOluştur(kanal), EtkileşimSonucu.Başarısız);
            }
        }

        #endregion
        #region Unity Lifecycle

        private void Update()
        {
            HedefiGüncelle();
            TutmaİlerlemesiniGüncelle();
        }

        #endregion
        #region Dahili

        private void HedefiGüncelle()
        {
            _frameSayacı++;
            if (_frameSayacı < ALGI_FRAME_ARALIĞI) return;
            _frameSayacı = 0;

            IEtkileşilebilir yeniHedef = HedefTara();
            if (yeniHedef == _mevcutHedef) return;

            if (_aktifTutmaKanalı.HasValue && _mevcutHedef != null)
            {
                _mevcutHedef.EtkileşimİlerlemesiGüncellendi(0f);
                _mevcutHedef.EtkileşimBitti(BağlamOluştur(_aktifTutmaKanalı.Value), EtkileşimSonucu.Başarısız);
                _aktifTutmaKanalı = null;
                _basılıKalmaSüresi = 0f;
            }

            _mevcutHedef = yeniHedef;
            HedefDeğişti(_mevcutHedef);
        }

        private IEtkileşilebilir HedefTara()
        {
            Transform kamera = _oyuncu.KameraTransform;
            Ray ışın = new Ray(kamera.position, kamera.forward);

            if (!Physics.SphereCast(ışın, ALGI_YARIÇAPI, out RaycastHit çarpma, _oyuncu.İstatistikler.EtkileşimMesafesi.MevcutDeğer, _etkileşilebilirKatmanMaskesi))
                return null;

            if (GörüşHattıEngelleniyor(kamera.position, çarpma))
                return null;

            çarpma.collider.TryGetComponent(out IEtkileşilebilir etkileşilebilir);
            return etkileşilebilir;
        }

        private bool GörüşHattıEngelleniyor(Vector3 başlangıç, RaycastHit hedefÇarpma)
        {
            Vector3 yön = (hedefÇarpma.point - başlangıç).normalized;
            float mesafe = Vector3.Distance(başlangıç, hedefÇarpma.point);

            return Physics.Raycast(başlangıç, yön, mesafe, _engelKatmanMaskesi);
        }

        private void HedefDeğişti(IEtkileşilebilir yeniHedef)
        {
            // TODO: UI prompt güncellemesi buraya gelecek — UI sistemi kurulduğunda genişletilir
        }

        private EtkileşimBağlamı BağlamOluştur(EtkileşimKanalı kanal)
        {
            IEtkileşimAracı araç = _oyuncu.EldekiAraç;

            if (araç != null && !araç.HedefleUyumluMu(_mevcutHedef))
                araç = null;

            return new EtkileşimBağlamı(_oyuncu, araç, EtkileşimKaynağı.Dünya, kanal);
        }

        private void TutmaİlerlemesiniGüncelle()
        {
            if (!_aktifTutmaKanalı.HasValue) return;
            if (_mevcutHedef == null)
            {
                KanalBırakıldı(_aktifTutmaKanalı.Value);
                return;
            }

            _basılıKalmaSüresi += Time.deltaTime;
            float oran = Mathf.Clamp01(_basılıKalmaSüresi / _mevcutHedef.EtkileşimSüresi);
            _mevcutHedef.EtkileşimİlerlemesiGüncellendi(oran);

            if (oran >= 1f)
            {
                EtkileşimKanalı kanal = _aktifTutmaKanalı.Value;
                _aktifTutmaKanalı = null;
                _basılıKalmaSüresi = 0f;
                _mevcutHedef.EtkileşimBitti(BağlamOluştur(kanal), EtkileşimSonucu.Başarılı);
            }
        }

        #endregion
    }
}
