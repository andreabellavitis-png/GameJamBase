using UnityEngine;
using UnityEngine.UI;

// Controllo volumi minimo: due slider (0..1) collegati all'AudioManager.
public class VolumeControls : MonoBehaviour
{
    public Slider sliderMusica;
    public Slider sliderSfx;

    void Start()
    {
        sliderMusica.onValueChanged.AddListener(v => AudioManager.Instance.SetVolume(CanaleAudio.Music, v));
        sliderSfx.onValueChanged.AddListener(v => AudioManager.Instance.SetVolume(CanaleAudio.SFX, v));
    }

    // Da collegare a un pulsante per sentire un effetto di prova.
    public void ProvaSfx(AudioClip clip) => AudioManager.Instance.PlaySfx(clip);

    // Da collegare a un pulsante per provare il cambio musica con dissolvenza.
    public void ProvaMusica(AudioClip clip) => AudioManager.Instance.PlayMusic(clip, 1f);
}
