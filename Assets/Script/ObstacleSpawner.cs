using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public Transform[] spawnPoints;
    public float spawnInterval = 1.6f;
    public float initialDelay = 1.2f;
    public float overlapCheckRadius = 1.5f;

    private float timer;
    private readonly Collider[] overlapBuffer = new Collider[16];

    void Start()
    {
        timer = initialDelay;
    }

    void Update()
    {
        if (Time.timeScale <= 0f ||
            obstaclePrefabs == null || obstaclePrefabs.Length == 0 ||
            spawnPoints == null || spawnPoints.Length == 0)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnObstacle();
            timer = spawnInterval;
        }
    }

    private void SpawnObstacle()
    {
        GameObject prefab = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
        if (prefab == null)
        {
            return;
        }

        int startLane = Random.Range(0, spawnPoints.Length);

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            int laneIndex = (startLane + i) % spawnPoints.Length;
            Transform lane = spawnPoints[laneIndex];
            if (lane == null)
            {
                continue;
            }

            Vector3 spawnPos = new Vector3(
                lane.position.x,
                prefab.transform.position.y,
                lane.position.z
            );

            if (!HasNearbyItem(spawnPos, overlapCheckRadius, overlapBuffer))
            {
                Instantiate(prefab, spawnPos, prefab.transform.rotation);
                return;
            }
        }
    }

    public static bool HasNearbyItem(Vector3 position, float radius, Collider[] buffer)
    {
        if (buffer == null || buffer.Length == 0)
        {
            return false;
        }

        int hitCount = Physics.OverlapSphereNonAlloc(position, radius, buffer);
        for (int i = 0; i < hitCount; i++)
        {
            Collider hit = buffer[i];
            if (hit != null && (hit.CompareTag("Coin") || hit.CompareTag("Obstacle")))
            {
                return true;
            }
        }
        return false;
    }
}
