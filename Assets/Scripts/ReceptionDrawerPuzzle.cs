using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ReceptionDrawerPuzzle : MonoBehaviour
{
    [Header("Drawer Animation")]
    public Animator drawerAnimator;

    [Header("Optional Sprite Fallback")]
    public SpriteRenderer drawerRenderer;
    public Sprite closedSprite;
    public Sprite openSprite;

    [Header("Canvas Prompt")]
    public Transform promptAnchor;
    public Camera mainCamera;
    public RectTransform drawerPrompt;

    [Header("Puzzle Panel")]
    public GameObject drawerPanel;
    public TMP_InputField codeInput;
    public TMP_Text feedbackText;

    [Header("Puzzle Code")]
    public string correctCode = "0417";

    [Header("Henry")]
    public Rigidbody2D henryRigidbody;
    public MonoBehaviour henryMovementScript;
    public Animator henryAnimator;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;

    private bool playerNearby = false;
    private bool isPanelOpen = false;
    private bool isUnlocked = false;
    public bool IsUnlocked
    {
        get { return isUnlocked; }
    }
    private bool henryFrozen = false;

    private bool movementWasEnabled;
    private RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        // Set the drawer to its closed state.
        if (drawerAnimator != null)
        {
            drawerAnimator.SetBool("isOpen", false);
        }
        else if (drawerRenderer != null &&
                 closedSprite != null)
        {
            drawerRenderer.sprite = closedSprite;
        }

        // Configure the four-digit input field.
        if (codeInput != null)
        {
            codeInput.contentType =
                TMP_InputField.ContentType.Custom;

            codeInput.characterValidation =
                TMP_InputField.CharacterValidation.Digit;

            codeInput.characterLimit = 4;

            codeInput.SetTextWithoutNotify("");
        }

        if (drawerPrompt != null)
            drawerPrompt.gameObject.SetActive(false);

        if (drawerPanel != null)
            drawerPanel.SetActive(false);

        if (feedbackText != null)
            feedbackText.text = "";
    }

    void Update()
    {
        UpdatePrompt();

        if (playerNearby &&
            !isPanelOpen &&
            !isUnlocked &&
            Input.GetKeyDown(interactKey))
        {
            OpenPuzzle();
        }
    }

    void UpdatePrompt()
    {
        if (drawerPrompt == null)
            return;

        bool showPrompt =
            playerNearby &&
            !isPanelOpen &&
            !isUnlocked;

        if (showPrompt &&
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
                showPrompt = false;
            }
            else
            {
                RectTransform parentRect =
                    drawerPrompt.parent as RectTransform;

                Vector2 localPosition;

                if (parentRect != null &&
                    RectTransformUtility
                    .ScreenPointToLocalPointInRectangle(
                        parentRect,
                        screenPosition,
                        null,
                        out localPosition))
                {
                    drawerPrompt.anchoredPosition =
                        localPosition;
                }
            }
        }
        else
        {
            showPrompt = false;
        }

        if (drawerPrompt.gameObject.activeSelf != showPrompt)
            drawerPrompt.gameObject.SetActive(showPrompt);
    }

    void OpenPuzzle()
    {
        if (drawerPanel == null ||
            codeInput == null ||
            henryRigidbody == null ||
            henryMovementScript == null)
        {
            Debug.LogWarning(
                "ReceptionDrawerPuzzle: Missing references!"
            );
            return;
        }

        isPanelOpen = true;

        FreezeHenry();

        if (drawerPrompt != null)
            drawerPrompt.gameObject.SetActive(false);

        drawerPanel.SetActive(true);

        // Reset the previous input.
        codeInput.SetTextWithoutNotify("");

        // Remove any old error message.
        if (feedbackText != null)
            feedbackText.text = "";

        codeInput.Select();
        codeInput.ActivateInputField();
    }

    // Assign this function in CodeInput:
    // On Value Changed (String).
    public void OnCodeChanged(string newCode)
    {
        if (!isPanelOpen)
            return;

        // Only clear the error when the player types.
        if (!string.IsNullOrEmpty(newCode))
        {
            if (feedbackText != null)
                feedbackText.text = "";
        }
    }

    // Assign this function to UnlockButton.
    public void SubmitCode()
    {
        if (!isPanelOpen || codeInput == null)
            return;

        string enteredCode = codeInput.text.Trim();

        Debug.Log("Entered code: [" + enteredCode + "]");

        if (enteredCode == correctCode)
        {
            isUnlocked = true;

            if (feedbackText != null)
                feedbackText.text = "";

            // Open using the Animator if assigned.
            if (drawerAnimator != null)
            {
                drawerAnimator.SetBool("isOpen", true);
            }
            // Otherwise use the original sprite method.
            else if (drawerRenderer != null &&
                     openSprite != null)
            {
                drawerRenderer.sprite = openSprite;
            }

            Debug.Log("Reception drawer unlocked!");

            ClosePuzzle();
        }
        else
        {
            // Clear the digits WITHOUT firing
            // the On Value Changed event.
            codeInput.SetTextWithoutNotify("");

            // Show the error AFTER clearing the input.
            if (feedbackText != null)
            {
                feedbackText.text =
                    "Incorrect code. Try again.";
            }

            // Allow the player to enter another code.
            codeInput.Select();
            codeInput.ActivateInputField();

            Debug.Log("Incorrect drawer code.");
        }
    }

    // Assign this function to SkipButton.
    public void SkipPuzzle()
    {
        if (!isPanelOpen)
            return;

        ClosePuzzle();
    }

    void ClosePuzzle()
    {
        isPanelOpen = false;

        if (drawerPanel != null)
            drawerPanel.SetActive(false);

        UnfreezeHenry();
    }

    void FreezeHenry()
    {
        if (henryFrozen)
            return;

        if (henryRigidbody == null ||
            henryMovementScript == null)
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
        {
            henryMovementScript.enabled =
                movementWasEnabled;
        }

        henryFrozen = false;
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

        if (isPanelOpen)
            ClosePuzzle();
    }

    void OnDisable()
    {
        playerNearby = false;

        ClosePuzzle();

        if (drawerPrompt != null)
            drawerPrompt.gameObject.SetActive(false);
    }
}
