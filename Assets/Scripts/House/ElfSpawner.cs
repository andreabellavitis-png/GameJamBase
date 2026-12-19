using System.Collections.Generic;
using UnityEngine;

// Creates the elves of the level and hides them in the furniture.
//
// PLACEHOLDER: the methods are empty, they are still to be written.
public class ElfSpawner : MonoBehaviour
{
    public HouseGrid grid;

    // The prefab of the elf: it must have the Elf component.
    public Elf elfPrefab;

    // How many elves to hide in the level.
    public int numberOfElves = 3;

    // All the furniture where an elf can hide.
    public List<HidingPlace> hidingPlaces = new List<HidingPlace>();

    // All the elves created so far.
    public List<Elf> elves = new List<Elf>();

    void Start()
    {
        FindHidingPlaces();
        SpawnElves();
    }

    // Reads the grid and fills "hidingPlaces".
    // H cells that touch each other, with no wall between them, are the same furniture.
    public void FindHidingPlaces()
    {
        // TODO
    }

    // Chooses at random where the elves hide and creates them.
    public void SpawnElves()
    {
        // TODO
    }

    // Creates one elf hidden in the furniture. Returns the new elf.
    public Elf SpawnElf(HidingPlace place)
    {
        // TODO
        return null;
    }

    // The elf still hidden in the furniture that uses the cell. Returns null if there is none.
    public Elf GetElfAt(int x, int y)
    {
        // TODO
        return null;
    }
} 

