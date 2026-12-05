using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReceptionistInteraction : MonoBehaviour
{
    [Header("Receptionist")]
    public Animator receptionistAnimator;
    public Transform promptAnchor;

    [Header("Canvas")]
    public Canvas gameCanvas;
    public Camera mainCamera;
    public RectTransform talkPrompt;
    public GameObject dialoguePanel;

    [Header("Dialogue UI")]
    public TMP_Text speakerName;
    public TMP_Text dialogueText;
    public GameObject nextButton;
    public GameObject skipButton;

    [Header("Dialogue")]
    [TextArea(2, 4)]
    public string[] dialogueLines;

    [Header("Typing Effect")]
    public float typingSpeed = 0.02f;

    [Header("Henry")]
    public Rigidbody2D henryRigidbody;
    public MonoBehaviour henryMovementScript;
    public Animator henryAnimator;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;

    private bool playerNearby = false;
    private bool isTalking = false;
    private bool isTyping = false;

    private int dialogueIndex = 0;

    private Coroutine typingCoroutine;

    // Store Henry's original movement settings.
    private RigidbodyConstraints2D originalConstraints;
    private bool movementWasEnabled;
    private bool henryFrozen = false;

    void Start()
    {
        if (receptionistAnimator == null)
            receptionistAnimator =
                GetComponentInParent<Animator>();

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (talkPrompt != null)
            talkPrompt.gameObject.SetActive(false);

        // Next is initially hidden.
        if (nextButton != null)
            nextButton.SetActive(false);

        // Skip stays enabled throughout the dialogue.
        if (skipButton != null)
            skipButton.SetActive(true);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        SetTalkingAnimation(false);
    }

    void Update()
    {
        UpdateTalkPrompt();

        // E only starts the dialogue.
        if (playerNearby &&
            !isTalking &&
            Input.GetKeyDown(interactKey))
        {
            StartDialogue();
        }
    }

    void UpdateTalkPrompt()
    {
        if (talkPrompt == null)
            return;

        bool shouldShow = playerNearby && !isTalking;

        if (shouldShow &&
            promptAnchor != null &&
            mainCamera != null &&
            gameCanvas != null)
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
                RectTransform canvasRect =
                    gameCanvas.GetComponent<RectTransform>();

                Vector2 localPosition;

                if (RectTransformUtility
                    .ScreenPointToLocalPointInRectangle(
                        canvasRect,
                        new Vector2(
                            screenPosition.x,
                            screenPosition.y
                        ),
                        null,
                        out localPosition))
                {
                    talkPrompt.anchoredPosition =
                        localPosition;
                }
            }
        }
        else
        {
            shouldShow = false;
        }

        if (talkPrompt.gameObject.activeSelf != shouldShow)
            talkPrompt.gameObject.SetActive(shouldShow);
    }

    void StartDialogue()
    {
        if (dialogueLines == null ||
            dialogueLines.Length == 0 ||
            dialogueText == null ||
            dialoguePanel == null)
        {
            return;
        }

        isTalking = true;
        dialogueIndex = 0;

        // Freeze Henry for the whole conversation.
        FreezeHenry();

        // Change receptionist animation to Talking.
        SetTalkingAnimation(true);

        if (talkPrompt != null)
            talkPrompt.gameObject.SetActive(false);

        dialoguePanel.SetActive(true);

        if (speakerName != null)
            speakerName.text = "Receptionist";

        // Skip is available from the first moment.
        if (skipButton != null)
            skipButton.SetActive(true);

        StartTyping();
    }

    void StartTyping()
    {
        // Stop any previous typing routine.
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTyping = true;

        // Clear the previous sentence.
        dialogueText.text = "";

        // Hide Next until the sentence finishes.
        if (nextButton != null)
            nextButton.SetActive(false);

        typingCoroutine = StartCoroutine(
            TypeDialogue(dialogueLines[dialogueIndex])
        );
    }

    IEnumerator TypeDialogue(string sentence)
    {
        foreach (char letter in sentence)
        {
            // Display one character at a time.
            dialogueText.text += letter;

            yield return new WaitForSeconds(
                typingSpeed
            );
        }

        // The complete sentence is now visible.
        isTyping = false;
        typingCoroutine = null;

        // Now the player can press Next.
        if (nextButton != null)
            nextButton.SetActive(true);
    }

    // Connected to the Next button.
    public void NextDialogue()
    {
        if (!isTalking || isTyping)
            return;

        dialogueIndex++;

        if (dialogueIndex >= dialogueLines.Length)
        {
            EndDialogue();
        }
        else
        {
            StartTyping();
        }
    }

    // Connected to the Skip button.
    public void SkipDialogue()
    {
        if (!isTalking)
            return;

        EndDialogue();
    }

    void EndDialogue()
    {
        // Stop typing immediately if Skip is pressed.
        if (typingCoroutine != null)
        {
            StopCoroutine(typingCoroutine);
            typingCoroutine = null;
        }

        isTalking = false;
        isTyping = false;
        dialogueIndex = 0;

        SetTalkingAnimation(false);

        if (dialoguePanel != null)
            dialoguePanel.SetActive(false);

        if (nextButton != null)
            nextButton.SetActive(false);

        // SkipButton remains enabled as a child
        // of the hidden DialoguePanel.

        UnfreezeHenry();
    }

    void FreezeHenry()
    {
        if (henryFrozen)
            return;

        if (henryRigidbody == null)
        {
            Debug.LogError(
                "Assign Henry's Rigidbody2D!"
            );
            return;
        }

        // Disable Henry's movement script.
        if (henryMovementScript != null)
        {
            movementWasEnabled =
                henryMovementScript.enabled;

            henryMovementScript.enabled = false;
        }
        else
        {
            Debug.LogWarning(
                "Henry Movement Script is not assigned."
            );
        }

        // Save current Rigidbody2D constraints.
        originalConstraints =
            henryRigidbody.constraints;

        // Stop Henry immediately.
        henryRigidbody.velocity = Vector2.zero;

        // Freeze X and Y without losing FreezeRotation.
        henryRigidbody.constraints =
            originalConstraints |
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezePositionY;

        // Return Henry's visual animation to Idle.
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
            // Restore the exact previous constraints.
            henryRigidbody.constraints =
                originalConstraints;

            henryRigidbody.velocity = Vector2.zero;
        }

        if (henryMovementScript != null)
        {
            henryMovementScript.enabled =
                movementWasEnabled;
        }

        henryFrozen = false;
    }

    void SetTalkingAnimation(bool talking)
    {
        if (receptionistAnimator != null)
        {
            receptionistAnimator.SetBool(
                "IsTalking",
                talking
            );
        }
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Rigidbody2D player = other.attachedRigidbody;

        if (player == null ||
            !player.CompareTag("Player"))
            return;

        playerNearby = true;
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Rigidbody2D player = other.attachedRigidbody;

        if (player == null ||
            !player.CompareTag("Player"))
            return;

        playerNearby = false;
    }
}
