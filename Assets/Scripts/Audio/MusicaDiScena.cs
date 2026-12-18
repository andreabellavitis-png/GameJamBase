using UnityEngine;

// Fa partire una musica quando la scena si apre.
public class MusicaDiScena : MonoBehaviour
{
    public AudioClip musica;
    public float dissolvenza = 1f;

    void Start()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayMusic(musica, dissolvenza);
    }
}
