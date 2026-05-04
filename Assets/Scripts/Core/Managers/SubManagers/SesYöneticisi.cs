using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using Sirenix.OdinInspector;
using Sirk.Ayarlar;

namespace Sirk.Yönetici.Ses
{
    /// <summary> Müzik çalma, SFX havuzu ve Mixer kanal yönetimini üstlenir. </summary>
    public class SesYöneticisi : MonoBehaviour
    {
        #region Referanslar

        [SerializeField, Required, FoldoutGroup("Referanslar")] private AudioMixer _mixer;
        [SerializeField, Required, FoldoutGroup("Referanslar")] private AudioMixerGroup _müzikGrubu;
        [SerializeField, Required, FoldoutGroup("Referanslar")] private AudioMixerGroup _sfxGrubu;

        #endregion
        #region Ayarlar
        [SerializeField, UnityEngine.Min(1), BoxGroup("Ayarlar")] private int _sfxHavuzuBoyutu = 8;

        #endregion
        #region Veri

        private OyunYöneticisi _oyunYöneticisi;
        private AudioSource _müzikKaynağı;
        private Coroutine _müzikCoroutine;
        private AudioSource[] _sfxKaynakları;

        #endregion
        #region Genel API

        /// <summary> Yöneticiyi başlatır. OyunYöneticisi tarafından çağrılır. </summary>
        public void Başlat(OyunYöneticisi oyunYöneticisi)
        {
            _oyunYöneticisi = oyunYöneticisi;

            _müzikKaynağı = gameObject.AddComponent<AudioSource>();
            _müzikKaynağı.outputAudioMixerGroup = _müzikGrubu;
            _müzikKaynağı.loop = true;
            _müzikKaynağı.playOnAwake = false;

            SFXHavuzunuOluştur();
        }

        /// <summary> Ayarlar değiştiğinde çağrılır. Mevcut ses ayarlarını Mixer'a uygular. </summary>
        /// <param name="ayarlar"> Uygulanacak ses ayarları. </param>
        public void KanallarıUygula(SesAyarları ayarlar)
        {
            _mixer.SetFloat("MasterVolume", LineerdenDesibele(ayarlar.masterVolume));
            _mixer.SetFloat("MüzikVolume", LineerdenDesibele(ayarlar.müzikVolume));
            _mixer.SetFloat("SFXVolume", LineerdenDesibele(ayarlar.sfxVolume));
            _mixer.SetFloat("VoiceVolume", LineerdenDesibele(ayarlar.voiceVolume));
            _mixer.SetFloat("UIVolume", LineerdenDesibele(ayarlar.uiVolume));
        }

        /// <summary> Belirtilen SFX klibini havuzdan boş bir kaynakta çalar. Tüm kaynaklar doluysa atlanır. </summary>
        public void SFXÇal(AudioClip klip)
        {
            foreach (AudioSource kaynak in _sfxKaynakları)
            {
                if (kaynak.isPlaying) continue;
                kaynak.clip = klip;
                kaynak.Play();
                return;
            }
        }

        /// <summary> Belirtilen müziği fade ile çalar. Çalan müzik varsa önce durdurur. </summary>
        /// <param name="klip"> Çalınacak müzik klibi. </param>
        /// <param name="süre"> Geçiş süresi. </param>
        public void MüzikÇal(AudioClip klip, float süre)
        {
            if (_müzikCoroutine != null)
                StopCoroutine(_müzikCoroutine);

            _müzikCoroutine = StartCoroutine(MüzikGeçişi(klip, süre));
        }

        /// <summary> Mevcut müziği fade ile durdurur. </summary>
        /// <param name="süre"> Fade out süresi. </param>
        public void MüziğiDurdur(float süre)
        {
            if (_müzikCoroutine != null)
                StopCoroutine(_müzikCoroutine);

            _müzikCoroutine = StartCoroutine(FadeOut(süre));
        }

        #endregion
        #region Dahili

        private void SFXHavuzunuOluştur()
        {
            _sfxKaynakları = new AudioSource[_sfxHavuzuBoyutu];

            for (int i = 0; i < _sfxHavuzuBoyutu; i++)
            {
                AudioSource kaynak = gameObject.AddComponent<AudioSource>();
                kaynak.outputAudioMixerGroup = _sfxGrubu;
                kaynak.playOnAwake = false;
                _sfxKaynakları[i] = kaynak;
            }
        }

        private float LineerdenDesibele(float lineer)
        {
            return lineer <= 0f ? -80f : Mathf.Log10(lineer) * 20f;
        }

        private IEnumerator MüzikGeçişi(AudioClip klip, float süre)
        {
            if (_müzikKaynağı.isPlaying)
                yield return StartCoroutine(FadeOut(süre));

            _müzikKaynağı.clip = klip;
            _müzikKaynağı.Play();

            yield return StartCoroutine(FadeIn(süre));
        }

        private IEnumerator FadeOut(float süre)
        {
            float volume = 1f;
            float hız = 1f / süre;

            while (volume > 0f)
            {
                volume -= Time.deltaTime * hız;
                _müzikKaynağı.volume = volume;
                yield return null;
            }
        }

        private IEnumerator FadeIn(float süre)
        {
            float volume = 0f;
            float hız = 1f / süre;

            while (volume < 1f)
            {
                volume += Time.deltaTime * hız;
                _müzikKaynağı.volume = volume;
                yield return null;
            }
        }

        #endregion
    }
}
