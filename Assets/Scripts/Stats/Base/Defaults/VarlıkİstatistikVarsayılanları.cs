using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.İstatistikler
{
    /// <summary> Tüm varlıkların ortak istatistiklerinin editörden düzenlenebilir varsayılan değerlerini taşır. </summary>
    public abstract class VarlıkİstatistikVarsayılanları : ScriptableObject
    {
        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı Can = new İstatistikTanımı
        {
            varsayılan = 100f,
            minimum = 0f,
            maksimum = 10000f
        };
    }
}
