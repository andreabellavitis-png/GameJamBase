# GameJamBase

Scheletro per un gioco 2D narrativo. Unity 6000.3.28f1 (URP 2D), nuovo Input System.
Le cartelle degli asset sono vuote; l'unico contenuto finto è `Data/dialoghi.csv` ("Riga di prova"), da sostituire.
Guida passo per passo: [GUIDA.md](GUIDA.md).

## Cartelle (sotto `Assets/`)

| Cartella | Contenuto |
|---|---|
| `Scenes/` | `MainMenu`, `Game`, `End` (nella build) e `DialogueTest` (prove dialoghi + volumi) |
| `Scripts/Core` | `GameState`, `SceneFlow`, `BackgroundController`, `CharacterDisplay` |
| `Scripts/Dialogue` | `DialogueDatabase`, `DialogueRunner` |
| `Scripts/Audio` | `AudioManager`, `MusicaDiScena` |
| `Scripts/UI` | `MenuActions`, `PauseMenu`, `VolumeControls` |
| `Scripts/Editor` | import automatico, import CSV, build (menu **Jam**) |
| `Data/` | `dialoghi.csv` e `DialogueDatabase.asset` (generato) |
| `Prefabs/` | `DialogueUI`, `AudioManager` |
| `Art/Incoming`, `Audio/Incoming` | dove gli altri buttano i file |
| `Art/Sprites`, `Art/Backgrounds`, `Art/UI`, `Audio/Music`, `Audio/SFX`, `Audio/Mixer` | asset smistati |

## Nomi dei file (prefissi)

| Prefisso | Va in | Esempio |
|---|---|---|
| `char_`, `spr_` | `Art/Sprites` | `char_eroe.png` |
| `bg_` | `Art/Backgrounds` | `bg_bosco.png` |
| `ui_` | `Art/UI` | `ui_cornice.png` |
| `mus_` | `Audio/Music` (streaming) | `mus_tema_loop.ogg` |
| `sfx_` | `Audio/SFX` (decompresso) | `sfx_click.wav` |

Spritesheet: aggiungere la griglia `_COLONNExRIGHE` al nome, es. `char_eroe_walk_4x1.png` → 4 frame tagliati da soli.

## Importare asset

1. Copiare i file in `Assets/Art/Incoming` o `Assets/Audio/Incoming`.
2. Menu **Jam > Importa da Incoming**: li sposta in base al prefisso e applica le impostazioni.
   Prefisso sconosciuto = il file resta lì, con un warning in console.

Le impostazioni (Sprite, 100 pixel per unità, niente mipmap, niente compressione) si applicano solo al primo import:
dopo si possono ritoccare a mano. Pixel per unità e filtro si cambiano in `JamAssetPostprocessor.cs`
(`PixelsPerUnit`; per pixel art mettere `FilterMode.Point`).

## Dialoghi (CSV)

File: `Assets/Data/dialoghi.csv` (da Google Sheets: File > Scarica > CSV), poi menu **Jam > Importa dialoghi CSV**.
I collegamenti rotti vengono segnalati in console con l'id della riga.

Colonne: `id, scena, personaggio, testo, prossimo_id, scelta1_testo, scelta1_destinazione, scelta2_testo, scelta2_destinazione, scelta3_testo, scelta3_destinazione`

- `prossimo_id` vuoto e nessuna scelta = fine del dialogo.
- Se ci sono scelte, `prossimo_id` viene ignorato.
- `scena` = nome dello sfondo (`bosco` oppure `bg_bosco`) tra quelli elencati nel `BackgroundController`.
- `personaggio` = nome mostrato; se è elencato nel `CharacterDisplay` compare nella sua posizione.

## DialogueRunner

Nel prefab `DialogueUI`. Campi: `database`, `idIniziale`, `avviaAllaPartenza`, `macchinaDaScrivere`, `caratteriAlSecondo`.
Avanza con click o spazio (non in pausa, non cliccando su pulsanti). Da codice: `runner.Avvia("id")`, `runner.VaiA("id")`.

Eventi (collegabili dall'Inspector o da codice):

```csharp
runner.onRiga.AddListener(riga => { if (riga.id == "t5") AudioManager.Instance.PlayMusic(clip); });
runner.onScelta.AddListener((riga, scelta) => { if (scelta.destinazione == "a1") GameState.Add("coraggio", 1); });
runner.onFine.AddListener(() => SceneFlow.LoadScene("End"));
```

Nella scena `Game` sono già collegati: `onRiga` → sfondo e personaggi, `onFine` → scena `End`.

## GameState (variabili e flag)

```csharp
GameState.Set("ha_chiave", 1);
GameState.Add("coraggio", 1);
if (GameState.Get("coraggio") >= 2) { ... }
GameState.Reset();   // lo fa già "Gioca"/"Rigioca"
```

## AudioManager

Mettere il prefab `AudioManager` in ogni scena (i doppioni si eliminano da soli).

```csharp
AudioManager.Instance.PlayMusic(clip, 1f);   // loop + dissolvenza incrociata di 1 secondo
AudioManager.Instance.StopMusic(1f);
AudioManager.Instance.PlaySfx(clip);
AudioManager.Instance.SetVolume(CanaleAudio.Music, 0.5f);   // 0..1, anche CanaleAudio.SFX e Master
```

`MusicaDiScena` fa partire una musica all'apertura della scena. Mixer: `Audio/Mixer/MainMixer` (Master, Music, SFX).

## Scene, menu, sfondi, personaggi

- `SceneFlow.LoadScene("Game")`: cambio scena con dissolvenza in nero. La scena deve essere nelle Build Settings.
- `MenuActions` (per i pulsanti): `NuovaPartita()`, `CaricaScena(nome)`, `Esci()`.
- `PauseMenu`: ESC ferma il tempo e mostra il pannello.
- `BackgroundController`: `Mostra(sprite)`, `MostraPerNome("bosco")`. Lo sfondo copre sempre tutta l'inquadratura.
- `CharacterDisplay`: `Mostra(sprite, PosizionePersonaggio.Sinistra)`, `Nascondi(posizione)`, `NascondiTutti()`, `MostraPerNome("Nome")`.

## Build

Menu **Jam > Build > Windows** (o **WebGL**): crea `Build/GameJamBase_<piattaforma>_<data>_<ora>/` e stampa il percorso in console.
Per WebGL serve il modulo "Web Build Support" installato da Unity Hub per questa versione di Unity.
