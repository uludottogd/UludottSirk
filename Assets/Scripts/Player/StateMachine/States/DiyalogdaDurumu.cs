namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary>
    /// Oyuncunun diyalog durumu.
    /// Hareket tamamen devre dışı bırakılır.
    /// </summary>
    public class DiyalogdaDurumu : OyuncuDurumuTabanı
    {
        public override void Gir()
        {
            Oyuncu.HareketSistemi.Aktif = false;
        }

        public override void Güncelle()
        {
        }

        public override void Çık()
        {
            Oyuncu.HareketSistemi.Aktif = true;
        }
    }
}
