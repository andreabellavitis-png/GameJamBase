using UnityEngine;
using UnityEngine.InputSystem;

// Pausa con ESC: ferma il tempo (Time.timeScale = 0) e mostra un pannello.
public class PauseMenu : MonoBehaviour
{
    public GameObject pannello;

    public bool InPausa { get; private set; }

    void Start() => pannello.SetActive(false);

    void Update()
    {
        if (Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
            Imposta(!InPausa);
    }

    public void Riprendi() => Imposta(false);

    public void Imposta(bool pausa)
    {
        InPausa = pausa;
        pannello.SetActive(pausa);
        Time.timeScale = pausa ? 0f : 1f;
    }

    void OnDestroy() => Time.timeScale = 1f;
}
