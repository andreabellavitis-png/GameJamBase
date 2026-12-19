using System.Collections;
using UnityEngine;
using UnityEngine.Audio;

public enum CanaleAudio { Master, Music, SFX }

// Musica (con dissolvenza incrociata) ed effetti. Uno solo per tutto il gioco:
// mettere il prefab AudioManager in ogni scena, i doppioni si eliminano da soli.
// Uso: AudioManager.Instance.PlayMusic(clip, 1f);  AudioManager.Instance.PlaySfx(clip);
public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    public AudioMixer mixer;
    public AudioMixerGroup gruppoMusica;
    public AudioMixerGroup gruppoSfx;
    [SerializeField] private AudioClip menuClick;
    [SerializeField] private AudioClip lightSound;

    public void PlayClick() => PlaySfx(menuClick);
    public void PlayLight() => PlaySfx(lightSound);

    // Nomi dei parametri esposti nel mixer.
    const string ParamMaster = "MasterVolume", ParamMusica = "MusicVolume", ParamSfx = "SfxVolume";

    AudioSource musicaA, musicaB;   // due sorgenti per la dissolvenza incrociata
    AudioSource attiva;             // quella che sta suonando ora
    AudioSource sfx;
    Coroutine dissolvenza;

    void Awake()
    {
        if (Instance != null) { Destroy(gameObject); return; }
        Instance = this;
        DontDestroyOnLoad(gameObject);

        musicaA = CreaSorgente(gruppoMusica, true);
        musicaB = CreaSorgente(gruppoMusica, true);
        sfx = CreaSorgente(gruppoSfx, false);
        attiva = musicaA;
    }

    AudioSource CreaSorgente(AudioMixerGroup gruppo, bool loop)
    {
        var s = gameObject.AddComponent<AudioSource>();
        s.outputAudioMixerGroup = gruppo;
        s.loop = loop;
        s.playOnAwake = false;
        return s;
    }

    // Passa a una nuova musica in loop con dissolvenza incrociata.
    public void PlayMusic(AudioClip clip, float fadeSeconds = 1f)
    {
        if (clip == null) { StopMusic(fadeSeconds); return; }
        if (attiva.clip == clip && attiva.isPlaying) return; // è già questa

        var vecchia = attiva;
        attiva = attiva == musicaA ? musicaB : musicaA;
        attiva.clip = clip;
        attiva.volume = 0f;
        attiva.Play();
        AvviaDissolvenza(vecchia, attiva, fadeSeconds);
    }

    public void StopMusic(float fadeSeconds = 1f) => AvviaDissolvenza(attiva, null, fadeSeconds);

    public void PlaySfx(AudioClip clip, float volume = 1f)
    {
        if (clip != null) sfx.PlayOneShot(clip, volume);
    }

    // Volume da 0 a 1 (convertito in decibel per il mixer).
    public void SetVolume(CanaleAudio canale, float volume01)
    {
        string parametro = canale == CanaleAudio.Music ? ParamMusica : canale == CanaleAudio.SFX ? ParamSfx : ParamMaster;
        mixer.SetFloat(parametro, Mathf.Log10(Mathf.Clamp(volume01, 0.0001f, 1f)) * 20f);
    }

    void AvviaDissolvenza(AudioSource esce, AudioSource entra, float secondi)
    {
        if (dissolvenza != null) StopCoroutine(dissolvenza);
        // L'altra sorgente (se non coinvolta) viene zittita subito.
        foreach (var s in new[] { musicaA, musicaB })
            if (s != esce && s != entra) s.Stop();
        dissolvenza = StartCoroutine(Dissolvi(esce, entra, secondi));
    }

    IEnumerator Dissolvi(AudioSource esce, AudioSource entra, float secondi)
    {
        float inizioEsce = esce != null ? esce.volume : 0f;
        for (float t = 0f; t < secondi; t += Time.unscaledDeltaTime) // funziona anche in pausa
        {
            float k = t / secondi;
            if (esce != null) esce.volume = Mathf.Lerp(inizioEsce, 0f, k);
            if (entra != null) entra.volume = k;
            yield return null;
        }
        if (esce != null) { esce.volume = 0f; esce.Stop(); }
        if (entra != null) entra.volume = 1f;
        dissolvenza = null;
    }
}
