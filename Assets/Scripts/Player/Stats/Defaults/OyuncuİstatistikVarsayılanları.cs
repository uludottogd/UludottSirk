using UnityEngine;
using Sirenix.OdinInspector;
using Sirk.İstatistikler;

namespace Sirk.Oyuncu.İstatistikler
{
    [CreateAssetMenu(fileName = "OyuncuİstatistikVarsayılanları", menuName = "Sirk/İstatistikler/Oyuncu İstatistik Varsayılanları")]
    /// <summary> Oyuncuya ait istatistiklerin editörden düzenlenebilir varsayılan değerlerini taşır. </summary>
    public class OyuncuİstatistikVarsayılanları : FizikselVarlıkİstatistikVarsayılanları
    {
        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı HareketHızı = new İstatistikTanımı
        {
            varsayılan = 3f,
            minimum = 0f,
            maksimum = 10f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı KoşmaHızÇarpanı = new İstatistikTanımı
        {
            varsayılan = 1.5f,
            minimum = 1f,
            maksimum = 5f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı SaklanmaHızÇarpanı = new İstatistikTanımı
        {
            varsayılan = 0.5f,
            minimum = 0f,
            maksimum = 1f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı ZıplamaGücü = new İstatistikTanımı
        {
            varsayılan = 20f,
            minimum = 0f,
            maksimum = 50f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı NormalUzunluk = new İstatistikTanımı
        {
            varsayılan = 2f,
            minimum = 0.5f,
            maksimum = 3f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı EğilmeUzunlukÇarpanı = new İstatistikTanımı
        {
            varsayılan = 0.5f,
            minimum = 0.25f,
            maksimum = 0.75f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı Genişlik = new İstatistikTanımı
        {
            varsayılan = 0.5f,
            minimum = 0.125f,
            maksimum = 0.75f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı EtkileşimMesafesi = new İstatistikTanımı
        {
            varsayılan = 2.5f,
            minimum = 0f,
            maksimum = 10f
        };

        [BoxGroup("İstatistikler"), LabelWidth(70)]
        public İstatistikTanımı FareHassasiyetiÇarpanı = new İstatistikTanımı
        {
            varsayılan = 1f,
            minimum = 0f,
            maksimum = 2f
        };
    }
}
