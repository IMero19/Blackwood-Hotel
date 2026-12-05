using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
public class Level1OpeningCutscene : MonoBehaviour
{
    [Header("Henry")]
    public Rigidbody2D henryRigidbody;
    public MonoBehaviour henryMovementScript;
    public Animator henryAnimator;

    [Header("Automatic Movement")]
    public float walkSpeed = 1.6f;

    // Henry walks upward from the main entrance.
    public bool walkTowardPositiveY = true;

    // Distances are measured from Henry's starting position.
    public float lobbyWalkDistance = 2.2f;
    public float doorCheckDistance = 1.4f;
    public float gameplayStartDistance = 1.7f;

    [Header("Main Entrance")]
    public Animator entranceDoorAnimator;
    public Collider2D entranceDoorCollider;

    [Header("Canvas UI")]
    public GameObject cutsceneUI;
    public Image blackOverlay;
    public Image flickerOverlay;
    public TMP_Text captionText;
    public TMP_Text gameTitle;
    public GameObject skipButton;

    [Header("Sound Effects")]
    public AudioSource audioSource;
    public AudioClip doorSlamSound;
    public AudioClip lockedDoorSound;
    public AudioClip clockSound;

    [Header("Controls")]
    public KeyCode skipKey = KeyCode.Escape;

    private bool isPlaying = false;
    private bool doorClosed = false;
    private bool movementWasEnabled;

    private RigidbodyConstraints2D originalConstraints;
    private Coroutine cutsceneCoroutine;

    private Vector2 lobbyPosition;
    private Vector2 doorCheckPosition;
    private Vector2 gameplayPosition;

    void Start()
    {
        if (henryRigidbody == null ||
            henryMovementScript == null ||
            cutsceneUI == null ||
            blackOverlay == null ||
            captionText == null ||
            gameTitle == null)
        {
            Debug.LogError(
                "Opening Cutscene: Missing Inspector references!"
            );
            return;
        }

        movementWasEnabled = henryMovementScript.enabled;
        originalConstraints = henryRigidbody.constraints;

        henryMovementScript.enabled = false;
        henryRigidbody.velocity = Vector2.zero;

        SetHenryWalking(false);

        // Calculate all movement positions automatically.
        Vector2 startingPosition = henryRigidbody.position;

        Vector2 direction = walkTowardPositiveY
            ? Vector2.up
            : Vector2.down;

        lobbyPosition =
            startingPosition + direction * lobbyWalkDistance;

        doorCheckPosition =
            startingPosition + direction * doorCheckDistance;

        gameplayPosition =
            startingPosition + direction * gameplayStartDistance;

        Debug.Log("Lobby destination: " + lobbyPosition);
        Debug.Log("Door destination: " + doorCheckPosition);
        Debug.Log("Gameplay destination: " + gameplayPosition);

        // The entrance begins open.
        if (entranceDoorCollider != null)
            entranceDoorCollider.enabled = false;

        cutsceneUI.SetActive(true);

        SetImageAlpha(blackOverlay, 1f);
        SetImageAlpha(flickerOverlay, 0f);

        captionText.text = "";
        gameTitle.text = "";

        if (skipButton != null)
            skipButton.SetActive(true);

        isPlaying = true;

        cutsceneCoroutine =
            StartCoroutine(PlayOpeningCutscene());
    }

    void Update()
    {
        if (isPlaying && Input.GetKeyDown(skipKey))
        {
            SkipCutscene();
        }
    }

    IEnumerator PlayOpeningCutscene()
    {
        yield return FadeBlack(1f, 0f, 1.2f);

        yield return ShowCaption(
            "Midnight. Blackwood Hotel.", 2f
        );

        // Henry enters the lobby.
        yield return WalkHenryTo(lobbyPosition);

        yield return new WaitForSeconds(0.4f);

        // The entrance slams shut.
        CloseEntranceDoor();

        yield return FlickerLights();

        yield return ShowCaption(
            "The entrance doors slam shut.", 1.8f
        );

        // Henry approaches the entrance from inside.
        yield return WalkHenryTo(doorCheckPosition);

        PlaySound(lockedDoorSound);

        yield return ShowCaption(
            "Henry: It's locked...!", 2f
        );

        PlaySound(clockSound);

        yield return ShowCaption(
            "A strange ticking echoes through the hotel.",
            2.2f
        );

        yield return ShowCaption(
            "Henry: Uncle Edward... what happened here?",
            2.5f
        );

        // Henry takes his normal starting position.
        yield return WalkHenryTo(gameplayPosition);

        yield return FadeBlack(0f, 0.7f, 0.5f);

        gameTitle.text =
            "BLACKWOOD HOTEL\nHAUNTED HOTEL ESCAPE";

        yield return new WaitForSeconds(2.5f);

        gameTitle.text = "";

        yield return FadeBlack(0.7f, 0f, 0.8f);

        FinishCutscene(false);
    }

