using UnityEngine;
using UnityEngine.InputSystem;
using Sirenix.OdinInspector;

namespace Sirk.Yönetici.Input
{
    [RequireComponent(typeof(PlayerInput))]
    /// <summary> Tüm input okumalarının ve harita geçişlerinin merkezi. OyunYöneticisi üzerinden erişilir. </summary>
    public class InputYöneticisi : MonoBehaviour
    {
        [SerializeField, Required] private PlayerInput _playerInput;

        #region Veri

        private OyunYöneticisi _oyunYöneticisi;

        private InputActionMap _hareketHaritası;
        private InputActionMap _eylemlerHaritası;
        private InputActionMap _envanterHaritası;
        private InputActionMap _diyalogHaritası;
        private InputActionMap _menüHaritası;

        // Hareket
        private InputAction _yürümeEylemi;
        private InputAction _bakışEylemi;
        private InputAction _zıplaEylemi;
        private InputAction _eğilEylemi;
        private InputAction _koşEylemi;

        // Eylemler
        private InputAction _birincilEylemEylemi;
        private InputAction _ikincilEylemEylemi;
        private InputAction _üçüncülEylemEylemi;
        private InputAction _dördüncülEylemEylemi;
        private InputAction _beşincilEylemEylemi;
        private InputAction _altıncılEylemEylemi;
        private InputAction _kaydırmaTekerleğiEylemi;
        private InputAction _alEylemi;
        private InputAction _bırakEylemi;
        private InputAction _fırlatEylemi;
        private InputAction _yerleştirEylemi;
        private InputAction _inceleEylemi;
        private InputAction _envanterAçEylemi;
        private InputAction _hotbarSlot1Eylemi;
        private InputAction _hotbarSlot2Eylemi;
        private InputAction _hotbarSlot3Eylemi;
        private InputAction _hotbarSlot4Eylemi;
        private InputAction _hotbarSlot5Eylemi;
        private InputAction _hotbarSlot6Eylemi;
        private InputAction _hotbarSlot7Eylemi;
        private InputAction _hotbarSlot8Eylemi;
        private InputAction _hotbarSlot9Eylemi;
        private InputAction _diyalogBaşlatEylemi;
        private InputAction _menüAçEylemi;

        // Envanter
        private InputAction _envanterGezinEylemi;
        private InputAction _hızlıKullanEylemi;
        private InputAction _envanterBırakEylemi;
        private InputAction _envanterOnaylaEylemi;
        private InputAction _envanterReddetEylemi;
        private InputAction _envanterİptalEylemi;
        private InputAction _envanterKapatEylemi;

        // Diyalog
        private InputAction _diyalogİlerletEylemi;
        private InputAction _diyalogAtlaEylemi;
        private InputAction _seçenekBirincilEylemi;
        private InputAction _seçenekİkincilEylemi;
        private InputAction _seçenekÜçüncülEylemi;
        private InputAction _seçenekDördüncülEylemi;
        private InputAction _diyalogOnaylaEylemi;
        private InputAction _diyalogReddetEylemi;
        private InputAction _diyalogİptalEylemi;
        private InputAction _diyalogBitirEylemi;

        // Menü
        private InputAction _menüGezinEylemi;
        private InputAction _menüOnaylaEylemi;
        private InputAction _menüReddetEylemi;
        private InputAction _menüİptalEylemi;
        private InputAction _işaretleEylemi;
        private InputAction _solTıklaEylemi;
        private InputAction _sağTıklaEylemi;
        private InputAction _ortaTıklaEylemi;
        private InputAction _menüKaydırmaTekerleğiEylemi;
        private InputAction _öncekiEylemi;
        private InputAction _sonrakiEylemi;
        private InputAction _menüKapatEylemi;

        #endregion
        #region Unity Lifecycle

