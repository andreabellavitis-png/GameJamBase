using System.Collections;
using UnityEngine;

// Sfondo a tutto schermo con cambio in dissolvenza.
// Collegare DialogueRunner.onRiga -> OnRiga: la colonna "scena" del CSV sceglie lo sfondo per nome
// (es. scena "bosco" -> sprite "bosco" oppure "bg_bosco" nella lista sfondi).
public class BackgroundController : MonoBehaviour
{
    public Sprite[] sfondi;
    public float dissolvenza = 0.5f;
    public int ordine = -100;   // sorting order: dietro a tutto

    SpriteRenderer davanti, dietro;
    Coroutine cambio;

    void Awake()
    {
        dietro = CreaRenderer("Dietro", ordine);
        davanti = CreaRenderer("Davanti", ordine + 1);
    }

    SpriteRenderer CreaRenderer(string nome, int sortingOrder)
    {
        var go = new GameObject(nome);
        go.transform.SetParent(transform, false);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sortingOrder = sortingOrder;
        return sr;
    }

    public void OnRiga(DialogueLine riga) => MostraPerNome(riga.scena);

    // Cerca lo sfondo per nome; se non c'è non fa nulla.
    public void MostraPerNome(string nome)
    {
        if (string.IsNullOrEmpty(nome)) return;
        foreach (var s in sfondi)
            if (s != null && (s.name == nome || s.name == "bg_" + nome)) { Mostra(s); return; }
    }

    public void Mostra(Sprite sprite)
    {
        if (sprite == davanti.sprite) return;
        if (cambio != null) StopCoroutine(cambio);

        // Il vecchio sfondo resta dietro mentre il nuovo compare sopra.
        dietro.sprite = davanti.sprite;
        dietro.transform.localScale = davanti.transform.localScale;
        davanti.sprite = sprite;
        Adatta(davanti);
        cambio = StartCoroutine(Compari());
    }

    IEnumerator Compari()
    {
        for (float t = 0f; t < dissolvenza; t += Time.deltaTime)
        {
            davanti.color = new Color(1, 1, 1, t / dissolvenza);
            yield return null;
        }
        davanti.color = Color.white;
        dietro.sprite = null;
        cambio = null;
    }

    // Scala lo sprite per coprire tutta l'inquadratura della camera (ortografica).
    void Adatta(SpriteRenderer sr)
    {
        var cam = Camera.main;
        if (sr.sprite == null || cam == null) return;
        float altezza = cam.orthographicSize * 2f, larghezza = altezza * cam.aspect;
        Vector2 dim = sr.sprite.bounds.size;
        float scala = Mathf.Max(larghezza / dim.x, altezza / dim.y);
        sr.transform.localScale = new Vector3(scala, scala, 1f);
        sr.transform.position = new Vector3(cam.transform.position.x, cam.transform.position.y, 0f);
    }
}
