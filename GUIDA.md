# Guida pratica a GameJamBase

Come funziona ogni pezzo e cosa fare, passo per passo, durante la jam.
Il [README](README.md) è il riassunto di riferimento; qui c'è il "come si usa".

## 1. Il giro del gioco in 30 secondi

```
MainMenu ──Gioca──> Game ──fine dialogo──> End ──Rigioca──> Game
                     │
                     └─ ESC = pausa (Riprendi / Menu principale)
```

- Tre scene nella build: `MainMenu`, `Game`, `End`. `DialogueTest` è solo un banco di prova.
- Nella scena `Game` il **DialogueRunner** legge le righe del CSV e, a ogni riga, avvisa
  **BackgroundController** (cambia sfondo) e **CharacterDisplay** (mostra chi parla).
  Quando il dialogo finisce carica `End`.
- **AudioManager** e **SceneFlow** sopravvivono ai cambi di scena. **GameState** tiene i numeri/flag.

Per provare: apri `Assets/Scenes/MainMenu.unity` e premi Play.

## 2. Prima cosa da fare a inizio jam

Immagini e audio di prova sono già stati eliminati: le cartelle degli asset sono vuote, e nella scena
`Game` le liste `Sfondi` e `Personaggi` e la musica sono vuote (si riempiono alle sezioni 5 e 7).
L'unico contenuto finto rimasto è `Assets/Data/dialoghi.csv` ("Riga di prova"), tenuto come modello
finché non arriva quello vero.

1. Cambia il titolo: scena `MainMenu` > `MenuUI/Titolo`.
2. Dai agli altri la tabella dei prefissi (sezione 3) e il modello del CSV (sezione 4).
3. Quando arriva il primo CSV vero, segui la sezione 4 (compreso `Id Iniziale`).

## 3. Arriva un'immagine o un audio

1. Il file deve avere il prefisso giusto:

   | Prefisso | Cos'è |
   |---|---|
   | `bg_` | sfondo |
   | `char_` | personaggio |
   | `spr_` | altro sprite (oggetti, ecc.) |
   | `ui_` | grafica d'interfaccia |
   | `mus_` | musica |
   | `sfx_` | effetto sonoro |

2. Copialo in `Assets/Art/Incoming` (immagini) o `Assets/Audio/Incoming` (audio).
3. In Unity: menu **Jam > Importa da Incoming**. Finisce nella cartella giusta, già impostato.
4. Se in console esce "Prefisso non riconosciuto": rinomina il file e ripeti.

Animazioni a fotogrammi: un'unica immagine con i frame in griglia e il nome che finisce con
`_COLONNExRIGHE`, es. `char_eroe_walk_4x1.png`. Viene tagliata da sola in frame `..._0`, `..._1`, ...

Se uno sprite è troppo grande o piccolo: cambia `PixelsPerUnit` in
`Scripts/Editor/JamAssetPostprocessor.cs` (vale per i file importati da lì in poi), oppure
il campo "Pixels Per Unit" del singolo file nell'Inspector.

## 4. Arrivano i dialoghi

I narratori scrivono in un Google Sheet con queste colonne (riga 1 = intestazioni, identiche):

`id, scena, personaggio, testo, prossimo_id, scelta1_testo, scelta1_destinazione, scelta2_testo, scelta2_destinazione, scelta3_testo, scelta3_destinazione`

| Colonna | Cosa metterci |
|---|---|
| `id` | nome unico della riga, senza spazi (`intro1`, `bosco3`) |
| `scena` | nome dello sfondo da mostrare (vedi sezione 5). Vuoto = resta quello di prima |
| `personaggio` | chi parla (testo mostrato sopra la battuta) |
| `testo` | la battuta |
| `prossimo_id` | id della riga successiva. Vuoto = il dialogo finisce qui |
| `sceltaN_testo` / `sceltaN_destinazione` | testo del pulsante e id della riga a cui porta |

Regole: se una riga ha scelte, `prossimo_id` non conta. Una riga senza scelte e senza `prossimo_id` è un finale.

