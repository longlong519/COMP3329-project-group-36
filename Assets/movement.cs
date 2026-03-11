using UnityEngine;

public class WaiterController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;
    
    private Rigidbody2D rb;
    private Vector2 moveInput;
    private SpriteRenderer spriteRenderer;
    private Animator animator;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        // Ensure gravity doesn't make him fall off the screen in 2D top-down
        rb.gravityScale = 0;
    }

    void Update()
    {
        // 1. Get WASD / Arrow Key Input
        moveInput.x = Input.GetAxisRaw("Horizontal");
        moveInput.y = Input.GetAxisRaw("Vertical");

        // 2. Flip Sprite based on direction
        if (moveInput.x > 0) {
            spriteRenderer.flipX = false; // Facing Right
        } else if (moveInput.x < 0) {
            spriteRenderer.flipX = true;  // Facing Left
        }

        // 3. Optional: Set Animation Parameters
        // animator.SetBool("isMoving", moveInput.sqrMagnitude > 0);
    }

    void FixedUpdate()
    {
        // 4. Apply Movement to Physics
        rb.MovePosition(rb.position + moveInput.normalized * moveSpeed * Time.fixedDeltaTime);
    }
}