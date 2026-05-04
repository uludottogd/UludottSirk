using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Sirk.Yönetici.Sahne
{
    /// <summary> Sahne yükleme, geçiş efektleri ve yükleme ekranını yönetir. </summary>
    public class SahneYöneticisi : MonoBehaviour
    {
        #region Ayarlar

        [SerializeField] private float _geçişSüresi = 0.5f;

        #endregion
        #region Veri

        private OyunYöneticisi _oyunYöneticisi;
        private Sahneler _hedefSahne;
        private bool _yükleniyor;

        #endregion
        #region Durum

        /// <summary> Yükleme işleminin ilerleme durumu. 0 ile 1 arasında değer taşır. UI bu değere bağlanır. </summary>
        public float YüklemeDurumu { get; private set; }

        /// <summary> Şu an sahne yüklenip yüklenmediği. </summary>
        public bool Yükleniyor => _yükleniyor;

        #endregion
        #region Genel API

        /// <summary> Yöneticiyi başlatır. OyunYöneticisi tarafından çağrılır. </summary>
        public void Başlat(OyunYöneticisi oyunYöneticisi)
        {
            _oyunYöneticisi = oyunYöneticisi;
        }

        /// <summary> Belirtilen sahneye geçiş efektiyle yükler. </summary>
        public void SahneYükle(Sahneler hedef)
        {
            if (_yükleniyor) return;
            _hedefSahne = hedef;
            StartCoroutine(SahneGeçişi());
        }

        #endregion
        #region Dahili

        private IEnumerator SahneGeçişi()
        {
            _yükleniyor = true;
            YüklemeDurumu = 0f;

            yield return StartCoroutine(FadeOut(_geçişSüresi));

            yield return SceneManager.LoadSceneAsync((int)Sahneler.YüklemeEkranı);

            AsyncOperation yüklemeİşlemi = SceneManager.LoadSceneAsync((int)_hedefSahne);
            yüklemeİşlemi.allowSceneActivation = false;

            while (yüklemeİşlemi.progress < 0.9f)
            {
                YüklemeDurumu = yüklemeİşlemi.progress / 0.9f;
                yield return null;
            }

            YüklemeDurumu = 1f;
            yüklemeİşlemi.allowSceneActivation = true;

            yield return StartCoroutine(FadeIn(_geçişSüresi));

            _yükleniyor = false;
        }

        private IEnumerator FadeOut(float süre)
        {
            // TODO: Geçiş efekti sistemi kurulduğunda buraya entegre edilecek.
            yield return new WaitForSeconds(süre);
        }

        private IEnumerator FadeIn(float süre)
        {
            // TODO: Geçiş efekti sistemi kurulduğunda buraya entegre edilecek.
            yield return new WaitForSeconds(süre);
        }

        #endregion
    }
}
