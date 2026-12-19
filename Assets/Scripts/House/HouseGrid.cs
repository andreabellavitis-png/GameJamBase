using UnityEngine;

// The grid of the house. It is read from a text file: one letter = one cell.
//
//   #  wall                    (blocked)
//   M  furniture               (blocked)
//   .  floor
//   C  chimney, where Santa starts
//   E  elf
//   P  place where the present is delivered
//   L  milk and cookies
//
// Cell (0, 0) is the bottom-left letter of the file.
// Cell (x, y) sits in the world at X = x and Z = y (Y is the height, always 0).
public class HouseGrid : MonoBehaviour
{
    public TextAsset levelFile;
    public float cellSize = 1f;

    public int width;
    public int height;

    char[,] cells;

    void Awake()
    {
        ReadLevel();
    }

    // Reads the text file and fills the "cells" array.
    public void ReadLevel()
    {
        // Windows files end the lines with "\r\n": remove the "\r" so only "\n" is left.
        string text = levelFile.text.Replace("\r", "");
        string[] lines = text.Trim().Split('\n');
        // The first line of the filter
        height = lines.Length;
        width = lines[0].Length;
        cells = new char[width, height];

        for (int y = 0; y < height; y++)
        {
            // The first line of the file is the top of the map, so we read it upside down.
            string line = lines[height - 1 - y];

            for (int x = 0; x < width; x++)
            {
                if (x < line.Length)
                {
                    cells[x, y] = line[x];
                }
                else
                {
                    // The line is too short: fill the missing cells with walls.
                    cells[x, y] = '#';
                }
            }
        }
    }

    // True if the cell is inside the map.
    public bool IsInside(int x, int y)
    {
        return x >= 0 && x < width && y >= 0 && y < height;
    }

    // The letter of a cell. Cells outside the map count as walls.
    public char GetCell(int x, int y)
    {
        if (!IsInside(x, y))
        {
            return '#';
        }
        return cells[x, y];
    }

    // Changes the letter of a cell, for example to remove an elf that was found.
    public void SetCell(int x, int y, char letter)
    {
        if (IsInside(x, y))
        {
            cells[x, y] = letter;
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
                if (cells[x, y] == letter)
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
        char cell = GetCell(x, y);
        return cell != '#' && cell != 'M';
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
                if (cells[x, y] == letter)
                {
                    return new Vector2Int(x, y);
                }
            }
        }
        return new Vector2Int(-1, -1);
    }
}