        private void Awake()
        {
            _playerInput = BulVeyaEkle(ref _playerInput);

            _hareketHaritası = _playerInput.actions.FindActionMap("Hareket");
            _eylemlerHaritası = _playerInput.actions.FindActionMap("Eylemler");
            _envanterHaritası = _playerInput.actions.FindActionMap("Envanter");
            _diyalogHaritası = _playerInput.actions.FindActionMap("Diyalog");
            _menüHaritası = _playerInput.actions.FindActionMap("Menü");

            _yürümeEylemi = _hareketHaritası["Yürüme"];
            _bakışEylemi = _hareketHaritası["Bakış"];
            _zıplaEylemi = _hareketHaritası["Zıpla"];
            _eğilEylemi = _hareketHaritası["Eğil"];
            _koşEylemi = _hareketHaritası["Koş"];

            _birincilEylemEylemi = _eylemlerHaritası["BirincilEylem"];
            _ikincilEylemEylemi = _eylemlerHaritası["İkincilEylem"];
            _üçüncülEylemEylemi = _eylemlerHaritası["ÜçüncülEylem"];
            _dördüncülEylemEylemi = _eylemlerHaritası["DördüncülEylem"];
            _beşincilEylemEylemi = _eylemlerHaritası["BeşincilEylem"];
            _altıncılEylemEylemi = _eylemlerHaritası["AltıncılEylem"];
            _kaydırmaTekerleğiEylemi = _eylemlerHaritası["KaydırmaTekerleği"];
            _alEylemi = _eylemlerHaritası["Al"];
            _bırakEylemi = _eylemlerHaritası["Bırak"];
            _fırlatEylemi = _eylemlerHaritası["Fırlat"];
            _yerleştirEylemi = _eylemlerHaritası["Yerleştir"];
            _inceleEylemi = _eylemlerHaritası["İncele"];
            _envanterAçEylemi = _eylemlerHaritası["EnvanterAç"];
            _hotbarSlot1Eylemi = _eylemlerHaritası["HotbarSlot1"];
            _hotbarSlot2Eylemi = _eylemlerHaritası["HotbarSlot2"];
            _hotbarSlot3Eylemi = _eylemlerHaritası["HotbarSlot3"];
            _hotbarSlot4Eylemi = _eylemlerHaritası["HotbarSlot4"];
            _hotbarSlot5Eylemi = _eylemlerHaritası["HotbarSlot5"];
            _hotbarSlot6Eylemi = _eylemlerHaritası["HotbarSlot6"];
            _hotbarSlot7Eylemi = _eylemlerHaritası["HotbarSlot7"];
            _hotbarSlot8Eylemi = _eylemlerHaritası["HotbarSlot8"];
            _hotbarSlot9Eylemi = _eylemlerHaritası["HotbarSlot9"];
            _diyalogBaşlatEylemi = _eylemlerHaritası["DiyalogBaşlat"];
            _menüAçEylemi = _eylemlerHaritası["MenüAç"];

            _envanterGezinEylemi = _envanterHaritası["Gezin"];
            _hızlıKullanEylemi = _envanterHaritası["HızlıKullan"];
            _envanterBırakEylemi = _envanterHaritası["Bırak"];
            _envanterOnaylaEylemi = _envanterHaritası["Onayla"];
            _envanterReddetEylemi = _envanterHaritası["Reddet"];
            _envanterİptalEylemi = _envanterHaritası["İptal"];
            _envanterKapatEylemi = _envanterHaritası["EnvanterKapat"];

            _diyalogİlerletEylemi = _diyalogHaritası["Diyalogİlerlet"];
            _diyalogAtlaEylemi = _diyalogHaritası["DiyalogAtla"];
            _seçenekBirincilEylemi = _diyalogHaritası["SeçenekBirincil"];
            _seçenekİkincilEylemi = _diyalogHaritası["Seçenekİkincil"];
            _seçenekÜçüncülEylemi = _diyalogHaritası["SeçenekÜçüncül"];
            _seçenekDördüncülEylemi = _diyalogHaritası["SeçenekDördüncül"];
            _diyalogOnaylaEylemi = _diyalogHaritası["Onayla"];
            _diyalogReddetEylemi = _diyalogHaritası["Reddet"];
            _diyalogİptalEylemi = _diyalogHaritası["İptal"];
            _diyalogBitirEylemi = _diyalogHaritası["DiyalogBitir"];

            _menüGezinEylemi = _menüHaritası["Gezin"];
            _menüOnaylaEylemi = _menüHaritası["Onayla"];
            _menüReddetEylemi = _menüHaritası["Reddet"];
            _menüİptalEylemi = _menüHaritası["İptal"];
            _işaretleEylemi = _menüHaritası["İşaretle"];
            _solTıklaEylemi = _menüHaritası["SolTıkla"];
            _sağTıklaEylemi = _menüHaritası["SağTıkla"];
            _ortaTıklaEylemi = _menüHaritası["OrtaTıkla"];
            _menüKaydırmaTekerleğiEylemi = _menüHaritası["KaydırmaTekerleği"];
            _öncekiEylemi = _menüHaritası["Önceki"];
            _sonrakiEylemi = _menüHaritası["Sonraki"];
            _menüKapatEylemi = _menüHaritası["MenüKapat"];

            _envanterHaritası.Disable();
            _diyalogHaritası.Disable();
            _menüHaritası.Disable();
            _hareketHaritası.Enable();
            _eylemlerHaritası.Enable();
        }

