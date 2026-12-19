using UnityEngine;

// The grid of the house. It is read from a text file that looks like a drawing:
//
//   +-+-+-+
//   |C . .|
//   + + +-+
//   |. M .|
//   +-+-+-+
//
// The letters are the cells:
//   .  floor
//   M  furniture: Santa can interact with it          (blocked)
//   H  furniture where an elf can hide (hiding place)  (blocked)
//   X  outside the house, nothing there                (blocked)
//   T  object Santa can walk on, like a carpet
//   C , where Santa starts
//   P  place where the present is delivered            (blocked)
//   L  milk and cookies (bonus time)                   (blocked until Santa takes it)
//   S  cigarettes       (bonus time)                   (blocked until Santa takes it)
//
// Santa never walks on H, P, L, S: he stands next to them, looks at them and presses E.
// The elves are not in the file: the ElfSpawner hides them in random H furniture.
//
// The signs between two letters are the edges of the cells:
//   | or -   a wall: Santa cannot pass
//   space    nothing: Santa can pass
//   :        a door: Santa can pass, but the two cells are in different rooms
//   +        a corner of the grid, it only keeps the drawing tidy
//
// Cell (0, 0) is the bottom-left letter of the file.
// Cell (x, y) sits in the world at X = x and Z = y (Y is the height, always 0).
public class HouseGrid : MonoBehaviour
{
    public TextAsset levelFile;
    public float cellSize = 1f;

    // The size of the house in cells.
    public int width;
    public int height;

    // All the characters of the file. map[0, 0] is the bottom-left character.
    // The letter of cell (x, y) is at map[2 * x + 1, 2 * y + 1].
    // The characters around it are its four edges.
    char[,] map;
    int mapWidth;
    int mapHeight;

    void Awake()
    {
        ReadLevel();
    }

    // Reads the text file and fills the "map" array.
    public void ReadLevel()
    {
        // Windows files end the lines with "\r\n": remove the "\r" so only "\n" is left.
        string text = levelFile.text.Replace("\r", "");
        string[] lines = text.Trim('\n').Split('\n');

        mapHeight = lines.Length;
        mapWidth = lines[0].Length;
        map = new char[mapWidth, mapHeight];

        // Every cell uses two characters (the letter and one edge), plus one last edge.
        width = (mapWidth - 1) / 2;
        height = (mapHeight - 1) / 2;

        for (int row = 0; row < mapHeight; row++)
        {
            // The first line of the file is the top of the map, so we read it upside down.
            string line = lines[mapHeight - 1 - row];

            for (int column = 0; column < mapWidth; column++)
            {
                if (column < line.Length)
                {
                    map[column, row] = line[column];
                }
                else
                {
                    // The line is too short: the missing characters count as empty.
                    map[column, row] = ' ';
                }
            }
        }
    }

    // True if the cell is inside the map.
    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    // The letter of a cell. Cells outside the map count as furniture (blocked).
    public char GetCell(int x, int y)
    {
        if (!IsInside(x, y))
        {
            return 'M';
        }
        return map[2 * x + 1, 2 * y + 1];
    }

    // Changes the letter of a cell, for example to remove an elf that was found.
    public void SetCell(int x, int y, char letter)
    {
        if (IsInside(x, y))
        {
            map[2 * x + 1, 2 * y + 1] = letter;
        }
    }

    // How many cells have the given letter.
    public int CountCells(char letter)
    {
        int count = 0;
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (GetCell(x, y) == letter)
                {
                    count++;
                }
            }
        }
        return count;
    }

    // True if Santa can stand on the cell.
    public bool IsWalkable(int x, int y)
    {
        if (!IsInside(x, y))
        {
            return false;
        }

        char cell = GetCell(x, y);

        // Santa cannot walk on furniture, outside the house, or on the things he interacts with.
        return cell != 'M' && cell != 'H' && cell != 'C' && cell != 'X' && cell != 'P' && cell != 'L' && cell != 'S';
    }

    // True if the cell is a piece of furniture where an elf can hide.
    public bool IsHidingPlace(int x, int y)
    {
        return IsInside(x, y) && GetCell(x, y) == 'H';
    }

    // True if there is a wall on one edge of the cell.
    // The step says which edge: (1, 0) right, (-1, 0) left, (0, 1) up, (0, -1) down.
    public bool HasWall(int x, int y, int stepX, int stepY)
    {
        if (!IsInside(x, y))
        {
            return false;
        }

        char edge = map[2 * x + 1 + stepX, 2 * y + 1 + stepY];
        return edge != ' ' && edge != ':';
    }

    // True if there is a door on the edge of the cell, in the direction of the step.
    public bool HasDoor(int x, int y, int stepX, int stepY)
    {
        if (!IsInside(x, y))
        {
            return false;
        }
        return map[2 * x + 1 + stepX, 2 * y + 1 + stepY] == ':';
    }

    // True if the next cell in the direction of the step is in the same room:
    // there is no wall and no door between the two cells.
    public bool IsSameRoom(int x, int y, int stepX, int stepY)
    {
        if (!IsInside(x, y) || !IsInside(x + stepX, y + stepY))
        {
            return false;
        }
        return map[2 * x + 1 + stepX, 2 * y + 1 + stepY] == ' ';
    }

    // True if Santa can go from the cell to the next one in the direction of the step:
    // there must be no wall between the two cells and the next cell must be free.
    public bool CanMove(int x, int y, int stepX, int stepY)
    {
        if (HasWall(x, y, stepX, stepY))
        {
            return false;
        }
        return IsWalkable(x + stepX, y + stepY);
    }

    // The world position of the centre of a cell, on the floor.
    public Vector3 CellToWorld(int x, int y)
    {
        float worldX = (x + 0.5f) * cellSize;
        float worldZ = (y + 0.5f) * cellSize;
        return transform.position + new Vector3(worldX, 0f, worldZ);
    }

    // Looks for the first cell with the given letter. Returns (-1, -1) if there is none.
    public Vector2Int FindCell(char letter)
    {
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width; x++)
            {
                if (GetCell(x, y) == letter)
                {
                    return new Vector2Int(x, y);
                }
            }
        }
        return new Vector2Int(-1, -1);
    }
}
