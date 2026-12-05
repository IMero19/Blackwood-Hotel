using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DrawerContentsInteraction : MonoBehaviour
{
    [Header("Drawer")]
    public ReceptionDrawerPuzzle drawerPuzzle;

    [Header("Canvas Prompt")]
    public Camera mainCamera;
    public Transform promptAnchor;
    public RectTransform contentsPrompt;

    [Header("Contents Panel")]
    public GameObject contentsPanel;
    public TMP_Text contentsBody;
    public GameObject takeItemsButton;

    [Header("Henry")]
    public Rigidbody2D henryRigidbody;
    public MonoBehaviour henryMovementScript;
    public Animator henryAnimator;

    [Header("Interaction")]
    public KeyCode interactKey = KeyCode.E;

    private bool playerNearby = false;
    private bool isPanelOpen = false;
    private bool henryFrozen = false;

    private bool movementWasEnabled;
    private RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        if (mainCamera == null)
            mainCamera = Camera.main;

        if (contentsPrompt != null)
            contentsPrompt.gameObject.SetActive(false);

        if (contentsPanel != null)
            contentsPanel.SetActive(false);
    }

    void Update()
    {
        // Check whether the drawer has been unlocked.
        bool unlocked =
            drawerPuzzle != null &&
            drawerPuzzle.IsUnlocked;

        // Check whether Henry already collected both items.
        bool collected =
            Inventory.HasItem(InventoryItem.GuestFloorKey) &&
            Inventory.HasItem(InventoryItem.TornGuestRegister);

        // Henry can search only after unlocking
        // and before collecting the contents.
        bool canSearch =
            playerNearby &&
            unlocked &&
            !collected;

        UpdatePrompt(canSearch && !isPanelOpen);

        if (canSearch &&
            !isPanelOpen &&
            Input.GetKeyDown(interactKey))
        {
            OpenContents();
        }
    }

    void UpdatePrompt(bool show)
    {
        if (contentsPrompt == null)
            return;

        if (show &&
            promptAnchor != null &&
            mainCamera != null)
        {
            Vector3 screenPosition =
                mainCamera.WorldToScreenPoint(
                    promptAnchor.position
                );

            RectTransform parentRect =
                contentsPrompt.parent as RectTransform;

            Vector2 localPosition;

            // The prompt is part of our
            // Screen Space Overlay Canvas.
            if (screenPosition.z > 0 &&
                screenPosition.x >= 0 &&
                screenPosition.x <= Screen.width &&
                screenPosition.y >= 0 &&
                screenPosition.y <= Screen.height &&
                parentRect != null &&
                RectTransformUtility
                .ScreenPointToLocalPointInRectangle(
                    parentRect,
                    screenPosition,
                    null,
                    out localPosition))
            {
                contentsPrompt.anchoredPosition =
                    localPosition;
            }
            else
            {
                show = false;
            }
        }
        else
        {
            show = false;
        }

        if (contentsPrompt.gameObject.activeSelf != show)
        {
            contentsPrompt.gameObject.SetActive(show);
        }
    }

    void OpenContents()
    {
        if (drawerPuzzle == null ||
            !drawerPuzzle.IsUnlocked ||
            contentsPanel == null ||
            henryRigidbody == null ||
            henryMovementScript == null)
        {
            Debug.LogWarning(
                "DrawerContentsInteraction: Missing references or drawer locked!"
            );
            return;
        }

        isPanelOpen = true;

        FreezeHenry();

        contentsPanel.SetActive(true);

        if (contentsBody != null)
        {
            contentsBody.text =
                "Inside the drawer, Henry finds a brass " +
                "key labeled \"Guest Floor\" and a torn " +
                "page from the hotel's guest register.";
        }

        if (takeItemsButton != null)
        {
            takeItemsButton.SetActive(true);
        }

        if (contentsPrompt != null)
        {
            contentsPrompt.gameObject.SetActive(false);
        }
    }

    // Connect to TakeItemsButton using On Click().
    public void TakeItems()
    {
        if (!isPanelOpen)
            return;

        // Add both items to the static inventory.
        Inventory.AddItem(InventoryItem.GuestFloorKey);
        Inventory.AddItem(InventoryItem.TornGuestRegister);

        if (contentsBody != null)
        {
            contentsBody.text =
                "Collected:\n\n" +
                "Guest Floor Key\n" +
                "Torn Guest Register";
        }

        if (takeItemsButton != null)
        {
            takeItemsButton.SetActive(false);
        }

        Debug.Log("Drawer contents collected!");
    }

    // Connect to CloseButton using On Click().
    public void CloseContents()
    {
        if (!isPanelOpen)
            return;

        isPanelOpen = false;

        if (contentsPanel != null)
        {
            contentsPanel.SetActive(false);
        }

        UnfreezeHenry();
    }

    void FreezeHenry()
    {
        if (henryFrozen ||
            henryRigidbody == null ||
            henryMovementScript == null)
            return;

        // Remember Henry's original settings.
        originalConstraints =
            henryRigidbody.constraints;

        movementWasEnabled =
            henryMovementScript.enabled;

        // Stop movement.
        henryMovementScript.enabled = false;
        henryRigidbody.velocity = Vector2.zero;

        // Freeze position without changing
        // the original rotation constraints.
        henryRigidbody.constraints =
            originalConstraints |
            RigidbodyConstraints2D.FreezePositionX |
            RigidbodyConstraints2D.FreezePositionY;

        // Return Henry to idle.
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

        if (player != null &&
            player.CompareTag("Player"))
        {
            playerNearby = true;
        }
    }

    void OnTriggerExit2D(Collider2D other)
    {
        Rigidbody2D player = other.attachedRigidbody;

        if (player != null &&
            player.CompareTag("Player"))
        {
            playerNearby = false;

            if (isPanelOpen)
            {
                CloseContents();
            }
        }
    }

    void OnDisable()
    {
        playerNearby = false;

        if (isPanelOpen)
        {
            CloseContents();
        }

        if (contentsPrompt != null)
        {
            contentsPrompt.gameObject.SetActive(false);
        }
    }
}
