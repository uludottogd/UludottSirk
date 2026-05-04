using System;
using UnityEngine;
using Sirenix.OdinInspector;

namespace Sirk.İstatistikler
{
    /// <summary> Minimum ve maksimum sınırları olan, oyun genelinde her varlık tarafından kullanılabilen genel istatistik sınıfı. </summary>
    public class İstatistik
    {
        private const float VARSAYILAN_MİNİMUM = 0f;

        private float _mevcutDeğer;
        private float _minimumDeğer;
        private float _maksimumDeğer;

        /// <summary> Değer değiştiğinde tetiklenir. Yeni değeri iletir. </summary>
        public event Action<float> DeğerDeğişti;

        /// <summary> İstatistiğin anlık değeri. Atamalar min-maks arasında sıkıştırılır. </summary>
        [ShowInInspector, HideLabel]
        [ProgressBar("_minimumDeğer", "_maksimumDeğer", 0.4f, 0.8f, 0.4f)]
        public float MevcutDeğer
        {
            get => _mevcutDeğer;
            set
            {
                float sıkıştırılmışDeğer = Mathf.Clamp(value, _minimumDeğer, _maksimumDeğer);
                if (Mathf.Approximately(_mevcutDeğer, sıkıştırılmışDeğer)) return;
                _mevcutDeğer = sıkıştırılmışDeğer;
                DeğerDeğişti?.Invoke(_mevcutDeğer); // Değer değiştiğinde dinleyicilere yeni değeri iletir.
            }
        }

        /// <summary> İstatistiğin alt sınırı. </summary>
        public float MinimumDeğer => _minimumDeğer;

        /// <summary> İstatistiğin üst sınırı. </summary>
        public float MaksimumDeğer => _maksimumDeğer;

        /// <summary> İstatistiğin maksimuma oranı. 0 ile 1 arasında döner. </summary>
        public float Oran => _maksimumDeğer > 0f ? _mevcutDeğer / _maksimumDeğer : 0f;

        /// <summary> Yeni bir istatistik oluşturur. Başlangıç değeri belirtilmezse maksimuma eşit başlar. </summary>
        public İstatistik(float maksimum, float minimum = VARSAYILAN_MİNİMUM, float? başlangıçDeğer = null)
        {
            _minimumDeğer = minimum;
            _maksimumDeğer = maksimum;
            _mevcutDeğer = Mathf.Clamp(başlangıçDeğer ?? maksimum, minimum, maksimum);
        }
    }
}
