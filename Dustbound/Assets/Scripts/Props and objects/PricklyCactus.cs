using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Collider2D))]
public class PricklyCactus : MonoBehaviour
{
    [Header("Knockback Settings")]
    public float pushSpeed = 7f;
    public float knockbackDuration = 0.14f;
    public float cooldown = 0.35f;

    [Header("Cactus Shake Feedback")]
    public float shakeAmount = 0.06f;

    private float lastHitTime = -10f;
    private Vector3 baseLocalPos;

    void Awake()
    {
        baseLocalPos = transform.localPosition;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        TryPushBack(collision.gameObject);
    }

    void OnCollisionStay2D(Collision2D collision)
    {
        TryPushBack(collision.gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        TryPushBack(other.gameObject);
    }

    void TryPushBack(GameObject target)
    {
        if (Time.time - lastHitTime < cooldown) return;

        CowboyPlayerMovement player = target.GetComponent<CowboyPlayerMovement>();
        if (player == null) return;

        Rigidbody2D playerRb = target.GetComponent<Rigidbody2D>();
        if (playerRb == null) return;

        lastHitTime = Time.time;

        Vector2 pushDir = ((Vector2)target.transform.position - (Vector2)transform.position).normalized;
        if (pushDir.sqrMagnitude < 0.01f)
        {
            pushDir = Vector2.down;
        }

        StartCoroutine(ApplyKnockback(playerRb, pushDir));
        StartCoroutine(ShakeCactus());
    }

    IEnumerator ApplyKnockback(Rigidbody2D playerRb, Vector2 direction)
    {
        float elapsed = 0f;
        while (elapsed < knockbackDuration && playerRb != null)
        {
            float falloff = 1f - (elapsed / knockbackDuration);
            playerRb.MovePosition(playerRb.position + direction * (pushSpeed * falloff * Time.fixedDeltaTime));
            elapsed += Time.fixedDeltaTime;
            yield return new WaitForFixedUpdate();
        }
    }

    IEnumerator ShakeCactus()
    {
        float elapsed = 0f;
        float duration = 0.15f;

        while (elapsed < duration)
        {
            float offset = Mathf.Sin(elapsed * 70f) * shakeAmount * (1f - elapsed / duration);
            transform.localPosition = baseLocalPos + new Vector3(offset, 0f, 0f);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.localPosition = baseLocalPos;
    }
}