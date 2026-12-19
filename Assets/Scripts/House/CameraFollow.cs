using UnityEngine;

// Keeps the camera above and behind the target, always at the same distance and angle.
// Change "offset" to zoom in or out: a bigger offset shows more of the house.
public class CameraFollow : MonoBehaviour
{
    public Transform target;
    public Vector3 offset = new Vector3(0f, 8f, -6f);

    // LateUpdate runs after every Update, so Santa has already moved this frame.
    void LateUpdate()
    {
        if (target == null)
        {
            return;
        }

        transform.position = target.position + offset;
        transform.LookAt(target.position);
    }
}
