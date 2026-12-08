using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class DustStormBoundary : MonoBehaviour
{
    [Header("References")]
    public ParticleSystem dustParticles;
    public Image stormOverlay;
    public TextMeshProUGUI warningText;
    public Transform safeReturnPoint; // Empty object near the Saloon

    [Header("Settings")]
    public float maxStormDuration = 2.5f;
    public float stormDrag = 8f; // Slows the player down in deep sand

    private bool inStorm = false;
    private float stormTimer = 0f;
    private float originalDrag;
    private Rigidbody2D playerRb;

    private void Start()
    {
        if (dustParticles != null)
        {
            var emission = dustParticles.emission;
            emission.rateOverTime = 0f;
            dustParticles.Play();
        }
    }

    private void Update()
    {
        // Ramp storm intensity up outside the safe zone, or clear it inside
        stormTimer += inStorm ? Time.deltaTime : -Time.deltaTime * 2f;
        stormTimer = Mathf.Clamp(stormTimer, 0f, maxStormDuration);

        float intensity = stormTimer / maxStormDuration; // 0 to 1

        // Scale particle density
        if (dustParticles != null)
        {
            var emission = dustParticles.emission;
            emission.rateOverTime = Mathf.Lerp(0f, 180f, intensity);
        }

        // Fade sandy screen overlay & warning text
        if (stormOverlay != null)
        {
            Color c = stormOverlay.color;
            c.a = Mathf.Lerp(0f, 0.85f, intensity);
            stormOverlay.color = c;
        }
        if (warningText != null)
        {
            Color t = warningText.color;
            t.a = intensity > 0.25f ? Mathf.InverseLerp(0.25f, 0.7f, intensity) : 0f;
            warningText.color = t;
        }

        // Send player back to town if they push too deep into the storm
        if (intensity >= 1f && playerRb != null)
        {
            StartCoroutine(ResetPlayerToTown());
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        inStorm = true;
        playerRb = other.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            originalDrag = playerRb.linearDamping; // Use .drag if on Unity 2022 or older
            playerRb.linearDamping = stormDrag;
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        inStorm = false;
        if (playerRb != null)
        {
            playerRb.linearDamping = originalDrag;
        }
    }

    private IEnumerator ResetPlayerToTown()
    {
        inStorm = false;
        stormTimer = 0f; // Reset intensity to 0 immediately

        // Instantly wipe all existing dust particles from the screen
        if (dustParticles != null)
        {
            var emission = dustParticles.emission;
            emission.rateOverTime = 0f;
            dustParticles.Clear();
        }

        // Instantly hide screen tint and warning text
        if (stormOverlay != null)
        {
            Color c = stormOverlay.color;
            c.a = 0f;
            stormOverlay.color = c;
        }
        if (warningText != null)
        {
            Color t = warningText.color;
            t.a = 0f;
            warningText.color = t;
        }

        // Teleport player and reset movement drag
        playerRb.linearVelocity = Vector2.zero;
        playerRb.transform.position = safeReturnPoint.position;
        playerRb.linearDamping = originalDrag;

        // Snap camera immediately so it doesn't whip across the map
        if (Camera.main != null)
        {
            Vector3 camPos = Camera.main.transform.position;
            Camera.main.transform.position = new Vector3(
                safeReturnPoint.position.x,
                safeReturnPoint.position.y,
                camPos.z
            );
        }

        yield return null;
    }
}