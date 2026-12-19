using UnityEngine;
using UnityEngine.InputSystem;

// Moves Santa one cell at a time with WASD or the arrow keys.
// Santa starts on the chimney cell (the letter C in the level file).
public class SantaMovement : MonoBehaviour
{
    public HouseGrid grid;
    public float cellsPerSecond = 6f;

    [Header("Santa Sprites")]
    [SerializeField] private Sprite front;
    [SerializeField] private Sprite back;
    [SerializeField] private Sprite left;
    [SerializeField] private Sprite right;

    private SpriteRenderer spriteRenderer;

    // The cell Santa is on (or is walking to).
    public int cellX;
    public int cellY;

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

        HouseGame.StartGame(grid.CountCells('E'));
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
            CheckCell();
        }
    }

    // Called when Santa arrives on a cell: looks at what is there.
    void CheckCell()
    {
        char cell = grid.GetCell(cellX, cellY);

        if (cell == 'E')
        {
            // Found an elf: count it and turn the cell into normal floor.
            HouseGame.elvesFound++;
            grid.SetCell(cellX, cellY, '.');
            RemoveMarker();
        }
        else if (cell == 'P')
        {
            HouseGame.presentDelivered = true;
        }
    }

    // Removes the placeholder cube of the cell Santa is on, if there is one.
    void RemoveMarker()
    {
        GameObject marker = GameObject.Find("Marker " + cellX + "," + cellY);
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

        if (!grid.CanMove(cellX, cellY, stepX, stepY))
        {
            return false;
        }

        if (stepX < 0 && left != null) spriteRenderer.sprite = left;
        if (stepX > 0 && right != null) spriteRenderer.sprite = right;
        if (stepY > 0 && back != null) spriteRenderer.sprite = back;
        if (stepY < 0 && front != null) spriteRenderer.sprite = front;

        cellX = newX;
        cellY = newY;
        targetPosition = grid.CellToWorld(cellX, cellY);
        isMoving = true;
        return true;
    }
}
