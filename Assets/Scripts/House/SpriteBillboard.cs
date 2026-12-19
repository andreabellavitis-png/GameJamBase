using UnityEngine;

public class SpriteBillboard : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float tilt = 1f;
    [SerializeField, Min(0f)] private float clearance;
    private Vector3 originalScale;

    void Awake()
    {
        originalScale = transform.localScale;
    }

    void LateUpdate()
    {
        Camera viewer = Camera.main;
        if (viewer == null) return;

        // 0 = verticale, 1 = allineato alla camera.
        Quaternion upright = Quaternion.Euler(0f, viewer.transform.eulerAngles.y, 0f);
        transform.rotation = Quaternion.Slerp(upright, viewer.transform.rotation, tilt);

        if (clearance <= 0f || transform.parent == null) return;

        // Alza lo sprite sopra i muri mantenendo i piedi sulla stessa casella a schermo.
        Vector3 feet = transform.parent.position;
        Vector3 toCamera = viewer.transform.position - feet;
        if (toCamera.y <= clearance) return;

        float fraction = clearance / toCamera.y;
        transform.position = feet + toCamera * fraction;
        transform.localScale = originalScale * (1f - fraction);
    }
}