    IEnumerator WalkHenryTo(Vector2 destination)
    {
        float elapsed = 0f;
        float stuckTime = 0f;

        Vector2 previousPosition = henryRigidbody.position;

        SetHenryWalking(true);

        while (
            Vector2.Distance(
                henryRigidbody.position, destination
            ) > 0.08f)
        {
            Vector2 nextPosition = Vector2.MoveTowards(
                henryRigidbody.position,
                destination,
                walkSpeed * Time.fixedDeltaTime
            );

            henryRigidbody.MovePosition(nextPosition);

            yield return new WaitForFixedUpdate();

            elapsed += Time.fixedDeltaTime;

            // Check whether Henry actually moved.
            float movedDistance = Vector2.Distance(
                henryRigidbody.position,
                previousPosition
            );

            if (movedDistance < 0.002f)
                stuckTime += Time.fixedDeltaTime;
            else
                stuckTime = 0f;

            previousPosition = henryRigidbody.position;

            if (stuckTime >= 0.5f)
            {
                Debug.LogWarning(
                    "Cutscene: Henry is blocked by a collider. " +
                    "Destination: " + destination
                );
                break;
            }

            // Prevent the cutscene getting stuck forever.
            if (elapsed >= 8f)
            {
                Debug.LogWarning(
                    "Cutscene: Henry did not reach " +
                    destination
                );
                break;
            }
        }

        SetHenryWalking(false);
        henryRigidbody.velocity = Vector2.zero;
    }

    void SetHenryWalking(bool walking)
    {
        if (henryAnimator == null)
            return;

        henryAnimator.SetBool("IsMoving", walking);
        henryAnimator.SetBool("IsSprinting", false);
    }

    void CloseEntranceDoor()
    {
        if (doorClosed)
            return;

        doorClosed = true;

        if (entranceDoorAnimator != null)
        {
            entranceDoorAnimator.SetTrigger("Slam");
        }

        if (entranceDoorCollider != null)
        {
            entranceDoorCollider.enabled = true;
        }

        PlaySound(doorSlamSound);
    }

    IEnumerator FlickerLights()
    {
        if (flickerOverlay == null)
            yield break;

        SetImageAlpha(flickerOverlay, 0.65f);

        yield return new WaitForSeconds(0.08f);

        SetImageAlpha(flickerOverlay, 0f);

        yield return new WaitForSeconds(0.12f);

        SetImageAlpha(flickerOverlay, 0.35f);

        yield return new WaitForSeconds(0.07f);

        SetImageAlpha(flickerOverlay, 0f);
    }

    IEnumerator ShowCaption(string message, float duration)
    {
        captionText.text = message;

        yield return new WaitForSeconds(duration);

        captionText.text = "";
    }

    IEnumerator FadeBlack(
        float startAlpha,
        float endAlpha,
        float duration)
    {
        float elapsed = 0f;

        SetImageAlpha(blackOverlay, startAlpha);

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(elapsed / duration);

            SetImageAlpha(
                blackOverlay,
                Mathf.Lerp(startAlpha, endAlpha, t)
            );

            yield return null;
        }

        SetImageAlpha(blackOverlay, endAlpha);
    }

    void SetImageAlpha(Image image, float alpha)
    {
        if (image == null)
            return;

        Color color = image.color;
        color.a = alpha;
        image.color = color;
    }

    void PlaySound(AudioClip clip)
    {
        if (audioSource != null && clip != null)
        {
            audioSource.PlayOneShot(clip);
        }
    }

    public void SkipCutscene()
    {
        if (!isPlaying)
            return;

        if (cutsceneCoroutine != null)
        {
            StopCoroutine(cutsceneCoroutine);
            cutsceneCoroutine = null;
        }

        FinishCutscene(true);
    }

    void FinishCutscene(bool skipped)
    {
        if (!isPlaying)
            return;

        isPlaying = false;

        if (!doorClosed)
            CloseEntranceDoor();

        if (skipped)
        {
            if (entranceDoorAnimator != null)
            {
                entranceDoorAnimator.Play(
                    "EntranceClosed", 0, 0f
                );
            }

            henryRigidbody.position = gameplayPosition;
        }

        SetHenryWalking(false);

        henryRigidbody.velocity = Vector2.zero;
        henryRigidbody.constraints = originalConstraints;

        henryMovementScript.enabled = movementWasEnabled;

        captionText.text = "";
        gameTitle.text = "";

        SetImageAlpha(blackOverlay, 0f);
        SetImageAlpha(flickerOverlay, 0f);

        cutsceneUI.SetActive(false);

        Debug.Log("Level 1 opening cutscene finished.");
    }

    void OnDisable()
    {
        if (isPlaying)
        {
            if (cutsceneCoroutine != null)
                StopCoroutine(cutsceneCoroutine);

            FinishCutscene(true);
        }
    }
}
