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
        
        private bool win = false;
        private float remainingTime;
        private bool inCorso;
        private AudioSource musica;

        private void Start()
        {
            StartTimer();
        }

        private void Update()
        {
            if (inCorso)
            {
                remainingTime -= Time.deltaTime;

                // win = HasWin(); implementa andrea
                
                if (remainingTime <= 0)
                {
                    EndTimer();
                    return;
                }

                testo.text = Mathf.CeilToInt(remainingTime).ToString();
            }
    
            // lose
            if (remainingTime <= 0f && !win)
            {
                // mostro ui sconfitta, con riprova o torna al menu principale, e con il punteggio
            }
            // win 
            else if (win)
            {
                // partita vinta mostro punteggio, riprova o torna al menu principale
            }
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
            if (inCorso && musica ) musica.UnPause();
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
