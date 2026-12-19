using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Image))]
public class ElfBar : MonoBehaviour
{
    private Image bar;

    void Awake()
    {
        bar = GetComponent<Image>();
    }

    void LateUpdate()
    {
        bar.fillAmount = HouseGame.elvesFound * 0.25f;
    }
}
