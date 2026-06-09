using UnityEngine;
using System.Collections;

public class GolemSpawner : MonoBehaviour
{
    public GameObject golemPrefab;
    public int golemsPerWave = 3;
    public float spawnInterval = 2f;
    public float waveCooldown = 10f;
    public int maxWaves = 3;
    public Transform[] spawnPoints;

    private int currentWave = 0;
    private int totalGolemsSpawned = 0;
    private int totalGolemsKilled = 0;
    private bool allWavesDone = false;

    void Start()
    {
        StartCoroutine(SpawnWaves());
    }

    public void OnGolemKilled()
    {
        totalGolemsKilled++;
        Debug.Log("Killed: " + totalGolemsKilled + "/" + totalGolemsSpawned);

        // Victory hanya kalau SEMUA wave selesai DAN semua golem mati
        if (allWavesDone && totalGolemsKilled >= totalGolemsSpawned)
        {
            Debug.Log("VICTORY!");
            if (GameManager.instance != null)
                GameManager.instance.Victory();
        }
    }

    IEnumerator SpawnWaves()
    {
        yield return new WaitForSeconds(3f); // delay awal

        while (currentWave < maxWaves)
        {
            currentWave++;
            Debug.Log("Wave " + currentWave + "/" + maxWaves);

            for (int i = 0; i < golemsPerWave; i++)
            {
                SpawnGolem();
                totalGolemsSpawned++;
                yield return new WaitForSeconds(spawnInterval);
            }

            golemsPerWave += 1;

            if (currentWave < maxWaves)
                yield return new WaitForSeconds(waveCooldown);
        }

        // Semua wave sudah di-spawn
        allWavesDone = true;
        Debug.Log("Semua wave selesai. Total spawned: " + totalGolemsSpawned);
    }

    void SpawnGolem()
    {
        if (golemPrefab == null || spawnPoints.Length == 0) return;
        Transform sp = spawnPoints[Random.Range(0, spawnPoints.Length)];
        Instantiate(golemPrefab, sp.position, sp.rotation);
    }
}           