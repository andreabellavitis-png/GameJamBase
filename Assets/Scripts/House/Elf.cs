using UnityEngine;

// One elf hidden in a piece of furniture (a HidingPlace).
// It is invisible until Santa interacts with any cell of that furniture: then it jumps out.
public class Elf : MonoBehaviour
{
    // The furniture where the elf is hidden.
    public HidingPlace hidingPlace;

    // True after Santa has found the elf.
    public bool isFound;

    // Hides the elf in the middle of a piece of furniture.
    public void HideIn(HidingPlace place)
    {
        hidingPlace = place;
        transform.position = place.centre;
        isFound = false;
        SetVisible(false);
    }

    // Call it when Santa interacts with the furniture where the elf is hidden.
    public void JumpOut()
    {
        isFound = true;
        transform.position += Vector3.up; // above the furniture, so it can be seen
        SetVisible(true);
        HouseGame.elvesFound++;
    }

    // Shows or hides the picture of the elf.
    void SetVisible(bool visible)
    {
        foreach (Renderer elfRenderer in GetComponentsInChildren<Renderer>())
        {
            elfRenderer.enabled = visible;
        }
    }
}
