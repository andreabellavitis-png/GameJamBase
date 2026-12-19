using UnityEngine;

// Turns a 2D sprite towards the camera, so a flat character looks right in a 3D house.
// The sprite stays upright (like a paper figure standing on a table): it only turns left and right.
// Put the pivot of the sprite at the feet (Bottom Center) so it stands on the floor.
public class SpriteBillboard : MonoBehaviour
{
    void LateUpdate()
    {
        Camera viewer = Camera.main;
        if (viewer == null)
        {
            return;
        }

        // The direction the camera looks at, without the up/down part.
        Vector3 direction = viewer.transform.forward;
        direction.y = 0f;

        // Camera looking straight down: there is no direction left, keep the old rotation.
        if (direction.sqrMagnitude < 0.0001f)
        {
            return;
        }

        transform.rotation = Quaternion.LookRotation(direction);
    }
}
