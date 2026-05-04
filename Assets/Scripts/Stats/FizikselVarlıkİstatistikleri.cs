using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.İstatistikler
{
    [RequireComponent(typeof(Rigidbody))]
    /// <summary> Fiziksel varlığa ait istatistikleri barındırır. </summary>
    /// <remarks> Varsayılan değerleri FizikselVarlıkİstatistikVarsayılanları ScriptableObject'inden okur. </remarks>
    public class FizikselVarlıkİstatistikleri : VarlıkİstatistikleriTabanı
    {
        #region Runtime Değerler

        /// <summary> Fiziksel varlığın ağırlığı. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik Ağırlık { get; private set; }
        #endregion

        protected override void İstatistikleriAyarla()
        {
            FizikselVarlıkİstatistikVarsayılanları varsayılanlar = Varsayılanlar as FizikselVarlıkİstatistikVarsayılanları;

            if (varsayılanlar == null)
            {
                Debug.LogError("[FizikselVarlıkİstatistikleri] Varsayılanlar FizikselVarlıkİstatistikVarsayılanları tipinde değil.");
                return;
            }

            base.İstatistikleriAyarla();

            Ağırlık = varsayılanlar.Ağırlık.İstatistikOluştur();
        }
    }
}
