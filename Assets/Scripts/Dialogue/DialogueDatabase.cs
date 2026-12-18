using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class DialogueChoice
{
    public string testo;
    public string destinazione; // id della riga a cui porta (vuoto = fine dialogo)
}

[Serializable]
public class DialogueLine
{
    public string id;
    public string scena;
    public string personaggio;
    [TextArea] public string testo;
    public string prossimoId; // vuoto = fine dialogo (se non ci sono scelte)
    public List<DialogueChoice> scelte = new List<DialogueChoice>();
}

// Tutte le righe di dialogo. Generato da "Jam/Importa dialoghi CSV": non modificare a mano.
public class DialogueDatabase : ScriptableObject
{
    public List<DialogueLine> righe = new List<DialogueLine>();

    Dictionary<string, DialogueLine> indice;

    // Restituisce la riga con quell'id, o null se non esiste.
    public DialogueLine Trova(string id)
    {
        if (indice == null)
        {
            indice = new Dictionary<string, DialogueLine>();
            foreach (var r in righe)
                if (!indice.ContainsKey(r.id)) indice[r.id] = r;
        }
        return id != null && indice.TryGetValue(id, out var riga) ? riga : null;
    }

    public void AzzeraIndice() => indice = null;
}
