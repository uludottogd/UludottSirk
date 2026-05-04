namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary>
    /// Tüm oyuncu durumlarının türeyeceği soyut taban sınıfı.
    /// Her durum kendi Gir, Güncelle ve Çık davranışlarını tanımlar.
    /// </summary>
    public abstract class OyuncuDurumuTabanı
    {
        protected Oyuncu Oyuncu { get; private set; }

        /// <summary> Durumu ilgili oyuncu referansıyla başlatır. </summary>
        public void Başlat(Oyuncu oyuncu)
        {
            Oyuncu = oyuncu;
        }

        /// <summary> Duruma girildiğinde bir kez çağrılır. </summary>
        public abstract void Gir();

        /// <summary> Durum aktifken her frame çağrılır. </summary>
        public abstract void Güncelle();

        /// <summary> Durumdan çıkılırken bir kez çağrılır. </summary>
        public abstract void Çık();
    }
}
