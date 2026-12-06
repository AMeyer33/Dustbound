using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TumbleweedSpawner : MonoBehaviour
{
    [System.Serializable]
    public struct SpawnPoint2D
    {
        public string label;
        public float x;
        public float y;
    }

    public enum PickMode
    {
        Random,
        Sequential,
        PingPong
    }

    [Header("Spawn Target")]
    public GameObject tumbleweedPrefab;
    public float spawnInterval = 2.5f;
    public bool autoStart = true;

    [Header("Exact Spawn X & Y Lanes")]
    public List<SpawnPoint2D> spawnPoints = new List<SpawnPoint2D>
    {
        new SpawnPoint2D { label = "Lane 1", x = -8f, y = 0f },
        new SpawnPoint2D { label = "Lane 2", x = -8f, y = 2f },
        new SpawnPoint2D { label = "Lane 3", x = -8f, y = -2f }
    };
    public PickMode pickMode = PickMode.Random;

    [Header("Spawn Z & Path Preview")]
    public float spawnZ = 0f;
    public bool useSpawnerZ = true;
    public Vector2 travelDirection = Vector2.right;
    public float previewPathLength = 16f;

    [Header("Scene View Gizmos")]
    public bool drawPathsInEditor = true;
    public Color spawnPointColor = Color.yellow;
    public Color pathLineColor = new Color(1f, 0.55f, 0.1f, 1f);

    private int currentIndex;
    private int pingPongStep = 1;
    private Coroutine spawnLoop;

    void OnEnable()
    {
        if (autoStart)
        {
            StartSpawning();
        }
    }

    void OnDisable()
    {
        StopSpawning();
    }

    public void StartSpawning()
    {
        if (spawnLoop == null)
        {
            spawnLoop = StartCoroutine(SpawnRoutine());
        }
    }

    public void StopSpawning()
    {
        if (spawnLoop != null)
        {
            StopCoroutine(spawnLoop);
            spawnLoop = null;
        }
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            SpawnAtChosenPoint();
            yield return new WaitForSeconds(Mathf.Max(0.05f, spawnInterval));
        }
    }

    public void SpawnAtChosenPoint()
    {
        if (tumbleweedPrefab == null || spawnPoints == null || spawnPoints.Count == 0)
            return;

        SpawnPoint2D chosen = spawnPoints[GetNextIndex()];
        float z = useSpawnerZ ? transform.position.z : spawnZ;

        Vector3 spawnPos = new Vector3(chosen.x, chosen.y, z);
        Instantiate(tumbleweedPrefab, spawnPos, Quaternion.identity);
    }

    private int GetNextIndex()
    {
        if (spawnPoints.Count == 1) return 0;

        switch (pickMode)
        {
            case PickMode.Sequential:
            {
                int index = currentIndex % spawnPoints.Count;
                currentIndex = (currentIndex + 1) % spawnPoints.Count;
                return index;
            }
            case PickMode.PingPong:
            {
                int index = Mathf.Clamp(currentIndex, 0, spawnPoints.Count - 1);
                if (currentIndex >= spawnPoints.Count - 1) pingPongStep = -1;
                else if (currentIndex <= 0) pingPongStep = 1;
                currentIndex = Mathf.Clamp(currentIndex + pingPongStep, 0, spawnPoints.Count - 1);
                return index;
            }
            case PickMode.Random:
            default:
                return Random.Range(0, spawnPoints.Count);
        }
    }

    void OnDrawGizmos()
    {
        if (!drawPathsInEditor || spawnPoints == null) return;

        float z = useSpawnerZ ? transform.position.z : spawnZ;
        Vector3 dir = travelDirection.sqrMagnitude > 0.0001f
            ? new Vector3(travelDirection.x, travelDirection.y, 0f).normalized
            : Vector3.right;

        for (int i = 0; i < spawnPoints.Count; i++)
        {
            Vector3 start = new Vector3(spawnPoints[i].x, spawnPoints[i].y, z);
            Vector3 end = start + dir * Mathf.Max(0f, previewPathLength);

            Gizmos.color = spawnPointColor;
            Gizmos.DrawWireSphere(start, 0.3f);

            Gizmos.color = pathLineColor;
            Gizmos.DrawLine(start, end);
        }
    }
}