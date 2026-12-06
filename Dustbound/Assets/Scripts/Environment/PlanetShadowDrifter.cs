using System.Collections;
using UnityEngine;

[RequireComponent(typeof(SpriteRenderer))]
public class ShadowDrifter : MonoBehaviour
{
    private static ShadowDrifter instance;

    [Header("Shadow Drift Settings")]
    public Vector2 driftDirection = new Vector2(1f, 0.2f);
    public float startPositionX = -16f;
    public float resetPositionX = 16f;

    [Header("Size-Linked Drift Speed")]
    // Smaller planets move up to fastSpeed; larger planets move down to slowSpeed
    public float fastDriftSpeed = 1.4f;
    public float slowDriftSpeed = 0.45f;
    [Range(0f, 1f)]
    public float speedRandomJitter = 0.1f;

    [Header("Fade In / Out")]
    public bool useFadeInOut = true;
    public float fadeInDuration = 1.2f;
    public float fadeOutDistance = 3f;

    [Header("Random Spawn Intervals")]
    public bool randomInitialDelay = false;
    public float minSpawnInterval = 2f;
    public float maxSpawnInterval = 7f;
    public float minSpawnY = -3f;
    public float maxSpawnY = 3f;

    [Header("Random Size Constraints")]
    public float minPlanetDiameter = 6f;
    public float maxPlanetDiameter = 14f;

    [Header("Planet Shadow Look")]
    public Color shadowColor = new Color(0.12f, 0.08f, 0.25f, 0.45f);
    public bool randomizeTintPerSpawn = true;
    [Range(0f, 0.85f)]
    public float hueJitter = 0.04f;
    [Range(0f, 0.5f)]
    public float saturationJitter = 0.12f;
    [Range(0f, 0.5f)]
    public float valueJitter = 0.12f;
    public bool blockyPixelEdges = true;
    public string sortingLayerName = "Default";
    public int sortingOrder = 50;

    private SpriteRenderer sr;
    private bool isDrifting = false;
    private Coroutine spawnRoutine;
    private float currentDriftSpeed = 0.8f;
    private float currentFadeAlpha = 1f;
    private float elapsedDriftTime = 0f;
    private Color activeSpawnTint;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;

        activeSpawnTint = shadowColor;

