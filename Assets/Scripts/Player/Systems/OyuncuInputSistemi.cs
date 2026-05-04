using UnityEngine;
using Sirk.Etkileşim;

namespace Sirk.Oyuncu.Input
{
    /// <summary>
    /// Oyuncuya ait tüm input okumalarını merkezi olarak yönetir.
    /// Ham input'u diğer sistemlere iletir, durum geçişlerini ve anlık eylemleri tetikler.
    /// </summary>
    public class OyuncuInputSistemi : MonoBehaviour
    {
        #region Veri

        private Oyuncu _oyuncu;

        #endregion
        #region Unity Lifecycle

        private void Update()
        {
            DurumGeçişleriniKontrolEt();
            AnlıkEylemleriKontrolEt();
        }

        #endregion
        #region Genel API

        /// <summary>Sistemi başlatır ve gerekli referansı alır.</summary>
        public void Başlat(Oyuncu oyuncu)
        {
            _oyuncu = oyuncu;
        }

        /// <summary>WASD / joystick hareket girdisini döndürür.</summary>
        public Vector2 HareketGirdisi() => _oyuncu.InputYöneticisi.HareketGirdisi();

        /// <summary>Fare delta girdisini döndürür.</summary>
        public Vector2 BakışGirdisi() => _oyuncu.InputYöneticisi.BakışGirdisi();

        #endregion
        #region Dahili

        private void DurumGeçişleriniKontrolEt()
        {
            if (_oyuncu.InputYöneticisi.EğilBasıldı())
                _oyuncu.DurumMakinesi.SaklanmayaGeç();
            else if (_oyuncu.InputYöneticisi.KoşBasıldı())
                _oyuncu.DurumMakinesi.KoşmayaGeç();
            else if (_oyuncu.InputYöneticisi.EğilBırakıldı() || _oyuncu.InputYöneticisi.KoşBırakıldı())
                _oyuncu.DurumMakinesi.NormaleDön();
        }

        private void AnlıkEylemleriKontrolEt()
        {
            if (_oyuncu.InputYöneticisi.ZıplaTetiklendi())
                _oyuncu.FizikSistemi.Zıpla();


            if (_oyuncu.InputYöneticisi.EnvanterAçTetiklendi())
                _oyuncu.InputYöneticisi.EnvanterHaritasınıEtkinleştir();

            if (_oyuncu.InputYöneticisi.EnvanterKapatTetiklendi())
                _oyuncu.InputYöneticisi.OyuncuHaritalarınıEtkinleştir();


            if (_oyuncu.InputYöneticisi.MenüAçTetiklendi())
                _oyuncu.InputYöneticisi.MenüHaritasınıEtkinleştir();

            if (_oyuncu.InputYöneticisi.MenüKapatTetiklendi())
                _oyuncu.InputYöneticisi.OyuncuHaritalarınıEtkinleştir();

            KanalGirişleriniKontrolEt();
        }

        private void KanalGirişleriniKontrolEt()
        {
            // Basıldı — tutma modu desteği olan kanallar
            if (_oyuncu.InputYöneticisi.BirincilEylemBasıldı())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.BirincilEylem);

            if (_oyuncu.InputYöneticisi.İkincilEylemBasıldı())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.İkincilEylem);

