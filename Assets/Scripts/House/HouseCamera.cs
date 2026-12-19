using UnityEngine;

// A camera that does not move: it looks at the house from above and shows the whole map.
// At the start it puts itself at the right distance, so any size of house fits on the screen.
public class HouseCamera : MonoBehaviour
{
    public HouseGrid grid;

    // How much the camera looks down: 90 = straight down, 45 = diagonal.
    public float angle = 55f;

    // Empty space around the house: 1 = no space, 1.2 = a bit of space.
    public float margin = 1.2f;

    void Start()
    {
        Camera houseCamera = GetComponent<Camera>();

        // The size of the house in the world.
        float houseWidth = grid.width * grid.cellSize;
        float houseDepth = grid.height * grid.cellSize;

        // The centre of the house, on the floor.
        Vector3 centre = grid.transform.position + new Vector3(houseWidth / 2f, 0f, houseDepth / 2f);

        // The screen is wider than tall, so the width of the house counts less.
        // "aspect" is the width of the screen divided by its height.
        float halfSize = Mathf.Max(houseDepth / 2f, houseWidth / 2f / houseCamera.aspect);

        // How far the camera must be to see "halfSize" above and below the centre.
        float halfViewAngle = houseCamera.fieldOfView / 2f * Mathf.Deg2Rad;
        float distance = halfSize / Mathf.Tan(halfViewAngle) * margin;

        // Look down with the chosen angle, then step back from the centre.
        transform.rotation = Quaternion.Euler(angle, 0f, 0f);
        transform.position = centre - transform.forward * distance;
    }
}
