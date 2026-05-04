using System;
using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.İstatistikler
{
    /// <summary>
    /// Bir istatistiğin editörden düzenlenebilir tanım verilerini taşır.
    /// Tüm istatistikler tutarlı olarak bu struct üzerinden tanımlanır.
    /// </summary>
    [Serializable]
    public struct İstatistikTanımı
    {
        [HorizontalGroup("Satır1"), LabelWidth(70)]
        [Tooltip("İstatistiğin başlangıç ve varsayılan değeri.")]
        public float varsayılan;

        [HorizontalGroup("Satır1"), LabelText("Min/Maks"), ToggleLeft, LabelWidth(70)]
        [Tooltip("Minimum ve maksimum değerleri belirle.")]
        public bool sınırlarıBelirle;

        [ShowIf(nameof(sınırlarıBelirle)), HorizontalGroup("Satır2")]
        [Tooltip("İstatistiğin alt sınırı."), LabelWidth(80)]
        public float minimum;

        [ShowIf(nameof(sınırlarıBelirle)), HorizontalGroup("Satır2")]
        [Tooltip("İstatistiğin üst sınırı."), LabelWidth(80)]
        public float maksimum;

        /// <summary> Bu tanımdan yeni bir İstatistik nesnesi oluşturur. </summary>
        public İstatistik İstatistikOluştur() => new İstatistik(maksimum, minimum, varsayılan);
    }
}
