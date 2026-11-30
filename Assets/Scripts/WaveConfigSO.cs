using UnityEngine;

[CreateAssetMenu(fileName = "WaveConfig", menuName = "New WaveConfig")]
public class WaveConfigSO : ScriptableObject
{
    [SerializeField] GameObject[] enemyPrefabs; // Array of enemy prefabs that can be spawned in the wave.
    [SerializeField] Transform pathPrefab;
    [SerializeField] float enemyMoveSpeed = 5f;
    [SerializeField] float timeBetweenSpawns = 1f;
    [SerializeField] float spawnRandomFactor = 0.3f; // Random factor to add variability to the spawn timing of enemies.
    [SerializeField] float minSpawnDelay = 0.2f; // Minimum delay between enemy spawns to prevent too rapid or negative spawning.

    public int GetEnemyCount()
    {
        return enemyPrefabs.Length; // Return the number of enemy prefabs in the enemyPrefabs array.
    }

    public GameObject GetEnemyPrefab(int index)
    {
        return enemyPrefabs[index]; // Return the enemy prefab at the specified index in the enemyPrefabs array.
    }

    public Transform GetStartingWaypoint()
    {
        return pathPrefab.GetChild(0); // Get the first child of the pathPrefab, which represents the starting waypoint of the path.
    }

    public float GetEnemyMoveSpeed()
    {
        return enemyMoveSpeed; // Return the enemy move speed value.
    }

    public Transform[] GetWaypoints() // Get all the waypoints of the pathPrefab as an array of Transform objects.
    {
        Transform[] waypoints = new Transform[pathPrefab.childCount];

        for (int i = 0; i < pathPrefab.childCount; i++)
        {
            waypoints[i] = pathPrefab.GetChild(i);
        }

        return waypoints;
    }

    public float GetRandomEnemySpawnTime()
    {
        float spawnTime = Random.Range(timeBetweenSpawns - spawnRandomFactor, 
            timeBetweenSpawns + spawnRandomFactor);

        spawnTime = Mathf.Clamp(spawnTime, minSpawnDelay, float.MaxValue); // Clamp the spawn time to ensure it doesn't go below the minimum spawn delay.
    
        return spawnTime; // Return the calculated random spawn time for enemies.
    }

}