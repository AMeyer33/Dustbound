/*using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class HatFly : MonoBehaviour
{
    [Header("Flight Settings")]
    public float flightSpeed = 6f;
    public float flyScaleMultiplier = 1.25f; // Visual height while flying
    public LayerMask jumpableLayer;          // Set to the same "Jumpable" layer as CowboyPlayerMovement

    private Rigidbody2D rb;
    private CowboyPlayerMovement movementScript;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private bool isFlying = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<CowboyPlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
    }

    void Update()
    {
        // Press E to toggle flight
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            isFlying = !isFlying;

            if (isFlying)
            {
                // Pause walking/jumping script so it doesn't overwrite velocity or scale
                if (movementScript != null) movementScript.enabled = false;

                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                transform.localScale = baseScale * flyScaleMultiplier;
                SetJumpableCollisions(ignore: true);
            }
            else
            {
                // Restore walking/jumping script when landing
                rb.linearVelocity = Vector2.zero;
                transform.localScale = baseScale;
                SetJumpableCollisions(ignore: false);

                if (movementScript != null) movementScript.enabled = true;
            }
        }
    }

    void FixedUpdate()
    {
        if (isFlying)
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed ||
                    Keyboard.current.leftArrowKey.isPressed)
                    horizontal = -1f;

                if (Keyboard.current.dKey.isPressed ||
                    Keyboard.current.rightArrowKey.isPressed)
                    horizontal = 1f;

                if (Keyboard.current.wKey.isPressed ||
                    Keyboard.current.upArrowKey.isPressed)
                    vertical = 1f;

                if (Keyboard.current.sKey.isPressed ||
                    Keyboard.current.downArrowKey.isPressed)
                    vertical = -1f;
            }

            if (spriteRenderer != null && horizontal != 0f)
            {
                spriteRenderer.flipX = horizontal < 0f;
            }

            Vector2 movement = new Vector2(horizontal, vertical).normalized;
            rb.linearVelocity = movement * flightSpeed;
        }
    }

    private void SetJumpableCollisions(bool ignore)
    {
        int playerLayer = gameObject.layer;
        for (int i = 0; i < 32; i++)
        {
            if ((jumpableLayer.value & (1 << i)) != 0)
            {
                Physics2D.IgnoreLayerCollision(playerLayer, i, ignore);
            }
        }
    }
}
*/
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class HatFly : MonoBehaviour
{
    [Header("Flight Settings")]
    public float flightSpeed = 6f;
    public float flyScaleMultiplier = 1.25f; // Visual height while flying
    public LayerMask jumpableLayer;          // Set to the same "Jumpable" layer as CowboyPlayerMovement
    public LayerMask hazardLayer;            // <--- NEW: Assign your "Hazards" layer in the Inspector

    private Rigidbody2D rb;
    private CowboyPlayerMovement movementScript;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private int baseSortingOrder;
    private bool isFlying = false;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<CowboyPlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        
        if (spriteRenderer != null)
        {
            baseSortingOrder = spriteRenderer.sortingOrder;
        }
    }

    void Update()
    {
        // Press E to toggle flight
        if (Keyboard.current != null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            isFlying = !isFlying;

            if (isFlying)
            {
                if (movementScript != null) movementScript.enabled = false;

                rb.gravityScale = 0f;
                rb.linearVelocity = Vector2.zero;
                transform.localScale = baseScale * flyScaleMultiplier;
                
                if (spriteRenderer != null)
                    spriteRenderer.sortingOrder = baseSortingOrder + 1;
                    
                SetLayerCollisions(jumpableLayer, ignore: true);
                SetLayerCollisions(hazardLayer, ignore: true);   // <--- NEW: Ignore hazards while flying
            }
            else
            {
                rb.linearVelocity = Vector2.zero;
                transform.localScale = baseScale;
                
                if (spriteRenderer != null)
                    spriteRenderer.sortingOrder = baseSortingOrder;
                    
                SetLayerCollisions(jumpableLayer, ignore: false);
                SetLayerCollisions(hazardLayer, ignore: false);  // <--- NEW: Re-enable hazards when landing

                if (movementScript != null) movementScript.enabled = true;
            }
        }
    }

    void FixedUpdate()
    {
        if (isFlying)
        {
            float horizontal = 0f;
            float vertical = 0f;

            if (Keyboard.current != null)
            {
                if (Keyboard.current.aKey.isPressed ||
                    Keyboard.current.leftArrowKey.isPressed)
                    horizontal = -1f;

                if (Keyboard.current.dKey.isPressed ||
                    Keyboard.current.rightArrowKey.isPressed)
                    horizontal = 1f;

                if (Keyboard.current.wKey.isPressed ||
                    Keyboard.current.upArrowKey.isPressed)
                    vertical = 1f;

                if (Keyboard.current.sKey.isPressed ||
                    Keyboard.current.downArrowKey.isPressed)
                    vertical = -1f;
            }

            if (spriteRenderer != null && horizontal != 0f)
            {
                spriteRenderer.flipX = horizontal < 0f;
            }

            Vector2 movement = new Vector2(horizontal, vertical).normalized;
            rb.linearVelocity = movement * flightSpeed;
        }
    }

    // Updated to accept any LayerMask
    private void SetLayerCollisions(LayerMask mask, bool ignore)
    {
        int playerLayer = gameObject.layer;
        for (int i = 0; i < 32; i++)
        {
            if ((mask.value & (1 << i)) != 0)
            {
                Physics2D.IgnoreLayerCollision(playerLayer, i, ignore);
            }
        }
    }
}
