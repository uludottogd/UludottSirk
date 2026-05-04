namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary> Oyuncunun saklanma durumu. </summary>
    public class SaklanıyorDurumu : OyuncuDurumuTabanı
    {
        public override void Gir()
        {
            Oyuncu.FizikSistemi.Eğil();
            Oyuncu.GörselSistemi.Eğil();
            Oyuncu.HareketSistemi.HızÇarpanı = Oyuncu.İstatistikler.SaklanmaHızÇarpanı.MevcutDeğer;
            Oyuncu.BakışSistemi.Eğil();
        }

        public override void Güncelle()
        {
        }

        public override void Çık()
        {
            Oyuncu.FizikSistemi.Doğrul();
            Oyuncu.GörselSistemi.Doğrul();
            Oyuncu.HareketSistemi.HızÇarpanı = 1f;
            Oyuncu.BakışSistemi.Doğrul();
        }
    }
}
