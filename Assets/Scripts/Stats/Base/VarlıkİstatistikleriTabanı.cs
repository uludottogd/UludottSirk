using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.İstatistikler
{
    /// <summary> Tüm varlıkların istatistiklerini barındıran soyut taban MonoBehaviour sınıfı. </summary>
    /// <remarks> Varsayılan değerleri ScriptableObject'ten okur. </remarks>
    public abstract class VarlıkİstatistikleriTabanı : MonoBehaviour
    {
        #region Varsayılanlar

        [SerializeField, Required, BoxGroup("Varsayılanlar")]
        private VarlıkİstatistikVarsayılanları _varsayılanİstatistikler;

        #endregion
        #region Runtime Değerler

        /// <summary> Varlığın can istatistiği. </summary>
        [ShowInInspector, ReadOnly, FoldoutGroup("Runtime Değerler")]
        public İstatistik Can { get; protected set; }

        /// <summary> Varsayılan değerlere erişim noktası. </summary>
        protected VarlıkİstatistikVarsayılanları Varsayılanlar => _varsayılanİstatistikler;

        #endregion
        #region Unity Lifecycle

        private void Awake()
        {
            İstatistikleriAyarla();
        }

        #endregion
        #region Dahili

        /// <summary> Türeyen sınıfın kendi istatistiklerini ayarlamasını sağlar. </summary>
        protected virtual void İstatistikleriAyarla()
        {
            VarlıkİstatistikVarsayılanları varsayılanlar = Varsayılanlar as VarlıkİstatistikVarsayılanları;

            if (varsayılanlar == null)
            {
                Debug.LogError("[VarlıkİstatistikleriTabanı] Varsayılanlar VarlıkİstatistikVarsayılanları tipinde değil.");
                return;
            }

            Can = varsayılanlar.Can.İstatistikOluştur();
        }

        #endregion
    }
}
