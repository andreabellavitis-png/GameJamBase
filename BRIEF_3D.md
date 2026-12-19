# Brief per il 3D artist — la casa di Babbo Natale

Il gioco è in 2.5D: la casa è in 3D, i personaggi sono sprite 2D in piedi sul pavimento.
Babbo Natale si muove **una cella alla volta** su una griglia quadrata, quindi tutto ciò che
modelli deve stare su quella griglia. Se un pezzo rispetta le regole qui sotto, in Unity va al
suo posto senza ritocchi.

## 1. La regola base: la griglia

- **1 cella = 1 m × 1 m = 1 unità Unity.**
- Mobili e oggetti occupano un numero **intero** di celle (1×1, 2×1, 2×2...). Niente mezze celle.
- I **muri non occupano celle**: sono pezzi sottili messi **sul bordo tra due celle**.
- La casa ha **un solo piano**, pavimento piatto a quota 0. Niente scale o dislivelli.
- Ogni casa (livello) è descritta da una pianta di testo.
  Quella del primo livello è `Assets/Data/Levels/house1.txt`:

```
+ + + + +-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
 X X X X|M M . .|. . M M M M .|M M M|. M M . . H H H|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|M M H .|. . . . . . .|M M M|. . . . . H H H|
+ + + + + + + + + + + + + + + +-+ + + + + + + + + + +
 X X X X|. . . .|. . . . . . P . C|M|. T T . . H H H|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|. . . .|. . . . . . . . .|M|. T T . . . . .|
+ + + + + + + + + + + + + + + + + +-+ + + + + + + + +
 X X X X|T . . .:. . . . M M . . . .|. . . . . . . .|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|T . . .:. M M . M M . . . .|. . . M . M . .|
+ + + + + + + + + + + + + + + + + + +:+:+-+-+-+-+-+-+
 X X X X|. . . .|. M M . . . . . . .|. .|H . M M M .|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|. . . .|. M M M M M M M . .|. .|. . . . . .|
+ + + + +-+:+:+-+ + + + + + + + + + + + + + + + + + +
 X X X X|. . . .|. M M M M M M M . .:. .:. . . . . S|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|. . . .|. . . . . . . . . .:. .:. . M M M M|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|H H M M|. . . . . H H H H H|. .|. . M M M M|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
 X X X X|H H M M|H . . . . H H H H H|. .|. . M M M M|
+-+-+-+-+-+-+-+-+-+-+:+:+-+-+-+-+-+-+ + + + + + + + +
|. . . . . . . .|. . . . . .|. . . . . .|. . . . . M|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
|. M M M M H . .|. . . M M .|. . . . . .|. . . . . .|
+ + + + + + + + + + + + + + + + + + + + +-+-+-+-+-+-+
|. M M M M H . .:. . . M M .:. . . . . .:. . . M M .|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
|. M M M M H . .:. . . M M .:. . . . . .:. . . . . .|
+ + + + + + + + + + + + + + +-+-+:+:+-+-+ + + + + + +
|. . . . . . . .|. . . . . .|M . . . . M|. . . . . .|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
|. . . . . . . .|M M . . . .|M . . . . M|. . . . . M|
+-+-+-+:+:+-+-+-+ + + + + + + + + + + + + + + + + + +
|M M M . . . H H|H H . . . .|. . . . . .|. . . M M M|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
|M . . . . . H H|H H . . . .|. . . . . .|. . . M M M|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
|M . . . . . . .|M M . . . .|. H H H H .|H H . . . .|
+ + + + + + + + + + + + + + + + + + + + + + + + + + +
|M M M . M . . .|M M . . L .|. H H H H .|H H . . . .|
+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+-+
```

Le **lettere** sono le celle:

| Lettera | Significato | Si cammina? |
|---|---|---|
| `.` | pavimento libero | sì |
| `M` | mobile (tavolo, divano, letto...) | no |
| `H` | mobile dove può nascondersi un elfo (armadio, baule...) | no |
| `T` | oggetto su cui si cammina (tappeto) | sì |
| `X` | fuori dalla casa: non c'è niente, nemmeno il pavimento | no |
| `C` | camino: punto di partenza e di uscita | no |
| `P` | punto dove si consegna il pacco | no |
| `L` | latte e biscotti | no |
| `S` | sigarette | no |

Celle `H` vicine, senza muro in mezzo, sono **un unico mobile**. Lo stesso vale per i gruppi
di `M`: sono il posto giusto per i mobili da 2×1 o 2×2.
Gli elfi non sono nella pianta: il gioco li nasconde a caso nei mobili `H`.
Babbo Natale non sale mai su `C`, `P`, `L`, `S`: ci si mette accanto e interagisce.

I **segni tra due lettere** sono i bordi delle celle:

| Segno | Significato |
|---|---|
| `\|` oppure `-` | muro: non si passa |
| spazio | niente: si passa, le due celle sono nella stessa stanza |
| `:` | porta: si passa, ma le due celle sono in stanze diverse |
| `+` | incrocio della griglia, serve solo a tenere allineato il disegno |

La pianta è una bozza: puoi proporne una diversa, basta che resti nello stesso formato.
L'alto del file è il **nord** (lontano dalla camera), il basso è il **sud** (vicino alla camera).

## 2. La telecamera

- È **fissa**: guarda da **sud verso nord**, dall'alto, inclinata di circa **35°**. Non si muove
  e non ruota mai.
- Inquadra **sempre tutta la casa**, a qualsiasi dimensione: più la casa è grande, più i
  personaggi diventano piccoli a schermo. Meglio restare entro circa **16×13 celle**.
