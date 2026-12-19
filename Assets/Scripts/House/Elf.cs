using UnityEngine;

// One elf hidden in the house.
// The elf hides inside a piece of furniture (a HidingPlace: one or more H cells of the level file).
// It is invisible until Santa interacts with that furniture: then it jumps out.
//
// PLACEHOLDER: the methods are empty, they are still to be written.
public class Elf : MonoBehaviour
{
    // The furniture where the elf is hidden.
    public HidingPlace hidingPlace;

    // True after Santa has found the elf.
    public bool isFound;

    // Hides the elf in a piece of furniture: its transform goes to the middle of it, on the floor.
    public void HideIn(HidingPlace place)
    {
        // TODO
    }

    // True if the elf is still hidden in the furniture that uses the given cell.
    // Any cell of the furniture is fine, not only the middle one.
    public bool IsHiddenAt(int x, int y)
    {
        // TODO
        return false;
    }

    // Call it when Santa interacts with the furniture where the elf is hidden.
    public void JumpOut()
    {
        // TODO
    }
}
