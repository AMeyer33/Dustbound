using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class WobbleBarrel : MonoBehaviour
{
    [Header("Wobble Settings")]
    public float maxWobbleAngle = 14f;
    public float wobbleSpeed = 28f;
    public float damping = 6f;

    private float currentIntensity = 0f;
    private float wobbleTime = 0f;
    private float wobbleDirection = 1f;
    private Quaternion baseRotation;

    void Awake()
    {
        baseRotation = transform.localRotation;
    }

    void Update()
    {
        if (currentIntensity <= 0.001f)
        {
            transform.localRotation = baseRotation;
            return;
        }

        wobbleTime += Time.deltaTime * wobbleSpeed;
        float angle = Mathf.Sin(wobbleTime) * maxWobbleAngle * currentIntensity * wobbleDirection;
        transform.localRotation = baseRotation * Quaternion.Euler(0f, 0f, angle);

        currentIntensity = Mathf.MoveTowards(currentIntensity, 0f, damping * Time.deltaTime * 0.25f);
    }

    public void TriggerWobble(Vector2 hitFromPosition, float strength = 1f)
    {
        float deltaX = transform.position.x - hitFromPosition.x;
        wobbleDirection = (Mathf.Abs(deltaX) > 0.01f) ? Mathf.Sign(deltaX) : 1f;
        currentIntensity = Mathf.Clamp01(Mathf.Max(currentIntensity, strength));
        wobbleTime = 0f;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TriggerWobble(collision.transform.position, 1f);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TriggerWobble(other.transform.position, 0.75f);
    }
}