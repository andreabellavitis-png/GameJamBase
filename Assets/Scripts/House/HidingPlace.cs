using System.Collections.Generic;
using UnityEngine;

// One piece of furniture where an elf can hide.
// It can be bigger than one cell: it is made of all the H cells that touch each other
// (with no wall between them).
public class HidingPlace
{
    // The number of the furniture: 0, 1, 2... in the order the ElfSpawner finds them in the level file.
    // It changes if the H furniture of the level file changes.
    public int id;
    public AudioClip foundSound;

    // All the cells of the furniture.
    public List<Vector2Int> cells = new List<Vector2Int>();

    // The world position of the middle of the furniture, on the floor.
    public Vector3 centre;

    // True if the cell is part of this furniture.
    public bool Contains(int x, int y)
    {
        return cells.Contains(new Vector2Int(x, y));
    }
}
