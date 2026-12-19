using UnityEngine;

// A camera that does not move: it looks at the house from above and shows the whole map.
// At the start it puts itself at the right place, so any size of house fills the screen:
// the house touches the top and the bottom of the screen, or the left and the right if it is very wide.
public class HouseCamera : MonoBehaviour
{
    public HouseGrid grid;

    // How much the camera looks down: 90 = straight down, 45 = diagonal.
    public float angle = 35f;

    // Empty space around the house: 1 = no space, 1.2 = a bit of space.
    public float margin = 1f;

    // How tall the walls are: the top of the walls must fit on the screen too.
    public float wallHeight = 0.6f;

    void Start()
    {
        Camera houseCamera = GetComponent<Camera>();

        // Look down with the chosen angle.
        transform.rotation = Quaternion.Euler(angle, 0f, 0f);

        // How much the camera sees above and to the side, for each unit of distance in front of it.
        // "aspect" is the width of the screen divided by its height.
        float viewUp = Mathf.Tan(houseCamera.fieldOfView / 2f * Mathf.Deg2Rad) / margin;
        float viewSide = viewUp * houseCamera.aspect;

        // The size of the house in the world.
        float houseWidth = grid.width * grid.cellSize;
        float houseDepth = grid.height * grid.cellSize;

        // Look at the 8 corners of the box around the house, as the camera sees them:
        // x = to the right, y = up, z = in front of the camera.
        // Each corner says how far up, down, left and right the camera must see.
        float top = float.MinValue, bottom = float.MaxValue;
        float left = float.MinValue, right = float.MaxValue;
        Quaternion toCamera = Quaternion.Inverse(transform.rotation);

        for (int i = 0; i < 8; i++)
        {
            Vector3 corner = grid.transform.position + new Vector3(
                (i & 1) == 0 ? 0f : houseWidth,
                (i & 2) == 0 ? 0f : wallHeight,
                (i & 4) == 0 ? 0f : houseDepth);
            Vector3 seen = toCamera * corner;

            top = Mathf.Max(top, seen.y - seen.z * viewUp);
            bottom = Mathf.Min(bottom, seen.y + seen.z * viewUp);
            left = Mathf.Max(left, seen.x - seen.z * viewSide);
            right = Mathf.Min(right, seen.x + seen.z * viewSide);
        }

        // The place where the house touches exactly the top and the bottom of the screen,
        // and the place where it touches the left and the right. The camera takes the one further back.
        float forwardForHeight = (bottom - top) / (2f * viewUp);
        float forwardForWidth = (right - left) / (2f * viewSide);

        Vector3 place = new Vector3(
            (left + right) / 2f,
            (top + bottom) / 2f,
            Mathf.Min(forwardForHeight, forwardForWidth));

        transform.position = transform.rotation * place;
    }
}
