using UnityEngine;

public class JumpDustBurst : MonoBehaviour
{
    [Header("Dust Puff Settings")]
    public int puffCount = 5;
    public float duration = 0.35f;
    public float outwardSpeed = 1.4f;
    public float puffStartScale = 0.22f;
    public float puffEndScale = 0.4f;
    public Color dustColor = new Color(0.86f, 0.78f, 0.62f, 0.85f);
    public int sortingOrder = 0;

    private struct Puff
    {
        public Transform transform;
        public SpriteRenderer renderer;
        public Vector2 direction;
    }

    private Puff[] puffs;
    private float timer;
    private static Sprite cachedCircleSprite;

    void Awake()
    {
        if (cachedCircleSprite == null)
        {
            cachedCircleSprite = CreateSoftCircleSprite();
        }

        puffs = new Puff[puffCount];

        for (int i = 0; i < puffCount; i++)
        {
            GameObject go = new GameObject("DustPuff");
            go.transform.SetParent(transform);
            go.transform.localPosition = Vector3.zero;
            go.transform.localScale = Vector3.one * puffStartScale;

            SpriteRenderer sr = go.AddComponent<SpriteRenderer>();
            sr.sprite = cachedCircleSprite;
            sr.color = dustColor;
            sr.sortingOrder = sortingOrder;

            // Spread puffs in a low horizontal arc beneath the boots
            float angle = Mathf.Lerp(-25f, 205f, (float)i / Mathf.Max(1, puffCount - 1)) * Mathf.Deg2Rad;
            Vector2 dir = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle) * 0.45f).normalized;

            puffs[i] = new Puff
            {
                transform = go.transform,
                renderer = sr,
                direction = dir
            };
        }
    }

    void Update()
    {
        timer += Time.deltaTime;
        float progress = Mathf.Clamp01(timer / Mathf.Max(0.01f, duration));
        float eased = 1f - Mathf.Pow(1f - progress, 2f); // Smooth ease-out

        for (int i = 0; i < puffs.Length; i++)
        {
            if (puffs[i].transform == null) continue;

            puffs[i].transform.localPosition = (Vector3)(puffs[i].direction * (outwardSpeed * eased * duration));

            float scale = Mathf.Lerp(puffStartScale, puffEndScale, eased);
            puffs[i].transform.localScale = Vector3.one * scale;

            Color c = dustColor;
            c.a = Mathf.Lerp(dustColor.a, 0f, progress);
            puffs[i].renderer.color = c;
        }

        if (timer >= duration)
        {
            Destroy(gameObject);
        }
    }

    private static Sprite CreateSoftCircleSprite()
    {
        int size = 16;
        Texture2D tex = new Texture2D(size, size);
        Color[] pixels = new Color[size * size];
        Vector2 center = new Vector2((size - 1) * 0.5f, (size - 1) * 0.5f);
        float maxRadius = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float dist = Vector2.Distance(new Vector2(x, y), center);
                float alpha = Mathf.Clamp01(1f - (dist / maxRadius));
                pixels[y * size + x] = new Color(1f, 1f, 1f, alpha);
            }
        }

        tex.SetPixels(pixels);
        tex.filterMode = FilterMode.Point;
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }
}