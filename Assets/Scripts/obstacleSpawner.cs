using UnityEngine;

public class obstacleSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] obstacles; // 4 obstacles
    [SerializeField] private float spawnInterval = 2f;

    [SerializeField] private Transform minX;
    [SerializeField] private Transform maxX;
    [SerializeField] private float spawnY;

    void OnEnable()
    {
        InvokeRepeating("SpawnObstacle", 1f, spawnInterval);
    }

    void SpawnObstacle()
    {
        //Debug.Log("Spawner active: " + gameObject.activeInHierarchy);
        // Pick random obstacle
        int index = Random.Range(0, obstacles.Length);

        // Random position
        float randomX = Random.Range(minX.position.x, maxX.position.x);

        Vector2 spawnPos = new Vector2(randomX, spawnY);

        GameObject obs = Instantiate(obstacles[index], spawnPos, Quaternion.identity);
        Destroy(obs, 2f);
    }
    void OnDisable()
    {
        CancelInvoke();
    }

}