- Conseguenze per te:
  - la casa si vede tutta insieme, quindi deve leggersi bene da lontano: forme chiare,
    colori distinti tra pavimento, muri e mobili, niente dettagli minuscoli;
  - le facce dei pezzi rivolte a **nord** e il **sotto** non si vedono mai: non serve dettagliarle;
  - i muri sul lato **sud** di una stanza coprirebbero il personaggio (vedi sezione 4).

## 3. Export e pivot

- Formato **FBX**, scala 1 (1 unità Blender = 1 m), trasformazioni applicate (rotazione 0, scala 1).
- Assi: **Y in alto** in Unity; il nord della pianta è **+Z**, l'est è **+X**.
- **Pivot di pavimenti, mobili e oggetti**: a terra (Y = 0), nell'**angolo sud-ovest** del suo ingombro.
  Così un pezzo messo in posizione (3, 0, 5) occupa esattamente la cella (3, 5).
- Un pezzo più grande di una cella (es. divano 2×1) ha il pivot nell'angolo sud-ovest
  dell'ingombro intero.
- Un file FBX per modulo, più un FBX (o il file Blender) della **casa assemblata**.
- Casa assemblata: angolo sud-ovest della cella in basso a sinistra della pianta nell'origine
  (0, 0, 0), pareti allineate agli assi. I muri del perimetro stanno sulla linea esterna della griglia.

## 4. Muri e porte

- Un muro è un pezzo **lungo 1 m e sottile: spessore massimo 0,2 m**. Sta **a cavallo della
  linea tra due celle**, metà spessore da una parte e metà dall'altra, e non deve invadere
  lo spazio dove stanno i personaggi.
- **Pivot del muro**: a terra (Y = 0), al **centro** del pezzo (a metà lunghezza e a metà
  spessore). È l'unica eccezione alla regola del pivot nell'angolo.
- Modella il muro **lungo l'asse X** (est-ovest): per i muri nord-sud lo ruotiamo noi di 90°.
- Altezza:
  - muri **nord, est, ovest** del perimetro: altezza piena, circa **2 m**;
  - muro **sud** del perimetro e muri interni che corrono est-ovest: **bassi, max 0,5 m**,
    per non nascondere chi ci sta dietro.
- Agli incroci i muri si toccano di testa: serve un **pilastrino** d'angolo (circa 0,2 × 0,2 m,
  pivot al centro) per chiudere il buco.
- Porta = un bordo **senza muro**, largo 1 cella. Se vuoi una cornice o un battente, falli
  come pezzo a parte da mettere sul bordo, con il battente sempre aperto. Niente architrave
  sopra le porte dei muri bassi.
- Niente soffitto e niente tetto.

## 5. Mobili e oggetti

- Ingombro a celle intere; il mobile può essere più piccolo della cella ma non uscirne.
- Altezza libera, ma ricorda che un mobile alto copre le celle subito a nord.
- Oggetti di gioco con cui si interagisce, da fare come pezzi **separati** dalla casa:
  camino (1 cella, appoggiato a un muro nord), albero/punto consegna pacco, latte e biscotti
  (su un tavolino da 1 cella), interruttore/lampada.

## 6. Luci e materiali

- Il gioco ha due stati: **casa al buio** (notte) e **luce accesa** (quando il bambino accende).
  Per questo **non dipingere luci e ombre nelle texture**: l'illuminazione la fa Unity.
- Materiali semplici: colore di base (ed eventuale texture), pensati per lo shader
  **URP Lit**. Niente shader o nodi particolari di Blender.
- Le lampade possono avere una parte separata (un materiale a sé) da far "accendere".
- Stile low-poly: indicativamente sotto i 500 triangoli per modulo.

## 7. Nomi dei file

Tutto minuscolo, senza spazi, prefisso `mod_`, dimensioni in celle alla fine quando non è 1×1:

`mod_floor.fbx`, `mod_wall.fbx`, `mod_wall_low.fbx`, `mod_pillar.fbx`, `mod_door_frame.fbx`,
`mod_fireplace.fbx`, `mod_table_2x1.fbx`, `mod_sofa_2x1.fbx`, `mod_bed_2x2.fbx`

Casa assemblata: `house1.fbx`, `house2.fbx`...

## 8. Lista minima dei moduli

| Modulo | Ingombro |
|---|---|
| pavimento (1–2 varianti: legno, piastrelle) | 1×1 |
| muro alto | lungo 1 m, sul bordo |
| muro basso | lungo 1 m, sul bordo |
| pilastrino d'angolo (alto e basso) | sull'incrocio |
| cornice di porta (facoltativa) | lunga 1 m, sul bordo |
| camino | 1×1 |
| tavolo, divano | 2×1 |
| letto | 2×2 o 2×1 |
| mobili piccoli (sedia, comodino, pianta, tavolino) | 1×1 |

## 9. Per chi disegna gli sprite 2D

- Babbo Natale, elfi, albero di Natale (la trasformazione), bambino: sprite visti di fronte,
  leggermente dall'alto.
- **Pivot ai piedi** (in basso al centro). Il personaggio sta dentro una cella: largo al
  massimo 1 cella, alto circa **1,5–1,8 celle**.
- L'albero di Natale ha lo stesso ingombro di Babbo Natale (1 cella), perché prende il suo posto.
- File PNG con sfondo trasparente, prefisso `char_` (personaggi) o `spr_` (oggetti).

## 10. Cosa consegnare

1. Gli FBX dei singoli moduli.
2. L'FBX della casa assemblata.
3. La pianta di testo della casa (come nella sezione 1), se è diversa dalla bozza.
4. Le texture, se ci sono, in PNG.
