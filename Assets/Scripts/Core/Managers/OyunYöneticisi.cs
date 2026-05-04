using UnityEngine;
using Sirenix.OdinInspector;
using Sirk.Yönetici.Input;
using Sirk.Yönetici.Ses;
using Sirk.Yönetici.Ayarlar;
using Sirk.Yönetici.Kayıt;
using Sirk.Yönetici.Sahne;

namespace Sirk.Yönetici
{
    [RequireComponent(typeof(InputYöneticisi))]
    [RequireComponent(typeof(OyunDurumuYöneticisi))]
    [RequireComponent(typeof(SesYöneticisi))]
    [RequireComponent(typeof(AyarlarYöneticisi))]
    [RequireComponent(typeof(KayıtYöneticisi))]
    [RequireComponent(typeof(SahneYöneticisi))]
    /// <summary> Oyunun merkezi yöneticisi. Tüm alt yöneticilere bu sınıf üzerinden erişilir. </summary>
    public class OyunYöneticisi : MonoBehaviour
    {
        public static OyunYöneticisi Instance { get; private set; }

        #region Alt Yöneticiler

        [SerializeField, Required, FoldoutGroup("Alt Yöneticiler")] private InputYöneticisi _inputYöneticisi;
        [SerializeField, Required, FoldoutGroup("Alt Yöneticiler")] private OyunDurumuYöneticisi _durumYöneticisi;
        [SerializeField, Required, FoldoutGroup("Alt Yöneticiler")] private SesYöneticisi _sesYöneticisi;
        [SerializeField, Required, FoldoutGroup("Alt Yöneticiler")] private AyarlarYöneticisi _ayarlarYöneticisi;
        [SerializeField, Required, FoldoutGroup("Alt Yöneticiler")] private KayıtYöneticisi _kayıtYöneticisi;
        [SerializeField, Required, FoldoutGroup("Alt Yöneticiler")] private SahneYöneticisi _sahneYöneticisi;
        #endregion

        #region Genel API

        /// <summary> Input yöneticisine erişim noktası. </summary>
        public InputYöneticisi InputYöneticisi => _inputYöneticisi;

        /// <summary> Oyun durumu yöneticisine erişim noktası. </summary>
        public OyunDurumuYöneticisi DurumYöneticisi => _durumYöneticisi;

        /// <summary> Ses yöneticisine erişim noktası. </summary>
        public SesYöneticisi SesYöneticisi => _sesYöneticisi;

        /// <summary> Ayarlar yöneticisine erişim noktası. </summary>
        public AyarlarYöneticisi AyarlarYöneticisi => _ayarlarYöneticisi;

        /// <summary> Kayıt yöneticisine erişim noktası. </summary>
        public KayıtYöneticisi KayıtYöneticisi => _kayıtYöneticisi;

        /// <summary> Sahne yöneticisine erişim noktası. </summary>
        public SahneYöneticisi SahneYöneticisi => _sahneYöneticisi;

        #endregion

        #region Unity Lifecycle

        private void Awake()
        {
            if (Instance != null) { Destroy(gameObject); return; }

            Instance = this;
            DontDestroyOnLoad(gameObject);

            _inputYöneticisi = BulVeyaEkle(ref _inputYöneticisi);
            _durumYöneticisi = BulVeyaEkle(ref _durumYöneticisi);
            _sesYöneticisi = BulVeyaEkle(ref _sesYöneticisi);
            _ayarlarYöneticisi = BulVeyaEkle(ref _ayarlarYöneticisi);
            _kayıtYöneticisi = BulVeyaEkle(ref _kayıtYöneticisi);
            _sahneYöneticisi = BulVeyaEkle(ref _sahneYöneticisi);
        }

        private void Start()
        {
            _inputYöneticisi.Başlat(this);
            _durumYöneticisi.Başlat(this);
            _sesYöneticisi.Başlat(this);
            _ayarlarYöneticisi.Başlat(this);
            _sahneYöneticisi.Başlat(this);
        }

        private void OnDestroy()
        {
            if (Instance == this)
                Instance = null;
        }

        #endregion

        #region Dahili

        private T BulVeyaEkle<T>(ref T alan) where T : Component
        {
            if (alan != null) return alan;
            alan = GetComponent<T>();
            if (alan != null) return alan;
            alan = gameObject.AddComponent<T>();
            return alan;
        }

        #endregion
    }
}
