using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndScreen : MonoBehaviour
{
    [SerializeField] private TMP_Text resultText;
    [SerializeField] private Image background;
    [SerializeField] private Sprite victory;
    [SerializeField] private Sprite caught;
    [SerializeField] private Sprite timeUp;
    [SerializeField] private AudioClip winSound;
    [SerializeField] private AudioClip loseSound;

    private void Start()
    {
        bool won = HouseGame.exitedThroughChimney;
        background.sprite = won ? victory : (HouseGame.caughtByLight ? caught : timeUp);
        resultText.gameObject.SetActive(won);
        if (won) resultText.text = "SCORE: " + HouseGame.score;

        // Il suono si ferma quando si lascia la scena.
        AudioSource audioSource = gameObject.AddComponent<AudioSource>();
        if (AudioManager.Instance != null)
            audioSource.outputAudioMixerGroup = AudioManager.Instance.gruppoSfx;
        audioSource.clip = won ? winSound : loseSound;
        if (audioSource.clip) audioSource.Play();
    }
}
