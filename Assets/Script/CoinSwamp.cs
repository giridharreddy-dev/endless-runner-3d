using UnityEngine;

public class CoinSwamp : MonoBehaviour
{
    public GameObject coin;
    public Transform[] coinPos;
    [SerializeField] private float spawnInterval = 0.85f;
    [SerializeField] private float initialDelay = 0.6f;
    [SerializeField] private float overlapCheckRadius = 1.2f;

    private float timer;
    private readonly Collider[] overlapBuffer = new Collider[16];

    void Start()
    {
        timer = initialDelay;
    }

    void Update()
    {
        if (Time.timeScale <= 0f || coin == null || coinPos == null || coinPos.Length == 0)
        {
            return;
        }

        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            SpawnCoin();
            timer = spawnInterval;
        }
    }

    private void SpawnCoin()
    {
        int startLane = Random.Range(0, coinPos.Length);
        for (int i = 0; i < coinPos.Length; i++)
        {
            int laneIndex = (startLane + i) % coinPos.Length;
            Transform lane = coinPos[laneIndex];
            if (lane == null)
            {
                continue;
            }

            Vector3 spawnPos = lane.position;
            if (!ObstacleSpawner.HasNearbyItem(spawnPos, overlapCheckRadius, overlapBuffer))
            {
                Instantiate(coin, spawnPos, Quaternion.identity);
                return;
            }
        }
    }
}
