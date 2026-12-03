using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerDoorInteraction : MonoBehaviour
{
    public KeyCode interactKey = KeyCode.E;

    private List<DoorController> nearbyDoors =
        new List<DoorController>();

    private DoorController currentDoor;

    void Update()
    {
        // Find the closest closed door
        DoorController closestDoor = FindClosestDoor();

        // Hide the previous door's prompt
        if (currentDoor != closestDoor)
        {
            HidePrompt(currentDoor);
            currentDoor = closestDoor;
        }

        if (currentDoor == null)
            return;

        // Show prompt above the door
        if (currentDoor.worldPrompt != null)
            currentDoor.worldPrompt.SetActive(true);

        // Open the door when E is pressed
        if (Input.GetKeyDown(interactKey))
        {
            currentDoor.OpenDoor();

            HidePrompt(currentDoor);
            currentDoor = null;
        }
    }

    DoorController FindClosestDoor()
    {
        DoorController closest = null;
        float minDistance = Mathf.Infinity;

        foreach (DoorController door in nearbyDoors)
        {
            if (door == null || door.IsOpen || door.IsOpening)
                continue;

            float distance =
                (door.transform.position - transform.position)
                .sqrMagnitude;

            if (distance < minDistance)
            {
                minDistance = distance;
                closest = door;
            }
        }

        return closest;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.isTrigger)
            return;

        DoorController door =
            other.GetComponentInParent<DoorController>();

        if (door != null && !nearbyDoors.Contains(door))
            nearbyDoors.Add(door);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        DoorController door =
            other.GetComponentInParent<DoorController>();

        if (door != null)
        {
            nearbyDoors.Remove(door);

            if (currentDoor == door)
            {
                HidePrompt(currentDoor);
                currentDoor = null;
            }
        }
    }

    void HidePrompt(DoorController door)
    {
        if (door != null && door.worldPrompt != null)
            door.worldPrompt.SetActive(false);
    }
}
