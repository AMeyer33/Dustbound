using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class CowboyPlayerMovement : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 5f;

    [Header("2.5D Jump Settings")]
    public float jumpDuration = 0.45f;
    public float jumpScaleMultiplier = 1.35f;     // Peak height scale while mid-air
    public float elevatedScaleMultiplier = 1.12f; // Subtle scale boost while standing on top of an object

    [Header("Shadow & Dust Effects")]
    public Transform shadowTransform;
    public Vector2 shadowFootOffset = new Vector2(0f, -0.05f);
    public float minShadowScaleWhileJumping = 0.65f;
    public GameObject jumpDustPrefab;

    [Header("Elevation Layers")]
    public LayerMask jumpableLayerLevel1; // Small rocks (reachable from ground)
    public LayerMask jumpableLayerLevel2; // Big rocks (reachable ONLY from Level 1 rocks)

    private Rigidbody2D rb;
    private Collider2D playerCollider;
    private SpriteRenderer spriteRenderer;
    private SpriteRenderer shadowRenderer;
    private Animator animator;

    private Vector2 moveInput;
    private Vector2 lastMoveDir = new Vector2(0f, -1f); // Default facing Down
    private Vector3 baseScale;
    private Vector3 shadowBaseScale;
    private Color shadowBaseColor;
    private float jumpTimer = 0f;
    private bool isJumping = false;
    private Collider2D standingOnObject = null; // Tracks the object you landed on
    private int currentElevation = 0;          // 0 = Ground, 1 = Small Rock, 2 = Big Rock

    public int CurrentElevation => currentElevation;
    public bool IsJumping => isJumping;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        playerCollider = GetComponent<Collider2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        animator = GetComponent<Animator>();

        baseScale = transform.localScale;

        if (shadowTransform != null)
        {
            shadowBaseScale = shadowTransform.localScale;
            shadowRenderer = shadowTransform.GetComponent<SpriteRenderer>();
            if (shadowRenderer != null)
            {
                shadowBaseColor = shadowRenderer.color;
            }
        }

        UpdateElevationCollisions(0, false);
        UpdateShadow(0f);
        SyncAnimator();
    }

    void Update()
    {
        if (Keyboard.current == null) return;

        // 1. Read WASD input
        float x = 0f;
        float y = 0f;
        if (Keyboard.current.aKey.isPressed) x -= 1f;
        if (Keyboard.current.dKey.isPressed) x += 1f;
        if (Keyboard.current.sKey.isPressed) y -= 1f;
        if (Keyboard.current.wKey.isPressed) y += 1f;

        moveInput = new Vector2(x, y).normalized;
        bool movingDownLeft = (x < 0f) && (y < 0f);

        // Remember the last direction moved so Idle and stationary jumps keep facing it
        if (moveInput.sqrMagnitude > 0.01f)
        {
            if (movingDownLeft)
            {
                lastMoveDir = new Vector2(0f, -1f);
            }
            else if (Mathf.Abs(x) >= Mathf.Abs(y))
            {
                lastMoveDir = new Vector2(Mathf.Sign(x), 0f);
            }
            else
            {
                lastMoveDir = new Vector2(0f, Mathf.Sign(y));
            }
        }

        // Flip only when moving diagonally down-left so the slightly right-facing Down sprite faces left
        if (spriteRenderer != null)
        {
            spriteRenderer.flipX = movingDownLeft;
        }

        // 2. Start jump when Spacebar is pressed
        if (Keyboard.current.spaceKey.wasPressedThisFrame && !isJumping)
        {
            StartJump();
        }

        float jumpArc = 0f;

        // 3. Handle mid-air jump arc
        if (isJumping)
        {
            jumpTimer += Time.deltaTime;
            float progress = jumpTimer / jumpDuration;

            if (progress >= 1f)
            {
                EndJump();
            }
            else
            {
                jumpArc = Mathf.Sin(progress * Mathf.PI);
                float startScale = (standingOnObject != null) ? elevatedScaleMultiplier : 1f;
                float currentScale = Mathf.Lerp(startScale, jumpScaleMultiplier, jumpArc);
                transform.localScale = baseScale * currentScale;
            }
        }
        // 4. Check if the player walked off the edge of the object they landed on
        else if (standingOnObject != null)
        {
            if (!playerCollider.bounds.Intersects(standingOnObject.bounds))
            {
                StepOffObject();
            }
        }

        UpdateShadow(jumpArc);
        SyncAnimator();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = moveInput * moveSpeed;
    }

    void UpdateShadow(float jumpArc)
    {
        if (shadowTransform == null) return;

        // Keep the shadow directly beneath the player's feet in world space
        shadowTransform.position = transform.position + (Vector3)shadowFootOffset;

        // Shrink and slightly lighten the shadow as the cowboy rises into the jump arc
        float scaleFactor = isJumping ? Mathf.Lerp(1f, minShadowScaleWhileJumping, jumpArc) : 1f;
        shadowTransform.localScale = shadowBaseScale * scaleFactor;

        if (shadowRenderer != null)
        {
            Color c = shadowBaseColor;
            c.a = isJumping ? Mathf.Lerp(shadowBaseColor.a, shadowBaseColor.a * 0.65f, jumpArc) : shadowBaseColor.a;
            shadowRenderer.color = c;
        }
    }

    void SpawnSandDust()
    {
        if (jumpDustPrefab == null || currentElevation != 0) return;

        Vector3 spawnPos = transform.position + (Vector3)shadowFootOffset;
        Instantiate(jumpDustPrefab, spawnPos, Quaternion.identity);
    }

    void SyncAnimator()
    {
        if (animator == null) return;

        bool IsMoving = moveInput.sqrMagnitude > 0.01f;

        animator.SetFloat("MoveX", lastMoveDir.x);
        animator.SetFloat("MoveY", lastMoveDir.y);
        animator.SetBool("IsMoving", IsMoving);
        animator.SetBool("IsJumping", IsJumping);
    }

    void StartJump()
    {
        // Kick up sand if jumping from the ground
        SpawnSandDust();

        isJumping = true;
        jumpTimer = 0f;

        // Ensure direction is synced immediately when jumping while holding a direction key
        if (moveInput.sqrMagnitude > 0.01f)
        {
            if (Mathf.Abs(moveInput.x) >= Mathf.Abs(moveInput.y))
                lastMoveDir = new Vector2(Mathf.Sign(moveInput.x), 0f);
            else
                lastMoveDir = new Vector2(0f, Mathf.Sign(moveInput.y));
        }

        SyncAnimator();

        // Unlock collisions for the current elevation AND one level higher
        UpdateElevationCollisions(currentElevation, true);
    }

    void EndJump()
    {
        isJumping = false;

        // Check if we landed on a Level 2 (Big) rock first, then a Level 1 (Small) rock
        Collider2D hitLevel2 = (currentElevation >= 1) ? Physics2D.OverlapBox(
            playerCollider.bounds.center,
            playerCollider.bounds.size * 0.8f,
            0f,
            jumpableLayerLevel2
        ) : null;

        Collider2D hitLevel1 = Physics2D.OverlapBox(
            playerCollider.bounds.center,
            playerCollider.bounds.size * 0.8f,
            0f,
            jumpableLayerLevel1
        );

        if (hitLevel2 != null)
        {
            standingOnObject = hitLevel2;
            currentElevation = 2;
            transform.localScale = baseScale * (elevatedScaleMultiplier * 1.08f);
            UpdateElevationCollisions(2, false);
        }
        else if (hitLevel1 != null)
        {
            standingOnObject = hitLevel1;
            currentElevation = 1;
            transform.localScale = baseScale * elevatedScaleMultiplier;
            UpdateElevationCollisions(1, false);
        }
        else
        {
            // Landed back on the sand floor
            standingOnObject = null;
            currentElevation = 0;
            transform.localScale = baseScale;
            UpdateElevationCollisions(0, false);

            // Kick up sand upon landing on the ground
            SpawnSandDust();
        }
    }

    void StepOffObject()
    {
        // Check if stepping off a Big Rock onto a Small Rock underneath
        if (currentElevation == 2)
        {
            Collider2D hitLevel1 = Physics2D.OverlapBox(
                playerCollider.bounds.center,
                playerCollider.bounds.size * 0.8f,
                0f,
                jumpableLayerLevel1
            );

            if (hitLevel1 != null)
            {
                standingOnObject = hitLevel1;
                currentElevation = 1;
                transform.localScale = baseScale * elevatedScaleMultiplier;
                UpdateElevationCollisions(1, false);
                return;
            }
        }

        // Otherwise dropped all the way back to the ground
        standingOnObject = null;
        currentElevation = 0;
        transform.localScale = baseScale;
        UpdateElevationCollisions(0, false);
    }

    void UpdateElevationCollisions(int elevation, bool midAir)
    {
        // Level 1 (Small Rocks): Ignored if standing on Level 1/2 OR jumping from Ground
        bool ignoreLevel1 = (elevation >= 1) || midAir;
        SetLayerMaskCollision(jumpableLayerLevel1, ignoreLevel1);

        // Level 2 (Big Rocks): Ignored ONLY if standing on Level 2 OR jumping from Level 1+
        bool ignoreLevel2 = (elevation >= 2) || (midAir && elevation >= 1);
        SetLayerMaskCollision(jumpableLayerLevel2, ignoreLevel2);
    }

    void SetLayerMaskCollision(LayerMask mask, bool ignore)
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