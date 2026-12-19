using UnityEngine;
using UnityEngine.InputSystem;

// Moves Santa one cell at a time with WASD or the arrow keys.
// Santa starts on the chimney cell (the letter C in the level file).
// With E he interacts with what is in front of him: furniture with an elf, the present place, the bonus time.
// With E on the chimney he leaves the house: if he has done everything, the win scene opens.
public class SantaMovement : MonoBehaviour
{
    public HouseGrid grid;
    public ElfSpawner elfSpawner;
    public float cellsPerSecond = 6f;

    // The scene to open when Santa wins.
    public string winScene = "End";

    [Header("Santa Sprites")]
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite back;
    [SerializeField] private Sprite left;
    [SerializeField] private Sprite right;

    private SpriteRenderer spriteRenderer;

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

        // No spawner linked in the Inspector: create one, so the game works anyway.
        if (elfSpawner == null)
        {
            Debug.LogWarning("Santa has no Elf Spawner in the Inspector: a new one is created.");
            elfSpawner = new GameObject("ElfSpawner").AddComponent<ElfSpawner>();
            elfSpawner.grid = grid;
        }

        // Hide the elves, then start the game with the number of elves really created.
        elfSpawner.SpawnElves();
        HouseGame.StartGame(elfSpawner.elves.Count);
        Debug.Log("Elves hidden in the house: " + HouseGame.elvesTotal);
    }

    void Update()
    {
        if (Time.timeScale == 0f) return;

        if (isMoving)
        {
            WalkToTarget();
        }
        else
        {
            ReadKeys();
        }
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
        // On the chimney: Santa tries to leave the house.
        if (grid.GetCell(cellX, cellY) == 'C')
        {
            TryToLeave();
            return;
        }

        // A wall in between: Santa cannot reach the cell.
        if (grid.HasWall(cellX, cellY, facingX, facingY))
        {
            return;
        }

        int frontX = cellX + facingX;
        int frontY = cellY + facingY;
        char cell = grid.GetCell(frontX, frontY);

        if (cell == 'H' || cell == 'M')
        {
            // Furniture: if an elf is hidden there, it jumps out.
            Elf elf = elfSpawner.GetElfAt(frontX, frontY);
            if (elf != null)
            {
                elf.JumpOut();
                Debug.Log("There is an elf here! Elves found: " + HouseGame.elvesFound + " of " + HouseGame.elvesTotal);

                if (HouseGame.elvesFound == HouseGame.elvesTotal)
                {
                    Debug.Log("All the elves found!");
                }
            }
            else
            {
                Debug.Log("No elf here.");
            }
        }
        else if (cell == 'P')
        {
            HouseGame.presentDelivered = true;
            Debug.Log("Present delivered!");
        }
        else if (cell == 'L' || cell == 'S')
        {
            // Bonus time: Santa takes it and the cell becomes normal floor.
            // TODO: add the bonus time to the timer.
            grid.SetCell(frontX, frontY, '.');
            RemoveMarker(frontX, frontY);
        }
    }

    // Santa is on the chimney and presses E: he leaves only if he has done everything.
    void TryToLeave()
    {
        if (HouseGame.HasWin())
        {
            Debug.Log("Everything done: you win!");
            SceneFlow.LoadScene(winScene);
            return;
        }

        Debug.Log("You cannot leave yet.");
        if (HouseGame.elvesFound < HouseGame.elvesTotal)
        {
            Debug.Log("Elves found: " + HouseGame.elvesFound + " of " + HouseGame.elvesTotal);
        }
        if (!HouseGame.presentDelivered)
        {
            Debug.Log("The present is not delivered.");
        }
    }

    // Removes the placeholder cube of a cell, if there is one.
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
