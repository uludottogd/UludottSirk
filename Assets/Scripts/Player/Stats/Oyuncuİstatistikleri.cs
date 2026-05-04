using UnityEngine;
using Sirenix.OdinInspector;
using Sirk.İstatistikler;

namespace Sirk.Oyuncu.İstatistikler
{
    /// <summary> Oyuncuya ait istatistikleri barındırır. </summary>
    /// <remarks> Varsayılan değerleri OyuncuİstatistikVarsayılanları ScriptableObject'inden okur. </remarks>
    public class Oyuncuİstatistikleri : FizikselVarlıkİstatistikleri
    {
        #region Runtime Değerler

        /// <summary> Oyuncunun hareket hızı. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik HareketHızı { get; private set; }

        /// <summary> Oyuncunun koşma durumundayken hareket hızına uygulanan çarpan. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik KoşmaHızÇarpanı { get; private set; }

        /// <summary> Oyuncunun saklanma durumundayken hareket hızına uygulanan çarpan. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik SaklanmaHızÇarpanı { get; private set; }

        /// <summary> Oyuncunun zıplama gücü. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik ZıplamaGücü { get; private set; }

        /// <summary> Oyuncunun normal uzunluk değeri. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik NormalUzunluk { get; private set; }

        /// <summary> Oyuncunun eğilme uzunluk çarpanı. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik EğilmeUzunlukÇarpanı { get; private set; }

        /// <summary> Oyuncunun genişlikı. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik Genişlik { get; private set; }

        /// <summary> Oyuncunun etkileşim mesafesi. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik EtkileşimMesafesi { get; private set; }

        /// <summary> Fare hassasiyetine uygulanan çarpan. </summary>
        /// <remarks> Temel hassasiyet ayarlar sisteminden gelir; bu değer üzerine uygulanır. </remarks>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik FareHassasiyetiÇarpanı { get; private set; }

        #endregion

        protected override void İstatistikleriAyarla()
        {
            OyuncuİstatistikVarsayılanları oyuncuVarsayılanları = Varsayılanlar as OyuncuİstatistikVarsayılanları;

            if (oyuncuVarsayılanları == null)
            {
                Debug.LogError("[Oyuncuİstatistikleri] Varsayılanlar OyuncuİstatistikVarsayılanları tipinde değil.");
                return;
            }

            base.İstatistikleriAyarla();

            HareketHızı = oyuncuVarsayılanları.HareketHızı.İstatistikOluştur();
            KoşmaHızÇarpanı = oyuncuVarsayılanları.KoşmaHızÇarpanı.İstatistikOluştur();
            SaklanmaHızÇarpanı = oyuncuVarsayılanları.SaklanmaHızÇarpanı.İstatistikOluştur();
            ZıplamaGücü = oyuncuVarsayılanları.ZıplamaGücü.İstatistikOluştur();
            NormalUzunluk = oyuncuVarsayılanları.NormalUzunluk.İstatistikOluştur();
            EğilmeUzunlukÇarpanı = oyuncuVarsayılanları.EğilmeUzunlukÇarpanı.İstatistikOluştur();
            Genişlik = oyuncuVarsayılanları.Genişlik.İstatistikOluştur();
            EtkileşimMesafesi = oyuncuVarsayılanları.EtkileşimMesafesi.İstatistikOluştur();
            FareHassasiyetiÇarpanı = oyuncuVarsayılanları.FareHassasiyetiÇarpanı.İstatistikOluştur();
        }
    }
}
