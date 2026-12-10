/*using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class HatFly : MonoBehaviour
{
    [Header("Flight Settings")]
    public float flightSpeed = 6f;
    public float flyScaleMultiplier = 1.25f;
    public LayerMask jumpableLayer;

    private Rigidbody2D rb;
    private CowboyPlayerMovement movementScript;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private float baseGravityScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<CowboyPlayerMovement>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        baseGravityScale = rb.gravityScale;
    }

    void OnEnable()
    {
        baseScale = transform.localScale;
        baseGravityScale = rb.gravityScale;

        if (movementScript != null) movementScript.enabled = false;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        transform.localScale = baseScale * flyScaleMultiplier;
        SetJumpableCollisions(ignore: true);
    }

    void OnDisable()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = baseGravityScale;
        }

        transform.localScale = baseScale;
        SetJumpableCollisions(ignore: false);

        if (movementScript != null) movementScript.enabled = true;
    }

    void FixedUpdate()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontal = -1f;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontal = 1f;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                vertical = 1f;

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                vertical = -1f;
        }

        if (spriteRenderer != null && horizontal != 0f)
        {
            spriteRenderer.flipX = horizontal < 0f;
        }

        Vector2 movement = new Vector2(horizontal, vertical).normalized;
        rb.linearVelocity = movement * flightSpeed;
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
    public float flyScaleMultiplier = 1.25f;
    public LayerMask jumpableLayer;

    private Rigidbody2D rb;
    private CowboyPlayerMovement movementScript;
    private FootprintSpawner footprintSpawner;
    private SpriteRenderer spriteRenderer;
    private Vector3 baseScale;
    private float baseGravityScale;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        movementScript = GetComponent<CowboyPlayerMovement>();
        footprintSpawner = GetComponent<FootprintSpawner>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        baseScale = transform.localScale;
        baseGravityScale = rb.gravityScale;
    }

    void OnEnable()
    {
        baseScale = transform.localScale;
        baseGravityScale = rb.gravityScale;

        if (movementScript != null) movementScript.enabled = false;
        if (footprintSpawner != null) footprintSpawner.enabled = false;

        rb.gravityScale = 0f;
        rb.linearVelocity = Vector2.zero;
        transform.localScale = baseScale * flyScaleMultiplier;
        SetJumpableCollisions(ignore: true);
    }

    void OnDisable()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            rb.gravityScale = baseGravityScale;
        }

        transform.localScale = baseScale;
        SetJumpableCollisions(ignore: false);

        if (movementScript != null) movementScript.enabled = true;
        if (footprintSpawner != null) footprintSpawner.enabled = true;
    }

    void FixedUpdate()
    {
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current != null)
        {
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed)
                horizontal = -1f;

            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed)
                horizontal = 1f;

            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed)
                vertical = 1f;

            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed)
                vertical = -1f;
        }

        if (spriteRenderer != null && horizontal != 0f)
        {
            spriteRenderer.flipX = horizontal < 0f;
        }

        Vector2 movement = new Vector2(horizontal, vertical).normalized;
        rb.linearVelocity = movement * flightSpeed;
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