Per importarli:

1. Google Sheets: File > Scarica > Valori separati da virgola (.csv).
   Da Excel (modello: `Dialoghi_narrativi.xlsx`): sul foglio `dialoghi`, Salva con nome >
   "CSV UTF-8". Il `;` che Excel italiano usa come separatore viene riconosciuto da solo.
2. Sostituisci `Assets/Data/dialoghi.csv` con quel file (stesso nome).
3. Menu **Jam > Importa dialoghi CSV**.
4. Leggi la console: ogni collegamento rotto è segnalato con l'id della riga da correggere.
5. **Solo la prima volta**: nella scena `Game` seleziona `DialogueUI` e scrivi in `Id Iniziale`
   l'id della prima riga (ora è `t1`).

Si può reimportare quante volte si vuole: le scene non perdono il collegamento.

## 5. Sfondi e personaggi che cambiano con le battute

Nella scena `Game`:

- **Sfondi**: seleziona `Background`, e trascina gli sprite degli sfondi nella lista `Sfondi`.
  Se la colonna `scena` dice `bosco`, viene mostrato lo sprite chiamato `bosco` o `bg_bosco`.
- **Personaggi**: seleziona `Characters`, e nella lista `Personaggi` aggiungi una voce per ognuno:
  `Nome` (identico alla colonna `personaggio`), `Sprite`, `Posizione` (Sinistra / Centro / Destra).
  Quando quel personaggio parla, compare nella sua posizione e ci resta.

Nomi che non corrispondono a nulla vengono ignorati senza errori (es. un narratore senza sprite).
`Distanza Laterale` e `Altezza` su `Characters` spostano le tre posizioni.

## 6. Far succedere qualcosa a una riga o a una scelta

Qui si scrive la logica del gioco. Crea uno script, mettilo su un oggetto vuoto nella scena `Game`
e trascina `DialogueUI` nel campo `runner`:

```csharp
using UnityEngine;

public class EventiGioco : MonoBehaviour
{
    public DialogueRunner runner;
    public AudioClip musicaTesa;
    public AudioClip suonoPorta;

    void Start()
    {
        runner.onRiga.AddListener(QuandoRiga);
        runner.onScelta.AddListener(QuandoScelta);
    }

    // Chiamato ogni volta che compare una riga.
    void QuandoRiga(DialogueLine riga)
    {
        if (riga.id == "bosco1") AudioManager.Instance.PlayMusic(musicaTesa, 1f);
        if (riga.id == "porta")  AudioManager.Instance.PlaySfx(suonoPorta);
    }

    // Chiamato quando il giocatore preme una scelta.
    void QuandoScelta(DialogueLine riga, DialogueChoice scelta)
    {
        if (scelta.destinazione == "aiuta") GameState.Add("gentilezza", 1);
    }
}
```

Bivio in base alle scelte fatte prima (salta a una riga diversa):

```csharp
if (riga.id == "bivio")
    runner.VaiA(GameState.Get("gentilezza") >= 2 ? "finale_buono" : "finale_cattivo");
```

`GameState` in breve: `Set(nome, numero)`, `Add(nome, quanto)`, `Get(nome)` (0 se non esiste).
Si azzera da solo a ogni "Gioca"/"Rigioca".

## 7. Musica ed effetti

- Musica fissa di una scena: oggetto `MusicaDiScena`, campo `Musica`.
- Da codice, ovunque:

```csharp
AudioManager.Instance.PlayMusic(clip, 1f);   // cambia musica sfumando per 1 secondo, in loop
AudioManager.Instance.StopMusic(1f);
AudioManager.Instance.PlaySfx(clip);
AudioManager.Instance.SetVolume(CanaleAudio.Music, 0.5f);   // da 0 a 1
```

- Ogni scena nuova deve contenere il prefab `Prefabs/AudioManager` (se ce ne sono due, uno si elimina da solo).

## 8. La meccanica di gioco (la parte ancora da inventare)

