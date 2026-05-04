namespace Sirk.Oyuncu.DurumMakinesi
{
    /// <summary>
    /// Oyuncunun kovalanma durumu.
    /// Şimdilk Normal durumla aynı davranışı gösterir.
    /// İleride gerilim efektleri buraya eklenecek.
    /// </summary>
    public class KovalanıyorDurumu : OyuncuDurumuTabanı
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
