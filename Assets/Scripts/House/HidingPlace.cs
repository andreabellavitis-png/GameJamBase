using System.Collections.Generic;
using UnityEngine;

// One piece of furniture where an elf can hide.
// It can be bigger than one cell: it is made of all the H cells that touch each other
// (with no wall between them).
//
// PLACEHOLDER: the methods are empty, they are still to be written.
public class HidingPlace
{
    // All the cells of the furniture.
    public List<Vector2Int> cells = new List<Vector2Int>();

    // The world position of the middle of the furniture, on the floor.
    public Vector3 centre;

    // True if the cell is part of this furniture.
    public bool Contains(int x, int y)
    {
        // TODO
        return false;
    }
}
