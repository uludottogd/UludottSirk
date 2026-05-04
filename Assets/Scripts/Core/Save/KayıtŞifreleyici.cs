using System;
using UnityEngine;

namespace Sirk.Kayıt
{
    /// <summary>
    /// XOR + Base64 şifreleme. Kriptografik güvenlik hedeflenmez;
    /// sadece kayıt dosyasının düz okunabilirliğini engeller.
    /// </summary>
    public static class KayıtŞifreleyici
    {
        // Anahtar — değiştirilirse mevcut şifreli veriler okunamaz hale gelir, dokunma.
        private static readonly byte[] ANAHTAR = new byte[]
        {
            0x53, 0x69, 0x72, 0x6B, 0x4F, 0x79, 0x75, 0x6E,
            0x55, 0x4C, 0x55, 0x44, 0x4F, 0x54, 0x54, 0x32
        };

        /// <summary>JSON string'i şifreli Base64 string'e dönüştürür.</summary>
        public static string Şifrele(string metin)
        {
            if (string.IsNullOrEmpty(metin)) return "";

            try
            {
                byte[] bytes = System.Text.Encoding.UTF8.GetBytes(metin);
                byte[] şifreli = XorUygula(bytes);
                return Convert.ToBase64String(şifreli);
            }
            catch (Exception e)
            {
                Debug.LogError($"[KayıtŞifreleyici] Şifreleme hatası: {e.Message}");
                return "";
            }
        }

        /// <summary>Şifreli Base64 string'i JSON string'e dönüştürür.</summary>
        public static string ŞifreAç(string şifreliMetin)
        {
            if (string.IsNullOrEmpty(şifreliMetin)) return "";

            try
            {
                byte[] bytes = Convert.FromBase64String(şifreliMetin);
                byte[] açık = XorUygula(bytes);
                return System.Text.Encoding.UTF8.GetString(açık);
            }
            catch (Exception e)
            {
                Debug.LogError($"[KayıtŞifreleyici] Şifre çözme hatası: {e.Message}");
                return "";
            }
        }

        /// <summary>Nesneyi JSON'a çevirip şifreler.</summary>
        public static string NesneyiŞifrele<T>(T nesne)
        {
            string json = JsonUtility.ToJson(nesne);
            return Şifrele(json);
        }

        /// <summary>Şifreli string'den nesneyi geri alır.</summary>
        public static T NesnedenŞifreAç<T>(string şifreliMetin)
        {
            string json = ŞifreAç(şifreliMetin);
            if (string.IsNullOrEmpty(json)) return default;

            try
            {
                return JsonUtility.FromJson<T>(json);
            }
            catch (Exception e)
            {
                Debug.LogError($"[KayıtŞifreleyici] Parse hatası: {e.Message}");
                return default;
            }
        }

        // XOR her iki yönde de aynı işlemi yapar — şifreleme ve çözme aynı metoddur.
        private static byte[] XorUygula(byte[] veri)
        {
            byte[] sonuç = new byte[veri.Length];
            for (int i = 0; i < veri.Length; i++)
                sonuç[i] = (byte)(veri[i] ^ ANAHTAR[i % ANAHTAR.Length]);
            return sonuç;
        }
    }
}
