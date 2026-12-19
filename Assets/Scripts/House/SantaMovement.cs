using UnityEngine;
using UnityEngine.InputSystem;

// Moves Santa one cell at a time with WASD or the arrow keys.
// Santa starts on the chimney cell (the letter C in the level file).
// With E he interacts with what is in front of him: furniture with an elf, the present place, the bonus time.
// With Space he becomes a Christmas tree, to hide from the lights of the rooms (see RoomLights).
public class SantaMovement : MonoBehaviour
{
    public HouseGrid grid;
    public ElfSpawner elfSpawner;
    public RoomLights roomLights;
    public float cellsPerSecond = 6f;

    // The seconds that the milk and cookies add to the timer.
    public float milkBonusSeconds = 20f;

    // True while Santa is a Christmas tree: he cannot move or interact. RoomLights changes it.
    public bool isTree { get; private set; }

    [SerializeField] private Timer.Timer timer;
    [SerializeField] private AudioClip elfFoundSound;
    [SerializeField] private AudioClip elfNotFoundSound;

    // One sound for each H furniture, in the order of HidingPlace.id (the Console shows the numbers).
    // Where a sound is missing, elfFoundSound is used.
    [SerializeField] private AudioClip[] elfSoundsByFurniture;
    [SerializeField] private Sprite elfSprite;
    [SerializeField] private Sprite giftElfSprite;

    [Header("Santa Sprites")]
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite back;
    [SerializeField] private Sprite left;
    [SerializeField] private Sprite right;
    [SerializeField] private Sprite treeSprite;
    [SerializeField] private AudioClip transformationSound;
    [SerializeField] private AudioClip footstepLoop;
    [SerializeField] private AudioClip pointSound;

    private AudioSource footsteps;
    private Vector3 previousPosition;

    private SpriteRenderer spriteRenderer;
    private Sprite previousSprite;

    // The cell Santa is on (or is walking to).
    public int cellX;
    public int cellY;

    // The direction Santa is looking at: the last one he moved, or tried to move.
    // (1, 0) right, (-1, 0) left, (0, 1) up, (0, -1) down.
    public int facingX = 0;
    public int facingY = -1;

    bool isMoving;
    Vector3 targetPosition;

    void Start()
    {
        spriteRenderer = GetComponentInChildren<SpriteRenderer>();
        if (front != null) spriteRenderer.sprite = front;

        Vector2Int start = grid.FindCell('C');
        if (start.x < 0)
        {
            Debug.LogError("The level file has no chimney: add a C where Santa must start.");
            start = new Vector2Int(0, 0);
        }
        cellX = start.x;
        cellY = start.y;
        transform.position = grid.CellToWorld(cellX, cellY);
        previousPosition = transform.position;
        footsteps = gameObject.AddComponent<AudioSource>();
        footsteps.playOnAwake = false;
        footsteps.loop = true;
        footsteps.clip = footstepLoop;
        if (AudioManager.Instance != null)
            footsteps.outputAudioMixerGroup = AudioManager.Instance.gruppoSfx;

        // No spawner linked in the Inspector: create one, so the game works anyway.
        if (elfSpawner == null)
        {
            Debug.LogWarning("Santa has no Elf Spawner in the Inspector: a new one is created.");
            elfSpawner = new GameObject("ElfSpawner").AddComponent<ElfSpawner>();
            elfSpawner.grid = grid;
        }

        // No room lights linked in the Inspector: create them.
        if (roomLights == null)
        {
            roomLights = new GameObject("RoomLights").AddComponent<RoomLights>();
            roomLights.grid = grid;
            roomLights.santa = this;
            roomLights.timer = timer;
        }

        // Hide the elves, then start the game with the number of elves really created.
        elfSpawner.SpawnElves();
        foreach (Elf elf in elfSpawner.elves)
        {
            HidingPlace place = elf.hidingPlace;
            if (elfSoundsByFurniture != null && place.id < elfSoundsByFurniture.Length)
                place.foundSound = elfSoundsByFurniture[place.id];

            if (place.foundSound == null)
            {
                Debug.LogWarning($"Doppiaggio mancante per il mobile {place.id}. Uso quello generico.");
                place.foundSound = elfFoundSound;
            }

            if (place.foundSound != null) place.foundSound.LoadAudioData();
        }

        HouseGame.StartGame(elfSpawner.elves.Count);
        Debug.Log("Elves hidden in the house: " + HouseGame.elvesTotal);
    }

    public void SetTree(bool active)
    {
        if (isTree == active) return;

        isTree = active;
        if (active)
        {
            previousSprite = spriteRenderer.sprite;
            spriteRenderer.sprite = treeSprite;
            if (AudioManager.Instance != null)
                AudioManager.Instance.PlaySfx(transformationSound);
        }
        else
        {
            spriteRenderer.sprite = previousSprite;
        }
    }

    void Update()
    {
        if (Time.timeScale == 0f || isTree) return;
        if (timer != null && !timer.IsRunning) return;

        if (isMoving)
        {
            WalkToTarget();
        }
        else
        {
            ReadKeys();
        }
    }

