using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

[System.Serializable]
public class InventoryItemDisplay
{
    public InventoryItem item;
    public string displayName;
    public Sprite icon;
}

public class InventoryUI : MonoBehaviour
{
    [Header("Inventory Panel")]
    public GameObject inventoryPanel;
    public Transform itemsContainer;
    public InventorySlotUI slotPrefab;
    public GameObject emptyMessage;

    [Header("Inventory Item Information")]
    public List<InventoryItemDisplay> itemDisplays =
        new List<InventoryItemDisplay>();

    [Header("Henry")]
    public Rigidbody2D henryRigidbody;
    public MonoBehaviour henryMovementScript;
    public Animator henryAnimator;

    [Header("Controls")]
    public KeyCode inventoryKey = KeyCode.I;

    private bool isOpen = false;
    private bool henryFrozen = false;
    private InventoryItem selectedItem;
    private bool hasSelectedItem = false;

    private bool movementWasEnabled;
    private RigidbodyConstraints2D originalConstraints;

    void Start()
    {
        // Inventory starts closed.
        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }
    }

    void Update()
    {
        if (Input.GetKeyDown(inventoryKey))
        {
            if (isOpen)
            {
                CloseInventory();
            }
            else
            {
                OpenInventory();
            }
        }
    }

    public void SelectItem(InventoryItem item, bool isOn)
    {
        if (isOn)
        {
            selectedItem = item;
            hasSelectedItem = true;

            Debug.Log("Selected: " + item);
        }
        else if (hasSelectedItem && selectedItem == item)
        {
            hasSelectedItem = false;
        }
    }

    public void UseSelectedItem()
    {
        if (!isOpen || !hasSelectedItem)
        {
            Debug.Log("Select an item first.");
            return;
        }

        if (!Inventory.HasItem(selectedItem))
        {
            Debug.Log("Item is no longer in inventory.");
            hasSelectedItem = false;
            return;
        }

        switch (selectedItem)
        {
            case InventoryItem.GuestFloorKey:
                Debug.Log(
                    "Guest Floor Key must be used at the Guest Floor door."
                );
                break;

            case InventoryItem.TornGuestRegister:
                Debug.Log(
                    "Torn Guest Register cannot be consumed."
                );
                break;

            default:
                Debug.Log(
                    "No use functionality configured for: " +
                    selectedItem
                );
                break;
        }
    }

    public void OpenInventory()
    {
        if (isOpen)
            return;

        // Check the required references.
        if (inventoryPanel == null ||
            itemsContainer == null ||
            slotPrefab == null ||
            henryRigidbody == null ||
            henryMovementScript == null)
        {
            Debug.LogWarning(
                "InventoryUI: Missing Inspector references!"
            );

            return;
        }

        // Don't open during another interaction.
        if (!henryMovementScript.enabled)
            return;

        isOpen = true;

        FreezeHenry();

        inventoryPanel.SetActive(true);

        // Update the displayed items.
        RefreshInventory();
    }

    public void CloseInventory()
    {
        if (!isOpen)
            return;

        isOpen = false;

        if (inventoryPanel != null)
        {
            inventoryPanel.SetActive(false);
        }

        UnfreezeHenry();
    }

    public void RefreshInventory()
    {

        hasSelectedItem = false;
        if (itemsContainer == null || slotPrefab == null)
            return;

        // Remove previously generated slots.
        foreach (Transform child in itemsContainer)
        {
            child.gameObject.SetActive(false);
            Destroy(child.gameObject);
        }

        // Get all collected items.
        List<InventoryItem> collectedItems =
            Inventory.GetAllItems();

        collectedItems.Sort();

        // Show a message when there are no items.
        if (emptyMessage != null)
        {
            emptyMessage.SetActive(
                collectedItems.Count == 0
            );
        }

        // Get the Toggle Group from Content.
        ToggleGroup toggleGroup =
            itemsContainer.GetComponent<ToggleGroup>();

        if (toggleGroup == null)
        {
            Debug.LogWarning(
                "InventoryUI: Content needs a Toggle Group!"
            );
        }

        // Create one slot per collected item.
        foreach (InventoryItem item in collectedItems)
        {
            InventoryItemDisplay info =
                itemDisplays.Find(x => x.item == item);

            string displayName = item.ToString();
            Sprite icon = null;

            if (info != null)
            {
                if (!string.IsNullOrEmpty(info.displayName))
                {
                    displayName = info.displayName;
                }

                icon = info.icon;
            }

            // Instantiate the inventory slot.
            InventorySlotUI newSlot =
                Instantiate(slotPrefab, itemsContainer);

            // Display the item's image and name.
            newSlot.SetupItem(icon, displayName, item, this);

            // Get the Toggle on the slot.
            Toggle slotToggle =
                newSlot.GetComponent<Toggle>();

            if (slotToggle != null)
            {
                // Start unselected.
                slotToggle.SetIsOnWithoutNotify(false);

                // Assign the shared Toggle Group.
                if (toggleGroup != null)
                {
                    slotToggle.group = toggleGroup;
                }
            }
            else
            {
                Debug.LogWarning(
                    "InventorySlot prefab is missing a Toggle!"
                );
            }
        }
    }

    void FreezeHenry()
    {
        if (henryFrozen)
            return;

        // Save Henry's current movement settings.
        originalConstraints =
            henryRigidbody.constraints;

        movementWasEnabled =
            henryMovementScript.enabled;

        // Disable movement.
        henryMovementScript.enabled = false;

        henryRigidbody.velocity = Vector2.zero;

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

        // Restore Rigidbody settings.
        if (henryRigidbody != null)
        {
            henryRigidbody.constraints =
                originalConstraints;

            henryRigidbody.velocity = Vector2.zero;
        }

        // Restore movement.
        if (henryMovementScript != null)
        {
            henryMovementScript.enabled =
                movementWasEnabled;
        }

        henryFrozen = false;
    }

    void OnDisable()
    {
        if (isOpen)
        {
            CloseInventory();
        }
    }
}
