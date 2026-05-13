using System.Collections.Generic;
using UnityEngine;

public class PopulationSpawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject stickmanPrefab;
    public Transform[] spawnPoints;

    [Header("Runtime")]
    public List<GameObject> spawned = new List<GameObject>();

    private int lastTargetCount = 0;

    private void Update()
    {
        if (ResourceManager.Instance == null || stickmanPrefab == null) return;

        int targetCount = Mathf.FloorToInt(ResourceManager.GetPopulation() / 10f);

        if (targetCount != lastTargetCount)
        {
            AdjustPopulation(targetCount);
            lastTargetCount = targetCount;
        }
    }

    void AdjustPopulation(int target)
    {
        // ---------------- SPAWN ----------------
        while (spawned.Count < target)
        {
            Transform spawnPoint = spawnPoints.Length > 0
                ? spawnPoints[Random.Range(0, spawnPoints.Length)]
                : transform;

            GameObject obj = Instantiate(stickmanPrefab, spawnPoint.position, Quaternion.identity);
            spawned.Add(obj);
        }

        // ---------------- REMOVE EXCESS ----------------
        while (spawned.Count > target)
        {
            GameObject obj = spawned[spawned.Count - 1];
            spawned.RemoveAt(spawned.Count - 1);

            if (obj != null)
                Destroy(obj);
        }
    }
}