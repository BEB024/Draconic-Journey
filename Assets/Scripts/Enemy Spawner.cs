using UnityEngine;
using System.Collections;

public class EnemySpawner : MonoBehaviour
{
    [Header("Enemy Wave Config")]
    [SerializeField] WaveConfigSO[] waveConfigs;
    [SerializeField] float timeBetweenWaves = 1f; // Time to wait between waves.

    [Header("Wave Looping")]
    [SerializeField] bool isLooping;
    [SerializeField] float loopStopper = 10f;
    WaveConfigSO currentWave;

    void Start()
    {
        StartCoroutine(SpawnEnemies());
    }

    IEnumerator SpawnEnemies()
    {
        do 
        {
            foreach (WaveConfigSO wave in waveConfigs)
            {
                currentWave = wave; // Set the current wave to the wave being processed.
                for (int i = 0; i < currentWave.GetEnemyCount(); i++)
                {
                    Instantiate(
                        currentWave.GetEnemyPrefab(i),
                        currentWave.GetStartingWaypoint().position,
                        Quaternion.identity,
                        transform);

                    yield return new WaitForSeconds(currentWave.GetRandomEnemySpawnTime()); // Wait for a random spawn time before spawning the next enemy.
                }
                yield return new WaitForSeconds(timeBetweenWaves);
            }
            if (isLooping)
            {
                loopStopper--;
                if (loopStopper <= 0)
                {
                    isLooping = false; // Stop looping after a certain number of iterations to prevent infinite spawning.
                }
            }
        } while (isLooping);
    }

    public WaveConfigSO GetCurrentWave()
    {
        return currentWave;
    }
}
