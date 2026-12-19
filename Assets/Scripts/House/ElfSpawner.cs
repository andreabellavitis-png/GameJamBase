using System.Collections.Generic;
using UnityEngine;

// Creates the elves of the level and hides them in random pieces of furniture.
// SantaMovement calls SpawnElves() when the level starts.
public class ElfSpawner : MonoBehaviour
{
    public HouseGrid grid;

    // The prefab of the elf: it must have the Elf component.
    public Elf elfPrefab;

    // How many elves to hide in the level.
    public int numberOfElves = 4;

    // All the furniture where an elf can hide.
    public List<HidingPlace> hidingPlaces = new List<HidingPlace>();

    // All the elves created.
    public List<Elf> elves = new List<Elf>();

    // Hides the elves in random furniture: never two elves in the same one.
    public void SpawnElves()
    {
        FindHidingPlaces();
        Debug.Log("Furniture where an elf can hide: " + hidingPlaces.Count);

        // The furniture still without an elf.
        List<HidingPlace> free = new List<HidingPlace>(hidingPlaces);

        while (elves.Count < numberOfElves && free.Count > 0)
        {
            int index = Random.Range(0, free.Count);

            Elf elf;
            if (elfPrefab != null)
            {
                elf = Instantiate(elfPrefab, transform);
            }
            else
            {
                // No prefab yet: a small green cube is the elf.
                GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                cube.transform.SetParent(transform);
                cube.transform.localScale = Vector3.one * 0.4f;
                cube.GetComponent<Renderer>().material.color = Color.green;
                elf = cube.AddComponent<Elf>();
            }

            elf.HideIn(free[index]);
            elves.Add(elf);
            Debug.Log("Elf hidden in the furniture at cell " + free[index].cells[0]);

            free.RemoveAt(index);
        }

        if (elves.Count < numberOfElves)
        {
            Debug.LogWarning("Only " + elves.Count + " elves of " + numberOfElves + ": not enough H furniture in the level file.");
        }
    }

    // The elf still hidden in the furniture that uses the cell. Returns null if there is none.
    // Any cell of the furniture is fine.
    public Elf GetElfAt(int x, int y)
    {
        foreach (Elf elf in elves)
        {
            if (!elf.isFound && elf.hidingPlace.Contains(x, y))
            {
                return elf;
            }
        }
        return null;
    }

    // Reads the grid and fills "hidingPlaces".
    // H cells that touch each other, with no wall between them, are the same furniture.
    void FindHidingPlaces()
    {
        hidingPlaces.Clear();

        for (int y = 0; y < grid.height; y++)
        {
            for (int x = 0; x < grid.width; x++)
            {
                if (grid.IsHidingPlace(x, y) && !IsInAPlace(x, y))
                {
                    HidingPlace place = new HidingPlace();
                    AddCell(place, x, y);

                    // The centre is the average of the centres of the cells.
                    foreach (Vector2Int cell in place.cells)
                    {
                        place.centre += grid.CellToWorld(cell.x, cell.y) / place.cells.Count;
                    }
                    hidingPlaces.Add(place);
                }
            }
        }
    }

    // True if the cell is already part of a piece of furniture.
    bool IsInAPlace(int x, int y)
    {
        foreach (HidingPlace place in hidingPlaces)
        {
            if (place.Contains(x, y))
            {
                return true;
            }
        }
        return false;
    }

    // Adds the cell to the furniture, then does the same with the four cells around it.
    void AddCell(HidingPlace place, int x, int y)
    {
        if (!grid.IsHidingPlace(x, y) || place.Contains(x, y))
        {
            return;
        }
        place.cells.Add(new Vector2Int(x, y));

        // A wall divides two different pieces of furniture.
        if (!grid.HasWall(x, y, 1, 0)) AddCell(place, x + 1, y);
        if (!grid.HasWall(x, y, -1, 0)) AddCell(place, x - 1, y);
        if (!grid.HasWall(x, y, 0, 1)) AddCell(place, x, y + 1);
        if (!grid.HasWall(x, y, 0, -1)) AddCell(place, x, y - 1);
    }
}
