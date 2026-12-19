#if JAM_DIALOGUE
using System.Collections.Generic;
using System.IO;
using System.Text;
using UnityEditor;
using UnityEngine;

// Menu "Jam/Importa dialoghi CSV": Assets/Data/dialoghi.csv -> Assets/Data/DialogueDatabase.asset
public static class DialogueCsvImporter
{
    const string CsvPath = "Assets/Data/dialoghi.csv";
    const string DbPath = "Assets/Data/DialogueDatabase.asset";

    [MenuItem("Jam/Importa dialoghi CSV")]
    public static void Importa()
    {
        if (!File.Exists(CsvPath))
        {
            Debug.LogError($"[Dialoghi] File non trovato: {CsvPath}");
            return;
        }

        // UTF-8; tolgo l'eventuale BOM e uniformo gli a-capo.
        string testo = File.ReadAllText(CsvPath, Encoding.UTF8).TrimStart('\uFEFF').Replace("\r\n", "\n").Replace('\r', '\n');
        // Excel in italiano esporta con ';' al posto di ',': lo capisco dalla riga di intestazione.
        int fineIntestazione = testo.IndexOf('\n');
        string intestazione = fineIntestazione < 0 ? testo : testo.Substring(0, fineIntestazione);
        char separatore = intestazione.Split(';').Length > intestazione.Split(',').Length ? ';' : ',';
        var tabella = ParseCsv(testo, separatore);
        if (tabella.Count == 0)
        {
            Debug.LogError("[Dialoghi] CSV vuoto.");
            return;
        }

        // Intestazione: nome colonna -> indice (l'ordine delle colonne non conta).
        var colonne = new Dictionary<string, int>();
        for (int i = 0; i < tabella[0].Count; i++)
            colonne[tabella[0][i].Trim().ToLowerInvariant()] = i;
        if (!colonne.ContainsKey("id") || !colonne.ContainsKey("testo"))
        {
            Debug.LogError("[Dialoghi] Nel CSV mancano le colonne 'id' e/o 'testo'.");
            return;
        }

        string Campo(List<string> riga, string nome) =>
            colonne.TryGetValue(nome, out int i) && i < riga.Count ? riga[i].Trim() : "";

        var righe = new List<DialogueLine>();
        var ids = new HashSet<string>();
        for (int r = 1; r < tabella.Count; r++)
        {
            var riga = tabella[r];
            if (riga.TrueForAll(string.IsNullOrWhiteSpace)) continue; // riga vuota

            var linea = new DialogueLine
            {
                id = Campo(riga, "id"),
                scena = Campo(riga, "scena"),
                personaggio = Campo(riga, "personaggio"),
                testo = Campo(riga, "testo"),
                prossimoId = Campo(riga, "prossimo_id"),
            };
            if (linea.id == "")
            {
                Debug.LogWarning($"[Dialoghi] Riga {r + 1} del CSV senza id: saltata.");
                continue;
            }
            if (!ids.Add(linea.id))
                Debug.LogWarning($"[Dialoghi] Id duplicato '{linea.id}' (riga {r + 1} del CSV): vale la prima.");

            for (int s = 1; s <= 3; s++)
            {
                string testoScelta = Campo(riga, $"scelta{s}_testo");
                string destinazione = Campo(riga, $"scelta{s}_destinazione");
                if (testoScelta == "" && destinazione == "") continue;
                linea.scelte.Add(new DialogueChoice { testo = testoScelta, destinazione = destinazione });
            }
            righe.Add(linea);
        }

        // Controllo collegamenti rotti.
        foreach (var l in righe)
        {
            if (l.prossimoId != "" && !ids.Contains(l.prossimoId))
                Debug.LogWarning($"[Dialoghi] Riga '{l.id}': prossimo_id '{l.prossimoId}' non esiste.");
            foreach (var c in l.scelte)
                if (c.destinazione != "" && !ids.Contains(c.destinazione))
                    Debug.LogWarning($"[Dialoghi] Riga '{l.id}': destinazione '{c.destinazione}' della scelta \"{c.testo}\" non esiste.");
        }

        // Aggiorno l'asset esistente (così i riferimenti nelle scene restano validi) o lo creo.
        var db = AssetDatabase.LoadAssetAtPath<DialogueDatabase>(DbPath);
        if (db == null)
        {
            db = ScriptableObject.CreateInstance<DialogueDatabase>();
            AssetDatabase.CreateAsset(db, DbPath);
        }
        db.righe = righe;
        db.AzzeraIndice();
        EditorUtility.SetDirty(db);
        AssetDatabase.SaveAssets();
        Debug.Log($"[Dialoghi] Importate {righe.Count} righe in {DbPath}");
    }

    // Parser CSV: gestisce virgolette, "" come virgoletta, virgole e a-capo dentro le virgolette.
    static List<List<string>> ParseCsv(string s, char separatore)
    {
        var righe = new List<List<string>>();
        var riga = new List<string>();
        var campo = new StringBuilder();
        bool traVirgolette = false;

        for (int i = 0; i < s.Length; i++)
        {
            char c = s[i];
            if (traVirgolette)
            {
                if (c != '"') campo.Append(c);
                else if (i + 1 < s.Length && s[i + 1] == '"') { campo.Append('"'); i++; }
                else traVirgolette = false;
            }
            else if (c == '"') traVirgolette = true;
            else if (c == separatore) { riga.Add(campo.ToString()); campo.Clear(); }
            else if (c == '\n')
            {
                riga.Add(campo.ToString()); campo.Clear();
                righe.Add(riga);
                riga = new List<string>();
            }
            else campo.Append(c);
        }
        if (campo.Length > 0 || riga.Count > 0)
        {
            riga.Add(campo.ToString());
            righe.Add(riga);
        }
        return righe;
    }
}
#endif
