using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorwayTransition : MonoBehaviour
{
    public Transform destination;
    public Camera mainCamera;

    void Start()
    {
        // Make sure this collider is a trigger
        GetComponent<BoxCollider2D>().isTrigger = true;

        if (mainCamera == null)
            mainCamera = Camera.main;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        Debug.Log("Something entered the doorway: " + other.name);

        // Find Henry's Rigidbody2D
        Rigidbody2D player = other.attachedRigidbody;

        if (player == null || !player.CompareTag("Player"))
            return;

        Debug.Log("Henry detected!");

        if (destination == null)
        {
            Debug.LogError("Destination is not assigned!");
            return;
        }

        // Stop Henry before teleporting
        player.velocity = Vector2.zero;

        // Move Henry to the other room
        player.position = new Vector2(
            destination.position.x,
            destination.position.y
        );

        // Move the camera to Henry's new position
        if (mainCamera != null)
        {
            mainCamera.transform.position = new Vector3(
                player.position.x,
                player.position.y,
                mainCamera.transform.position.z
            );
        }

        Debug.Log("Henry teleported successfully!");
    }
}