using UnityEngine;
using UnityEngine.InputSystem;

// Pausa con ESC: ferma il tempo (Time.timeScale = 0) e mostra un pannello.
public class PauseMenu : MonoBehaviour
{
    public GameObject pannello;
    [SerializeField] private Timer.Timer timer;

    public bool InPausa { get; private set; }

    void Start() => pannello.SetActive(false);

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Imposta(!InPausa);
    }

    public void Riprendi()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        Imposta(false);
    }

    public void Imposta(bool pausa)
    {
        InPausa = pausa;
        pannello.SetActive(pausa);
        Time.timeScale = pausa ? 0f : 1f;

        if (timer == null) return;
        if (pausa) timer.PauseTimer();
        else timer.PlayTimer();
    }

    void OnDestroy() => Time.timeScale = 1f;
}
