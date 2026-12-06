using UnityEngine;

public class TumbleweedSpawner : MonoBehaviour
{
    [Header("Spawner Setup")]
    public GameObject tumbleweedPrefab;
    public float minSpawnInterval = 6f;
    public float maxSpawnInterval = 14f;

    [Header("Path Bounds")]
    public float spawnX = -14f;
    public float minY = -4f;
    public float maxY = 4f;
    public bool rollRight = true;
    public float minSpeed = 1.8f;
    public float maxSpeed = 3.0f;

    private float nextSpawnTimer;

    void Start()
    {
        ScheduleNextSpawn();
    }

    void Update()
    {
        if (tumbleweedPrefab == null) return;

        nextSpawnTimer -= Time.deltaTime;
        if (nextSpawnTimer <= 0f)
        {
            SpawnTumbleweed();
            ScheduleNextSpawn();
        }
    }

    void ScheduleNextSpawn()
    {
        nextSpawnTimer = Random.Range(minSpawnInterval, maxSpawnInterval);
    }

    void SpawnTumbleweed()
    {
        float y = Random.Range(minY, maxY);
        Vector3 pos = new Vector3(spawnX, y, 0f);
        GameObject obj = Instantiate(tumbleweedPrefab, pos, Quaternion.identity);

        Tumbleweed tw = obj.GetComponent<Tumbleweed>();
        if (tw != null)
        {
            Vector2 dir = rollRight ? Vector2.right : Vector2.left;
            tw.Initialize(dir, Random.Range(minSpeed, maxSpeed));
        }
    }
}