        #endregion
        #region Genel API

        public void Başlat(OyunYöneticisi oyunYöneticisi)
        {
            _oyunYöneticisi = oyunYöneticisi;

            OyuncuHaritalarınıEtkinleştir();
        }

        /// <summary> Oyuncu haritalarını etkinleştirir, diğerlerini devre dışı bırakır. </summary>
        public void OyuncuHaritalarınıEtkinleştir()
        {
            _envanterHaritası.Disable();
            _diyalogHaritası.Disable();
            _menüHaritası.Disable();
            _hareketHaritası.Enable();
            _eylemlerHaritası.Enable();
        }

        /// <summary> Envanter haritasını etkinleştirir, diğerlerini devre dışı bırakır. </summary>
        public void EnvanterHaritasınıEtkinleştir()
        {
            _hareketHaritası.Disable();
            _eylemlerHaritası.Disable();
            _diyalogHaritası.Disable();
            _menüHaritası.Disable();
            _envanterHaritası.Enable();
        }

        /// <summary> Diyalog haritasını etkinleştirir, diğerlerini devre dışı bırakır. </summary>
        public void DiyalogHaritasınıEtkinleştir()
        {
            _hareketHaritası.Disable();
            _eylemlerHaritası.Disable();
            _envanterHaritası.Disable();
            _menüHaritası.Disable();
            _diyalogHaritası.Enable();
        }

        /// <summary> Menü haritasını etkinleştirir, diğerlerini devre dışı bırakır. </summary>
        public void MenüHaritasınıEtkinleştir()
        {
            _hareketHaritası.Disable();
            _eylemlerHaritası.Disable();
            _envanterHaritası.Disable();
            _diyalogHaritası.Disable();
            _menüHaritası.Enable();
        }

        /// <summary> Tüm input haritalarını devre dışı bırakır. </summary>
        public void TümHaritalarıDevreDışıBırak()
        {
            _hareketHaritası.Disable();
            _eylemlerHaritası.Disable();
            _envanterHaritası.Disable();
            _diyalogHaritası.Disable();
            _menüHaritası.Disable();
        }

        #region Hareket ve Bakış

        /// <summary> Fare delta girdisini döndürür. </summary>
        public Vector2 BakışGirdisi() => _bakışEylemi.ReadValue<Vector2>();

        /// <summary> WASD / joystick hareket girdisini döndürür. </summary>
        public Vector2 HareketGirdisi() => _yürümeEylemi.ReadValue<Vector2>();

        /// <summary> Zıplama tuşunun bu frame tetiklenip tetiklenmediğini döndürür. </summary>
        public bool ZıplaTetiklendi() => _zıplaEylemi.WasPressedThisFrame();

        /// <summary> Eğilme tuşunun bu frame basılı olup olmadığını döndürür. </summary>
        public bool EğilBasıldı() => _eğilEylemi.IsPressed();

        /// <summary> Eğilme tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool EğilBırakıldı() => _eğilEylemi.WasReleasedThisFrame();

        /// <summary> Koşma tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool KoşBırakıldı() => _koşEylemi.WasReleasedThisFrame();

        /// <summary> Koşma tuşunun bu frame basılı olup olmadığını döndürür. </summary>
        public bool KoşBasıldı() => _koşEylemi.IsPressed();

        #endregion
        #region Eylemler

        /// <summary> Birincil eylem tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool BirincilEylemBasıldı() => _birincilEylemEylemi.WasPressedThisFrame();

        /// <summary> Birincil eylem tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool BirincilEylemBırakıldı() => _birincilEylemEylemi.WasReleasedThisFrame();

        /// <summary> İkincil eylem tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool İkincilEylemBasıldı() => _ikincilEylemEylemi.WasPressedThisFrame();

