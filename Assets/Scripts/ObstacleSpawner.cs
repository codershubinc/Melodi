using Unity.Netcode;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour // Changed from NetworkBehaviour
{
    [Header("Settings")]
    [SerializeField] private GameObject obstaclePrefab;
    [SerializeField] private float spawnInterval = 2.0f;
    [SerializeField] private float spawnX = 10f;

    [Header("Lane Settings")]
    [SerializeField] private float topLaneMinY = 0.5f;
    [SerializeField] private float topLaneMaxY = 4.0f;
    [SerializeField] private float bottomLaneMinY = -4.0f;
    [SerializeField] private float bottomLaneMaxY = -0.5f;

    private float _timer;

    private void Update()
    {
        // Only run if we are the Server/Host
        if (NetworkManager.Singleton == null || !NetworkManager.Singleton.IsServer) return;

        // Stop spawning if game is over
        if (GameTimer.Instance != null && GameTimer.Instance.IsGameOver.Value) return;

        _timer += Time.deltaTime;
        if (_timer >= spawnInterval)
        {
            _timer = 0;
            SpawnWave();
        }
    }

    private void SpawnWave()
    {
        if (obstaclePrefab == null) return;

        // 50% chance to spawn in Top Lane
        if (Random.value > 0.3f)
        {
            float y = Random.Range(topLaneMinY, topLaneMaxY);
            SpawnObstacle(new Vector3(spawnX, y, 0));
        }

        // 50% chance to spawn in Bottom Lane
        if (Random.value > 0.3f)
        {
            float y = Random.Range(bottomLaneMinY, bottomLaneMaxY);
            SpawnObstacle(new Vector3(spawnX, y, 0));
        }
    }

    private void SpawnObstacle(Vector3 position)
    {
        GameObject go = Instantiate(obstaclePrefab, position, Quaternion.identity);
        NetworkObject netObj = go.GetComponent<NetworkObject>();
        if (netObj != null)
        {
            netObj.Spawn();
        }
    }
}
