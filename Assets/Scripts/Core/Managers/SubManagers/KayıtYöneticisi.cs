using System;
using System.IO;
using UnityEngine;
using Sirk.Kayıt;

namespace Sirk.Yönetici.Kayıt
{
    /// <summary>
    /// Kayıt dosyasının okunması, yazılması ve migrasyonunu yönetir.
    /// </summary>
    public class KayıtYöneticisi : MonoBehaviour
    {
        private const int GÜNCEL_VERSİYON = 1;
        private const string KAYIT_DOSYA_ADI = "kayit.json";

        private string KayıtDosyaYolu => Path.Combine(Application.persistentDataPath, KAYIT_DOSYA_ADI);

        #region Genel API

        /// <summary>
        /// Kayıt dosyasını okur ve KayıtVeri döndürür.
        /// Dosya yoksa veya okunamazsa varsayılan değerlerle dolu nesne döner.
        /// </summary>
        public KayıtVeri Yükle()
        {
            if (!File.Exists(KayıtDosyaYolu))
            {
                // Debug.Log("[KayıtYöneticisi] Kayıt dosyası bulunamadı, varsayılanlar kullanılacak.");
                return null;
            }

            try
            {
                string şifreliJson = File.ReadAllText(KayıtDosyaYolu);
                string json = KayıtŞifreleyici.ŞifreAç(şifreliJson);

                if (string.IsNullOrWhiteSpace(json))
                {
                    Debug.LogWarning("[KayıtYöneticisi] Kayıt dosyası boş veya okunamadı.");
                    return null;
                }

                KayıtVeri veri = JsonUtility.FromJson<KayıtVeri>(json);

                if (veri == null)
                {
                    Debug.LogWarning("[KayıtYöneticisi] Kayıt parse edilemedi.");
                    return null;
                }

                if (veri.versiyon < GÜNCEL_VERSİYON)
                    veri = Migrate(veri);

                return veri;
            }
            catch (Exception e)
            {
                Debug.LogError($"[KayıtYöneticisi] Yükleme hatası: {e.Message}");
                return null;
            }
        }

        /// <summary>
        /// KayıtVeri nesnesini JSON'a çevirip şifreleyerek diske yazar.
        /// </summary>
        public void Kaydet(KayıtVeri veri)
        {
            try
            {
                veri.versiyon = GÜNCEL_VERSİYON;
                veri.oyunVersiyonu = Application.version;
                veri.oluşturmaTarihi = DateTime.Now.ToString("yyyy-MM-dd HH:mm");

                string json = JsonUtility.ToJson(veri, false);
                string şifreliJson = KayıtŞifreleyici.Şifrele(json);

                File.WriteAllText(KayıtDosyaYolu, şifreliJson);
            }
            catch (Exception e)
            {
                Debug.LogError($"[KayıtYöneticisi] Kaydetme hatası: {e.Message}");
            }
        }

        /// <summary>Kayıt dosyasını diskten siler.</summary>
        public void Sil()
        {
            try
            {
                if (File.Exists(KayıtDosyaYolu))
                    File.Delete(KayıtDosyaYolu);
            }
            catch (Exception e)
            {
                Debug.LogError($"[KayıtYöneticisi] Silme hatası: {e.Message}");
            }
        }

        /// <summary>Kayıt dosyasının var olup olmadığını döndürür.</summary>
        public bool KayıtVarMı() => File.Exists(KayıtDosyaYolu);

        #endregion

        #region Dahili

        private KayıtVeri Migrate(KayıtVeri eskiVeri)
        {
            Debug.Log($"[KayıtYöneticisi] Migrasyon: v{eskiVeri.versiyon} → v{GÜNCEL_VERSİYON}");

            // TODO: İleride versiyon geçişleri burada ele alınacak.
            // Örnek: if (eskiVeri.versiyon < 2) { ... }

            eskiVeri.versiyon = GÜNCEL_VERSİYON;
            return eskiVeri;
        }

        #endregion
    }
}
