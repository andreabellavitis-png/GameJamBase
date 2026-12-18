using System.IO;
using UnityEditor;
using UnityEngine;

// Menu "Jam/Importa da Incoming": smista i file dalle cartelle Incoming in base al prefisso.
public static class JamIncomingImporter
{
    static readonly string[] CartelleIncoming = { "Assets/Art/Incoming", "Assets/Audio/Incoming" };

    // prefisso -> cartella di destinazione
    static readonly (string prefisso, string destinazione)[] Regole =
    {
        ("char_", "Assets/Art/Sprites"),
        ("spr_",  "Assets/Art/Sprites"),
        ("bg_",   "Assets/Art/Backgrounds"),
        ("ui_",   "Assets/Art/UI"),
        ("mus_",  "Assets/Audio/Music"),
        ("sfx_",  "Assets/Audio/SFX"),
    };

    [MenuItem("Jam/Importa da Incoming")]
    public static void Importa()
    {
        AssetDatabase.Refresh(); // vede i file appena copiati da Esplora risorse
        int spostati = 0, lasciati = 0;

        foreach (var cartella in CartelleIncoming)
        {
            if (!AssetDatabase.IsValidFolder(cartella)) continue;

            foreach (var guid in AssetDatabase.FindAssets("", new[] { cartella }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                if (AssetDatabase.IsValidFolder(path)) continue;

                string nome = Path.GetFileName(path);
                string destinazione = TrovaDestinazione(nome);
                if (destinazione == null)
                {
                    Debug.LogWarning($"[Incoming] Prefisso non riconosciuto, file lasciato dov'è: {path}");
                    lasciati++;
                    continue;
                }

                string nuovoPath = destinazione + "/" + nome;
                string errore = AssetDatabase.MoveAsset(path, nuovoPath);
                if (!string.IsNullOrEmpty(errore))
                {
                    Debug.LogWarning($"[Incoming] Impossibile spostare {path} -> {nuovoPath}: {errore}");
                    lasciati++;
                    continue;
                }

                // Il file ha già un .meta: applico qui le impostazioni della cartella di arrivo.
                var importer = AssetImporter.GetAtPath(nuovoPath);
                if (importer is TextureImporter ti && JamAssetPostprocessor.IsArte(nuovoPath))
                {
                    JamAssetPostprocessor.ConfiguraTexture(ti);
                    ti.SaveAndReimport();
                }
                else if (importer is AudioImporter ai)
                {
                    JamAssetPostprocessor.ConfiguraAudio(ai);
                    ai.SaveAndReimport();
                }
                spostati++;
            }
        }

        Debug.Log($"[Incoming] Spostati {spostati} file, lasciati {lasciati}.");
    }

    static string TrovaDestinazione(string nomeFile)
    {
        string n = nomeFile.ToLowerInvariant();
        foreach (var (prefisso, destinazione) in Regole)
            if (n.StartsWith(prefisso)) return destinazione;
        return null;
    }
}
