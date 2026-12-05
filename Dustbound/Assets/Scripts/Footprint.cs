using UnityEngine;

public class Footprint : MonoBehaviour
{
    [Header("Lifetime")]
    public float lifetime = 3f;
    public bool fadeOut = true;

    private SpriteRenderer sr;
    private float timer;
    private Color startColor;

    void Awake()
    {
        sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            startColor = sr.color;
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / Mathf.Max(0.01f, lifetime));

        if (fadeOut && sr != null)
        {
            Color c = startColor;
            c.a = Mathf.Lerp(startColor.a, 0f, progress);
            sr.color = c;
        }

        if (timer >= lifetime)
        {
            Destroy(gameObject);
        }
    }
}