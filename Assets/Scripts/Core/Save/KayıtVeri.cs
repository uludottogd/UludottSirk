using System;
using Sirk.Ayarlar;

namespace Sirk.Kayıt
{
    /// <summary> Kayıt dosyasının kök sarmalayıcısı. Tüm kayıt verisi bu sınıf üzerinden JSON'a yazılır. </summary>
    [Serializable]
    public class KayıtVeri
    {
        public int versiyon = 0;
        public string oyunVersiyonu;
        public string oluşturmaTarihi;
        public AyarlarKayıtVeri ayarlar = new AyarlarKayıtVeri();
    }

    /// <summary> Tüm ayar kategorilerini tek bir serialize edilebilir yapıda tutar. </summary>
    [Serializable]
    public class AyarlarKayıtVeri
    {
        public GrafikAyarları grafik = new GrafikAyarları();
        public SesAyarları ses = new SesAyarları();
        public KontrolAyarları kontrol = new KontrolAyarları();
        public OynanışAyarları oynanış = new OynanışAyarları();
        public ArayüzAyarları arayüz = new ArayüzAyarları();
        public ErişilebilirlikAyarları erişilebilirlik = new ErişilebilirlikAyarları();
        public SistemAyarları sistem = new SistemAyarları();
        public GeliştiriciAyarları geliştirici = new GeliştiriciAyarları();
    }
}
