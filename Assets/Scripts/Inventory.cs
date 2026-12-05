using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum InventoryItem
{
    // Level 1
    GuestFloorKey,
    TornGuestRegister

    // We will add items from Levels 2-7 here.
}

public static class Inventory
{
    // Stores all items Henry has collected.
    private static HashSet<InventoryItem> collectedItems =
        new HashSet<InventoryItem>();

    // Add an item to the inventory.
    public static void AddItem(InventoryItem item)
    {
        if (collectedItems.Add(item))
        {
            Debug.Log("Collected: " + item);
        }
    }

    // Check whether Henry has an item.
    public static bool HasItem(InventoryItem item)
    {
        return collectedItems.Contains(item);
    }

    // Remove an item from the inventory.
    public static void RemoveItem(InventoryItem item)
    {
        if (collectedItems.Remove(item))
        {
            Debug.Log("Removed: " + item);
        }
    }

    // Get all collected items.
    public static List<InventoryItem> GetAllItems()
    {
        return new List<InventoryItem>(collectedItems);
    }

    // Clear everything when starting a new game.
    public static void ClearInventory()
    {
        collectedItems.Clear();
        Debug.Log("Inventory cleared.");
    }

    // Reset the inventory at the start of a new Play session.
    [RuntimeInitializeOnLoadMethod(
        RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetInventoryOnPlay()
    {
        collectedItems.Clear();
    }
}