Lo scheletro copre la parte narrativa; la meccanica va aggiunta nella scena `Game` o in una scena nuova.

- **Fermare il dialogo e farlo ripartire**: togli la spunta `Avvia Alla Partenza` su `DialogueUI`
  e chiama `runner.Avvia("id")` quando serve. A fine dialogo scatta `runner.onFine`.
- **Ora `onFine` carica la scena `End`**: se il dialogo non è più la fine del gioco, rimuovi quel
  collegamento (`DialogueUI` > `On Fine` nell'Inspector) e chiama tu `SceneFlow.LoadScene("End")`.
- **Scena nuova**: duplica `Game` (Ctrl+D), rinominala, aggiungila in File > Build Profiles > Scene List,
  e caricala con `SceneFlow.LoadScene("NomeScena")`.
- **Input**: nuovo Input System, es. `Keyboard.current.spaceKey.wasPressedThisFrame`,
  `Mouse.current.leftButton.wasPressedThisFrame` (serve `using UnityEngine.InputSystem;`).
- **Ordine di disegno**: sfondo a -100, personaggi a 0. Oggetti di gioco: sorting order sopra 0.
- La pausa mette `Time.timeScale = 0`: tutto ciò che usa `Time.deltaTime` si ferma da solo.

## 9. Interfaccia

Tutta l'interfaccia è volutamente brutta e va sostituita con la grafica degli artisti.

- Finestra di dialogo: prefab `Prefabs/DialogueUI` (`Pannello`, `Nome`, `Testo`, `Scelte/Scelta1..3`).
  Modificando il prefab cambia in tutte le scene.
- Velocità del testo: `Caratteri Al Secondo`; per toglierla: spunta `Macchina Da Scrivere`.
- Pulsanti dei menu: usano `MenuActions` (`NuovaPartita`, `CaricaScena`, `Esci`). Per un pulsante nuovo:
  `On Click` > trascina l'oggetto con `MenuActions` > scegli la funzione.
- Cliccare su un pulsante o uno slider non fa avanzare il dialogo; cliccare altrove sì.

## 10. Fare la build

- Menu **Jam > Build > Windows**: crea `Build/GameJamBase_Windows_<data>_<ora>/`. Si consegna zippando quella cartella intera.
- Menu **Jam > Build > WebGL**: crea la cartella per il browser. Per itch.io: zippa il contenuto e caricalo
  come gioco HTML. Aprire `index.html` con doppio click non funziona (serve un server).
- La build WebGL cambia piattaforma all'editor (qualche minuto). Per tornare a Windows basta rifare la build Windows.
- Fai una build di prova a metà giornata, non solo alla fine.

## 11. Salvare il lavoro (git)

```powershell
git add -A
git commit -m "cosa ho fatto"
git push
```

Fallo spesso: ogni commit è un punto a cui tornare. Per vedere la storia: `git log --oneline`.
`git push` manda la copia su GitHub (repository privato `andreabellavitis-png/GameJamBase`):
senza push il lavoro resta solo su questo computer.

## 12. Se qualcosa non va

| Sintomo | Causa probabile |
|---|---|
| Il dialogo non parte | `Id Iniziale` non esiste nel CSV, o `Avvia Alla Partenza` senza spunta |
| "Riga 'x' non trovata" in console | CSV cambiato ma non reimportato, o id scritto diverso |
| Lo sfondo non cambia | sprite non nella lista `Sfondi`, o nome diverso dalla colonna `scena` |
| Il personaggio non compare | `Nome` diverso (maiuscole, spazi) dalla colonna `personaggio` |
| Sprite neri | manca `Global Light 2D` nella scena (duplica una scena esistente invece di crearne una vuota) |
| Niente audio / errore su `AudioManager.Instance` | manca il prefab `AudioManager` nella scena |
| `SceneFlow` non carica la scena | la scena non è nella Scene List della build |
| Menu Jam sparito | c'è un errore di compilazione: guardare la console |
| Testo con quadratini al posto di lettere | il font TextMeshPro non ha quel carattere: serve un font asset nuovo |
