using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorController : MonoBehaviour
{
    [Header("Door Components")]
    public SpriteRenderer doorRenderer;
    public BoxCollider2D blockingCollider;
    public GameObject worldPrompt;

    [Header("Door Animation")]
    public Sprite[] openingFrames;
    public float frameDuration = 0.12f;

    public bool IsOpen { get; private set; }
    public bool IsOpening { get; private set; }

    void Start()
    {
        IsOpen = false;
        IsOpening = false;

        // Start with the door closed
        if (openingFrames.Length > 0)
            doorRenderer.sprite = openingFrames[0];

        blockingCollider.enabled = true;

        // Hide the prompt initially
        worldPrompt.SetActive(false);
    }

    public void OpenDoor()
    {
        if (IsOpen || IsOpening)
            return;

        StartCoroutine(OpeningAnimation());
    }

    IEnumerator OpeningAnimation()
    {
        IsOpening = true;

        worldPrompt.SetActive(false);

        // Play the door opening frames
        foreach (Sprite frame in openingFrames)
        {
            doorRenderer.sprite = frame;

            yield return new WaitForSeconds(frameDuration);
        }

        // Allow Henry to walk through
        blockingCollider.enabled = false;

        IsOpen = true;
        IsOpening = false;
    }
}
