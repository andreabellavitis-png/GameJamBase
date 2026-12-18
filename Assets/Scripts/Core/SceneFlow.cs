using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Cambio scena con dissolvenza in nero. Si crea da solo al primo uso.
// Uso: SceneFlow.LoadScene("Game");
public class SceneFlow : MonoBehaviour
{
    public static float DurataDissolvenza = 0.4f;

    static SceneFlow istanza;
    Image nero;
    bool inCorso;

    public static void LoadScene(string nome)
    {
        if (istanza == null) Crea();
        if (!istanza.inCorso) istanza.StartCoroutine(istanza.Carica(nome));
    }

    // Crea l'oggetto persistente con un'immagine nera a tutto schermo sopra a tutto.
    static void Crea()
    {
        var go = new GameObject("SceneFlow");
        DontDestroyOnLoad(go);
        istanza = go.AddComponent<SceneFlow>();

        var canvas = go.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 1000;
        go.AddComponent<GraphicRaycaster>();

        var img = new GameObject("Nero").AddComponent<Image>();
        img.transform.SetParent(go.transform, false);
        img.rectTransform.anchorMin = Vector2.zero;
        img.rectTransform.anchorMax = Vector2.one;
        img.rectTransform.offsetMin = img.rectTransform.offsetMax = Vector2.zero;
        img.color = new Color(0, 0, 0, 0);
        img.raycastTarget = false;
        istanza.nero = img;
    }

    IEnumerator Carica(string nome)
    {
        inCorso = true;
        nero.raycastTarget = true;          // blocca i click durante il cambio
        yield return Dissolvi(0f, 1f);
        Time.timeScale = 1f;                // nel caso si arrivi dalla pausa
        yield return SceneManager.LoadSceneAsync(nome);
        yield return Dissolvi(1f, 0f);
        nero.raycastTarget = false;
        inCorso = false;
    }

    IEnumerator Dissolvi(float da, float a)
    {
        for (float t = 0f; t < DurataDissolvenza; t += Time.unscaledDeltaTime)
        {
            nero.color = new Color(0, 0, 0, Mathf.Lerp(da, a, t / DurataDissolvenza));
            yield return null;
        }
        nero.color = new Color(0, 0, 0, a);
    }
}
