using System;
using System.Collections;
using UnityEngine;

public enum PosizionePersonaggio { Sinistra, Centro, Destra }

[Serializable]
public class Personaggio
{
    public string nome;                     // come nella colonna "personaggio" del CSV
    public Sprite sprite;
    public PosizionePersonaggio posizione;
}

// Mostra/nasconde personaggi a sinistra, centro, destra con dissolvenza.
// Collegare DialogueRunner.onRiga -> OnRiga: chi parla compare nella sua posizione.
public class CharacterDisplay : MonoBehaviour
{
    public Personaggio[] personaggi;
    public float dissolvenza = 0.3f;
    public float distanzaLaterale = 5f;     // quanto stanno a lato sinistra/destra (unità)
    public float altezza = 0.5f;
    public int ordine = 0;                  // sorting order

    readonly SpriteRenderer[] slot = new SpriteRenderer[3];
    readonly Coroutine[] sfumature = new Coroutine[3];

    void Awake()
    {
        for (int i = 0; i < 3; i++)
        {
            var go = new GameObject(((PosizionePersonaggio)i).ToString());
            go.transform.SetParent(transform, false);
            go.transform.localPosition = new Vector3((i - 1) * distanzaLaterale, altezza, 0f);
            slot[i] = go.AddComponent<SpriteRenderer>();
            slot[i].sortingOrder = ordine;
            slot[i].color = new Color(1, 1, 1, 0);
        }
    }

    public void OnRiga(DialogueLine riga) => MostraPerNome(riga.personaggio);

    // Cerca il personaggio per nome; se non c'è non fa nulla.
    public void MostraPerNome(string nome)
    {
        foreach (var p in personaggi)
            if (p.nome == nome) { Mostra(p.sprite, p.posizione); return; }
    }

    public void Mostra(Sprite sprite, PosizionePersonaggio posizione)
    {
        var sr = slot[(int)posizione];
        if (sr.sprite == sprite && sr.color.a > 0f) return; // già visibile
        sr.sprite = sprite;
        Sfuma(posizione, 1f);
    }

    public void Nascondi(PosizionePersonaggio posizione) => Sfuma(posizione, 0f);

    public void NascondiTutti()
    {
        for (int i = 0; i < 3; i++) Sfuma((PosizionePersonaggio)i, 0f);
    }

    void Sfuma(PosizionePersonaggio posizione, float alfaFinale)
    {
        int i = (int)posizione;
        if (sfumature[i] != null) StopCoroutine(sfumature[i]);
        sfumature[i] = StartCoroutine(SfumaRoutine(slot[i], alfaFinale));
    }

    IEnumerator SfumaRoutine(SpriteRenderer sr, float alfaFinale)
    {
        float inizio = sr.color.a;
        for (float t = 0f; t < dissolvenza; t += Time.deltaTime)
        {
            sr.color = new Color(1, 1, 1, Mathf.Lerp(inizio, alfaFinale, t / dissolvenza));
            yield return null;
        }
        sr.color = new Color(1, 1, 1, alfaFinale);
    }
}
