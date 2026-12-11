using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject[] obstaclePrefabs;
    public Transform[] spawnPoints;
    public float spawnInterval = 1.6f;
    public float initialDelay = 1.2f;
    public float overlapCheckRadius = 1.5f;

    private float timer;

    void Start()
    {
        timer = initialDelay;
    }

    void Update()
    {
        if (obstaclePrefabs == null || obstaclePrefabs.Length == 0 ||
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
        int startLane = Random.Range(0, spawnPoints.Length);

        for (int i = 0; i < spawnPoints.Length; i++)
        {
            int laneIndex = (startLane + i) % spawnPoints.Length;
            Transform lane = spawnPoints[laneIndex];
            Vector3 spawnPos = new Vector3(
                lane.position.x,
                prefab.transform.position.y,
                lane.position.z
            );

            if (!HasNearbyItem(spawnPos))
            {
                Instantiate(prefab, spawnPos, prefab.transform.rotation);
                return;
            }
        }
    }

    private bool HasNearbyItem(Vector3 position)
    {
        Collider[] hits = Physics.OverlapSphere(position, overlapCheckRadius);
        for (int i = 0; i < hits.Length; i++)
        {
            if (hits[i].CompareTag("Coin") || hits[i].CompareTag("Obstacle"))
            {
                return true;
            }
        }
        return false;
    }
}
