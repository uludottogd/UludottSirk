namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary>
    /// Oyuncunun koşma durumu.
    /// Hareket hızına koşma çarpanı uygulanır.
    /// </summary>
    public class KoşuyorDurumu : OyuncuDurumuTabanı
    {
        public override void Gir()
        {
            Oyuncu.HareketSistemi.HızÇarpanı = Oyuncu.İstatistikler.KoşmaHızÇarpanı.MevcutDeğer;
        }

        public override void Güncelle()
        {
        }

        public override void Çık()
        {
        }
    }
}