        /// <summary> İkincil eylem tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool İkincilEylemBırakıldı() => _ikincilEylemEylemi.WasReleasedThisFrame();

        /// <summary> Üçüncül eylem tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool ÜçüncülEylemBasıldı() => _üçüncülEylemEylemi.WasPressedThisFrame();

        /// <summary> Üçüncül eylem tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool ÜçüncülEylemBırakıldı() => _üçüncülEylemEylemi.WasReleasedThisFrame();

        /// <summary> Dördüncül eylem tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DördüncülEylemBasıldı() => _dördüncülEylemEylemi.WasPressedThisFrame();

        /// <summary> Dördüncül eylem tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool DördüncülEylemBırakıldı() => _dördüncülEylemEylemi.WasReleasedThisFrame();

        /// <summary> Beşincil eylem tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool BeşincilEylemBasıldı() => _beşincilEylemEylemi.WasPressedThisFrame();

        /// <summary> Beşincil eylem tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool BeşincilEylemBırakıldı() => _beşincilEylemEylemi.WasReleasedThisFrame();

        /// <summary> Altıncıl eylem tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool AltıncılEylemBasıldı() => _altıncılEylemEylemi.WasPressedThisFrame();

        /// <summary> Altıncıl eylem tuşunun bu frame bırakılıp bırakılmadığını döndürür. </summary>
        public bool AltıncılEylemBırakıldı() => _altıncılEylemEylemi.WasReleasedThisFrame();

        /// <summary> Kaydırma tekerleğinin yukarı hareket ettiğini döndürür. </summary>
        public bool KaydırmaYukarıTetiklendi() => _kaydırmaTekerleğiEylemi.ReadValue<Vector2>().y > 0f;

        /// <summary> Kaydırma tekerleğinin aşağı hareket ettiğini döndürür. </summary>
        public bool KaydırmaAşağıTetiklendi() => _kaydırmaTekerleğiEylemi.ReadValue<Vector2>().y < 0f;

        /// <summary> Al tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool AlTetiklendi() => _alEylemi.WasPressedThisFrame();

        /// <summary> Bırak tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool BırakTetiklendi() => _bırakEylemi.WasPressedThisFrame();

        /// <summary> Fırlat tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool FırlatTetiklendi() => _fırlatEylemi.WasPressedThisFrame();

        /// <summary> Yerleştir tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool YerleştirTetiklendi() => _yerleştirEylemi.WasPressedThisFrame();

        /// <summary> İncele tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool İnceleTetiklendi() => _inceleEylemi.WasPressedThisFrame();

        /// <summary> Envanter açma tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool EnvanterAçTetiklendi() => _envanterAçEylemi.WasPressedThisFrame();

        /// <summary> Diyalog başlatma tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogBaşlatTetiklendi() => _diyalogBaşlatEylemi.WasPressedThisFrame();

        /// <summary> Menü açma tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüAçTetiklendi() => _menüAçEylemi.WasPressedThisFrame();

        /// <summary> Belirtilen hotbar slotuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool HotbarSlotTetiklendi(int slot) => slot switch
        {
            1 => _hotbarSlot1Eylemi.WasPressedThisFrame(),
            2 => _hotbarSlot2Eylemi.WasPressedThisFrame(),
            3 => _hotbarSlot3Eylemi.WasPressedThisFrame(),
            4 => _hotbarSlot4Eylemi.WasPressedThisFrame(),
            5 => _hotbarSlot5Eylemi.WasPressedThisFrame(),
            6 => _hotbarSlot6Eylemi.WasPressedThisFrame(),
            7 => _hotbarSlot7Eylemi.WasPressedThisFrame(),
            8 => _hotbarSlot8Eylemi.WasPressedThisFrame(),
            9 => _hotbarSlot9Eylemi.WasPressedThisFrame(),
            _ => false
        };

        #endregion
        #region Envanter

        /// <summary> Envanter navigasyon girdisini döndürür. </summary>
        public Vector2 EnvanterGezinGirdisi() => _envanterGezinEylemi.ReadValue<Vector2>();

        /// <summary> Hızlı kullan tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool HızlıKullanTetiklendi() => _hızlıKullanEylemi.WasPressedThisFrame();

        /// <summary> Envanter bırak tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool EnvanterBırakTetiklendi() => _envanterBırakEylemi.WasPressedThisFrame();

