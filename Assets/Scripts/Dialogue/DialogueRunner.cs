using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

// Mostra i dialoghi del DialogueDatabase. Avanza con click/tap o spazio.
// Agganciare gli effetti (sfondo, musica, variabili) agli eventi onRiga / onScelta / onFine.
public class DialogueRunner : MonoBehaviour
{
    [Header("Dati")]
    public DialogueDatabase database;
    public string idIniziale;
    public bool avviaAllaPartenza = true;

    [Header("UI")]
    public GameObject pannello;          // acceso/spento con il dialogo
    public TMP_Text nomeText;
    public TMP_Text testoText;
    public Button[] pulsantiScelta;      // fino a 3, ognuno con un TMP_Text figlio

    [Header("Macchina da scrivere")]
    public bool macchinaDaScrivere = true;
    public float caratteriAlSecondo = 40f;

    [Header("Eventi")]
    public UnityEvent<DialogueLine> onRiga;                    // a ogni riga mostrata
    public UnityEvent<DialogueLine, DialogueChoice> onScelta;  // quando il giocatore sceglie
    public UnityEvent onFine;                                  // a dialogo finito

    public DialogueLine RigaCorrente { get; private set; }
    public bool InCorso => RigaCorrente != null;

    Coroutine scrittura;
    bool staScrivendo;
    int frameUltimaRiga = -1;

    void Awake()
    {
        for (int i = 0; i < pulsantiScelta.Length; i++)
        {
            int indice = i; // copia per la lambda
            pulsantiScelta[i].onClick.AddListener(() => Scegli(indice));
        }
        NascondiScelte();
        if (pannello) pannello.SetActive(false);
    }

    void Start()
    {
        if (avviaAllaPartenza && !string.IsNullOrEmpty(idIniziale)) Avvia(idIniziale);
    }

    void Update()
    {
        if (!InCorso || Time.timeScale == 0f || !PremutoAvanti()) return; // fermo se in pausa
        if (Time.frameCount == frameUltimaRiga) return;     // evita doppio avanzamento nello stesso frame
        if (staScrivendo) { CompletaTesto(); return; }      // primo click: mostra tutto il testo
        if (RigaCorrente.scelte.Count > 0) return;          // con le scelte si avanza solo dai pulsanti
        VaiA(RigaCorrente.prossimoId);
    }

    static bool PremutoAvanti()
    {
        bool spazio = Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
        bool click = Pointer.current != null && Pointer.current.press.wasPressedThisFrame;
        // Un click su un elemento UI (pulsanti, slider) non fa avanzare il dialogo.
        if (click && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject()) click = false;
        return spazio || click;
    }

    // Fa partire il dialogo dalla riga con questo id.
    public void Avvia(string id)
    {
        if (pannello) pannello.SetActive(true);
        VaiA(id);
    }

    // Salta direttamente a una riga (id vuoto = fine dialogo).
    public void VaiA(string id)
    {
        if (string.IsNullOrEmpty(id)) { Fine(); return; }

        var riga = database != null ? database.Trova(id) : null;
        if (riga == null)
        {
            Debug.LogWarning($"[Dialoghi] Riga '{id}' non trovata: dialogo terminato.");
            Fine();
            return;
        }

        RigaCorrente = riga;
        frameUltimaRiga = Time.frameCount;
        NascondiScelte();
        if (nomeText) nomeText.text = riga.personaggio;

        if (scrittura != null) StopCoroutine(scrittura);
        testoText.text = riga.testo;
        if (macchinaDaScrivere && caratteriAlSecondo > 0f)
            scrittura = StartCoroutine(ScriviTesto());
        else
            CompletaTesto();

        onRiga.Invoke(riga);
    }

    IEnumerator ScriviTesto()
    {
        staScrivendo = true;
        testoText.maxVisibleCharacters = 0;
        testoText.ForceMeshUpdate();
        int totale = testoText.textInfo.characterCount;
        float visibili = 0f;
        while (visibili < totale)
        {
            visibili += caratteriAlSecondo * Time.deltaTime;
            testoText.maxVisibleCharacters = (int)visibili;
            yield return null;
        }
        CompletaTesto();
    }

    void CompletaTesto()
    {
        if (scrittura != null) { StopCoroutine(scrittura); scrittura = null; }
        staScrivendo = false;
        testoText.maxVisibleCharacters = 99999;
        MostraScelte();
    }

    void MostraScelte()
    {
        var scelte = RigaCorrente.scelte;
        for (int i = 0; i < pulsantiScelta.Length; i++)
        {
            bool attivo = i < scelte.Count;
            pulsantiScelta[i].gameObject.SetActive(attivo);
            if (attivo) pulsantiScelta[i].GetComponentInChildren<TMP_Text>().text = scelte[i].testo;
        }
    }

    void NascondiScelte()
    {
        foreach (var p in pulsantiScelta) p.gameObject.SetActive(false);
    }

    void Scegli(int indice)
    {
        if (!InCorso || indice >= RigaCorrente.scelte.Count) return;
        var scelta = RigaCorrente.scelte[indice];
        onScelta.Invoke(RigaCorrente, scelta);
        VaiA(scelta.destinazione);
    }

    void Fine()
    {
        if (scrittura != null) { StopCoroutine(scrittura); scrittura = null; }
        staScrivendo = false;
        RigaCorrente = null;
        NascondiScelte();
        if (pannello) pannello.SetActive(false);
        onFine.Invoke();
    }
}
