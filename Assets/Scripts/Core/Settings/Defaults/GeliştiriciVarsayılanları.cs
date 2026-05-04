using UnityEngine;

namespace Sirk.Ayarlar
{
    /// <summary>
    /// Geliştirici ayarlarının editörden düzenlenebilir varsayılan değerlerini taşır.
    /// </summary>
    [CreateAssetMenu(fileName = "GeliştiriciVarsayılanları", menuName = "Sirk/Ayarlar/Geliştirici Varsayılanları")]
    public class GeliştiriciVarsayılanları : ScriptableObject
    {
        public bool fpsSayacıAktif = false;
        [Range(0, 3)] public int logSeviyesi = 1;

        /// <summary>Bu ScriptableObject'teki değerlerle dolu yeni bir GeliştiriciAyarları nesnesi döndürür.</summary>
        public GeliştiriciAyarları VarsayılanOluştur() => new GeliştiriciAyarları
        {
            fpsSayacıAktif = fpsSayacıAktif,
            logSeviyesi = logSeviyesi
        };
    }
}