        /// <summary> Envanter onayla tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool EnvanterOnaylaTetiklendi() => _envanterOnaylaEylemi.WasPressedThisFrame();

        /// <summary> Envanter reddet tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool EnvanterReddetTetiklendi() => _envanterReddetEylemi.WasPressedThisFrame();

        /// <summary> Envanter iptal tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool EnvanterİptalTetiklendi() => _envanterİptalEylemi.WasPressedThisFrame();

        /// <summary> Envanter kapat tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool EnvanterKapatTetiklendi() => _envanterKapatEylemi.WasPressedThisFrame();

        #endregion
        #region Diyalog

        /// <summary> Diyalog ilerlet tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogİlerletTetiklendi() => _diyalogİlerletEylemi.WasPressedThisFrame();

        /// <summary> Diyalog atla tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogAtlaTetiklendi() => _diyalogAtlaEylemi.WasPressedThisFrame();

        /// <summary> Birincil seçenek tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool SeçenekBirincilTetiklendi() => _seçenekBirincilEylemi.WasPressedThisFrame();

        /// <summary> İkincil seçenek tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool SeçenekİkincilTetiklendi() => _seçenekİkincilEylemi.WasPressedThisFrame();

        /// <summary> Üçüncül seçenek tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool SeçenekÜçüncülTetiklendi() => _seçenekÜçüncülEylemi.WasPressedThisFrame();

        /// <summary> Dördüncül seçenek tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool SeçenekDördüncülTetiklendi() => _seçenekDördüncülEylemi.WasPressedThisFrame();

        /// <summary> Diyalog onayla tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogOnaylaTetiklendi() => _diyalogOnaylaEylemi.WasPressedThisFrame();

        /// <summary> Diyalog reddet tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogReddetTetiklendi() => _diyalogReddetEylemi.WasPressedThisFrame();

        /// <summary> Diyalog iptal tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogİptalTetiklendi() => _diyalogİptalEylemi.WasPressedThisFrame();

        /// <summary> Diyalog bitir tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool DiyalogBitirTetiklendi() => _diyalogBitirEylemi.WasPressedThisFrame();

        #endregion
        #region Menü

        /// <summary> Menü navigasyon girdisini döndürür. </summary>
        public Vector2 MenüGezinGirdisi() => _menüGezinEylemi.ReadValue<Vector2>();

        /// <summary> Menü onayla tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüOnaylaTetiklendi() => _menüOnaylaEylemi.WasPressedThisFrame();

        /// <summary> Menü reddet tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüReddetTetiklendi() => _menüReddetEylemi.WasPressedThisFrame();

        /// <summary> Menü iptal tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüİptalTetiklendi() => _menüİptalEylemi.WasPressedThisFrame();

        /// <summary> Fare imleç konumunu döndürür. </summary>
        public Vector2 İşaretleGirdisi() => _işaretleEylemi.ReadValue<Vector2>();

        /// <summary> Sol tıklama tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool SolTıklaBasıldı() => _solTıklaEylemi.WasPressedThisFrame();

        /// <summary> Sağ tıklama tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool SağTıklaBasıldı() => _sağTıklaEylemi.WasPressedThisFrame();

        /// <summary> Orta tıklama tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool OrtaTıklaBasıldı() => _ortaTıklaEylemi.WasPressedThisFrame();

        /// <summary> Menü kaydırma tekerleğinin yukarı hareket ettiğini döndürür. </summary>
        public bool MenüKaydırmaYukarıTetiklendi() => _menüKaydırmaTekerleğiEylemi.ReadValue<Vector2>().y > 0f;

        /// <summary> Menü kaydırma tekerleğinin aşağı hareket ettiğini döndürür. </summary>
        public bool MenüKaydırmaAşağıTetiklendi() => _menüKaydırmaTekerleğiEylemi.ReadValue<Vector2>().y < 0f;

        /// <summary> Önceki tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüÖncekiTetiklendi() => _öncekiEylemi.WasPressedThisFrame();

        /// <summary> Sonraki tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüSonrakiTetiklendi() => _sonrakiEylemi.WasPressedThisFrame();

        /// <summary> Menü kapat tuşuna bu frame basılıp basılmadığını döndürür. </summary>
        public bool MenüKapatTetiklendi() => _menüKapatEylemi.WasPressedThisFrame();

        #endregion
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
