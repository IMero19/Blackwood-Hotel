using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HenryMovement : MonoBehaviour
{
    // Start is called before the first frame update
    public float walkSpeed;
    public float sprintSpeed;
    public KeyCode sprintKey = KeyCode.LeftShift;
    private Rigidbody2D rb;
    private Animator animator;

    private Vector2 movement;

    private bool isSprinting;
    private Vector2 lastDirection = Vector2.down;
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        // Read WASD or Arrow Keys
        float horizontal = Input.GetAxisRaw("Horizontal");
        float vertical = Input.GetAxisRaw("Vertical");

        // Disable diagonal movement.
        // Horizontal movement has priority.
        if (horizontal != 0f)
        {
            vertical = 0f;
        }

        movement = new Vector2(horizontal, vertical);

        bool isMoving = movement.sqrMagnitude > 0.01f;

        // Sprint only when moving and holding Shift
        isSprinting = isMoving && Input.GetKey(sprintKey);

        if (isMoving)
        {
            lastDirection = movement.normalized;
        }

        // Send direction to Animator
        animator.SetFloat("DirectionX", lastDirection.x);
        animator.SetFloat("DirectionY", lastDirection.y);

        // Send movement state to Animator
        animator.SetBool("IsMoving", isMoving);
        animator.SetBool("IsSprinting", isSprinting);
    }

    void FixedUpdate()
    {
        float currentSpeed = isSprinting ? sprintSpeed : walkSpeed;
        rb.velocity = movement * currentSpeed;
    }

    void OnDisable()
    {
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
        }
    }
}
