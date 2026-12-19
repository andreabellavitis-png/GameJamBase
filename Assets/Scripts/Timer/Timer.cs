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

        public bool IsRunning => inCorso && remainingTime > 0f;

        private void Start()
        {
            StartTimer();
        }

        private void Update()
        {
            if (!inCorso) return;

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
                musica.loop = true;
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

        // Gives more time, for example when Santa takes the milk. It does nothing after the end.
        public void AddTime(float seconds)
        {
            if (!IsRunning) return;

            remainingTime += seconds;
            testo.text = Mathf.CeilToInt(remainingTime).ToString();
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