    void LateUpdate()
    {
        // Keep the loop playing between consecutive cells.
        bool walking = isMoving || transform.position != previousPosition;
        previousPosition = transform.position;
        if (isTree || Time.timeScale == 0f || (timer != null && !timer.IsRunning))
            walking = false;

        if (walking && !footsteps.isPlaying && footstepLoop != null)
            footsteps.Play();
        else if (!walking && footsteps.isPlaying)
            footsteps.Stop();
    }

    // Slides Santa towards the centre of the target cell.
    void WalkToTarget()
    {
        float step = cellsPerSecond * grid.cellSize * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

        if (transform.position == targetPosition)
        {
            isMoving = false;
        }
    }

    // Interacts with the cell in front of Santa. Nothing happens by walking: E is always needed.
    void Interact()
    {
        // A wall in between: Santa cannot reach the cell.
        if (grid.HasWall(cellX, cellY, facingX, facingY))
        {
            return;
        }

        int frontX = cellX + facingX;
        int frontY = cellY + facingY;
        char cell = grid.GetCell(frontX, frontY);

        if (cell == 'C')
        {
            if (timer == null) return;

            // Santa can leave only after he found all the elves and delivered the present.
            if (!HouseGame.HasWin())
            {
                Debug.Log("Santa cannot leave yet: find all the elves and deliver the present.");
                PlayRefusedSound();
                return;
            }

            HouseGame.exitedThroughChimney = true;
            timer.EndTimer();
        }
        else if (cell == 'H' || cell == 'M')
        {
            // Furniture: if an elf is hidden there, it jumps out.
            Elf elf = elfSpawner.GetElfAt(frontX, frontY);
            if (elf != null)
            {
                bool lastElf = HouseGame.elvesFound + 1 == HouseGame.elvesTotal;
                AudioClip sound = elf.hidingPlace.foundSound;
                elf.JumpOut(lastElf ? giftElfSprite : elfSprite, sound);

                Debug.Log($"Mobile {elf.hidingPlace.id} | {sound?.name} | Elfi {HouseGame.elvesFound}/{HouseGame.elvesTotal}");

                if (HouseGame.elvesFound == HouseGame.elvesTotal)
                {
                    Debug.Log("All the elves found!");
                }
            }
            else
            {
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlaySfx(elfNotFoundSound);
            }
        }
        else if (cell == 'P')
        {
            // The present goes under the tree only after all the elves are found.
            if (!HouseGame.AllElvesFound())
            {
                Debug.Log($"Find all the elves first: {HouseGame.elvesFound}/{HouseGame.elvesTotal}");
                PlayRefusedSound();
                return;
            }

            HouseGame.presentDelivered = true;
            Debug.Log("Present delivered!");
        }
        else if (cell == 'L' || cell == 'S')
        {
            if (cell == 'L')
            {
                HouseGame.AddPoints(10);
                if (timer != null) timer.AddTime(milkBonusSeconds);
                if (AudioManager.Instance != null)
                    AudioManager.Instance.PlaySfx(pointSound);
            }
            grid.SetCell(frontX, frontY, '.');
            RemoveMarker(frontX, frontY);
        }
    }

    // The sound for an action that Santa cannot do yet.
    void PlayRefusedSound()
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.PlaySfx(elfNotFoundSound);
    }

    // Removes the collected item.
    void RemoveMarker(int x, int y)
    {
        GameObject marker = GameObject.Find("Marker " + x + "," + y);
        if (marker != null)
        {
            Destroy(marker);
        }
    }

    // Looks at the keyboard and starts a move of one cell.
    void ReadKeys()
    {
        Keyboard keyboard = Keyboard.current;
        if (keyboard == null)
        {
            return;
        }

        if (keyboard.eKey.wasPressedThisFrame)
        {
            Interact();
            return;
        }

        int stepX = 0;
        int stepY = 0;

        if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed)
        {
            stepY = 1;
        }
        else if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed)
        {
            stepY = -1;
        }
        else if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed)
        {
            stepX = -1;
        }
        else if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed)
        {
            stepX = 1;
        }

        if (stepX != 0 || stepY != 0)
        {
            TryMove(stepX, stepY);
        }
    }

    // Moves to the next cell only if it is free. Returns true if Santa moved.
    public bool TryMove(int stepX, int stepY)
    {
        int newX = cellX + stepX;
        int newY = cellY + stepY;

        // Santa turns even if he cannot move: this is how he looks at a piece of furniture.
        facingX = stepX;
        facingY = stepY;

        if (stepX < 0 && left != null) spriteRenderer.sprite = left;
        if (stepX > 0 && right != null) spriteRenderer.sprite = right;
        if (stepY > 0 && back != null) spriteRenderer.sprite = back;
        if (stepY < 0 && front != null) spriteRenderer.sprite = front;

        if (!grid.CanMove(cellX, cellY, stepX, stepY))
        {
            return false;
        }

        cellX = newX;
        cellY = newY;
        targetPosition = grid.CellToWorld(cellX, cellY);
        isMoving = true;
        return true;
    }
}
