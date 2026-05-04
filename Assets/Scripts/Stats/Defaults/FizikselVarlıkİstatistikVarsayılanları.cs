using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.İstatistikler
{
    [CreateAssetMenu(fileName = "FizikselVarlıkİstatistikVarsayılanları", menuName = "Sirk/İstatistikler/Fiziksel Varlık İstatistik Varsayılanları")]
    /// <summary> Fiziksel varlığa ait istatistiklerin editörden düzenlenebilir varsayılan değerlerini taşır. </summary>
    public class FizikselVarlıkİstatistikVarsayılanları : VarlıkİstatistikVarsayılanları
    {
        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı Ağırlık = new İstatistikTanımı
        {
            varsayılan = 70f,
            minimum = 0f,
            maksimum = 1000f
        };
    }
}
