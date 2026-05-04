using UnityEngine;
using Sirenix.OdinInspector;
using Sirk.Yönetici;
using Sirk.Yönetici.Input;
using Sirk.Yönetici.Ayarlar;
using Sirk.Etkileşim;
using Sirk.Oyuncu.Input;
using Sirk.Oyuncu.İstatistikler;
using Sirk.Oyuncu.Bakış;
using Sirk.Oyuncu.Hareket;
using Sirk.Oyuncu.Etkileşim;
using Sirk.Oyuncu.Fizik;
using Sirk.Oyuncu.Görsel;
using Sirk.Oyuncu.DurumMakinesi;

namespace Sirk.Oyuncu
{
    [RequireComponent(typeof(OyuncuInputSistemi))]
    [RequireComponent(typeof(Oyuncuİstatistikleri))]
    [RequireComponent(typeof(OyuncuBakışSistemi))]
    [RequireComponent(typeof(OyuncuHareketSistemi))]
    [RequireComponent(typeof(OyuncuEtkileşimSistemi))]
    [RequireComponent(typeof(OyuncuFizikSistemi))]
    [RequireComponent(typeof(OyuncuGörselSistemi))]
    [RequireComponent(typeof(OyuncuDurumMakinesi))]
    /// <summary> Oyuncu nesnesinin merkez sınıfı. </summary>
    /// <remarks> Alt sistemlere referans tutar ve dışarıya erişim noktası sağlar. </remarks>
    public class Oyuncu : MonoBehaviour, IEtkileşimci
    {
        #region Referanslar

        [SerializeField, Required, FoldoutGroup("Referanslar")] private Rigidbody _oyuncuRigidbody;
        [SerializeField, Required, FoldoutGroup("Referanslar")] private CapsuleCollider _oyuncuCollider;
        [SerializeField, Required, FoldoutGroup("Referanslar")] private Transform _meshTransform;
        [SerializeField, Required, FoldoutGroup("Referanslar")] private Transform _kameraTransform;

        private InputYöneticisi _inputYöneticisi;
        private AyarlarYöneticisi _ayarlarYöneticisi;

        #endregion
        #region Oyuncu Sistemleri

        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuInputSistemi _inputSistemi;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private Oyuncuİstatistikleri _istatistikler;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuBakışSistemi _bakışSistemi;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuHareketSistemi _hareketSistemi;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuEtkileşimSistemi _etkileşimSistemi;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuFizikSistemi _fizikSistemi;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuGörselSistemi _görselSistemi;
        [SerializeField, Required, FoldoutGroup("Oyuncu Sistemleri")] private OyuncuDurumMakinesi _durumMakinesi;
        #endregion

        #region Referans Erişimleri

        /// <summary> Oyuncunun rigidbody'sine erişim noktası. </summary>
        public Rigidbody OyuncuRigidbody => _oyuncuRigidbody;

        /// <summary> Oyuncunun collider'ına erişim noktası. </summary>
        public CapsuleCollider OyuncuCollider => _oyuncuCollider;

        /// <summary> Oyuncunun mesh'ine erişim noktası. </summary>
        public Transform MeshTransform => _meshTransform;

        /// <summary> Oyuncunun kamerasına erişim noktası. </summary>
        public Transform KameraTransform => _kameraTransform;

        /// <summary> Input yöneticisine erişim noktası. </summary>
        public InputYöneticisi InputYöneticisi => _inputYöneticisi;

        /// <summary> Ayarlar yöneticisine erişim noktası. </summary>
        public AyarlarYöneticisi AyarlarYöneticisi => _ayarlarYöneticisi;

        #endregion
        #region Sistem Erişimleri

        /// <summary> Oyuncunun input sistemine erişim noktası. </summary>
        public OyuncuInputSistemi InputSistemi => _inputSistemi;

        /// <summary> Oyuncunun istatistiklerine erişim noktası. </summary>
        public Oyuncuİstatistikleri İstatistikler => _istatistikler;

        /// <summary> Oyuncunun bakış sistemine erişim noktası. </summary>
        public OyuncuBakışSistemi BakışSistemi => _bakışSistemi;

        /// <summary> Oyuncunun hareket sistemine erişim noktası. </summary>
        public OyuncuHareketSistemi HareketSistemi => _hareketSistemi;

        /// <summary> Oyuncunun etkileşim sistemine erişim noktası. </summary>
        public OyuncuEtkileşimSistemi EtkileşimSistemi => _etkileşimSistemi;

        /// <summary> Oyuncunun fizik sistemine erişim noktası. </summary>
        public OyuncuFizikSistemi FizikSistemi => _fizikSistemi;

        /// <summary> Oyuncunun görsel sistemine erişim noktası. </summary>
        public OyuncuGörselSistemi GörselSistemi => _görselSistemi;

        /// <summary> Oyuncunun durum makinesine erişim noktası. </summary>
        public OyuncuDurumMakinesi DurumMakinesi => _durumMakinesi;

        #endregion
        #region Durumlar

        // TODO: Envanter sistemi eklendiğinde Tutma yapısı oraya taşınacak.
        /// <summary> Oyuncunun şu an elinde tuttuğu araç. Yoksa null. </summary>
        public IEtkileşimAracı EldekiAraç => null; // Tutma sistemi eklenince güncellenir

        #endregion
        #region Unity Lifecycle

        private void Awake()
        {
            _oyuncuRigidbody = BulVeyaEkle(ref _oyuncuRigidbody);
            _oyuncuCollider = BulVeyaEkle(ref _oyuncuCollider);

            if (_kameraTransform == null)
                _kameraTransform = Camera.main.transform;

            _inputYöneticisi = OyunYöneticisi.Instance.InputYöneticisi;
            _ayarlarYöneticisi = OyunYöneticisi.Instance.AyarlarYöneticisi;

            _inputSistemi = BulVeyaEkle(ref _inputSistemi);
            _istatistikler = BulVeyaEkle(ref _istatistikler);
            _bakışSistemi = BulVeyaEkle(ref _bakışSistemi);
            _hareketSistemi = BulVeyaEkle(ref _hareketSistemi);
            _etkileşimSistemi = BulVeyaEkle(ref _etkileşimSistemi);
            _fizikSistemi = BulVeyaEkle(ref _fizikSistemi);
            _görselSistemi = BulVeyaEkle(ref _görselSistemi);
            _durumMakinesi = BulVeyaEkle(ref _durumMakinesi);
        }

        private void Start()
        {
            _inputSistemi.Başlat(this);
            _bakışSistemi.Başlat(this);
            _hareketSistemi.Başlat(this);
            _etkileşimSistemi.Başlat(this);
            _fizikSistemi.Başlat(this);
            _görselSistemi.Başlat(this);
            _durumMakinesi.Başlat(this);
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
