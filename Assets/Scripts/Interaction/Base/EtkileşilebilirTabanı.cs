using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.Etkileşim
{
    /// <summary> Tüm etkileşilebilir nesnelerin türeyeceği soyut taban sınıfı. </summary>
    /// <remarks> IEtkileşilebilir arayüzünü implemente eder ve ortak davranışları sağlar. </remarks>
    public abstract class EtkileşilebilirTabanı : MonoBehaviour, IEtkileşilebilir
    {
        #region Ayarlar

        [SerializeField, Tooltip("Bu nesne başlangıçta etkileşime açık mı?")]
        private bool _başlangıçtaAktif = true;

        [SerializeField, Tooltip("Nesnenin etkileşim modu.")]
        private EtkileşimModu _mevcutEtkileşimModu = EtkileşimModu.Anlık;

        [SerializeField, ShowIf("@_mevcutEtkileşimModu == EtkileşimModu.Tutma"), Tooltip("Tutma modunda gereken süre.")]
        private float _etkileşimSüresi = 1f;

        #endregion
        #region Durum

        public bool EtkileşimeAçıkMı { get; private set; }

        public EtkileşimModu MevcutEtkileşimModu => _mevcutEtkileşimModu;

        public float EtkileşimSüresi => _etkileşimSüresi;

        #endregion
        #region Unity Lifecycle

        private void Awake()
        {
            EtkileşimeAçıkMı = _başlangıçtaAktif;
        }

        #endregion
        #region Genel API

        /// <summary> Etkileşimi etkinleştirir veya devre dışı bırakır. </summary>
        public void EtkileşimiAyarla(bool aktiflik)
        {
            EtkileşimeAçıkMı = aktiflik;
        }

        public virtual bool KanalıDestekliyorMu(EtkileşimKanalı kanal) => true;

        public abstract string PromptMetni(in EtkileşimBağlamı bağlam);

        public abstract EtkileşimSonucu EtkileşimBaşladı(in EtkileşimBağlamı bağlam);

        public virtual void EtkileşimBitti(in EtkileşimBağlamı bağlam, EtkileşimSonucu sonuç) { }

        public virtual void EtkileşimİlerlemesiGüncellendi(float oran) { }

        #endregion
    }
}
