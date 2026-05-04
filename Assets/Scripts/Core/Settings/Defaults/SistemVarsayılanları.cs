using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Sistem ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "SistemVarsayılanları", menuName = "Sirk/Ayarlar/Sistem Varsayılanları")]
    public class SistemVarsayılanları : ScriptableObject
    {
        public bool telemetriAktif = false;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir SistemAyarları nesnesi döndürür.</summary>
        public SistemAyarları VarsayılanOluştur() => new SistemAyarları
        {
            telemetriAktif = telemetriAktif
        };
    }
}
