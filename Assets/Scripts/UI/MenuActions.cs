using UnityEngine;

// Azioni da collegare ai pulsanti dei menu (e agli eventi, es. DialogueRunner.onFine).
public class MenuActions : MonoBehaviour
{
    public void CaricaScena(string nome) => SceneFlow.LoadScene(nome);

    // "Gioca" e "Rigioca": azzera le variabili e apre la scena di gioco.
    public void NuovaPartita()
    {
        GameState.Reset();
        SceneFlow.LoadScene("House");
    }

    public void Esci()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
}
