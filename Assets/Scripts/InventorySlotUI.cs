using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventorySlotUI : MonoBehaviour
{
    [Header("Item UI")]
    public Image itemIcon;
    public TMP_Text itemName;

    private InventoryUI inventoryUI;
    private InventoryItem item;

    public void SetupItem(
        Sprite icon,
        string name,
        InventoryItem itemType,
        InventoryUI inventory)
    {
        item = itemType;
        inventoryUI = inventory;

        if (itemIcon != null)
        {
            itemIcon.sprite = icon;
            itemIcon.enabled = icon != null;
            itemIcon.preserveAspect = true;
        }

        if (itemName != null)
        {
            itemName.text = name;
        }
    }

    // Connect through Toggle -> On Value Changed (Boolean).
    public void OnToggleChanged(bool isOn)
    {
        if (inventoryUI != null)
        {
            inventoryUI.SelectItem(item, isOn);
        }
    }
}
