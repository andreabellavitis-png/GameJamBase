using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace Timer
{
    public class Timer : MonoBehaviour
    {
        [SerializeField] private TMP_Text testo;
        [SerializeField] private float durata = 60f;
        [SerializeField] private AudioClip canzone;
        [SerializeField] private UnityEvent onFine = new UnityEvent();
        
        private float remainingTime;
        private bool inCorso;
        private AudioSource musica;

        private void Start()
        {
            StartTimer();
        }

        private void Update()
        {
            if (!inCorso) return;

            if (HouseGame.HasWin())
            {
                EndTimer();
                return;
            }

            remainingTime -= Time.deltaTime;
            if (remainingTime <= 0f)
            {
                EndTimer();
                return;
            }

            testo.text = Mathf.CeilToInt(remainingTime).ToString();
        }

        public void StartTimer()
        {
            remainingTime = durata;
            testo.text = Mathf.CeilToInt(remainingTime).ToString();
            inCorso = true;

            if (canzone == null) return;

            if (musica == null)
            {
                musica = gameObject.AddComponent<AudioSource>();
                musica.playOnAwake = false;
                if (AudioManager.Instance != null)
                    musica.outputAudioMixerGroup = AudioManager.Instance.gruppoMusica;
            }

            musica.clip = canzone;
            musica.Play();
        }

        public void PauseTimer()
        {
            inCorso = false;
            if (musica) musica.Pause();
        }

        public void PlayTimer()
        {
            inCorso = remainingTime > 0f;
            if (inCorso && musica) musica.UnPause();
        }

        public void EndTimer()
        {
            if (!inCorso && remainingTime <= 0f) return;

            remainingTime = 0;
            inCorso = false;
            testo.text = "0";
            if (musica) musica.Stop();
            onFine.Invoke();
        }
    }
}