            if (_oyuncu.InputYöneticisi.ÜçüncülEylemBasıldı())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.ÜçüncülEylem);

            if (_oyuncu.InputYöneticisi.DördüncülEylemBasıldı())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.DördüncülEylem);

            if (_oyuncu.InputYöneticisi.BeşincilEylemBasıldı())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.BeşincilEylem);

            if (_oyuncu.InputYöneticisi.AltıncılEylemBasıldı())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.AltıncılEylem);

            // Bırakıldı — tutma modu desteği olan kanallar
            if (_oyuncu.InputYöneticisi.BirincilEylemBırakıldı())
                _oyuncu.EtkileşimSistemi.KanalBırakıldı(EtkileşimKanalı.BirincilEylem);

            if (_oyuncu.InputYöneticisi.İkincilEylemBırakıldı())
                _oyuncu.EtkileşimSistemi.KanalBırakıldı(EtkileşimKanalı.İkincilEylem);

            if (_oyuncu.InputYöneticisi.ÜçüncülEylemBırakıldı())
                _oyuncu.EtkileşimSistemi.KanalBırakıldı(EtkileşimKanalı.ÜçüncülEylem);

            if (_oyuncu.InputYöneticisi.DördüncülEylemBırakıldı())
                _oyuncu.EtkileşimSistemi.KanalBırakıldı(EtkileşimKanalı.DördüncülEylem);

            if (_oyuncu.InputYöneticisi.BeşincilEylemBırakıldı())
                _oyuncu.EtkileşimSistemi.KanalBırakıldı(EtkileşimKanalı.BeşincilEylem);

            if (_oyuncu.InputYöneticisi.AltıncılEylemBırakıldı())
                _oyuncu.EtkileşimSistemi.KanalBırakıldı(EtkileşimKanalı.AltıncılEylem);

            // Tetiklendi — anlık kanallar

            if (_oyuncu.InputYöneticisi.KaydırmaYukarıTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.KaydırmaYukarı);

            if (_oyuncu.InputYöneticisi.KaydırmaAşağıTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.KaydırmaAşağı);

            if (_oyuncu.InputYöneticisi.AlTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Al);

            if (_oyuncu.InputYöneticisi.BırakTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Bırak);

            if (_oyuncu.InputYöneticisi.FırlatTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Fırlat);

            if (_oyuncu.InputYöneticisi.YerleştirTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Yerleştir);

            if (_oyuncu.InputYöneticisi.İnceleTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.İncele);

            if (_oyuncu.InputYöneticisi.DiyalogBaşlatTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.DiyalogBaşlat);

            // Hotbar slotları
            for (int i = 1; i <= 9; i++)
            {
                if (_oyuncu.InputYöneticisi.HotbarSlotTetiklendi(i))
                    _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.HotbarSlot1 + (i - 1));
            }

            // Tetiklendi — envanter
            if (_oyuncu.InputYöneticisi.HızlıKullanTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.HızlıKullan);

            if (_oyuncu.InputYöneticisi.EnvanterBırakTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Bırak);

            if (_oyuncu.InputYöneticisi.EnvanterOnaylaTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Onayla);

            if (_oyuncu.InputYöneticisi.EnvanterReddetTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Reddet);

            if (_oyuncu.InputYöneticisi.EnvanterİptalTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.İptal);

            // Tetiklendi — diyalog
            if (_oyuncu.InputYöneticisi.DiyalogİlerletTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Diyalogİlerlet);

            if (_oyuncu.InputYöneticisi.DiyalogAtlaTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.DiyalogAtla);

            if (_oyuncu.InputYöneticisi.SeçenekBirincilTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.SeçenekBirincil);

            if (_oyuncu.InputYöneticisi.SeçenekİkincilTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Seçenekİkincil);

            if (_oyuncu.InputYöneticisi.SeçenekÜçüncülTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.SeçenekÜçüncül);

            if (_oyuncu.InputYöneticisi.SeçenekDördüncülTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.SeçenekDördüncül);

            if (_oyuncu.InputYöneticisi.DiyalogOnaylaTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Onayla);

            if (_oyuncu.InputYöneticisi.DiyalogReddetTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Reddet);

            if (_oyuncu.InputYöneticisi.DiyalogİptalTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.İptal);

            if (_oyuncu.InputYöneticisi.DiyalogBitirTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.DiyalogBitir);

            // Tetiklendi — menü
            if (_oyuncu.InputYöneticisi.MenüOnaylaTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Onayla);

            if (_oyuncu.InputYöneticisi.MenüReddetTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Reddet);

            if (_oyuncu.InputYöneticisi.MenüİptalTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.İptal);

            if (_oyuncu.InputYöneticisi.MenüKaydırmaYukarıTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.KaydırmaYukarı);

            if (_oyuncu.InputYöneticisi.MenüKaydırmaAşağıTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.KaydırmaAşağı);

            if (_oyuncu.InputYöneticisi.MenüÖncekiTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Önceki);

            if (_oyuncu.InputYöneticisi.MenüSonrakiTetiklendi())
                _oyuncu.EtkileşimSistemi.KanalTetiklendi(EtkileşimKanalı.Sonraki);
        }

        #endregion
    }
}
