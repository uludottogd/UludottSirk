namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary>
    /// Oyuncunun varsayılan hareket durumu.
    /// Standart hareket hızıyla çalışır.
    /// </summary>
    public class NormalDurumu : OyuncuDurumuTabanı
    {
        public override void Gir()
        {
            Oyuncu.HareketSistemi.HızÇarpanı = 1f;
        }

        public override void Güncelle()
        {
        }

        public override void Çık()
        {
        }
    }
}
