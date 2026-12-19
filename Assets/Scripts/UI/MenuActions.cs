using UnityEngine;

// Azioni da collegare ai pulsanti dei menu (e agli eventi, es. DialogueRunner.onFine).
public class MenuActions : MonoBehaviour
{
    [SerializeField] private GameObject menu;
    [SerializeField] private GameObject credits;
    [SerializeField] private AudioClip menuMusic;

    void Start()
    {
        if (menuMusic && AudioManager.Instance != null)
            AudioManager.Instance.PlayMusic(menuMusic, 0.4f);
    }

    public void MostraCrediti(bool apri)
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        menu.SetActive(!apri);
        credits.SetActive(apri);
    }

    public void CaricaScena(string nome)
    {
        if (nome == "MainMenu" && AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        SceneFlow.LoadScene(nome);
    }

    // "Gioca" e "Rigioca": azzera le variabili e apre la scena di gioco.
    public void NuovaPartita()
    {
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayClick();
            if (menuMusic) AudioManager.Instance.StopMusic(0.35f);
        }
        GameState.Reset();
        SceneFlow.LoadScene("House");
    }

    public void Esci()
    {
        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
        StartCoroutine(Chiudi());
    }

    private System.Collections.IEnumerator Chiudi()
    {
        yield return new WaitForSecondsRealtime(0.2f);
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
