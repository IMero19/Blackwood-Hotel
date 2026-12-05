using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CheckoutNoteInteraction : MonoBehaviour
{
    [Header("Note Position")]
    public Transform promptAnchor;

    [Header("Canvas")]
    public Canvas gameCanvas;
    public Camera mainCamera;
    public RectTransform readPrompt;
    public GameObject notePanel;

    [Header("Note UI")]
    public TMP_Text noteTitle;
    public TMP_Text noteBody;
    public GameObject skipButton;
    public GameObject closeButton;

    [Header("Note Content")]
    public string title = "CHECKOUT REMINDER";

    [TextArea(3, 8)]
    public string noteContent =
        "The final checkout was recorded when the old " +
        "lobby clock stopped. The front desk keeps the " +
        "time in four-digit format.";

    [Header("Typing")]
    public float typingSpeed = 0.02f;

    [Header("Henry")]
    public Rigidbody2D henryRigidbody;
    public MonoBehaviour henryMovementScript;
    public Animator henryAnimator;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;

    private bool playerNearby = false;
    private bool isReading = false;
    private bool henryFrozen = false;

    private Coroutine typingCoroutine;

    private RigidbodyConstraints2D originalConstraints;
    private bool movementWasEnabled;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (readPrompt != null)
            readPrompt.gameObject.SetActive(false);

        if (notePanel != null)
            notePanel.SetActive(false);

        if (closeButton != null)
            closeButton.SetActive(false);

        if (skipButton != null)
            skipButton.SetActive(true);
    }

    void Update()
    {
        UpdateReadPrompt();

        if (playerNearby &&
            !isReading &&
            Input.GetKeyDown(interactKey))
        {
            OpenNote();
        }
    }

    void UpdateReadPrompt()
    {
        if (readPrompt == null)
            return;

        bool shouldShow = playerNearby && !isReading;

        if (shouldShow &&
            promptAnchor != null &&
            mainCamera != null)
        {
            Vector3 screenPosition =
                mainCamera.WorldToScreenPoint(
                    promptAnchor.position
                );

            if (screenPosition.z <= 0 ||
                screenPosition.x < 0 ||
                screenPosition.x > Screen.width ||
                screenPosition.y < 0 ||
                screenPosition.y > Screen.height)
            {
                shouldShow = false;
            }
            else
            {
                RectTransform parentRect =
                    readPrompt.parent as RectTransform;

                Vector2 localPosition;

                if (parentRect != null &&
                    RectTransformUtility
                    .ScreenPointToLocalPointInRectangle(
                        parentRect,
                        screenPosition,
                        null,
                        out localPosition))
                {
                    readPrompt.anchoredPosition =
                        localPosition;
                }
            }
        }
        else
        {
            shouldShow = false;
        }

        if (readPrompt.gameObject.activeSelf != shouldShow)
            readPrompt.gameObject.SetActive(shouldShow);
    }

    void OpenNote()
    {
        if (notePanel == null ||
            noteBody == null ||
            henryRigidbody == null ||
            henryMovementScript == null)
        {
            Debug.LogWarning(
                "Checkout Note: Missing Inspector references!"
            );
            return;
        }

        isReading = true;

        FreezeHenry();

        // Hide the world-following prompt.
        if (readPrompt != null)
            readPrompt.gameObject.SetActive(false);

        // Open the Canvas note panel.
        notePanel.SetActive(true);

        if (noteTitle != null)
            noteTitle.text = title;

        // Skip must be available immediately.
        if (skipButton != null)
            skipButton.SetActive(true);

        // Close appears after all text is displayed.
        if (closeButton != null)
            closeButton.SetActive(false);

        noteBody.text = "";

        typingCoroutine = StartCoroutine(TypeNote());
    }

    IEnumerator TypeNote()
    {
        string content = noteContent ?? "";

        for (int i = 0; i < content.Length; i++)
        {
            noteBody.text += content[i];

            if (i < content.Length - 1)
            {
                yield return new WaitForSeconds(
                    Mathf.Max(0f, typingSpeed)
                );
            }
        }

        typingCoroutine = null;

        // Entire note has been written.
        if (isReading && closeButton != null)
            closeButton.SetActive(true);
    }

    // Connect this to CloseButton.
    public void CloseNote()
    {
        if (!isReading)
            return;

        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isReading = false;

        if (notePanel != null)
            notePanel.SetActive(false);

        if (closeButton != null)
            closeButton.SetActive(false);

        UnfreezeHenry();
    }

    // Connect this to SkipButton.
    public void SkipNote()
    {
        CloseNote();
    }

    void FreezeHenry()
    {
        if (henryFrozen)
            return;

        originalConstraints =
            henryRigidbody.constraints;

        movementWasEnabled =
            henryMovementScript.enabled;

        henryMovementScript.enabled = false;

        henryRigidbody.velocity = Vector2.zero;

        henryRigidbody.constraints =
            originalConstraints |
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezePositionY;

        if (henryAnimator != null)
        {
            henryAnimator.SetBool("IsMoving", false);
            henryAnimator.SetBool("IsSprinting", false);
        }

        henryFrozen = true;
    }

    void UnfreezeHenry()
    {
        if (!henryFrozen)
            return;

        if (henryRigidbody != null)
        {
            henryRigidbody.constraints =
                originalConstraints;

            henryRigidbody.velocity = Vector2.zero;
        }

        if (henryMovementScript != null)
            henryMovementScript.enabled =
                movementWasEnabled;

        henryFrozen = false;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D player =
            other.attachedRigidbody;

        if (player == null ||
            !player.CompareTag("Player"))
            return;

        playerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Rigidbody2D player =
            other.attachedRigidbody;

        if (player == null ||
            !player.CompareTag("Player"))
            return;

        playerNearby = false;

        if (isReading)
            CloseNote();
    }

    void OnDisable()
    {
        playerNearby = false;

        if (isReading)
            CloseNote();
        else
            UnfreezeHenry();

        if (readPrompt != null)
            readPrompt.gameObject.SetActive(false);
    }
}
