using System.Collections;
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
    public void JumpOut(Sprite sprite, AudioClip sound)
    {
        if (isFound) return;

        isFound = true;
        HouseGame.elvesFound++;
        HouseGame.AddPoints(20);
        transform.position += Vector3.up * 1.5f;
        SpriteRenderer picture = GetComponentInChildren<SpriteRenderer>();
        if (picture != null) picture.sprite = sprite;
        SetVisible(true);
        StartCoroutine(PlayAndHide(sound));
    }

    IEnumerator PlayAndHide(AudioClip sound)
    {
        if (sound != null)
        {
            AudioSource source = gameObject.AddComponent<AudioSource>();
            if (AudioManager.Instance != null)
                source.outputAudioMixerGroup = AudioManager.Instance.gruppoSfx;

            source.clip = sound;
            source.Play();
            while (source.isPlaying) yield return null;
        }
        else
        {
            yield return new WaitForSecondsRealtime(1f);
        }

        SetVisible(false);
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