        sr = GetComponent<SpriteRenderer>();
        sr.enabled = true;
        sr.color = shadowColor;
        sr.sortingLayerName = sortingLayerName;
        sr.sortingOrder = sortingOrder;
        sr.drawMode = SpriteDrawMode.Simple;
        sr.sprite = CreatePlanetCircle(blockyPixelEdges ? 96 : 256, blockyPixelEdges);
    }

    void OnEnable()
    {
        if (sr != null && spawnRoutine == null)
        {
            spawnRoutine = StartCoroutine(SpawnCycle());
        }
    }

    void Start()
    {
        if (spawnRoutine == null)
        {
            spawnRoutine = StartCoroutine(SpawnCycle());
        }
    }

    void OnDisable()
    {
        if (spawnRoutine != null)
        {
            StopCoroutine(spawnRoutine);
            spawnRoutine = null;
        }
    }

    void Update()
    {
        if (!isDrifting)
        {
            sr.color = new Color(activeSpawnTint.r, activeSpawnTint.g, activeSpawnTint.b, 0f);
            return;
        }

        elapsedDriftTime += Time.deltaTime;
        transform.position += (Vector3)driftDirection.normalized * currentDriftSpeed * Time.deltaTime;

        float fadeInFactor = 1f;
        if (useFadeInOut && fadeInDuration > 0.001f)
        {
            fadeInFactor = Mathf.Clamp01(elapsedDriftTime / fadeInDuration);
        }

        float fadeOutFactor = 1f;
        if (useFadeInOut && fadeOutDistance > 0.001f)
        {
            float distanceToReset = resetPositionX - transform.position.x;
            fadeOutFactor = Mathf.Clamp01(distanceToReset / fadeOutDistance);
        }

        currentFadeAlpha = Mathf.Min(fadeInFactor, fadeOutFactor);
        sr.color = new Color(activeSpawnTint.r, activeSpawnTint.g, activeSpawnTint.b, shadowColor.a * currentFadeAlpha);

        if (transform.position.x > resetPositionX)
        {
            isDrifting = false;
            sr.enabled = false;
        }
    }

    private Color PickSpawnTint()
    {
        if (!randomizeTintPerSpawn)
        {
            return shadowColor;
        }

        Color.RGBToHSV(shadowColor, out float h, out float s, out float v);

        // Wrap hue cleanly around [0, 1] and clamp saturation/value
        float hOffset = Random.Range(-hueJitter, hueJitter);
        float newH = Mathf.Repeat(h + hOffset, 1f);
        float newS = Mathf.Clamp01(s + Random.Range(-saturationJitter, saturationJitter));
        float newV = Mathf.Clamp01(v + Random.Range(-valueJitter, valueJitter));

        Color varied = Color.HSVToRGB(newH, newS, newV);
        varied.a = shadowColor.a;
        return varied;
    }

    private float ApplyRandomDiameterAndGetSpeed()
    {
        float minD = Mathf.Max(0.1f, minPlanetDiameter);
        float maxD = Mathf.Max(minD, maxPlanetDiameter);
        float chosenDiameter = Random.Range(minD, maxD);

        float worldWidth = sr.sprite.bounds.size.x;
        if (worldWidth > 0.001f)
        {
            float scale = chosenDiameter / worldWidth;
            transform.localScale = new Vector3(scale, scale, 1f);
        }

        float sizeT = Mathf.Approximately(maxD, minD)
            ? 0.5f
            : Mathf.InverseLerp(minD, maxD, chosenDiameter);

        // Interpolate from fast (small planet, t=0) to slow (large planet, t=1)
        float baseSpeed = Mathf.Lerp(fastDriftSpeed, slowDriftSpeed, sizeT);
        float jitterMultiplier = 1f + Random.Range(-speedRandomJitter, speedRandomJitter);
        return Mathf.Max(0.05f, baseSpeed * jitterMultiplier);
    }

    private IEnumerator SpawnCycle()
    {
        sr.enabled = false;
        isDrifting = false;

        if (randomInitialDelay)
        {
            float initialWait = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(initialWait);
        }

        while (true)
        {
            currentDriftSpeed = ApplyRandomDiameterAndGetSpeed();
            activeSpawnTint = PickSpawnTint();
            elapsedDriftTime = 0f;
            currentFadeAlpha = useFadeInOut ? 0f : 1f;

            float spawnY = Random.Range(minSpawnY, maxSpawnY);
            transform.position = new Vector3(startPositionX, spawnY, transform.position.z);

            float startAlpha = shadowColor.a * currentFadeAlpha;
            sr.color = new Color(activeSpawnTint.r, activeSpawnTint.g, activeSpawnTint.b, startAlpha);
            sr.enabled = true;
            isDrifting = true;

            while (isDrifting)
            {
                yield return null;
            }

            float waitTime = Random.Range(minSpawnInterval, maxSpawnInterval);
            yield return new WaitForSeconds(waitTime);
        }
    }

    private static Sprite CreatePlanetCircle(int size, bool blocky)
    {
        Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        Color[] cols = new Color[size * size];
        float half = size * 0.5f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float nx = ((x + 0.5f) - half) / half;
                float ny = ((y + 0.5f) - half) / half;
                float r = Mathf.Sqrt(nx * nx + ny * ny);

                if (r <= 1f)
                {
                    float alpha = blocky ? 1f : (1f - Mathf.SmoothStep(0.92f, 1f, r));
                    cols[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
                else
                {
                    cols[y * size + x] = new Color(1f, 1f, 1f, 0f);
                }
            }
        }

        tex.SetPixels(cols);
        tex.filterMode = blocky ? FilterMode.Point : FilterMode.Bilinear;
        tex.wrapMode = TextureWrapMode.Clamp;
        tex.Apply();

        return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 32f);
    }
}