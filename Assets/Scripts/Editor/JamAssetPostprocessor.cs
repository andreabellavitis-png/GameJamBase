using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Imposta automaticamente texture e audio in base alla cartella.
// Agisce solo al PRIMO import (file senza .meta): dopo si può ritoccare a mano dall'Inspector.
// Il menu "Jam/Importa da Incoming" richiama gli stessi metodi Configura*.
public class JamAssetPostprocessor : AssetPostprocessor
{
    // Unico punto in cui cambiare i Pixels Per Unit di tutti gli sprite.
    public const int PixelsPerUnit = 100;

    static readonly string[] CartelleArte = { "Assets/Art/Sprites/", "Assets/Art/Backgrounds/", "Assets/Art/UI/" };
    const string CartellaMusica = "Assets/Audio/Music/";
    const string CartellaSfx = "Assets/Audio/SFX/";

    // Griglia nel nome file, es. "char_player_walk_4x1" -> 4 colonne, 1 riga.
    static readonly Regex Griglia = new Regex(@"_(\d+)x(\d+)(?![0-9a-zA-Z])");

    void OnPreprocessTexture()
    {
        if (assetImporter.importSettingsMissing && IsArte(assetPath))
            ConfiguraTexture((TextureImporter)assetImporter);
    }

    void OnPreprocessAudio()
    {
        if (assetImporter.importSettingsMissing)
            ConfiguraAudio((AudioImporter)assetImporter);
    }

    public static bool IsArte(string path)
    {
        foreach (var c in CartelleArte)
            if (path.StartsWith(c)) return true;
        return false;
    }

    public static void ConfiguraTexture(TextureImporter ti)
    {
        ti.textureType = TextureImporterType.Sprite;
        ti.spritePixelsPerUnit = PixelsPerUnit;
        ti.mipmapEnabled = false;
        ti.filterMode = FilterMode.Bilinear;                               // per pixel art: Point
        ti.textureCompression = TextureImporterCompression.Uncompressed;   // niente artefatti
        ti.alphaIsTransparency = true;
        ti.wrapMode = TextureWrapMode.Clamp;

        var m = Griglia.Match(Path.GetFileNameWithoutExtension(ti.assetPath));
        int colonne = m.Success ? int.Parse(m.Groups[1].Value) : 0;
        int righe = m.Success ? int.Parse(m.Groups[2].Value) : 0;

        if (colonne > 0 && righe > 0)
        {
            ti.spriteImportMode = SpriteImportMode.Multiple;
            Affetta(ti, colonne, righe);
        }
        else
        {
            ti.spriteImportMode = SpriteImportMode.Single;
        }
    }

    // Slicing a griglia: frame numerati da sinistra a destra, dall'alto in basso.
    static void Affetta(TextureImporter ti, int colonne, int righe)
    {
        ti.GetSourceTextureWidthAndHeight(out int w, out int h);
        int cw = w / colonne, ch = h / righe;
        string nomeBase = Path.GetFileNameWithoutExtension(ti.assetPath);

        var rects = new List<SpriteRect>();
        for (int r = 0; r < righe; r++)
        for (int c = 0; c < colonne; c++)
        {
            rects.Add(new SpriteRect
            {
                name = nomeBase + "_" + rects.Count,
                spriteID = GUID.Generate(),
                rect = new Rect(c * cw, h - (r + 1) * ch, cw, ch),
                alignment = SpriteAlignment.Center,
                pivot = new Vector2(0.5f, 0.5f),
            });
        }

        var factory = new SpriteDataProviderFactories();
        factory.Init();
        var dati = factory.GetSpriteEditorDataProviderFromObject(ti);
        dati.InitSpriteEditorDataProvider();
        dati.SetSpriteRects(rects.ToArray());
        dati.GetDataProvider<ISpriteNameFileIdDataProvider>()
            .SetNameFileIdPairs(rects.ConvertAll(r => new SpriteNameFileIdPair(r.name, r.spriteID)));
        dati.Apply();
    }

    public static void ConfiguraAudio(AudioImporter ai)
    {
        bool musica = ai.assetPath.StartsWith(CartellaMusica);
        bool sfx = ai.assetPath.StartsWith(CartellaSfx);
        if (!musica && !sfx) return;

        var s = ai.defaultSampleSettings;
        s.compressionFormat = AudioCompressionFormat.Vorbis;
        if (musica)
        {
            // Musica lunga: in streaming da disco, niente preload.
            s.loadType = AudioClipLoadType.Streaming;
            s.preloadAudioData = false;
            s.quality = 0.7f;
        }
        else
        {
            // Effetti brevi: decompressi in memoria, pronti subito.
            s.loadType = AudioClipLoadType.DecompressOnLoad;
            s.preloadAudioData = true;
            s.quality = 0.8f;
        }
        ai.defaultSampleSettings = s;
        // Il loop (mus_ / _loop) si imposta sull'AudioSource, qui non serve altro.
    }
}
